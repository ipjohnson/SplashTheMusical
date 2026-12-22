// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RadarLayout extends DiagramLayout {
	ShapePoint center = ShapePoint();
	int graticule = 0;
	Float64List rings = Float64List.fromList([]);
	List<ShapePoint?> ringDirections = <ShapePoint?>[];
	List<RadarAxisDrawing?> axes = <RadarAxisDrawing?>[];
	List<RadarCurveDrawing?> curves = <RadarCurveDrawing?>[];
	List<RadarLegendDrawing?> legend = <RadarLegendDrawing?>[];
	String title = "";
	double titleY = 0.0;
	double curveTension = 0.0;

	RadarLayout(double width, double? height, SvgViewBox viewBox) : super(width, height) {
		this.viewBox = viewBox;
	}
}
