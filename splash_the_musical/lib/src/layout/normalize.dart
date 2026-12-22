// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class Normalize {

	static void run(LayoutGraph g) {
		g.label.dummyChains.clear();
		Int32List t704_a = g.edges();
		int t705_o = 0;
		int t706_n = t704_a.length;
		for (int t707_i = 0; t707_i < t706_n; t707_i++) {
			int e = t704_a[t705_o + t707_i];
			{
				g.check.tick();
				Normalize.normalizeEdge(g, e);
			}
		}
	}

	static void normalizeEdge(LayoutGraph g, int e) {
		int v = g.edgeV(e);
		double vRank = g.node(v).rank;
		int w = g.edgeW(e);
		double wRank = g.node(w).rank;
		String? name = g.edgeName(e);
		LayoutEdge edgeLabel = g.edge(e);
		double labelRank = edgeLabel.labelRank;
		if (wRank == (vRank + 1.0)) {
			return;
		}
		g.removeEdge(e);
		int i = 0;
		for (++vRank; vRank < wRank; ++i, ++vRank) {
			g.check.tick();
			edgeLabel.points = <PathPoint>[];
			LayoutNode attrs = LayoutNode();
			attrs.edgeLabel = edgeLabel;
			attrs.edgeObj = e;
			attrs.rank = vRank;
			int dummy = Util.addDummyNode(g, "edge", attrs, "_d");
			if (vRank == labelRank) {
				attrs.width = edgeLabel.width;
				attrs.height = edgeLabel.height;
				attrs.dummy = "edge-label";
				attrs.labelPos = edgeLabel.labelPos;
			}
			LayoutEdge t708_new = LayoutEdge();
			t708_new.weight = edgeLabel.weight;
			g.setEdgeIntIntTEdgeString(v, dummy, t708_new, name);
			if (i == 0) {
				g.label.dummyChains.add(dummy);
			}
			v = dummy;
		}
		LayoutEdge t709_new = LayoutEdge();
		t709_new.weight = edgeLabel.weight;
		g.setEdgeIntIntTEdgeString(v, w, t709_new, name);
	}

	static void undo(LayoutGraph g) {
		List<int> t710_l = g.label.dummyChains;
		int t711_n = t710_l.length;
		for (int t712_i = 0; t712_i < t711_n; t712_i++) {
			int first = t710_l[t712_i];
			{
				int v = first;
				LayoutNode node = g.node(v);
				LayoutEdge origLabel = node.edgeLabel!;
				int e = node.edgeObj;
				g.setEdgeIntIntTEdgeString(g.edgeV(e), g.edgeW(e), origLabel, g.edgeName(e));
				while (node.dummy != null) {
					g.check.tick();
					int w = g.successors(v)[0];
					g.removeNode(v);
					origLabel.points!.add(PathPoint.ofDoubleDouble(node.x, node.y));
					if (node.dummy! == "edge-label") {
						origLabel.hasPosition = true;
						origLabel.x = node.x;
						origLabel.y = node.y;
						origLabel.width = node.width;
						origLabel.height = node.height;
					}
					v = w;
					node = g.node(v);
				}
			}
		}
	}
}
