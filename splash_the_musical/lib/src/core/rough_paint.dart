// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RoughPaint {
	String? fill = null;
	String? stroke = null;
	late String strokeWidth;
	late String dash;
	bool filled = true;

	RoughPaint(String? Fill, String? Stroke, String StrokeWidth, String Dash) {
		this.fill = Fill;
		this.stroke = Stroke;
		this.strokeWidth = StrokeWidth;
		this.dash = Dash;
	}

	RoughPaint._copy(RoughPaint other) {
		this.fill = other.fill;
		this.stroke = other.stroke;
		this.strokeWidth = other.strokeWidth;
		this.dash = other.dash;
		this.filled = other.filled;
	}

	RoughPaint copy() {
		return RoughPaint._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RoughPaint && this.fill == other.fill && this.stroke == other.stroke && this.strokeWidth == other.strokeWidth && this.dash == other.dash && this.filled == other.filled;
	}

	@override
	int get hashCode => Object.hash(this.fill, this.stroke, this.strokeWidth, this.dash, this.filled);
}
