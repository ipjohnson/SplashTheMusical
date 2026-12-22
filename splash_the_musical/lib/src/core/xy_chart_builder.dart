// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartBuilder {
	late final XyChartDocument _document;

	XyChartBuilder(String? title, int? orientation) {
		XyChartDocument t17749_new = XyChartDocument();
		t17749_new.diagramTitle = title;
		t17749_new.orientation = orientation;
		this._document = t17749_new;
	}

	XyChartBuilder xAxis(String? title, List<String?> categories) {
		if (categories == null) {
			throw ArgumentError("ArgumentNullException: categories");
		}
		XyChartAxis t17750_new = XyChartAxis(0);
		t17750_new.title = title;
		t17750_new.categories = <String>[...categories.cast<String>()];
		this._document.statements.add(t17750_new);
		return this;
	}

	XyChartBuilder xAxisRange(String? title, double min, double max) {
		XyChartAxis t17751_new = XyChartAxis(0);
		t17751_new.title = title;
		t17751_new.range = XyChartRange.ofDoubleDouble(min, max);
		this._document.statements.add(t17751_new);
		return this;
	}

	XyChartBuilder yAxisString(String title) {
		XyChartAxis t17752_new = XyChartAxis(1);
		t17752_new.title = title;
		this._document.statements.add(t17752_new);
		return this;
	}

	XyChartBuilder yAxisStringDoubleDouble(String? title, double min, double max) {
		XyChartAxis t17753_new = XyChartAxis(1);
		t17753_new.title = title;
		t17753_new.range = XyChartRange.ofDoubleDouble(min, max);
		this._document.statements.add(t17753_new);
		return this;
	}

	XyChartBuilder line(String? title, Float64List values) {
		return this.plot(0, title, values);
	}

	XyChartBuilder bar(String? title, Float64List values) {
		return this.plot(1, title, values);
	}

	XyChartDocument build() {
		return this._document;
	}

	XyChartBuilder plot(int kind, String? title, Float64List values) {
		if (values == null) {
			throw ArgumentError("ArgumentNullException: values");
		}
		List<XyChartPoint> points = <XyChartPoint>[];
		Float64List t17754_a = values;
		int t17755_o = 0;
		int t17756_n = values.length;
		for (int t17757_i = 0; t17757_i < t17756_n; t17757_i++) {
			double value = t17754_a[t17755_o + t17757_i];
			{
				points.add(XyChartPoint.ofDoubleString(value, null));
			}
		}
		XyChartPlot t17758_new = XyChartPlot(kind);
		t17758_new.title = title;
		t17758_new.points = points;
		this._document.statements.add(t17758_new);
		return this;
	}
}
