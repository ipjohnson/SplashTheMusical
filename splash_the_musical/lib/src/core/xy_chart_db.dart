// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartDb {
	bool _hasSetXAxis = false;
	bool _hasSetYAxis = false;
	String title = "";
	bool horizontal = false;
	XyChartDbAxis xAxis = XyChartDbAxis.band("", <String>[]);
	XyChartDbAxis yAxis = XyChartDbAxis.linear("", double.infinity, double.negativeInfinity);
	final List<XyChartDbPlot> plots = <XyChartDbPlot>[];

	XyChartDb() {
	}

	static XyChartDb from(XyChartDocument document, String? chartOrientation) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		XyChartDb db = XyChartDb();
		db.title = XyChartDb.trim(document.diagramTitle);
		int? t17926_p;
		db.horizontal = ((t17926_p = document.orientation) != null) ? (t17926_p! == 1) : (chartOrientation == "horizontal");
		List<XyChartStatement> t17927_l = document.statements;
		int t17928_n = t17927_l.length;
		for (int t17929_i = 0; t17929_i < t17928_n; t17929_i++) {
			XyChartStatement statement = t17927_l[t17929_i];
			{
				XyChartAxis? axis = null;
				XyChartAxis? axis_2 = null;
				XyChartPlot? plot = null;
				XyChartStatement t17930_s = statement;
				if (((axis = t17930_s is XyChartAxis ? t17930_s as XyChartAxis : null) != null) && (axis!.axis == 0)) {
					List<String>? categories = null;
					if ((categories = axis!.categories) != null) {
						List<String> trimmed = <String>[];
						List<String> t17933_l = categories!;
						int t17934_n = t17933_l.length;
						for (int t17935_i = 0; t17935_i < t17934_n; t17935_i++) {
							String category = t17933_l[t17935_i];
							{
								trimmed.add(XyChartDb.trim(category));
							}
						}
						db.xAxis = XyChartDbAxis.band(db.xAxis.title, trimmed);
						db._hasSetXAxis = true;
					} else {
						XyChartRange? t17936_p;
						if ((t17936_p = axis!.range) != null) {
							db.setXAxisRange(t17936_p!.min, t17936_p!.max);
						}
					}
					XyChartDbAxis titledX = db.xAxis.copy();
					titledX.title = XyChartDb.trim(axis!.title);
					db.xAxis = titledX;
				} else if ((axis_2 = t17930_s is XyChartAxis ? t17930_s as XyChartAxis : null) != null) {
					XyChartRange? t17937_p;
					if ((t17937_p = axis_2!.range) != null) {
						db.yAxis = XyChartDbAxis.linear(db.yAxis.title, t17937_p!.min, t17937_p!.max);
						db._hasSetYAxis = true;
					}
					XyChartDbAxis titledY = db.yAxis.copy();
					titledY.title = XyChartDb.trim(axis_2!.title);
					db.yAxis = titledY;
				} else if ((plot = t17930_s is XyChartPlot ? t17930_s as XyChartPlot : null) != null) {
					db.addPlot(plot!);
				}
			}
		}
		return db;
	}

	void setXAxisRange(double min, double max) {
		this.xAxis = XyChartDbAxis.linear(this.xAxis.title, min, max);
		this._hasSetXAxis = true;
	}

	void addPlot(XyChartPlot plot) {
		List<double> data = plot.points.map((XyChartPoint p) => p.value).toList();
		List<(String, double?)> values = <(String, double?)>[];
		if (data.length > 0) {
			if (!this._hasSetXAxis) {
				double previousMin = (this.xAxis.categories == null) ? this.xAxis.min : double.infinity;
				double previousMax = (this.xAxis.categories == null) ? this.xAxis.max : double.negativeInfinity;
				this.setXAxisRange(math.min(previousMin, 1.0), math.max(previousMax, data.length.toDouble()));
			}
			List<String>? categories = null;
			if (((categories = this.xAxis.categories) != null) && (data.length > categories!.length)) {
				data = ListMembers.getRange<double>(data, 0, categories!.length);
			}
			if (!this._hasSetYAxis) {
				double min = double.infinity;
				double max = double.negativeInfinity;
				List<double> t17939_l = data;
				int t17940_n = t17939_l.length;
				for (int t17941_i = 0; t17941_i < t17940_n; t17941_i++) {
					double value = t17939_l[t17941_i];
					{
						min = math.min(min, value);
						max = math.max(max, value);
					}
				}
				double previousMin = (this.yAxis.categories == null) ? this.yAxis.min : double.infinity;
				double previousMax = (this.yAxis.categories == null) ? this.yAxis.max : double.negativeInfinity;
				this.yAxis = XyChartDbAxis.linear(this.yAxis.title, math.min(previousMin, min), math.max(previousMax, max));
			}
			List<String>? band = null;
			if ((band = this.xAxis.categories) != null) {
				for (int i = 0; i < band!.length; i++) {
					values.add((band![i], (i < data.length) ? data[i] : null));
				}
			} else if (data.length == 1) {
				values.add((JsNumber.toString_(this.xAxis.min), data[0]));
			} else {
				double step = (this.xAxis.max - this.xAxis.min) / ((data.length - 1).toDouble());
				for (int i = 0; i < data.length; i++) {
					values.add((JsNumber.toString_(this.xAxis.min + ((i.toDouble()) * step)), data[i]));
				}
			}
		}
		List<String>? labels = null;
		if ((plot.kind == 0) && plot.points.any((XyChartPoint p) => XyChartDb.trim(p.label).length > 0)) {
			labels = plot.points.map((XyChartPoint p) => XyChartDb.trim(p.label)).toList();
		}
		this.plots.add(XyChartDbPlot(plot.kind, XyChartDb.trim(plot.title), values, labels));
	}

	static String trim(String? text) {
		String t17947_c;
		if (text == null) {
			t17947_c = "";
		} else {
			int t17946_p = StateLexer.trim(chars(text!), 0, text!.length);
			Uint16List t17943_a = chars(text!);
			int t17944_o = t17946_p ~/ 67108864;
			int t17945_n = t17946_p % 67108864;
			t17947_c = String.fromCharCodes(t17943_a, t17944_o, t17944_o + t17945_n);
		}
		return t17947_c;
	}
}
