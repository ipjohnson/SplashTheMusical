// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class Acyclic {

	static void run(LayoutGraph g) {
		List<int> fas = (g.label.acyclicer == "greedy") ? GreedyFas.find(g) : Acyclic.dfsFas(g);
		List<int> t190_l = fas;
		int t191_n = t190_l.length;
		for (int t192_i = 0; t192_i < t191_n; t192_i++) {
			int e = t190_l[t192_i];
			{
				g.check.tick();
				LayoutEdge label = g.edge(e);
				g.removeEdge(e);
				label.forwardName = g.edgeName(e);
				label.reversed = true;
				g.setEdgeIntIntTEdgeString(g.edgeW(e), g.edgeV(e), label, g.ids.next("rev"));
			}
		}
	}

	static void undo(LayoutGraph g) {
		Int32List t193_a = g.edges();
		int t194_o = 0;
		int t195_n = t193_a.length;
		for (int t196_i = 0; t196_i < t195_n; t196_i++) {
			int e = t193_a[t194_o + t196_i];
			{
				g.check.tick();
				LayoutEdge label = g.edge(e);
				if (label.reversed) {
					g.removeEdge(e);
					String? forwardName = label.forwardName;
					label.reversed = false;
					label.forwardName = null;
					g.setEdgeIntIntTEdgeString(g.edgeW(e), g.edgeV(e), label, forwardName);
				}
			}
		}
	}

	static List<int> dfsFas(LayoutGraph g) {
		List<int> fas = <int>[];
		Set<int> visited = <int>{};
		Set<int> stack_ = <int>{};
		void dfs(int v) {
			if (!visited.add(v)) {
				return;
			}
			stack_.add(v);
			Int32List t197_a = g.outEdgesInt(v);
			int t198_o = 0;
			int t199_n = t197_a.length;
			for (int t200_i = 0; t200_i < t199_n; t200_i++) {
				int e = t197_a[t198_o + t200_i];
				{
					g.check.tick();
					int w = g.edgeW(e);
					if (stack_.contains(w)) {
						fas.add(e);
					} else {
						dfs(w);
					}
				}
			}
			stack_.remove(v);
		}
		Int32List t201_a = g.nodes();
		int t202_o = 0;
		int t203_n = t201_a.length;
		for (int t204_i = 0; t204_i < t203_n; t204_i++) {
			int v = t201_a[t202_o + t204_i];
			{
				dfs(v);
			}
		}
		return fas;
	}
}
