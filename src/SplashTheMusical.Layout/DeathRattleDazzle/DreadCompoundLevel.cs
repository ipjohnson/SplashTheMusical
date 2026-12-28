namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The direct members of one group, or of the top of the diagram, with the edges that run between them and the ports
/// where other edges cross the group's border. It is <c>Level</c> of <c>compound-state.ts</c> in
/// <c>@mermaid-js/core</c> 13.0.0, MIT, with the <c>Fit</c> of <c>compound-place.ts</c> that its last layout gave.
/// </summary>
internal sealed class DreadCompoundLevel
{
	private readonly DreadArena _arena;

	public DreadCompoundLevel(DreadArena arena) => _arena = arena;

	/// <summary>The group, or -1 for the top of the diagram.</summary>
	public int Id { get; set; }

	public int Direction { get; set; }

	/// <summary>The members, in declared order.</summary>
	public int[] Items { get; set; } = [];

	public int ItemCount { get; set; }

	/// <summary>The edges that run in this level: each edge, and the members its ends are or are in.</summary>
	public int[] Edges { get; set; } = [];

	public int[] EdgeFrom { get; set; } = [];

	public int[] EdgeTo { get; set; } = [];

	public int EdgeCount { get; set; }

	/// <summary>The edges with no label between this level's group and one of its own members.</summary>
	public int[] Own { get; set; } = [];

	public int OwnCount { get; set; }

	/// <summary>The ports of this level, as places in <see cref="DreadCompoundState"/>'s ports.</summary>
	public int[] Ports { get; set; } = [];

	public int PortCount { get; set; }

	/// <summary>The top left corner of the level's box in the plane.</summary>
	public double X { get; set; }

	public double Y { get; set; }

	/// <summary>The level as the flat layout last laid it out.</summary>
	public DreadLevel? Layer { get; set; }

	/// <summary>The item of the layer that stands for each port, or -1 for a port on a side the ranks do not run through.</summary>
	public int[] Dummies { get; set; } = [];

	public bool Vertical { get; set; }

	/// <summary>Whether the ranks run up or to the left.</summary>
	public bool Flip { get; set; }

	/// <summary>The size of the layer along its ranks.</summary>
	public double LayerHeight { get; set; }

	public double ContentWidth { get; set; }

	public double ContentHeight { get; set; }

	public double PadTop { get; set; }

	public double BoxWidth { get; set; }

	public double BoxHeight { get; set; }

	/// <summary>Where the content starts in the box.</summary>
	public double OffX { get; set; }

	public double OffY { get; set; }

	/// <summary>Adds an edge that runs in this level between its members <paramref name="from"/> and <paramref name="to"/>.</summary>
	public void AddEdge(int edge, int from, int to)
	{
		if (Edges.Length <= EdgeCount)
		{
			var size = Math.Max(8, EdgeCount * 2);
			Edges = Grown(Edges, size);
			EdgeFrom = Grown(EdgeFrom, size);
			EdgeTo = Grown(EdgeTo, size);
		}

		Edges[EdgeCount] = edge;
		EdgeFrom[EdgeCount] = from;
		EdgeTo[EdgeCount] = to;
		EdgeCount++;
	}

	public void AddOwn(int edge)
	{
		if (Own.Length <= OwnCount)
		{
			Own = Grown(Own, Math.Max(4, OwnCount * 2));
		}

		Own[OwnCount++] = edge;
	}

	/// <summary>The place of <paramref name="item"/> among the members, or -1.</summary>
	public int IndexOf(int item)
	{
		for (var i = 0; i < ItemCount; i++)
		{
			if (Items[i] == item)
			{
				return i;
			}
		}

		return -1;
	}

	private int[] Grown(int[] from, int size)
	{
		var to = _arena.Ints(size);
		Array.Copy(from, to, from.Length);
		return to;
	}

	/// <summary>The place in the box of the layer's point <paramref name="lx"/> across the ranks and <paramref name="ly"/> along them.</summary>
	public double BoxX(double lx, double ly) => OffX + (Vertical ? lx : Across(ly));

	public double BoxY(double lx, double ly) => OffY + (Vertical ? Across(ly) : lx);

	public double Across(double ly) => Flip ? LayerHeight - ly : ly;
}
