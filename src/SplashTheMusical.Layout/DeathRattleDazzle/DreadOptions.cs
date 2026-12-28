namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>What a caller sets for the layout of one level, as <c>LayeredOptions</c> of pele's <c>layered.ts</c>.</summary>
internal sealed class DreadOptions
{
	/// <summary>The room between two nodes of one rank.</summary>
	public double NodeSep { get; set; } = 50;

	/// <summary>The room between two edges that run side by side.</summary>
	public double EdgeSep { get; set; } = 20;

	/// <summary>The room between two ranks.</summary>
	public double RankSep { get; set; } = 50;

	/// <summary>The room between a rank of ports and the rank beside it.</summary>
	public double PortSep { get; set; } = 20;

	/// <summary>Whether edges are routed at right angles, each on a track of its own across the gap between two ranks.</summary>
	public bool Tracks { get; set; }

	/// <summary>Whether every edge is drawn straight from point to point.</summary>
	public bool Straight { get; set; }

	/// <summary>Whether the caller sets the ends on one side of a node apart itself.</summary>
	public bool Apart { get; set; }

	/// <summary>The room the marker at the head of an edge takes, or 0.</summary>
	public double HeadRoom { get; set; }

	/// <summary>Whether only the order and the places across the flow are wanted.</summary>
	public bool OrderOnly { get; set; }

	/// <summary>The group of each node, or -1, when the items of a group stay together in their ranks. Null for no groups.</summary>
	public int[]? GroupOf { get; set; }

	/// <summary>The parent of each group, or -1.</summary>
	public int[]? GroupParent { get; set; }

	/// <summary>Whether a parent is moved to the middle of its children once the items are placed, where that gives the level more straight edges, or as many in no more room. pele does not do it.</summary>
	public bool Centre { get; set; }

	/// <summary>Whether the ends that share out a side settle where the most of them are in line with their edges, which pele does not do.</summary>
	public bool EndsInLine { get; set; }

	/// <summary>Whether a level takes one of the place stage's one-sided layouts, each node in line with one neighbour, where that is a fifth smaller and costs no straight edge. pele takes the mean of them.</summary>
	public bool Narrow { get; set; }

	/// <summary>
	/// Whether the parts of a level that no edge joins are each placed alone and then set against each other's
	/// outlines, so a small part may stand in a hollow of a larger one. pele places them as one graph. A level that
	/// keeps a given order, or has a port, is not packed.
	/// </summary>
	public bool Pack { get; set; }

	/// <summary>
	/// Whether the nodes of each rank keep the order of their <see cref="DreadLevel.NodeKey"/>. The order stage is
	/// given the keys, <see cref="DreadOrder.Keys"/>, and orders the bends and labels for the nodes as they stand.
	/// </summary>
	public bool KeepOrder { get; set; }

	/// <summary>
	/// Whether a level with a held end is laid out without the pull towards held ends too, and keeps the layout with
	/// more straight edges, or as many in less room. mermaid 13 always pulls, and pele never does.
	/// </summary>
	public bool ChoosePull { get; set; }

	/// <summary>The lengths the stages use.</summary>
	public DreadMetrics Metrics { get; set; } = new();

	/// <summary>A copy of these options, which shares their <see cref="Metrics"/>.</summary>
	public DreadOptions Copy() => new()
	{
		NodeSep = NodeSep,
		EdgeSep = EdgeSep,
		RankSep = RankSep,
		PortSep = PortSep,
		Tracks = Tracks,
		Straight = Straight,
		Apart = Apart,
		HeadRoom = HeadRoom,
		OrderOnly = OrderOnly,
		GroupOf = GroupOf,
		GroupParent = GroupParent,
		Centre = Centre,
		EndsInLine = EndsInLine,
		Narrow = Narrow,
		Pack = Pack,
		KeepOrder = KeepOrder,
		ChoosePull = ChoosePull,
		Metrics = Metrics,
	};
}
