// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyLayout extends DiagramLayout {
	late final WardleyGroup map;
	String? evolutionStroke = null;
	String? linkStroke = null;

	WardleyLayout(double width, double height, bool useMaxWidth, WardleyGroup map, String? evolutionStroke, String? linkStroke) : super(width, useMaxWidth ? null : height) {
		this.viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, width, height);
		this.map = map;
		this.evolutionStroke = evolutionStroke;
		this.linkStroke = linkStroke;
	}
}
