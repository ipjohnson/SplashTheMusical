using System.Globalization;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Layout.Layered;

/// <summary>
/// S2 of <c>docs/layered-layout/design.md</c>: the network simplex ranking of Gansner et al. (1993), section 2, on the
/// leaves and the edges <see cref="CycleBreaking"/> left acyclic. It runs the dagre port's
/// <see cref="NetworkSimplex"/>. An edge has a minimum length of 1, or 2 when it has a sized centre label, whose dummy
/// node later takes the layer between its ends. The ranks are then balanced as the paper's section 2 ends.
/// </summary>
internal static class Layering
{
	/// <summary>
	/// Sets <see cref="LayeredGraphNode.Layer"/> on every leaf of <paramref name="graph"/>. The leaves an edge of
	/// <see cref="CycleBreaking.Ranked"/> joins, by their tails and heads, are ranked together, and each such part starts at layer 0. A leaf with
	/// <see cref="LayeredGraphNode.FirstLayer"/> is put in layer 0 of its part.
	/// </summary>
	/// <exception cref="LayeredException">The edges form a cycle, so <see cref="CycleBreaking"/> has not run.</exception>
	public static void Run(LayeredGraph graph)
	{
		var count = graph.Nodes.Count;
		var parent = new int[count];
		for (var i = 0; i < count; i++)
		{
			parent[i] = i;
		}

		int Find(int i)
		{
			while (parent[i] != i)
			{
				parent[i] = parent[parent[i]];
				i = parent[i];
			}

			return i;
		}

		var ranked = new List<LayeredGraphEdge>();
		foreach (var edge in graph.Edges)
		{
			if (!CycleBreaking.Ranked(edge))
			{
				continue;
			}

			ranked.Add(edge);
			var (a, b) = (Find(edge.Tail), Find(edge.Head));
			if (a != b)
			{
				parent[Math.Max(a, b)] = Math.Min(a, b);
			}
		}

		var parts = new Dictionary<int, (List<int> Leaves, List<LayeredGraphEdge> Edges)>();
		for (var node = 0; node < count; node++)
		{
			if (!graph.IsLeaf(node))
			{
				continue;
			}

			var root = Find(node);
			if (!parts.TryGetValue(root, out var part))
			{
				parts[root] = part = ([], []);
			}

			part.Leaves.Add(node);
		}

		foreach (var edge in ranked)
		{
			parts[Find(edge.Tail)].Edges.Add(edge);
		}

		graph.Scratch?.Start();
		foreach (var (leaves, edges) in parts.Values)
		{
			Rank(graph, leaves, edges);
		}
	}

	/// <summary>The least number of layers <paramref name="edge"/> spans: 2 when it has a sized centre label.</summary>
	public static int MinimumLength(LayeredGraphEdge edge) =>
		edge.Labels.Any(l => l.Placement == LabelPlacement.Center && (l.Width > 0 || l.Height > 0)) ? 2 : 1;

	private static void Rank(LayeredGraph graph, List<int> leaves, List<LayeredGraphEdge> edges)
	{
		if (edges.Count == 0)
		{
			foreach (var leaf in leaves)
			{
				graph.Nodes[leaf].Layer = 0;
			}

			return;
		}

		var local = new Dictionary<int, int>(leaves.Count);
		for (var i = 0; i < leaves.Count; i++)
		{
			local[leaves[i]] = i;
		}

		var part = new List<RankEdge>(edges.Count);
		foreach (var edge in edges)
		{
			part.Add(new RankEdge(local[edge.From], local[edge.To], MinimumLength(edge), 1));
		}

		var rank = RankPart(graph.Scratch, leaves.Count, part);
		for (var i = 0; i < leaves.Count; i++)
		{
			var node = graph.Nodes[leaves[i]];
			node.Layer = node.FirstLayer ? 0 : rank[i];
		}
	}

	/// <summary>An edge of <see cref="RankPart"/>, between two vertex numbers of the part.</summary>
	/// <param name="Weight">The edge's weight in the network simplex. An edge of weight 0 only constrains the ranks.</param>
	internal readonly record struct RankEdge(int From, int To, int MinLength, int Weight);

	/// <summary>
	/// The ranks of the vertices <c>0</c> to <c>count - 1</c> of one connected part by the dagre port's
	/// <see cref="NetworkSimplex"/>, the least rank 0, then balanced. The vertex numbers are the model order.
	/// </summary>
	/// <exception cref="LayeredException">The edges form a cycle.</exception>
	internal static int[] RankPart(DagreScratch? scratch, int count, List<RankEdge> edges)
	{
		// The nodes are named by their place in the part, so graphlib's key order is the model order.
		var g = scratch is not null
			? scratch.LayoutGraph(new GraphLabel(), scratch.Ids(), multigraph: true, compound: false, LayoutCheck.None)
			: new LayoutGraph(new GraphLabel(), new UniqueIds(), multigraph: true, compound: false);
		var handles = new int[count];
		for (var i = 0; i < count; i++)
		{
			handles[i] = g.SetNode(i.ToString(CultureInfo.InvariantCulture), new LayoutNode());
		}

		for (var i = 0; i < edges.Count; i++)
		{
			var edge = edges[i];
			g.SetEdge(handles[edge.From], handles[edge.To], new LayoutEdge { MinLen = edge.MinLength, Weight = edge.Weight }, i.ToString(CultureInfo.InvariantCulture));
		}

		ThrowOnCycle(count, edges);
		NetworkSimplex.Run(g);
		var least = double.PositiveInfinity;
		for (var i = 0; i < count; i++)
		{
			least = Math.Min(least, g.Node(handles[i]).Rank);
		}

		var rank = new int[count];
		for (var i = 0; i < count; i++)
		{
			rank[i] = (int)(g.Node(handles[i]).Rank - least);
		}

		Balance(rank, edges);
		return rank;
	}

	/// <summary>
	/// The balance step that ends the ranking of Gansner et al. (1993), section 2: each node, in model order, whose
	/// incoming and outgoing edges of a weight above 0 are as many and that has more than one feasible rank moves to the
	/// feasible rank that holds the fewest nodes. On a tie it keeps its rank. Ranks hold leaves only, not the dummies of
	/// long edges or labels. The rule fits <c>state/mermaider-spec-state-order-workflow</c>,
	/// <c>er/mermaider-db-erd-21-navigation</c> and <c>er/mermaider-db-erd-25-release-notes</c>, and changes no other
	/// flat case's layers.
	/// </summary>
	private static void Balance(int[] rank, List<RankEdge> edges)
	{
		var incoming = new List<int>?[rank.Length];
		var outgoing = new List<int>?[rank.Length];
		var bounds = new List<int>?[rank.Length];
		var upper = new List<int>?[rank.Length];
		for (var e = 0; e < edges.Count; e++)
		{
			(bounds[edges[e].To] ??= []).Add(e);
			(upper[edges[e].From] ??= []).Add(e);
			if (edges[e].Weight > 0)
			{
				(incoming[edges[e].To] ??= []).Add(e);
				(outgoing[edges[e].From] ??= []).Add(e);
			}
		}

		var height = rank.Max() + 1;
		var size = new int[height];
		foreach (var r in rank)
		{
			size[r]++;
		}

		for (var v = 0; v < rank.Length; v++)
		{
			if (incoming[v] is not { } ins || outgoing[v] is not { } outs || ins.Count != outs.Count)
			{
				continue;
			}

			var low = 0;
			foreach (var e in bounds[v]!)
			{
				low = Math.Max(low, rank[edges[e].From] + edges[e].MinLength);
			}

			var high = height - 1;
			foreach (var e in upper[v]!)
			{
				high = Math.Min(high, rank[edges[e].To] - edges[e].MinLength);
			}

			size[rank[v]]--;
			var best = rank[v];
			for (var r = low; r <= high; r++)
			{
				if (size[r] < size[best])
				{
					best = r;
				}
			}

			rank[v] = best;
			size[best]++;
		}
	}

	/// <summary>Kahn's topological sort of the part, which leaves a node unsorted when the edges form a cycle.</summary>
	private static void ThrowOnCycle(int count, List<RankEdge> edges)
	{
		var incoming = new int[count];
		var outgoing = new List<int>?[count];
		foreach (var edge in edges)
		{
			incoming[edge.To]++;
			(outgoing[edge.From] ??= []).Add(edge.To);
		}

		var ready = new Stack<int>();
		for (var i = 0; i < count; i++)
		{
			if (incoming[i] == 0)
			{
				ready.Push(i);
			}
		}

		var sorted = 0;
		while (ready.Count > 0)
		{
			var node = ready.Pop();
			sorted++;
			foreach (var next in outgoing[node] ?? [])
			{
				if (--incoming[next] == 0)
				{
					ready.Push(next);
				}
			}
		}

		if (sorted < count)
		{
			throw new LayeredException($"The edges between {count - sorted} leaves form a cycle, so cycles were not broken before layering.");
		}
	}
}
