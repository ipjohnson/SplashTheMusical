// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantLayout extends DiagramLayout {
	late final List<QuadrantArea> quadrants;
	late final List<QuadrantLine> borderLines;
	late final List<QuadrantText> axisLabels;
	late final List<QuadrantDot> points;
	QuadrantText? title = null;

	QuadrantLayout(double width, double height, bool useMaxWidth, List<QuadrantArea> quadrants, List<QuadrantLine> borderLines, List<QuadrantText> axisLabels, List<QuadrantDot> points, QuadrantText? title) : super(width, useMaxWidth ? null : height) {
		this.viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, width, height);
		this.quadrants = quadrants;
		this.borderLines = borderLines;
		this.axisLabels = axisLabels;
		this.points = points;
		this.title = title;
	}
}
