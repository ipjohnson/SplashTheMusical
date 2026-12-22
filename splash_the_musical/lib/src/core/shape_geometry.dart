// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ShapeGeometry {
	double width = 0.0;
	double height = 0.0;
	ShapeBounds bounds = ShapeBounds.none;
	late List<ShapeElement> elements;
	ShapeLabel? label = null;
	ShapePoint labelTranslate = ShapePoint();
	late ShapeIntersect intersect;
	ShapeBounds? picture = null;

	ShapePoint intersectFrom(ShapePoint center, ShapePoint point) {
		return this.intersect.find(center, this.width, this.height, point);
	}
}
