// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantDot {
	double x = 0.0;
	double y = 0.0;
	double radius = 0.0;
	String? fill = null;
	String? stroke = null;
	late String strokeWidth;
	late QuadrantText text;

	QuadrantDot(double X, double Y, double Radius, String? Fill, String? Stroke, String StrokeWidth, QuadrantText Text) {
		this.x = X;
		this.y = Y;
		this.radius = Radius;
		this.fill = Fill;
		this.stroke = Stroke;
		this.strokeWidth = StrokeWidth;
		this.text = Text;
	}

	QuadrantDot._copy(QuadrantDot other) {
		this.x = other.x;
		this.y = other.y;
		this.radius = other.radius;
		this.fill = other.fill;
		this.stroke = other.stroke;
		this.strokeWidth = other.strokeWidth;
		this.text = other.text;
	}

	QuadrantDot copy() {
		return QuadrantDot._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is QuadrantDot && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.radius == other.radius || (this.radius.isNaN && other.radius.isNaN)) && this.fill == other.fill && this.stroke == other.stroke && this.strokeWidth == other.strokeWidth && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.radius, this.fill, this.stroke, this.strokeWidth, this.text);
}
