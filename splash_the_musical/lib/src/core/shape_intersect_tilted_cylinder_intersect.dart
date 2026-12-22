// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ShapeIntersectTiltedCylinderIntersect extends ShapeIntersect {
	double rx = 0.0;
	double ry = 0.0;

	ShapeIntersectTiltedCylinderIntersect(double rx, double ry) {
		this.rx = rx;
		this.ry = ry;
	}

	@override
	ShapePoint find(ShapePoint center, double width, double height, ShapePoint point) {
		ShapePoint pos = ShapeIntersect.rectPoint(center, width, height, point);
		double y = pos.y - center.y;
		if ((this.ry != 0.0) && ((y.abs() < (height / 2.0)) || ((y.abs() == (height / 2.0)) && ((pos.x - center.x).abs() > ((width / 2.0) - this.rx))))) {
			double x = (this.rx * this.rx) * (1.0 - ((y * y) / (this.ry * this.ry)));
			if (x != 0.0) {
				x = math.sqrt(x.abs());
			}
			x = this.rx - x;
			if ((point.x - center.x) > 0.0) {
				x = -x;
			}
			ShapePoint t21265_new = pos.copy();
			t21265_new.x = pos.x + x;
			pos = t21265_new;
		}
		return pos;
	}
}
