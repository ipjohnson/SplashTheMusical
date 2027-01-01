using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Parsing;

/// <summary>
/// Reads the annotations of the whole diagram for each of Mermaid's types whose parser reads none, so a write keeps
/// them. <c>docs/enhanced-diagrams.md</c> says what is kept. A type whose parser starts to use
/// <see cref="AnnotationReader"/> loses its entry in <see cref="WordsOf"/>. STM's own types have none.
/// </summary>
internal static class SharedAnnotations
{
	private const int Whole = 1 << AnnotationWords.Diagram;
	private const int Statement = 1 << AnnotationWords.FirstStatement;

	/// <summary>Reads the annotations of <paramref name="source"/> into <paramref name="document"/>, which its type's parser made of it.</summary>
	public static void Read(ReadOnlySpan<char> source, DiagramParseContext context, MermaidDocument document)
	{
		if (!AnnotationReader.HoldsAnnotation(source) || WordsOf(context.DiagramType) is not { } words)
		{
			return;
		}

		var reader = new AnnotationReader(source, default, context, words);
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
	}

	/// <summary>The words of a type, or <c>null</c> for one that reads its own annotations or takes none.</summary>
	/// <param name="diagramType">The id of mermaid.js's detector for the type.</param>
	internal static AnnotationWords? WordsOf(string diagramType) => diagramType switch
	{
		"info" => Of("An info diagram"),
		"flowchart-v2" or "flowchart-elk" => Of("A flowchart", Own("view", Whole)),
		"swimlane" => Of("A swimlane diagram"),
		"stateDiagram" => Of("A state diagram"),
		"classDiagram" => Of("A class diagram"),
		"er" => Of("An ER diagram", Own("about", Statement), Own("rows", Statement), Own("mark", Whole | Statement), Own("values", Statement), Own("group", Whole)),
		"requirement" => Of("A requirement diagram"),
		"block" => Of("A block diagram"),
		"c4" => Of("A C4 diagram"),
		"sequence" => Of("A sequence diagram", Own("about", Statement), Own("phase", Statement), Own("took", Statement), Own("wait", Statement), Own("fail", Statement), Own("retry", Statement), Own("ok", Statement)),
		"zenuml" => Of("A ZenUML diagram"),
		"pie" => Of("A pie chart"),
		"xychart" => Of("An XY chart", Own("target", Whole), Own("event", Whole), Own("callout", Statement)),
		"quadrantChart" => Of("A quadrant chart"),
		"treemap" => Of("A treemap", Own("view", Whole)),
		"sankey" => Of("A Sankey diagram"),
		"mindmap" => Of("A mindmap"),
		"packet" => Of("A packet diagram"),
		"architecture" => Of("An architecture diagram"),
		"venn" => Of("A Venn diagram"),
		"radar" => Of("A radar chart"),
		"journey" => Of("A user journey", Own("quote", Statement), Own("fix", Statement), Own("lane", Statement)),
		"timeline" => Of("A timeline"),
		"kanban" => Of("A kanban board"),
		"treeView" => Of("A tree view"),
		"usecase" => Of("A use case diagram"),
		"agentflow" => Of("An agent flow"),
		"gitGraph" => Of("A git graph", Own("about", Whole | Statement), Own("date", Statement)),
		"ishikawa" => Of("An Ishikawa diagram"),
		"railroad" or "railroadEbnf" or "railroadAbnf" or "railroadPeg" => Of("A railroad diagram"),
		"wardley" => Of("A Wardley map"),
		"cynefin" => Of("A Cynefin diagram"),
		"eventmodeling" => Of("An event model"),
		_ => null,
	};

	private static AnnotationWords Of(string subject, params AnnotationWord[] own) => new(subject, ["a statement"], own);

	/// <summary>A word of the type's own list, which the type's parser will check.</summary>
	private static AnnotationWord Own(string name, int places) => new(name, AnnotationValue.Unchecked, "", places, repeats: true);
}
