namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// A diagram of nodes, groups and edges as the engine takes it and gives it back, in the plane. An edge's ends name
/// an item: a node by its place among the nodes, and a group by the number of nodes plus its place among the groups.
/// </summary>
/// <remarks>
/// It holds what <c>LayoutGraph</c> and <c>LayoutModel</c> of <c>@mermaid-js/core</c> 13.0.0, MIT, hold for the
/// <c>layered</c> engine, as arrays, without a port an author names for an end, a width to fit and the character grid.
/// </remarks>
internal sealed class DreadDiagram
{
	public DreadDiagram(int nodes, int groups, int edges)
		: this(nodes, groups, edges, null)
	{
	}

	/// <summary>
	/// A diagram whose arrays and routes come from <paramref name="arena"/>, which the caller has reset for this
	/// layout. <see cref="DreadDiagramLayout.Run"/> then goes on in that arena, so the diagram may be read until the
	/// arena is next reset.
	/// </summary>
	public DreadDiagram(int nodes, int groups, int edges, DreadArena? arena)
	{
		Pooled = arena is not null;
		NodeCount = nodes;
		GroupCount = groups;
		EdgeCount = edges;
		NodeWidth = Doubles(arena, nodes);
		NodeHeight = Doubles(arena, nodes);
		NodeParent = Ints(arena, nodes);
		NodeSpan = Doubles(arena, nodes);
		NodeSpanSideways = Doubles(arena, nodes);
		NodeX = Doubles(arena, nodes);
		NodeY = Doubles(arena, nodes);
		for (var i = 0; i < nodes; i++)
		{
			NodeParent[i] = -1;
			NodeSpan[i] = double.NaN;
			NodeSpanSideways[i] = double.NaN;
		}

		GroupParent = Ints(arena, groups);
		GroupDirection = Ints(arena, groups);
		GroupPadTop = Doubles(arena, groups);
		GroupPadRight = Doubles(arena, groups);
		GroupPadBottom = Doubles(arena, groups);
		GroupPadLeft = Doubles(arena, groups);
		GroupTitleWidth = Doubles(arena, groups);
		GroupTitleHeight = Doubles(arena, groups);
		GroupTitleLow = Bools(arena, groups);
		GroupTitleSide = Ints(arena, groups);
		GroupX = Doubles(arena, groups);
		GroupY = Doubles(arena, groups);
		GroupWidth = Doubles(arena, groups);
		GroupHeight = Doubles(arena, groups);
		GroupTitleX = Doubles(arena, groups);
		GroupTitleY = Doubles(arena, groups);
		for (var i = 0; i < groups; i++)
		{
			GroupParent[i] = -1;
			GroupDirection[i] = DreadDirection.None;
		}

		EdgeSource = Ints(arena, edges);
		EdgeTarget = Ints(arena, edges);
		EdgeMinLen = Doubles(arena, edges);
		EdgeLabelWidth = Doubles(arena, edges);
		EdgeLabelHeight = Doubles(arena, edges);
		EdgeHeads = Ints(arena, edges);
		EdgeSourceShared = Bools(arena, edges);
		EdgeTargetShared = Bools(arena, edges);
		EdgeStartLabelWidth = Doubles(arena, edges);
		EdgeStartLabelHeight = Doubles(arena, edges);
		EdgeEndLabelWidth = Doubles(arena, edges);
		EdgeEndLabelHeight = Doubles(arena, edges);
		EdgeStartMarker = Doubles(arena, edges);
		EdgeEndMarker = Doubles(arena, edges);
		EdgeStartMarkerWidth = Doubles(arena, edges);
		EdgeEndMarkerWidth = Doubles(arena, edges);
		EdgeStartLabelX = Doubles(arena, edges);
		EdgeStartLabelY = Doubles(arena, edges);
		EdgeEndLabelX = Doubles(arena, edges);
		EdgeEndLabelY = Doubles(arena, edges);
		EdgeRoute = new DreadRoute[edges];
		EdgeSourceSide = Ints(arena, edges);
		EdgeTargetSide = Ints(arena, edges);
		EdgeLabelX = Doubles(arena, edges);
		EdgeLabelY = Doubles(arena, edges);
		for (var i = 0; i < edges; i++)
		{
			EdgeMinLen[i] = 1;
			EdgeHeads[i] = 1;
			EdgeRoute[i] = arena is null ? new DreadRoute() : arena.Route();
		}
	}

	private static double[] Doubles(DreadArena? arena, int count) => arena is null ? new double[count] : arena.Doubles(count);

	private static int[] Ints(DreadArena? arena, int count) => arena is null ? new int[count] : arena.Ints(count);

	private static bool[] Bools(DreadArena? arena, int count) => arena is null ? new bool[count] : arena.Bools(count);

	/// <summary>Whether the diagram's arrays are of the arena of the scratch it is laid out with.</summary>
	public bool Pooled { get; }

	public int NodeCount { get; }

	public int GroupCount { get; }

	public int EdgeCount { get; }

	/// <summary>The <see cref="DreadDirection"/> the diagram's ranks run.</summary>
	public int Direction { get; set; }

	public double NodeSpacing { get; set; } = 50;

	public double RankSpacing { get; set; } = 50;

	public double EdgeSpacing { get; set; } = 20;

	/// <summary>The margin round the drawing.</summary>
	public double Padding { get; set; }

	/// <summary>How edges are drawn: <see cref="DreadCrossings.Curved"/>, <see cref="DreadCrossings.Stepped"/> or <see cref="DreadCrossings.Linear"/>.</summary>
	public int Routing { get; set; }

	/// <summary>The room the marker at the target of an edge takes.</summary>
	public double HeadRoom { get; set; }

	/// <summary>Whether a parent is moved to the middle of its children, which pele does not do.</summary>
	public bool Centre { get; set; }

	/// <summary>Whether the ends that share out a side settle where the most of them are in line with their edges, which pele does not do.</summary>
	public bool EndsInLine { get; set; }

	/// <summary>Whether a level takes a one-sided layout where that is a fifth smaller and costs no straight edge, which pele does not do.</summary>
	public bool Narrow { get; set; }

	/// <summary>Whether the parts of a level that no edge joins are placed alone and set against each other's outlines, which pele does not do.</summary>
	public bool Pack { get; set; }

	/// <summary>
	/// Whether each level's order is decided on its own members alone, each taken as one box of no size joined by one
	/// line to each neighbour, so the order is the same whatever a group holds and whether it is drawn open or as one
	/// node.
	/// </summary>
	public bool Levels { get; set; }

	/// <summary>
	/// Whether a route of right angles has the segments that lean by under a pixel, where its parts meet on a group's
	/// frame, made level or upright. mermaid 13 leaves them.
	/// </summary>
	public bool Square { get; set; }

	/// <summary>Whether a level with a held end is laid out without the pull towards held ends too, and keeps the better, which mermaid 13 does not do.</summary>
	public bool ChoosePull { get; set; }

	/// <summary>The room every group's box keeps clear round its frame in the level that holds it, beyond the spacing of nodes and ranks.</summary>
	public double GroupMargin { get; set; }

	public DreadMetrics Metrics { get; set; } = new();

	public double[] NodeWidth { get; }

	public double[] NodeHeight { get; }

	/// <summary>The group each node is in, by its place among the groups, or -1.</summary>
	public int[] NodeParent { get; }

	/// <summary>How much of the side its edges meet may be shared out between them where the ranks round the node run down or up, or NaN for the side less a corner at each end.</summary>
	public double[] NodeSpan { get; }

	/// <summary>The same where the ranks round the node run across.</summary>
	public double[] NodeSpanSideways { get; }

	/// <summary>The ends that the caller holds at a place of their node, or null for none.</summary>
	public DreadHeldEnds? Held { get; set; }

	/// <summary>The middle of each node, which the layout writes.</summary>
	public double[] NodeX { get; }

	public double[] NodeY { get; }

	/// <summary>The group each group is in, or -1.</summary>
	public int[] GroupParent { get; }

	/// <summary>The direction a group names for its members, or <see cref="DreadDirection.None"/>.</summary>
	public int[] GroupDirection { get; }

	public double[] GroupPadTop { get; }

	public double[] GroupPadRight { get; }

	public double[] GroupPadBottom { get; }

	public double[] GroupPadLeft { get; }

	/// <summary>The size of each group's title, or 0 for none.</summary>
	public double[] GroupTitleWidth { get; }

	public double[] GroupTitleHeight { get; }

	/// <summary>Whether the title is below the members.</summary>
	public bool[] GroupTitleLow { get; }

	/// <summary>-1 for a title at the left, 1 for one at the right and 0 for one in the middle.</summary>
	public int[] GroupTitleSide { get; }

	/// <summary>The middle and size of each group's box, which the layout writes.</summary>
	public double[] GroupX { get; }

	public double[] GroupY { get; }

	public double[] GroupWidth { get; }

	public double[] GroupHeight { get; }

	/// <summary>The middle of each group's title, which the layout writes.</summary>
	public double[] GroupTitleX { get; }

	public double[] GroupTitleY { get; }

	public int[] EdgeSource { get; }

	public int[] EdgeTarget { get; }

	public double[] EdgeMinLen { get; }

	public double[] EdgeLabelWidth { get; }

	public double[] EdgeLabelHeight { get; }

	/// <summary>The ends with an arrowhead: 1 the target, 2 the source, 3 both and 0 neither.</summary>
	public int[] EdgeHeads { get; }

	/// <summary>
	/// Whether the edge leaves the middle of its source's side with the other edges that do, so that they run as one
	/// line until they part. pele gives each end a place of its own while the side has room.
	/// </summary>
	public bool[] EdgeSourceShared { get; }

	/// <summary>Whether the edge enters the middle of its target's side with the other edges that do.</summary>
	public bool[] EdgeTargetShared { get; }

	/// <summary>The size of the label at each edge's source end, or 0 for none.</summary>
	public double[] EdgeStartLabelWidth { get; }

	public double[] EdgeStartLabelHeight { get; }

	public double[] EdgeEndLabelWidth { get; }

	public double[] EdgeEndLabelHeight { get; }

	/// <summary>The length of the marker at each edge's source end, or 0.</summary>
	public double[] EdgeStartMarker { get; }

	public double[] EdgeEndMarker { get; }

	/// <summary>The width of the marker at each edge's source end across its line, or 0.</summary>
	public double[] EdgeStartMarkerWidth { get; }

	public double[] EdgeEndMarkerWidth { get; }

	/// <summary>The middle of the label at each edge's source end, which the layout writes.</summary>
	public double[] EdgeStartLabelX { get; }

	public double[] EdgeStartLabelY { get; }

	public double[] EdgeEndLabelX { get; }

	public double[] EdgeEndLabelY { get; }

	/// <summary>Each edge's route as x, y and axis, where the axis is 1 for a point of a part that runs across and 0 for one that runs down. The layout writes it.</summary>
	public DreadRoute[] EdgeRoute { get; }

	/// <summary>The side of its source each edge leaves, as a side of <see cref="DreadDirection"/>, which the layout writes.</summary>
	public int[] EdgeSourceSide { get; }

	public int[] EdgeTargetSide { get; }

	/// <summary>The middle of each edge's label, which the layout writes.</summary>
	public double[] EdgeLabelX { get; }

	public double[] EdgeLabelY { get; }

	/// <summary>The size of the drawing with its margin, which the layout writes.</summary>
	public double Width { get; set; }

	public double Height { get; set; }
}

/// <summary>
/// The ends of edges that the caller holds at a place of their node, and the room beside each node that is kept clear
/// for them. Each is measured across the flow round the node.
/// </summary>
/// <remarks>It stands in for the port an author names for an end in mermaid 13, and the room beside a node is ours.</remarks>
internal sealed class DreadHeldEnds(double[] roomBefore, double[] roomAfter, double[] sourceAt, double[] targetAt)
{
	/// <summary>The room to the left of each node, or above it where the ranks run across.</summary>
	public double[] RoomBefore { get; } = roomBefore;

	/// <summary>The room to the right of each node, or below it.</summary>
	public double[] RoomAfter { get; } = roomAfter;

	/// <summary>How far from the middle of its source each edge leaves, or NaN for a place the layout chooses.</summary>
	public double[] SourceAt { get; } = sourceAt;

	/// <summary>How far from the middle of its target each edge enters, or NaN.</summary>
	public double[] TargetAt { get; } = targetAt;
}
