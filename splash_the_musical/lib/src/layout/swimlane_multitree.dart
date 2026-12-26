// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneMultitree {

	static int compare(String a, String b) {
		return JsCollation.compare(a, b);
	}

	static Map<String, int> optimizeRanksByCrossings(PhaseGraph g, Map<String, int> initialRank) {
		Map<String, int> rankOf = Map<String, int>.of(initialRank);
		(Map<String, List<String>>, Map<String, List<String>>) t2416_t = SwimlaneLayering.neighbours(g);
		Map<String, List<String>>? preds = t2416_t.$1;
		String? Function(String) laneOf = SwimlaneLanes.resolver(g);
		int best = SwimlaneMultitree.totalCrossings(SwimlaneMultitree.layerOrder(g, rankOf, laneOf), g.edges, rankOf);
		for (int pass = 0; pass < 4; pass++) {
			bool changed = false;
			List<String> nodesByRank = List.of(g.nodes);
			JsSort.sort<String>(nodesByRank, (String a, String b) => ((dictionaryGetValueOrDefault<String, int>(rankOf, b, 0)) - (dictionaryGetValueOrDefault<String, int>(rankOf, a, 0))).toDouble());
			List<String> t2417_l = nodesByRank;
			int t2418_n = t2417_l.length;
			for (int t2419_i = 0; t2419_i < t2418_n; t2419_i++) {
				String v = t2417_l[t2419_i];
				{
					int r = dictionaryGetValueOrDefault<String, int>(rankOf, v, 0);
					if (r == 0) {
						continue;
					}
					int lb = 0;
					List<String> t2420_l = (preds![v]) ?? (<String>[]);
					int t2421_n = t2420_l.length;
					for (int t2422_i = 0; t2422_i < t2421_n; t2422_i++) {
						String u = t2420_l[t2422_i];
						{
							lb = math.max(lb, (dictionaryGetValueOrDefault<String, int>(rankOf, u, 0)) + 1);
						}
					}
					if (lb >= r) {
						continue;
					}
					rankOf[v] = lb;
					int score = SwimlaneMultitree.totalCrossings(SwimlaneMultitree.layerOrder(g, rankOf, laneOf), g.edges, rankOf);
					if (score < best) {
						best = score;
						changed = true;
					} else {
						rankOf[v] = r;
					}
				}
			}
			if (!changed) {
				break;
			}
		}
		return rankOf;
	}

	static int totalCrossings(List<List<String>> layers, List<PhaseEdge> edges, Map<String, int> rankOf) {
		List<(String, String)> expanded = <(String, String)>[];
		List<PhaseEdge> t2423_l = edges;
		int t2424_n = t2423_l.length;
		for (int t2425_i = 0; t2425_i < t2424_n; t2425_i++) {
			PhaseEdge e = t2423_l[t2425_i];
			{
				Int32List ru = Int32List(1);
				Int32List rv = Int32List(1);
				if (((!(dictionaryTryGetValue<String, int>(rankOf, e.src, ru, 0))) || (!(dictionaryTryGetValue<String, int>(rankOf, e.dst, rv, 0)))) || (ru[0] == rv[0])) {
					continue;
				}
				(String, String, int, int) t2426_t = (ru[0] > rv[0]) ? (e.dst, e.src, rv[0], ru[0]) : (e.src, e.dst, ru[0], rv[0]);
				String? upper = t2426_t.$1;
				String? lower = t2426_t.$2;
				int rUpper = t2426_t.$3;
				int rLower = t2426_t.$4;
				for (int layer = rUpper; layer < rLower; layer++) {
					expanded.add((upper!, lower!));
				}
			}
		}
		int sum = 0;
		for (int i = 0; (i + 1) < layers.length; i++) {
			Set<String> upperSet = Set.of(layers[i]);
			Map<String, int> lowerIndex = <String, int>{};
			for (int j = 0; j < layers[i + 1].length; j++) {
				lowerIndex[layers[i + 1][j]] = j;
			}
			List<int> vs = <int>[];
			List<(String, String)> t2427_l = expanded;
			int t2428_n = t2427_l.length;
			for (int t2429_i = 0; t2429_i < t2428_n; t2429_i++) {
				(String, String) t2430_e = t2427_l[t2429_i];
				String src = t2430_e.$1;
				String dst = t2430_e.$2;
				{
					Int32List index = Int32List(1);
					if (upperSet.contains(src!) && (dictionaryTryGetValue<String, int>(lowerIndex, dst!, index, 0))) {
						vs.add(index[0]);
					}
				}
			}
			sum += SwimlaneLayering.countInversions(vs);
		}
		return sum;
	}

	static int Function(String, String) byRankThenId(Map<String, int> rankOf) {
		return (String a, String b) {
			int ra = dictionaryGetValueOrDefault<String, int>(rankOf, a, 0);
			int rb = dictionaryGetValueOrDefault<String, int>(rankOf, b, 0);
			return (ra == rb) ? SwimlaneMultitree.compare(a, b) : (ra - rb);
		};
	}

	static List<List<String>> layerOrder(PhaseGraph g, Map<String, int> rankOf, String? Function(String) laneOf) {
		(Map<String, String?>, Map<String, List<String>>, List<String>) t2431_t = SwimlaneMultitree.drivingTree(g, rankOf, laneOf);
		Map<String, String?>? parent = t2431_t.$1;
		Map<String, List<String>>? children = t2431_t.$2;
		List<String>? roots = t2431_t.$3;
		List<String> t2432_l = g.nodes;
		int t2433_n = t2432_l.length;
		for (int t2434_i = 0; t2434_i < t2433_n; t2434_i++) {
			String node = t2432_l[t2434_i];
			{
				dictionaryTryAdd(children!, node, <String>[]);
			}
		}
		Map<String, Map<String, int>> crossCounts = SwimlaneMultitree.subtreeCrossCounts(g, rankOf, parent!, children!, roots!);
		int Function(String, String) byRankThenId = SwimlaneMultitree.byRankThenId(rankOf);
		List<String> rootsSorted = List.of(roots!);
		JsSort.sort<String>(rootsSorted, (String a, String b) => byRankThenId(a, b).toDouble());
		Map<String, int> minLayer = <String, int>{};
		void annotate(String node) {
			int min = dictionaryGetValueOrDefault<String, int>(rankOf, node, 0);
			List<String> childList = List.of((children![node]) ?? (<String>[]));
			JsSort.sort<String>(childList, (String a, String b) => byRankThenId(a, b).toDouble());
			List<String> t2435_l = childList;
			int t2436_n = t2435_l.length;
			for (int t2437_i = 0; t2437_i < t2436_n; t2437_i++) {
				String child = t2435_l[t2437_i];
				{
					annotate(child);
					Int32List childMin = Int32List(1);
					if (dictionaryTryGetValue<String, int>(minLayer, child, childMin, 0)) {
						min = math.min(min, childMin[0]);
					}
				}
			}
			minLayer[node] = min;
		}
		List<String> orderChildren(String node) {
			List<String> raw = (children![node]) ?? (<String>[]);
			if (raw.length == 0) {
				return <String>[];
			}
			int layer = dictionaryGetValueOrDefault<String, int>(rankOf, node, 0);
			List<(String, int)> future = <(String, int)>[];
			List<String> present = <String>[];
			Map<String, int>? crossMap = crossCounts[node];
			List<String> t2438_l = raw;
			int t2439_n = t2438_l.length;
			for (int t2440_i = 0; t2440_i < t2439_n; t2440_i++) {
				String child = t2438_l[t2440_i];
				{
					Int32List m = Int32List(1);
					int min = (dictionaryTryGetValue<String, int>(minLayer, child, m, 0)) ? m[0] : layer;
					if (min > layer) {
						future.add((child, min));
					} else {
						present.add(child);
					}
				}
			}
			JsSort.sort<(String, int)>(future, ((String, int) a, (String, int) b) => ((a.$2 == b.$2) ? SwimlaneMultitree.compare(a.$1, b.$1) : (a.$2 - b.$2)).toDouble());
			JsSort.sort<String>(present, (String a, String b) {
				int ca = (crossMap == null) ? 0 : (dictionaryGetValueOrDefault<String, int>(crossMap!, a, 0));
				int cb = (crossMap == null) ? 0 : (dictionaryGetValueOrDefault<String, int>(crossMap!, b, 0));
				if (ca != cb) {
					return (ca - cb).toDouble();
				}
				Int32List x = Int32List(1);
				int ma = (dictionaryTryGetValue<String, int>(minLayer, a, x, 0)) ? x[0] : layer;
				Int32List y = Int32List(1);
				int mb = (dictionaryTryGetValue<String, int>(minLayer, b, y, 0)) ? y[0] : layer;
				return ((ma != mb) ? (ma - mb) : SwimlaneMultitree.compare(a, b)).toDouble();
			});
			List<String> ordered = <String>[];
			List<(String, int)> t2441_l = future;
			int t2442_n = t2441_l.length;
			for (int t2443_i = 0; t2443_i < t2442_n; t2443_i++) {
				(String, int) t2444_e = t2441_l[t2443_i];
				String f_1 = t2444_e.$1;
				int f_2 = t2444_e.$2;
				{
					ordered.add(f_1);
				}
			}
			listAddRange(ordered, present);
			return ordered;
		}
		List<String> t2445_l = rootsSorted;
		int t2446_n = t2445_l.length;
		for (int t2447_i = 0; t2447_i < t2446_n; t2447_i++) {
			String root = t2445_l[t2447_i];
			{
				annotate(root);
			}
		}
		int maxRank = 0;
		List<String> t2448_l = g.nodes;
		int t2449_n = t2448_l.length;
		for (int t2450_i = 0; t2450_i < t2449_n; t2450_i++) {
			String node = t2448_l[t2450_i];
			{
				maxRank = math.max(maxRank, dictionaryGetValueOrDefault<String, int>(rankOf, node, 0));
			}
		}
		List<List<String>> layers = <List<String>>[];
		for (int i = 0; i <= maxRank; i++) {
			layers.add(<String>[]);
		}
		Set<String> emitted = <String>{};
		void emit(String node) {
			if (!emitted.add(node)) {
				return;
			}
			layers[dictionaryGetValueOrDefault<String, int>(rankOf, node, 0)].add(node);
			List<String> t2451_l = orderChildren(node);
			int t2452_n = t2451_l.length;
			for (int t2453_i = 0; t2453_i < t2452_n; t2453_i++) {
				String child = t2451_l[t2453_i];
				{
					emit(child);
				}
			}
		}
		List<String> t2454_l = rootsSorted;
		int t2455_n = t2454_l.length;
		for (int t2456_i = 0; t2456_i < t2455_n; t2456_i++) {
			String root = t2454_l[t2456_i];
			{
				emit(root);
			}
		}
		List<String> t2457_l = g.nodes;
		int t2458_n = t2457_l.length;
		for (int t2459_i = 0; t2459_i < t2458_n; t2459_i++) {
			String node = t2457_l[t2459_i];
			{
				if (emitted.add(node)) {
					layers[dictionaryGetValueOrDefault<String, int>(rankOf, node, 0)].add(node);
				}
			}
		}
		List<List<String>> distinct = <List<String>>[];
		List<List<String>> t2460_l = layers;
		int t2461_n = t2460_l.length;
		for (int t2462_i = 0; t2462_i < t2461_n; t2462_i++) {
			List<String> layer = t2460_l[t2462_i];
			{
				distinct.add(SwimlaneMultitree.distinct(layer));
			}
		}
		return distinct;
	}

	static List<String> distinct(List<String> ids) {
		Set<String> seen = <String>{};
		List<String> result = <String>[];
		List<String> t2463_l = ids;
		int t2464_n = t2463_l.length;
		for (int t2465_i = 0; t2465_i < t2464_n; t2465_i++) {
			String id = t2463_l[t2465_i];
			{
				if (seen.add(id)) {
					result.add(id);
				}
			}
		}
		return result;
	}

	static (Map<String, String?>, Map<String, List<String>>, List<String>) drivingTree(PhaseGraph graph, Map<String, int> rankHint, String? Function(String) laneOf) {
		PhaseGraph g = PhaseGraph.normalize(graph);
		(Map<String, List<String>>, Map<String, List<String>>) t2466_t = SwimlaneLayering.neighbours(g);
		Map<String, List<String>>? preds = t2466_t.$1;
		for (final List<String> list in preds!.values) {
			{
				JsSort.sort<String>(list, (String a, String b) => SwimlaneMultitree.compare(a, b).toDouble());
			}
		}
		List<String>? topological = SwimlaneLayering.topologicalOrder(g);
		List<String> topoOrder = topological ?? SwimlaneLayering.sortedLocale(g.nodes);
		Map<String, int> topoIndex = <String, int>{};
		for (int i = 0; i < topoOrder.length; i++) {
			topoIndex[topoOrder[i]] = i;
		}
		Map<String, String?> parent = <String, String?>{};
		Map<String, List<String>> children = <String, List<String>>{};
		List<String> t2467_l = g.nodes;
		int t2468_n = t2467_l.length;
		for (int t2469_i = 0; t2469_i < t2468_n; t2469_i++) {
			String node = t2467_l[t2469_i];
			{
				children[node] = <String>[];
			}
		}
		List<String> t2470_l = topoOrder;
		int t2471_n = t2470_l.length;
		for (int t2472_i = 0; t2472_i < t2471_n; t2472_i++) {
			String node = t2470_l[t2472_i];
			{
				List<String> candidates = <String>[];
				List<String> t2473_l = (preds![node]) ?? (<String>[]);
				int t2474_n = t2473_l.length;
				for (int t2475_i = 0; t2475_i < t2474_n; t2475_i++) {
					String pred = t2473_l[t2475_i];
					{
						if (parent.containsKey(pred)) {
							candidates.add(pred);
						}
					}
				}
				if (candidates.length > 0) {
					String? laneNode = laneOf(node);
					JsSort.sort<String>(candidates, (String a, String b) {
						String? laneA = laneOf(a);
						String? laneB = laneOf(b);
						bool sameA = (laneA != null) && (laneA! == laneNode);
						bool sameB = (laneB != null) && (laneB! == laneNode);
						if (sameA != sameB) {
							return (sameA ? (-1) : 1).toDouble();
						}
						Int32List rankA = Int32List(1);
						Int32List rankB = Int32List(1);
						if (((dictionaryTryGetValue<String, int>(rankHint, a, rankA, 0)) && (dictionaryTryGetValue<String, int>(rankHint, b, rankB, 0))) && (rankA[0] != rankB[0])) {
							return (rankB[0] - rankA[0]).toDouble();
						}
						int idxA = dictionaryGetValueOrDefault<String, int>(topoIndex, a, 0);
						int idxB = dictionaryGetValueOrDefault<String, int>(topoIndex, b, 0);
						return ((idxA != idxB) ? (idxA - idxB) : SwimlaneMultitree.compare(a, b)).toDouble();
					});
					parent[node] = candidates[0];
					(dictionaryGet<String, List<String>>(children, candidates[0])).add(node);
				} else {
					dictionaryTryAdd(parent, node, null);
				}
			}
		}
		List<String> t2476_l = g.nodes;
		int t2477_n = t2476_l.length;
		for (int t2478_i = 0; t2478_i < t2477_n; t2478_i++) {
			String node = t2476_l[t2478_i];
			{
				dictionaryTryAdd(parent, node, null);
			}
		}
		List<String> roots = <String>[];
		List<String> t2479_l = g.nodes;
		int t2480_n = t2479_l.length;
		for (int t2481_i = 0; t2481_i < t2480_n; t2481_i++) {
			String node = t2479_l[t2481_i];
			{
				if ((dictionaryGet<String, String?>(parent, node)) == null) {
					roots.add(node);
				}
			}
		}
		roots = SwimlaneMultitree.distinct(roots);
		JsSort.sort<String>(roots, (String a, String b) {
			int ta = dictionaryGetValueOrDefault<String, int>(topoIndex, a, 0);
			int tb = dictionaryGetValueOrDefault<String, int>(topoIndex, b, 0);
			return ((ta == tb) ? SwimlaneMultitree.compare(a, b) : (ta - tb)).toDouble();
		});
		return (parent, children, roots);
	}

	static Map<String, Map<String, int>> subtreeCrossCounts(PhaseGraph g, Map<String, int> rankOf, Map<String, String?> treeParent, Map<String, List<String>> treeChildren, List<String> roots) {
		List<String> nodes = g.nodes;
		Map<String, int> indexOf = <String, int>{};
		for (int i = 0; i < nodes.length; i++) {
			indexOf[nodes[i]] = i;
		}
		int n = nodes.length;
		Int32List parentIdx = Int32List(n);
		parentIdx.fillRange(0, parentIdx.length, -1);
		Int32List depth = Int32List(n);
		Queue<String> queue = Queue<String>();
		Set<String> seen = <String>{};
		List<String> t2482_l = nodes;
		int t2483_n = t2482_l.length;
		for (int t2484_i = 0; t2484_i < t2483_n; t2484_i++) {
			String node = t2482_l[t2484_i];
			{
				Int32List idx = Int32List(1);
				if (((treeParent[node]) == null) && (dictionaryTryGetValue<String, int>(indexOf, node, idx, 0))) {
					parentIdx[idx[0]] = -1;
					depth[idx[0]] = 0;
					if (seen.add(node)) {
						queue.enqueue(node);
					}
				}
			}
		}
		while (queue.count > 0) {
			String current = queue.dequeue();
			Int32List currentIdx = Int32List(1);
			if (!(dictionaryTryGetValue<String, int>(indexOf, current, currentIdx, 0))) {
				continue;
			}
			List<String> t2485_l = (treeChildren[current]) ?? (<String>[]);
			int t2486_n = t2485_l.length;
			for (int t2487_i = 0; t2487_i < t2486_n; t2487_i++) {
				String child = t2485_l[t2487_i];
				{
					Int32List childIdx = Int32List(1);
					if (seen.contains(child) || (!(dictionaryTryGetValue<String, int>(indexOf, child, childIdx, 0)))) {
						continue;
					}
					parentIdx[childIdx[0]] = currentIdx[0];
					depth[childIdx[0]] = depth[currentIdx[0]] + 1;
					seen.add(child);
					queue.enqueue(child);
				}
			}
		}
		List<String> t2488_l = nodes;
		int t2489_n = t2488_l.length;
		for (int t2490_i = 0; t2490_i < t2489_n; t2490_i++) {
			String node = t2488_l[t2490_i];
			{
				Int32List idx = Int32List(1);
				if (seen.add(node) && (dictionaryTryGetValue<String, int>(indexOf, node, idx, 0))) {
					parentIdx[idx[0]] = -1;
					depth[idx[0]] = 0;
				}
			}
		}
		int maxLog = math.max(1, (JsMath.log2(math.max(1, n).toDouble()).ceilToDouble().toInt()) + 1);
		List<Int32List?> up = List<Int32List?>.filled(maxLog, null);
		int lcaFn(int a, int b) {
			if ((a == (-1)) || (b == (-1))) {
				return -1;
			}
			if (depth[a] < depth[b]) {
				int t2491_d = b;
				int t2492_d = a;
				a = t2491_d;
				b = t2492_d;
			}
			int diff = depth[a] - depth[b];
			for (int k = 0; k < maxLog; k++) {
				if (((diff >> k) & 1) != 0) {
					a = up[k]![a];
					if (a == (-1)) {
						return -1;
					}
				}
			}
			if (a == b) {
				return a;
			}
			for (int k = maxLog - 1; k >= 0; k--) {
				int upA = up[k]![a];
				int upB = up[k]![b];
				if ((upA == (-1)) || (upB == (-1))) {
					continue;
				}
				if (upA != upB) {
					a = upA;
					b = upB;
				}
			}
			return up[0]![a];
		}
		up[0] = parentIdx.sublist(0);
		for (int k = 1; k < maxLog; k++) {
			up[k] = Int32List(n);
			for (int i = 0; i < n; i++) {
				int prev = up[k - 1]![i];
				up[k]![i] = (prev == (-1)) ? (-1) : up[k - 1]![prev];
			}
		}
		List<Map<int, int>?> ownCounts = List<Map<int, int>?>.filled(n, null);
		for (int i = 0; i < n; i++) {
			ownCounts[i] = <int, int>{};
		}
		List<PhaseEdge> t2493_l = g.edges;
		int t2494_n = t2493_l.length;
		for (int t2495_i = 0; t2495_i < t2494_n; t2495_i++) {
			PhaseEdge edge = t2493_l[t2495_i];
			{
				Int32List ru = Int32List(1);
				Int32List rv = Int32List(1);
				if ((!(dictionaryTryGetValue<String, int>(rankOf, edge.src, ru, 0))) || (!(dictionaryTryGetValue<String, int>(rankOf, edge.dst, rv, 0)))) {
					continue;
				}
				String? src = edge.src;
				String? dst = edge.dst;
				if (ru[0] > rv[0]) {
					String t2496_d = dst!;
					String t2497_d = src!;
					src = t2496_d;
					dst = t2497_d;
					int t2498_d = rv[0];
					int t2499_d = ru[0];
					ru[0] = t2498_d;
					rv[0] = t2499_d;
				}
				Int32List upperIdx = Int32List(1);
				Int32List lowerIdx = Int32List(1);
				if (((ru[0] == rv[0]) || (!(dictionaryTryGetValue<String, int>(indexOf, src!, upperIdx, 0)))) || (!(dictionaryTryGetValue<String, int>(indexOf, dst!, lowerIdx, 0)))) {
					continue;
				}
				int lca = lcaFn(upperIdx[0], lowerIdx[0]);
				if (lca == (-1)) {
					continue;
				}
				Map<int, int>? bucket = ownCounts[lca];
				for (int layer = ru[0]; layer < rv[0]; layer++) {
					bucket![layer] = (dictionaryGetValueOrDefault<int, int>(bucket!, layer, 0)) + 1;
				}
			}
		}
		Map<String, Map<String, int>> crossCounts = <String, Map<String, int>>{};
		Set<String> visited = <String>{};
		Map<int, int> dfs(String node) {
			visited.add(node);
			Int32List idx = Int32List(1);
			Map<int, int> accumulator = (dictionaryTryGetValue<String, int>(indexOf, node, idx, 0)) ? (Map<int, int>.of(ownCounts[idx[0]]!)) : (<int, int>{});
			List<String> t2500_l = (treeChildren[node]) ?? (<String>[]);
			int t2501_n = t2500_l.length;
			for (int t2502_i = 0; t2502_i < t2501_n; t2502_i++) {
				String child = t2500_l[t2502_i];
				{
					Map<int, int> childMap = dfs(child);
					Int32List parentLayer = Int32List(1);
					if (dictionaryTryGetValue<String, int>(rankOf, node, parentLayer, 0)) {
						List<Map<String, int>?> map = List<Map<String, int>?>.filled(1, null);
						if (!(dictionaryTryGetValue<String, Map<String, int>>(crossCounts, node, map, null))) {
							map[0] = <String, int>{};
							crossCounts[node] = map[0]!;
						}
						int value = dictionaryGetValueOrDefault<int, int>(childMap, parentLayer[0], 0);
						Int32List childLayer = Int32List(1);
						if ((dictionaryTryGetValue<String, int>(rankOf, child, childLayer, 0)) && (childLayer[0] > parentLayer[0])) {
							value++;
						}
						map[0]![child] = value;
					}
					for (final MapEntry(key: layer, value: count) in childMap.entries) {
						{
							accumulator[layer] = (dictionaryGetValueOrDefault<int, int>(accumulator, layer, 0)) + count;
						}
					}
				}
			}
			return accumulator;
		}
		List<String> t2504_l = roots;
		int t2505_n = t2504_l.length;
		for (int t2506_i = 0; t2506_i < t2505_n; t2506_i++) {
			String root = t2504_l[t2506_i];
			{
				if (!visited.contains(root)) {
					dfs(root);
				}
			}
		}
		List<String> t2507_l = nodes;
		int t2508_n = t2507_l.length;
		for (int t2509_i = 0; t2509_i < t2508_n; t2509_i++) {
			String node = t2507_l[t2509_i];
			{
				if (!visited.contains(node)) {
					dfs(node);
				}
			}
		}
		return crossCounts;
	}
}
