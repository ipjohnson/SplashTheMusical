namespace SplashTheMusical.Layout.Dagre;

/// <summary>
/// A port of dagre's <c>order/index.js</c>, <c>order/init-order.js</c>, <c>order/cross-count.js</c> and
/// <c>order/add-subgraph-constraints.js</c>. It sweeps the ranks down and up, sorting each by barycenters, and keeps
/// the order with the fewest weighted crossings, which it writes to each node's <see cref="LayoutNode.Order"/>.
/// </summary>
internal static class Order
{
	public static void Run(LayoutGraph g)
	{
		var maxRank = Util.MaxRank(g);
		if (double.IsNaN(maxRank))
		{
			return;
		}

		var nodesByRank = LayerGraph.NodesByRank(g, (int)maxRank);
		var downLayerGraphs = new List<LayerGraph>();
		for (var rank = 1; rank < maxRank + 1; rank++)
		{
			downLayerGraphs.Add(LayerGraph.Build(g, nodesByRank[rank], rank, inEdges: true));
		}

		var upLayerGraphs = new List<LayerGraph>();
		for (var rank = maxRank - 1; rank > -1; rank--)
		{
			upLayerGraphs.Add(LayerGraph.Build(g, nodesByRank[(int)rank], rank, inEdges: false));
		}

		InitOrder(g);

		var bestCC = double.PositiveInfinity;
		int[][]? best = null;
		int[][]? spare = null;
		var crossingsAtLeastZero = WeightsAtLeastZero(g);

		for (int i = 0, lastBest = 0; lastBest < 4; ++i, ++lastBest)
		{
			g.Check.Now();
			SweepLayerGraphs(g.Scratch, g.NodeHandleCount, i % 2 == 1 ? downLayerGraphs : upLayerGraphs, i % 4 >= 2);

			// Nothing writes to a layer matrix once it is built, so the best one is kept as it is, where dagre copies it.
			// A matrix that is not the best is filled again by the next sweep.
			var layering = Util.BuildLayerMatrix(g, spare ?? g.Scratch.TakeMatrix());
			var cc = CrossCount(g, layering);
			if (cc < bestCC)
			{
				lastBest = 0;
				spare = best;
				best = layering;
				bestCC = cc;

				// No later sweep can count fewer than 0 crossings, so none would replace this one. A sweep changes only
				// the orders of the nodes on the ranks, which AssignOrder sets from the best layering, so ending here
				// gives the same result.
				if (cc == 0 && crossingsAtLeastZero)
				{
					break;
				}
			}
			else
			{
				spare = layering;
			}
		}

		AssignOrder(g, best!);
		g.Scratch.GiveMatrix(spare);
		g.Scratch.GiveMatrix(best);
	}

	/// <summary>
	/// dagre's <c>initOrder</c>, from Gansner et al., "A Technique for Drawing Directed Graphs", and the
	/// <c>assignOrder</c> of its result. A depth-first search from the leaf nodes in rank order puts each node at the end
	/// of its rank when it first reaches it.
	/// </summary>
	public static void InitOrder(LayoutGraph g)
	{
		var scratch = g.Scratch.Order;
		var nodes = g.Nodes();
		var simpleNodes = scratch.Keys(nodes.Length);
		var count = 0;
		var maxRank = double.NaN;
		foreach (var v in nodes)
		{
			if (g.HasChildren(v))
			{
				continue;
			}

			var rank = g.Node(v).Rank;
			simpleNodes[count] = (rank, count, v);
			count++;
			if (!double.IsNaN(rank) && (double.IsNaN(maxRank) || rank > maxRank))
			{
				maxRank = rank;
			}
		}

		var next = scratch.Counters(double.IsNaN(maxRank) ? 0 : (int)maxRank + 1);
		var visited = scratch.Visited(g.NodeHandleCount);

		void Dfs(int v)
		{
			if (visited[v])
			{
				return;
			}

			visited[v] = true;
			g.Check.Tick();
			var node = g.Node(v);
			node.Order = next[(int)node.Rank]++;
			foreach (var w in g.Successors(v))
			{
				Dfs(w);
			}
		}

		// lodash's sortBy on the rank, which is stable, as LINQ's OrderBy gave it: NaN first, then by rank, then by place.
		var sorted = simpleNodes.AsSpan(0, count);
		sorted.Sort(static (a, b) => a.Rank.CompareTo(b.Rank) is var byRank and not 0 ? byRank : a.Index.CompareTo(b.Index));
		foreach (var (_, _, v) in sorted)
		{
			Dfs(v);
		}
	}

	/// <summary>
	/// dagre's <c>crossCount</c>: the weighted crossings between each pair of adjacent ranks, from Barth et al.,
	/// "Bilayer Cross Counting".
	/// </summary>
	public static double CrossCount(LayoutGraph g, int[][] layering)
	{
		double cc = 0;
		for (var i = 1; i < layering.Length; ++i)
		{
			cc += TwoLayerCrossCount(g, layering[i - 1], layering[i]);
		}

		return cc;
	}

	private static double TwoLayerCrossCount(LayoutGraph g, int[] northLayer, int[] southLayer)
	{
		var scratch = g.Scratch.Order;
		var southPos = scratch.SouthPositionsFor(g.NodeHandleCount);
		for (var i = 0; i < southLayer.Length; i++)
		{
			if (southLayer[i] >= 0)
			{
				southPos[southLayer[i]] = i;
			}
		}

		// An edge whose head is not on the south layer has no position. dagre sorts it last and it adds nothing.
		var southEntries = scratch.SouthEntries;
		var entries = scratch.NodeEntries;
		southEntries.Clear();
		foreach (var v in northLayer)
		{
			g.Check.Tick();

			// A hole of the layer, where dagre's g.outEdges(undefined) gives no edges.
			if (v < 0)
			{
				continue;
			}

			entries.Clear();
			foreach (var e in g.OutEdges(v))
			{
				if (southPos[g.EdgeW(e)] is var pos and >= 0)
				{
					entries.Add((pos, g.Edge(e).Weight));
				}
			}

			// lodash's sortBy on the position, which is stable.
			for (var i = 1; i < entries.Count; i++)
			{
				var entry = entries[i];
				var j = i;
				for (; j > 0 && entries[j - 1].Pos > entry.Pos; j--)
				{
					entries[j] = entries[j - 1];
				}

				entries[j] = entry;
			}

			southEntries.AddRange(entries);
		}

		foreach (var v in southLayer)
		{
			if (v >= 0)
			{
				southPos[v] = -1;
			}
		}

		var firstIndex = 1;
		while (firstIndex < southLayer.Length)
		{
			firstIndex <<= 1;
		}

		var treeSize = (2 * firstIndex) - 1;
		firstIndex -= 1;
		var tree = scratch.TreeFor(treeSize);

		double cc = 0;
		foreach (var (pos, weight) in southEntries)
		{
			g.Check.Tick();
			var index = pos + firstIndex;
			tree[index] += weight;
			double weightSum = 0;
			while (index > 0)
			{
				if (index % 2 == 1)
				{
					weightSum += tree[index + 1];
				}

				index = (index - 1) >> 1;
				tree[index] += weight;
			}

			cc += weight * weightSum;
		}

		return cc;
	}

	/// <summary>Whether no edge weight is below 0, so that no crossing count is. A NaN weight counts NaN, which is not below 0 either.</summary>
	private static bool WeightsAtLeastZero(LayoutGraph g)
	{
		foreach (var e in g.Edges())
		{
			if (g.Edge(e).Weight < 0)
			{
				return false;
			}
		}

		return true;
	}

	private static void SweepLayerGraphs(DagreScratch dagreScratch, int handles, List<LayerGraph> layerGraphs, bool biasRight)
	{
		var cg = dagreScratch.Constraints(handles);
		var scratch = dagreScratch.Order;
		foreach (var lg in layerGraphs)
		{
			lg.Check.Tick();
			var root = lg.RootNode;
			if (root < 0)
			{
				continue;
			}

			scratch.StartRank(lg.NodeHandleCount);
			var sorted = SortSubgraph.Run(lg, root, cg, biasRight, scratch);
			for (var i = 0; i < sorted.Vs.Count; i++)
			{
				lg.Check.Tick();
				lg.Node(sorted.Vs[i]).Shared!.Order = i;
			}

			AddSubgraphConstraints(lg, cg, sorted.Vs, scratch.PreviousChild);
		}
	}

	/// <summary>dagre's <c>addSubgraphConstraints</c>: keeps sibling clusters in the order this rank gave them.</summary>
	private static void AddSubgraphConstraints(LayerGraph g, ConstraintGraph cg, List<int> vs, Dictionary<int, int> prev)
	{
		prev.Clear();
		var rootPrev = Graph<LayerNode, LayerEdge>.Root;

		foreach (var v in vs)
		{
			g.Check.Tick();
			var child = g.Parent(v);
			while (child != Graph<LayerNode, LayerEdge>.Root)
			{
				var parent = g.Parent(child);
				int prevChild;
				if (parent != Graph<LayerNode, LayerEdge>.Root)
				{
					prevChild = prev.GetValueOrDefault(parent, Graph<LayerNode, LayerEdge>.Root);
					prev[parent] = child;
				}
				else
				{
					prevChild = rootPrev;
					rootPrev = child;
				}

				if (prevChild != Graph<LayerNode, LayerEdge>.Root && prevChild != child)
				{
					cg.SetEdge(g, prevChild, child);
					break;
				}

				child = parent;
			}
		}
	}

	/// <summary>dagre's <c>assignOrder</c>.</summary>
	/// <exception cref="DagreException">The layering has a hole.</exception>
	internal static void AssignOrder(LayoutGraph g, int[][] layering)
	{
		foreach (var layer in layering)
		{
			for (var i = 0; i < layer.Length; i++)
			{
				g.Check.Tick();
				if (layer[i] < 0)
				{
					throw new DagreException(DagreException.OrderOfHole);
				}

				g.Node(layer[i]).Order = i;
			}
		}
	}
}
