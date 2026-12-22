// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartLayoutStepChartTitle {
	late XyChartTextMeasure measure;
	late XyChartLayoutStepChart chart;
	String? color = null;
	XyChartBounds _rect = XyChartBounds();
	double _titleWidth = 0.0;
	bool _show = false;

	XyChartLayoutStepChartTitle(XyChartTextMeasure measure, XyChartLayoutStepChart chart, String? color) {
		this.measure = measure;
		this.chart = chart;
		this.color = color;
	}

	(double, double) calculateSpace(double width, double height) {
		(double, double) t17832_t = this.measure.max(<String>[this.chart.title], this.chart.titleFontSize);
		double dimension_1 = t17832_t.$1;
		double dimension_2 = t17832_t.$2;
		double widthRequired = math.max(dimension_1, width);
		double heightRequired = dimension_2 + (2.0 * this.chart.titlePadding);
		if (((heightRequired <= height) && this.chart.showTitle) && (this.chart.title.length > 0)) {
			this._rect.Width = widthRequired;
			this._rect.Height = heightRequired;
			this._titleWidth = dimension_1;
			this._show = true;
		}
		return (this._rect.Width, this._rect.Height);
	}

	void alignTo(double start, double end) {
		double halfWidth = math.min(this._titleWidth, this.chart.width) / 2.0;
		double center = math.min(math.max((start + end) / 2.0, halfWidth), this.chart.width - halfWidth);
		this._rect.X = center - halfWidth;
		this._rect.Width = halfWidth * 2.0;
	}

	List<XyChartShape> drawables() {
		List<XyChartShape> shapes = <XyChartShape>[];
		if (this._show) {
			shapes.add(XyChartShape.ofTexts(<String>["chart-title"], <XyChartText>[XyChartText(this.chart.title, this._rect.X + (this._rect.Width / 2.0), this._rect.Y + (this._rect.Height / 2.0), this.color, this.chart.titleFontSize, 0.0, "middle", "center")]));
		}
		return shapes;
	}
}
