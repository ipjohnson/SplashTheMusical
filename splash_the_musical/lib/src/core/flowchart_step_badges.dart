// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartStepBadges {
	static const double Radius = 9.0;
	static const double FontSize = 11.0;
	static final Float64List Fractions = Float64List.fromList([0.25, 0.35, 0.15, 0.65, 0.75, 0.5, 0.85, 0.1, 0.9]);
	static const double Gap = 2.0;
	static const double ArrowheadLength = 12.0;
	static const double ArrowheadHalfWidth = 6.0;
	static const double Offset = 14.0;
	static const double TangentStep = 0.01;
	static const double MinTextContrast = 4.5;

	static void place(FlowchartDrawing root) {
		List<FlowchartStepBadgesObstacle> obstacles = <FlowchartStepBadgesObstacle>[];
		List<(FlowchartEdgeDrawing, double, double)> queue = <(FlowchartEdgeDrawing, double, double)>[];
		FlowchartStepBadges.collect(root, 0.0, 0.0, obstacles, queue);
		if (queue.length == 0) {
			return;
		}
		List<(FlowchartEdgeDrawing, double, double)> t11104_l = queue;
		int t11105_n = t11104_l.length;
		for (int t11106_i = 0; t11106_i < t11105_n; t11106_i++) {
			(FlowchartEdgeDrawing, double, double) t11107_e = t11104_l[t11106_i];
			FlowchartEdgeDrawing edge = t11107_e.$1;
			double dx = t11107_e.$2;
			double dy = t11107_e.$3;
			{
				List<FlowchartStepBadgesObstacle> local = <FlowchartStepBadgesObstacle>[];
				List<FlowchartStepBadgesObstacle> t11108_l = obstacles;
				int t11109_n = t11108_l.length;
				for (int t11110_i = 0; t11110_i < t11109_n; t11110_i++) {
					FlowchartStepBadgesObstacle obstacle = t11108_l[t11110_i];
					{
						FlowchartStepBadgesObstacle t11111_new = obstacle.copy();
						t11111_new.x = obstacle.x - dx;
						t11111_new.y = obstacle.y - dy;
						local.add(t11111_new);
					}
				}
				FlowchartLabelBox? label = null;
				if ((((label = edge!.label) != null) && (label!.hasText == true)) && (edge!.linePoints.length > 0)) {
					PathPoint at = FlowchartDagre.calcLabelPosition(edge!.linePoints);
					local.add(FlowchartStepBadgesObstacle.ofDoubleDoubleDoubleDouble(at.x, at.y, label!.width / 2.0, label!.height / 2.0));
				}
				PathPoint? t11114_p;
				if ((t11114_p = FlowchartStepBadges.choose(FlowchartStepBadges.sampler(edge!), local)) == null) {
					continue;
				}
				edge!.badge = FlowchartStepBadge(t11114_p!.x, t11114_p!.y);
				obstacles.add(FlowchartStepBadgesObstacle.ofDoubleDoubleDoubleDouble(t11114_p!.x + dx, t11114_p!.y + dy, 9.0, 9.0));
			}
		}
	}

	static String textColor(String fill, List<String?> candidates) {
		List<String> options = <String>[];
		List<String?> t11115_l = candidates;
		int t11116_n = t11115_l.length;
		for (int t11117_i = 0; t11117_i < t11116_n; t11117_i++) {
			String? candidate = t11115_l[t11117_i];
			{
				if (!((candidate ?? "").isEmpty)) {
					options.add(candidate!);
				}
			}
		}
		options.add("#ffffff");
		options.add("#000000");
		String best = options[0];
		double bestRatio = FlowchartStepBadges.contrastRatio(fill, best);
		List<String> t11118_l = options;
		int t11119_n = t11118_l.length;
		for (int t11120_i = 0; t11120_i < t11119_n; t11120_i++) {
			String option = t11118_l[t11120_i];
			{
				double ratio = FlowchartStepBadges.contrastRatio(fill, option);
				if (ratio >= 4.5) {
					return option;
				}
				if (ratio > bestRatio) {
					String t11121_d = option;
					double t11122_d = ratio;
					best = t11121_d;
					bestRatio = t11122_d;
				}
			}
		}
		return best;
	}

	static double contrastRatio(String first, String second) {
		double linear(double value) {
			double srgb = value / 255.0;
			return (srgb <= 0.03928) ? (srgb / 12.92) : JsMath.pow((srgb + 0.055) / 1.055, 2.4);
		}
		double? luminance(String color) {
			Float64List r = Float64List(1);
			Float64List g = Float64List(1);
			Float64List b = Float64List(1);
			if (!Khroma.tryRgba(color, r, g, b, Float64List(1))) {
				return null;
			}
			return ((0.2126 * linear(r[0])) + (0.7152 * linear(g[0]))) + (0.0722 * linear(b[0]));
		}
		double? t11123_p;
		double? t11124_p = null;
		if (((t11123_p = luminance(first)) == null) || ((t11124_p = luminance(second)) == null)) {
			return 0.0;
		}
		return (math.max(t11123_p!, t11124_p!) + 0.05) / (math.min(t11123_p!, t11124_p!) + 0.05);
	}

	static void collect(FlowchartDrawing drawing, double dx, double dy, List<FlowchartStepBadgesObstacle> obstacles, List<(FlowchartEdgeDrawing, double, double)> queue) {
		List<FlowchartNodeDrawing> t11125_l = drawing.nodes;
		int t11126_n = t11125_l.length;
		for (int t11127_i = 0; t11127_i < t11126_n; t11127_i++) {
			FlowchartNodeDrawing node = t11125_l[t11127_i];
			{
				FlowchartDrawing? subgraph = null;
				if ((subgraph = node.subgraph) != null) {
					FlowchartStepBadges.collect(subgraph!, dx + node.x, dy + node.y, obstacles, queue);
				} else {
					ShapeGeometry? geometry = null;
					if (((!node.isDummy) && ((geometry = node.geometry) != null)) && (!geometry!.bounds.isEmpty)) {
						ShapeBounds bounds = geometry!.bounds;
						obstacles.add(FlowchartStepBadgesObstacle.ofDoubleDoubleDoubleDouble(((dx + node.x) + bounds.minX) + (bounds.width / 2.0), ((dy + node.y) + bounds.minY) + (bounds.height / 2.0), bounds.width / 2.0, bounds.height / 2.0));
					}
				}
			}
		}
		List<FlowchartEdgeDrawing> t11130_l = drawing.edges;
		int t11131_n = t11130_l.length;
		for (int t11132_i = 0; t11132_i < t11131_n; t11132_i++) {
			FlowchartEdgeDrawing edge = t11130_l[t11132_i];
			{
				FlowchartLabelBox? label = null;
				if (((label = edge.label) != null) && (label!.hasText == true)) {
					obstacles.add(FlowchartStepBadgesObstacle.ofDoubleDoubleDoubleDouble(dx + edge.labelX, dy + edge.labelY, label!.width / 2.0, label!.height / 2.0));
				}
				List<PathPoint> points = edge.dataPoints;
				if (points.length > 0) {
					int last = points.length - 1;
					if (edge.markerStart != null) {
						obstacles.add(FlowchartStepBadges.arrowhead(points[0], points[math.min(1, last)], dx, dy));
					}
					if (edge.markerEnd != null) {
						obstacles.add(FlowchartStepBadges.arrowhead(points[last], points[math.max(last - 1, 0)], dx, dy));
					}
				}
				FlowchartEdgeStep? t11135_p;
				if (((t11135_p = edge.step) != null) && (t11135_p!.showNumber == true)) {
					queue.add((edge, dx, dy));
				}
			}
		}
	}

	static FlowchartStepBadgesObstacle arrowhead(PathPoint tip, PathPoint from, double dx, double dy) {
		double tx = tip.x + dx;
		double ty = tip.y + dy;
		double fx = from.x + dx;
		double fy = from.y + dy;
		double length = math.sqrt(((tx - fx) * (tx - fx)) + ((ty - fy) * (ty - fy)));
		if (length == 0.0) {
			return FlowchartStepBadgesObstacle.ofDoubleDoubleDoubleDouble(tx, ty, 12.0, 12.0);
		}
		double ax = (tx - fx) / length;
		double ay = (ty - fy) / length;
		double Half = 6.0;
		return FlowchartStepBadgesObstacle.ofDoubleDoubleDoubleDouble(tx - (ax * 6.0), ty - (ay * 6.0), (ax.abs() * 6.0) + (ay.abs() * 6.0), (ay.abs() * 6.0) + (ax.abs() * 6.0));
	}

	static PathPoint? Function(double) sampler(FlowchartEdgeDrawing edge) {
		PathSampler? path = null;
		if (((path = PathSampler.read(edge.pathData)) != null) && (path!.totalLength > 0.0)) {
			double length = path!.totalLength;
			return (double fraction) => path!.pointAtLength(length * fraction);
		}
		List<PathPoint> points = edge.linePoints;
		return (double fraction) => FlowchartStepBadges.pointAlongPolyline(points, fraction);
	}

	static PathPoint? pointAlongPolyline(List<PathPoint> points, double fraction) {
		List<PathPoint> valid = <PathPoint>[];
		List<PathPoint> t11139_l = points;
		int t11140_n = t11139_l.length;
		for (int t11141_i = 0; t11141_i < t11140_n; t11141_i++) {
			PathPoint p = t11139_l[t11141_i];
			{
				if (p.x.isFinite && p.y.isFinite) {
					valid.add(p);
				}
			}
		}
		if (valid.length == 0) {
			return null;
		}
		Float64List lengths = Float64List(valid.length - 1);
		double total = 0.0;
		for (int i = 1; i < valid.length; i++) {
			lengths[i - 1] = math.sqrt(((valid[i].x - valid[i - 1].x) * (valid[i].x - valid[i - 1].x)) + ((valid[i].y - valid[i - 1].y) * (valid[i].y - valid[i - 1].y)));
			total += lengths[i - 1];
		}
		double remaining = total * fraction;
		for (int i = 0; i < lengths.length; i++) {
			if ((remaining <= lengths[i]) && (lengths[i] > 0.0)) {
				double ratio = remaining / lengths[i];
				PathPoint from = valid[i];
				PathPoint to = valid[i + 1];
				return PathPoint.ofDoubleDouble(from.x + ((to.x - from.x) * ratio), from.y + ((to.y - from.y) * ratio));
			}
			remaining -= lengths[i];
		}
		return valid[valid.length - 1];
	}

	static PathPoint? choose(PathPoint? Function(double) sample, List<FlowchartStepBadgesObstacle> obstacles) {
		List<PathPoint?> candidates = <PathPoint?>[];
		Float64List t11142_a = FlowchartStepBadges.Fractions;
		int t11143_o = 0;
		int t11144_n = FlowchartStepBadges.Fractions.length;
		for (int t11145_i = 0; t11145_i < t11144_n; t11145_i++) {
			double fraction = t11142_a[t11143_o + t11145_i];
			{
				candidates.add(sample(fraction));
			}
		}
		Float64List t11146_a = FlowchartStepBadges.Fractions;
		int t11147_o = 0;
		int t11148_n = FlowchartStepBadges.Fractions.length;
		for (int t11149_i = 0; t11149_i < t11148_n; t11149_i++) {
			double fraction = t11146_a[t11147_o + t11149_i];
			{
				FlowchartStepBadges.beside(sample, fraction, candidates);
			}
		}
		PathPoint? best = null;
		double bestRoom = double.negativeInfinity;
		List<PathPoint?> t11150_l = candidates;
		int t11151_n = t11150_l.length;
		for (int t11152_i = 0; t11152_i < t11151_n; t11152_i++) {
			PathPoint? candidate = t11150_l[t11152_i];
			{
				if (((candidate == null) || (!candidate!.x.isFinite)) || (!candidate!.y.isFinite)) {
					continue;
				}
				double room = FlowchartStepBadges.room(candidate!, obstacles);
				if (room >= 2.0) {
					return candidate!;
				}
				if (room > bestRoom) {
					PathPoint t11153_d = candidate!;
					double t11154_d = room;
					best = t11153_d;
					bestRoom = t11154_d;
				}
			}
		}
		return best;
	}

	static void beside(PathPoint? Function(double) sample, double fraction, List<PathPoint?> candidates) {
		PathPoint? t11155_p;
		PathPoint? t11156_p = null;
		PathPoint? t11157_p = null;
		if ((((t11155_p = sample(fraction)) == null) || ((t11156_p = sample(math.max(fraction - 0.01, 0.0))) == null)) || ((t11157_p = sample(math.min(fraction + 0.01, 1.0))) == null)) {
			return;
		}
		double length = math.sqrt(((t11157_p!.x - t11156_p!.x) * (t11157_p!.x - t11156_p!.x)) + ((t11157_p!.y - t11156_p!.y) * (t11157_p!.y - t11156_p!.y)));
		if (length == 0.0) {
			return;
		}
		double nx = (-(t11157_p!.y - t11156_p!.y)) / length;
		double ny = (t11157_p!.x - t11156_p!.x) / length;
		candidates.add(PathPoint.ofDoubleDouble(t11155_p!.x + (nx * 14.0), t11155_p!.y + (ny * 14.0)));
		candidates.add(PathPoint.ofDoubleDouble(t11155_p!.x - (nx * 14.0), t11155_p!.y - (ny * 14.0)));
	}

	static double room(PathPoint point, List<FlowchartStepBadgesObstacle> obstacles) {
		double room = double.infinity;
		List<FlowchartStepBadgesObstacle> t11158_l = obstacles;
		int t11159_n = t11158_l.length;
		for (int t11160_i = 0; t11160_i < t11159_n; t11160_i++) {
			FlowchartStepBadgesObstacle obstacle = t11158_l[t11160_i];
			{
				double dx = math.max((point.x - obstacle.x).abs() - obstacle.halfWidth, 0.0);
				double dy = math.max((point.y - obstacle.y).abs() - obstacle.halfHeight, 0.0);
				room = math.min(room, math.sqrt((dx * dx) + (dy * dy)) - 9.0);
			}
		}
		return room;
	}
}
