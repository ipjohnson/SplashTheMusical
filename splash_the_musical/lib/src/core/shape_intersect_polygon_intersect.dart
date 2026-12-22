// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ShapeIntersectPolygonIntersect extends ShapeIntersect {
	late List<ShapePoint> points;

	ShapeIntersectPolygonIntersect(List<ShapePoint> points) {
		this.points = points;
	}

	@override
	ShapePoint find(ShapePoint center, double width, double height, ShapePoint point) {
		double minX = double.infinity;
		double minY = double.infinity;
		List<ShapePoint> t21261_l = this.points;
		int t21262_n = t21261_l.length;
		for (int t21263_i = 0; t21263_i < t21262_n; t21263_i++) {
			ShapePoint entry = t21261_l[t21263_i];
			{
				minX = math.min(minX, entry.x);
				minY = math.min(minY, entry.y);
			}
		}
		double left = (center.x - (width / 2.0)) - minX;
		double top = (center.y - (height / 2.0)) - minY;
		ShapePoint? nearest = null;
		double nearestDistance = double.infinity;
		for (int i = 0; i < this.points.length; i++) {
			ShapePoint p1 = this.points[i];
			ShapePoint p2 = this.points[(i < (this.points.length - 1)) ? (i + 1) : 0];
			ShapePoint? found = ShapeIntersectPolygonIntersect.line(center, point, ShapePoint.ofDoubleDouble(left + p1.x, top + p1.y), ShapePoint.ofDoubleDouble(left + p2.x, top + p2.y));
			if (found != null) {
				double distance = math.sqrt(((found!.x - point.x) * (found!.x - point.x)) + ((found!.y - point.y) * (found!.y - point.y)));
				if (distance < nearestDistance) {
					nearest = found!;
					nearestDistance = distance;
				}
			}
		}
		return nearest ?? center;
	}

	static ShapePoint? line(ShapePoint p1, ShapePoint p2, ShapePoint q1, ShapePoint q2) {
		double a1 = p2.y - p1.y;
		double b1 = p1.x - p2.x;
		double c1 = (p2.x * p1.y) - (p1.x * p2.y);
		double r3 = ((a1 * q1.x) + (b1 * q1.y)) + c1;
		double r4 = ((a1 * q2.x) + (b1 * q2.y)) + c1;
		double epsilon = 1E-06;
		if (((r3 != 0.0) && (r4 != 0.0)) && ((r3 * r4) > 0.0)) {
			return null;
		}
		double a2 = q2.y - q1.y;
		double b2 = q1.x - q2.x;
		double c2 = (q2.x * q1.y) - (q1.x * q2.y);
		double r1 = ((a2 * p1.x) + (b2 * p1.y)) + c2;
		double r2 = ((a2 * p2.x) + (b2 * p2.y)) + c2;
		if (((r1.abs() < 1E-06) && (r2.abs() < 1E-06)) && ((r1 * r2) > 0.0)) {
			return null;
		}
		double denominator = (a1 * b2) - (a2 * b1);
		if (denominator == 0.0) {
			return null;
		}
		return ShapePoint.ofDoubleDouble(((b1 * c2) - (b2 * c1)) / denominator, ((a2 * c1) - (a1 * c2)) / denominator);
	}
}
