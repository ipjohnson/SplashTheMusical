// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartLayoutStepChart {
	double width = 0.0;
	double height = 0.0;
	double titleFontSize = 0.0;
	double titlePadding = 0.0;
	bool showTitle = false;
	bool showLegend = false;
	double legendFontSize = 0.0;
	double legendPadding = 0.0;
	double plotReservedSpacePercent = 0.0;
	bool horizontal = false;
	late String title;
	final List<XyChartLayoutStepPlot> plots = <XyChartLayoutStepPlot>[];
}
