// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PieLayout extends DiagramLayout {
	String? pieTransform = null;
	(double, double) pieOffset = (0.0, 0.0);
	double outerCircleRadius = 0.0;
	List<PieSliceDrawing> slices = <PieSliceDrawing>[];
	List<PieLegendDrawing> legend = <PieLegendDrawing>[];
	(double, double) legendNudge = (-1.0, 0.0);
	String title = "";
	PieBox? titleBox = null;

	PieLayout(double width, double? height, SvgViewBox viewBox) : super(width, height) {
		this.viewBox = viewBox;
	}
}
