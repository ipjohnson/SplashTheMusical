// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartRect {
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	String? fill = null;
	String? stroke = null;
	double strokeWidth = 0.0;

	XyChartRect(double X, double Y, double Width, double Height, String? Fill, String? Stroke, double StrokeWidth) {
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.fill = Fill;
		this.stroke = Stroke;
		this.strokeWidth = StrokeWidth;
	}

	XyChartRect._copy(XyChartRect other) {
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.fill = other.fill;
		this.stroke = other.stroke;
		this.strokeWidth = other.strokeWidth;
	}

	XyChartRect copy() {
		return XyChartRect._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is XyChartRect && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.fill == other.fill && this.stroke == other.stroke && (this.strokeWidth == other.strokeWidth || (this.strokeWidth.isNaN && other.strokeWidth.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.width, this.height, this.fill, this.stroke, this.strokeWidth);
}
