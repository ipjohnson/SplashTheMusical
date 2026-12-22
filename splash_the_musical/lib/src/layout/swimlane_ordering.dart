// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneOrdering {
	static const int AutomaticLaneOrderingRestarts = 8;

	static int compare(String a, String b) {
		return JsCollation.compare(a, b);
	}

	static List<List<String>> orderLayers(List<List<String>> layering, PhaseGraph gWithDummies, List<String>? preferredLaneOrder) {
		List<List<String>> layers = SwimlaneLayering.copyLayers(layering);
		List<PhaseEdge> edges = gWithDummies.edges;
		String? Function(String) topLaneOf = SwimlaneLanes.resolver(gWithDummies);
		List<String> laneOrder = SwimlaneLanes.order(gWithDummies, preferredLaneOrder);
		for (int s = 0; s < 3; s++) {
			for (int i = 1; i < layers.length; i++) {
				layers[i] = SwimlaneOrdering.reorderLayer(layers[i - 1], layers[i], edges, true, topLaneOf, laneOrder);
				layers[i] = SwimlaneOrdering.transposeImprove(layers[i - 1], layers[i], edges, ((i + 1) < layers.length) ? layers[i + 1] : null, topLaneOf);
			}
			for (int i = layers.length - 2; i >= 0; i--) {
				layers[i] = SwimlaneOrdering.reorderLayer(layers[i + 1], layers[i], edges, false, topLaneOf, laneOrder);
				layers[i] = SwimlaneOrdering.transposeImprove(layers[i + 1], layers[i], edges, ((i - 1) >= 0) ? layers[i - 1] : null, topLaneOf);
			}
		}
		return layers;
	}

	static Map<String, int> layerIndex(List<String> layer) {
		Map<String, int> index = <String, int>{};
		for (int i = 0; i < layer.length; i++) {
			index[layer[i]] = i;
		}
		return index;
	}

	static double median(List<int> values) {
		if (values.length == 0) {
			return double.infinity;
		}
		List<int> a = List.of(values);
		a.sort();
		int n = a.length;
		return ((n.remainder(2)) == 1) ? (a[(n - 1) ~/ 2].toDouble()) : (0.5 * ((a[(n ~/ 2) - 1] + a[n ~/ 2]).toDouble()));
	}

	static double barycenter(List<int> values) {
		if (values.length == 0) {
			return double.infinity;
		}
		double sum = 0.0;
		List<int> t2512_l = values;
		int t2513_n = t2512_l.length;
		for (int t2514_i = 0; t2514_i < t2513_n; t2514_i++) {
			int v = t2512_l[t2514_i];
			{
				sum += v.toDouble();
			}
		}
		return sum / (values.length.toDouble());
	}

	static List<String> sortByHeuristic(List<String> nodes, Map<String, List<int>> neighbours, Map<String, int> currentIndex) {
		List<String> sorted = List.of(nodes);
		JsSort.sort<String>(sorted, (String a, String b) {
			double sa = SwimlaneOrdering.median((neighbours[a]) ?? (<int>[]));
			double sb = SwimlaneOrdering.median((neighbours[b]) ?? (<int>[]));
			if (sa == sb) {
				int ia = dictionaryGetValueOrDefault<String, int>(currentIndex, a, 0);
				int ib = dictionaryGetValueOrDefault<String, int>(currentIndex, b, 0);
				return ((ia != ib) ? (ia - ib) : SwimlaneOrdering.compare(a, b)).toDouble();
			}
			if (!sa.isFinite) {
				return 1.0;
			}
			return (!sb.isFinite) ? (-1.0) : (sa - sb);
		});
		return sorted;
	}

	static List<String> reorderLayer(List<String> fixedLayer, List<String> targetLayer, List<PhaseEdge> edges, bool down, String? Function(String) topLaneOf, List<String> laneOrder) {
		Map<String, int> fixedIndex = SwimlaneOrdering.layerIndex(fixedLayer);
		Map<String, int> currentIndex = SwimlaneOrdering.layerIndex(targetLayer);
		Map<String, List<int>> neighbours = <String, List<int>>{};
		List<String> t2515_l = targetLayer;
		int t2516_n = t2515_l.length;
		for (int t2517_i = 0; t2517_i < t2516_n; t2517_i++) {
			String v = t2515_l[t2517_i];
			{
				neighbours[v] = <int>[];
			}
		}
		List<PhaseEdge> t2518_l = edges;
		int t2519_n = t2518_l.length;
		for (int t2520_i = 0; t2520_i < t2519_n; t2520_i++) {
			PhaseEdge e = t2518_l[t2520_i];
			{
				if (down) {
					Int32List at = Int32List(1);
					List<List<int>?> list = List<List<int>?>.filled(1, null);
					if ((dictionaryTryGetValue<String, int>(fixedIndex, e.src, at, 0)) && (dictionaryTryGetValue<String, List<int>>(neighbours, e.dst, list, null))) {
						list[0]!.add(at[0]);
					}
				} else {
					Int32List at = Int32List(1);
					List<List<int>?> list = List<List<int>?>.filled(1, null);
					if ((dictionaryTryGetValue<String, int>(fixedIndex, e.dst, at, 0)) && (dictionaryTryGetValue<String, List<int>>(neighbours, e.src, list, null))) {
						list[0]!.add(at[0]);
					}
				}
			}
		}
		if (laneOrder.length == 0) {
			return SwimlaneOrdering.sortByHeuristic(targetLayer, neighbours, currentIndex);
		}
		Map<String, List<String>> byLane = <String, List<String>>{};
		List<String> nullNodes = <String>[];
		List<String> t2521_l = targetLayer;
		int t2522_n = t2521_l.length;
		for (int t2523_i = 0; t2523_i < t2522_n; t2523_i++) {
			String id = t2521_l[t2523_i];
			{
				String? lane = topLaneOf(id);
				if (lane == null) {
					nullNodes.add(id);
				} else {
					List<List<String>?> list = List<List<String>?>.filled(1, null);
					if (!(dictionaryTryGetValue<String, List<String>>(byLane, lane!, list, null))) {
						list[0] = <String>[];
						byLane[lane!] = list[0]!;
					}
					list[0]!.add(id);
				}
			}
		}
		List<String> result = <String>[];
		List<String> t2524_l = laneOrder;
		int t2525_n = t2524_l.length;
		for (int t2526_i = 0; t2526_i < t2525_n; t2526_i++) {
			String lane = t2524_l[t2526_i];
			{
				List<List<String>?> inLane = List<List<String>?>.filled(1, null);
				if ((dictionaryTryGetValue<String, List<String>>(byLane, lane, inLane, null)) && (inLane[0]!.length > 0)) {
					listAddRange(result, SwimlaneOrdering.sortByHeuristic(inLane[0]!, neighbours, currentIndex));
				}
			}
		}
		if (nullNodes.length > 0) {
			List<String> t2527_l = SwimlaneOrdering.sortByHeuristic(nullNodes, neighbours, currentIndex);
			int t2528_n = t2527_l.length;
			for (int t2529_i = 0; t2529_i < t2528_n; t2529_i++) {
				String nid = t2527_l[t2529_i];
				{
					double bc = SwimlaneOrdering.barycenter((neighbours[nid]) ?? (<int>[]));
					int bestIdx = result.length;
					if (bc.isFinite) {
						for (int i = 0; i < result.length; i++) {
							if (bc < SwimlaneOrdering.barycenter((neighbours[result[i]]) ?? (<int>[]))) {
								bestIdx = i;
								break;
							}
						}
					}
					result.insert(bestIdx, nid);
				}
			}
		}
		return result;
	}

	static int crossingsBetween(List<String> upper, List<String> lower, List<PhaseEdge> edges) {
		Map<String, int> upperIndex = SwimlaneOrdering.layerIndex(upper);
		Map<String, int> lowerIndex = SwimlaneOrdering.layerIndex(lower);
		List<(int, int)> pairs = <(int, int)>[];
		List<PhaseEdge> t2530_l = edges;
		int t2531_n = t2530_l.length;
		for (int t2532_i = 0; t2532_i < t2531_n; t2532_i++) {
			PhaseEdge e = t2530_l[t2532_i];
			{
				Int32List u = Int32List(1);
				Int32List v = Int32List(1);
				if ((dictionaryTryGetValue<String, int>(upperIndex, e.src, u, 0)) && (dictionaryTryGetValue<String, int>(lowerIndex, e.dst, v, 0))) {
					pairs.add((u[0], v[0]));
				}
			}
		}
		pairs.sort(((int, int) a, (int, int) b) => (a.$1 == b.$1) ? (a.$2 - b.$2) : (a.$1 - b.$1));
		List<int> lowerIndexes = <int>[];
		List<(int, int)> t2533_l = pairs;
		int t2534_n = t2533_l.length;
		for (int t2535_i = 0; t2535_i < t2534_n; t2535_i++) {
			(int, int) t2536_e = t2533_l[t2535_i];
			int pair_1 = t2536_e.$1;
			int pair_2 = t2536_e.$2;
			{
				lowerIndexes.add(pair_2);
			}
		}
		return SwimlaneLayering.countInversions(lowerIndexes);
	}

	static List<String> transposeImprove(List<String> upper, List<String> current, List<PhaseEdge> edges, List<String>? next, String? Function(String) topLaneOf) {
		List<String> best = List.of(current);
		Set<String> upperSet = Set.of(upper);
		Set<String> layerSet = Set.of(current);
		List<PhaseEdge> edgesIn = <PhaseEdge>[];
		List<PhaseEdge> t2537_l = edges;
		int t2538_n = t2537_l.length;
		for (int t2539_i = 0; t2539_i < t2538_n; t2539_i++) {
			PhaseEdge e = t2537_l[t2539_i];
			{
				if (upperSet.contains(e.src) && layerSet.contains(e.dst)) {
					edgesIn.add(e);
				}
			}
		}
		List<PhaseEdge> edgesOut = <PhaseEdge>[];
		int scoreFn(List<String> order) => SwimlaneOrdering.crossingsBetween(upper, order, edgesIn) + ((next != null) ? SwimlaneOrdering.crossingsBetween(order, next!, edgesOut) : 0);
		if (next != null) {
			Set<String> nextSet = Set.of(next!);
			List<PhaseEdge> t2540_l = edges;
			int t2541_n = t2540_l.length;
			for (int t2542_i = 0; t2542_i < t2541_n; t2542_i++) {
				PhaseEdge e = t2540_l[t2542_i];
				{
					if (layerSet.contains(e.src) && nextSet.contains(e.dst)) {
						edgesOut.add(e);
					}
				}
			}
		}
		Map<String, String?> laneOf = <String, String?>{};
		List<String> t2543_l = current;
		int t2544_n = t2543_l.length;
		for (int t2545_i = 0; t2545_i < t2544_n; t2545_i++) {
			String id = t2543_l[t2545_i];
			{
				laneOf[id] = topLaneOf(id);
			}
		}
		bool improved = true;
		int bestScore = scoreFn(best);
		while (improved) {
			improved = false;
			for (int i = 0; (i + 1) < best.length; i++) {
				if ((laneOf[best[i]]) != (laneOf[best[i + 1]])) {
					continue;
				}
				String t2546_d = best[i + 1];
				String t2547_d = best[i];
				best[i] = t2546_d;
				best[i + 1] = t2547_d;
				int score = scoreFn(best);
				if (score < bestScore) {
					bestScore = score;
					improved = true;
				} else {
					String t2548_d = best[i + 1];
					String t2549_d = best[i];
					best[i] = t2548_d;
					best[i + 1] = t2549_d;
				}
			}
		}
		return best;
	}

	static List<String> optimizeTopLaneOrder(PhaseGraph g) {
		List<String> sourceOrder = SwimlaneLanes.sourceOrder(g);
		if (sourceOrder.length < 2) {
			return sourceOrder;
		}
		List<SwimlaneOrderingLaneWeight> weights = SwimlaneOrdering.weightedLaneEdges(g, sourceOrder);
		if (weights.length == 0) {
			return sourceOrder;
		}
		Map<String, int> sourceIndex = <String, int>{};
		for (int i = 0; i < sourceOrder.length; i++) {
			sourceIndex[sourceOrder[i]] = i;
		}
		(List<String>, int, int) t2550_t = SwimlaneOrdering.greedySwitch(sourceOrder, weights, sourceIndex);
		List<String> best_1 = t2550_t.$1;
		int best_2 = t2550_t.$2;
		int best_3 = t2550_t.$3;
		for (int i = 0; i < 8; i++) {
			(List<String>, int, int) t2551_t = SwimlaneOrdering.greedySwitch(SwimlaneOrdering.shuffle(sourceOrder, SwimlaneOrdering.seedForRestart(sourceOrder, weights, i)), weights, sourceIndex);
			List<String> candidate_1 = t2551_t.$1;
			int candidate_2 = t2551_t.$2;
			int candidate_3 = t2551_t.$3;
			if ((candidate_2 != best_2) ? (candidate_2 < best_2) : (candidate_3 < best_3)) {
				List<String> t2552_d = candidate_1;
				int t2553_d = candidate_2;
				int t2554_d = candidate_3;
				best_1 = t2552_d;
				best_2 = t2553_d;
				best_3 = t2554_d;
			}
		}
		return best_1;
	}

	static List<SwimlaneOrderingLaneWeight> weightedLaneEdges(PhaseGraph g, List<String> sourceOrder) {
		Map<String, int> sourceIndex = <String, int>{};
		for (int i = 0; i < sourceOrder.length; i++) {
			sourceIndex[sourceOrder[i]] = i;
		}
		String? Function(String) topLaneOf = SwimlaneLanes.resolver(g);
		Map<String, SwimlaneOrderingLaneWeight> weights = <String, SwimlaneOrderingLaneWeight>{};
		List<SwimlaneOrderingLaneWeight> list = <SwimlaneOrderingLaneWeight>[];
		List<SwimlaneEdge> t2555_l = g.layout.edges;
		int t2556_n = t2555_l.length;
		for (int t2557_i = 0; t2557_i < t2556_n; t2557_i++) {
			SwimlaneEdge edge = t2555_l[t2557_i];
			{
				if ((((edge.isLayoutOnly || ((edge.start ?? "").isEmpty)) || ((edge.end ?? "").isEmpty)) || (!g.nodeById.containsKey(edge.start!))) || (!g.nodeById.containsKey(edge.end!))) {
					continue;
				}
				String? laneA = topLaneOf(edge.start!);
				String? laneB = topLaneOf(edge.end!);
				Int32List ia = Int32List(1);
				Int32List ib = Int32List(1);
				if ((((((laneA ?? "").isEmpty) || ((laneB ?? "").isEmpty)) || (laneA! == laneB!)) || (!(dictionaryTryGetValue<String, int>(sourceIndex, laneA!, ia, 0)))) || (!(dictionaryTryGetValue<String, int>(sourceIndex, laneB!, ib, 0)))) {
					continue;
				}
				(String, String) t2558_t = (ia[0] <= ib[0]) ? (laneA!, laneB!) : (laneB!, laneA!);
				String? a = t2558_t.$1;
				String? b = t2558_t.$2;
				String key = "${a!}\u0000${b!}";
				List<SwimlaneOrderingLaneWeight?> existing = List<SwimlaneOrderingLaneWeight?>.filled(1, null);
				if (dictionaryTryGetValue<String, SwimlaneOrderingLaneWeight>(weights, key, existing, null)) {
					existing[0]!.weight++;
				} else {
					SwimlaneOrderingLaneWeight weight = SwimlaneOrderingLaneWeight(a!, b!);
					weights[key] = weight;
					list.add(weight);
				}
			}
		}
		return list;
	}

	static int cost(List<String> order, List<SwimlaneOrderingLaneWeight> weights) {
		Map<String, int> position = <String, int>{};
		for (int i = 0; i < order.length; i++) {
			position[order[i]] = i;
		}
		int cost = 0;
		List<SwimlaneOrderingLaneWeight> t2559_l = weights;
		int t2560_n = t2559_l.length;
		for (int t2561_i = 0; t2561_i < t2560_n; t2561_i++) {
			SwimlaneOrderingLaneWeight w = t2559_l[t2561_i];
			{
				Int32List ai = Int32List(1);
				Int32List bi = Int32List(1);
				if ((dictionaryTryGetValue<String, int>(position, w.a, ai, 0)) && (dictionaryTryGetValue<String, int>(position, w.b, bi, 0))) {
					cost += w.weight * (ai[0] - bi[0]).abs();
				}
			}
		}
		return cost;
	}

	static (List<String>, int, int) greedySwitch(List<String> start, List<SwimlaneOrderingLaneWeight> weights, Map<String, int> sourceIndex) {
		List<String> order = List.of(start);
		int cost = SwimlaneOrdering.cost(order, weights);
		bool changed = true;
		int sweeps = 0;
		int maxSweeps = math.max(1, order.length);
		while (changed && (sweeps < maxSweeps)) {
			changed = false;
			sweeps++;
			for (int i = 0; (i + 1) < order.length; i++) {
				String t2562_d = order[i + 1];
				String t2563_d = order[i];
				order[i] = t2562_d;
				order[i + 1] = t2563_d;
				int nextCost = SwimlaneOrdering.cost(order, weights);
				if (nextCost < cost) {
					cost = nextCost;
					changed = true;
				} else {
					String t2564_d = order[i + 1];
					String t2565_d = order[i];
					order[i] = t2564_d;
					order[i + 1] = t2565_d;
				}
			}
		}
		int distance = 0;
		for (int i = 0; i < order.length; i++) {
			Int32List at = Int32List(1);
			distance += (i - ((dictionaryTryGetValue<String, int>(sourceIndex, order[i], at, 0)) ? at[0] : i)).abs();
		}
		return (order, cost, distance);
	}

	static int seedForRestart(List<String> sourceOrder, List<SwimlaneOrderingLaneWeight> weights, int restart) {
		List<SwimlaneOrderingLaneWeight> sorted = List.of(weights);
		JsSort.sort<SwimlaneOrderingLaneWeight>(sorted, (SwimlaneOrderingLaneWeight a, SwimlaneOrderingLaneWeight b) => ((a.a == b.a) ? SwimlaneOrdering.compare(a.b, b.b) : SwimlaneOrdering.compare(a.a, b.a)).toDouble());
		List<String?> parts = List<String?>.filled(sorted.length, null);
		for (int i = 0; i < sorted.length; i++) {
			parts[i] = "${sorted[i].a}:${sorted[i].b}:${sorted[i].weight}";
		}
		String signature = StringJoin.joinCharStringArray(124, parts);
		String text = "${StringJoin.joinCharIEnumerable(124, sourceOrder)}#${signature}#${restart}";
		int hash = 2166136261;
		String t2566_l = text;
		int t2567_n = t2566_l.length;
		for (int t2568_i = 0; t2568_i < t2567_n; t2568_i++) {
			int c = t2566_l.codeUnitAt(t2568_i);
			{
				hash = hash ^ (c.toUnsigned(32));
				hash = (hash * 16777619).toUnsigned(32);
			}
		}
		return hash;
	}

	static List<String> shuffle(List<String> order, int seed) {
		List<String> shuffled = List.of(order);
		int state = seed;
		double random() {
			state = (state + 1831565813).toUnsigned(32);
			int t = state;
			t = ((t ^ (t >> 15)) * (t | 1)).toUnsigned(32);
			t = t ^ ((t + (((t ^ (t >> 7)) * (t | 61)).toUnsigned(32))).toUnsigned(32));
			return ((t ^ (t >> 14)).toDouble()) / 4294967296.0;
		}
		for (int i = shuffled.length - 1; i > 0; i--) {
			int j = (random() * ((i + 1).toDouble())).floorToDouble().toInt();
			String t2569_d = shuffled[j];
			String t2570_d = shuffled[i];
			shuffled[i] = t2569_d;
			shuffled[j] = t2570_d;
		}
		return shuffled;
	}
}
