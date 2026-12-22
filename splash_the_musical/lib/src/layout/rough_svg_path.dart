// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class RoughSvgPath {
	late String d;
	late String stroke;
	late String strokeWidth;
	late String fill;
	String? fillRule = null;
	String? strokeDashArray = null;
	String? strokeDashOffset = null;

	RoughSvgPath(String D, String Stroke, String StrokeWidth, String Fill, String? FillRule, String? StrokeDashArray, String? StrokeDashOffset) {
		this.d = D;
		this.stroke = Stroke;
		this.strokeWidth = StrokeWidth;
		this.fill = Fill;
		this.fillRule = FillRule;
		this.strokeDashArray = StrokeDashArray;
		this.strokeDashOffset = StrokeDashOffset;
	}

	RoughSvgPath._copy(RoughSvgPath other) {
		this.d = other.d;
		this.stroke = other.stroke;
		this.strokeWidth = other.strokeWidth;
		this.fill = other.fill;
		this.fillRule = other.fillRule;
		this.strokeDashArray = other.strokeDashArray;
		this.strokeDashOffset = other.strokeDashOffset;
	}

	RoughSvgPath copy() {
		return RoughSvgPath._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RoughSvgPath && this.d == other.d && this.stroke == other.stroke && this.strokeWidth == other.strokeWidth && this.fill == other.fill && this.fillRule == other.fillRule && this.strokeDashArray == other.strokeDashArray && this.strokeDashOffset == other.strokeDashOffset;
	}

	@override
	int get hashCode => Object.hash(this.d, this.stroke, this.strokeWidth, this.fill, this.fillRule, this.strokeDashArray, this.strokeDashOffset);
}
