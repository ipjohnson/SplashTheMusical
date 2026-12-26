// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneLayering {

	static int compare(String a, String b) {
		return JsCollation.compare(a, b);
	}

	static List<String> sortedLocale(List<String> ids) {
		List<String> list = List.of(ids);
		JsSort.sort<String>(list, (String a, String b) => SwimlaneLayering.compare(a, b).toDouble());
		return list;
	}

	static List<String> sortedOrdinal(List<String> ids) {
		List<String> list = List.of(ids);
		list.sort((String t1840_v, String t1841_v) => StringCompareOrdinal.compareOrdinalStringString(t1840_v, t1841_v));
		return list;
	}

	static List<List<String>> copyLayers(List<List<String>> layering) {
		List<List<String>> layers = <List<String>>[];
		List<List<String>> t1842_l = layering;
		int t1843_n = t1842_l.length;
		for (int t1844_i = 0; t1844_i < t1843_n; t1844_i++) {
			List<String> layer = t1842_l[t1844_i];
			{
				layers.add(List.of(layer));
			}
		}
		return layers;
	}

	static int minRankBelow(List<String> successors, Map<String, int> rankOf) {
		int min = (dictionaryGetValueOrDefault<String, int>(rankOf, successors[0], 0)) - 1;
		for (int i = 1; i < successors.length; i++) {
			min = math.min(min, (dictionaryGetValueOrDefault<String, int>(rankOf, successors[i], 0)) - 1);
		}
		return min;
	}

	static Map<String, int> inDegrees(PhaseGraph g) {
		Map<String, int> indeg = <String, int>{};
		List<String> t1845_l = g.nodes;
		int t1846_n = t1845_l.length;
		for (int t1847_i = 0; t1847_i < t1846_n; t1847_i++) {
			String v = t1845_l[t1847_i];
			{
				indeg[v] = 0;
			}
		}
		List<PhaseEdge> t1848_l = g.edges;
		int t1849_n = t1848_l.length;
		for (int t1850_i = 0; t1850_i < t1849_n; t1850_i++) {
			PhaseEdge e = t1848_l[t1850_i];
			{
				indeg[e.dst] = (dictionaryGetValueOrDefault<String, int>(indeg, e.dst, 0)) + 1;
			}
		}
		return indeg;
	}

	static Map<String, List<String>> sortedSuccessors(PhaseGraph g) {
		Map<String, List<String>> succs = <String, List<String>>{};
		List<String> t1851_l = g.nodes;
		int t1852_n = t1851_l.length;
		for (int t1853_i = 0; t1853_i < t1852_n; t1853_i++) {
			String v = t1851_l[t1853_i];
			{
				succs[v] = <String>[];
			}
		}
		List<PhaseEdge> t1854_l = g.edges;
		int t1855_n = t1854_l.length;
		for (int t1856_i = 0; t1856_i < t1855_n; t1856_i++) {
			PhaseEdge e = t1854_l[t1856_i];
			{
				(dictionaryGet<String, List<String>>(succs, e.src)).add(e.dst);
			}
		}
		for (final List<String> list in succs.values) {
			{
				JsSort.sort<String>(list, (String a, String b) => SwimlaneLayering.compare(a, b).toDouble());
			}
		}
		return succs;
	}

	static List<String> sortedSources(PhaseGraph g, Map<String, int> indeg) {
		List<String> sources = <String>[];
		for (final MapEntry(key: t1857_k, value: t1858_v) in indeg.entries) {
			{
				if (t1858_v == 0) {
					sources.add(t1857_k);
				}
			}
		}
		List<String> sorted = SwimlaneLayering.sortedLocale(sources);
		Set<String> linked = <String>{};
		bool unconnectedFn(String id) => (!linked.contains(id)) && (!g.isGroup(id));
		List<PhaseEdge> t1860_l = g.edges;
		int t1861_n = t1860_l.length;
		for (int t1862_i = 0; t1862_i < t1861_n; t1862_i++) {
			PhaseEdge e = t1860_l[t1862_i];
			{
				linked.add(e.src);
				linked.add(e.dst);
			}
		}
		List<String> unconnected = <String>[];
		for (final MapEntry(key: t1863_k, value: t1864_v) in indeg.entries) {
			{
				if ((t1864_v == 0) && unconnectedFn(t1863_k)) {
					unconnected.add(t1863_k);
				}
			}
		}
		int next = 0;
		List<String> result = <String>[];
		List<String> t1866_l = sorted;
		int t1867_n = t1866_l.length;
		for (int t1868_i = 0; t1868_i < t1867_n; t1868_i++) {
			String id = t1866_l[t1868_i];
			{
				result.add(unconnectedFn(id) ? unconnected[next++] : id);
			}
		}
		return result;
	}

	static List<String>? topologicalOrder(PhaseGraph g) {
		Map<String, int> indeg = SwimlaneLayering.inDegrees(g);
		List<String> queue = SwimlaneLayering.sortedSources(g, indeg);
		List<String> order = <String>[];
		Map<String, List<String>> adj = SwimlaneLayering.sortedSuccessors(g);
		while (queue.length > 0) {
			String u = queue[0];
			queue.removeAt(0);
			order.add(u);
			List<String> t1869_l = (adj[u]) ?? (<String>[]);
			int t1870_n = t1869_l.length;
			for (int t1871_i = 0; t1871_i < t1870_n; t1871_i++) {
				String v = t1869_l[t1871_i];
				{
					indeg[v] = (dictionaryGetValueOrDefault<String, int>(indeg, v, 0)) - 1;
					if ((dictionaryGet<String, int>(indeg, v)) == 0) {
						int i = 0;
						while ((i < queue.length) && (StringCompareOrdinal.compareOrdinalStringString(queue[i], v) < 0)) {
							i++;
						}
						queue.insert(i, v);
					}
				}
			}
		}
		return (order.length == g.nodes.length) ? order : null;
	}

	static List<String>? generationOrder(PhaseGraph g) {
		Map<String, int> indeg = SwimlaneLayering.inDegrees(g);
		Map<String, List<String>> adj = SwimlaneLayering.sortedSuccessors(g);
		List<String> frontier = SwimlaneLayering.sortedSources(g, indeg);
		List<String> order = <String>[];
		while (frontier.length > 0) {
			List<String> nextFrontier = <String>[];
			List<String> t1872_l = frontier;
			int t1873_n = t1872_l.length;
			for (int t1874_i = 0; t1874_i < t1873_n; t1874_i++) {
				String u = t1872_l[t1874_i];
				{
					order.add(u);
					List<String> t1875_l = (adj[u]) ?? (<String>[]);
					int t1876_n = t1875_l.length;
					for (int t1877_i = 0; t1877_i < t1876_n; t1877_i++) {
						String v = t1875_l[t1877_i];
						{
							indeg[v] = (dictionaryGetValueOrDefault<String, int>(indeg, v, 0)) - 1;
							if ((dictionaryGet<String, int>(indeg, v)) == 0) {
								nextFrontier.add(v);
							}
						}
					}
				}
			}
			frontier = SwimlaneLayering.sortedLocale(nextFrontier);
		}
		return (order.length == g.nodes.length) ? order : null;
	}

	static (Map<String, List<String>>, Map<String, List<String>>) neighbours(PhaseGraph g) {
		Map<String, List<String>> preds = <String, List<String>>{};
		Map<String, List<String>> succs = <String, List<String>>{};
		List<String> t1878_l = g.nodes;
		int t1879_n = t1878_l.length;
		for (int t1880_i = 0; t1880_i < t1879_n; t1880_i++) {
			String v = t1878_l[t1880_i];
			{
				preds[v] = <String>[];
				succs[v] = <String>[];
			}
		}
		List<PhaseEdge> t1881_l = g.edges;
		int t1882_n = t1881_l.length;
		for (int t1883_i = 0; t1883_i < t1882_n; t1883_i++) {
			PhaseEdge e = t1881_l[t1883_i];
			{
				(dictionaryGet<String, List<String>>(succs, e.src)).add(e.dst);
				(dictionaryGet<String, List<String>>(preds, e.dst)).add(e.src);
			}
		}
		return (preds, succs);
	}

	static List<List<String>> layersFromRanks(PhaseGraph g, List<String> order, Map<String, int> rankOf, bool skipGroups) {
		int maxRank = 0;
		List<String> t1884_l = g.nodes;
		int t1885_n = t1884_l.length;
		for (int t1886_i = 0; t1886_i < t1885_n; t1886_i++) {
			String v = t1884_l[t1886_i];
			{
				if (skipGroups && g.isGroup(v)) {
					continue;
				}
				maxRank = math.max(maxRank, dictionaryGetValueOrDefault<String, int>(rankOf, v, 0));
			}
		}
		List<List<String>> layers = <List<String>>[];
		for (int i = 0; i <= maxRank; i++) {
			layers.add(<String>[]);
		}
		List<String> t1887_l = order;
		int t1888_n = t1887_l.length;
		for (int t1889_i = 0; t1889_i < t1888_n; t1889_i++) {
			String v = t1887_l[t1889_i];
			{
				if (skipGroups && g.isGroup(v)) {
					continue;
				}
				layers[math.max(0, dictionaryGetValueOrDefault<String, int>(rankOf, v, 0))].add(v);
			}
		}
		return layers;
	}

	static PhaseGraph removeCycles(PhaseGraph graph) {
		PhaseGraph gn = PhaseGraph.normalize(graph);
		Map<String, List<PhaseEdge>> adj = <String, List<PhaseEdge>>{};
		List<String> t1890_l = gn.nodes;
		int t1891_n = t1890_l.length;
		for (int t1892_i = 0; t1892_i < t1891_n; t1892_i++) {
			String v = t1890_l[t1892_i];
			{
				adj[v] = <PhaseEdge>[];
			}
		}
		List<PhaseEdge> t1893_l = gn.edges;
		int t1894_n = t1893_l.length;
		for (int t1895_i = 0; t1895_i < t1894_n; t1895_i++) {
			PhaseEdge e = t1893_l[t1895_i];
			{
				(dictionaryGet<String, List<PhaseEdge>>(adj, e.src)).add(e);
			}
		}
		for (final List<PhaseEdge> list in adj.values) {
			{
				JsSort.sort<PhaseEdge>(list, (PhaseEdge a, PhaseEdge b) => ((a.dst == b.dst) ? SwimlaneLayering.compare(a.id, b.id) : SwimlaneLayering.compare(a.dst, b.dst)).toDouble());
			}
		}
		Map<String, int> color = <String, int>{};
		List<String> t1896_l = gn.nodes;
		int t1897_n = t1896_l.length;
		for (int t1898_i = 0; t1898_i < t1897_n; t1898_i++) {
			String v = t1896_l[t1898_i];
			{
				color[v] = 0;
			}
		}
		Set<String> reversed = <String>{};
		void dfs(String u) {
			color[u] = 1;
			List<PhaseEdge> t1899_l = (adj[u]) ?? (<PhaseEdge>[]);
			int t1900_n = t1899_l.length;
			for (int t1901_i = 0; t1901_i < t1900_n; t1901_i++) {
				PhaseEdge e = t1899_l[t1901_i];
				{
					int state = dictionaryGetValueOrDefault<String, int>(color, e.dst, 0);
					if (state == 0) {
						dfs(e.dst);
					} else if (state == 1) {
						reversed.add("${e.id}:${e.src}->${e.dst}");
					}
				}
			}
			color[u] = 2;
		}
		Map<String, int> inDegree = SwimlaneLayering.inDegrees(gn);
		List<String> t1902_l = gn.nodes;
		int t1903_n = t1902_l.length;
		for (int t1904_i = 0; t1904_i < t1903_n; t1904_i++) {
			String v = t1902_l[t1904_i];
			{
				if (((dictionaryGetValueOrDefault<String, int>(inDegree, v, 0)) == 0) && ((dictionaryGet<String, int>(color, v)) == 0)) {
					dfs(v);
				}
			}
		}
		List<String> t1905_l = gn.nodes;
		int t1906_n = t1905_l.length;
		for (int t1907_i = 0; t1907_i < t1906_n; t1907_i++) {
			String v = t1905_l[t1907_i];
			{
				if (((dictionaryGetValueOrDefault<String, int>(inDegree, v, 0)) != 0) && ((dictionaryGet<String, int>(color, v)) == 0)) {
					dfs(v);
				}
			}
		}
		List<PhaseEdge> edges = <PhaseEdge>[];
		List<PhaseEdge> t1908_l = gn.edges;
		int t1909_n = t1908_l.length;
		for (int t1910_i = 0; t1910_i < t1909_n; t1910_i++) {
			PhaseEdge e = t1908_l[t1910_i];
			{
				edges.add(reversed.contains("${e.id}:${e.src}->${e.dst}") ? (PhaseEdge(e.id, e.dst, e.src, e.ref_)) : e);
			}
		}
		PhaseGraph t1911_new = PhaseGraph();
		t1911_new.nodes = <String>[...gn.nodes];
		t1911_new.edges = edges;
		t1911_new.layout = gn.layout;
		t1911_new.nodeById = Map<String, SwimlaneNode>.of(gn.nodeById);
		t1911_new.nodeOrder = <String>[...gn.nodeOrder];
		return t1911_new;
	}

	static (List<List<String>>, Map<String, int>) laneAwareCompact(PhaseGraph gAcyclic, String direction) {
		PhaseGraph g = PhaseGraph.normalize(gAcyclic);
		List<String>? ranked = (direction == "LR") ? SwimlaneLayering.generationOrder(g) : SwimlaneLayering.topologicalOrder(g);
		List<String> order = ranked ?? SwimlaneLayering.sortedOrdinal(g.nodes);
		String? Function(String) topLaneOf = SwimlaneLanes.resolver(g);
		String laneOf(String id) => topLaneOf(id) ?? id;
		Map<String, int> rankOf = <String, int>{};
		Map<String, int> nextFree = <String, int>{};
		List<String> t1912_l = order;
		int t1913_n = t1912_l.length;
		for (int t1914_i = 0; t1914_i < t1913_n; t1914_i++) {
			String v = t1912_l[t1914_i];
			{
				if (g.isGroup(v)) {
					continue;
				}
				int rank = 0;
				List<PhaseEdge> t1915_l = g.incoming(v);
				int t1916_n = t1915_l.length;
				for (int t1917_i = 0; t1917_i < t1916_n; t1917_i++) {
					PhaseEdge e = t1915_l[t1917_i];
					{
						int weight = (laneOf(e.src) == laneOf(v)) ? 1 : 0;
						rank = math.max(rank, (dictionaryGetValueOrDefault<String, int>(rankOf, e.src, 0)) + weight);
					}
				}
				String lane = laneOf(v);
				int placed = math.max(rank, dictionaryGetValueOrDefault<String, int>(nextFree, lane, 0));
				rankOf[v] = placed;
				nextFree[lane] = placed + 1;
			}
		}
		return (SwimlaneLayering.layersFromRanks(g, order, rankOf, true), rankOf);
	}

	static (List<List<String>>, Map<String, int>) gravity(PhaseGraph gAcyclic, bool optimizeRanksByCrossings) {
		int Iterations = 8;
		PhaseGraph g = PhaseGraph.normalize(gAcyclic);
		Map<String, int> rankOf = Map<String, int>.of(SwimlaneLayering.longestPath(g, optimizeRanksByCrossings));
		(Map<String, List<String>>, Map<String, List<String>>) t1918_t = SwimlaneLayering.neighbours(g);
		Map<String, List<String>>? preds = t1918_t.$1;
		Map<String, List<String>>? succs = t1918_t.$2;
		int clampFeasible(String v, int desired) {
			int lb = 0;
			List<String> t1919_l = (preds![v]) ?? (<String>[]);
			int t1920_n = t1919_l.length;
			for (int t1921_i = 0; t1921_i < t1920_n; t1921_i++) {
				String u = t1919_l[t1921_i];
				{
					lb = math.max(lb, (dictionaryGetValueOrDefault<String, int>(rankOf, u, 0)) + 1);
				}
			}
			List<String> s = (succs![v]) ?? (<String>[]);
			int ub = (s.length > 0) ? SwimlaneLayering.minRankBelow(s, rankOf) : math.max(lb, desired);
			return math.min(math.max(desired, lb), ub);
		}
		bool relax(List<String> nodeOrder) {
			bool changed = false;
			List<String> t1922_l = nodeOrder;
			int t1923_n = t1922_l.length;
			for (int t1924_i = 0; t1924_i < t1923_n; t1924_i++) {
				String v = t1922_l[t1924_i];
				{
					List<String> ps = (preds![v]) ?? (<String>[]);
					List<String> ss = (succs![v]) ?? (<String>[]);
					if ((ps.length == 0) && (ss.length == 0)) {
						continue;
					}
					double own = (dictionaryGetValueOrDefault<String, int>(rankOf, v, 0)).toDouble();
					double predAvg = own;
					if (ps.length > 0) {
						double sum = 0.0;
						List<String> t1925_l = ps;
						int t1926_n = t1925_l.length;
						for (int t1927_i = 0; t1927_i < t1926_n; t1927_i++) {
							String u = t1925_l[t1927_i];
							{
								sum = (sum + ((dictionaryGetValueOrDefault<String, int>(rankOf, u, 0)).toDouble())) + 1.0;
							}
						}
						predAvg = sum / (ps.length.toDouble());
					}
					double succAvg = own;
					if (ss.length > 0) {
						double sum = 0.0;
						List<String> t1928_l = ss;
						int t1929_n = t1928_l.length;
						for (int t1930_i = 0; t1930_i < t1929_n; t1930_i++) {
							String w = t1928_l[t1930_i];
							{
								sum = (sum + ((dictionaryGetValueOrDefault<String, int>(rankOf, w, 0)).toDouble())) - 1.0;
							}
						}
						succAvg = sum / (ss.length.toDouble());
					}
					int desired = JsMath.round((predAvg + succAvg) / 2.0).toInt();
					int clamped = clampFeasible(v, desired);
					Int32List current = Int32List(1);
					if ((!(dictionaryTryGetValue<String, int>(rankOf, v, current, 0))) || (clamped != current[0])) {
						rankOf[v] = clamped;
						changed = true;
					}
				}
			}
			return changed;
		}
		List<String>? topological = SwimlaneLayering.topologicalOrder(g);
		List<String> order = topological ?? (<String>[...g.nodes]);
		List<String> revOrder = List.of(order);
		listReverse(revOrder);
		for (int it = 0; it < 8; it++) {
			bool forward = relax(order);
			bool backward = relax(revOrder);
			if ((!forward) && (!backward)) {
				break;
			}
		}
		List<String> t1931_l = order;
		int t1932_n = t1931_l.length;
		for (int t1933_i = 0; t1933_i < t1932_n; t1933_i++) {
			String v = t1931_l[t1933_i];
			{
				int lb = 0;
				List<String> t1934_l = (preds![v]) ?? (<String>[]);
				int t1935_n = t1934_l.length;
				for (int t1936_i = 0; t1936_i < t1935_n; t1936_i++) {
					String u = t1934_l[t1936_i];
					{
						lb = math.max(lb, (dictionaryGetValueOrDefault<String, int>(rankOf, u, 0)) + 1);
					}
				}
				if ((dictionaryGetValueOrDefault<String, int>(rankOf, v, 0)) < lb) {
					rankOf[v] = lb;
				}
			}
		}
		List<String> t1937_l = revOrder;
		int t1938_n = t1937_l.length;
		for (int t1939_i = 0; t1939_i < t1938_n; t1939_i++) {
			String v = t1937_l[t1939_i];
			{
				List<String> s = (succs![v]) ?? (<String>[]);
				if (s.length > 0) {
					int ub = SwimlaneLayering.minRankBelow(s, rankOf);
					if ((dictionaryGetValueOrDefault<String, int>(rankOf, v, 0)) > ub) {
						rankOf[v] = ub;
					}
				}
			}
		}
		return (SwimlaneLayering.layersFromRanks(g, order, rankOf, false), rankOf);
	}

	static Map<String, int> longestPath(PhaseGraph gAcyclic, bool optimizeRanksByCrossings) {
		PhaseGraph g = PhaseGraph.normalize(gAcyclic);
		List<String>? topological = SwimlaneLayering.topologicalOrder(g);
		List<String> order = topological ?? SwimlaneLayering.sortedOrdinal(g.nodes);
		String? Function(String) topLaneOf = SwimlaneLanes.resolver(g);
		Map<String, int> rankOf = <String, int>{};
		List<String> t1940_l = order;
		int t1941_n = t1940_l.length;
		for (int t1942_i = 0; t1942_i < t1941_n; t1942_i++) {
			String v = t1940_l[t1942_i];
			{
				List<PhaseEdge> inc = g.incoming(v);
				if (inc.length == 0) {
					rankOf[v] = 0;
				} else if (inc.length == 1) {
					String u = inc[0].src;
					rankOf[v] = (topLaneOf(u) != topLaneOf(v)) ? (dictionaryGetValueOrDefault<String, int>(rankOf, u, 0)) : ((dictionaryGetValueOrDefault<String, int>(rankOf, u, 0)) + 1);
				} else {
					int max = (dictionaryGetValueOrDefault<String, int>(rankOf, inc[0].src, 0)) + 1;
					for (int i = 1; i < inc.length; i++) {
						max = math.max(max, (dictionaryGetValueOrDefault<String, int>(rankOf, inc[i].src, 0)) + 1);
					}
					rankOf[v] = max;
				}
			}
		}
		return optimizeRanksByCrossings ? SwimlaneMultitree.optimizeRanksByCrossings(g, rankOf) : rankOf;
	}

	static (List<List<String>>, PhaseGraph) makeProper(List<List<String>> layering, Map<String, int> rankOf, PhaseGraph gAcyclic) {
		PhaseGraph g = PhaseGraph.normalize(gAcyclic);
		List<List<String>> layers = SwimlaneLayering.copyLayers(layering);
		Map<String, SwimlaneNode> nodeById = Map<String, SwimlaneNode>.of(g.nodeById);
		List<String> dummies = <String>[];
		int dummySeq = 0;
		String addDummyAt(int layer) {
			String id = "placeholder-${dummySeq++}";
			SwimlaneNode placeholder = SwimlaneNode();
			placeholder.id = id;
			placeholder.width = 0.0;
			placeholder.height = 0.0;
			nodeById[id] = placeholder;
			dummies.add(id);
			while (layers.length <= layer) {
				layers.add(<String>[]);
			}
			layers[layer].add(id);
			rankOf[id] = layer;
			return id;
		}
		List<PhaseEdge> sorted = List.of(g.edges);
		JsSort.sort<PhaseEdge>(sorted, (PhaseEdge a, PhaseEdge b) => ((a.id == b.id) ? ((a.src == b.src) ? SwimlaneLayering.compare(a.dst, b.dst) : SwimlaneLayering.compare(a.src, b.src)) : SwimlaneLayering.compare(a.id, b.id)).toDouble());
		List<PhaseEdge> edges = <PhaseEdge>[];
		List<PhaseEdge> t1943_l = sorted;
		int t1944_n = t1943_l.length;
		for (int t1945_i = 0; t1945_i < t1944_n; t1945_i++) {
			PhaseEdge e = t1943_l[t1945_i];
			{
				int rU = dictionaryGetValueOrDefault<String, int>(rankOf, e.src, 0);
				int rV = dictionaryGetValueOrDefault<String, int>(rankOf, e.dst, 0);
				if ((rV - rU) <= 1) {
					edges.add(e);
					continue;
				}
				String prev = e.src;
				for (int layer = rU + 1, k = 0; layer < rV; layer++, k++) {
					String d = addDummyAt(layer);
					edges.add(PhaseEdge("${e.id}#${k}", prev, d, e.ref_));
					prev = d;
				}
				edges.add(PhaseEdge("${e.id}#${math.max((rV - rU) - 1, 0)}", prev, e.dst, e.ref_));
			}
		}
		Set<String> known = Set.of(g.nodes);
		List<String> nodes = List.of(g.nodes);
		List<String> t1946_l = dummies;
		int t1947_n = t1946_l.length;
		for (int t1948_i = 0; t1948_i < t1947_n; t1948_i++) {
			String id = t1946_l[t1948_i];
			{
				if (!known.contains(id)) {
					nodes.add(id);
				}
			}
		}
		PhaseGraph withDummies = PhaseGraph();
		withDummies.nodes = nodes;
		withDummies.edges = edges;
		withDummies.layout = g.layout;
		withDummies.nodeById = nodeById;
		withDummies.nodeOrder = <String>[...g.nodeOrder, ...dummies];
		return (layers, withDummies);
	}

	static int countInversions(List<int> values) {
		Int32List tmp = Int32List(values.length);
		int count(int left, int right) {
			if ((right - left) <= 1) {
				return 0;
			}
			int mid = (left + right) >> 1;
			int inversions = count(left, mid) + count(mid, right);
			int i = left;
			int j = mid;
			int k = left;
			while ((i < mid) || (j < right)) {
				if ((j >= right) || ((i < mid) && (values[i] <= values[j]))) {
					tmp[k++] = values[i++];
				} else {
					tmp[k++] = values[j++];
					inversions += mid - i;
				}
			}
			for (int t = left; t < right; t++) {
				values[t] = tmp[t];
			}
			return inversions;
		}
		return count(0, values.length);
	}
}
