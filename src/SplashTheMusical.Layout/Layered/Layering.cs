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

		// The nodes are named by their place in the part, so graphlib's key order is the model order.
		var g = graph.Scratch is { } scratch
			? scratch.LayoutGraph(new GraphLabel(), scratch.Ids(), multigraph: true, compound: false, LayoutCheck.None)
			: new LayoutGraph(new GraphLabel(), new UniqueIds(), multigraph: true, compound: false);
		var handles = new Dictionary<int, int>(leaves.Count);
		for (var i = 0; i < leaves.Count; i++)
		{
			handles[leaves[i]] = g.SetNode(i.ToString(CultureInfo.InvariantCulture), new LayoutNode());
		}

		for (var i = 0; i < edges.Count; i++)
		{
			var edge = edges[i];
			g.SetEdge(handles[edge.From], handles[edge.To], new LayoutEdge { MinLen = MinimumLength(edge) }, i.ToString(CultureInfo.InvariantCulture));
		}

		ThrowOnCycle(leaves, edges, handles);
		NetworkSimplex.Run(g);
		var least = leaves.Min(leaf => g.Node(handles[leaf]).Rank);
		var rank = new int[leaves.Count];
		for (var i = 0; i < leaves.Count; i++)
		{
			rank[i] = (int)(g.Node(handles[leaves[i]]).Rank - least);
		}

		Balance(rank, [.. edges.Select(e => (handles[e.From], handles[e.To], MinimumLength(e)))]);
		for (var i = 0; i < leaves.Count; i++)
		{
			var node = graph.Nodes[leaves[i]];
			node.Layer = node.FirstLayer ? 0 : rank[i];
		}
	}

	/// <summary>
	/// The balance step that ends the ranking of Gansner et al. (1993), section 2: each node, in model order, whose
	/// incoming and outgoing edges are as many and that has more than one feasible rank moves to the feasible rank that
	/// holds the fewest nodes. On a tie it keeps its rank. Ranks hold leaves only, not the dummies of long edges or
	/// labels. The rule fits <c>state/mermaider-spec-state-order-workflow</c>, <c>er/mermaider-db-erd-21-navigation</c>
	/// and <c>er/mermaider-db-erd-25-release-notes</c>, and changes no other flat case's layers.
	/// </summary>
	private static void Balance(int[] rank, List<(int From, int To, int MinLength)> edges)
	{
		var incoming = new List<int>?[rank.Length];
		var outgoing = new List<int>?[rank.Length];
		for (var e = 0; e < edges.Count; e++)
		{
			(incoming[edges[e].To] ??= []).Add(e);
			(outgoing[edges[e].From] ??= []).Add(e);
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
			foreach (var e in ins)
			{
				low = Math.Max(low, rank[edges[e].From] + edges[e].MinLength);
			}

			var high = height - 1;
			foreach (var e in outs)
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
	private static void ThrowOnCycle(List<int> leaves, List<LayeredGraphEdge> edges, Dictionary<int, int> handles)
	{
		var incoming = new int[leaves.Count];
		var outgoing = new List<int>?[leaves.Count];
		foreach (var edge in edges)
		{
			var (from, to) = (handles[edge.From], handles[edge.To]);
			incoming[to]++;
			(outgoing[from] ??= []).Add(to);
		}

		var ready = new Stack<int>();
		for (var i = 0; i < leaves.Count; i++)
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

		if (sorted < leaves.Count)
		{
			throw new LayeredException($"The edges between {leaves.Count - sorted} leaves form a cycle, so cycles were not broken before layering.");
		}
	}
}
