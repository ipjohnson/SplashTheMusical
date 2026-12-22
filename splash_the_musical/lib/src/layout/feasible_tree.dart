// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class FeasibleTree {

	static SpanningTree find(LayoutGraph g) {
		SpanningTree t = g.scratch.spanningTree(g);
		int start = g.firstNode();
		int size = g.nodeCount;
		FeasibleTree.add(t, g, start);
		while (FeasibleTree.tightTree(t, g) < size) {
			int edge = FeasibleTree.findMinSlackEdge(t, g);
			double delta = t.contains(g.edgeV(edge)) ? Rank.slack(g, edge) : (-Rank.slack(g, edge));
			for (int v = 0; v < t.count; v++) {
				g.check.tick();
				g.node(t.g(v)).rank += delta;
			}
		}
		return t;
	}

	static int tightTree(SpanningTree t, LayoutGraph g) {
		void dfs(int v) {
			int t431_p = t.open;
			Int32List t428_a = t._byGraph;
			int t429_o = t431_p ~/ 67108864;
			int t430_n = t431_p % 67108864;
			if (t428_a[t429_o + v] == 0) {
				return;
			}
			KeyOrderPairWalker t432_e = g.nodeEdges(v).getEnumerator();
			while (t432_e.moveNext()) {
				int e = t432_e.current;
				{
					g.check.tick();
					int edgeV = g.edgeV(e);
					int w = (v == edgeV) ? g.edgeW(e) : edgeV;
					double slack = Rank.slack(g, e);
					if ((!t.contains(w)) && ((slack == 0.0) || slack.isNaN)) {
						FeasibleTree.add(t, g, w);
						t.addEdge(t.of(v), t.of(w));
						dfs(w);
					}
				}
			}
		}
		int nodes_p = t.nodes();
		Int32List nodes_a = t._nodes;
		int nodes_o = nodes_p ~/ 67108864;
		int nodes_n = nodes_p % 67108864;
		Int32List t433_a = nodes_a;
		int t434_o = nodes_o;
		int t435_n = nodes_n;
		for (int t436_i = 0; t436_i < t435_n; t436_i++) {
			int v = t433_a[t434_o + t436_i];
			{
				g.check.tick();
				dfs(t.g(v));
			}
		}
		return t.count;
	}

	static void add(SpanningTree t, LayoutGraph g, int v) {
		t.add(v);
		int open_p = t.open;
		Int32List open_a = t._byGraph;
		int open_o = open_p ~/ 67108864;
		int open_n = open_p % 67108864;
		KeyOrderPairWalker t437_e = g.nodeEdges(v).getEnumerator();
		while (t437_e.moveNext()) {
			int e = t437_e.current;
			{
				int edgeV = g.edgeV(e);
				int w = (v == edgeV) ? g.edgeW(e) : edgeV;
				if (w == v) {
					continue;
				}
				if (t.contains(w)) {
					open_a[open_o + w]--;
				} else {
					open_a[open_o + v]++;
				}
			}
		}
	}

	static int findMinSlackEdge(SpanningTree t, LayoutGraph g) {
		int best = -1;
		double bestSlack = double.nan;
		KeyOrderWalker t438_e = g.walkEdges().getEnumerator();
		while (t438_e.moveNext()) {
			int e = t438_e.current;
			{
				g.check.tick();
				if (t.contains(g.edgeV(e)) != t.contains(g.edgeW(e))) {
					double slack = Rank.slack(g, e);
					if ((!slack.isNaN) && ((best < 0) || (slack < bestSlack))) {
						best = e;
						bestSlack = slack;
					}
				}
			}
		}
		return (best >= 0) ? best : (throw StateError("dagre cannot rank a graph that is not connected."));
	}
}
