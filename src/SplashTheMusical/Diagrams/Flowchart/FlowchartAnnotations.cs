using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// The annotations of a flowchart and a swimlane diagram, which <c>docs/enhanced-diagrams.md</c> gives: the words of
/// every type, with a <c>@note</c> above a node, an edge, a subgraph and every other statement. A flowchart has
/// <c>@view</c> too, whose one value <c>matrix</c> draws it as <see cref="FlowchartMatrixLayoutStep"/> does.
/// </summary>
internal static class FlowchartAnnotations
{
	/// <summary>The nodes of the largest flowchart that is drawn as a matrix.</summary>
	public const int MostNodes = 60;

	private const string Matrix = "matrix";

	/// <summary>The place of an annotation above a statement about a node, an edge or a subgraph.</summary>
	public const int Statement = AnnotationWords.FirstStatement;

	private static readonly AnnotationWords Words = BuildWords();

	private static readonly AnnotationWords SwimlaneWords = BuildSwimlaneWords();

	private static AnnotationWords BuildWords() => new(
		"A flowchart",
		["a statement"],
		[new AnnotationWord("view", AnnotationValue.Some, Matrix, 1 << AnnotationWords.Diagram)]);

	private static AnnotationWords BuildSwimlaneWords() => new("A swimlane diagram", ["a statement"], []);

	/// <summary>The words of a document of <paramref name="diagramType"/>.</summary>
	public static AnnotationWords WordsOf(string diagramType) => diagramType == FlowchartModule.Swimlane ? SwimlaneWords : Words;

	/// <summary>Whether <paramref name="document"/> has a note above a statement, which most flowcharts have none of.</summary>
	public static bool AnyOfParts(FlowchartDocument document)
	{
		foreach (var node in document.Nodes)
		{
			if (node.Annotations.Count > 0)
			{
				return true;
			}
		}

		foreach (var edge in document.Edges)
		{
			if (edge.Annotations.Count > 0)
			{
				return true;
			}
		}

		foreach (var subgraph in document.Subgraphs)
		{
			if (subgraph.Annotations.Count > 0)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Adds a warning for a <c>@view</c> of <paramref name="document"/> that cannot be drawn.</summary>
	public static void CheckView(DiagramParseContext context, FlowchartDocument document)
	{
		if (ViewOf(document) is not { } view)
		{
			return;
		}

		if (view.Value != Matrix)
		{
			AnnotationReader.RefuseValue(context, Words, view);
		}
		else if (Nodes(document) is var nodes && nodes > MostNodes)
		{
			AnnotationReader.RefuseValue(context, view, $"'@view matrix' draws {MostNodes} nodes at most, and this flowchart has {nodes}, so the flowchart is drawn.");
		}
	}

	/// <summary>The <c>@view</c> that asks for <paramref name="document"/> as a matrix, or <c>null</c> when none does or it has too many nodes or none.</summary>
	public static MermaidAnnotation? AsksForMatrix(FlowchartDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		return ViewOf(document) is { Value: Matrix } view && Nodes(document) is > 0 and <= MostNodes ? view : null;
	}

	private static MermaidAnnotation? ViewOf(FlowchartDocument document)
	{
		for (var i = 0; i < document.DiagramAnnotations.Count; i++)
		{
			if (document.DiagramAnnotations[i] is { Word: "view", Ignored: false } view)
			{
				return view;
			}
		}

		return null;
	}

	/// <summary>The nodes of a flowchart, among them the subgraphs with no member, which mermaid.js draws as nodes.</summary>
	private static int Nodes(FlowchartDocument document)
	{
		var subgraphs = new HashSet<string>(StringComparer.Ordinal);
		var count = 0;
		foreach (var subgraph in document.Subgraphs)
		{
			count += subgraphs.Add(subgraph.Id) && subgraph.Nodes.Count == 0 ? 1 : 0;
		}

		foreach (var node in document.Nodes)
		{
			count += subgraphs.Contains(node.Id) ? 0 : 1;
		}

		return count;
	}
}
