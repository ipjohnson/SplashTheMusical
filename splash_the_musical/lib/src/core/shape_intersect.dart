// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract base class ShapeIntersect {

	ShapePoint find(ShapePoint center, double width, double height, ShapePoint point);

	static ShapeIntersect get rect {
		return ShapeIntersectRectIntersect.instance;
	}

	static ShapeIntersect polygon(List<ShapePoint> points) {
		return ShapeIntersectPolygonIntersect(points);
	}

	static ShapeIntersect circle(double radius) {
		return ShapeIntersectEllipseIntersect(radius, radius);
	}

	static ShapeIntersect ellipse(double rx, double ry) {
		return ShapeIntersectEllipseIntersect(rx, ry);
	}

	static ShapeIntersect get circleOfWidth {
		return ShapeIntersectCircleOfWidthIntersect.instance;
	}

	static ShapeIntersect cylinder(double rx, double ry) {
		return ShapeIntersectCylinderIntersect(rx, ry);
	}

	static ShapeIntersect tiltedCylinder(double rx, double ry) {
		return ShapeIntersectTiltedCylinderIntersect(rx, ry);
	}

	static ShapePoint rectPoint(ShapePoint center, double width, double height, ShapePoint point) {
		double dx = point.x - center.x;
		double dy = point.y - center.y;
		double w = width / 2.0;
		double h = height / 2.0;
		double sx;
		double sy;
		if ((dy.abs() * w) > (dx.abs() * h)) {
			if (dy < 0.0) {
				h = -h;
			}
			sx = (dy == 0.0) ? 0.0 : ((h * dx) / dy);
			sy = h;
		} else {
			if (dx < 0.0) {
				w = -w;
			}
			sx = w;
			sy = (dx == 0.0) ? 0.0 : ((w * dy) / dx);
		}
		return ShapePoint.ofDoubleDouble(center.x + sx, center.y + sy);
	}

	static ShapePoint ellipsePoint(ShapePoint center, double rx, double ry, ShapePoint point) {
		double px = center.x - point.x;
		double py = center.y - point.y;
		double det = math.sqrt((((rx * rx) * py) * py) + (((ry * ry) * px) * px));
		double dx = (((rx * ry) * px) / det).abs();
		if (point.x < center.x) {
			dx = -dx;
		}
		double dy = (((rx * ry) * py) / det).abs();
		if (point.y < center.y) {
			dy = -dy;
		}
		return ShapePoint.ofDoubleDouble(center.x + dx, center.y + dy);
	}
}
