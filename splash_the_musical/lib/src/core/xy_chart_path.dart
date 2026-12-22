// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartPath {
	late String d;
	String? fill = null;
	String? stroke = null;
	double strokeWidth = 0.0;
	late List<PathPoint> points;

	XyChartPath(String D, String? Fill, String? Stroke, double StrokeWidth, List<PathPoint> Points) {
		this.d = D;
		this.fill = Fill;
		this.stroke = Stroke;
		this.strokeWidth = StrokeWidth;
		this.points = Points;
	}

	XyChartPath._copy(XyChartPath other) {
		this.d = other.d;
		this.fill = other.fill;
		this.stroke = other.stroke;
		this.strokeWidth = other.strokeWidth;
		this.points = other.points;
	}

	XyChartPath copy() {
		return XyChartPath._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is XyChartPath && this.d == other.d && this.fill == other.fill && this.stroke == other.stroke && (this.strokeWidth == other.strokeWidth || (this.strokeWidth.isNaN && other.strokeWidth.isNaN)) && this.points == other.points;
	}

	@override
	int get hashCode => Object.hash(this.d, this.fill, this.stroke, this.strokeWidth, this.points);
}
