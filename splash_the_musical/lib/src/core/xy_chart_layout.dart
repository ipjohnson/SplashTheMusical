// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartLayout extends DiagramLayout {
	double chartWidth = 0.0;
	double chartHeight = 0.0;
	String? background = null;
	late final List<XyChartShape> shapes;
	Map<String, BarGeometry> bars = <String, BarGeometry>{};

	XyChartLayout(double width, double height, String? background, List<XyChartShape> shapes) : super(width, null) {
		this.viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, width, height);
		this.chartWidth = width;
		this.chartHeight = height;
		this.background = background;
		this.shapes = shapes;
	}
}
