// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ShapeIntersectCylinderIntersect extends ShapeIntersect {
	double rx = 0.0;
	double ry = 0.0;

	ShapeIntersectCylinderIntersect(double rx, double ry) {
		this.rx = rx;
		this.ry = ry;
	}

	@override
	ShapePoint find(ShapePoint center, double width, double height, ShapePoint point) {
		ShapePoint pos = ShapeIntersect.rectPoint(center, width, height, point);
		double x = pos.x - center.x;
		if ((this.rx != 0.0) && ((x.abs() < (width / 2.0)) || ((x.abs() == (width / 2.0)) && ((pos.y - center.y).abs() > ((height / 2.0) - this.ry))))) {
			double y = (this.ry * this.ry) * (1.0 - ((x * x) / (this.rx * this.rx)));
			if (y > 0.0) {
				y = math.sqrt(y);
			}
			y = this.ry - y;
			if ((point.y - center.y) > 0.0) {
				y = -y;
			}
			ShapePoint t21264_new = pos.copy();
			t21264_new.y = pos.y + y;
			pos = t21264_new;
		}
		return pos;
	}
}
