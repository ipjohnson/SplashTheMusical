// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantStyles {
	double? radius = null;
	String? color = null;
	String? strokeColor = null;
	String? strokeWidth = null;

	QuadrantStyles(double? Radius, String? Color, String? StrokeColor, String? StrokeWidth) {
		this.radius = Radius;
		this.color = Color;
		this.strokeColor = StrokeColor;
		this.strokeWidth = StrokeWidth;
	}

	QuadrantStyles._copy(QuadrantStyles other) {
		this.radius = other.radius;
		this.color = other.color;
		this.strokeColor = other.strokeColor;
		this.strokeWidth = other.strokeWidth;
	}

	QuadrantStyles copy() {
		return QuadrantStyles._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is QuadrantStyles && (this.radius == other.radius || ((this.radius?.isNaN ?? false) && (other.radius?.isNaN ?? false))) && this.color == other.color && this.strokeColor == other.strokeColor && this.strokeWidth == other.strokeWidth;
	}

	@override
	int get hashCode => Object.hash(this.radius, this.color, this.strokeColor, this.strokeWidth);
}
