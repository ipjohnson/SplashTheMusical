// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PeleCompoundLayout {

	static void run(PeleCompound graph, int rootDirection, PeleOptions options, PeleScratch scratch, bool levels) {
		PeleCompoundState c = PeleCompoundState(graph, rootDirection, options, scratch);
		c.levels = levels;
		PeleCompoundLevels.levelsOf(c);
		PeleCompoundLevels.budgetPorts(c);
		PeleCompoundLevels.assignEdges(c);
		PeleCompoundOwn.setUp(c);
		c.ordered = (((!levels) && (c.budget > 1)) && (c.budget <= 400)) && (graph.edgeCount <= 500);
		c.flat = (c.levelCount > 1) && c.ordered;
		for (int q = 0; (q < c.levelCount) && c.flat; q++) {
			c.flat = c.order[q]!.direction == rootDirection;
		}
		if (c.flat) {
			PeleCompoundLayer.flatLayout(c);
		}
		int style = PeleCrossings.styleOf(options);
		PeleCrossings counter = scratch.crossings;
		int crossings = PeleCompoundLayout.chooseOrder(c, counter, style);
		if ((c.keyed == c.flat) && c.ordered) {
			PeleCompoundLayout.refinePortOrder(c, counter, style, crossings);
		}
		PeleCompoundOwn.placeEdges(c);
		PeleCompoundOwn.placeLabels(c);
		for (int k = 0; k < c.loopCount; k++) {
			int e = c.loops[k];
			int node = graph.source[e];
			graph.labelX[e] = ((graph.x[node] + (graph.width[node] / 2.0)) + c.metrics.loopLabel) + (graph.labelWidth[e] / 2.0);
			graph.labelY[e] = graph.y[node];
		}
	}

	static void inheritCrossedDirections(PeleCompound graph, PeleArena arena) {
		int n = graph.itemCount;
		Int32List mark = arena.ints(n);
		int stamp = 0;
		for (int e = 0; e < graph.edgeCount; e++) {
			int src = graph.source[e];
			int dst = graph.target[e];
			if ((((src < 0) || (dst < 0)) || (src == dst)) || (graph.parent[src] == graph.parent[dst])) {
				continue;
			}
			int a = ++stamp;
			for (int p = graph.parent[src]; (p >= 0) && (mark[p] != a); p = graph.parent[p]) {
				mark[p] = a;
			}
			int b = ++stamp;
			for (int p = graph.parent[dst]; (p >= 0) && (mark[p] != b); p = graph.parent[p]) {
				if (mark[p] != a) {
					graph.direction[p] = -1;
				}
				mark[p] = b;
			}
			for (int p = graph.parent[src]; (p >= 0) && (mark[p] == a); p = graph.parent[p]) {
				graph.direction[p] = -1;
				mark[p] = 0;
			}
		}
	}

	static int chooseOrder(PeleCompoundState c, PeleCrossings counter, int style) {
		c.keyed = c.flat;
		PeleCompoundPlace.place(c);
		if (!c.flat) {
			return -1;
		}
		int crossings = counter.count(c.graph, style, c.metrics.fan);
		if ((crossings.toDouble()) > (((c.flatCrossings.toDouble()) * 1.5) + 4.0)) {
			PeleCompoundSnapshot first = PeleCompoundSnapshot(c);
			c.keyed = false;
			PeleCompoundPlace.place(c);
			int own = counter.count(c.graph, style, c.metrics.fan);
			if (own >= crossings) {
				c.keyed = true;
				first.restore(c);
			} else {
				crossings = own;
			}
		}
		return crossings;
	}

	static void refinePortOrder(PeleCompoundState c, PeleCrossings counter, int style, int crossings) {
		if (!PeleCompoundPlace.hintPorts(c)) {
			return;
		}
		int before = (crossings >= 0) ? crossings : counter.count(c.graph, style, c.metrics.fan);
		if (before <= 0) {
			return;
		}
		PeleCompoundSnapshot first = PeleCompoundSnapshot(c);
		PeleCompoundPlace.place(c);
		if (counter.count(c.graph, style, c.metrics.fan) >= before) {
			first.restore(c);
		}
	}
}
