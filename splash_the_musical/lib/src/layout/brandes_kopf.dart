// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class BrandesKopf {
	static final List<String?> Alignments = BrandesKopf.buildAlignments();

	static List<String?> buildAlignments() {
		return <String?>["ul", "ur", "dl", "dr"];
	}

	static Float64List positionX(LayoutGraph g, List<Int32List?> layering) {
		int size = 0;
		List<Int32List?> t214_a = layering;
		int t215_o = 0;
		int t216_n = layering.length;
		for (int t217_i = 0; t217_i < t216_n; t217_i++) {
			Int32List layer = t214_a[t215_o + t217_i]!;
			{
				Int32List t218_a = layer;
				int t219_o = 0;
				int t220_n = layer.length;
				for (int t221_i = 0; t221_i < t220_n; t221_i++) {
					int v = t218_a[t219_o + t221_i];
					{
						size = math.max(size, v + 1);
					}
				}
			}
		}
		PositionScratch scratch = g.scratch.position;
		Set<(int, int)> conflicts = scratch.conflicts;
		conflicts.clear();
		BrandesKopf.findType1Conflicts(g, layering, conflicts);
		BrandesKopf.findType2Conflicts(g, layering, conflicts);
		List<Float64List?> xss = List<Float64List?>.filled(4, null);
		for (int vert = 0; vert < 2; vert++) {
			bool up = vert == 0;
			for (int horiz = 0; horiz < 2; horiz++) {
				g.check.now();
				bool right = horiz == 1;
				BrandesKopfTurned adjusted = BrandesKopfTurned.ofIntArrayArrayBoolBool(layering, !up, right);
				(Int32List, Int32List) t222_t = BrandesKopf.verticalAlignment(g, adjusted, conflicts, up, size, scratch);
				Int32List? root = t222_t.$1;
				Int32List? align = t222_t.$2;
				Float64List xs = BrandesKopf.horizontalCompaction(g, adjusted, root!, align!, right, size, scratch.xs((vert * 2) + horiz, size), scratch.blocks);
				if (right) {
					for (int v = 0; v < size; v++) {
						xs[v] = -xs[v];
					}
				}
				xss[(vert * 2) + horiz] = xs;
			}
		}
		g.check.now();
		int smallestWidth = BrandesKopf.findSmallestWidthAlignment(g, layering, xss);
		BrandesKopf.alignCoordinates(layering, xss, smallestWidth, size);
		g.check.now();
		return BrandesKopf.balance(layering, xss, g.label.align, scratch.balanced(size));
	}

	static void findType1Conflicts(LayoutGraph g, List<Int32List?> layering, Set<(int, int)> conflicts) {
		for (int l = 1; l < layering.length; l++) {
			Int32List? prevLayer = layering[l - 1];
			Int32List? layer = layering[l];
			int k0 = 0;
			int scanPos = 0;
			int lastNode = (layer!.length > 0) ? layer![layer!.length - 1] : (-1);
			for (int i = 0; i < layer!.length; i++) {
				g.check.tick();
				int v = layer![i];
				int w = BrandesKopf.findOtherInnerSegmentNode(g, v);
				int k1 = (w >= 0) ? g.node(w).order : prevLayer!.length;
				if ((w >= 0) || (v == lastNode)) {
					for (int j = scanPos; j <= i; j++) {
						g.check.tick();
						int scanNode = layer![j];
						Int32List t223_a = g.predecessors(scanNode);
						int t224_o = 0;
						int t225_n = t223_a.length;
						for (int t226_i = 0; t226_i < t225_n; t226_i++) {
							int u = t223_a[t224_o + t226_i];
							{
								LayoutNode uLabel = g.node(u);
								int uPos = uLabel.order;
								if (((uPos < k0) || (k1 < uPos)) && (!((uLabel.dummy != null) && (g.node(scanNode).dummy != null)))) {
									BrandesKopf.addConflict(conflicts, u, scanNode);
								}
							}
						}
					}
					scanPos = i + 1;
					k0 = k1;
				}
			}
		}
	}

	static void findType2Conflicts(LayoutGraph g, List<Int32List?> layering, Set<(int, int)> conflicts) {
		for (int l = 1; l < layering.length; l++) {
			Int32List? north = layering[l - 1];
			Int32List? south = layering[l];
			double prevNorthPos = -1.0;
			double nextNorthPos = double.nan;
			int southPos = 0;
			for (int southLookahead = 0; southLookahead < south!.length; southLookahead++) {
				g.check.tick();
				int v = south![southLookahead];
				if (g.node(v).dummy == "border") {
					Int32List predecessors = g.predecessors(v);
					if (predecessors.length > 0) {
						nextNorthPos = g.node(predecessors[0]).order.toDouble();
						BrandesKopf.scan(g, south!, southPos, southLookahead, prevNorthPos, nextNorthPos, conflicts);
						southPos = southLookahead;
						prevNorthPos = nextNorthPos;
					}
				}
				BrandesKopf.scan(g, south!, southPos, south!.length, nextNorthPos, north!.length.toDouble(), conflicts);
			}
		}
	}

	static void scan(LayoutGraph g, Int32List south, int southPos, int southEnd, double prevNorthBorder, double nextNorthBorder, Set<(int, int)> conflicts) {
		for (int i = southPos; i < southEnd; i++) {
			g.check.tick();
			int v = south[i];
			if (g.node(v).dummy == null) {
				continue;
			}
			Int32List t227_a = g.predecessors(v);
			int t228_o = 0;
			int t229_n = t227_a.length;
			for (int t230_i = 0; t230_i < t229_n; t230_i++) {
				int u = t227_a[t228_o + t230_i];
				{
					LayoutNode uNode = g.node(u);
					if ((uNode.dummy != null) && (((uNode.order.toDouble()) < prevNorthBorder) || ((uNode.order.toDouble()) > nextNorthBorder))) {
						BrandesKopf.addConflict(conflicts, u, v);
					}
				}
			}
		}
	}

	static int findOtherInnerSegmentNode(LayoutGraph g, int v) {
		if (g.node(v).dummy == null) {
			return -1;
		}
		Int32List t231_a = g.predecessors(v);
		int t232_o = 0;
		int t233_n = t231_a.length;
		for (int t234_i = 0; t234_i < t233_n; t234_i++) {
			int u = t231_a[t232_o + t234_i];
			{
				if (g.node(u).dummy != null) {
					return u;
				}
			}
		}
		return -1;
	}

	static void addConflict(Set<(int, int)> conflicts, int v, int w) {
		conflicts.add((v < w) ? (v, w) : (w, v));
	}

	static bool hasConflict(Set<(int, int)> conflicts, int v, int w) {
		return conflicts.contains((v < w) ? (v, w) : (w, v));
	}

	static (Int32List, Int32List) verticalAlignment(LayoutGraph g, BrandesKopfTurned layering, Set<(int, int)> conflicts, bool up, int size, PositionScratch scratch) {
		(Int32List, Int32List, Int32List) t235_t = scratch.alignment(size);
		Int32List? root = t235_t.$1;
		Int32List? align = t235_t.$2;
		Int32List? pos = t235_t.$3;
		for (int l = 0; l < layering.count; l++) {
			for (int order = 0; order < layering.length(l); order++) {
				int v = layering.getItem(l, order);
				root![v] = v;
				align![v] = v;
				pos![v] = order;
			}
		}
		List<int> ws = scratch.neighbors;
		for (int l = 0; l < layering.count; l++) {
			int prevIdx = -1;
			for (int order = 0; order < layering.length(l); order++) {
				int v = layering.getItem(l, order);
				g.check.tick();
				Int32List neighbors = up ? g.predecessors(v) : g.successors(v);
				if (neighbors.length == 0) {
					continue;
				}
				ws.clear();
				Int32List t236_a = neighbors;
				int t237_o = 0;
				int t238_n = neighbors.length;
				for (int t239_i = 0; t239_i < t238_n; t239_i++) {
					int w = t236_a[t237_o + t239_i];
					{
						int j = ws.length;
						ws.add(w);
						for (; (j > 0) && (pos![ws[j - 1]] > pos![w]); j--) {
							ws[j] = ws[j - 1];
						}
						ws[j] = w;
					}
				}
				double mp = ((ws.length - 1).toDouble()) / 2.0;
				for (int i = mp.floorToDouble().toInt(), il = mp.ceilToDouble().toInt(); i <= il; ++i) {
					int w = ws[i];
					if (((align![v] == v) && (prevIdx < pos![w])) && (!BrandesKopf.hasConflict(conflicts, v, w))) {
						align![w] = v;
						align![v] = root![v] = root![w];
						prevIdx = pos![w];
					}
				}
			}
		}
		return (root!, align!);
	}

	static Float64List horizontalCompaction(LayoutGraph g, BrandesKopfTurned layering, Int32List root, Int32List align, bool reverseSep, int size, Float64List xs, BrandesKopfBlockGraph blocks) {
		blocks.start(size);
		GraphLabel label = g.label;
		for (int l = 0; l < layering.count; l++) {
			int u = -1;
			for (int order = 0; order < layering.length(l); order++) {
				int v = layering.getItem(l, order);
				g.check.tick();
				int vRoot = root[v];
				blocks.setNode(vRoot);
				if (u >= 0) {
					blocks.setEdgeMax(root[u], vRoot, BrandesKopf.sep(g, label.nodeSep, label.edgeSep, reverseSep, v, u));
				}
				u = v;
			}
		}
		blocks.iterate(false, xs, g, null);
		blocks.iterate(true, xs, g, reverseSep ? "borderLeft" : "borderRight");
		for (int l = 0; l < layering.count; l++) {
			for (int order = 0; order < layering.length(l); order++) {
				int v = align[layering.getItem(l, order)];
				xs[v] = xs[root[v]];
			}
		}
		return xs;
	}

	static int findSmallestWidthAlignment(LayoutGraph g, List<Int32List?> layering, List<Float64List?> xss) {
		int best = -1;
		double bestWidth = double.nan;
		for (int a = 0; a < xss.length; a++) {
			double max = double.negativeInfinity;
			double min = double.infinity;
			List<Int32List?> t240_a = layering;
			int t241_o = 0;
			int t242_n = layering.length;
			for (int t243_i = 0; t243_i < t242_n; t243_i++) {
				Int32List layer = t240_a[t241_o + t243_i]!;
				{
					Int32List t244_a = layer;
					int t245_o = 0;
					int t246_n = layer.length;
					for (int t247_i = 0; t247_i < t246_n; t247_i++) {
						int v = t244_a[t245_o + t247_i];
						{
							g.check.tick();
							double halfWidth = g.node(v).width / 2.0;
							max = math.max(xss[a]![v] + halfWidth, max);
							min = math.min(xss[a]![v] - halfWidth, min);
						}
					}
				}
			}
			double width = max - min;
			if ((!width.isNaN) && ((best < 0) || (width < bestWidth))) {
				best = a;
				bestWidth = width;
			}
		}
		return best;
	}

	static void alignCoordinates(List<Int32List?> layering, List<Float64List?> xss, int alignTo, int size) {
		(double, double) t248_t = (alignTo >= 0) ? BrandesKopf.extremes(layering, xss[alignTo]!) : (double.nan, double.nan);
		double alignToMin = t248_t.$1;
		double alignToMax = t248_t.$2;
		for (int a = 0; a < xss.length; a++) {
			if (a == alignTo) {
				continue;
			}
			(double, double) t249_t = BrandesKopf.extremes(layering, xss[a]!);
			double min = t249_t.$1;
			double max = t249_t.$2;
			double delta = ((a.remainder(2)) == 0) ? (alignToMin - min) : (alignToMax - max);
			if ((delta != 0.0) && (!delta.isNaN)) {
				Float64List? xs = xss[a];
				for (int v = 0; v < size; v++) {
					xs![v] += delta;
				}
			}
		}
	}

	static Float64List balance(List<Int32List?> layering, List<Float64List?> xss, String? align, Float64List result) {
		int chosen = -1;
		if (align != null) {
			chosen = ArrayIndexOf.indexOfStringArrayString(BrandesKopf.Alignments, InvariantCase.toLowerInvariantString(align!));
			if (chosen < 0) {
				throw StateError("dagre has no alignment '${align!}'.");
			}
		}
		int values_n = 4;
		int values_o = stack.allocF64(values_n);
		Float64List values_a = stack.f64;
		final values_ma = values_a;
		final values_mo = values_o;
		try {
			List<Int32List?> t250_a = layering;
			int t251_o = 0;
			int t252_n = layering.length;
			for (int t253_i = 0; t253_i < t252_n; t253_i++) {
				Int32List layer = t250_a[t251_o + t253_i]!;
				{
					Int32List t254_a = layer;
					int t255_o = 0;
					int t256_n = layer.length;
					for (int t257_i = 0; t257_i < t256_n; t257_i++) {
						int v = t254_a[t255_o + t257_i];
						{
							if (chosen >= 0) {
								result[v] = xss[chosen]![v];
								continue;
							}
							for (int a = 0; a < 4; a++) {
								values_a[values_o + a] = xss[a]![v];
							}
							ArraySort.sortDoubleSpan(values_a, values_o, values_n);
							result[v] = (values_a[values_o + 1] + values_a[values_o + 2]) / 2.0;
						}
					}
				}
			}
			return result;
		} finally {
			stack.freeF64(values_ma, values_mo);
		}
	}

	static (double, double) extremes(List<Int32List?> layering, Float64List xs) {
		double min = double.nan;
		double max = double.nan;
		List<Int32List?> t258_a = layering;
		int t259_o = 0;
		int t260_n = layering.length;
		for (int t261_i = 0; t261_i < t260_n; t261_i++) {
			Int32List layer = t258_a[t259_o + t261_i]!;
			{
				Int32List t262_a = layer;
				int t263_o = 0;
				int t264_n = layer.length;
				for (int t265_i = 0; t265_i < t264_n; t265_i++) {
					int v = t262_a[t263_o + t265_i];
					{
						double x = xs[v];
						if (x.isNaN) {
							continue;
						}
						if (min.isNaN || (x < min)) {
							min = x;
						}
						if (max.isNaN || (x > max)) {
							max = x;
						}
					}
				}
			}
		}
		return (min, max);
	}

	static double sep(LayoutGraph g, double nodeSep, double edgeSep, bool reverseSep, int v, int w) {
		LayoutNode vLabel = g.node(v);
		LayoutNode wLabel = g.node(w);
		double sum = vLabel.width / 2.0;
		double delta = 0.0;
		String? t266_s = (vLabel.labelPos == null) ? null : InvariantCase.toLowerInvariantString(vLabel.labelPos!);
		if (t266_s == "l") {
			delta = (-vLabel.width) / 2.0;
		} else if (t266_s == "r") {
			delta = vLabel.width / 2.0;
		}
		if ((delta != 0.0) && (!delta.isNaN)) {
			sum += reverseSep ? delta : (-delta);
		}
		delta = 0.0;
		sum += ((vLabel.dummy != null) ? edgeSep : nodeSep) / 2.0;
		sum += ((wLabel.dummy != null) ? edgeSep : nodeSep) / 2.0;
		sum += wLabel.width / 2.0;
		String? t267_s = (wLabel.labelPos == null) ? null : InvariantCase.toLowerInvariantString(wLabel.labelPos!);
		if (t267_s == "l") {
			delta = wLabel.width / 2.0;
		} else if (t267_s == "r") {
			delta = (-wLabel.width) / 2.0;
		}
		if ((delta != 0.0) && (!delta.isNaN)) {
			sum += reverseSep ? delta : (-delta);
		}
		return sum;
	}
}
