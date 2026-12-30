using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// Phase 3 of mermaid's swimlane layout, <c>orderLayers</c> of <c>phase3.ordering.ts</c>: three rounds of a downward
/// and an upward sweep, each sorting every layer's nodes lane by lane by the median of their neighbours and then
/// swapping neighbours of one lane while that removes crossings. Also <c>optimizeTopLaneOrder</c> of
/// <c>laneOrdering.ts</c>, the lane order <c>swimlane.automaticLaneOrdering</c> asks for.
/// </summary>
internal static class SwimlaneOrdering
{
	private const int AutomaticLaneOrderingRestarts = 8;

	private static int Compare(string a, string b) => JsCollation.Compare(a, b);

	public static List<List<string>> OrderLayers(List<List<string>> layering, PhaseGraph gWithDummies, List<string>? preferredLaneOrder)
	{
		var layers = SwimlaneLayering.CopyLayers(layering);
		var edges = gWithDummies.Edges;
		var topLaneOf = SwimlaneLanes.Resolver(gWithDummies);
		var laneOrder = SwimlaneLanes.Order(gWithDummies, preferredLaneOrder);
		for (var s = 0; s < 3; s++)
		{
			for (var i = 1; i < layers.Count; i++)
			{
				layers[i] = ReorderLayer(layers[i - 1], layers[i], edges, down: true, topLaneOf, laneOrder);
				layers[i] = TransposeImprove(layers[i - 1], layers[i], edges, i + 1 < layers.Count ? layers[i + 1] : null, topLaneOf);
			}

			for (var i = layers.Count - 2; i >= 0; i--)
			{
				layers[i] = ReorderLayer(layers[i + 1], layers[i], edges, down: false, topLaneOf, laneOrder);
				layers[i] = TransposeImprove(layers[i + 1], layers[i], edges, i - 1 >= 0 ? layers[i - 1] : null, topLaneOf);
			}
		}

		return layers;
	}

	private static Dictionary<string, int> LayerIndex(List<string> layer)
	{
		var index = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < layer.Count; i++)
		{
			index[layer[i]] = i;
		}

		return index;
	}

	private static double Median(List<int> values)
	{
		if (values.Count == 0)
		{
			return double.PositiveInfinity;
		}

		var a = new List<int>(values);
		a.Sort();
		var n = a.Count;
		return n % 2 == 1 ? a[(n - 1) / 2] : 0.5 * (a[(n / 2) - 1] + a[n / 2]);
	}

	private static double Barycenter(List<int> values)
	{
		if (values.Count == 0)
		{
			return double.PositiveInfinity;
		}

		var sum = 0.0;
		foreach (var v in values)
		{
			sum += v;
		}

		return sum / values.Count;
	}

	private static List<string> SortByHeuristic(List<string> nodes, Dictionary<string, List<int>> neighbours, Dictionary<string, int> currentIndex)
	{
		var sorted = new List<string>(nodes);
		JsSort.Sort(sorted, (a, b) =>
		{
			var sa = Median(neighbours.GetValueOrDefault(a) ?? []);
			var sb = Median(neighbours.GetValueOrDefault(b) ?? []);
			if (sa == sb)
			{
				var ia = currentIndex.GetValueOrDefault(a);
				var ib = currentIndex.GetValueOrDefault(b);
				return ia != ib ? ia - ib : Compare(a, b);
			}

			if (!double.IsFinite(sa))
			{
				return 1;
			}

			return !double.IsFinite(sb) ? -1 : sa - sb;
		});
		return sorted;
	}

	private static List<string> ReorderLayer(List<string> fixedLayer, List<string> targetLayer, List<PhaseEdge> edges, bool down,
		Func<string, string?> topLaneOf, List<string> laneOrder)
	{
		var fixedIndex = LayerIndex(fixedLayer);
		var currentIndex = LayerIndex(targetLayer);
		var neighbours = new Dictionary<string, List<int>>(StringComparer.Ordinal);
		foreach (var v in targetLayer)
		{
			neighbours[v] = [];
		}

		foreach (var e in edges)
		{
			if (down)
			{
				if (fixedIndex.TryGetValue(e.Src, out var at) && neighbours.TryGetValue(e.Dst, out var list))
				{
					list.Add(at);
				}
			}
			else if (fixedIndex.TryGetValue(e.Dst, out var at) && neighbours.TryGetValue(e.Src, out var list))
			{
				list.Add(at);
			}
		}

		if (laneOrder.Count == 0)
		{
			return SortByHeuristic(targetLayer, neighbours, currentIndex);
		}

		var byLane = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		var nullNodes = new List<string>();
		foreach (var id in targetLayer)
		{
			var lane = topLaneOf(id);
			if (lane is null)
			{
				nullNodes.Add(id);
			}
			else
			{
				if (!byLane.TryGetValue(lane, out var list))
				{
					list = [];
					byLane[lane] = list;
				}

				list.Add(id);
			}
		}

		var result = new List<string>();
		foreach (var lane in laneOrder)
		{
			if (byLane.TryGetValue(lane, out var inLane) && inLane.Count > 0)
			{
				result.AddRange(SortByHeuristic(inLane, neighbours, currentIndex));
			}
		}

		if (nullNodes.Count > 0)
		{
			foreach (var nid in SortByHeuristic(nullNodes, neighbours, currentIndex))
			{
				var bc = Barycenter(neighbours.GetValueOrDefault(nid) ?? []);
				var bestIdx = result.Count;
				if (double.IsFinite(bc))
				{
					for (var i = 0; i < result.Count; i++)
					{
						if (bc < Barycenter(neighbours.GetValueOrDefault(result[i]) ?? []))
						{
							bestIdx = i;
							break;
						}
					}
				}

				result.Insert(bestIdx, nid);
			}
		}

		return result;
	}

	private static int CrossingsBetween(List<string> upper, List<string> lower, List<PhaseEdge> edges)
	{
		var upperIndex = LayerIndex(upper);
		var lowerIndex = LayerIndex(lower);
		var pairs = new List<(int U, int V)>();
		foreach (var e in edges)
		{
			if (upperIndex.TryGetValue(e.Src, out var u) && lowerIndex.TryGetValue(e.Dst, out var v))
			{
				pairs.Add((u, v));
			}
		}

		pairs.Sort((a, b) => a.U == b.U ? a.V - b.V : a.U - b.U);
		var lowerIndexes = new List<int>(pairs.Count);
		foreach (var pair in pairs)
		{
			lowerIndexes.Add(pair.V);
		}

		return SwimlaneLayering.CountInversions(lowerIndexes);
	}

	private static List<string> TransposeImprove(List<string> upper, List<string> current, List<PhaseEdge> edges, List<string>? next,
		Func<string, string?> topLaneOf)
	{
		var best = new List<string>(current);
		var upperSet = new HashSet<string>(upper, StringComparer.Ordinal);
		var layerSet = new HashSet<string>(current, StringComparer.Ordinal);
		var edgesIn = new List<PhaseEdge>();
		foreach (var e in edges)
		{
			if (upperSet.Contains(e.Src) && layerSet.Contains(e.Dst))
			{
				edgesIn.Add(e);
			}
		}

		var edgesOut = new List<PhaseEdge>();
		if (next is not null)
		{
			var nextSet = new HashSet<string>(next, StringComparer.Ordinal);
			foreach (var e in edges)
			{
				if (layerSet.Contains(e.Src) && nextSet.Contains(e.Dst))
				{
					edgesOut.Add(e);
				}
			}
		}

		int Score(List<string> order) =>
			CrossingsBetween(upper, order, edgesIn) + (next is not null ? CrossingsBetween(order, next, edgesOut) : 0);

		var laneOf = new Dictionary<string, string?>(StringComparer.Ordinal);
		foreach (var id in current)
		{
			laneOf[id] = topLaneOf(id);
		}

		var improved = true;
		var bestScore = Score(best);
		while (improved)
		{
			improved = false;
			for (var i = 0; i + 1 < best.Count; i++)
			{
				if (laneOf.GetValueOrDefault(best[i]) != laneOf.GetValueOrDefault(best[i + 1]))
				{
					continue;
				}

				(best[i], best[i + 1]) = (best[i + 1], best[i]);
				var score = Score(best);
				if (score < bestScore)
				{
					bestScore = score;
					improved = true;
				}
				else
				{
					(best[i], best[i + 1]) = (best[i + 1], best[i]);
				}
			}
		}

		return best;
	}

	/// <summary>
	/// <c>optimizeTopLaneOrder</c>: the lane order with the least weighted distance between lanes joined by edges, from
	/// greedy swaps on the source order and on eight seeded shuffles of it, the nearest to the source order on a tie.
	/// </summary>
	public static List<string> OptimizeTopLaneOrder(PhaseGraph g)
	{
		var sourceOrder = SwimlaneLanes.SourceOrder(g);
		if (sourceOrder.Count < 2)
		{
			return sourceOrder;
		}

		var weights = WeightedLaneEdges(g, sourceOrder);
		if (weights.Count == 0)
		{
			return sourceOrder;
		}

		var sourceIndex = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < sourceOrder.Count; i++)
		{
			sourceIndex[sourceOrder[i]] = i;
		}

		var best = GreedySwitch(sourceOrder, weights, sourceIndex);
		for (var i = 0; i < AutomaticLaneOrderingRestarts; i++)
		{
			var candidate = GreedySwitch(Shuffle(sourceOrder, SeedForRestart(sourceOrder, weights, i)), weights, sourceIndex);
			if (candidate.Cost != best.Cost ? candidate.Cost < best.Cost : candidate.SourceDistance < best.SourceDistance)
			{
				best = candidate;
			}
		}

		return best.Order;
	}

	private sealed class LaneWeight(string a, string b)
	{
		public string A { get; } = a;

		public string B { get; } = b;

		public int Weight { get; set; } = 1;
	}

	private static List<LaneWeight> WeightedLaneEdges(PhaseGraph g, List<string> sourceOrder)
	{
		var sourceIndex = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < sourceOrder.Count; i++)
		{
			sourceIndex[sourceOrder[i]] = i;
		}

		var topLaneOf = SwimlaneLanes.Resolver(g);
		var weights = new Dictionary<string, LaneWeight>(StringComparer.Ordinal);
		var list = new List<LaneWeight>();
		foreach (var edge in g.Layout.Edges)
		{
			if (edge.IsLayoutOnly || string.IsNullOrEmpty(edge.Start) || string.IsNullOrEmpty(edge.End)
				|| !g.NodeById.ContainsKey(edge.Start) || !g.NodeById.ContainsKey(edge.End))
			{
				continue;
			}

			var laneA = topLaneOf(edge.Start);
			var laneB = topLaneOf(edge.End);
			if (string.IsNullOrEmpty(laneA) || string.IsNullOrEmpty(laneB) || laneA == laneB
				|| !sourceIndex.TryGetValue(laneA, out var ia) || !sourceIndex.TryGetValue(laneB, out var ib))
			{
				continue;
			}

			var (a, b) = ia <= ib ? (laneA, laneB) : (laneB, laneA);
			var key = $"{a}\0{b}";
			if (weights.TryGetValue(key, out var existing))
			{
				existing.Weight++;
			}
			else
			{
				var weight = new LaneWeight(a, b);
				weights[key] = weight;
				list.Add(weight);
			}
		}

		return list;
	}

	private static int Cost(List<string> order, List<LaneWeight> weights)
	{
		var position = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < order.Count; i++)
		{
			position[order[i]] = i;
		}

		var cost = 0;
		foreach (var w in weights)
		{
			if (position.TryGetValue(w.A, out var ai) && position.TryGetValue(w.B, out var bi))
			{
				cost += w.Weight * Math.Abs(ai - bi);
			}
		}

		return cost;
	}

	private static (List<string> Order, int Cost, int SourceDistance) GreedySwitch(List<string> start, List<LaneWeight> weights, Dictionary<string, int> sourceIndex)
	{
		var order = new List<string>(start);
		var cost = Cost(order, weights);
		var changed = true;
		var sweeps = 0;
		var maxSweeps = Math.Max(1, order.Count);
		while (changed && sweeps < maxSweeps)
		{
			changed = false;
			sweeps++;
			for (var i = 0; i + 1 < order.Count; i++)
			{
				(order[i], order[i + 1]) = (order[i + 1], order[i]);
				var nextCost = Cost(order, weights);
				if (nextCost < cost)
				{
					cost = nextCost;
					changed = true;
				}
				else
				{
					(order[i], order[i + 1]) = (order[i + 1], order[i]);
				}
			}
		}

		var distance = 0;
		for (var i = 0; i < order.Count; i++)
		{
			distance += Math.Abs(i - (sourceIndex.TryGetValue(order[i], out var at) ? at : i));
		}

		return (order, cost, distance);
	}

	private static uint SeedForRestart(List<string> sourceOrder, List<LaneWeight> weights, int restart)
	{
		var sorted = new List<LaneWeight>(weights);
		JsSort.Sort(sorted, (a, b) => a.A == b.A ? Compare(a.B, b.B) : Compare(a.A, b.A));
		var parts = new string[sorted.Count];
		for (var i = 0; i < sorted.Count; i++)
		{
			parts[i] = $"{sorted[i].A}:{sorted[i].B}:{sorted[i].Weight}";
		}

		var signature = string.Join('|', parts);
		var text = $"{string.Join('|', sourceOrder)}#{signature}#{restart}";
		var hash = 2166136261u;
		foreach (var c in text)
		{
			hash ^= c;
			hash = unchecked(hash * 16777619u);
		}

		return hash;
	}

	/// <summary><c>deterministicShuffle</c>: a Fisher–Yates shuffle driven by mulberry32.</summary>
	private static List<string> Shuffle(List<string> order, uint seed)
	{
		var shuffled = new List<string>(order);
		var state = seed;
		double Random()
		{
			state = unchecked(state + 0x6d2b79f5u);
			var t = state;
			t = unchecked((t ^ (t >> 15)) * (t | 1));
			t ^= unchecked(t + ((t ^ (t >> 7)) * (t | 61)));
			return (t ^ (t >> 14)) / 4294967296.0;
		}

		for (var i = shuffled.Count - 1; i > 0; i--)
		{
			var j = (int)Math.Floor(Random() * (i + 1));
			(shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
		}

		return shuffled;
	}
}
