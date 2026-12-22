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
		List<(FlowchartEdgeDrawing, double, double)> t11231_l = queue;
		int t11232_n = t11231_l.length;
		for (int t11233_i = 0; t11233_i < t11232_n; t11233_i++) {
			(FlowchartEdgeDrawing, double, double) t11234_e = t11231_l[t11233_i];
			FlowchartEdgeDrawing edge = t11234_e.$1;
			double dx = t11234_e.$2;
			double dy = t11234_e.$3;
			{
				List<FlowchartStepBadgesObstacle> local = <FlowchartStepBadgesObstacle>[];
				List<FlowchartStepBadgesObstacle> t11235_l = obstacles;
				int t11236_n = t11235_l.length;
				for (int t11237_i = 0; t11237_i < t11236_n; t11237_i++) {
					FlowchartStepBadgesObstacle obstacle = t11235_l[t11237_i];
					{
						FlowchartStepBadgesObstacle t11238_new = obstacle.copy();
						t11238_new.x = obstacle.x - dx;
						t11238_new.y = obstacle.y - dy;
						local.add(t11238_new);
					}
				}
				FlowchartLabelBox? label = null;
				if ((((label = edge!.label) != null) && (label!.hasText == true)) && (edge!.linePoints.length > 0)) {
					PathPoint at = FlowchartDagre.calcLabelPosition(edge!.linePoints);
					local.add(FlowchartStepBadgesObstacle.ofDoubleDoubleDoubleDouble(at.x, at.y, label!.width / 2.0, label!.height / 2.0));
				}
				PathPoint? t11241_p;
				if ((t11241_p = FlowchartStepBadges.choose(FlowchartStepBadges.sampler(edge!), local)) == null) {
					continue;
				}
				edge!.badge = FlowchartStepBadge(t11241_p!.x, t11241_p!.y);
				obstacles.add(FlowchartStepBadgesObstacle.ofDoubleDoubleDoubleDouble(t11241_p!.x + dx, t11241_p!.y + dy, 9.0, 9.0));
			}
		}
	}

	static String textColor(String fill, List<String?> candidates) {
		List<String> options = <String>[];
		List<String?> t11242_l = candidates;
		int t11243_n = t11242_l.length;
		for (int t11244_i = 0; t11244_i < t11243_n; t11244_i++) {
			String? candidate = t11242_l[t11244_i];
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
		List<String> t11245_l = options;
		int t11246_n = t11245_l.length;
		for (int t11247_i = 0; t11247_i < t11246_n; t11247_i++) {
			String option = t11245_l[t11247_i];
			{
				double ratio = FlowchartStepBadges.contrastRatio(fill, option);
				if (ratio >= 4.5) {
					return option;
				}
				if (ratio > bestRatio) {
					String t11248_d = option;
					double t11249_d = ratio;
					best = t11248_d;
					bestRatio = t11249_d;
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
		double? t11250_p;
		double? t11251_p = null;
		if (((t11250_p = luminance(first)) == null) || ((t11251_p = luminance(second)) == null)) {
			return 0.0;
		}
		return (math.max(t11250_p!, t11251_p!) + 0.05) / (math.min(t11250_p!, t11251_p!) + 0.05);
	}

	static void collect(FlowchartDrawing drawing, double dx, double dy, List<FlowchartStepBadgesObstacle> obstacles, List<(FlowchartEdgeDrawing, double, double)> queue) {
		List<FlowchartNodeDrawing> t11252_l = drawing.nodes;
		int t11253_n = t11252_l.length;
		for (int t11254_i = 0; t11254_i < t11253_n; t11254_i++) {
			FlowchartNodeDrawing node = t11252_l[t11254_i];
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
		List<FlowchartEdgeDrawing> t11257_l = drawing.edges;
		int t11258_n = t11257_l.length;
		for (int t11259_i = 0; t11259_i < t11258_n; t11259_i++) {
			FlowchartEdgeDrawing edge = t11257_l[t11259_i];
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
				FlowchartEdgeStep? t11262_p;
				if (((t11262_p = edge.step) != null) && (t11262_p!.showNumber == true)) {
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
		List<PathPoint> t11266_l = points;
		int t11267_n = t11266_l.length;
		for (int t11268_i = 0; t11268_i < t11267_n; t11268_i++) {
			PathPoint p = t11266_l[t11268_i];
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
		Float64List t11269_a = FlowchartStepBadges.Fractions;
		int t11270_o = 0;
		int t11271_n = FlowchartStepBadges.Fractions.length;
		for (int t11272_i = 0; t11272_i < t11271_n; t11272_i++) {
			double fraction = t11269_a[t11270_o + t11272_i];
			{
				candidates.add(sample(fraction));
			}
		}
		Float64List t11273_a = FlowchartStepBadges.Fractions;
		int t11274_o = 0;
		int t11275_n = FlowchartStepBadges.Fractions.length;
		for (int t11276_i = 0; t11276_i < t11275_n; t11276_i++) {
			double fraction = t11273_a[t11274_o + t11276_i];
			{
				FlowchartStepBadges.beside(sample, fraction, candidates);
			}
		}
		PathPoint? best = null;
		double bestRoom = double.negativeInfinity;
		List<PathPoint?> t11277_l = candidates;
		int t11278_n = t11277_l.length;
		for (int t11279_i = 0; t11279_i < t11278_n; t11279_i++) {
			PathPoint? candidate = t11277_l[t11279_i];
			{
				if (((candidate == null) || (!candidate!.x.isFinite)) || (!candidate!.y.isFinite)) {
					continue;
				}
				double room = FlowchartStepBadges.room(candidate!, obstacles);
				if (room >= 2.0) {
					return candidate!;
				}
				if (room > bestRoom) {
					PathPoint t11280_d = candidate!;
					double t11281_d = room;
					best = t11280_d;
					bestRoom = t11281_d;
				}
			}
		}
		return best;
	}

	static void beside(PathPoint? Function(double) sample, double fraction, List<PathPoint?> candidates) {
		PathPoint? t11282_p;
		PathPoint? t11283_p = null;
		PathPoint? t11284_p = null;
		if ((((t11282_p = sample(fraction)) == null) || ((t11283_p = sample(math.max(fraction - 0.01, 0.0))) == null)) || ((t11284_p = sample(math.min(fraction + 0.01, 1.0))) == null)) {
			return;
		}
		double length = math.sqrt(((t11284_p!.x - t11283_p!.x) * (t11284_p!.x - t11283_p!.x)) + ((t11284_p!.y - t11283_p!.y) * (t11284_p!.y - t11283_p!.y)));
		if (length == 0.0) {
			return;
		}
		double nx = (-(t11284_p!.y - t11283_p!.y)) / length;
		double ny = (t11284_p!.x - t11283_p!.x) / length;
		candidates.add(PathPoint.ofDoubleDouble(t11282_p!.x + (nx * 14.0), t11282_p!.y + (ny * 14.0)));
		candidates.add(PathPoint.ofDoubleDouble(t11282_p!.x - (nx * 14.0), t11282_p!.y - (ny * 14.0)));
	}

	static double room(PathPoint point, List<FlowchartStepBadgesObstacle> obstacles) {
		double room = double.infinity;
		List<FlowchartStepBadgesObstacle> t11285_l = obstacles;
		int t11286_n = t11285_l.length;
		for (int t11287_i = 0; t11287_i < t11286_n; t11287_i++) {
			FlowchartStepBadgesObstacle obstacle = t11285_l[t11287_i];
			{
				double dx = math.max((point.x - obstacle.x).abs() - obstacle.halfWidth, 0.0);
				double dy = math.max((point.y - obstacle.y).abs() - obstacle.halfHeight, 0.0);
				room = math.min(room, math.sqrt((dx * dx) + (dy * dy)) - 9.0);
			}
		}
		return room;
	}
}
