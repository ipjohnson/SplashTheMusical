namespace SplashTheMusical.Diagrams.Mindmap;

/// <summary>
/// A mindmap: the tree of nodes <c>mindmap.jison</c> and <c>mindmapDb.ts</c> build from the source's indentation. Text
/// keeps entity codes such as <c>#quot;</c> and HTML as written.
/// </summary>
public sealed class MindmapDocument : MermaidDocument
{
	public override string DiagramType => "mindmap";

	/// <summary>The first node, or <c>null</c> for a mindmap without nodes, which mermaid.js draws empty.</summary>
	public MindmapNode? Root { get; set; }
}

/// <summary>The shape of a node, which mermaid.js's db calls its type, from the brackets around its label.</summary>
public enum MindmapShape
{
	/// <summary>A label without brackets, or one that opens with <c>(-</c> or <c>-)</c>.</summary>
	Default,

	/// <summary><c>(label)</c>.</summary>
	RoundedRect,

	/// <summary><c>[label]</c>.</summary>
	Rect,

	/// <summary><c>((label))</c>.</summary>
	Circle,

	/// <summary><c>)label(</c>.</summary>
	Cloud,

	/// <summary><c>))label((</c>.</summary>
	Bang,

	/// <summary><c>{{label}}</c>.</summary>
	Hexagon,
}

/// <summary>
/// A node of a mindmap with its children, in source order. The db's parent of a node is the last node before it with a
/// smaller level.
/// </summary>
public sealed class MindmapNode
{
	/// <param name="label">The text mermaid.js shows.</param>
	/// <param name="shape">The shape.</param>
	/// <param name="id">The id written before the brackets, or <c>null</c> for one that is the label.</param>
	public MindmapNode(string label, MindmapShape shape = MindmapShape.Default, string? id = null)
	{
		ArgumentException.ThrowIfNullOrEmpty(label);
		Label = label;
		Shape = shape;
		Id = id ?? label;
	}

	/// <summary>
	/// The id written before the brackets. A node written without one, such as <c>[label]</c> or a bare label, has
	/// its label as its id. mermaid.js keeps it as the node's <c>nodeId</c> and draws nothing from it.
	/// </summary>
	public string Id { get; }

	/// <summary>The label, without the brackets and without the quotes or backticks of a quoted label.</summary>
	public string Label { get; }

	public MindmapShape Shape { get; }

	/// <summary>
	/// The node's indentation less the root's, which mermaid.js calls its level and gives the edges to the node's
	/// children as the class <c>edge-depth-&lt;level + 1&gt;</c>. The root's is 0. <c>null</c> is two more than the
	/// parent's, which is how the writer indents it.
	/// </summary>
	public int? Level { get; set; }

	/// <summary>The classes of <c>::icon(…)</c>, such as <c>fa fa-book</c>, or <c>null</c>. The last one the source gives.</summary>
	public string? Icon { get; set; }

	/// <summary>The text after <c>:::</c>, which mermaid.js adds to the node's classes, or <c>null</c>. The last one the source gives.</summary>
	public string? Class { get; set; }

	/// <summary>
	/// The annotations above the node, such as <c>%% @note Made once a day</c>, and above its <c>::icon()</c> and
	/// <c>:::</c> lines, in source order. A write puts them all above the node.
	/// </summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];

	public List<MindmapNode> Children { get; init; } = [];
}
