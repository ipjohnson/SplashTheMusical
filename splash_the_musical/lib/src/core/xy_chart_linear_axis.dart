// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartLinearAxis extends XyChartDrawnAxis {
	double _min = 0.0;
	double _max = 0.0;
	XyChartLinearScale _scale = XyChartLinearScale();
	late List<double> _ticks;
	late List<String?> _tickTexts;

	XyChartLinearAxis(XyChartAxisSettings settings, XyChartAxisTheme theme, double min, double max, String title, XyChartTextMeasure measure) : super(settings, theme, title, measure) {
		this._min = min;
		this._max = max;
		(double, double) t17793_t = this.getRange();
		double start = t17793_t.$1;
		double end = t17793_t.$2;
		this._scale = XyChartLinearScale.ofDoubleDoubleDoubleDouble(min, max, start, end);
		this._ticks = this._scale.ticks();
		this._tickTexts = XyChartLinearAxis.tickTextsOf(this._ticks);
	}

	@override
	List<String> get tickTexts {
		return this._tickTexts.cast<String>();
	}

	@override
	void recalculateScale() {
		(double, double) t17794_t = this.getRange();
		double start = t17794_t.$1;
		double end = t17794_t.$2;
		this._scale = (this.position == "left") ? (XyChartLinearScale.ofDoubleDoubleDoubleDouble(this._max, this._min, start, end)) : (XyChartLinearScale.ofDoubleDoubleDoubleDouble(this._min, this._max, start, end));
		this._ticks = this._scale.ticks();
		this._tickTexts = XyChartLinearAxis.tickTextsOf(this._ticks);
	}

	@override
	double tickPosition(int index) {
		return this._scale.map(this._ticks[index]);
	}

	@override
	double scaleCategory(String category) {
		return this._scale.map(XyChartLinearAxis.number(category));
	}

	@override
	double scaleNumber(double? value) {
		return (value != null) ? this._scale.map(value!) : double.nan;
	}

	static double number(String text) {
		Float64List value = Float64List(1);
		return (text == "Infinity") ? double.infinity : ((text == "-Infinity") ? double.negativeInfinity : ((doubleTryParse(text, 167, value)) ? value[0] : double.nan));
	}

	static List<String?> tickTextsOf(List<double> ticks) {
		List<String?> texts = List<String?>.filled(ticks.length, null);
		for (int i = 0; i < ticks.length; i++) {
			texts[i] = JsNumber.toString_(ticks[i]);
		}
		return texts;
	}
}
