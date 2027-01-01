namespace SplashTheMusical.Diagrams;

/// <summary>
/// A graph layout a diagram's <c>layout</c> config names. When an engine registered with <see cref="Mermaid"/> answers to
/// the resolved <c>layout</c>, the flowchart, state, class, ER and requirement modules lay the diagram out with it, and
/// STM draws the result with its own shapes, markers, labels and looks. An engine named <c>dagre</c>, <c>elk</c> or
/// <c>dread</c> replaces STM's built-in engine of that name.
/// </summary>
/// <remarks>An implementation is stateless and thread safe.</remarks>
public interface ILayoutEngine
{
	/// <summary>The <c>layout</c> name the engine answers to.</summary>
	string Name { get; }

	/// <summary>
	/// Places the nodes and groups of <paramref name="graph"/>, routes its edges and places their labels, writing the
	/// results into it. Every value it writes is finite, or the render throws <see cref="InvalidOperationException"/>.
	/// </summary>
	/// <param name="graph">The graph to lay out. Its sizes are measured, and its coordinates are the engine's to choose.</param>
	/// <param name="cancellationToken">
	/// The token of the render, cancelled too when <see cref="ResourceLimits.RenderDeadline"/> passes. The engine throws
	/// <see cref="OperationCanceledException"/> when it is cancelled.
	/// </param>
	void Layout(LayoutGraph graph, CancellationToken cancellationToken = default);
}

/// <summary>The direction ranks follow each other in, as mermaid's <c>TB</c>, <c>BT</c>, <c>LR</c> and <c>RL</c>.</summary>
public enum LayoutDirection
{
	TopToBottom,
	BottomToTop,
	LeftToRight,
	RightToLeft,
}

/// <summary>
/// A graph for an <see cref="ILayoutEngine"/>. Nodes, groups and edges are referred to by their index in
/// <see cref="Nodes"/>, <see cref="Groups"/> and <see cref="Edges"/>, which keep the diagram's order. Every coordinate
/// the engine writes is in one space, whose origin it chooses.
/// </summary>
public sealed class LayoutGraph
{
	public LayoutDirection Direction { get; init; }

	/// <summary>The space between two nodes of a rank, from the diagram type's <c>nodeSpacing</c>.</summary>
	public double NodeSpacing { get; init; } = 50;

	/// <summary>The space between two ranks, from the diagram type's <c>rankSpacing</c>.</summary>
	public double RankSpacing { get; init; } = 50;

	public List<LayoutNode> Nodes { get; init; } = [];

	/// <summary>The groups, such as subgraphs and composite states, each before the groups it holds.</summary>
	public List<LayoutGroup> Groups { get; init; } = [];

	public List<LayoutEdge> Edges { get; init; } = [];

	/// <summary>
	/// Pairs of nodes that share a rank, the first before the second. STM gives the entry nodes that
	/// <c>elk.keepEntryNodeOnTop</c> puts on a graph's first rank.
	/// </summary>
	public List<LayoutNodePair> SameRank { get; init; } = [];

	/// <summary>Where edges meet their nodes, for <see cref="DreadLayoutEngine"/>, or <c>null</c> where the engine chooses every place.</summary>
	internal LayoutPorts? Ports { get; init; }

	/// <summary>The width of the laid out graph, which the engine sets.</summary>
	public double Width { get; set; }

	/// <summary>The height of the laid out graph, which the engine sets.</summary>
	public double Height { get; set; }
}

/// <summary>
/// The ends of edges that a diagram holds at a place of their node, and the room it keeps beside a node for them.
/// "Across" is across the flow around the node: to the right where ranks follow each other down or up, and down where
/// they follow each other to a side.
/// </summary>
internal sealed class LayoutPorts
{
	public LayoutPorts(int nodes, int edges)
	{
		RoomBefore = new double[nodes];
		RoomAfter = new double[nodes];
		SourceAt = new double[edges];
		TargetAt = new double[edges];
		Array.Fill(SourceAt, double.NaN);
		Array.Fill(TargetAt, double.NaN);
	}

	/// <summary>The room kept clear at the left of each node, or above it where the flow is to a side.</summary>
	public double[] RoomBefore { get; }

	/// <summary>The room kept clear at the right of each node, or below it.</summary>
	public double[] RoomAfter { get; }

	/// <summary>How far across from its source's middle each edge starts, or NaN for a place the engine chooses. It may lie in the room beside the node.</summary>
	public double[] SourceAt { get; }

	/// <summary>How far across from its target's middle each edge ends, or NaN.</summary>
	public double[] TargetAt { get; }
}

/// <summary>A node of a <see cref="LayoutGraph"/>. The engine sets <see cref="X"/> and <see cref="Y"/>, the node's centre.</summary>
public sealed class LayoutNode
{
	/// <summary>The node's id in the diagram.</summary>
	public required string Id { get; init; }

	public required double Width { get; init; }

	public required double Height { get; init; }

	/// <summary>The index of the group that holds the node, or -1.</summary>
	public int Group { get; init; } = -1;

	/// <summary>
	/// The node's outline as a polygon around its centre, for an engine that slides edge ends onto it, or <c>null</c> when
	/// the outline is the node's box. STM clips each edge at the outline when it draws it.
	/// </summary>
	public IReadOnlyList<LayoutPoint>? Outline { get; init; }

	/// <summary>
	/// The place the author declared the node in among the diagram's nodes, or -1 when STM does not give it. A node that
	/// stands for a collapsed group has the place of the first node the group holds.
	/// </summary>
	internal int Declared { get; set; } = -1;

	public double X { get; set; }

	public double Y { get; set; }
}

/// <summary>
/// A group of a <see cref="LayoutGraph"/>, such as a subgraph: a frame around its members with its title above them.
/// The engine sets <see cref="X"/>, <see cref="Y"/>, <see cref="Width"/> and <see cref="Height"/>, the box of the frame
/// by its centre.
/// </summary>
public sealed class LayoutGroup
{
	/// <summary>The group's id in the diagram.</summary>
	public required string Id { get; init; }

	/// <summary>The index of the group that holds this one, or -1.</summary>
	public int Group { get; init; } = -1;

	/// <summary>The indexes of the nodes the group holds directly.</summary>
	public List<int> Nodes { get; init; } = [];

	/// <summary>The indexes of the groups the group holds directly.</summary>
	public List<int> Groups { get; init; } = [];

	/// <summary>The width of the title STM draws at the top of the frame, or 0 when it draws none.</summary>
	public double LabelWidth { get; init; }

	/// <summary>The height of the title.</summary>
	public double LabelHeight { get; init; }

	/// <summary>The space mermaid leaves between the frame and its members.</summary>
	public double Padding { get; init; }

	/// <summary>The direction of the group's own ranks when the diagram gives it one, such as a subgraph's <c>direction</c>.</summary>
	public LayoutDirection? Direction { get; init; }

	public double X { get; set; }

	public double Y { get; set; }

	public double Width { get; set; }

	public double Height { get; set; }
}

/// <summary>
/// An edge of a <see cref="LayoutGraph"/>, from its source to its target. Each end is a node, or a group when the
/// diagram draws the edge to the group's border. The engine fills <see cref="Points"/> and places <see cref="Labels"/>.
/// </summary>
public sealed class LayoutEdge
{
	/// <summary>The edge's id in the diagram.</summary>
	public required string Id { get; init; }

	/// <summary>The index of the node the edge leaves, or -1 when it leaves <see cref="SourceGroup"/>.</summary>
	public int Source { get; init; } = -1;

	/// <summary>The index of the node the edge enters, or -1 when it enters <see cref="TargetGroup"/>.</summary>
	public int Target { get; init; } = -1;

	/// <summary>The index of the group whose border the edge leaves, or -1 when it leaves <see cref="Source"/>.</summary>
	public int SourceGroup { get; init; } = -1;

	/// <summary>The index of the group whose border the edge enters, or -1 when it enters <see cref="Target"/>.</summary>
	public int TargetGroup { get; init; } = -1;

	/// <summary>The least number of ranks between the ends, such as 2 for a flowchart's <c>---&gt;</c>.</summary>
	public double MinLength { get; init; } = 1;

	/// <summary>Whether STM draws no line for the edge, such as for a flowchart's <c>~~~</c>.</summary>
	public bool Invisible { get; init; }

	/// <summary>The edge's line style as STM draws it, which <see cref="LayoutLine"/> names.</summary>
	internal int Line { get; init; }

	/// <summary>The place the author declared the edge in among the diagram's edges, or -1 when STM does not give it.</summary>
	internal int Declared { get; init; } = -1;

	/// <summary>How far along the route, back from the source, the marker STM draws at the source reaches, or 0.</summary>
	internal double SourceMarker { get; init; }

	/// <summary>How far along the route, back from the target, the marker STM draws at the target reaches, or 0.</summary>
	internal double TargetMarker { get; init; }

	/// <summary>The edge's labels: its centre label first, and labels at its head and tail, such as a class relation's multiplicity.</summary>
	public List<LayoutLabel> Labels { get; init; } = [];

	/// <summary>
	/// The route from the source to the target, which the engine fills, from centre to centre or from border to border.
	/// STM leaves out the points at its start inside the source's box and at its end inside the target's box, draws the
	/// rest from the source's centre to the target's centre, and clips it at the ends' outlines. An empty route is drawn
	/// straight.
	/// </summary>
	public List<LayoutPoint> Points { get; init; } = [];
}

/// <summary>A label of a <see cref="LayoutEdge"/>, measured. The engine sets <see cref="X"/> and <see cref="Y"/>, its centre.</summary>
public sealed class LayoutLabel
{
	public LayoutLabelPlacement Placement { get; init; }

	public required double Width { get; init; }

	public required double Height { get; init; }

	public double X { get; set; }

	public double Y { get; set; }
}

/// <summary>Where along its edge a <see cref="LayoutLabel"/> belongs.</summary>
public enum LayoutLabelPlacement
{
	Center,
	Head,
	Tail,
}

/// <summary>The values of <see cref="LayoutEdge.Line"/>, by the pattern and weight STM draws an edge's line with.</summary>
internal static class LayoutLine
{
	public const int Solid = 0;

	public const int Thick = 1;

	public const int Dotted = 2;

	public const int Dashed = 3;

	public const int Invisible = 4;
}

public readonly record struct LayoutPoint(double X, double Y);

/// <summary>Two nodes of a <see cref="LayoutGraph"/>, by index.</summary>
public readonly record struct LayoutNodePair(int First, int Second);
