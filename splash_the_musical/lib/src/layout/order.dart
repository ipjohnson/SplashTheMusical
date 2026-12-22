// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class Order {

	static void run(LayoutGraph g) {
		double maxRank = Util.maxRank(g);
		if (maxRank.isNaN) {
			return;
		}
		List<List<int>?> nodesByRank = LayerGraph.nodesByRank(g, maxRank.toInt());
		List<LayerGraph> downLayerGraphs = <LayerGraph>[];
		for (int rank = 1; (rank.toDouble()) < (maxRank + 1.0); rank++) {
			downLayerGraphs.add(LayerGraph.build(g, nodesByRank[rank]!, rank.toDouble(), true));
		}
		List<LayerGraph> upLayerGraphs = <LayerGraph>[];
		for (double rank = maxRank - 1.0; rank > (-1.0); rank--) {
			upLayerGraphs.add(LayerGraph.build(g, nodesByRank[rank.toInt()]!, rank, false));
		}
		Order.initOrder(g);
		double bestCC = double.infinity;
		List<Int32List?>? best = null;
		List<Int32List?>? spare = null;
		bool crossingsAtLeastZero = Order.weightsAtLeastZero(g);
		for (int i = 0, lastBest = 0; lastBest < 4; ++i, ++lastBest) {
			g.check.now();
			Order.sweepLayerGraphs(g.scratch, g.nodeHandleCount, ((i.remainder(2)) == 1) ? downLayerGraphs : upLayerGraphs, (i.remainder(4)) >= 2);
			List<Int32List?> layering = Util.buildLayerMatrix(g, spare ?? g.scratch.takeMatrix());
			double cc = Order.crossCount(g, layering);
			if (cc < bestCC) {
				lastBest = 0;
				spare = best;
				best = layering;
				bestCC = cc;
				if ((cc == 0.0) && crossingsAtLeastZero) {
					break;
				}
			} else {
				spare = layering;
			}
		}
		Order.assignOrder(g, best!);
		g.scratch.giveMatrix(spare);
		g.scratch.giveMatrix(best);
	}

	static void initOrder(LayoutGraph g) {
		OrderScratch scratch = g.scratch.order;
		Int32List nodes = g.nodes();
		List<(double, int, int)?> simpleNodes = scratch.keys(nodes.length);
		int count = 0;
		double maxRank = double.nan;
		Int32List t713_a = nodes;
		int t714_o = 0;
		int t715_n = nodes.length;
		for (int t716_i = 0; t716_i < t715_n; t716_i++) {
			int v = t713_a[t714_o + t716_i];
			{
				if (g.hasChildren(v)) {
					continue;
				}
				double rank = g.node(v).rank;
				simpleNodes[count] = (rank, count, v);
				count++;
				if ((!rank.isNaN) && (maxRank.isNaN || (rank > maxRank))) {
					maxRank = rank;
				}
			}
		}
		Int32List next = scratch.counters(maxRank.isNaN ? 0 : ((maxRank.toInt()) + 1));
		List<bool> visited = scratch.visited(g.nodeHandleCount);
		void dfs(int v) {
			if (visited[v]) {
				return;
			}
			visited[v] = true;
			g.check.tick();
			LayoutNode node = g.node(v);
			node.order = next[node.rank.toInt()]++;
			Int32List t717_a = g.successors(v);
			int t718_o = 0;
			int t719_n = t717_a.length;
			for (int t720_i = 0; t720_i < t719_n; t720_i++) {
				int w = t717_a[t718_o + t720_i];
				{
					dfs(w);
				}
			}
		}
		List<(double, int, int)?> sorted_a = simpleNodes;
		int sorted_o = 0;
		int sorted_n = count;
		ArraySort.sortTSpanComparison<(double, int, int)>(sorted_a, sorted_o, sorted_n, ((double, int, int) a, (double, int, int) b) {
			int t721_p;
			return (!((t721_p = NumberCompare.compareToDoubleDouble(a.$1, b.$1)) == 0)) ? t721_p : a.$2.compareTo(b.$2);
		});
		List<(double, int, int)?> t722_a = sorted_a;
		int t723_o = sorted_o;
		int t724_n = sorted_n;
		for (int t725_i = 0; t725_i < t724_n; t725_i++) {
			(double, int, int) t726_e = t722_a[t723_o + t725_i]!;
			double key_1 = t726_e.$1;
			int key_2 = t726_e.$2;
			int key_3 = t726_e.$3;
			{
				dfs(key_3);
			}
		}
	}

	static double crossCount(LayoutGraph g, List<Int32List?> layering) {
		double cc = 0.0;
		for (int i = 1; i < layering.length; ++i) {
			cc += Order.twoLayerCrossCount(g, layering[i - 1]!, layering[i]!);
		}
		return cc;
	}

	static double twoLayerCrossCount(LayoutGraph g, Int32List northLayer, Int32List southLayer) {
		OrderScratch scratch = g.scratch.order;
		Int32List southPos = scratch.southPositionsFor(g.nodeHandleCount);
		for (int i = 0; i < southLayer.length; i++) {
			if (southLayer[i] >= 0) {
				southPos[southLayer[i]] = i;
			}
		}
		List<(int, double)> southEntries = scratch.southEntries;
		List<(int, double)> entries = scratch.nodeEntries;
		southEntries.clear();
		Int32List t727_a = northLayer;
		int t728_o = 0;
		int t729_n = northLayer.length;
		for (int t730_i = 0; t730_i < t729_n; t730_i++) {
			int v = t727_a[t728_o + t730_i];
			{
				g.check.tick();
				if (v < 0) {
					continue;
				}
				entries.clear();
				Int32List t731_a = g.outEdgesInt(v);
				int t732_o = 0;
				int t733_n = t731_a.length;
				for (int t734_i = 0; t734_i < t733_n; t734_i++) {
					int e = t731_a[t732_o + t734_i];
					{
						int t735_p;
						if ((t735_p = southPos[g.edgeW(e)]) >= 0) {
							entries.add((t735_p, g.edge(e).weight));
						}
					}
				}
				for (int i = 1; i < entries.length; i++) {
					(int, double) t736_t = entries[i];
					int entry_1 = t736_t.$1;
					double entry_2 = t736_t.$2;
					int j = i;
					for (; (j > 0) && (entries[j - 1].$1 > entry_1); j--) {
						entries[j] = entries[j - 1];
					}
					entries[j] = (entry_1, entry_2);
				}
				listAddRange(southEntries, entries);
			}
		}
		Int32List t737_a = southLayer;
		int t738_o = 0;
		int t739_n = southLayer.length;
		for (int t740_i = 0; t740_i < t739_n; t740_i++) {
			int v = t737_a[t738_o + t740_i];
			{
				if (v >= 0) {
					southPos[v] = -1;
				}
			}
		}
		int firstIndex = 1;
		while (firstIndex < southLayer.length) {
			firstIndex <<= 1;
		}
		int treeSize = (2 * firstIndex) - 1;
		firstIndex -= 1;
		Float64List tree = scratch.treeFor(treeSize);
		double cc = 0.0;
		List<(int, double)> t741_l = southEntries;
		int t742_n = t741_l.length;
		for (int t743_i = 0; t743_i < t742_n; t743_i++) {
			(int, double) t744_e = t741_l[t743_i];
			int pos = t744_e.$1;
			double weight = t744_e.$2;
			{
				g.check.tick();
				int index = pos + firstIndex;
				tree[index] += weight;
				double weightSum = 0.0;
				while (index > 0) {
					if ((index.remainder(2)) == 1) {
						weightSum += tree[index + 1];
					}
					index = (index - 1) >> 1;
					tree[index] += weight;
				}
				cc += weight * weightSum;
			}
		}
		return cc;
	}

	static bool weightsAtLeastZero(LayoutGraph g) {
		Int32List t745_a = g.edges();
		int t746_o = 0;
		int t747_n = t745_a.length;
		for (int t748_i = 0; t748_i < t747_n; t748_i++) {
			int e = t745_a[t746_o + t748_i];
			{
				if (g.edge(e).weight < 0.0) {
					return false;
				}
			}
		}
		return true;
	}

	static void sweepLayerGraphs(DagreScratch dagreScratch, int handles, List<LayerGraph> layerGraphs, bool biasRight) {
		ConstraintGraph cg = dagreScratch.constraints(handles);
		OrderScratch scratch = dagreScratch.order;
		List<LayerGraph> t749_l = layerGraphs;
		int t750_n = t749_l.length;
		for (int t751_i = 0; t751_i < t750_n; t751_i++) {
			LayerGraph lg = t749_l[t751_i];
			{
				lg.check.tick();
				int root = lg.rootNode;
				if (root < 0) {
					continue;
				}
				scratch.startRank(lg.nodeHandleCount);
				SortSubgraphResult sorted = SortSubgraph.run(lg, root, cg, biasRight, scratch);
				for (int i = 0; i < sorted.vs.length; i++) {
					lg.check.tick();
					lg.node(sorted.vs[i]).shared!.order = i;
				}
				Order.addSubgraphConstraints(lg, cg, sorted.vs, scratch.previousChild);
			}
		}
	}

	static void addSubgraphConstraints(LayerGraph g, ConstraintGraph cg, List<int> vs, Map<int, int> prev) {
		prev.clear();
		int rootPrev = -1;
		List<int> t752_l = vs;
		int t753_n = t752_l.length;
		for (int t754_i = 0; t754_i < t753_n; t754_i++) {
			int v = t752_l[t754_i];
			{
				g.check.tick();
				int child = g.parent(v);
				while (child != (-1)) {
					int parent = g.parent(child);
					int prevChild;
					if (parent != (-1)) {
						prevChild = dictionaryGetValueOrDefault<int, int>(prev, parent, -1);
						prev[parent] = child;
					} else {
						prevChild = rootPrev;
						rootPrev = child;
					}
					if ((prevChild != (-1)) && (prevChild != child)) {
						cg.setEdgeLayerGraphIntInt(g, prevChild, child);
						break;
					}
					child = parent;
				}
			}
		}
	}

	static void assignOrder(LayoutGraph g, List<Int32List?> layering) {
		List<Int32List?> t755_a = layering;
		int t756_o = 0;
		int t757_n = layering.length;
		for (int t758_i = 0; t758_i < t757_n; t758_i++) {
			Int32List layer = t755_a[t756_o + t758_i]!;
			{
				for (int i = 0; i < layer.length; i++) {
					g.check.tick();
					if (layer[i] < 0) {
						throw DagreException("Cannot set properties of undefined (setting 'order')");
					}
					g.node(layer[i]).order = i;
				}
			}
		}
	}
}
