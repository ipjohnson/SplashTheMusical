using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// The layer order mermaid's swimlane layout scores ranks with: <c>buildDrivingTree</c> of <c>driving-tree.ts</c>,
/// <c>computeSubtreeCrossCounts</c> of <c>phase2.crossCounts.ts</c>, <c>phase2.multitree.core.ts</c>,
/// <c>buildMultitreeLayerOrder</c> of <c>phase2.multitree.order.ts</c>, and <c>optimizeRanksByCrossings</c> of
/// <c>phase2.crossOptimization.ts</c>. The driving tree keeps only the parents, children and roots the order reads.
/// </summary>
internal static class SwimlaneMultitree
{
	private const int MaxCrossingOptimizationPasses = 4;

	private static int Compare(string a, string b) => JsCollation.Compare(a, b);

	/// <summary>
	/// Lowers each node, highest rank first, to just below its predecessors when the layer order then has fewer
	/// crossings, for up to <see cref="MaxCrossingOptimizationPasses"/> passes.
	/// </summary>
	public static Dictionary<string, int> OptimizeRanksByCrossings(PhaseGraph g, Dictionary<string, int> initialRank)
	{
		var rankOf = new Dictionary<string, int>(initialRank, StringComparer.Ordinal);
		var (preds, _) = SwimlaneLayering.Neighbours(g);
		var laneOf = SwimlaneLanes.Resolver(g);
		var best = TotalCrossings(LayerOrder(g, rankOf, laneOf), g.Edges, rankOf);
		for (var pass = 0; pass < MaxCrossingOptimizationPasses; pass++)
		{
			var changed = false;
			var nodesByRank = new List<string>(g.Nodes);
			JsSort.Sort(nodesByRank, (a, b) => rankOf.GetValueOrDefault(b) - rankOf.GetValueOrDefault(a));
			foreach (var v in nodesByRank)
			{
				var r = rankOf.GetValueOrDefault(v);
				if (r == 0)
				{
					continue;
				}

				var lb = 0;
				foreach (var u in preds.GetValueOrDefault(v) ?? [])
				{
					lb = Math.Max(lb, rankOf.GetValueOrDefault(u) + 1);
				}

				if (lb >= r)
				{
					continue;
				}

				rankOf[v] = lb;
				var score = TotalCrossings(LayerOrder(g, rankOf, laneOf), g.Edges, rankOf);
				if (score < best)
				{
					best = score;
					changed = true;
				}
				else
				{
					rankOf[v] = r;
				}
			}

			if (!changed)
			{
				break;
			}
		}

		return rankOf;
	}

	/// <summary>The crossings between adjacent layers, each edge counted once per layer it spans.</summary>
	private static int TotalCrossings(List<List<string>> layers, List<PhaseEdge> edges, Dictionary<string, int> rankOf)
	{
		var expanded = new List<(string Src, string Dst)>();
		foreach (var e in edges)
		{
			if (!rankOf.TryGetValue(e.Src, out var ru) || !rankOf.TryGetValue(e.Dst, out var rv) || ru == rv)
			{
				continue;
			}

			var (upper, lower, rUpper, rLower) = ru > rv ? (e.Dst, e.Src, rv, ru) : (e.Src, e.Dst, ru, rv);
			for (var layer = rUpper; layer < rLower; layer++)
			{
				expanded.Add((upper, lower));
			}
		}

		var sum = 0;
		for (var i = 0; i + 1 < layers.Count; i++)
		{
			var upperSet = new HashSet<string>(layers[i], StringComparer.Ordinal);
			var lowerIndex = new Dictionary<string, int>(StringComparer.Ordinal);
			for (var j = 0; j < layers[i + 1].Count; j++)
			{
				lowerIndex[layers[i + 1][j]] = j;
			}

			var vs = new List<int>();
			foreach (var (src, dst) in expanded)
			{
				if (upperSet.Contains(src) && lowerIndex.TryGetValue(dst, out var index))
				{
					vs.Add(index);
				}
			}

			sum += SwimlaneLayering.CountInversions(vs);
		}

		return sum;
	}

	private static Comparison<string> ByRankThenId(Dictionary<string, int> rankOf) => (a, b) =>
	{
		var ra = rankOf.GetValueOrDefault(a);
		var rb = rankOf.GetValueOrDefault(b);
		return ra == rb ? Compare(a, b) : ra - rb;
	};

	/// <summary>
	/// <c>buildMultitreeLayerOrder</c>: the nodes emitted into their layers depth first along the driving tree, each
	/// node's children that reach a later layer first by that layer, and then the others by their crossing counts.
	/// </summary>
	public static List<List<string>> LayerOrder(PhaseGraph g, Dictionary<string, int> rankOf, Func<string, string?> laneOf)
	{
		var (parent, children, roots) = DrivingTree(g, rankOf, laneOf);
		foreach (var node in g.Nodes)
		{
			children.TryAdd(node, []);
		}

		var crossCounts = SubtreeCrossCounts(g, rankOf, parent, children, roots);
		var byRankThenId = ByRankThenId(rankOf);
		var rootsSorted = new List<string>(roots);
		JsSort.Sort(rootsSorted, (a, b) => byRankThenId(a, b));

		var minLayer = new Dictionary<string, int>(StringComparer.Ordinal);
		void Annotate(string node)
		{
			var min = rankOf.GetValueOrDefault(node);
			var childList = new List<string>(children.GetValueOrDefault(node) ?? []);
			JsSort.Sort(childList, (a, b) => byRankThenId(a, b));
			foreach (var child in childList)
			{
				Annotate(child);
				if (minLayer.TryGetValue(child, out var childMin))
				{
					min = Math.Min(min, childMin);
				}
			}

			minLayer[node] = min;
		}

		foreach (var root in rootsSorted)
		{
			Annotate(root);
		}

		List<string> OrderChildren(string node)
		{
			var raw = children.GetValueOrDefault(node) ?? [];
			if (raw.Count == 0)
			{
				return [];
			}

			var layer = rankOf.GetValueOrDefault(node);
			var future = new List<(string Child, int Min)>();
			var present = new List<string>();
			var crossMap = crossCounts.GetValueOrDefault(node);
			foreach (var child in raw)
			{
				var min = minLayer.TryGetValue(child, out var m) ? m : layer;
				if (min > layer)
				{
					future.Add((child, min));
				}
				else
				{
					present.Add(child);
				}
			}

			JsSort.Sort(future, (a, b) => a.Min == b.Min ? Compare(a.Child, b.Child) : a.Min - b.Min);
			JsSort.Sort(present, (a, b) =>
			{
				var ca = crossMap?.GetValueOrDefault(a) ?? 0;
				var cb = crossMap?.GetValueOrDefault(b) ?? 0;
				if (ca != cb)
				{
					return ca - cb;
				}

				var ma = minLayer.TryGetValue(a, out var x) ? x : layer;
				var mb = minLayer.TryGetValue(b, out var y) ? y : layer;
				return ma != mb ? ma - mb : Compare(a, b);
			});
			var ordered = new List<string>(future.Count + present.Count);
			foreach (var f in future)
			{
				ordered.Add(f.Child);
			}

			ordered.AddRange(present);
			return ordered;
		}

		var maxRank = 0;
		foreach (var node in g.Nodes)
		{
			maxRank = Math.Max(maxRank, rankOf.GetValueOrDefault(node));
		}

		var layers = new List<List<string>>();
		for (var i = 0; i <= maxRank; i++)
		{
			layers.Add([]);
		}

		var emitted = new HashSet<string>(StringComparer.Ordinal);
		void Emit(string node)
		{
			if (!emitted.Add(node))
			{
				return;
			}

			layers[rankOf.GetValueOrDefault(node)].Add(node);
			foreach (var child in OrderChildren(node))
			{
				Emit(child);
			}
		}

		foreach (var root in rootsSorted)
		{
			Emit(root);
		}

		foreach (var node in g.Nodes)
		{
			if (emitted.Add(node))
			{
				layers[rankOf.GetValueOrDefault(node)].Add(node);
			}
		}

		var distinct = new List<List<string>>(layers.Count);
		foreach (var layer in layers)
		{
			distinct.Add(Distinct(layer));
		}

		return distinct;
	}

	private static List<string> Distinct(List<string> ids)
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var result = new List<string>(ids.Count);
		foreach (var id in ids)
		{
			if (seen.Add(id))
			{
				result.Add(id);
			}
		}

		return result;
	}

	/// <summary>
	/// <c>buildDrivingTree</c>: in topological order, each node's parent is the predecessor in its own lane, else of the
	/// highest rank, else first in topological order, else first by id.
	/// </summary>
	private static (Dictionary<string, string?> Parent, Dictionary<string, List<string>> Children, List<string> Roots) DrivingTree(
		PhaseGraph graph, Dictionary<string, int> rankHint, Func<string, string?> laneOf)
	{
		var g = PhaseGraph.Normalize(graph);
		var (preds, _) = SwimlaneLayering.Neighbours(g);
		foreach (var list in preds.Values)
		{
			JsSort.Sort(list, (a, b) => Compare(a, b));
		}

		var topological = SwimlaneLayering.TopologicalOrder(g);
		var topoOrder = topological ?? SwimlaneLayering.SortedLocale(g.Nodes);
		var topoIndex = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < topoOrder.Count; i++)
		{
			topoIndex[topoOrder[i]] = i;
		}

		var parent = new Dictionary<string, string?>(StringComparer.Ordinal);
		var children = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var node in g.Nodes)
		{
			children[node] = [];
		}

		foreach (var node in topoOrder)
		{
			var candidates = new List<string>();
			foreach (var pred in preds.GetValueOrDefault(node) ?? [])
			{
				if (parent.ContainsKey(pred))
				{
					candidates.Add(pred);
				}
			}

			if (candidates.Count > 0)
			{
				var laneNode = laneOf(node);
				JsSort.Sort(candidates, (a, b) =>
				{
					var laneA = laneOf(a);
					var laneB = laneOf(b);
					var sameA = laneA is not null && laneA == laneNode;
					var sameB = laneB is not null && laneB == laneNode;
					if (sameA != sameB)
					{
						return sameA ? -1 : 1;
					}

					if (rankHint.TryGetValue(a, out var rankA) && rankHint.TryGetValue(b, out var rankB) && rankA != rankB)
					{
						return rankB - rankA;
					}

					var idxA = topoIndex.GetValueOrDefault(a);
					var idxB = topoIndex.GetValueOrDefault(b);
					return idxA != idxB ? idxA - idxB : Compare(a, b);
				});
				parent[node] = candidates[0];
				children[candidates[0]].Add(node);
			}
			else
			{
				parent.TryAdd(node, null);
			}
		}

		foreach (var node in g.Nodes)
		{
			parent.TryAdd(node, null);
		}

		var roots = new List<string>();
		foreach (var node in g.Nodes)
		{
			if (parent[node] is null)
			{
				roots.Add(node);
			}
		}

		roots = Distinct(roots);
		JsSort.Sort(roots, (a, b) =>
		{
			var ta = topoIndex.GetValueOrDefault(a);
			var tb = topoIndex.GetValueOrDefault(b);
			return ta == tb ? Compare(a, b) : ta - tb;
		});
		return (parent, children, roots);
	}

	/// <summary>
	/// <c>computeSubtreeCrossCounts</c>: for each tree edge from a parent to a child, how many graph edges below the
	/// child's subtree pass the parent's layer, plus one when the child is in a later layer.
	/// </summary>
	private static Dictionary<string, Dictionary<string, int>> SubtreeCrossCounts(
		PhaseGraph g, Dictionary<string, int> rankOf, Dictionary<string, string?> treeParent, Dictionary<string, List<string>> treeChildren, List<string> roots)
	{
		var nodes = g.Nodes;
		var indexOf = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < nodes.Count; i++)
		{
			indexOf[nodes[i]] = i;
		}

		var n = nodes.Count;
		var parentIdx = new int[n];
		Array.Fill(parentIdx, -1);
		var depth = new int[n];
		var queue = new Queue<string>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			if (treeParent.GetValueOrDefault(node) is null && indexOf.TryGetValue(node, out var idx))
			{
				parentIdx[idx] = -1;
				depth[idx] = 0;
				if (seen.Add(node))
				{
					queue.Enqueue(node);
				}
			}
		}

		while (queue.Count > 0)
		{
			var current = queue.Dequeue();
			if (!indexOf.TryGetValue(current, out var currentIdx))
			{
				continue;
			}

			foreach (var child in treeChildren.GetValueOrDefault(current) ?? [])
			{
				if (seen.Contains(child) || !indexOf.TryGetValue(child, out var childIdx))
				{
					continue;
				}

				parentIdx[childIdx] = currentIdx;
				depth[childIdx] = depth[currentIdx] + 1;
				seen.Add(child);
				queue.Enqueue(child);
			}
		}

		foreach (var node in nodes)
		{
			if (seen.Add(node) && indexOf.TryGetValue(node, out var idx))
			{
				parentIdx[idx] = -1;
				depth[idx] = 0;
			}
		}

		var maxLog = Math.Max(1, (int)Math.Ceiling(JsMath.Log2(Math.Max(1, n))) + 1);
		var up = new int[maxLog][];
		up[0] = (int[])parentIdx.Clone();
		for (var k = 1; k < maxLog; k++)
		{
			up[k] = new int[n];
			for (var i = 0; i < n; i++)
			{
				var prev = up[k - 1][i];
				up[k][i] = prev == -1 ? -1 : up[k - 1][prev];
			}
		}

		int Lca(int a, int b)
		{
			if (a == -1 || b == -1)
			{
				return -1;
			}

			if (depth[a] < depth[b])
			{
				(a, b) = (b, a);
			}

			var diff = depth[a] - depth[b];
			for (var k = 0; k < maxLog; k++)
			{
				if (((diff >> k) & 1) != 0)
				{
					a = up[k][a];
					if (a == -1)
					{
						return -1;
					}
				}
			}

			if (a == b)
			{
				return a;
			}

			for (var k = maxLog - 1; k >= 0; k--)
			{
				var upA = up[k][a];
				var upB = up[k][b];
				if (upA == -1 || upB == -1)
				{
					continue;
				}

				if (upA != upB)
				{
					a = upA;
					b = upB;
				}
			}

			return up[0][a];
		}

		var ownCounts = new Dictionary<int, int>[n];
		for (var i = 0; i < n; i++)
		{
			ownCounts[i] = [];
		}

		foreach (var edge in g.Edges)
		{
			if (!rankOf.TryGetValue(edge.Src, out var ru) || !rankOf.TryGetValue(edge.Dst, out var rv))
			{
				continue;
			}

			var (src, dst) = (edge.Src, edge.Dst);
			if (ru > rv)
			{
				(src, dst) = (dst, src);
				(ru, rv) = (rv, ru);
			}

			if (ru == rv || !indexOf.TryGetValue(src, out var upperIdx) || !indexOf.TryGetValue(dst, out var lowerIdx))
			{
				continue;
			}

			var lca = Lca(upperIdx, lowerIdx);
			if (lca == -1)
			{
				continue;
			}

			var bucket = ownCounts[lca];
			for (var layer = ru; layer < rv; layer++)
			{
				bucket[layer] = bucket.GetValueOrDefault(layer) + 1;
			}
		}

		var crossCounts = new Dictionary<string, Dictionary<string, int>>(StringComparer.Ordinal);
		var visited = new HashSet<string>(StringComparer.Ordinal);
		Dictionary<int, int> Dfs(string node)
		{
			visited.Add(node);
			var accumulator = indexOf.TryGetValue(node, out var idx) ? new Dictionary<int, int>(ownCounts[idx]) : [];
			foreach (var child in treeChildren.GetValueOrDefault(node) ?? [])
			{
				var childMap = Dfs(child);
				if (rankOf.TryGetValue(node, out var parentLayer))
				{
					if (!crossCounts.TryGetValue(node, out var map))
					{
						map = new Dictionary<string, int>(StringComparer.Ordinal);
						crossCounts[node] = map;
					}

					var value = childMap.GetValueOrDefault(parentLayer);
					if (rankOf.TryGetValue(child, out var childLayer) && childLayer > parentLayer)
					{
						value++;
					}

					map[child] = value;
				}

				foreach (var (layer, count) in childMap)
				{
					accumulator[layer] = accumulator.GetValueOrDefault(layer) + count;
				}
			}

			return accumulator;
		}

		foreach (var root in roots)
		{
			if (!visited.Contains(root))
			{
				Dfs(root);
			}
		}

		foreach (var node in nodes)
		{
			if (!visited.Contains(node))
			{
				Dfs(node);
			}
		}

		return crossCounts;
	}
}
