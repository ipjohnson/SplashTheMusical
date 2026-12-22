// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class NetworkSimplex {

	static void run(LayoutGraph input) {
		LayoutGraph g = Util.simplify(input);
		Rank.longestPath(g);
		SpanningTree t = FeasibleTree.find(g);
		NetworkSimplex.initLowLimValues(t);
		NetworkSimplex.initCutValues(t, g);
		int e;
		while ((e = NetworkSimplex.leaveEdge(t)) >= 0) {
			g.check.tick();
			int f = NetworkSimplex.enterEdge(t, g, e);
			NetworkSimplex.exchangeEdges(t, g, e, f);
		}
	}

	static void initCutValues(SpanningTree t, LayoutGraph g) {
		Graph<TreeLabel, TreeLabel> tree = t.graph;
		int count = NetworkSimplex.postorder(t);
		int vs_p = t.order;
		Int32List vs_a = t._values;
		int vs_o = vs_p ~/ 67108864;
		int vs_n = vs_p % 67108864;
		for (int i = 0; i < (count - 1); i++) {
			g.check.tick();
			int child = vs_a[vs_o + i];
			int t594_p = t.parent;
			Int32List t591_a = t._values;
			int t592_o = t594_p ~/ 67108864;
			int t593_n = t594_p % 67108864;
			int parent = t591_a[t592_o + child];
			t.setCutValue(tree.findEdge(child, parent, null), NetworkSimplex.calcCutValue(t, g, child));
		}
	}

	static double calcCutValue(SpanningTree t, LayoutGraph g, int child) {
		Graph<TreeLabel, TreeLabel> tree = t.graph;
		int t598_p = t.parent;
		Int32List t595_a = t._values;
		int t596_o = t598_p ~/ 67108864;
		int t597_n = t598_p % 67108864;
		int parent = t595_a[t596_o + child];
		int gChild = t.g(child);
		int gParent = t.g(parent);
		bool childIsTail = true;
		int graphEdge = g.findEdge(gChild, gParent, null);
		if (graphEdge < 0) {
			childIsTail = false;
			graphEdge = g.findEdge(gParent, gChild, null);
		}
		double cutValue = g.edge(graphEdge).weight;
		KeyOrderPairWalker t599_e = g.nodeEdges(gChild).getEnumerator();
		while (t599_e.moveNext()) {
			int e = t599_e.current;
			{
				g.check.tick();
				bool isOutEdge = g.edgeV(e) == gChild;
				int other = isOutEdge ? g.edgeW(e) : g.edgeV(e);
				if (other != gParent) {
					bool pointsToHead = isOutEdge == childIsTail;
					double otherWeight = g.edge(e).weight;
					cutValue += pointsToHead ? otherWeight : (-otherWeight);
					int treeEdge = tree.findEdge(child, t.of(other), null);
					if (treeEdge >= 0) {
						double otherCutValue = t.cutValue(treeEdge);
						cutValue += pointsToHead ? (-otherCutValue) : otherCutValue;
					}
				}
			}
		}
		return cutValue;
	}

	static void initLowLimValues(SpanningTree t) {
		NetworkSimplex.number(t, t.graph.firstNode(), -1, 1);
	}

	static int number(SpanningTree t, int v, int parent, int nextLim) {
		Graph<TreeLabel, TreeLabel> tree = t.graph;
		int low = nextLim;
		tree.check.tick();
		KeyOrderPairWalker t600_e = tree.neighbors(v).getEnumerator();
		while (t600_e.moveNext()) {
			int w = t600_e.current;
			{
				if (w != parent) {
					nextLim = NetworkSimplex.number(t, w, v, nextLim);
				}
			}
		}
		int t604_p = t.low;
		Int32List t601_a = t._values;
		int t602_o = t604_p ~/ 67108864;
		int t603_n = t604_p % 67108864;
		t601_a[t602_o + v] = low;
		int t608_p = t.lim;
		Int32List t605_a = t._values;
		int t606_o = t608_p ~/ 67108864;
		int t607_n = t608_p % 67108864;
		t605_a[t606_o + v] = nextLim;
		int t612_p = t.parent;
		Int32List t609_a = t._values;
		int t610_o = t612_p ~/ 67108864;
		int t611_n = t612_p % 67108864;
		t609_a[t610_o + v] = parent;
		int t616_p = t.byLim;
		Int32List t613_a = t._values;
		int t614_o = t616_p ~/ 67108864;
		int t615_n = t616_p % 67108864;
		t613_a[t614_o + nextLim] = v;
		return nextLim + 1;
	}

	static int leaveEdge(SpanningTree t) {
		Graph<TreeLabel, TreeLabel> tree = t.graph;
		KeyOrderWalker t617_e = tree.walkEdges().getEnumerator();
		while (t617_e.moveNext()) {
			int e = t617_e.current;
			{
				tree.check.tick();
				if (t.cutValue(e) < 0.0) {
					return e;
				}
			}
		}
		return -1;
	}

	static int enterEdge(SpanningTree t, LayoutGraph g, int edge) {
		Graph<TreeLabel, TreeLabel> tree = t.graph;
		int v = tree.edgeV(edge);
		int w = tree.edgeW(edge);
		if (!g.hasEdge(t.g(v), t.g(w), null)) {
			int t618_d = w;
			int t619_d = v;
			v = t618_d;
			w = t619_d;
		}
		int tail = v;
		bool flip = false;
		int t623_p = t.lim;
		Int32List t620_a = t._values;
		int t621_o = t623_p ~/ 67108864;
		int t622_n = t623_p % 67108864;
		int t627_p = t.lim;
		Int32List t624_a = t._values;
		int t625_o = t627_p ~/ 67108864;
		int t626_n = t627_p % 67108864;
		if (t620_a[t621_o + v] > t624_a[t625_o + w]) {
			tail = w;
			flip = true;
		}
		int t631_p = t.low;
		Int32List t628_a = t._values;
		int t629_o = t631_p ~/ 67108864;
		int t630_n = t631_p % 67108864;
		int low = t628_a[t629_o + tail];
		int t635_p = t.lim;
		Int32List t632_a = t._values;
		int t633_o = t635_p ~/ 67108864;
		int t634_n = t635_p % 67108864;
		int lim = t632_a[t633_o + tail];
		int best = -1;
		double bestSlack = double.nan;
		KeyOrderWalker t636_e = g.walkEdges().getEnumerator();
		while (t636_e.moveNext()) {
			int candidate = t636_e.current;
			{
				g.check.tick();
				if ((flip == NetworkSimplex.isDescendant(t, t.of(g.edgeV(candidate)), low, lim)) && (flip != NetworkSimplex.isDescendant(t, t.of(g.edgeW(candidate)), low, lim))) {
					double slack = Rank.slack(g, candidate);
					if ((!slack.isNaN) && ((best < 0) || (slack < bestSlack))) {
						best = candidate;
						bestSlack = slack;
					}
				}
			}
		}
		return (best >= 0) ? best : (throw StateError("dagre found no edge to enter the tree."));
	}

	static void exchangeEdges(SpanningTree t, LayoutGraph g, int e, int f) {
		Graph<TreeLabel, TreeLabel> tree = t.graph;
		int child = tree.edgeV(e);
		int parent = tree.edgeW(e);
		int t640_p = t.parent;
		Int32List t637_a = t._values;
		int t638_o = t640_p ~/ 67108864;
		int t639_n = t640_p % 67108864;
		if (t637_a[t638_o + child] != parent) {
			int t641_d = parent;
			int t642_d = child;
			child = t641_d;
			parent = t642_d;
		}
		int tail = t.of(g.edgeV(f));
		int head = t.of(g.edgeW(f));
		double slack = Rank.slack(g, f);
		int t646_p = t.low;
		Int32List t643_a = t._values;
		int t644_o = t646_p ~/ 67108864;
		int t645_n = t646_p % 67108864;
		int t650_p = t.lim;
		Int32List t647_a = t._values;
		int t648_o = t650_p ~/ 67108864;
		int t649_n = t650_p % 67108864;
		double delta = NetworkSimplex.isDescendant(t, tail, t643_a[t644_o + child], t647_a[t648_o + child]) ? slack : (-slack);
		for (int lim = t._values[(t.low ~/ 67108864) + child]; lim <= t._values[(t.lim ~/ 67108864) + child]; lim++) {
			g.check.tick();
			int t654_p = t.byLim;
			Int32List t651_a = t._values;
			int t652_o = t654_p ~/ 67108864;
			int t653_n = t654_p % 67108864;
			g.node(t.g(t651_a[t652_o + lim])).rank += delta;
		}
		int ancestor = tail;
		while (!NetworkSimplex.isDescendant(t, head, t._values[(t.low ~/ 67108864) + ancestor], t._values[(t.lim ~/ 67108864) + ancestor])) {
			g.check.tick();
			int t658_p = t.parent;
			Int32List t655_a = t._values;
			int t656_o = t658_p ~/ 67108864;
			int t657_n = t658_p % 67108864;
			ancestor = t655_a[t656_o + ancestor];
		}
		tree.removeEdge(e);
		t.addEdge(tail, head);
		int t662_p = t.parent;
		Int32List t659_a = t._values;
		int t660_o = t662_p ~/ 67108864;
		int t661_n = t662_p % 67108864;
		int t666_p = t.low;
		Int32List t663_a = t._values;
		int t664_o = t666_p ~/ 67108864;
		int t665_n = t666_p % 67108864;
		NetworkSimplex.number(t, ancestor, t659_a[t660_o + ancestor], t663_a[t664_o + ancestor]);
		Int32List t667_a = Int32List.fromList([child, parent]);
		int t668_o = 0;
		int t669_n = 2;
		for (int t670_i = 0; t670_i < t669_n; t670_i++) {
			int start = t667_a[t668_o + t670_i];
			{
				for (int v = start; v != ancestor; v = t._values[(t.parent ~/ 67108864) + v]) {
					g.check.tick();
					int t674_p = t.parent;
					Int32List t671_a = t._values;
					int t672_o = t674_p ~/ 67108864;
					int t673_n = t674_p % 67108864;
					t.setCutValue(tree.findEdge(v, t671_a[t672_o + v], null), NetworkSimplex.calcCutValue(t, g, v));
				}
			}
		}
	}

	static bool isDescendant(SpanningTree t, int v, int rootLow, int rootLim) {
		int t678_p = t.lim;
		Int32List t675_a = t._values;
		int t676_o = t678_p ~/ 67108864;
		int t677_n = t678_p % 67108864;
		int lim = t675_a[t676_o + v];
		return (rootLow <= lim) && (lim <= rootLim);
	}

	static int postorder(SpanningTree t) {
		Graph<TreeLabel, TreeLabel> tree = t.graph;
		int t682_p = t.visited;
		Int32List t679_a = t._values;
		int t680_o = t682_p ~/ 67108864;
		int t681_n = t682_p % 67108864;
		t679_a.fillRange(t680_o, t680_o + t.count, 0);
		int count = 0;
		void dfs(int v) {
			int t686_p = t.visited;
			Int32List t683_a = t._values;
			int t684_o = t686_p ~/ 67108864;
			int t685_n = t686_p % 67108864;
			if (t683_a[t684_o + v] != 0) {
				return;
			}
			int t690_p = t.visited;
			Int32List t687_a = t._values;
			int t688_o = t690_p ~/ 67108864;
			int t689_n = t690_p % 67108864;
			t687_a[t688_o + v] = 1;
			tree.check.tick();
			KeyOrderPairWalker t691_e = tree.neighbors(v).getEnumerator();
			while (t691_e.moveNext()) {
				int w = t691_e.current;
				{
					dfs(w);
				}
			}
			int t695_p = t.order;
			Int32List t692_a = t._values;
			int t693_o = t695_p ~/ 67108864;
			int t694_n = t695_p % 67108864;
			t692_a[t693_o + (count++)] = v;
		}
		int t699_p = t.nodes();
		Int32List t696_a = t._nodes;
		int t697_o = t699_p ~/ 67108864;
		int t698_n = t699_p % 67108864;
		Int32List t700_a = t696_a;
		int t701_o = t697_o;
		int t702_n = t698_n;
		for (int t703_i = 0; t703_i < t702_n; t703_i++) {
			int v = t700_a[t701_o + t703_i];
			{
				dfs(v);
			}
		}
		return count;
	}
}
