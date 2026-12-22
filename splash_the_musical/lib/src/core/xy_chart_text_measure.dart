// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartTextMeasure {
	late ITextMeasurer measurer;
	late String family;

	XyChartTextMeasure(ITextMeasurer measurer, String family) {
		this.measurer = measurer;
		this.family = family;
	}

	(double, double) max(List<String> texts, double fontSize) {
		double width = 0.0;
		double height = 0.0;
		List<String> t17797_l = texts;
		int t17798_n = t17797_l.length;
		for (int t17799_i = 0; t17799_i < t17798_n; t17799_i++) {
			String text = t17797_l[t17799_i];
			{
				(double, double) t17800_t = this.one(text, fontSize);
				double w = t17800_t.$1;
				double h = t17800_t.$2;
				width = math.max(width, w);
				height = math.max(height, h);
			}
		}
		return (width, height);
	}

	(double, double) one(String text, double fontSize) {
		String shown = XyChartTextMeasure.collapse(XyChartTextMeasure.measured(text));
		if (shown.length == 0) {
			return (0.0, 0.0);
		}
		TextMetrics metrics = this.measurer.measure(chars(shown), 0, shown.length, FontSpec.ofStringDoubleIntFontStyle(this.family, fontSize, 400, 0));
		return ((metrics.width * 64.0).ceilToDouble() / 64.0, (metrics.ascent + 0.5).floorToDouble() + (metrics.descent + 0.5).floorToDouble());
	}

	static String measured(String text) {
		return FlowchartLabels.sanitizedString(XyChartEntities.encode(text));
	}

	static String collapse(String text) {
		return StringJoin.joinCharStringArray(32, StringSplit.splitStringCharArrayBoolBool(text, Uint16List.fromList([32, 9, 10, 13]), true, false));
	}
}
