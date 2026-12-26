// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RadarWriter {

	static void write(RadarDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		String? entriesError = null;
		if ((entriesError = RadarParser.entriesError(List<RadarAxis?>.of(document.axes, growable: false), 0, document.axes.length, List<RadarCurve?>.of(document.curves, growable: false), 0, document.curves.length)) != null) {
			throw ArgumentError("ArgumentException");
		}
		StringBuffer body = StringBuffer();
		List<(int, String)> names = <(int, String)>[];
		(body..write("radar-beta\n" ?? ""));
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			String line = (title!.length > 0) ? "title ${title!}" : "title";
			RadarWriter.checkLine(line, title!, 19);
			(((((body..write("    " ?? "")))..write(line ?? "")))..writeCharCode(10));
		}
		String? accTitle = null;
		if ((accTitle = document.accessibilityTitle) != null) {
			RadarWriter.checkLine("accTitle: ${accTitle!}", accTitle!, 18);
		}
		String? accDescr = null;
		if ((accDescr = document.accessibilityDescription) != null) {
			RadarWriter.checkLine((CharSpan.indexOfAnyCharSpanCharChar(chars(accDescr!), 0, accDescr!.length, 13, 10) < 0) ? "accDescr: ${accDescr!}" : "accDescr {\n${accDescr!}\n}", accDescr!, 17);
		}
		PreambleWriter.writeAccessibility(body, document, "    ");
		List<RadarAxis> t14019_l = document.axes;
		int t14020_n = t14019_l.length;
		for (int t14021_i = 0; t14021_i < t14020_n; t14021_i++) {
			RadarAxis axis = t14019_l[t14021_i];
			{
				(((body..write("    " ?? "")))..write("axis " ?? ""));
				RadarWriter.writeName(body, names, axis.name);
				RadarWriter.writeLabel(body, axis.label);
				(body..writeCharCode(10));
			}
		}
		List<RadarCurve> t14022_l = document.curves;
		int t14023_n = t14022_l.length;
		for (int t14024_i = 0; t14024_i < t14023_n; t14024_i++) {
			RadarCurve curve = t14022_l[t14024_i];
			{
				(((body..write("    " ?? "")))..write("curve " ?? ""));
				RadarWriter.writeName(body, names, curve.name);
				RadarWriter.writeLabel(body, curve.label);
				RadarWriter.writeEntries(body, names, curve);
				(body..writeCharCode(10));
			}
		}
		bool? t14025_p;
		if ((t14025_p = document.showLegend) != null) {
			(((body..write("    " ?? "")))..write((t14025_p! ? "showLegend true\n" : "showLegend false\n") ?? ""));
		}
		RadarWriter.writeOption(body, "ticks", document.ticks);
		RadarWriter.writeOption(body, "max", document.max);
		RadarWriter.writeOption(body, "min", document.min);
		int? t14026_p;
		if ((t14026_p = document.graticule) != null) {
			(((body..write("    " ?? "")))..write(((t14026_p! == 1) ? "graticule polygon\n" : "graticule circle\n") ?? ""));
		}
		String written = body.toString();
		if ((written.contains("\ufb02\u00b0") || written.contains("\u00b6\u00df")) || (!PieWriter.survives(written))) {
			throw ArgumentError("ArgumentException");
		}
		List<(int, String)> t14027_l = names;
		int t14028_n = t14027_l.length;
		for (int t14029_i = 0; t14029_i < t14028_n; t14029_i++) {
			(int, String) t14030_e = t14027_l[t14029_i];
			int start = t14030_e.$1;
			String name = t14030_e.$2;
			{
				if (!RadarLexer.isId(chars(written), 0, written.length, start, name!.length)) {
					throw ArgumentError("ArgumentException");
				}
			}
		}
		(output..write(written ?? ""));
	}

	static void writeName(StringBuffer body, List<(int, String)> names, String name) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if ((name ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: name");
		}
		names.add((body.length, name));
		(body..write(name ?? ""));
	}

	static void writeLabel(StringBuffer body, String? label) {
		if (label != null) {
			(body..writeCharCode(91));
			PieWriter.writeLabel(body, label!);
			(body..writeCharCode(93));
		}
	}

	static void writeEntries(StringBuffer body, List<(int, String)> names, RadarCurve curve) {
		if (curve.entries.length == 0) {
			throw ArgumentError("ArgumentException");
		}
		bool detailed = curve.entries[0].axis != null;
		(body..writeCharCode(123));
		for (int i = 0; i < curve.entries.length; i++) {
			RadarEntry entry = curve.entries[i];
			if ((entry.axis != null) != detailed) {
				throw ArgumentError("ArgumentException");
			}
			if (i > 0) {
				(body..write(", " ?? ""));
			}
			String? axis = null;
			if ((axis = entry.axis) != null) {
				RadarWriter.writeName(body, names, axis!);
				(body..writeCharCode(32));
			}
			RadarWriter.writeNumber(body, entry.value);
		}
		(body..writeCharCode(125));
	}

	static void writeOption(StringBuffer body, String name, double? value) {
		if (value != null) {
			(((((body..write("    " ?? "")))..write(name ?? "")))..writeCharCode(32));
			RadarWriter.writeNumber(body, value!);
			(body..writeCharCode(10));
		}
	}

	static void writeNumber(StringBuffer body, double value) {
		if (value.isNaN || DoubleTests.isNegative(value)) {
			throw ArgumentError("ArgumentException");
		}
		PieWriter.writeNumber(body, value);
	}

	static void checkLine(String statement, String value, int kind) {
		PooledChars read = PooledChars.ofInt(statement.length);
		try {
			int length = (kind == 19) ? CommonTerminals.title(chars(statement), 0, statement.length) : ((kind == 18) ? CommonTerminals.accTitle(chars(statement), 0, statement.length) : CommonTerminals.accDescr(chars(statement), 0, statement.length));
			if (length == statement.length) {
				if (kind == 19) {
					CommonTerminals.titleValue(chars(statement), 0, statement.length, read);
				} else if (kind == 18) {
					CommonTerminals.accTitleValue(chars(statement), 0, statement.length, read);
				} else {
					CommonTerminals.accDescrValue(chars(statement), 0, statement.length, read);
				}
			}
			bool t14037_b = length != statement.length;
			if (!t14037_b) {
				int t14036_p = read.asSpan();
				Uint16List t14033_a = read._items ?? emptyU16;
				int t14034_o = t14036_p ~/ 67108864;
				int t14035_n = t14036_p % 67108864;
				t14037_b = !CharSpan.sequenceEqual(t14033_a, t14034_o, t14035_n, chars(value), 0, value.length);
			}
			if (t14037_b) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			read.dispose();
		}
	}
}
