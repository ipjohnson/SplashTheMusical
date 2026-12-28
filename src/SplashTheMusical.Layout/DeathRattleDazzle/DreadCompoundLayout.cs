namespace SplashTheMusical.Layout.DeathRattleDazzle;

/// <summary>
/// The layout of a diagram whose nodes may be nested in groups. Each group is laid out on its own, in its own
/// direction, and then placed in its parent as one box. An edge that crosses a group's border passes through a port
/// on the side that faces its other end.
/// </summary>
/// <remarks>
/// It follows <c>compound.ts</c> of <c>@mermaid-js/core</c> 13.0.0, MIT, which is <c>compoundLayout</c> of pele
/// 1.13.0, MIT. The levels are laid out with the order a flat layout of every node gives, again with their own order
/// when that has fewer crossings, and once more when the routes outside a group put its ports in another order.
/// mermaid keeps the layout of a level whose inputs have not changed between these rounds, and this lays it out
/// again, which gives the same result.
/// </remarks>
internal static class DreadCompoundLayout
{
	// Only a small graph is laid out more than once.
	private const int MostOrderedPorts = 400;
	private const int MostOrderedEdges = 500;

	// How many more crossings than the flat layout's the levels may have before their own order is tried.
	private const double FlatSlack = 1.5;
	private const int FlatSpare = 4;

	/// <summary>Lays out <paramref name="graph"/> and writes each item's place, each group's size and each edge's route into it.</summary>
	public static void Run(DreadCompound graph, int rootDirection, DreadOptions options, DreadScratch scratch, bool levels)
	{
		var c = new DreadCompoundState(graph, rootDirection, options, scratch) { Levels = levels };
		DreadCompoundLevels.LevelsOf(c);
		DreadCompoundLevels.BudgetPorts(c);
		DreadCompoundLevels.AssignEdges(c);
		DreadCompoundOwn.SetUp(c);
		// By levels, no order comes from the whole diagram or from the routes outside a group.
		c.Ordered = !levels && c.Budget > 1 && c.Budget <= MostOrderedPorts && graph.EdgeCount <= MostOrderedEdges;
		c.Flat = c.LevelCount > 1 && c.Ordered;
		for (var q = 0; q < c.LevelCount && c.Flat; q++)
		{
			c.Flat = c.Order[q].Direction == rootDirection;
		}

		if (c.Flat)
		{
			DreadCompoundLayer.FlatLayout(c);
		}

		var style = DreadCrossings.StyleOf(options);
		var counter = scratch.Crossings;
		var crossings = ChooseOrder(c, counter, style);
		if (c.Keyed == c.Flat && c.Ordered)
		{
			RefinePortOrder(c, counter, style, crossings);
		}

		DreadCompoundOwn.PlaceEdges(c);
		DreadCompoundOwn.PlaceLabels(c);

		// The label of an edge from a node to itself sits right of the node.
		for (var k = 0; k < c.LoopCount; k++)
		{
			var e = c.Loops[k];
			var node = graph.Source[e];
			graph.LabelX[e] = graph.X[node] + (graph.Width[node] / 2) + c.Metrics.LoopLabel + (graph.LabelWidth[e] / 2);
			graph.LabelY[e] = graph.Y[node];
		}
	}

	/// <summary>
	/// A group that an edge crosses takes its parent's direction, as mermaid does: its own is forgotten. An edge
	/// whose ends are in one group crosses nothing.
	/// </summary>
	public static void InheritCrossedDirections(DreadCompound graph, DreadArena arena)
	{
		var n = graph.ItemCount;
		var mark = arena.Ints(n);
		var stamp = 0;
		for (var e = 0; e < graph.EdgeCount; e++)
		{
			var src = graph.Source[e];
			var dst = graph.Target[e];
			if (src < 0 || dst < 0 || src == dst || graph.Parent[src] == graph.Parent[dst])
			{
				continue;
			}

			// The groups round the source are marked with one stamp and those round the target with the next. A group
			// round both ends is met again on the second walk and is not crossed.
			var a = ++stamp;
			for (var p = graph.Parent[src]; p >= 0 && mark[p] != a; p = graph.Parent[p])
			{
				mark[p] = a;
			}

			var b = ++stamp;
			for (var p = graph.Parent[dst]; p >= 0 && mark[p] != b; p = graph.Parent[p])
			{
				if (mark[p] != a)
				{
					graph.Direction[p] = DreadDirection.None;
				}

				mark[p] = b;
			}

			for (var p = graph.Parent[src]; p >= 0 && mark[p] == a; p = graph.Parent[p])
			{
				graph.Direction[p] = DreadDirection.None;
				mark[p] = 0;
			}
		}
	}

	// Places the levels with the order a flat layout gives, and again with their own when that has fewer crossings,
	// since the flat layout does not see the boxes of the groups. Gives the crossings of what is kept, or -1 where
	// none were counted.
	private static int ChooseOrder(DreadCompoundState c, DreadCrossings counter, int style)
	{
		c.Keyed = c.Flat;
		DreadCompoundPlace.Place(c);
		if (!c.Flat)
		{
			return -1;
		}

		var crossings = counter.Count(c.Graph, style, c.Metrics.Fan);
		if (crossings > (c.FlatCrossings * FlatSlack) + FlatSpare)
		{
			var first = new DreadCompoundSnapshot(c);
			c.Keyed = false;
			DreadCompoundPlace.Place(c);
			var own = counter.Count(c.Graph, style, c.Metrics.Fan);
			if (own >= crossings)
			{
				c.Keyed = true;
				first.Restore(c);
			}
			else
			{
				crossings = own;
			}
		}

		return crossings;
	}

	// Orders the ports of each group by where their routes go on outside it, and lays out again if that is better.
	private static void RefinePortOrder(DreadCompoundState c, DreadCrossings counter, int style, int crossings)
	{
		if (!DreadCompoundPlace.HintPorts(c))
		{
			return;
		}

		var before = crossings >= 0 ? crossings : counter.Count(c.Graph, style, c.Metrics.Fan);
		if (before <= 0)
		{
			return;
		}

		var first = new DreadCompoundSnapshot(c);
		DreadCompoundPlace.Place(c);
		if (counter.Count(c.Graph, style, c.Metrics.Fan) >= before)
		{
			first.Restore(c);
		}
	}
}
