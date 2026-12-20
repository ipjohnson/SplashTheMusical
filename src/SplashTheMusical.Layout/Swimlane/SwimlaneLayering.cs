using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// Phases 0 to 2 of mermaid's swimlane layout: <c>phase0.helpers.ts</c>, <c>phase1.cycles.ts</c>, the layerings of
/// <c>phase2.laneAwareCompact.ts</c>, <c>phase2.gravity.ts</c> and <c>phase2.longestPath.ts</c>, the rank search of
/// <c>phase2.crossOptimization.ts</c>, and the dummies of <c>phase2.dummies.ts</c>. The pipeline calls the longest path
/// layering only from the gravity layering, with <c>compactSingleInput</c> on and cross-lane edges counted, so the
/// branches it never takes are left out.
/// </summary>
internal static class SwimlaneLayering
{
	public static int Compare(string a, string b) => JsCollation.Compare(a, b);

	public static List<string> SortedLocale(IEnumerable<string> ids)
	{
		var list = new List<string>(ids);
		JsSort.Sort(list, (a, b) => Compare(a, b));
		return list;
	}

	public static List<string> SortedOrdinal(IEnumerable<string> ids)
	{
		var list = new List<string>(ids);
		list.Sort(string.CompareOrdinal);
		return list;
	}

	public static List<List<string>> CopyLayers(List<List<string>> layering)
	{
		var layers = new List<List<string>>(layering.Count);
		foreach (var layer in layering)
		{
			layers.Add(new List<string>(layer));
		}

		return layers;
	}

	private static int MinRankBelow(List<string> successors, Dictionary<string, int> rankOf)
	{
		var min = rankOf.GetValueOrDefault(successors[0]) - 1;
		for (var i = 1; i < successors.Count; i++)
		{
			min = Math.Min(min, rankOf.GetValueOrDefault(successors[i]) - 1);
		}

		return min;
	}

	/// <summary><c>buildInDegreeMap</c>, as the node ids in graph order and their in-degrees.</summary>
	private static Dictionary<string, int> InDegrees(PhaseGraph g)
	{
		var indeg = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var v in g.Nodes)
		{
			indeg[v] = 0;
		}

		foreach (var e in g.Edges)
		{
			indeg[e.Dst] = indeg.GetValueOrDefault(e.Dst) + 1;
		}

		return indeg;
	}

	private static Dictionary<string, List<string>> SortedSuccessors(PhaseGraph g)
	{
		var succs = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var v in g.Nodes)
		{
			succs[v] = [];
		}

		foreach (var e in g.Edges)
		{
			succs[e.Src].Add(e.Dst);
		}

		foreach (var list in succs.Values)
		{
			JsSort.Sort(list, (a, b) => Compare(a, b));
		}

		return succs;
	}

	/// <summary>
	/// <c>sortedZeroInDegreeNodes</c>: the sources sorted by id, with the nodes that have no edge put back in their
	/// slots in source order.
	/// </summary>
	private static List<string> SortedSources(PhaseGraph g, Dictionary<string, int> indeg)
	{
		var sources = new List<string>();
		foreach (var pair in indeg)
		{
			if (pair.Value == 0)
			{
				sources.Add(pair.Key);
			}
		}

		var sorted = SortedLocale(sources);
		var linked = new HashSet<string>(StringComparer.Ordinal);
		foreach (var e in g.Edges)
		{
			linked.Add(e.Src);
			linked.Add(e.Dst);
		}

		bool Unconnected(string id) => !linked.Contains(id) && !g.IsGroup(id);
		var unconnected = new List<string>();
		foreach (var pair in indeg)
		{
			if (pair.Value == 0 && Unconnected(pair.Key))
			{
				unconnected.Add(pair.Key);
			}
		}

		var next = 0;
		var result = new List<string>(sorted.Count);
		foreach (var id in sorted)
		{
			result.Add(Unconnected(id) ? unconnected[next++] : id);
		}

		return result;
	}

	/// <summary><c>topoSortIfAcyclic</c>: Kahn's order with the queue kept in ordinal order, or null on a cycle.</summary>
	public static List<string>? TopologicalOrder(PhaseGraph g)
	{
		var indeg = InDegrees(g);
		var queue = SortedSources(g, indeg);
		var order = new List<string>();
		var adj = SortedSuccessors(g);
		while (queue.Count > 0)
		{
			var u = queue[0];
			queue.RemoveAt(0);
			order.Add(u);
			foreach (var v in adj.GetValueOrDefault(u) ?? [])
			{
				indeg[v] = indeg.GetValueOrDefault(v) - 1;
				if (indeg[v] == 0)
				{
					var i = 0;
					while (i < queue.Count && string.CompareOrdinal(queue[i], v) < 0)
					{
						i++;
					}

					queue.Insert(i, v);
				}
			}
		}

		return order.Count == g.Nodes.Count ? order : null;
	}

	/// <summary><c>topoSortByGenerationIfAcyclic</c>: Kahn's order a generation at a time, each sorted by id.</summary>
	private static List<string>? GenerationOrder(PhaseGraph g)
	{
		var indeg = InDegrees(g);
		var adj = SortedSuccessors(g);
		var frontier = SortedSources(g, indeg);
		var order = new List<string>();
		while (frontier.Count > 0)
		{
			var nextFrontier = new List<string>();
			foreach (var u in frontier)
			{
				order.Add(u);
				foreach (var v in adj.GetValueOrDefault(u) ?? [])
				{
					indeg[v] = indeg.GetValueOrDefault(v) - 1;
					if (indeg[v] == 0)
					{
						nextFrontier.Add(v);
					}
				}
			}

			frontier = SortedLocale(nextFrontier);
		}

		return order.Count == g.Nodes.Count ? order : null;
	}

	/// <summary>
	/// <c>buildPredecessorSuccessorMaps</c> over every edge, each list in edge order.
	/// </summary>
	public static (Dictionary<string, List<string>> Preds, Dictionary<string, List<string>> Succs) Neighbours(PhaseGraph g)
	{
		var preds = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		var succs = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var v in g.Nodes)
		{
			preds[v] = [];
			succs[v] = [];
		}

		foreach (var e in g.Edges)
		{
			succs[e.Src].Add(e.Dst);
			preds[e.Dst].Add(e.Src);
		}

		return (preds, succs);
	}

	/// <summary><c>buildLayersFromRanks</c>.</summary>
	private static List<List<string>> LayersFromRanks(PhaseGraph g, List<string> order, Dictionary<string, int> rankOf, bool skipGroups)
	{
		var maxRank = 0;
		foreach (var v in g.Nodes)
		{
			if (skipGroups && g.IsGroup(v))
			{
				continue;
			}

			maxRank = Math.Max(maxRank, rankOf.GetValueOrDefault(v));
		}

		var layers = new List<List<string>>();
		for (var i = 0; i <= maxRank; i++)
		{
			layers.Add([]);
		}

		foreach (var v in order)
		{
			if (skipGroups && g.IsGroup(v))
			{
				continue;
			}

			layers[Math.Max(0, rankOf.GetValueOrDefault(v))].Add(v);
		}

		return layers;
	}

	/// <summary>
	/// <c>removeCycles_DFS</c>: a depth-first search from the sources and then every other node in graph order, each
	/// node's edges taken by target and id, and every back edge reversed.
	/// </summary>
	public static PhaseGraph RemoveCycles(PhaseGraph graph)
	{
		var gn = PhaseGraph.Normalize(graph);
		var adj = new Dictionary<string, List<PhaseEdge>>(StringComparer.Ordinal);
		foreach (var v in gn.Nodes)
		{
			adj[v] = [];
		}

		foreach (var e in gn.Edges)
		{
			adj[e.Src].Add(e);
		}

		foreach (var list in adj.Values)
		{
			JsSort.Sort(list, (a, b) => a.Dst == b.Dst ? Compare(a.Id, b.Id) : Compare(a.Dst, b.Dst));
		}

		var color = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var v in gn.Nodes)
		{
			color[v] = 0;
		}

		var reversed = new HashSet<string>(StringComparer.Ordinal);
		void Dfs(string u)
		{
			color[u] = 1;
			foreach (var e in adj.GetValueOrDefault(u) ?? [])
			{
				var state = color.GetValueOrDefault(e.Dst);
				if (state == 0)
				{
					Dfs(e.Dst);
				}
				else if (state == 1)
				{
					reversed.Add($"{e.Id}:{e.Src}->{e.Dst}");
				}
			}

			color[u] = 2;
		}

		var inDegree = InDegrees(gn);
		foreach (var v in gn.Nodes)
		{
			if (inDegree.GetValueOrDefault(v) == 0 && color[v] == 0)
			{
				Dfs(v);
			}
		}

		foreach (var v in gn.Nodes)
		{
			if (inDegree.GetValueOrDefault(v) != 0 && color[v] == 0)
			{
				Dfs(v);
			}
		}

		var edges = new List<PhaseEdge>(gn.Edges.Count);
		foreach (var e in gn.Edges)
		{
			edges.Add(reversed.Contains($"{e.Id}:{e.Src}->{e.Dst}") ? new PhaseEdge(e.Id, e.Dst, e.Src, e.Ref) : e);
		}

		return new PhaseGraph
		{
			Nodes = [.. gn.Nodes],
			Edges = edges,
			Layout = gn.Layout,
			NodeById = new Dictionary<string, SwimlaneNode>(gn.NodeById, StringComparer.Ordinal),
			NodeOrder = [.. gn.NodeOrder],
		};
	}

	/// <summary>
	/// <c>assignLayers_LaneAwareCompact</c>: in topological order, each node goes one rank below its predecessors in its
	/// own lane, level with those in other lanes, and below the last node placed in its lane.
	/// </summary>
	public static (List<List<string>> Layers, Dictionary<string, int> RankOf) LaneAwareCompact(PhaseGraph gAcyclic, string direction)
	{
		var g = PhaseGraph.Normalize(gAcyclic);
		var ranked = direction == "LR" ? GenerationOrder(g) : TopologicalOrder(g);
		var order = ranked ?? SortedOrdinal(g.Nodes);
		var topLaneOf = SwimlaneLanes.Resolver(g);
		string LaneOf(string id) => topLaneOf(id) ?? id;

		var rankOf = new Dictionary<string, int>(StringComparer.Ordinal);
		var nextFree = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var v in order)
		{
			if (g.IsGroup(v))
			{
				continue;
			}

			var rank = 0;
			foreach (var e in g.Incoming(v))
			{
				var weight = LaneOf(e.Src) == LaneOf(v) ? 1 : 0;
				rank = Math.Max(rank, rankOf.GetValueOrDefault(e.Src) + weight);
			}

			var lane = LaneOf(v);
			var placed = Math.Max(rank, nextFree.GetValueOrDefault(lane));
			rankOf[v] = placed;
			nextFree[lane] = placed + 1;
		}

		return (LayersFromRanks(g, order, rankOf, skipGroups: true), rankOf);
	}

	/// <summary>
	/// <c>assignLayers_Gravity</c>: longest path ranks, relaxed toward the mean of each node's neighbours for up to
	/// <c>LAYERING.GRAVITY_ITERATIONS</c> sweeps, then made feasible again.
	/// </summary>
	public static (List<List<string>> Layers, Dictionary<string, int> RankOf) Gravity(PhaseGraph gAcyclic, bool optimizeRanksByCrossings)
	{
		const int Iterations = 8;
		var g = PhaseGraph.Normalize(gAcyclic);
		var rankOf = new Dictionary<string, int>(LongestPath(g, optimizeRanksByCrossings), StringComparer.Ordinal);
		var (preds, succs) = Neighbours(g);
		var topological = TopologicalOrder(g);
		var order = topological ?? [.. g.Nodes];
		var revOrder = new List<string>(order);
		revOrder.Reverse();

		int ClampFeasible(string v, int desired)
		{
			var lb = 0;
			foreach (var u in preds.GetValueOrDefault(v) ?? [])
			{
				lb = Math.Max(lb, rankOf.GetValueOrDefault(u) + 1);
			}

			var s = succs.GetValueOrDefault(v) ?? [];
			var ub = s.Count > 0 ? MinRankBelow(s, rankOf) : Math.Max(lb, desired);
			return Math.Min(Math.Max(desired, lb), ub);
		}

		bool Relax(List<string> nodeOrder)
		{
			var changed = false;
			foreach (var v in nodeOrder)
			{
				var ps = preds.GetValueOrDefault(v) ?? [];
				var ss = succs.GetValueOrDefault(v) ?? [];
				if (ps.Count == 0 && ss.Count == 0)
				{
					continue;
				}

				double own = rankOf.GetValueOrDefault(v);
				var predAvg = own;
				if (ps.Count > 0)
				{
					var sum = 0.0;
					foreach (var u in ps)
					{
						sum = sum + rankOf.GetValueOrDefault(u) + 1;
					}

					predAvg = sum / ps.Count;
				}

				var succAvg = own;
				if (ss.Count > 0)
				{
					var sum = 0.0;
					foreach (var w in ss)
					{
						sum = sum + rankOf.GetValueOrDefault(w) - 1;
					}

					succAvg = sum / ss.Count;
				}

				var desired = (int)JsMath.Round((predAvg + succAvg) / 2);
				var clamped = ClampFeasible(v, desired);
				if (!rankOf.TryGetValue(v, out var current) || clamped != current)
				{
					rankOf[v] = clamped;
					changed = true;
				}
			}

			return changed;
		}

		for (var it = 0; it < Iterations; it++)
		{
			var forward = Relax(order);
			var backward = Relax(revOrder);
			if (!forward && !backward)
			{
				break;
			}
		}

		foreach (var v in order)
		{
			var lb = 0;
			foreach (var u in preds.GetValueOrDefault(v) ?? [])
			{
				lb = Math.Max(lb, rankOf.GetValueOrDefault(u) + 1);
			}

			if (rankOf.GetValueOrDefault(v) < lb)
			{
				rankOf[v] = lb;
			}
		}

		foreach (var v in revOrder)
		{
			var s = succs.GetValueOrDefault(v) ?? [];
			if (s.Count > 0)
			{
				var ub = MinRankBelow(s, rankOf);
				if (rankOf.GetValueOrDefault(v) > ub)
				{
					rankOf[v] = ub;
				}
			}
		}

		return (LayersFromRanks(g, order, rankOf, skipGroups: false), rankOf);
	}

	/// <summary>
	/// <c>assignLayers_LongestPath</c> with <c>compactSingleInput</c>: a node with one predecessor in another lane
	/// takes its rank, and every other node goes one below its lowest predecessor.
	/// </summary>
	private static Dictionary<string, int> LongestPath(PhaseGraph gAcyclic, bool optimizeRanksByCrossings)
	{
		var g = PhaseGraph.Normalize(gAcyclic);
		var topological = TopologicalOrder(g);
		var order = topological ?? SortedOrdinal(g.Nodes);
		var topLaneOf = SwimlaneLanes.Resolver(g);
		var rankOf = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var v in order)
		{
			var inc = g.Incoming(v);
			if (inc.Count == 0)
			{
				rankOf[v] = 0;
			}
			else if (inc.Count == 1)
			{
				var u = inc[0].Src;
				rankOf[v] = topLaneOf(u) != topLaneOf(v) ? rankOf.GetValueOrDefault(u) : rankOf.GetValueOrDefault(u) + 1;
			}
			else
			{
				var max = rankOf.GetValueOrDefault(inc[0].Src) + 1;
				for (var i = 1; i < inc.Count; i++)
				{
					max = Math.Max(max, rankOf.GetValueOrDefault(inc[i].Src) + 1);
				}

				rankOf[v] = max;
			}
		}

		return optimizeRanksByCrossings ? SwimlaneMultitree.OptimizeRanksByCrossings(g, rankOf) : rankOf;
	}

	/// <summary>
	/// <c>makeProperLayering</c>: a dummy node in each layer a longer edge crosses, made in the order of the edges'
	/// ids and ends, and the edge split into a chain through them.
	/// </summary>
	public static (List<List<string>> Layers, PhaseGraph WithDummies) MakeProper(List<List<string>> layering, Dictionary<string, int> rankOf, PhaseGraph gAcyclic)
	{
		var g = PhaseGraph.Normalize(gAcyclic);
		var layers = CopyLayers(layering);
		var nodeById = new Dictionary<string, SwimlaneNode>(g.NodeById, StringComparer.Ordinal);
		var dummies = new List<string>();
		var dummySeq = 0;

		string AddDummyAt(int layer)
		{
			var id = $"placeholder-{dummySeq++}";
			var placeholder = new SwimlaneNode { Id = id, Width = 0, Height = 0 };
			nodeById[id] = placeholder;
			dummies.Add(id);
			while (layers.Count <= layer)
			{
				layers.Add([]);
			}

			layers[layer].Add(id);
			rankOf[id] = layer;
			return id;
		}

		var sorted = new List<PhaseEdge>(g.Edges);
		JsSort.Sort(sorted, (a, b) => a.Id == b.Id ? a.Src == b.Src ? Compare(a.Dst, b.Dst) : Compare(a.Src, b.Src) : Compare(a.Id, b.Id));

		var edges = new List<PhaseEdge>();
		foreach (var e in sorted)
		{
			var rU = rankOf.GetValueOrDefault(e.Src);
			var rV = rankOf.GetValueOrDefault(e.Dst);
			if (rV - rU <= 1)
			{
				edges.Add(e);
				continue;
			}

			var prev = e.Src;
			for (int layer = rU + 1, k = 0; layer < rV; layer++, k++)
			{
				var d = AddDummyAt(layer);
				edges.Add(new PhaseEdge($"{e.Id}#{k}", prev, d, e.Ref));
				prev = d;
			}

			edges.Add(new PhaseEdge($"{e.Id}#{Math.Max(rV - rU - 1, 0)}", prev, e.Dst, e.Ref));
		}

		var known = new HashSet<string>(g.Nodes, StringComparer.Ordinal);
		var nodes = new List<string>(g.Nodes);
		foreach (var id in dummies)
		{
			if (!known.Contains(id))
			{
				nodes.Add(id);
			}
		}
		var withDummies = new PhaseGraph
		{
			Nodes = nodes,
			Edges = edges,
			Layout = g.Layout,
			NodeById = nodeById,
			NodeOrder = [.. g.NodeOrder, .. dummies],
		};
		return (layers, withDummies);
	}

	/// <summary><c>countInversions</c>, by merge sort.</summary>
	public static int CountInversions(List<int> values)
	{
		var tmp = new int[values.Count];
		int Count(int left, int right)
		{
			if (right - left <= 1)
			{
				return 0;
			}

			var mid = (left + right) >> 1;
			var inversions = Count(left, mid) + Count(mid, right);
			int i = left, j = mid, k = left;
			while (i < mid || j < right)
			{
				if (j >= right || (i < mid && values[i] <= values[j]))
				{
					tmp[k++] = values[i++];
				}
				else
				{
					tmp[k++] = values[j++];
					inversions += mid - i;
				}
			}

			for (var t = left; t < right; t++)
			{
				values[t] = tmp[t];
			}

			return inversions;
		}

		return Count(0, values.Count);
	}
}
