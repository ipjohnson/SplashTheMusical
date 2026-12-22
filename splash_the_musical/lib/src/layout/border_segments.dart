// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class BorderSegments {

	static void add(LayoutGraph g) {
		void dfs(int v) {
			g.check.tick();
			Int32List t205_a = g.children(v);
			int t206_o = 0;
			int t207_n = t205_a.length;
			for (int t208_i = 0; t208_i < t207_n; t208_i++) {
				int child = t205_a[t206_o + t208_i];
				{
					dfs(child);
				}
			}
			LayoutNode node = g.node(v);
			if (!node.minRank.isNaN) {
				int length = ((node.maxRank - node.minRank).toInt()) + 1;
				node.borderLeft = Int32List(length);
				node.borderRight = Int32List(length);
				for (int i = 0; i < length; i++) {
					g.check.tick();
					BorderSegments.addBorderNode(g, "borderLeft", "_bl", v, node.borderLeft!, i, node.minRank + (i.toDouble()));
					BorderSegments.addBorderNode(g, "borderRight", "_br", v, node.borderRight!, i, node.minRank + (i.toDouble()));
				}
			}
		}
		Int32List t209_a = g.children(-1);
		int t210_o = 0;
		int t211_n = t209_a.length;
		for (int t212_i = 0; t212_i < t211_n; t212_i++) {
			int v = t209_a[t210_o + t212_i];
			{
				dfs(v);
			}
		}
	}

	static void addBorderNode(LayoutGraph g, String type, String prefix, int sg, Int32List border, int i, double rank) {
		LayoutNode label = LayoutNode();
		label.rank = rank;
		label.borderType = type;
		int curr = Util.addDummyNode(g, "border", label, prefix);
		border[i] = curr;
		g.setParent(curr, sg);
		if (i > 0) {
			LayoutEdge t213_new = LayoutEdge();
			t213_new.weight = 1.0;
			g.setEdgeIntIntTEdgeString(border[i - 1], curr, t213_new, null);
		}
	}
}
