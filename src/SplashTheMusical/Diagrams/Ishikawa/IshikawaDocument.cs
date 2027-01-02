namespace SplashTheMusical.Diagrams.Ishikawa;

/// <summary>
/// An Ishikawa diagram: <c>ishikawa-beta</c> or <c>ishikawa</c>, then one line per node, as
/// <c>packages/mermaid/src/diagrams/ishikawa/parser/ishikawa.jison</c> reads them. The first line is the root, the
/// effect at the diagram's head, and the lines after it are its causes, nested by their indentation as <c>addNode</c>
/// in <c>ishikawaDb.ts</c> nests them. Text keeps entity codes such as <c>#quot;</c> and HTML as written. The db keeps it
/// after <c>sanitizeText</c>, which the renderer applies when it draws it.
/// </summary>
public sealed class IshikawaDocument : MermaidDocument
{
	public override string DiagramType => "ishikawa";

	/// <summary>
	/// The effect, the first line after the keyword, with its causes. <c>null</c> when the source has no line of text,
	/// which mermaid.js accepts and draws as an empty diagram. The db also sets the root's text as the diagram's title.
	/// </summary>
	public IshikawaNode? Root { get; set; }
}

/// <summary>A line of an Ishikawa diagram with the causes below it, in source order.</summary>
/// <param name="text">The line's text without the space at its start and its end.</param>
public sealed class IshikawaNode(string text)
{
	public string Text { get; set; } = text;

	/// <summary>The annotations above the line, such as <c>%% @note Made once a day</c>, in source order. A write puts them above it again.</summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];

	public List<IshikawaNode> Children { get; init; } = [];
}
