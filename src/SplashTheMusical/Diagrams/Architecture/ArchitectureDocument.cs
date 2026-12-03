namespace SplashTheMusical.Diagrams.Architecture;

/// <summary>
/// An architecture diagram: <c>architecture-beta</c>, then groups, services, junctions, edges, alignments, a title and
/// accessibility statements, as <c>packages/parser/src/language/architecture/architecture.langium</c> reads them.
/// <c>architectureDb.ts</c> adds the groups first, then the services, the junctions, the edges and the alignments, each
/// in source order, so the document keeps one list of each.
/// </summary>
public sealed class ArchitectureDocument : MermaidDocument
{
	public override string DiagramType => "architecture";

	/// <summary>
	/// The text of the last <c>title</c> statement, or <c>null</c> when there is none. An empty title draws no title, as
	/// when there is none.
	/// </summary>
	public string? DiagramTitle { get; set; }

	/// <summary>The <c>group</c> statements in source order.</summary>
	public List<ArchitectureGroup> Groups { get; init; } = [];

	/// <summary>The <c>service</c> statements in source order.</summary>
	public List<ArchitectureService> Services { get; init; } = [];

	/// <summary>The <c>junction</c> statements in source order.</summary>
	public List<ArchitectureJunction> Junctions { get; init; } = [];

	/// <summary>The edges in source order.</summary>
	public List<ArchitectureEdge> Edges { get; init; } = [];

	/// <summary>The <c>align</c> statements in source order.</summary>
	public List<ArchitectureAlignment> Alignments { get; init; } = [];
}

/// <summary>A <c>group id(icon)[title] in parent</c> statement.</summary>
/// <param name="id">The id, which no other group, service or junction has.</param>
public sealed class ArchitectureGroup(string id)
{
	public string Id { get; set; } = id;

	/// <summary>The icon name between the parentheses, such as <c>cloud</c> or <c>logos:aws</c>, or <c>null</c>.</summary>
	public string? Icon { get; set; }

	/// <summary>The title between the brackets, as <c>ArchitectureValueConverter</c> reads it, or <c>null</c>.</summary>
	public string? Title { get; set; }

	/// <summary>The id of the group named by <c>in</c>, which comes before this one in the source, or <c>null</c>.</summary>
	public string? Parent { get; set; }
}

/// <summary>A <c>service id(icon)[title] in parent</c> or <c>service id "text"[title] in parent</c> statement.</summary>
/// <param name="id">The id, which no other group, service or junction has.</param>
public sealed class ArchitectureService(string id)
{
	public string Id { get; set; } = id;

	/// <summary>The icon name between the parentheses, or <c>null</c>. A service has an icon or an icon text, not both.</summary>
	public string? Icon { get; set; }

	/// <summary>The text of the quoted string drawn in place of an icon, with its escapes read, or <c>null</c>.</summary>
	public string? IconText { get; set; }

	/// <summary>The title between the brackets, as <c>ArchitectureValueConverter</c> reads it, or <c>null</c>.</summary>
	public string? Title { get; set; }

	/// <summary>The id of the group named by <c>in</c>, or <c>null</c>.</summary>
	public string? Parent { get; set; }
}

/// <summary>A <c>junction id in parent</c> statement.</summary>
/// <param name="id">The id, which no other group, service or junction has.</param>
public sealed class ArchitectureJunction(string id)
{
	public string Id { get; set; } = id;

	/// <summary>The id of the group named by <c>in</c>, or <c>null</c>.</summary>
	public string? Parent { get; set; }
}

/// <summary>
/// An edge <c>lhsId{group}:lhsDir &lt;-[title]-&gt; rhsDir:rhsId{group}</c> between two services or junctions.
/// </summary>
public sealed class ArchitectureEdge(string lhsId, ArchitectureDirection lhsDir, string rhsId, ArchitectureDirection rhsDir)
{
	public string LhsId { get; set; } = lhsId;

	/// <summary>The side of the left-hand node the edge leaves from.</summary>
	public ArchitectureDirection LhsDir { get; set; } = lhsDir;

	/// <summary>Whether the edge has an arrowhead at the left-hand node, written <c>&lt;</c> or <c>&gt;</c> before the line.</summary>
	public bool LhsInto { get; set; }

	/// <summary>Whether the left-hand end is <c>{group}</c>, which ends the edge at the border of the node's group.</summary>
	public bool LhsGroup { get; set; }

	public string RhsId { get; set; } = rhsId;

	/// <summary>The side of the right-hand node the edge enters.</summary>
	public ArchitectureDirection RhsDir { get; set; } = rhsDir;

	/// <summary>Whether the edge has an arrowhead at the right-hand node, written <c>&lt;</c> or <c>&gt;</c> after the line.</summary>
	public bool RhsInto { get; set; }

	/// <summary>Whether the right-hand end is <c>{group}</c>.</summary>
	public bool RhsGroup { get; set; }

	/// <summary>The title of <c>-[title]-</c>, or <c>null</c> for <c>--</c>.</summary>
	public string? Title { get; set; }
}

/// <summary>The side of a node an edge meets, <c>ARROW_DIRECTION</c> of the grammar.</summary>
public enum ArchitectureDirection
{
	/// <summary><c>L</c>.</summary>
	Left,

	/// <summary><c>R</c>.</summary>
	Right,

	/// <summary><c>T</c>.</summary>
	Top,

	/// <summary><c>B</c>.</summary>
	Bottom,
}

/// <summary>An <c>align row a b</c> or <c>align column a b</c> statement, which <c>architectureDb.ts</c> keeps as a layout hint.</summary>
public sealed class ArchitectureAlignment(ArchitectureAlignmentDirection direction)
{
	public ArchitectureAlignmentDirection Direction { get; set; } = direction;

	/// <summary>The ids of two or more different services or junctions.</summary>
	public List<string> Members { get; init; } = [];
}

/// <summary>The direction of an <c>align</c> statement.</summary>
public enum ArchitectureAlignmentDirection
{
	/// <summary><c>row</c>.</summary>
	Row,

	/// <summary><c>column</c>.</summary>
	Column,
}
