// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartBandAxis extends XyChartDrawnAxis {
	late List<String> categories;
	XyChartBandScale? _scale = null;

	XyChartBandAxis(XyChartAxisSettings settings, XyChartAxisTheme theme, List<String> categories, String title, XyChartTextMeasure measure) : super(settings, theme, title, measure) {
		this.categories = categories;
	}

	@override
	List<String> get tickTexts {
		return this.categories;
	}

	@override
	void recalculateScale() {
		(double, double) t17792_t = this.getRange();
		double start = t17792_t.$1;
		double end = t17792_t.$2;
		this._scale = XyChartBandScale(this.categories, start, end);
	}

	@override
	double tickPosition(int index) {
		return this.scaleCategory(this.categories[index]);
	}

	@override
	double scaleCategory(String category) {
		return this._scale!.map(category) ?? this.getRange().$1;
	}

	@override
	double scaleNumber(double? value) {
		return double.nan;
	}
}
