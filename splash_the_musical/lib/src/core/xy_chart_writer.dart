// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class XyChartWriter {

	static void write(XyChartDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		int start = output.length;
		(output..write((document.beta ? "xychart-beta" : "xychart") ?? ""));
		int? t17996_p;
		if ((t17996_p = document.orientation) != null) {
			(output..write(((t17996_p! == 1) ? " horizontal" : " vertical") ?? ""));
		}
		(output..writeCharCode(10));
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			(output..write("  title " ?? ""));
			XyChartWriter.quoted(title!, output);
			(output..writeCharCode(10));
		}
		String? accTitle = null;
		if ((accTitle = document.accessibilityTitle) != null) {
			if (!XyChartWriter.isTrimmedLine(accTitle!)) {
				throw ArgumentError("ArgumentException");
			}
			(((((output..write("  accTitle: " ?? "")))..write(accTitle! ?? "")))..writeCharCode(10));
		}
		String? description = null;
		if ((description = document.accessibilityDescription) != null) {
			XyChartWriter.writeDescription(description!, output);
		}
		List<XyChartStatement> t18000_l = document.statements;
		int t18001_n = t18000_l.length;
		for (int t18002_i = 0; t18002_i < t18001_n; t18002_i++) {
			XyChartStatement statement = t18000_l[t18002_i];
			{
				XyChartAxis? axis = null;
				XyChartPlot? plot = null;
				XyChartStatement t18003_s = statement;
				if ((axis = t18003_s is XyChartAxis ? t18003_s as XyChartAxis : null) != null) {
					XyChartWriter.writeAxis(axis!, output);
				} else if ((plot = t18003_s is XyChartPlot ? t18003_s as XyChartPlot : null) != null) {
					XyChartWriter.writePlot(plot!, output);
				} else {
					throw ArgumentError("ArgumentException");
				}
			}
		}
		XyChartWriter.checkPrepared(StringBuilderMembers.substring(output, start, output.length - start));
	}

	static void writeDescription(String description, StringBuffer output) {
		if (XyChartWriter.isTrimmedLine(description)) {
			(((((output..write("  accDescr: " ?? "")))..write(description ?? "")))..writeCharCode(10));
		} else {
			bool t18008_b = description.length > 0;
			if (t18008_b) {
				int t18007_p = StateLexer.trim(chars(description), 0, description.length);
				Uint16List t18004_a = chars(description);
				int t18005_o = t18007_p ~/ 67108864;
				int t18006_n = t18007_p % 67108864;
				t18008_b = t18006_n == description.length;
			}
			if (t18008_b && (!description.contains(String.fromCharCode(125)))) {
				(((((output..write("  accDescr {\n" ?? "")))..write(description ?? "")))..write("\n  }\n" ?? ""));
			} else {
				throw ArgumentError("ArgumentException");
			}
		}
	}

	static void writeAxis(XyChartAxis axis, StringBuffer output) {
		(output..write(((axis.axis == 0) ? "  x-axis" : "  y-axis") ?? ""));
		if (((axis.title == null) && (axis.categories == null)) && (axis.range == null)) {
			throw ArgumentError("ArgumentException: An axis needs a title, categories or a range.");
		}
		String? title = null;
		if ((title = axis.title) != null) {
			(output..writeCharCode(32));
			XyChartWriter.quoted(title!, output);
		}
		List<String>? categories = null;
		if ((categories = axis.categories) != null) {
			if ((axis.axis == 1) || (axis.range != null)) {
				throw ArgumentError("ArgumentException: Only an x-axis has categories, and then no range.");
			}
			if (categories!.length == 0) {
				throw ArgumentError("ArgumentException: An axis's categories need one category.");
			}
			(output..write(" [" ?? ""));
			for (int i = 0; i < categories!.length; i++) {
				if (i > 0) {
					(output..write(", " ?? ""));
				}
				XyChartWriter.quoted(categories![i], output);
			}
			(output..writeCharCode(93));
		}
		XyChartRange? t18011_p;
		if ((t18011_p = axis.range) != null) {
			(output..writeCharCode(32));
			XyChartWriter.writeNumber(t18011_p!.min, output);
			(output..write(" --> " ?? ""));
			XyChartWriter.writeNumber(t18011_p!.max, output);
		}
		(output..writeCharCode(10));
	}

	static void writePlot(XyChartPlot plot, StringBuffer output) {
		if (plot.points.length == 0) {
			throw ArgumentError("ArgumentException: A plot needs one value.");
		}
		(output..write(((plot.kind == 0) ? "  line" : "  bar") ?? ""));
		String? title = null;
		if ((title = plot.title) != null) {
			(output..writeCharCode(32));
			XyChartWriter.quoted(title!, output);
		}
		(output..write(" [" ?? ""));
		for (int i = 0; i < plot.points.length; i++) {
			if (i > 0) {
				(output..write(", " ?? ""));
			}
			XyChartPoint point = plot.points[i];
			XyChartWriter.writeNumber(point.value, output);
			String? label = null;
			if ((label = point.label) != null) {
				(output..writeCharCode(32));
				XyChartWriter.quoted(label!, output);
			}
		}
		(output..write("]\n" ?? ""));
	}

	static void quoted(String text, StringBuffer output) {
		if ((text.length == 0) || text.contains(String.fromCharCode(34))) {
			throw ArgumentError("ArgumentException");
		}
		((((output..writeCharCode(34))..write(text ?? "")))..writeCharCode(34));
	}

	static void writeNumber(double value, StringBuffer output) {
		if (!value.isFinite) {
			throw ArgumentError("ArgumentException");
		}
		String text = DoubleToString.format(value);
		int exponentAt = text.indexOf(String.fromCharCode(69));
		if (exponentAt < 0) {
			(output..write(text ?? ""));
			return;
		}
		int exponent = IntParse.parseCharSpanInt(chars(text), exponentAt + 1, text.length - (exponentAt + 1), 4);
		Uint16List mantissa_a = chars(text);
		int mantissa_o = 0;
		int mantissa_n = exponentAt;
		if (mantissa_a[mantissa_o] == 45) {
			(output..writeCharCode(45));
			int t18014_o = mantissa_o + 1;
			int t18015_n = mantissa_n - 1;
			mantissa_a = mantissa_a;
			mantissa_o = t18014_o;
			mantissa_n = t18015_n;
		}
		int point = SpanIndexOf.indexOfCharSpanChar(mantissa_a, mantissa_o, mantissa_n, 46);
		String digits = (point < 0) ? (String.fromCharCodes(mantissa_a, mantissa_o, mantissa_o + mantissa_n)) : "${String.fromCharCodes(mantissa_a, mantissa_o, mantissa_o + point)}${String.fromCharCodes(mantissa_a, mantissa_o + (point + 1), (mantissa_o + (point + 1)) + (mantissa_n - (point + 1)))}";
		int at = ((point < 0) ? mantissa_n : point) + exponent;
		if (at <= 0) {
			(StringBuilderAppend.append((output..write("0." ?? "")), 48, -at)..write(digits ?? ""));
		} else if (at >= digits.length) {
			StringBuilderAppend.append((output..write(digits ?? "")), 48, at - digits.length);
		} else {
			StringBuilderMembers.append((StringBuilderMembers.append(output, digits, 0, at)..writeCharCode(46)), digits, at, digits.length - at);
		}
	}

	static bool isTrimmedLine(String text) {
		bool t18020_b = (text.length > 0) && (!text.contains(String.fromCharCode(10)));
		if (t18020_b) {
			int t18019_p = StateLexer.trim(chars(text), 0, text.length);
			Uint16List t18016_a = chars(text);
			int t18017_o = t18019_p ~/ 67108864;
			int t18018_n = t18019_p % 67108864;
			t18020_b = t18018_n == text.length;
		}
		return t18020_b;
	}

	static void checkPrepared(String text) {
		PooledChars prepared = PooledChars.ofInt(text.length + 16);
		PooledChars restored = PooledChars.ofInt(text.length + 16);
		try {
			FlowchartText.prepare(chars(text), 0, text.length, prepared, false, false);
			int t18025_p = prepared.asSpan();
			Uint16List t18022_a = prepared._items ?? emptyU16;
			int t18023_o = t18025_p ~/ 67108864;
			int t18024_n = t18025_p % 67108864;
			FlowchartText.restore(t18022_a, t18023_o, t18024_n, restored);
			int same_p = restored.asSpan();
			Uint16List same_a = restored._items ?? emptyU16;
			int same_o = same_p ~/ 67108864;
			int same_n = same_p % 67108864;
			if (((same_n != (text.length + 1)) || (!CharSpan.sequenceEqual(same_a, same_o, text.length, chars(text), 0, text.length))) || (same_a[same_o + (same_n - 1)] != 10)) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			prepared.dispose();
			restored.dispose();
		}
	}
}
