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
		List<RadarAxis> t13850_l = document.axes;
		int t13851_n = t13850_l.length;
		for (int t13852_i = 0; t13852_i < t13851_n; t13852_i++) {
			RadarAxis axis = t13850_l[t13852_i];
			{
				(((body..write("    " ?? "")))..write("axis " ?? ""));
				RadarWriter.writeName(body, names, axis.name);
				RadarWriter.writeLabel(body, axis.label);
				(body..writeCharCode(10));
			}
		}
		List<RadarCurve> t13853_l = document.curves;
		int t13854_n = t13853_l.length;
		for (int t13855_i = 0; t13855_i < t13854_n; t13855_i++) {
			RadarCurve curve = t13853_l[t13855_i];
			{
				(((body..write("    " ?? "")))..write("curve " ?? ""));
				RadarWriter.writeName(body, names, curve.name);
				RadarWriter.writeLabel(body, curve.label);
				RadarWriter.writeEntries(body, names, curve);
				(body..writeCharCode(10));
			}
		}
		bool? t13856_p;
		if ((t13856_p = document.showLegend) != null) {
			(((body..write("    " ?? "")))..write((t13856_p! ? "showLegend true\n" : "showLegend false\n") ?? ""));
		}
		RadarWriter.writeOption(body, "ticks", document.ticks);
		RadarWriter.writeOption(body, "max", document.max);
		RadarWriter.writeOption(body, "min", document.min);
		int? t13857_p;
		if ((t13857_p = document.graticule) != null) {
			(((body..write("    " ?? "")))..write(((t13857_p! == 1) ? "graticule polygon\n" : "graticule circle\n") ?? ""));
		}
		String written = body.toString();
		if ((written.contains("\ufb02\u00b0") || written.contains("\u00b6\u00df")) || (!PieWriter.survives(written))) {
			throw ArgumentError("ArgumentException");
		}
		List<(int, String)> t13858_l = names;
		int t13859_n = t13858_l.length;
		for (int t13860_i = 0; t13860_i < t13859_n; t13860_i++) {
			(int, String) t13861_e = t13858_l[t13860_i];
			int start = t13861_e.$1;
			String name = t13861_e.$2;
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
			bool t13868_b = length != statement.length;
			if (!t13868_b) {
				int t13867_p = read.asSpan();
				Uint16List t13864_a = read._items ?? emptyU16;
				int t13865_o = t13867_p ~/ 67108864;
				int t13866_n = t13867_p % 67108864;
				t13868_b = !CharSpan.sequenceEqual(t13864_a, t13865_o, t13866_n, chars(value), 0, value.length);
			}
			if (t13868_b) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			read.dispose();
		}
	}
}
