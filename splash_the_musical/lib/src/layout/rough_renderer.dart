// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class RoughRenderer {

	static RoughOpSet line(double x1, double y1, double x2, double y2, RoughOptions o) {
		return RoughRenderer.path(RoughRenderer.doubleLineDoubleDoubleDoubleDoubleRoughOptions(x1, y1, x2, y2, o));
	}

	static RoughOpSet linearPath(List<RoughPoint> points, bool close, RoughOptions o) {
		int len = points.length;
		if (len > 2) {
			List<RoughOp> ops = <RoughOp>[];
			for (int i = 0; i < (len - 1); i++) {
				RoughRenderer.doubleLineDoubleDoubleDoubleDoubleRoughOptionsBoolList(points[i].x, points[i].y, points[i + 1].x, points[i + 1].y, o, false, ops);
			}
			if (close) {
				RoughRenderer.doubleLineDoubleDoubleDoubleDoubleRoughOptionsBoolList(points[len - 1].x, points[len - 1].y, points[0].x, points[0].y, o, false, ops);
			}
			return RoughRenderer.path(ops);
		}
		return (len == 2) ? RoughRenderer.line(points[0].x, points[0].y, points[1].x, points[1].y, o) : RoughRenderer.path(<RoughOp>[]);
	}

	static RoughOpSet polygon(List<RoughPoint> points, RoughOptions o) {
		return RoughRenderer.linearPath(points, true, o);
	}

	static RoughOpSet rectangle(double x, double y, double width, double height, RoughOptions o) {
		return RoughRenderer.polygon(<RoughPoint>[RoughPoint.ofDoubleDouble(x, y), RoughPoint.ofDoubleDouble(x + width, y), RoughPoint.ofDoubleDouble(x + width, y + height), RoughPoint.ofDoubleDouble(x, y + height)], o);
	}

	static RoughOpSet curve(List<RoughPoint> points, RoughOptions o) {
		return (points.length == 0) ? RoughRenderer.path(<RoughOp>[]) : RoughRenderer.curves(<List<RoughPoint>>[points], o);
	}

	static RoughOpSet curves(List<List<RoughPoint>> pointsList, RoughOptions o) {
		if (pointsList.length == 0) {
			return RoughRenderer.path(<RoughOp>[]);
		}
		List<RoughOp> o1 = RoughRenderer.curveWithOffset(pointsList[0], 1.0 * (1.0 + (o.roughness * 0.2)), o);
		List<RoughOp> o2 = o.disableMultiStroke ? (<RoughOp>[]) : RoughRenderer.curveWithOffset(pointsList[0], 1.5 * (1.0 + (o.roughness * 0.22)), o.alterSeed());
		for (int i = 1; i < pointsList.length; i++) {
			List<RoughPoint> points = pointsList[i];
			if (points.length == 0) {
				continue;
			}
			List<RoughOp> underlay = RoughRenderer.curveWithOffset(points, 1.0 * (1.0 + (o.roughness * 0.2)), o);
			List<RoughOp> overlay = o.disableMultiStroke ? (<RoughOp>[]) : RoughRenderer.curveWithOffset(points, 1.5 * (1.0 + (o.roughness * 0.22)), o.alterSeed());
			List<RoughOp> t1391_l = underlay;
			int t1392_n = t1391_l.length;
			for (int t1393_i = 0; t1393_i < t1392_n; t1393_i++) {
				RoughOp item = t1391_l[t1393_i];
				{
					if (item.kind != 0) {
						o1.add(item);
					}
				}
			}
			List<RoughOp> t1394_l = overlay;
			int t1395_n = t1394_l.length;
			for (int t1396_i = 0; t1396_i < t1395_n; t1396_i++) {
				RoughOp item = t1394_l[t1396_i];
				{
					if (item.kind != 0) {
						o2.add(item);
					}
				}
			}
		}
		listAddRange(o1, o2);
		return RoughRenderer.path(o1);
	}

	static RoughOpSet ellipse(double x, double y, double width, double height, RoughOptions o) {
		return RoughRenderer.ellipseWithParamsDoubleDoubleRoughOptionsRoughEllipseParams(x, y, o, RoughRenderer.generateEllipseParams(width, height, o));
	}

	static RoughEllipseParams generateEllipseParams(double width, double height, RoughOptions o) {
		double psq = math.sqrt(6.283185307179586 * math.sqrt((JsMath.pow(width / 2.0, 2.0) + JsMath.pow(height / 2.0, 2.0)) / 2.0));
		double stepCount = math.max(o.curveStepCount, (o.curveStepCount / math.sqrt(200.0)) * psq).ceilToDouble();
		double increment = 6.283185307179586 / stepCount;
		double rx = (width / 2.0).abs();
		double ry = (height / 2.0).abs();
		double curveFitRandomness = 1.0 - o.curveFitting;
		rx += RoughRenderer.offsetOpt(rx * curveFitRandomness, o, 1.0);
		ry += RoughRenderer.offsetOpt(ry * curveFitRandomness, o, 1.0);
		return RoughEllipseParams.ofDoubleDoubleDouble(increment, rx, ry);
	}

	static RoughOpSet ellipseWithParamsDoubleDoubleRoughOptionsRoughEllipseParams(double x, double y, RoughOptions o, RoughEllipseParams ellipseParams) {
		return RoughRenderer.ellipseWithParamsDoubleDoubleRoughOptionsRoughEllipseParamsOutList(x, y, o, ellipseParams, List<List<RoughPoint>?>.filled(1, null));
	}

	static RoughOpSet ellipseWithParamsDoubleDoubleRoughOptionsRoughEllipseParamsOutList(double x, double y, RoughOptions o, RoughEllipseParams ellipseParams, List<List<RoughPoint>?> estimatedPoints) {
		estimatedPoints[0] = <RoughPoint>[];
		List<RoughPoint> ap1 = RoughRenderer.computeEllipsePoints(ellipseParams.increment, x, y, ellipseParams.rx, ellipseParams.ry, 1.0, ellipseParams.increment * RoughRenderer.offset(0.1, RoughRenderer.offset(0.4, 1.0, o, 1.0), o, 1.0), o, estimatedPoints[0]!);
		List<RoughOp> o1 = RoughRenderer.curveOps(ap1, o);
		if ((!o.disableMultiStroke) && (o.roughness != 0.0)) {
			List<RoughPoint> ap2 = RoughRenderer.computeEllipsePoints(ellipseParams.increment, x, y, ellipseParams.rx, ellipseParams.ry, 1.5, 0.0, o, null);
			listAddRange(o1, RoughRenderer.curveOps(ap2, o));
		}
		return RoughRenderer.path(o1);
	}

	static RoughOpSet patternFillPolygons(List<List<RoughPoint>> polygonList, RoughOptions o) {
		List<List<RoughPoint?>?> polygons = List<List<RoughPoint?>?>.filled(polygonList.length, null);
		for (int i = 0; i < polygons.length; i++) {
			polygons[i] = List<RoughPoint?>.of(<RoughPoint?>[...polygonList[i]], growable: false);
		}
		return RoughFiller.fillPolygons(polygons, o);
	}

	static RoughOpSet patternFillArc(double x, double y, double width, double height, double start, double stop, RoughOptions o) {
		double cx = x;
		double cy = y;
		double rx = (width / 2.0).abs();
		double ry = (height / 2.0).abs();
		rx += RoughRenderer.offsetOpt(rx * 0.01, o, 1.0);
		ry += RoughRenderer.offsetOpt(ry * 0.01, o, 1.0);
		double strt = start;
		double stp = stop;
		while (strt < 0.0) {
			strt += 6.283185307179586;
			stp += 6.283185307179586;
		}
		if ((stp - strt) > 6.283185307179586) {
			strt = 0.0;
			stp = 6.283185307179586;
		}
		double increment = (stp - strt) / o.curveStepCount;
		List<RoughPoint> points = <RoughPoint>[];
		for (double angle = strt; angle <= stp; angle += increment) {
			points.add(RoughPoint.ofDoubleDouble(cx + (rx * FillMath.cos(angle, o.nodeMath)), cy + (ry * FillMath.sin(angle, o.nodeMath))));
		}
		points.add(RoughPoint.ofDoubleDouble(cx + (rx * FillMath.cos(stp, o.nodeMath)), cy + (ry * FillMath.sin(stp, o.nodeMath))));
		points.add(RoughPoint.ofDoubleDouble(cx, cy));
		return RoughRenderer.patternFillPolygons(<List<RoughPoint>>[points], o);
	}

	static void doubleLineFillOps(double x1, double y1, double x2, double y2, RoughOptions o, List<RoughOp> ops) {
		RoughRenderer.doubleLineDoubleDoubleDoubleDoubleRoughOptionsBoolList(x1, y1, x2, y2, o, true, ops);
	}

	static RoughOpSet solidFillPolygon(List<List<RoughPoint>> polygonList, RoughOptions o) {
		List<RoughOp> ops = <RoughOp>[];
		List<List<RoughPoint>> t1397_l = polygonList;
		int t1398_n = t1397_l.length;
		for (int t1399_i = 0; t1399_i < t1398_n; t1399_i++) {
			List<RoughPoint> points = t1397_l[t1399_i];
			{
				double offset = o.maxRandomnessOffset;
				if (points.length > 2) {
					ops.add(RoughOp.move(points[0].x + RoughRenderer.offsetOpt(offset, o, 1.0), points[0].y + RoughRenderer.offsetOpt(offset, o, 1.0)));
					for (int i = 1; i < points.length; i++) {
						ops.add(RoughOp.lineTo(points[i].x + RoughRenderer.offsetOpt(offset, o, 1.0), points[i].y + RoughRenderer.offsetOpt(offset, o, 1.0)));
					}
				}
			}
		}
		return RoughOpSet(1, ops);
	}

	static RoughOpSet arc(double x, double y, double width, double height, double start, double stop, bool closed, bool roughClosure, RoughOptions o) {
		double cx = x;
		double cy = y;
		double rx = (width / 2.0).abs();
		double ry = (height / 2.0).abs();
		rx += RoughRenderer.offsetOpt(rx * 0.01, o, 1.0);
		ry += RoughRenderer.offsetOpt(ry * 0.01, o, 1.0);
		double strt = start;
		double stp = stop;
		while (strt < 0.0) {
			strt += 6.283185307179586;
			stp += 6.283185307179586;
		}
		if ((stp - strt) > 6.283185307179586) {
			strt = 0.0;
			stp = 6.283185307179586;
		}
		double ellipseInc = 6.283185307179586 / o.curveStepCount;
		double arcInc = math.min(ellipseInc / 2.0, (stp - strt) / 2.0);
		List<RoughOp> ops = RoughRenderer.arcOps(arcInc, cx, cy, rx, ry, strt, stp, 1.0, o);
		if (!o.disableMultiStroke) {
			listAddRange(ops, RoughRenderer.arcOps(arcInc, cx, cy, rx, ry, strt, stp, 1.5, o));
		}
		if (closed) {
			if (roughClosure) {
				RoughRenderer.doubleLineDoubleDoubleDoubleDoubleRoughOptionsBoolList(cx, cy, cx + (rx * FillMath.cos(strt, o.nodeMath)), cy + (ry * FillMath.sin(strt, o.nodeMath)), o, false, ops);
				RoughRenderer.doubleLineDoubleDoubleDoubleDoubleRoughOptionsBoolList(cx, cy, cx + (rx * FillMath.cos(stp, o.nodeMath)), cy + (ry * FillMath.sin(stp, o.nodeMath)), o, false, ops);
			} else {
				ops.add(RoughOp.lineTo(cx, cy));
				ops.add(RoughOp.lineTo(cx + (rx * FillMath.cos(strt, o.nodeMath)), cy + (ry * FillMath.sin(strt, o.nodeMath))));
			}
		}
		return RoughRenderer.path(ops);
	}

	static RoughOpSet svgPathStringRoughOptions(String path, RoughOptions o) {
		return RoughRenderer.svgPathListRoughOptions(PathData.normalize(PathData.absolutize(PathData.parse(path)), o.nodeMath), o);
	}

	static RoughOpSet svgPathListRoughOptions(List<PathSegment> normalized, RoughOptions o) {
		List<RoughOp> ops = <RoughOp>[];
		RoughPoint first = RoughPoint.ofDoubleDouble(0.0, 0.0);
		RoughPoint current = RoughPoint.ofDoubleDouble(0.0, 0.0);
		List<PathSegment> t1400_l = normalized;
		int t1401_n = t1400_l.length;
		for (int t1402_i = 0; t1402_i < t1401_n; t1402_i++) {
			PathSegment t1403_e = t1400_l[t1402_i];
			int key = t1403_e.key;
			Float64List? data = t1403_e.data;
			{
				if (key == 77) {
					current = RoughPoint.ofDoubleDouble(data![0], data![1]);
					first = current;
				} else if (key == 76) {
					RoughRenderer.doubleLineDoubleDoubleDoubleDoubleRoughOptionsBoolList(current.x, current.y, data![0], data![1], o, false, ops);
					current = RoughPoint.ofDoubleDouble(data![0], data![1]);
				} else if (key == 67) {
					RoughRenderer.bezierTo(data![0], data![1], data![2], data![3], data![4], data![5], current, o, ops);
					current = RoughPoint.ofDoubleDouble(data![4], data![5]);
				} else if (key == 90) {
					RoughRenderer.doubleLineDoubleDoubleDoubleDoubleRoughOptionsBoolList(current.x, current.y, first.x, first.y, o, false, ops);
					current = first;
				}
			}
		}
		return RoughRenderer.path(ops);
	}

	static RoughOpSet path(List<RoughOp> ops) {
		return RoughOpSet(0, ops);
	}

	static double offset(double min, double max, RoughOptions o, double roughnessGain) {
		return (o.roughness * roughnessGain) * ((o.random() * (max - min)) + min);
	}

	static double offsetOpt(double x, RoughOptions o, double roughnessGain) {
		return RoughRenderer.offset(-x, x, o, roughnessGain);
	}

	static List<RoughOp> doubleLineDoubleDoubleDoubleDoubleRoughOptions(double x1, double y1, double x2, double y2, RoughOptions o) {
		List<RoughOp> ops = <RoughOp>[];
		RoughRenderer.doubleLineDoubleDoubleDoubleDoubleRoughOptionsBoolList(x1, y1, x2, y2, o, false, ops);
		return ops;
	}

	static void doubleLineDoubleDoubleDoubleDoubleRoughOptionsBoolList(double x1, double y1, double x2, double y2, RoughOptions o, bool filling, List<RoughOp> ops) {
		RoughRenderer.lineOps(x1, y1, x2, y2, o, true, false, ops);
		if (filling ? o.disableMultiStrokeFill : o.disableMultiStroke) {
			return;
		}
		RoughRenderer.lineOps(x1, y1, x2, y2, o, true, true, ops);
	}

	static void lineOps(double x1, double y1, double x2, double y2, RoughOptions o, bool move, bool overlay, List<RoughOp> ops) {
		double lengthSq = JsMath.pow(x1 - x2, 2.0) + JsMath.pow(y1 - y2, 2.0);
		double length = math.sqrt(lengthSq);
		double roughnessGain = (length < 200.0) ? 1.0 : ((length > 500.0) ? 0.4 : (((-0.0016668) * length) + 1.233334));
		double offset = o.maxRandomnessOffset;
		if (((offset * offset) * 100.0) > lengthSq) {
			offset = length / 10.0;
		}
		double halfOffset = offset / 2.0;
		double divergePoint = 0.2 + (o.random() * 0.2);
		double midDispX = ((o.bowing * o.maxRandomnessOffset) * (y2 - y1)) / 200.0;
		double midDispY = ((o.bowing * o.maxRandomnessOffset) * (x1 - x2)) / 200.0;
		midDispX = RoughRenderer.offsetOpt(midDispX, o, roughnessGain);
		midDispY = RoughRenderer.offsetOpt(midDispY, o, roughnessGain);
		bool preserveVertices = o.preserveVertices;
		double vertexOffset = overlay ? halfOffset : offset;
		if (move) {
			ops.add(RoughOp.move(x1 + (preserveVertices ? 0.0 : RoughRenderer.offsetOpt(vertexOffset, o, roughnessGain)), y1 + (preserveVertices ? 0.0 : RoughRenderer.offsetOpt(vertexOffset, o, roughnessGain))));
		}
		ops.add(RoughOp.bCurveTo(((midDispX + x1) + ((x2 - x1) * divergePoint)) + RoughRenderer.offsetOpt(vertexOffset, o, roughnessGain), ((midDispY + y1) + ((y2 - y1) * divergePoint)) + RoughRenderer.offsetOpt(vertexOffset, o, roughnessGain), ((midDispX + x1) + ((2.0 * (x2 - x1)) * divergePoint)) + RoughRenderer.offsetOpt(vertexOffset, o, roughnessGain), ((midDispY + y1) + ((2.0 * (y2 - y1)) * divergePoint)) + RoughRenderer.offsetOpt(vertexOffset, o, roughnessGain), x2 + (preserveVertices ? 0.0 : RoughRenderer.offsetOpt(vertexOffset, o, roughnessGain)), y2 + (preserveVertices ? 0.0 : RoughRenderer.offsetOpt(vertexOffset, o, roughnessGain))));
	}

	static void bezierTo(double x1, double y1, double x2, double y2, double x, double y, RoughPoint current, RoughOptions o, List<RoughOp> ops) {
		double maxOffset = ((o.maxRandomnessOffset != 0.0) && (!o.maxRandomnessOffset.isNaN)) ? o.maxRandomnessOffset : 1.0;
		Float64List ros_a = Float64List.fromList([maxOffset, maxOffset + 0.3]);
		int ros_o = 0;
		int ros_n = 2;
		int iterations = o.disableMultiStroke ? 1 : 2;
		bool preserveVertices = o.preserveVertices;
		for (int i = 0; i < iterations; i++) {
			ops.add((i == 0) ? RoughOp.move(current.x, current.y) : RoughOp.move(current.x + (preserveVertices ? 0.0 : RoughRenderer.offsetOpt(ros_a[ros_o], o, 1.0)), current.y + (preserveVertices ? 0.0 : RoughRenderer.offsetOpt(ros_a[ros_o], o, 1.0))));
			(double, double) t1404_t = preserveVertices ? (x, y) : (x + RoughRenderer.offsetOpt(ros_a[ros_o + i], o, 1.0), y + RoughRenderer.offsetOpt(ros_a[ros_o + i], o, 1.0));
			double fx = t1404_t.$1;
			double fy = t1404_t.$2;
			ops.add(RoughOp.bCurveTo(x1 + RoughRenderer.offsetOpt(ros_a[ros_o + i], o, 1.0), y1 + RoughRenderer.offsetOpt(ros_a[ros_o + i], o, 1.0), x2 + RoughRenderer.offsetOpt(ros_a[ros_o + i], o, 1.0), y2 + RoughRenderer.offsetOpt(ros_a[ros_o + i], o, 1.0), fx, fy));
		}
	}

	static List<RoughOp> curveWithOffset(List<RoughPoint> points, double offset, RoughOptions o) {
		if (points.length == 0) {
			return <RoughOp>[];
		}
		List<RoughPoint> ps = <RoughPoint>[RoughPoint.ofDoubleDouble(points[0].x + RoughRenderer.offsetOpt(offset, o, 1.0), points[0].y + RoughRenderer.offsetOpt(offset, o, 1.0)), RoughPoint.ofDoubleDouble(points[0].x + RoughRenderer.offsetOpt(offset, o, 1.0), points[0].y + RoughRenderer.offsetOpt(offset, o, 1.0))];
		for (int i = 1; i < points.length; i++) {
			ps.add(RoughPoint.ofDoubleDouble(points[i].x + RoughRenderer.offsetOpt(offset, o, 1.0), points[i].y + RoughRenderer.offsetOpt(offset, o, 1.0)));
			if (i == (points.length - 1)) {
				ps.add(RoughPoint.ofDoubleDouble(points[i].x + RoughRenderer.offsetOpt(offset, o, 1.0), points[i].y + RoughRenderer.offsetOpt(offset, o, 1.0)));
			}
		}
		return RoughRenderer.curveOps(ps, o);
	}

	static List<RoughOp> curveOps(List<RoughPoint> points, RoughOptions o) {
		int len = points.length;
		int t1405_c = math.max(len - 1, 2);
		List<RoughOp> ops = <RoughOp>[];
		if (len > 3) {
			double s = 1.0 - o.curveTightness;
			ops.add(RoughOp.move(points[1].x, points[1].y));
			for (int i = 1; (i + 2) < len; i++) {
				RoughPoint cached = points[i];
				ops.add(RoughOp.bCurveTo(cached.x + (((s * points[i + 1].x) - (s * points[i - 1].x)) / 6.0), cached.y + (((s * points[i + 1].y) - (s * points[i - 1].y)) / 6.0), points[i + 1].x + (((s * points[i].x) - (s * points[i + 2].x)) / 6.0), points[i + 1].y + (((s * points[i].y) - (s * points[i + 2].y)) / 6.0), points[i + 1].x, points[i + 1].y));
			}
		} else if (len == 3) {
			ops.add(RoughOp.move(points[1].x, points[1].y));
			ops.add(RoughOp.bCurveTo(points[1].x, points[1].y, points[2].x, points[2].y, points[2].x, points[2].y));
		} else if (len == 2) {
			RoughRenderer.lineOps(points[0].x, points[0].y, points[1].x, points[1].y, o, true, true, ops);
		}
		return ops;
	}

	static List<RoughPoint> computeEllipsePoints(double increment, double cx, double cy, double rx, double ry, double offset, double overlap, RoughOptions o, List<RoughPoint>? corePoints) {
		List<RoughPoint> allPoints = <RoughPoint>[];
		if (o.roughness == 0.0) {
			increment /= 4.0;
			allPoints.add(RoughPoint.ofDoubleDouble(cx + (rx * FillMath.cos(-increment, o.nodeMath)), cy + (ry * FillMath.sin(-increment, o.nodeMath))));
			for (double angle = 0.0; angle <= 6.283185307179586; angle += increment) {
				RoughPoint p = RoughPoint.ofDoubleDouble(cx + (rx * FillMath.cos(angle, o.nodeMath)), cy + (ry * FillMath.sin(angle, o.nodeMath)));
				if (corePoints != null) {
					corePoints!.add(p);
				}
				allPoints.add(p);
			}
			allPoints.add(RoughPoint.ofDoubleDouble(cx + (rx * FillMath.cos(0.0, o.nodeMath)), cy + (ry * FillMath.sin(0.0, o.nodeMath))));
			allPoints.add(RoughPoint.ofDoubleDouble(cx + (rx * FillMath.cos(increment, o.nodeMath)), cy + (ry * FillMath.sin(increment, o.nodeMath))));
		} else {
			double radOffset = RoughRenderer.offsetOpt(0.5, o, 1.0) - 1.5707963267948966;
			allPoints.add(RoughPoint.ofDoubleDouble((RoughRenderer.offsetOpt(offset, o, 1.0) + cx) + ((0.9 * rx) * FillMath.cos(radOffset - increment, o.nodeMath)), (RoughRenderer.offsetOpt(offset, o, 1.0) + cy) + ((0.9 * ry) * FillMath.sin(radOffset - increment, o.nodeMath))));
			double endAngle = (6.283185307179586 + radOffset) - 0.01;
			for (double angle = radOffset; angle < endAngle; angle += increment) {
				RoughPoint p = RoughPoint.ofDoubleDouble((RoughRenderer.offsetOpt(offset, o, 1.0) + cx) + (rx * FillMath.cos(angle, o.nodeMath)), (RoughRenderer.offsetOpt(offset, o, 1.0) + cy) + (ry * FillMath.sin(angle, o.nodeMath)));
				if (corePoints != null) {
					corePoints!.add(p);
				}
				allPoints.add(p);
			}
			allPoints.add(RoughPoint.ofDoubleDouble((RoughRenderer.offsetOpt(offset, o, 1.0) + cx) + (rx * FillMath.cos((radOffset + 6.283185307179586) + (overlap * 0.5), o.nodeMath)), (RoughRenderer.offsetOpt(offset, o, 1.0) + cy) + (ry * FillMath.sin((radOffset + 6.283185307179586) + (overlap * 0.5), o.nodeMath))));
			allPoints.add(RoughPoint.ofDoubleDouble((RoughRenderer.offsetOpt(offset, o, 1.0) + cx) + ((0.98 * rx) * FillMath.cos(radOffset + overlap, o.nodeMath)), (RoughRenderer.offsetOpt(offset, o, 1.0) + cy) + ((0.98 * ry) * FillMath.sin(radOffset + overlap, o.nodeMath))));
			allPoints.add(RoughPoint.ofDoubleDouble((RoughRenderer.offsetOpt(offset, o, 1.0) + cx) + ((0.9 * rx) * FillMath.cos(radOffset + (overlap * 0.5), o.nodeMath)), (RoughRenderer.offsetOpt(offset, o, 1.0) + cy) + ((0.9 * ry) * FillMath.sin(radOffset + (overlap * 0.5), o.nodeMath))));
		}
		return allPoints;
	}

	static List<RoughOp> arcOps(double increment, double cx, double cy, double rx, double ry, double strt, double stp, double offset, RoughOptions o) {
		double radOffset = strt + RoughRenderer.offsetOpt(0.1, o, 1.0);
		List<RoughPoint> points = <RoughPoint>[RoughPoint.ofDoubleDouble((RoughRenderer.offsetOpt(offset, o, 1.0) + cx) + ((0.9 * rx) * FillMath.cos(radOffset - increment, o.nodeMath)), (RoughRenderer.offsetOpt(offset, o, 1.0) + cy) + ((0.9 * ry) * FillMath.sin(radOffset - increment, o.nodeMath)))];
		for (double angle = radOffset; angle <= stp; angle += increment) {
			points.add(RoughPoint.ofDoubleDouble((RoughRenderer.offsetOpt(offset, o, 1.0) + cx) + (rx * FillMath.cos(angle, o.nodeMath)), (RoughRenderer.offsetOpt(offset, o, 1.0) + cy) + (ry * FillMath.sin(angle, o.nodeMath))));
		}
		points.add(RoughPoint.ofDoubleDouble(cx + (rx * FillMath.cos(stp, o.nodeMath)), cy + (ry * FillMath.sin(stp, o.nodeMath))));
		points.add(RoughPoint.ofDoubleDouble(cx + (rx * FillMath.cos(stp, o.nodeMath)), cy + (ry * FillMath.sin(stp, o.nodeMath))));
		return RoughRenderer.curveOps(points, o);
	}
}
