namespace SplashTheMusical.Diagrams.TreeView;

/// <summary>
/// A tree view: <c>treeView-beta</c>, a title and accessibility statements, then one row per node, as
/// <c>packages/parser/src/language/treeView/treeView.langium</c> reads them. The rows' indentation, or the box-drawing
/// prefixes that <c>boxDrawingPreprocessor.ts</c> turns into indentation, give the tree, as <c>addNode</c> in
/// <c>packages/mermaid/src/diagrams/treeView/db.ts</c> builds it. Text keeps entity codes such as <c>#quot;</c> and HTML
/// as written.
/// </summary>
public sealed class TreeViewDocument : MermaidDocument
{
	public override string DiagramType => "treeView";

	/// <summary>
	/// The text of the last <c>title</c> statement, or <c>null</c> when there is none. The tree view renderer draws no
	/// title.
	/// </summary>
	public string? DiagramTitle { get; set; }

	/// <summary>The nodes at the top of the tree, which the db keeps as the children of its root <c>/</c>, in source order.</summary>
	public List<TreeViewNode> Nodes { get; init; } = [];
}

/// <summary>Whether a node is a file or a directory, which the db calls its <c>nodeType</c>.</summary>
public enum TreeViewNodeType
{
	/// <summary>A name without a <c>/</c> at its end.</summary>
	File,

	/// <summary>A name with a <c>/</c> at its end, which the db takes off.</summary>
	Directory,
}

/// <summary>A row of a tree view with the rows below it, in source order.</summary>
/// <param name="name">The name, without the quotes of a quoted name and without the <c>/</c> of a directory.</param>
/// <param name="nodeType">Whether the row names a file or a directory.</param>
public sealed class TreeViewNode(string name, TreeViewNodeType nodeType = TreeViewNodeType.File)
{
	public string Name { get; set; } = name;

	public TreeViewNodeType NodeType { get; set; } = nodeType;

	/// <summary>The class of <c>:::class</c>, which the renderer adds to the label's classes, or <c>null</c>. The last one the row gives.</summary>
	public string? CssClass { get; set; }

	/// <summary>
	/// The icon of <c>icon(…)</c>: an Iconify reference such as <c>logos:react</c>, a name of the default pack, or
	/// <c>none</c>, which <c>icon()</c> also gives and which draws no icon. <c>null</c> when the row has none, which
	/// leaves the icon to the config. The last one the row gives.
	/// </summary>
	public string? Icon { get; set; }

	/// <summary>
	/// The text after <c>##</c>, trimmed, or <c>null</c> when the row has none or it is empty. The db keeps it after
	/// <c>sanitizeText</c>, which the renderer applies when it draws it.
	/// </summary>
	public string? Description { get; set; }

	/// <summary>The annotations above the row, such as <c>%% @note Made once a day</c>, in source order. A write puts them above it again.</summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];

	public List<TreeViewNode> Children { get; init; } = [];
}
