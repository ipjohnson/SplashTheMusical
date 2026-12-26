// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartBuilder {
	late final XyChartDocument _document;

	XyChartBuilder(String? title, int? orientation) {
		XyChartDocument t17916_new = XyChartDocument();
		t17916_new.diagramTitle = title;
		t17916_new.orientation = orientation;
		this._document = t17916_new;
	}

	XyChartBuilder xAxis(String? title, List<String?> categories) {
		if (categories == null) {
			throw ArgumentError("ArgumentNullException: categories");
		}
		XyChartAxis t17917_new = XyChartAxis(0);
		t17917_new.title = title;
		t17917_new.categories = <String>[...categories.cast<String>()];
		this._document.statements.add(t17917_new);
		return this;
	}

	XyChartBuilder xAxisRange(String? title, double min, double max) {
		XyChartAxis t17918_new = XyChartAxis(0);
		t17918_new.title = title;
		t17918_new.range = XyChartRange.ofDoubleDouble(min, max);
		this._document.statements.add(t17918_new);
		return this;
	}

	XyChartBuilder yAxisString(String title) {
		XyChartAxis t17919_new = XyChartAxis(1);
		t17919_new.title = title;
		this._document.statements.add(t17919_new);
		return this;
	}

	XyChartBuilder yAxisStringDoubleDouble(String? title, double min, double max) {
		XyChartAxis t17920_new = XyChartAxis(1);
		t17920_new.title = title;
		t17920_new.range = XyChartRange.ofDoubleDouble(min, max);
		this._document.statements.add(t17920_new);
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
		Float64List t17921_a = values;
		int t17922_o = 0;
		int t17923_n = values.length;
		for (int t17924_i = 0; t17924_i < t17923_n; t17924_i++) {
			double value = t17921_a[t17922_o + t17924_i];
			{
				points.add(XyChartPoint.ofDoubleString(value, null));
			}
		}
		XyChartPlot t17925_new = XyChartPlot(kind);
		t17925_new.title = title;
		t17925_new.points = points;
		this._document.statements.add(t17925_new);
		return this;
	}
}
