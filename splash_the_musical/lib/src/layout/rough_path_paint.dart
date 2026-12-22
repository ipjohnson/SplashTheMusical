// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class RoughPathPaint {
	late String stroke;
	double strokeWidth = 0.0;
	late String fill;
	String? fillRule = null;
	List<double>? dashArray = null;
	double dashOffset = 0.0;

	RoughPathPaint.ofStringDoubleStringStringIReadOnlyListDouble(String Stroke, double StrokeWidth, String Fill, String? FillRule, List<double>? DashArray, double DashOffset) {
		this.stroke = Stroke;
		this.strokeWidth = StrokeWidth;
		this.fill = Fill;
		this.fillRule = FillRule;
		this.dashArray = DashArray;
		this.dashOffset = DashOffset;
	}

	RoughPathPaint();

	RoughPathPaint._copy(RoughPathPaint other) {
		this.stroke = other.stroke;
		this.strokeWidth = other.strokeWidth;
		this.fill = other.fill;
		this.fillRule = other.fillRule;
		this.dashArray = other.dashArray;
		this.dashOffset = other.dashOffset;
	}

	RoughPathPaint copy() {
		return RoughPathPaint._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RoughPathPaint && this.stroke == other.stroke && (this.strokeWidth == other.strokeWidth || (this.strokeWidth.isNaN && other.strokeWidth.isNaN)) && this.fill == other.fill && this.fillRule == other.fillRule && this.dashArray == other.dashArray && (this.dashOffset == other.dashOffset || (this.dashOffset.isNaN && other.dashOffset.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.stroke, this.strokeWidth, this.fill, this.fillRule, this.dashArray, this.dashOffset);

	bool get hasDashOffset {
		return (this.dashOffset != 0.0) && (!this.dashOffset.isNaN);
	}
}
