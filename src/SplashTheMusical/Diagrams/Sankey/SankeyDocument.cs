namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>
/// A sankey diagram: the header and the records <c>sankey.jison</c> parses, one link each, in source order. A node is
/// named by the text of a link's source or target field as the grammar's action gives it to the db: trimmed, with
/// <c>""</c> read as <c>"</c>. The db sanitizes that text into the node's id, so two texts can name one node.
/// </summary>
public sealed class SankeyDocument : MermaidDocument
{
	public override string DiagramType => "sankey";

	/// <summary>Whether the header is <c>sankey-beta</c> rather than <c>sankey</c>.</summary>
	public bool Beta { get; set; }

	/// <summary>The links, in source order. The grammar needs one.</summary>
	public List<SankeyLink> Links { get; init; } = [];
}

/// <summary>
/// One record: the source and target fields' text, and the value field as JavaScript's <c>parseFloat</c> reads it,
/// which is <see cref="double.NaN"/> when the field starts with no number.
/// </summary>
public readonly record struct SankeyLink(string Source, string Target, double Value);
