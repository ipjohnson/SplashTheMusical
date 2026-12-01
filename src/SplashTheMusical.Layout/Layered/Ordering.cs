namespace SplashTheMusical.Layout.Layered;

/// <summary>
/// S3 of <c>docs/layered-layout/design.md</c>: the order of the vertices of each layer, by the layer sweeps of the
/// barycenter method of Sugiyama, Tagawa and Toda (1981). A long edge gets a dummy vertex in each layer it crosses.
/// Each layer starts in model order, the dummies after the leaves in edge order. Down and up sweeps alternate, and each
/// sorts a layer by the barycenter of its vertices' neighbours in the layer before. A vertex without neighbours there
/// keeps its index as its key, and equal keys go in model order. Of the start order and the order after each sweep, the
/// last with the fewest crossings, counted by the bilayer method of Barth, Jünger and Mutzel (2004), is kept. One run
/// starts with a down sweep and one with an up sweep, and the up run wins only with fewer crossings. Each component of
/// <see cref="ConnectedComponents"/> is ordered on its own, and the components follow each other in each layer in its
/// order. The rules are tuned on the flat recordings, as <c>docs/layered-layout/design.md</c> records under S3.
/// </summary>
internal static class Ordering
{
	/// <summary>The sweeps of each run.</summary>
	public const int Sweeps = 8;

	/// <summary>
	/// Fills <see cref="LayeredGraph.Dummies"/> and <see cref="LayeredGraph.Layers"/>, and sets the order of every leaf
	/// and dummy, from the <see cref="LayeredGraphNode.Layer"/> of each leaf and the edges of
	/// <see cref="CycleBreaking.Ranked"/> from <see cref="LayeredGraphEdge.From"/> to <see cref="LayeredGraphEdge.To"/>.
	/// An edge whose ends are in one layer takes no part.
	/// </summary>
	/// <exception cref="LayeredException">An edge enters a layer before the one it leaves, so the layering has not run.</exception>
	public static void Run(LayeredGraph graph)
	{
		graph.Dummies.Clear();
		graph.Layers.Clear();
		var nodes = graph.Nodes.Count;
		var height = 0;
		for (var node = 0; node < nodes; node++)
		{
			if (graph.IsLeaf(node))
			{
				height = Math.Max(height, graph.Nodes[node].Layer + 1);
			}
		}

		var chains = new List<(LayeredGraphEdge Edge, int From)>();
		foreach (var edge in graph.Edges)
		{
			edge.Dummies.Clear();
			if (!CycleBreaking.Ranked(edge))
			{
				continue;
			}

			var (from, to) = (graph.Nodes[edge.From].Layer, graph.Nodes[edge.To].Layer);
			if (to < from)
			{
				throw new LayeredException($"The edge '{edge.Id}' enters layer {to} from layer {from}, so the leaves were not layered.");
			}

			if (to == from)
			{
				continue;
			}

			for (var layer = from + 1; layer < to; layer++)
			{
				edge.Dummies.Add(nodes + graph.Dummies.Count);
				graph.Dummies.Add(new LayeredDummy(edge, layer));
			}

			chains.Add((edge, edge.From));
		}

		var vertices = nodes + graph.Dummies.Count;
		var up = new List<int>?[vertices];
		var down = new List<int>?[vertices];
		foreach (var (edge, from) in chains)
		{
			var previous = from;
			foreach (var next in edge.Dummies.Append(edge.To))
			{
				(down[previous] ??= []).Add(next);
				(up[next] ??= []).Add(previous);
				previous = next;
			}
		}

		var components = ConnectedComponents.Run(graph, LayeredGraph.Root);
		var componentOf = new int[vertices];
		for (var k = 0; k < components.Count; k++)
		{
			foreach (var child in components[k])
			{
				componentOf[child] = k;
			}
		}

		var orders = new List<List<int>>[components.Count];
		for (var k = 0; k < orders.Length; k++)
		{
			orders[k] = [.. Enumerable.Range(0, height).Select(_ => new List<int>())];
		}

		for (var node = 1; node < nodes; node++)
		{
			var parent = graph.Nodes[node].Parent;
			componentOf[node] = parent == LayeredGraph.Root ? componentOf[node] : componentOf[parent];
			if (graph.IsLeaf(node))
			{
				orders[componentOf[node]][graph.Nodes[node].Layer].Add(node);
			}
		}

		for (var d = 0; d < graph.Dummies.Count; d++)
		{
			var dummy = graph.Dummies[d];
			componentOf[nodes + d] = componentOf[dummy.Edge.From];
			orders[componentOf[nodes + d]][dummy.Layer].Add(nodes + d);
		}

		var position = new int[vertices];
		for (var layer = 0; layer < height; layer++)
		{
			graph.Layers.Add([]);
		}

		foreach (var order in orders)
		{
			Sweep(order, up, down, position, reversedFrom: graph.ModelOrder ? int.MaxValue : nodes);
			for (var layer = 0; layer < height; layer++)
			{
				graph.Layers[layer].AddRange(order[layer]);
			}
		}

		foreach (var layer in graph.Layers)
		{
			for (var i = 0; i < layer.Count; i++)
			{
				if (layer[i] < nodes)
				{
					graph.Nodes[layer[i]].Order = i;
				}
				else
				{
					graph.Dummies[layer[i] - nodes].Order = i;
				}
			}
		}
	}

	/// <summary>
	/// Two runs from the start order, one whose first sweep goes down and one whose first sweep goes up. The up run's
	/// order wins only when it has fewer crossings. The vertex numbers are the model order that breaks ties.
	/// </summary>
	/// <param name="fixedFirst">Whether the first layer keeps its order, as the ports on a cluster's border do.</param>
	/// <param name="fixedLast">Whether the last layer keeps its order.</param>
	/// <param name="offsets">
	/// For each vertex, what each link of <paramref name="up"/> and <paramref name="down"/> adds to its neighbour's place
	/// in a barycenter, between 0 and 1: the place of the link's port among the neighbour's ports. Null for none.
	/// </param>
	/// <param name="reversedFrom">
	/// The first dummy vertex when ties between dummies go in the reverse of their edge order, as in a graph without
	/// <see cref="LayeredGraph.ModelOrder"/>, or <see cref="int.MaxValue"/> when every tie goes in model order.
	/// </param>
	internal static void Sweep(
		List<List<int>> order,
		List<int>?[] up,
		List<int>?[] down,
		int[] position,
		bool fixedFirst = false,
		bool fixedLast = false,
		(List<double>? Up, List<double>? Down)[]? offsets = null,
		int reversedFrom = int.MaxValue)
	{
		var other = Copy(order);
		var downFirst = SweepFrom(order, up, down, position, upFirst: false, fixedFirst, fixedLast, offsets, reversedFrom);
		var upFirst = SweepFrom(other, up, down, position, upFirst: true, fixedFirst, fixedLast, offsets, reversedFrom);
		if (upFirst < downFirst)
		{
			for (var layer = 0; layer < order.Count; layer++)
			{
				order[layer].Clear();
				order[layer].AddRange(other[layer]);
			}
		}
	}

	/// <summary>
	/// <see cref="Sweeps"/> sweeps that alternate from <paramref name="upFirst"/>'s direction. The last order with the
	/// fewest crossings, the start order among them, is kept. Returns its crossings.
	/// </summary>
	private static long SweepFrom(List<List<int>> order, List<int>?[] up, List<int>?[] down, int[] position, bool upFirst, bool fixedFirst, bool fixedLast, (List<double>? Up, List<double>? Down)[]? offsets, int reversedFrom)
	{
		var best = Copy(order);
		var bestCrossings = Crossings(order, down, position);
		var keys = new List<(double Key, int Vertex)>();
		for (var sweep = 0; sweep < Sweeps; sweep++)
		{
			var downward = sweep % 2 == (upFirst ? 1 : 0);
			for (var step = 1; step < order.Count; step++)
			{
				var layer = downward ? step : order.Count - 1 - step;
				if ((fixedFirst && layer == 0) || (fixedLast && layer == order.Count - 1))
				{
					continue;
				}

				var before = order[downward ? layer - 1 : layer + 1];
				for (var i = 0; i < before.Count; i++)
				{
					position[before[i]] = i;
				}

				var neighbours = downward ? up : down;
				var current = order[layer];
				keys.Clear();
				for (var i = 0; i < current.Count; i++)
				{
					var key = (double)i;
					if (neighbours[current[i]] is { Count: > 0 } adjacent)
					{
						var sum = 0.0;
						var added = offsets?[current[i]] is { } own ? (downward ? own.Up : own.Down) : null;
						for (var a = 0; a < adjacent.Count; a++)
						{
							sum += position[adjacent[a]] + (added?[a] ?? 0);
						}

						key = sum / adjacent.Count;
					}

					keys.Add((key, current[i]));
				}

				// The vertex numbers are the model order: leaves in pre-order, then dummies in edge order.
				if (reversedFrom == int.MaxValue)
				{
					keys.Sort(static (a, b) => a.Key != b.Key ? a.Key.CompareTo(b.Key) : a.Vertex.CompareTo(b.Vertex));
				}
				else
				{
					keys.Sort((a, b) => a.Key != b.Key ? a.Key.CompareTo(b.Key) : a.Vertex >= reversedFrom && b.Vertex >= reversedFrom ? b.Vertex.CompareTo(a.Vertex) : a.Vertex.CompareTo(b.Vertex));
				}
				for (var i = 0; i < current.Count; i++)
				{
					current[i] = keys[i].Vertex;
				}
			}

			var crossings = Crossings(order, down, position);
			if (crossings <= bestCrossings)
			{
				bestCrossings = crossings;
				best = Copy(order);
			}
		}

		for (var layer = 0; layer < order.Count; layer++)
		{
			order[layer].Clear();
			order[layer].AddRange(best[layer]);
		}

		return bestCrossings;
	}

	private static List<List<int>> Copy(List<List<int>> order) => [.. order.Select(l => l.ToList())];

	/// <summary>The crossings of the links between each pair of neighbouring layers.</summary>
	public static long Crossings(List<List<int>> order, List<int>?[] down, int[] position)
	{
		long crossings = 0;
		var links = new List<(int Upper, int Lower)>();
		for (var layer = 0; layer + 1 < order.Count; layer++)
		{
			var (upper, lower) = (order[layer], order[layer + 1]);
			for (var i = 0; i < lower.Count; i++)
			{
				position[lower[i]] = i;
			}

			links.Clear();
			for (var i = 0; i < upper.Count; i++)
			{
				foreach (var next in down[upper[i]] ?? [])
				{
					links.Add((i, position[next]));
				}
			}

			crossings += BilayerCrossings(links, lower.Count);
		}

		return crossings;
	}

	/// <summary>
	/// The crossings of the links between two layers by the accumulator tree of Barth, Jünger and Mutzel (2004),
	/// section 2: the links sorted by their upper end, then their lower end, and the inversions of their lower ends.
	/// </summary>
	private static long BilayerCrossings(List<(int Upper, int Lower)> links, int lowerCount)
	{
		if (links.Count < 2)
		{
			return 0;
		}

		links.Sort(static (a, b) => a.Upper != b.Upper ? a.Upper.CompareTo(b.Upper) : a.Lower.CompareTo(b.Lower));
		var first = 1;
		while (first < lowerCount)
		{
			first *= 2;
		}

		var tree = new long[(2 * first) - 1];
		first--;
		long crossings = 0;
		foreach (var (_, lower) in links)
		{
			var index = lower + first;
			tree[index]++;
			while (index > 0)
			{
				if (index % 2 == 1)
				{
					crossings += tree[index + 1];
				}

				index = (index - 1) / 2;
				tree[index]++;
			}
		}

		return crossings;
	}
}
