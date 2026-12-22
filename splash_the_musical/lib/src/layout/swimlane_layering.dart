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
		list.sort((String t1839_v, String t1840_v) => StringCompareOrdinal.compareOrdinalStringString(t1839_v, t1840_v));
		return list;
	}

	static List<List<String>> copyLayers(List<List<String>> layering) {
		List<List<String>> layers = <List<String>>[];
		List<List<String>> t1841_l = layering;
		int t1842_n = t1841_l.length;
		for (int t1843_i = 0; t1843_i < t1842_n; t1843_i++) {
			List<String> layer = t1841_l[t1843_i];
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
		List<String> t1844_l = g.nodes;
		int t1845_n = t1844_l.length;
		for (int t1846_i = 0; t1846_i < t1845_n; t1846_i++) {
			String v = t1844_l[t1846_i];
			{
				indeg[v] = 0;
			}
		}
		List<PhaseEdge> t1847_l = g.edges;
		int t1848_n = t1847_l.length;
		for (int t1849_i = 0; t1849_i < t1848_n; t1849_i++) {
			PhaseEdge e = t1847_l[t1849_i];
			{
				indeg[e.dst] = (dictionaryGetValueOrDefault<String, int>(indeg, e.dst, 0)) + 1;
			}
		}
		return indeg;
	}

	static Map<String, List<String>> sortedSuccessors(PhaseGraph g) {
		Map<String, List<String>> succs = <String, List<String>>{};
		List<String> t1850_l = g.nodes;
		int t1851_n = t1850_l.length;
		for (int t1852_i = 0; t1852_i < t1851_n; t1852_i++) {
			String v = t1850_l[t1852_i];
			{
				succs[v] = <String>[];
			}
		}
		List<PhaseEdge> t1853_l = g.edges;
		int t1854_n = t1853_l.length;
		for (int t1855_i = 0; t1855_i < t1854_n; t1855_i++) {
			PhaseEdge e = t1853_l[t1855_i];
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
		for (final MapEntry(key: t1856_k, value: t1857_v) in indeg.entries) {
			{
				if (t1857_v == 0) {
					sources.add(t1856_k);
				}
			}
		}
		List<String> sorted = SwimlaneLayering.sortedLocale(sources);
		Set<String> linked = <String>{};
		bool unconnectedFn(String id) => (!linked.contains(id)) && (!g.isGroup(id));
		List<PhaseEdge> t1859_l = g.edges;
		int t1860_n = t1859_l.length;
		for (int t1861_i = 0; t1861_i < t1860_n; t1861_i++) {
			PhaseEdge e = t1859_l[t1861_i];
			{
				linked.add(e.src);
				linked.add(e.dst);
			}
		}
		List<String> unconnected = <String>[];
		for (final MapEntry(key: t1862_k, value: t1863_v) in indeg.entries) {
			{
				if ((t1863_v == 0) && unconnectedFn(t1862_k)) {
					unconnected.add(t1862_k);
				}
			}
		}
		int next = 0;
		List<String> result = <String>[];
		List<String> t1865_l = sorted;
		int t1866_n = t1865_l.length;
		for (int t1867_i = 0; t1867_i < t1866_n; t1867_i++) {
			String id = t1865_l[t1867_i];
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
			List<String> t1868_l = (adj[u]) ?? (<String>[]);
			int t1869_n = t1868_l.length;
			for (int t1870_i = 0; t1870_i < t1869_n; t1870_i++) {
				String v = t1868_l[t1870_i];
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
			List<String> t1871_l = frontier;
			int t1872_n = t1871_l.length;
			for (int t1873_i = 0; t1873_i < t1872_n; t1873_i++) {
				String u = t1871_l[t1873_i];
				{
					order.add(u);
					List<String> t1874_l = (adj[u]) ?? (<String>[]);
					int t1875_n = t1874_l.length;
					for (int t1876_i = 0; t1876_i < t1875_n; t1876_i++) {
						String v = t1874_l[t1876_i];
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
		List<String> t1877_l = g.nodes;
		int t1878_n = t1877_l.length;
		for (int t1879_i = 0; t1879_i < t1878_n; t1879_i++) {
			String v = t1877_l[t1879_i];
			{
				preds[v] = <String>[];
				succs[v] = <String>[];
			}
		}
		List<PhaseEdge> t1880_l = g.edges;
		int t1881_n = t1880_l.length;
		for (int t1882_i = 0; t1882_i < t1881_n; t1882_i++) {
			PhaseEdge e = t1880_l[t1882_i];
			{
				(dictionaryGet<String, List<String>>(succs, e.src)).add(e.dst);
				(dictionaryGet<String, List<String>>(preds, e.dst)).add(e.src);
			}
		}
		return (preds, succs);
	}

	static List<List<String>> layersFromRanks(PhaseGraph g, List<String> order, Map<String, int> rankOf, bool skipGroups) {
		int maxRank = 0;
		List<String> t1883_l = g.nodes;
		int t1884_n = t1883_l.length;
		for (int t1885_i = 0; t1885_i < t1884_n; t1885_i++) {
			String v = t1883_l[t1885_i];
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
		List<String> t1886_l = order;
		int t1887_n = t1886_l.length;
		for (int t1888_i = 0; t1888_i < t1887_n; t1888_i++) {
			String v = t1886_l[t1888_i];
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
		List<String> t1889_l = gn.nodes;
		int t1890_n = t1889_l.length;
		for (int t1891_i = 0; t1891_i < t1890_n; t1891_i++) {
			String v = t1889_l[t1891_i];
			{
				adj[v] = <PhaseEdge>[];
			}
		}
		List<PhaseEdge> t1892_l = gn.edges;
		int t1893_n = t1892_l.length;
		for (int t1894_i = 0; t1894_i < t1893_n; t1894_i++) {
			PhaseEdge e = t1892_l[t1894_i];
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
		List<String> t1895_l = gn.nodes;
		int t1896_n = t1895_l.length;
		for (int t1897_i = 0; t1897_i < t1896_n; t1897_i++) {
			String v = t1895_l[t1897_i];
			{
				color[v] = 0;
			}
		}
		Set<String> reversed = <String>{};
		void dfs(String u) {
			color[u] = 1;
			List<PhaseEdge> t1898_l = (adj[u]) ?? (<PhaseEdge>[]);
			int t1899_n = t1898_l.length;
			for (int t1900_i = 0; t1900_i < t1899_n; t1900_i++) {
				PhaseEdge e = t1898_l[t1900_i];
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
		List<String> t1901_l = gn.nodes;
		int t1902_n = t1901_l.length;
		for (int t1903_i = 0; t1903_i < t1902_n; t1903_i++) {
			String v = t1901_l[t1903_i];
			{
				if (((dictionaryGetValueOrDefault<String, int>(inDegree, v, 0)) == 0) && ((dictionaryGet<String, int>(color, v)) == 0)) {
					dfs(v);
				}
			}
		}
		List<String> t1904_l = gn.nodes;
		int t1905_n = t1904_l.length;
		for (int t1906_i = 0; t1906_i < t1905_n; t1906_i++) {
			String v = t1904_l[t1906_i];
			{
				if (((dictionaryGetValueOrDefault<String, int>(inDegree, v, 0)) != 0) && ((dictionaryGet<String, int>(color, v)) == 0)) {
					dfs(v);
				}
			}
		}
		List<PhaseEdge> edges = <PhaseEdge>[];
		List<PhaseEdge> t1907_l = gn.edges;
		int t1908_n = t1907_l.length;
		for (int t1909_i = 0; t1909_i < t1908_n; t1909_i++) {
			PhaseEdge e = t1907_l[t1909_i];
			{
				edges.add(reversed.contains("${e.id}:${e.src}->${e.dst}") ? (PhaseEdge(e.id, e.dst, e.src, e.ref_)) : e);
			}
		}
		PhaseGraph t1910_new = PhaseGraph();
		t1910_new.nodes = <String>[...gn.nodes];
		t1910_new.edges = edges;
		t1910_new.layout = gn.layout;
		t1910_new.nodeById = Map<String, SwimlaneNode>.of(gn.nodeById);
		t1910_new.nodeOrder = <String>[...gn.nodeOrder];
		return t1910_new;
	}

	static (List<List<String>>, Map<String, int>) laneAwareCompact(PhaseGraph gAcyclic, String direction) {
		PhaseGraph g = PhaseGraph.normalize(gAcyclic);
		List<String>? ranked = (direction == "LR") ? SwimlaneLayering.generationOrder(g) : SwimlaneLayering.topologicalOrder(g);
		List<String> order = ranked ?? SwimlaneLayering.sortedOrdinal(g.nodes);
		String? Function(String) topLaneOf = SwimlaneLanes.resolver(g);
		String laneOf(String id) => topLaneOf(id) ?? id;
		Map<String, int> rankOf = <String, int>{};
		Map<String, int> nextFree = <String, int>{};
		List<String> t1911_l = order;
		int t1912_n = t1911_l.length;
		for (int t1913_i = 0; t1913_i < t1912_n; t1913_i++) {
			String v = t1911_l[t1913_i];
			{
				if (g.isGroup(v)) {
					continue;
				}
				int rank = 0;
				List<PhaseEdge> t1914_l = g.incoming(v);
				int t1915_n = t1914_l.length;
				for (int t1916_i = 0; t1916_i < t1915_n; t1916_i++) {
					PhaseEdge e = t1914_l[t1916_i];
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
		(Map<String, List<String>>, Map<String, List<String>>) t1917_t = SwimlaneLayering.neighbours(g);
		Map<String, List<String>>? preds = t1917_t.$1;
		Map<String, List<String>>? succs = t1917_t.$2;
		int clampFeasible(String v, int desired) {
			int lb = 0;
			List<String> t1918_l = (preds![v]) ?? (<String>[]);
			int t1919_n = t1918_l.length;
			for (int t1920_i = 0; t1920_i < t1919_n; t1920_i++) {
				String u = t1918_l[t1920_i];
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
			List<String> t1921_l = nodeOrder;
			int t1922_n = t1921_l.length;
			for (int t1923_i = 0; t1923_i < t1922_n; t1923_i++) {
				String v = t1921_l[t1923_i];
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
						List<String> t1924_l = ps;
						int t1925_n = t1924_l.length;
						for (int t1926_i = 0; t1926_i < t1925_n; t1926_i++) {
							String u = t1924_l[t1926_i];
							{
								sum = (sum + ((dictionaryGetValueOrDefault<String, int>(rankOf, u, 0)).toDouble())) + 1.0;
							}
						}
						predAvg = sum / (ps.length.toDouble());
					}
					double succAvg = own;
					if (ss.length > 0) {
						double sum = 0.0;
						List<String> t1927_l = ss;
						int t1928_n = t1927_l.length;
						for (int t1929_i = 0; t1929_i < t1928_n; t1929_i++) {
							String w = t1927_l[t1929_i];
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
		List<String> t1930_l = order;
		int t1931_n = t1930_l.length;
		for (int t1932_i = 0; t1932_i < t1931_n; t1932_i++) {
			String v = t1930_l[t1932_i];
			{
				int lb = 0;
				List<String> t1933_l = (preds![v]) ?? (<String>[]);
				int t1934_n = t1933_l.length;
				for (int t1935_i = 0; t1935_i < t1934_n; t1935_i++) {
					String u = t1933_l[t1935_i];
					{
						lb = math.max(lb, (dictionaryGetValueOrDefault<String, int>(rankOf, u, 0)) + 1);
					}
				}
				if ((dictionaryGetValueOrDefault<String, int>(rankOf, v, 0)) < lb) {
					rankOf[v] = lb;
				}
			}
		}
		List<String> t1936_l = revOrder;
		int t1937_n = t1936_l.length;
		for (int t1938_i = 0; t1938_i < t1937_n; t1938_i++) {
			String v = t1936_l[t1938_i];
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
		List<String> t1939_l = order;
		int t1940_n = t1939_l.length;
		for (int t1941_i = 0; t1941_i < t1940_n; t1941_i++) {
			String v = t1939_l[t1941_i];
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
		List<PhaseEdge> t1942_l = sorted;
		int t1943_n = t1942_l.length;
		for (int t1944_i = 0; t1944_i < t1943_n; t1944_i++) {
			PhaseEdge e = t1942_l[t1944_i];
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
		List<String> t1945_l = dummies;
		int t1946_n = t1945_l.length;
		for (int t1947_i = 0; t1947_i < t1946_n; t1947_i++) {
			String id = t1945_l[t1947_i];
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
