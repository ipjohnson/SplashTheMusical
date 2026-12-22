// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class Util {

	static int addDummyNode(LayoutGraph g, String type, LayoutNode attrs, String name) {
		String v;
		do {
			v = g.ids.next(name);
		} while (g.hasNodeString(v));
		attrs.dummy = type;
		return g.setNode(v, attrs);
	}

	static int addBorderNode(LayoutGraph g, String prefix) {
		return Util.addDummyNode(g, "border", LayoutNode(), prefix);
	}

	static LayoutGraph simplify(LayoutGraph g) {
		LayoutGraph simplified = g.scratch.layoutGraph(g.label, g.ids, false, false, g.check);
		HandleMap handles = g.scratch.handles(g.nodeHandleCount);
		KeyOrderWalker t844_e = g.walkNodes().getEnumerator();
		while (t844_e.moveNext()) {
			int v = t844_e.current;
			{
				g.check.tick();
				handles.setItem(v, simplified.addNode(g.name(v), g.arrayIndex(v), g.node(v)));
			}
		}
		KeyOrderWalker t845_e = g.walkEdges().getEnumerator();
		while (t845_e.moveNext()) {
			int e = t845_e.current;
			{
				g.check.tick();
				int v = handles.getItem(g.edgeV(e));
				int w = handles.getItem(g.edgeW(e));
				int existing = simplified.findEdge(v, w, null);
				double simpleWeight = (existing >= 0) ? simplified.edge(existing).weight : 0.0;
				double simpleMinLen = (existing >= 0) ? simplified.edge(existing).minLen : 1.0;
				LayoutEdge label = g.edge(e);
				LayoutEdge t846_new = LayoutEdge();
				t846_new.weight = simpleWeight + label.weight;
				t846_new.minLen = math.max(simpleMinLen, label.minLen);
				simplified.setEdgeIntIntTEdgeString(v, w, t846_new, null);
			}
		}
		return simplified;
	}

	static LayoutGraph asNonCompoundGraph(LayoutGraph g) {
		LayoutGraph simplified = g.scratch.layoutGraph(g.label, g.ids, g.isMultigraph, false, g.check);
		HandleMap handles = g.scratch.handles(g.nodeHandleCount);
		KeyOrderWalker t847_e = g.walkNodes().getEnumerator();
		while (t847_e.moveNext()) {
			int v = t847_e.current;
			{
				g.check.tick();
				if (!g.hasChildren(v)) {
					handles.setItem(v, simplified.addNode(g.name(v), g.arrayIndex(v), g.node(v)));
				}
			}
		}
		KeyOrderWalker t848_e = g.walkEdges().getEnumerator();
		while (t848_e.moveNext()) {
			int e = t848_e.current;
			{
				g.check.tick();
				int v = handles.getItem(g.edgeV(e));
				int w = handles.getItem(g.edgeW(e));
				if ((v < 0) || (w < 0)) {
					throw DagreException("Cannot set properties of undefined (setting 'rank')");
				}
				simplified.setEdgeIntIntTEdgeString(v, w, g.edge(e), g.edgeName(e));
			}
		}
		return simplified;
	}

	static void normalizeRanks(LayoutGraph g) {
		Int32List nodes = g.nodes();
		double min = Util.minRank(g, nodes);
		Int32List t849_a = nodes;
		int t850_o = 0;
		int t851_n = nodes.length;
		for (int t852_i = 0; t852_i < t851_n; t852_i++) {
			int v = t849_a[t850_o + t852_i];
			{
				g.check.tick();
				LayoutNode node = g.node(v);
				if (node.hasRank) {
					node.rank -= min;
				}
			}
		}
	}

	static void removeEmptyRanks(LayoutGraph g) {
		Int32List nodes = g.nodes();
		double offset = Util.minRank(g, nodes);
		int length = 0;
		Int32List t853_a = nodes;
		int t854_o = 0;
		int t855_n = nodes.length;
		for (int t856_i = 0; t856_i < t855_n; t856_i++) {
			int v = t853_a[t854_o + t856_i];
			{
				double rank = g.node(v).rank - offset;
				if (Util.isArrayIndex(rank)) {
					length = math.max(length, (rank.toInt()) + 1);
				}
			}
		}
		List<List<int>?> layers = List<List<int>?>.filled(length, null);
		Int32List t857_a = nodes;
		int t858_o = 0;
		int t859_n = nodes.length;
		for (int t860_i = 0; t860_i < t859_n; t860_i++) {
			int v = t857_a[t858_o + t860_i];
			{
				g.check.tick();
				double rank = g.node(v).rank - offset;
				if (Util.isArrayIndex(rank)) {
					(layers[rank.toInt()] = layers[rank.toInt()] ?? (<int>[])).add(v);
				}
			}
		}
		int delta = 0;
		double nodeRankFactor = g.label.nodeRankFactor;
		for (int i = 0; i < layers.length; i++) {
			g.check.tick();
			List<int>? vs = layers[i];
			if ((vs == null) && (((i.toDouble()).remainder(nodeRankFactor)) != 0.0)) {
				--delta;
			} else if ((delta != 0) && (vs != null)) {
				List<int> t861_l = vs!;
				int t862_n = t861_l.length;
				for (int t863_i = 0; t863_i < t862_n; t863_i++) {
					int v = t861_l[t863_i];
					{
						g.node(v).rank += delta.toDouble();
					}
				}
			}
		}
	}

	static double maxRank(LayoutGraph g) {
		double max = double.nan;
		Int32List t864_a = g.nodes();
		int t865_o = 0;
		int t866_n = t864_a.length;
		for (int t867_i = 0; t867_i < t866_n; t867_i++) {
			int v = t864_a[t865_o + t867_i];
			{
				g.check.tick();
				double rank = g.node(v).rank;
				if ((!rank.isNaN) && (max.isNaN || (rank > max))) {
					max = rank;
				}
			}
		}
		return max;
	}

	static PathPoint intersectRect(LayoutNode rect, PathPoint point) {
		double x = rect.x;
		double y = rect.y;
		double dx = point.x - x;
		double dy = point.y - y;
		double w = rect.width / 2.0;
		double h = rect.height / 2.0;
		if ((!Util.isTruthy(dx)) && (!Util.isTruthy(dy))) {
			throw DagreException("Not possible to find intersection inside of the rectangle");
		}
		double sx;
		double sy;
		if ((dy.abs() * w) > (dx.abs() * h)) {
			if (dy < 0.0) {
				h = -h;
			}
			sx = (h * dx) / dy;
			sy = h;
		} else {
			if (dx < 0.0) {
				w = -w;
			}
			sx = w;
			sy = (w * dy) / dx;
		}
		return PathPoint.ofDoubleDouble(x + sx, y + sy);
	}

	static List<Int32List?> buildLayerMatrix(LayoutGraph g, List<Int32List?>? reuse) {
		double maxRank = Util.maxRank(g);
		int rankCount = maxRank.isNaN ? 0 : ((maxRank.toInt()) + 1);
		List<Int32List?> result = ((reuse != null) && (reuse!.length == rankCount)) ? reuse! : (List<Int32List?>.filled(rankCount, null));
		Int32List lengths = g.scratch.rankLengths(rankCount);
		Int32List t868_a = g.nodes();
		int t869_o = 0;
		int t870_n = t868_a.length;
		for (int t871_i = 0; t871_i < t870_n; t871_i++) {
			int v = t868_a[t869_o + t871_i];
			{
				LayoutNode node = g.node(v);
				if (node.hasRank) {
					Int32List length_a = lengths;
					int length_i = node.rank.toInt();
					length_a[length_i] = math.max(length_a[length_i], node.order + 1);
				}
			}
		}
		for (int i = 0; i < rankCount; i++) {
			Int32List? layer = result[i];
			if ((layer == null) || (layer!.length != lengths[i])) {
				result[i] = layer = (lengths[i] == 0) ? (Int32List.fromList([])) : (Int32List(lengths[i]));
			}
			layer!.fillRange(0, layer!.length, -1);
		}
		Int32List t872_a = g.nodes();
		int t873_o = 0;
		int t874_n = t872_a.length;
		for (int t875_i = 0; t875_i < t874_n; t875_i++) {
			int v = t872_a[t873_o + t875_i];
			{
				g.check.tick();
				LayoutNode node = g.node(v);
				if (node.hasRank) {
					result[node.rank.toInt()]![node.order] = v;
				}
			}
		}
		return result;
	}

	static double minRank(LayoutGraph g, Int32List nodes) {
		double min = double.nan;
		Int32List t876_a = nodes;
		int t877_o = 0;
		int t878_n = nodes.length;
		for (int t879_i = 0; t879_i < t878_n; t879_i++) {
			int v = t876_a[t877_o + t879_i];
			{
				double rank = g.node(v).rank;
				if ((!rank.isNaN) && (min.isNaN || (rank < min))) {
					min = rank;
				}
			}
		}
		return min;
	}

	static bool isTruthy(double value) {
		return (value != 0.0) && (!value.isNaN);
	}

	static bool isArrayIndex(double value) {
		return ((value >= 0.0) && (value <= 4294967294.0)) && (value.floorToDouble() == value);
	}
}
