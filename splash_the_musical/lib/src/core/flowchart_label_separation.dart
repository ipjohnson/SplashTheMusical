// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartLabelSeparation {
	static const double Beside = 4.0;
	static const double Gap = 2.0;
	static const double Step = 2.0;
	static const double Tolerance = 0.01;
	static const int CurveSegments = 16;

	static void apply(FlowchartDrawing drawing, Checkpoint checkpoint) {
		List<FlowchartNodeDrawing> t10154_l = drawing.nodes;
		int t10155_n = t10154_l.length;
		for (int t10156_i = 0; t10156_i < t10155_n; t10156_i++) {
			FlowchartNodeDrawing node = t10154_l[t10156_i];
			{
				FlowchartDrawing? subgraph = null;
				if ((subgraph = node.subgraph) != null) {
					FlowchartLabelSeparation.apply(subgraph!, checkpoint);
				}
			}
		}
		List<ShapeBounds> fixedBoxes = FlowchartLabelSeparation.nodeBoxes(drawing);
		List<FlowchartClusterDrawing> t10158_l = drawing.clusters;
		int t10159_n = t10158_l.length;
		for (int t10160_i = 0; t10160_i < t10159_n; t10160_i++) {
			FlowchartClusterDrawing cluster = t10158_l[t10160_i];
			{
				if (cluster.label.hasText) {
					fixedBoxes.add(ShapeBounds.ofDoubleDoubleDoubleDouble(cluster.labelX, cluster.labelY, cluster.labelX + cluster.label.width, cluster.labelY + cluster.label.height));
				}
			}
		}
		List<FlowchartLabelSeparationLabel> labels = <FlowchartLabelSeparationLabel>[];
		for (int e = 0; e < drawing.edges.length; e++) {
			FlowchartEdgeDrawing edge = drawing.edges[e];
			FlowchartLabelBox? label = null;
			if (((label = edge.label) != null) && (label!.hasText == true)) {
				labels.add(FlowchartLabelSeparationLabel.ofIntIntDoubleDoubleDoubleDoubleBool(e, -1, label!.width, label!.height, edge.labelX, edge.labelY, edge.start == edge.end));
			}
			for (int t = 0; t < edge.terminals.length; t++) {
				FlowchartTerminalLabel? terminal = null;
				FlowchartLabelBox t10164_p;
				if (((terminal = edge.terminals[t]) != null) && (((t10164_p = terminal!.label) != null) && (t10164_p.hasText == true))) {
					labels.add(FlowchartLabelSeparationLabel.ofIntIntDoubleDoubleDoubleDoubleBool(e, t, terminal!.label.width, terminal!.label.height, terminal!.x, terminal!.y, false));
				}
			}
		}
		if (labels.length == 0) {
			return;
		}
		List<List<ShapePoint>?> paths = List<List<ShapePoint>?>.filled(drawing.edges.length, null);
		List<(double, double)?>? best = null;
		int bestAcross = 0;
		List<bool> t10166_a = List<bool>.of([false, true], growable: false);
		int t10167_o = 0;
		int t10168_n = 2;
		for (int t10169_i = 0; t10169_i < t10168_n; t10169_i++) {
			bool loopsFirst = t10166_a[t10167_o + t10169_i];
			{
				List<(int, int)> keyed = <(int, int)>[];
				for (int i = 0; i < labels.length; i++) {
					keyed.add(((labels[i].terminal >= 0) ? 2 : ((labels[i].loop == loopsFirst) ? 0 : 1), i));
				}
				keyed.sort(((int, int) a, (int, int) b) => (a.$1 != b.$1) ? a.$1.compareTo(b.$1) : a.$2.compareTo(b.$2));
				List<int> order = <int>[];
				List<(int, int)> t10170_l = keyed;
				int t10171_n = t10170_l.length;
				for (int t10172_i = 0; t10172_i < t10171_n; t10172_i++) {
					(int, int) t10173_e = t10170_l[t10172_i];
					int index = t10173_e.$2;
					{
						order.add(index);
					}
				}
				List<ShapeBounds> placed = List.of(fixedBoxes);
				List<ShapeBounds?> waiting = List<ShapeBounds?>.filled(order.length, null);
				for (int k = 0; k < order.length; k++) {
					FlowchartLabelSeparationLabel label = labels[order[k]];
					waiting[k] = FlowchartLabelSeparation.box(label.x, label.y, label.width, label.height);
				}
				List<(double, double)?> at = List<(double, double)?>.filled(labels.length, null);
				int across = 0;
				for (int k = 0; k < order.length; k++) {
					checkpoint.check(0, 0);
					FlowchartLabelSeparationLabel label = labels[order[k]];
					int t10174_b = label.edge;
					List<List<ShapePoint>?> t10175_r = List<List<ShapePoint>?>.filled(1, null);
					t10175_r[0] = paths[t10174_b];
					(double, double, bool) t10176_v;
					try {
						t10176_v = FlowchartLabelSeparation.place(drawing.edges[label.edge], t10175_r, label, placed, waiting, k + 1, waiting.length - (k + 1));
					} finally {
						paths[t10174_b] = t10175_r[0];
					}
					(double, double, bool) t10178_t = t10176_v;
					double placedX = t10178_t.$1;
					double placedY = t10178_t.$2;
					bool moved = t10178_t.$3;
					at[order[k]] = (placedX, placedY);
					across += moved ? 1 : 0;
				}
				if ((best == null) || (across < bestAcross)) {
					List<(double, double)?> t10179_d = at;
					int t10180_d = across;
					best = t10179_d;
					bestAcross = t10180_d;
				}
				if ((across == 0) || (!labels.any((FlowchartLabelSeparationLabel label) => label.loop))) {
					break;
				}
			}
		}
		for (int i = 0; i < labels.length; i++) {
			FlowchartLabelSeparationLabel label = labels[i];
			(double, double) t10181_t = best![i]!;
			double x = t10181_t.$1;
			double y = t10181_t.$2;
			FlowchartEdgeDrawing edge = drawing.edges[label.edge];
			if (label.terminal < 0) {
				double t10182_d = x;
				double t10183_d = y;
				edge.labelX = t10182_d;
				edge.labelY = t10183_d;
			} else if ((x != label.x) || (y != label.y)) {
				List<FlowchartTerminalLabel> terminals = <FlowchartTerminalLabel>[...edge.terminals];
				FlowchartTerminalLabel placedTerminal = terminals[label.terminal].copy();
				placedTerminal.x = x;
				placedTerminal.y = y;
				terminals[label.terminal] = placedTerminal;
				edge.terminals = terminals;
			}
		}
	}

	static List<ShapePoint> pathPoints(Uint16List data_a, int data_o, int data_n) {
		List<ShapePoint> points = <ShapePoint>[];
		MarkerEndsReader reader = MarkerEndsReader.ofCharSpan(data_a, data_o, data_n);
		double x = 0.0;
		double y = 0.0;
		double startX = 0.0;
		double startY = 0.0;
		Uint16List command = Uint16List(1);
		command[0] = 0;
		while (reader.next(command)) {
			bool relative = CharCategory.isLower(command[0]);
			double ox = relative ? x : 0.0;
			double oy = relative ? y : 0.0;
			int t10184_s = InvariantCase.toUpperInvariantChar(command[0]);
			if (t10184_s == 77) {
				double mx = reader.number() + ox;
				double my = reader.number() + oy;
				if (reader.failed) {
					return points;
				}
				double t10185_d = mx;
				double t10186_d = my;
				double t10187_d = mx;
				double t10188_d = my;
				x = t10185_d;
				y = t10186_d;
				startX = t10187_d;
				startY = t10188_d;
				command[0] = relative ? 108 : 76;
			} else if (((t10184_s == 76) || (t10184_s == 72)) || (t10184_s == 86)) {
				int upper = InvariantCase.toUpperInvariantChar(command[0]);
				double lx = (upper == 86) ? x : (reader.number() + ox);
				double ly = (upper == 72) ? y : (reader.number() + oy);
				if (reader.failed) {
					return points;
				}
				double t10189_d = lx;
				double t10190_d = ly;
				x = t10189_d;
				y = t10190_d;
			} else if (t10184_s == 67) {
				double c1x = reader.number() + ox;
				double c1y = reader.number() + oy;
				double c2x = reader.number() + ox;
				double c2y = reader.number() + oy;
				double ex = reader.number() + ox;
				double ey = reader.number() + oy;
				if (reader.failed) {
					return points;
				}
				for (int i = 1; i < 16; i++) {
					double t = (i.toDouble()) / 16.0;
					double u = 1.0 - t;
					points.add(ShapePoint.ofDoubleDouble((((((u * u) * u) * x) + ((((3.0 * u) * u) * t) * c1x)) + ((((3.0 * u) * t) * t) * c2x)) + (((t * t) * t) * ex), (((((u * u) * u) * y) + ((((3.0 * u) * u) * t) * c1y)) + ((((3.0 * u) * t) * t) * c2y)) + (((t * t) * t) * ey)));
				}
				double t10191_d = ex;
				double t10192_d = ey;
				x = t10191_d;
				y = t10192_d;
			} else if (t10184_s == 81) {
				double qx = reader.number() + ox;
				double qy = reader.number() + oy;
				double ex = reader.number() + ox;
				double ey = reader.number() + oy;
				if (reader.failed) {
					return points;
				}
				for (int i = 1; i < 16; i++) {
					double t = (i.toDouble()) / 16.0;
					double u = 1.0 - t;
					points.add(ShapePoint.ofDoubleDouble((((u * u) * x) + (((2.0 * u) * t) * qx)) + ((t * t) * ex), (((u * u) * y) + (((2.0 * u) * t) * qy)) + ((t * t) * ey)));
				}
				double t10193_d = ex;
				double t10194_d = ey;
				x = t10193_d;
				y = t10194_d;
			} else if (t10184_s == 65) {
				for (int i = 0; i < 5; i++) {
					reader.number();
				}
				double ax = reader.number() + ox;
				double ay = reader.number() + oy;
				if (reader.failed) {
					return points;
				}
				double t10195_d = ax;
				double t10196_d = ay;
				x = t10195_d;
				y = t10196_d;
			} else if (t10184_s == 90) {
				double t10197_d = startX;
				double t10198_d = startY;
				x = t10197_d;
				y = t10198_d;
				points.add(ShapePoint.ofDoubleDouble(x, y));
				continue;
			} else {
				return points;
			}
			points.add(ShapePoint.ofDoubleDouble(x, y));
		}
		return points;
	}

	static bool overlap(ShapeBounds a, ShapeBounds b, double clearance) {
		return (((a.minX < ((b.maxX + clearance) - 0.01)) && (b.minX < ((a.maxX + clearance) - 0.01))) && (a.minY < ((b.maxY + clearance) - 0.01))) && (b.minY < ((a.maxY + clearance) - 0.01));
	}

	static (double, double, bool) place(FlowchartEdgeDrawing edge, List<List<ShapePoint>?> path, FlowchartLabelSeparationLabel label, List<ShapeBounds> placed, List<ShapeBounds?> waiting_a, int waiting_o, int waiting_n) {
		double width = label.width;
		double height = label.height;
		double x = label.x;
		double y = label.y;
		if (((!x.isFinite) || (!y.isFinite)) || FlowchartLabelSeparation.freeShapeBoundsListDouble(FlowchartLabelSeparation.box(x, y, width, height), placed, 0.0)) {
			placed.add(FlowchartLabelSeparation.box(x, y, width, height));
			return (x, y, false);
		}
		path[0] = path[0] ?? FlowchartLabelSeparation.pathPoints(chars(edge.pathData), 0, edge.pathData.length);
		List<(ShapePoint, double, double)> samples = FlowchartLabelSeparation.samples(path[0]!, x, y);
		(double, double)? near = FlowchartLabelSeparation.nearest(samples, width, height, x, y, placed, waiting_a, waiting_o, waiting_n);
		(double, double) t10199_t = near ?? FlowchartLabelSeparation.across(samples, width, height, x, y, placed);
		double at_1 = t10199_t.$1;
		double at_2 = t10199_t.$2;
		placed.add(FlowchartLabelSeparation.box(at_1, at_2, width, height));
		return (at_1, at_2, near == null);
	}

	static (double, double)? nearest(List<(ShapePoint, double, double)> samples, double width, double height, double x, double y, List<ShapeBounds> placed, List<ShapeBounds?> waiting_a, int waiting_o, int waiting_n) {
		List<(double, int, double, double)> candidates = <(double, int, double, double)>[];
		void add(double cx, double cy) => candidates.add((math.sqrt(((cx - x) * (cx - x)) + ((cy - y) * (cy - y))), candidates.length, cx, cy));
		double halfWidth = (width / 2.0) + 4.0;
		double halfHeight = (height / 2.0) + 4.0;
		List<(ShapePoint, double, double)> t10200_l = samples;
		int t10201_n = t10200_l.length;
		for (int t10202_i = 0; t10202_i < t10201_n; t10202_i++) {
			(ShapePoint, double, double) t10203_e = t10200_l[t10202_i];
			ShapePoint point = t10203_e.$1;
			double nx = t10203_e.$2;
			double ny = t10203_e.$3;
			{
				double reach = math.min((nx == 0.0) ? double.infinity : ((width / 2.0) / nx.abs()), (ny == 0.0) ? double.infinity : ((height / 2.0) / ny.abs())) + 4.0;
				for (double d = 0.0; d <= reach; d += 2.0) {
					add(point.x + (nx * d), point.y + (ny * d));
					if (d > 0.0) {
						add(point.x - (nx * d), point.y - (ny * d));
					}
				}
				for (double d = (-height) / 2.0; d <= (height / 2.0); d += 2.0) {
					add(point.x - halfWidth, point.y + d);
					add(point.x + halfWidth, point.y + d);
				}
				for (double d = (-width) / 2.0; d <= (width / 2.0); d += 2.0) {
					add(point.x + d, point.y - halfHeight);
					add(point.x + d, point.y + halfHeight);
				}
			}
		}
		candidates.sort(((double, int, double, double) a, (double, int, double, double) b) => (a.$1 != b.$1) ? NumberCompare.compareToDoubleDouble(a.$1, b.$1) : a.$2.compareTo(b.$2));
		(double, double)? free = null;
		List<(double, int, double, double)> t10204_l = candidates;
		int t10205_n = t10204_l.length;
		for (int t10206_i = 0; t10206_i < t10205_n; t10206_i++) {
			(double, int, double, double) t10207_e = t10204_l[t10206_i];
			double candidate_1 = t10207_e.$1;
			int candidate_2 = t10207_e.$2;
			double candidate_3 = t10207_e.$3;
			double candidate_4 = t10207_e.$4;
			{
				ShapeBounds box = FlowchartLabelSeparation.box(candidate_3, candidate_4, width, height);
				if (!FlowchartLabelSeparation.freeShapeBoundsListDouble(box, placed, 2.0)) {
					continue;
				}
				free = free ?? (candidate_3, candidate_4);
				if (FlowchartLabelSeparation.freeShapeBoundsShapeBoundsSpanDouble(box, waiting_a, waiting_o, waiting_n, 2.0)) {
					return (candidate_3, candidate_4);
				}
			}
		}
		return free;
	}

	static (double, double) across(List<(ShapePoint, double, double)> samples, double width, double height, double x, double y, List<ShapeBounds> placed) {
		double nx = 0.0;
		double ny = -1.0;
		double nearest = double.infinity;
		List<(ShapePoint, double, double)> t10208_l = samples;
		int t10209_n = t10208_l.length;
		for (int t10210_i = 0; t10210_i < t10209_n; t10210_i++) {
			(ShapePoint, double, double) t10211_e = t10208_l[t10210_i];
			ShapePoint point = t10211_e.$1;
			double sx = t10211_e.$2;
			double sy = t10211_e.$3;
			{
				double distance = ((point.x - x) * (point.x - x)) + ((point.y - y) * (point.y - y));
				if (distance < nearest) {
					double t10212_d = distance;
					double t10213_d = sx;
					double t10214_d = sy;
					nearest = t10212_d;
					nx = t10213_d;
					ny = t10214_d;
				}
			}
		}
		ShapeBounds all = ShapeBounds.none;
		List<ShapeBounds> t10215_l = placed;
		int t10216_n = t10215_l.length;
		for (int t10217_i = 0; t10217_i < t10216_n; t10217_i++) {
			ShapeBounds box = t10215_l[t10217_i];
			{
				all = all.union(box);
			}
		}
		double limit = (((((math.max(all.width, 0.0) + math.max(all.height, 0.0)) + width) + height) + (x - all.minX).abs()) + (y - all.minY).abs()) + 2.0;
		for (double d = 2.0; d <= limit; d += 2.0) {
			Float64List t10218_a = Float64List.fromList([1.0, -1.0]);
			int t10219_o = 0;
			int t10220_n = 2;
			for (int t10221_i = 0; t10221_i < t10220_n; t10221_i++) {
				double sign = t10218_a[t10219_o + t10221_i];
				{
					double cx = x + ((nx * d) * sign);
					double cy = y + ((ny * d) * sign);
					if (FlowchartLabelSeparation.freeShapeBoundsListDouble(FlowchartLabelSeparation.box(cx, cy, width, height), placed, 2.0)) {
						return (cx, cy);
					}
				}
			}
		}
		return (x, y);
	}

	static List<(ShapePoint, double, double)> samples(List<ShapePoint> path, double x, double y) {
		List<(ShapePoint, double, double)> samples = <(ShapePoint, double, double)>[];
		for (int i = 1; i < path.length; i++) {
			ShapePoint a = path[i - 1];
			ShapePoint b = path[i];
			double length = math.sqrt(((b.x - a.x) * (b.x - a.x)) + ((b.y - a.y) * (b.y - a.y)));
			if (!(length > 0.0)) {
				continue;
			}
			double dx = (b.x - a.x) / length;
			double dy = (b.y - a.y) / length;
			for (double s = 0.0; s < length; s += 2.0) {
				samples.add((ShapePoint.ofDoubleDouble(a.x + (dx * s), a.y + (dy * s)), -dy, dx));
			}
			if (i == (path.length - 1)) {
				samples.add((b, -dy, dx));
			}
		}
		if (samples.length == 0) {
			samples.add((ShapePoint.ofDoubleDouble(x, y), 0.0, -1.0));
		}
		return samples;
	}

	static List<ShapeBounds> nodeBoxes(FlowchartDrawing drawing) {
		List<ShapeBounds> boxes = <ShapeBounds>[];
		List<FlowchartNodeDrawing> t10222_l = drawing.nodes;
		int t10223_n = t10222_l.length;
		for (int t10224_i = 0; t10224_i < t10223_n; t10224_i++) {
			FlowchartNodeDrawing node = t10222_l[t10224_i];
			{
				if (node.isDummy) {
					continue;
				}
				FlowchartDrawing? subgraph = null;
				ShapeBounds bounds = (((subgraph = node.subgraph) != null) ? subgraph!.bounds() : ((node.geometry == null) ? ShapeBounds.none : node.geometry!.bounds)).offset(ShapePoint.ofDoubleDouble(node.x, node.y));
				if (!bounds.isEmpty) {
					boxes.add(bounds);
				}
			}
		}
		return boxes.where((ShapeBounds box) => !boxes.any((ShapeBounds other) => ((!(other == box)) && (FlowchartLabelSeparation.area(other) < FlowchartLabelSeparation.area(box))) && FlowchartLabelSeparation.holds(box, (other.minX + other.maxX) / 2.0, (other.minY + other.maxY) / 2.0))).toList();
	}

	static double area(ShapeBounds box) {
		return box.width * box.height;
	}

	static bool holds(ShapeBounds box, double x, double y) {
		return (((x > box.minX) && (x < box.maxX)) && (y > box.minY)) && (y < box.maxY);
	}

	static ShapeBounds box(double x, double y, double width, double height) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(x - (width / 2.0), y - (height / 2.0), x + (width / 2.0), y + (height / 2.0));
	}

	static bool freeShapeBoundsListDouble(ShapeBounds box, List<ShapeBounds> placed, double clearance) {
		return FlowchartLabelSeparation.freeShapeBoundsShapeBoundsSpanDouble(box, List<ShapeBounds?>.of(placed, growable: false), 0, placed.length, clearance);
	}

	static bool freeShapeBoundsShapeBoundsSpanDouble(ShapeBounds box, List<ShapeBounds?> placed_a, int placed_o, int placed_n, double clearance) {
		List<ShapeBounds?> t10226_a = placed_a;
		int t10227_o = placed_o;
		int t10228_n = placed_n;
		for (int t10229_i = 0; t10229_i < t10228_n; t10229_i++) {
			ShapeBounds other = t10226_a[t10227_o + t10229_i]!;
			{
				if (FlowchartLabelSeparation.overlap(box, other, clearance)) {
					return false;
				}
			}
		}
		return true;
	}
}
