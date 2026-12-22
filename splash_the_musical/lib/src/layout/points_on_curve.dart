// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PointsOnCurve {

	static List<RoughPoint> pointsOnBezierCurves(List<RoughPoint> points, double tolerance) {
		List<RoughPoint> newPoints = <RoughPoint>[];
		int numSegments = (points.length - 1) ~/ 3;
		for (int i = 0; i < numSegments; i++) {
			int offset = i * 3;
			PointsOnCurve.pointsOnBezierCurveWithSplitting(points[offset], points[offset + 1], points[offset + 2], points[offset + 3], tolerance, newPoints, 0);
		}
		return newPoints;
	}

	static List<RoughPoint> simplify(List<RoughPoint> points, double distance) {
		if (distance < 0.0) {
			throw ArgumentError("ArgumentOutOfRangeException: distance");
		}
		return PointsOnCurve.simplifyPoints(points, 0, points.length, distance, <RoughPoint>[]);
	}

	static double distance(RoughPoint p1, RoughPoint p2) {
		return math.sqrt(PointsOnCurve.distanceSq(p1, p2));
	}

	static double distanceSq(RoughPoint p1, RoughPoint p2) {
		return JsMath.pow(p1.x - p2.x, 2.0) + JsMath.pow(p1.y - p2.y, 2.0);
	}

	static double distanceToSegmentSq(RoughPoint p, RoughPoint v, RoughPoint w) {
		double l2 = PointsOnCurve.distanceSq(v, w);
		if (l2 == 0.0) {
			return PointsOnCurve.distanceSq(p, v);
		}
		double t = (((p.x - v.x) * (w.x - v.x)) + ((p.y - v.y) * (w.y - v.y))) / l2;
		t = PointsOnCurve.jsMax(0.0, PointsOnCurve.jsMin(1.0, t));
		return PointsOnCurve.distanceSq(p, PointsOnCurve.lerp(v, w, t));
	}

	static RoughPoint lerp(RoughPoint a, RoughPoint b, double t) {
		return RoughPoint.ofDoubleDouble(a.x + ((b.x - a.x) * t), a.y + ((b.y - a.y) * t));
	}

	static double jsMin(double a, double b) {
		return (a.isNaN || b.isNaN) ? double.nan : math.min(a, b);
	}

	static double jsMax(double a, double b) {
		return (a.isNaN || b.isNaN) ? double.nan : math.max(a, b);
	}

	static double flatness(RoughPoint p1, RoughPoint p2, RoughPoint p3, RoughPoint p4) {
		double ux = ((3.0 * p2.x) - (2.0 * p1.x)) - p4.x;
		ux *= ux;
		double uy = ((3.0 * p2.y) - (2.0 * p1.y)) - p4.y;
		uy *= uy;
		double vx = ((3.0 * p3.x) - (2.0 * p4.x)) - p1.x;
		vx *= vx;
		double vy = ((3.0 * p3.y) - (2.0 * p4.y)) - p1.y;
		vy *= vy;
		if (ux < vx) {
			ux = vx;
		}
		if (uy < vy) {
			uy = vy;
		}
		return ux + uy;
	}

	static void pointsOnBezierCurveWithSplitting(RoughPoint p1, RoughPoint p2, RoughPoint p3, RoughPoint p4, double tolerance, List<RoughPoint> outPoints, int depth) {
		double flatness = PointsOnCurve.flatness(p1, p2, p3, p4);
		if (flatness < tolerance) {
			if ((outPoints.length == 0) || (PointsOnCurve.distance(outPoints[outPoints.length - 1], p1) > 1.0)) {
				outPoints.add(p1);
			}
			outPoints.add(p4);
			return;
		}
		if ((flatness.isNaN || tolerance.isNaN) || (depth >= 1100)) {
			throw ArgumentError("ArgumentException: points-on-curve never ends on a curve that does not get flat.");
		}
		double t = 0.5;
		RoughPoint q1 = PointsOnCurve.lerp(p1, p2, 0.5);
		RoughPoint q2 = PointsOnCurve.lerp(p2, p3, 0.5);
		RoughPoint q3 = PointsOnCurve.lerp(p3, p4, 0.5);
		RoughPoint r1 = PointsOnCurve.lerp(q1, q2, 0.5);
		RoughPoint r2 = PointsOnCurve.lerp(q2, q3, 0.5);
		RoughPoint red = PointsOnCurve.lerp(r1, r2, 0.5);
		PointsOnCurve.pointsOnBezierCurveWithSplitting(p1, q1, r1, red, tolerance, outPoints, depth + 1);
		PointsOnCurve.pointsOnBezierCurveWithSplitting(red, r2, q3, p4, tolerance, outPoints, depth + 1);
	}

	static List<RoughPoint> simplifyPoints(List<RoughPoint> points, int start, int end, double epsilon, List<RoughPoint> outPoints) {
		RoughPoint s = points[start];
		RoughPoint e = points[end - 1];
		double maxDistSq = 0.0;
		int maxNdx = 1;
		for (int i = start + 1; i < (end - 1); ++i) {
			double distSq = PointsOnCurve.distanceToSegmentSq(points[i], s, e);
			if (distSq > maxDistSq) {
				maxDistSq = distSq;
				maxNdx = i;
			}
		}
		if (math.sqrt(maxDistSq) > epsilon) {
			PointsOnCurve.simplifyPoints(points, start, maxNdx + 1, epsilon, outPoints);
			PointsOnCurve.simplifyPoints(points, maxNdx, end, epsilon, outPoints);
		} else {
			if (outPoints.length == 0) {
				outPoints.add(s);
			}
			outPoints.add(e);
		}
		return outPoints;
	}
}
