namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// A treemap: <c>treemap</c> or <c>treemap-beta</c>, then rows of sections and leaves, <c>classDef</c> statements, a
/// title and accessibility statements, as <c>packages/parser/src/language/treemap/treemap.langium</c> reads them. The
/// rows' indentation gives the tree, as <c>buildHierarchy</c> in <c>packages/mermaid/src/diagrams/treemap/utils.ts</c>
/// builds it.
/// </summary>
public sealed class TreemapDocument : MermaidDocument
{
	public override string DiagramType => "treemap";

	/// <summary>Whether the source names the diagram <c>treemap-beta</c> rather than <c>treemap</c>.</summary>
	public bool Beta { get; set; }

	/// <summary>
	/// The text of the last <c>title</c> statement, or <c>null</c> when there is none. The treemap renderer draws no
	/// title.
	/// </summary>
	public string? DiagramTitle { get; set; }

	/// <summary>The nodes at the top of the tree, in source order.</summary>
	public List<TreemapNode> Nodes { get; init; } = [];

	/// <summary>
	/// The <c>classDef</c> statements in source order, wherever the source has them. Statements of the same name add
	/// their styles to the class, in this order.
	/// </summary>
	public List<TreemapClassDef> ClassDefs { get; init; } = [];
}

/// <summary>
/// A section, which holds other nodes, or a leaf, which holds a value. <c>"name"</c> is a section and
/// <c>"name": value</c> a leaf, each with <c>:::class</c> if given.
/// </summary>
/// <param name="name">The text between the quotes, which has no escapes.</param>
/// <param name="value">The leaf's value, or <c>null</c> for a section.</param>
public sealed class TreemapNode(string name, double? value = null)
{
	public string Name { get; set; } = name;

	/// <summary>
	/// The leaf's value, or <c>null</c> for a section. A value is read as JavaScript's <c>parseFloat</c> reads its digits
	/// without the commas, so it is never negative and is NaN for <c>.</c>.
	/// </summary>
	public double? Value { get; set; } = value;

	/// <summary>The class <c>:::class</c> names, or <c>null</c>.</summary>
	public string? ClassName { get; set; }

	/// <summary>The nodes indented below a section, in source order. A leaf has none.</summary>
	public List<TreemapNode> Children { get; init; } = [];
}

/// <summary>A <c>classDef name styles</c> statement.</summary>
/// <param name="name">The class name, of two or more letters, digits and underscores.</param>
/// <param name="styles">The text after the name, up to a <c>;</c> or the line's end, or empty for none.</param>
public sealed class TreemapClassDef(string name, string styles)
{
	public string Name { get; set; } = name;

	public string Styles { get; set; } = styles;
}
