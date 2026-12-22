// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class Rank {

	static void run(LayoutGraph g) {
		String? t795_s = g.label.ranker;
		if (t795_s == "tight-tree") {
			Rank.longestPath(g);
			FeasibleTree.find(g);
		} else if (t795_s == "longest-path") {
			Rank.longestPath(g);
		} else {
			NetworkSimplex.run(g);
		}
	}

	static void longestPath(LayoutGraph g) {
		List<bool> visited = g.scratch.visited(g.nodeHandleCount);
		double dfs(int v) {
			g.check.tick();
			LayoutNode label = g.node(v);
			if (visited[v]) {
				return label.rank;
			}
			visited[v] = true;
			double rank = double.nan;
			KeyOrderWalker t796_e = g.walkOutEdges(v).getEnumerator();
			while (t796_e.moveNext()) {
				int e = t796_e.current;
				{
					double candidate = dfs(g.edgeW(e)) - g.edge(e).minLen;
					if ((!candidate.isNaN) && (rank.isNaN || (candidate < rank))) {
						rank = candidate;
					}
				}
			}
			if (rank.isNaN || (rank == double.infinity)) {
				rank = 0.0;
			}
			return label.rank = rank;
		}
		KeyOrderWalker t797_e = g.walkNodes().getEnumerator();
		while (t797_e.moveNext()) {
			int v = t797_e.current;
			{
				if (!g.hasInEdges(v)) {
					dfs(v);
				}
			}
		}
	}

	static double slack(LayoutGraph g, int e) {
		return (g.node(g.edgeW(e)).rank - g.node(g.edgeV(e)).rank) - g.edge(e).minLen;
	}
}
