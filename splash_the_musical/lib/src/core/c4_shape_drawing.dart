// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4ShapeDrawing extends C4Drawing {
	late String alias;
	late String classes;
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	late ShapeGeometry geometry;
	late List<C4LabelSection> sections;
	String? fill = null;
	String? stroke = null;
	late String fontColor;
	String? styleClass = null;

	double get centerX {
		return this.x + (this.width / 2.0);
	}

	double get centerY {
		return this.y + (this.height / 2.0);
	}
}
