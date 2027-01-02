using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// The annotations of a flowchart, which <c>docs/enhanced-diagrams.md</c> gives: the words of the whole diagram, and
/// <c>@view</c>, whose one value <c>matrix</c> draws the flowchart as <see cref="FlowchartMatrixLayoutStep"/> does.
/// </summary>
internal static class FlowchartAnnotations
{
	/// <summary>The nodes of the largest flowchart that is drawn as a matrix.</summary>
	public const int MostNodes = 60;

	private const string Matrix = "matrix";

	private static readonly AnnotationWords Words = BuildWords();

	private static AnnotationWords BuildWords() => new(
		"A flowchart",
		["a statement"],
		[new AnnotationWord("view", AnnotationValue.Some, Matrix, 1 << AnnotationWords.Diagram)]);

	/// <summary>Reads the annotations of <paramref name="source"/> into <paramref name="document"/>, which the parser made of it.</summary>
	public static void Read(ReadOnlySpan<char> source, DiagramParseContext context, FlowchartDocument document)
	{
		if (!AnnotationReader.HoldsAnnotation(source))
		{
			return;
		}

		var reader = new AnnotationReader(source, default, context, Words);
		try
		{
			reader.ReadPreamble();
			reader.ReadUnkept();
			reader.Finish(document);
		}
		finally
		{
			reader.Dispose();
		}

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
