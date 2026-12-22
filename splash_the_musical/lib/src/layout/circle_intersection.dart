// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class CircleIntersection {

	static double intersectionArea(List<VennCircleState> circles, List<VennArc>? arcs) {
		List<IntersectionPoint> intersectionPoints = CircleIntersection.getIntersectionPoints(circles);
		List<IntersectionPoint> innerPoints = <IntersectionPoint>[];
		List<IntersectionPoint> t2936_l = intersectionPoints;
		int t2937_n = t2936_l.length;
		for (int t2938_i = 0; t2938_i < t2937_n; t2938_i++) {
			IntersectionPoint point = t2936_l[t2938_i];
			{
				if (CircleIntersection.containedInCircles(point.X, point.Y, circles)) {
					innerPoints.add(point);
				}
			}
		}
		double arcArea = 0.0;
		double polygonArea = 0.0;
		if (arcs != null) {
			arcs!.clear();
		}
		if (innerPoints.length > 1) {
			(double, double) t2939_t = CircleIntersection.getCenter(innerPoints);
			double centerX = t2939_t.$1;
			double centerY = t2939_t.$2;
			List<IntersectionPoint> t2940_l = innerPoints;
			int t2941_n = t2940_l.length;
			for (int t2942_i = 0; t2942_i < t2941_n; t2942_i++) {
				IntersectionPoint p = t2940_l[t2942_i];
				{
					p.Angle = JsMath.atan2(p.X - centerX, p.Y - centerY);
				}
			}
			JsSort.sort<IntersectionPoint>(innerPoints, (IntersectionPoint a, IntersectionPoint b) => b.Angle - a.Angle);
			IntersectionPoint p2 = innerPoints[innerPoints.length - 1];
			List<IntersectionPoint> t2943_l = innerPoints;
			int t2944_n = t2943_l.length;
			for (int t2945_i = 0; t2945_i < t2944_n; t2945_i++) {
				IntersectionPoint p1 = t2943_l[t2945_i];
				{
					polygonArea += (p2.X + p1.X) * (p1.Y - p2.Y);
					double midX = (p1.X + p2.X) / 2.0;
					double midY = (p1.Y + p2.Y) / 2.0;
					VennArc? arc = null;
					for (int j = 0; j < 2; ++j) {
						int parent = (j == 0) ? p1.Parent0 : p1.Parent1;
						if (!p2.hasParent(parent)) {
							continue;
						}
						VennCircleState circle = circles[parent];
						double a1 = JsMath.atan2(p1.X - circle.X, p1.Y - circle.Y);
						double a2 = JsMath.atan2(p2.X - circle.X, p2.Y - circle.Y);
						double angleDiff = a2 - a1;
						if (angleDiff < 0.0) {
							angleDiff += 6.283185307179586;
						}
						double a = a2 - (angleDiff / 2.0);
						double width = CircleIntersection.distanceDoubleDoubleDoubleDouble(midX, midY, circle.X + (circle.Radius * JsMath.sin(a)), circle.Y + (circle.Radius * JsMath.cos(a)));
						if (width > (circle.Radius * 2.0)) {
							width = circle.Radius * 2.0;
						}
						if ((arc == null) || (arc!.width > width)) {
							arc = VennArc.ofVennCircleStateDoubleDoubleDoubleDoubleDoubleBoolBool(circle, width, p1.X, p1.Y, p2.X, p2.Y, width > circle.Radius, true);
						}
					}
					VennArc? t2946_p;
					if ((t2946_p = arc) != null) {
						if (arcs != null) {
							arcs!.add(t2946_p!);
						}
						arcArea += CircleIntersection.circleArea(t2946_p!.circle.Radius, t2946_p!.width);
						p2 = p1;
					}
				}
			}
		} else {
			VennCircleState smallest = circles[0];
			for (int i = 1; i < circles.length; ++i) {
				if (circles[i].Radius < smallest.Radius) {
					smallest = circles[i];
				}
			}
			bool disjoint = false;
			for (int i = 0; i < circles.length; ++i) {
				if (CircleIntersection.distanceVennCircleStateVennCircleState(circles[i], smallest) > (smallest.Radius - circles[i].Radius).abs()) {
					disjoint = true;
					break;
				}
			}
			if (disjoint) {
				arcArea = polygonArea = 0.0;
			} else {
				arcArea = (smallest.Radius * smallest.Radius) * 3.141592653589793;
				if (arcs != null) {
					arcs!.add(VennArc.ofVennCircleStateDoubleDoubleDoubleDoubleDoubleBoolBool(smallest, smallest.Radius * 2.0, smallest.X, smallest.Y + smallest.Radius, smallest.X - 1E-10, smallest.Y + smallest.Radius, true, true));
				}
			}
		}
		polygonArea /= 2.0;
		return arcArea + polygonArea;
	}

	static bool containedInCircles(double x, double y, List<VennCircleState> circles) {
		List<VennCircleState> t2947_l = circles;
		int t2948_n = t2947_l.length;
		for (int t2949_i = 0; t2949_i < t2948_n; t2949_i++) {
			VennCircleState circle = t2947_l[t2949_i];
			{
				if (!(CircleIntersection.distanceDoubleDoubleDoubleDouble(x, y, circle.X, circle.Y) < (circle.Radius + 1E-10))) {
					return false;
				}
			}
		}
		return true;
	}

	static List<IntersectionPoint> getIntersectionPoints(List<VennCircleState> circles) {
		List<IntersectionPoint> result = <IntersectionPoint>[];
		for (int i = 0; i < circles.length; ++i) {
			for (int j = i + 1; j < circles.length; ++j) {
				VennCircleState a = circles[i];
				VennCircleState b = circles[j];
				(double, double, double, double)? t2950_p;
				if ((t2950_p = CircleIntersection.circleCircleIntersection(a.X, a.Y, a.Radius, b.X, b.Y, b.Radius)) != null) {
					IntersectionPoint t2951_new = IntersectionPoint(t2950_p!.$1, t2950_p!.$2);
					t2951_new.Parent0 = i;
					t2951_new.Parent1 = j;
					result.add(t2951_new);
					IntersectionPoint t2952_new = IntersectionPoint(t2950_p!.$3, t2950_p!.$4);
					t2952_new.Parent0 = i;
					t2952_new.Parent1 = j;
					result.add(t2952_new);
				}
			}
		}
		return result;
	}

	static double circleArea(double r, double width) {
		return ((r * r) * JsMath.acos(1.0 - (width / r))) - ((r - width) * math.sqrt(width * ((2.0 * r) - width)));
	}

	static double distanceDoubleDoubleDoubleDouble(double x1, double y1, double x2, double y2) {
		return math.sqrt(((x1 - x2) * (x1 - x2)) + ((y1 - y2) * (y1 - y2)));
	}

	static double distanceVennCircleStateVennCircleState(VennCircleState a, VennCircleState b) {
		return CircleIntersection.distanceDoubleDoubleDoubleDouble(a.X, a.Y, b.X, b.Y);
	}

	static double circleOverlap(double r1, double r2, double d) {
		if (d >= (r1 + r2)) {
			return 0.0;
		}
		if (d <= (r1 - r2).abs()) {
			return (3.141592653589793 * math.min(r1, r2)) * math.min(r1, r2);
		}
		double w1 = r1 - ((((d * d) - (r2 * r2)) + (r1 * r1)) / (2.0 * d));
		double w2 = r2 - ((((d * d) - (r1 * r1)) + (r2 * r2)) / (2.0 * d));
		return CircleIntersection.circleArea(r1, w1) + CircleIntersection.circleArea(r2, w2);
	}

	static (double, double, double, double)? circleCircleIntersection(double x1, double y1, double r1, double x2, double y2, double r2) {
		double d = CircleIntersection.distanceDoubleDoubleDoubleDouble(x1, y1, x2, y2);
		if ((d >= (r1 + r2)) || (d <= (r1 - r2).abs())) {
			return null;
		}
		double a = (((r1 * r1) - (r2 * r2)) + (d * d)) / (2.0 * d);
		double h = math.sqrt((r1 * r1) - (a * a));
		double x0 = x1 + ((a * (x2 - x1)) / d);
		double y0 = y1 + ((a * (y2 - y1)) / d);
		double rx = (-(y2 - y1)) * (h / d);
		double ry = (-(x2 - x1)) * (h / d);
		return (x0 + rx, y0 - ry, x0 - rx, y0 + ry);
	}

	static (double, double) getCenter(List<IntersectionPoint> points) {
		double x = 0.0;
		double y = 0.0;
		List<IntersectionPoint> t2953_l = points;
		int t2954_n = t2953_l.length;
		for (int t2955_i = 0; t2955_i < t2954_n; t2955_i++) {
			IntersectionPoint point = t2953_l[t2955_i];
			{
				x += point.X;
				y += point.Y;
			}
		}
		x /= points.length.toDouble();
		y /= points.length.toDouble();
		return (x, y);
	}
}
