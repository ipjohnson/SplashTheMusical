namespace SplashTheMusical.Diagrams.Kanban;

/// <summary>
/// A kanban diagram: the nodes <c>kanban.jison</c> reads, in source order, each with the indentation it has.
/// mermaid.js's <c>kanbanDb.ts</c> makes the first node's indentation the column level: a node at that level is a
/// column, and any other node is a card of the last column before it. <see cref="KanbanData"/> runs that rule. Text is
/// what the grammar gives the db, with entity codes such as <c>#quot;</c> as written.
/// </summary>
public sealed class KanbanDocument : MermaidDocument
{
	public override string DiagramType => "kanban";

	public List<KanbanNode> Nodes { get; init; } = [];
}

/// <summary>
/// The shape <c>getType</c> in <c>kanbanDb.ts</c> gives a node from its delimiters. The db uses it only for the padding
/// of a node, which the kanban renderer does not read.
/// </summary>
public enum KanbanNodeShape
{
	/// <summary>No delimiters, or <c>(-text)</c> and <c>-)text)</c>.</summary>
	Default,

	/// <summary><c>(text)</c>.</summary>
	RoundedRect,

	/// <summary><c>[text]</c>.</summary>
	Rect,

	/// <summary><c>((text))</c>.</summary>
	Circle,

	/// <summary><c>)text(</c>, or <c>(text</c> closed by anything but <c>)</c>.</summary>
	Cloud,

	/// <summary><c>))text((</c>.</summary>
	Bang,

	/// <summary><c>{{text}}</c>.</summary>
	Hexagon,
}

/// <summary>
/// A node: <c>id</c>, <c>id[text]</c> or <c>[text]</c> with the delimiters of its <see cref="Shape"/>, an optional
/// <c>@{ }</c> block, and the <c>::icon()</c> and <c>:::class</c> lines after it.
/// </summary>
public sealed class KanbanNode
{
	/// <param name="indent">The number of space characters before the node on its line.</param>
	/// <param name="id">The id as written, or <c>null</c> for <c>[text]</c>, whose id is its text.</param>
	/// <param name="description">The text between the delimiters, or <c>null</c> for a node without them, whose text is its id.</param>
	public KanbanNode(int indent, string? id, string? description = null)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(indent);
		if (id is null && description is null)
		{
			throw new ArgumentException("A kanban node has an id, a description or both.", nameof(id));
		}

		Indent = indent;
		Id = id;
		Description = description;
	}

	/// <summary>
	/// The length of the run of space characters before the node, which <c>addNode</c> takes as its level. A node at
	/// the start of a line has 0.
	/// </summary>
	public int Indent { get; }

	public string? Id { get; }

	public string? Description { get; }

	/// <summary>The shape of the delimiters around <see cref="Description"/>. A node without a description has <see cref="KanbanNodeShape.Default"/>.</summary>
	public KanbanNodeShape Shape { get; init; }

	/// <summary>The keys of the node's <c>@{ }</c> block that <c>addNode</c> reads, or <c>null</c> when it has none.</summary>
	public KanbanMetadata? Metadata { get; set; }

	/// <summary>The text of the last <c>::icon(text)</c> line after the node, or <c>null</c>. It replaces the block's icon.</summary>
	public string? Icon { get; set; }

	/// <summary>The text of the last <c>:::classes</c> line after the node, or <c>null</c>.</summary>
	public string? CssClasses { get; set; }

	/// <summary>
	/// The annotations above the node, such as <c>%% @note Made once a day</c>, and above its <c>::icon()</c> and
	/// <c>:::</c> lines, in source order. A write puts them all above the node.
	/// </summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];
}

/// <summary>
/// The keys of a <c>@{ }</c> block that <c>addNode</c> reads, each as JavaScript's <c>String</c> gives it, or <c>null</c>
/// where the key is missing or its value is falsy. The block's <c>shape</c> is checked and then ignored, as are other
/// keys.
/// </summary>
public sealed class KanbanMetadata
{
	/// <summary>The text that replaces the node's text, which still gives the id of a <c>[text]</c> node.</summary>
	public string? Label { get; init; }

	public string? Icon { get; init; }

	public string? Assigned { get; init; }

	public string? Ticket { get; init; }

	/// <summary>The priority, which the renderer colours when it is <c>Very High</c>, <c>High</c>, <c>Low</c> or <c>Very Low</c>.</summary>
	public string? Priority { get; init; }
}
