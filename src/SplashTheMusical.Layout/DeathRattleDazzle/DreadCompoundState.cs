namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// What the stages of one group layout share: the levels, the ports, and the order kept across groups. It is
/// <c>Compound</c> of <c>compound-state.ts</c> in <c>@mermaid-js/core</c> 13.0.0, MIT.
/// </summary>
internal sealed class DreadCompoundState
{
	public DreadCompoundState(DreadCompound graph, int rootDirection, DreadOptions options, DreadScratch scratch)
	{
		Graph = graph;
		RootDirection = rootDirection;
		Options = options;
		Metrics = options.Metrics;
		Scratch = scratch;
		Arena = scratch.Arena;
		var n = graph.ItemCount;
		LevelOf = Arena.Ints(n);
		Depth = Arena.Ints(n);
		Local = Arena.Ints(n);
		Key = Arena.Doubles(n);
		for (var i = 0; i < n; i++)
		{
			LevelOf[i] = -1;
			Key[i] = double.NaN;
		}

		PathStart = Arena.Ints((2 * graph.EdgeCount) + 1);
		Loops = Arena.Ints(graph.EdgeCount);
		Stray = Arena.Ints(graph.EdgeCount);
	}

	public DreadCompound Graph { get; }

	public int RootDirection { get; }

	public DreadOptions Options { get; }

	public DreadMetrics Metrics { get; }

	public DreadScratch Scratch { get; }

	public DreadArena Arena { get; }

	/// <summary>The levels, a group's after its parent's. The first is the top of the diagram.</summary>
	public DreadCompoundLevel[] Order { get; set; } = [];

	public int LevelCount { get; set; }

	/// <summary>The place in <see cref="Order"/> of each group's level, or -1 for a node.</summary>
	public int[] LevelOf { get; }

	/// <summary>How many groups each item is in.</summary>
	public int[] Depth { get; }

	/// <summary>The ports kept, which <see cref="DreadCompoundLevels.BudgetPorts"/> counts.</summary>
	public int Budget { get; set; }

	public int PortCount { get; set; }

	public int[] PortEdge { get; set; } = [];

	/// <summary>The member of the port's level whose border the edge crosses.</summary>
	public int[] PortInner { get; set; } = [];

	/// <summary>Whether the edge leaves the member.</summary>
	public bool[] PortOut { get; set; } = [];

	public int[] PortSide { get; set; } = [];

	public bool[] PortBelow { get; set; } = [];

	public double[] PortHint { get; set; } = [];

	/// <summary>The port's point on the border of its level's box.</summary>
	public double[] PortX { get; set; } = [];

	public double[] PortY { get; set; } = [];

	public DreadRoute[] PortRoute { get; set; } = [];

	/// <summary>The place in <see cref="Order"/> of the port's level.</summary>
	public int[] PortLevel { get; set; } = [];

	/// <summary>The ports where edge e leaves groups are those from <c>PathStart[2 * e]</c>, and the ports where it enters groups those from <c>PathStart[2 * e + 1]</c>.</summary>
	public int[] PathStart { get; }

	/// <summary>The edges from an item to itself.</summary>
	public int[] Loops { get; }

	public int LoopCount { get; set; }

	/// <summary>The edges with a label between a group and one of its own members.</summary>
	public int[] Stray { get; }

	public int StrayCount { get; set; }

	/// <summary>The edges of <see cref="Stray"/>, with the group and the member of each.</summary>
	public int[] OwnEdge { get; set; } = [];

	public int[] OwnGroup { get; set; } = [];

	public int[] OwnMember { get; set; } = [];

	public bool[] OwnFromGroup { get; set; } = [];

	public double[] OwnOffset { get; set; } = [];

	public int OwnCount { get; set; }

	public double OwnGapX { get; set; }

	public double OwnGapY { get; set; }

	/// <summary>Each item's place among the items of its level.</summary>
	public int[] Local { get; }

	/// <summary>Whether the levels are laid out more than once to settle the order across groups.</summary>
	public bool Ordered { get; set; }

	/// <summary>The place across the flow each item has in the flat layout, or NaN.</summary>
	public double[] Key { get; }

	/// <summary>Whether each level's order is decided on its own members alone, so that it is the same whatever a group holds or stands beside.</summary>
	public bool Levels { get; set; }

	/// <summary>Whether the levels are laid out with <see cref="Key"/>.</summary>
	public bool Keyed { get; set; }

	/// <summary>Whether a flat layout of every node gives the order.</summary>
	public bool Flat { get; set; }

	public int FlatCrossings { get; set; }

	/// <summary>The flat layout, or null when there is none.</summary>
	public DreadLevel? FlatLayer { get; set; }

	/// <summary>The edge of the flat layout for each edge, or -1.</summary>
	public int[] FlatEdgeOf { get; set; } = [];

	/// <summary>The last rank of the flat layout that holds a node of each group.</summary>
	public int[] FlatLast { get; set; } = [];

	/// <summary>The port of edge <paramref name="edge"/> in the level at <paramref name="level"/> of <see cref="Order"/>, where the edge leaves a member when <paramref name="leaves"/>, or -1.</summary>
	public int PortOf(int level, int edge, bool leaves)
	{
		var from = PathStart[(2 * edge) + (leaves ? 0 : 1)];
		var to = PathStart[(2 * edge) + (leaves ? 1 : 2)];
		for (var p = from; p < to; p++)
		{
			if (PortLevel[p] == level)
			{
				return p;
			}
		}

		return -1;
	}

	/// <summary>Whether the end of <paramref name="edge"/> that leaves, or enters, lies inside <paramref name="item"/> and not on it.</summary>
	public bool EndpointBelow(int item, int edge, bool leaves) => (leaves ? Graph.Source[edge] : Graph.Target[edge]) != item;

	/// <summary>The level of the group <paramref name="item"/> is in, which is the top's for an item in no group.</summary>
	public DreadCompoundLevel LevelAround(int item) => Order[LevelIndexAround(item)];

	public int LevelIndexAround(int item) => Graph.Parent[item] < 0 ? 0 : LevelOf[Graph.Parent[item]];

	/// <summary>Adds a port to the level at <paramref name="level"/>, as <c>addPort</c> does.</summary>
	public void AddPort(int level, int edge, int inner, bool leaves, int a, int b)
	{
		var p = PortCount;
		if (PortEdge.Length <= p)
		{
			var size = Math.Max(16, p * 2);
			PortEdge = Grown(PortEdge, size);
			PortInner = Grown(PortInner, size);
			PortSide = Grown(PortSide, size);
			PortLevel = Grown(PortLevel, size);
			var outs = Arena.Bools(size);
			Array.Copy(PortOut, outs, p);
			PortOut = outs;
			var below = Arena.Bools(size);
			Array.Copy(PortBelow, below, p);
			PortBelow = below;
			PortHint = GrownDoubles(PortHint, size);
			PortX = GrownDoubles(PortX, size);
			PortY = GrownDoubles(PortY, size);
			var routes = new DreadRoute[size];
			Array.Copy(PortRoute, routes, p);
			PortRoute = routes;
		}

		var lv = Order[level];
		var side = DreadDirection.SideTop;
		if (a == b)
		{
			side = leaves ? DreadDirection.Opposite(DreadDirection.StartSide(lv.Direction)) : DreadDirection.StartSide(lv.Direction);
		}

		PortEdge[p] = edge;
		PortInner[p] = inner;
		PortOut[p] = leaves;
		PortSide[p] = side;
		PortBelow[p] = a == b && lv.Id == a && side == DreadDirection.SideTop;
		PortHint[p] = double.NaN;
		PortX[p] = 0;
		PortY[p] = 0;
		PortRoute[p] = Arena.Route();
		PortLevel[p] = level;
		PortCount = p + 1;
		lv.PortCount++;
	}

	private int[] Grown(int[] from, int size)
	{
		var to = Arena.Ints(size);
		Array.Copy(from, to, from.Length);
		return to;
	}

	private double[] GrownDoubles(double[] from, int size)
	{
		var to = Arena.Doubles(size);
		Array.Copy(from, to, from.Length);
		return to;
	}
}
