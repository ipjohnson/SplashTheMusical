// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttLayout extends DiagramLayout {
	late final GanttDrawing drawing;
	GanttTimeAxis? time = null;
	List<String> sections = <String>[];
	late List<CssRule> _elementRules;

	GanttLayout(double width, double? height, SvgViewBox viewBox, GanttDrawing drawing, List<CssRule> elementRules) : super(width, height) {
		this.viewBox = viewBox;
		this.drawing = drawing;
		this._elementRules = elementRules;
	}

	@override
	List<CssRule> get elementRules {
		return this._elementRules;
	}
}
