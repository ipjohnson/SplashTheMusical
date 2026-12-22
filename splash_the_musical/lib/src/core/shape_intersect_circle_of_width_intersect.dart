// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ShapeIntersectCircleOfWidthIntersect extends ShapeIntersect {
	static final ShapeIntersectCircleOfWidthIntersect instance = ShapeIntersectCircleOfWidthIntersect();

	@override
	ShapePoint find(ShapePoint center, double width, double height, ShapePoint point) {
		return ShapeIntersect.ellipsePoint(center, width / 2.0, width / 2.0, point);
	}
}
