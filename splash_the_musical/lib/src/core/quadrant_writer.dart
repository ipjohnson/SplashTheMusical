// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class QuadrantWriter {
	static final SearchValues WordChars = SearchValues(chars("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_"), 0, 63);

	static void write(QuadrantDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		StringBuffer body = StringBuffer();
		(body..write("quadrantChart\n" ?? ""));
		String? accTitle = null;
		if ((accTitle = document.accessibilityTitle) != null) {
			QuadrantWriter.checkLine(accTitle!, "accessibility title", false);
			(((((((body..write("    " ?? "")))..write("accTitle: " ?? "")))..write(accTitle! ?? "")))..writeCharCode(10));
		}
		String? description = null;
		if ((description = document.accessibilityDescription) != null) {
			if (description!.contains(String.fromCharCode(10))) {
				bool t13714_b = description!.contains(String.fromCharCode(125));
				if (!t13714_b) {
					int t13713_p = StateLexer.trim(chars(description!), 0, description!.length);
					Uint16List t13710_a = chars(description!);
					int t13711_o = t13713_p ~/ 67108864;
					int t13712_n = t13713_p % 67108864;
					t13714_b = t13712_n != description!.length;
				}
				if (t13714_b) {
					throw ArgumentError("ArgumentException");
				}
				(((((((body..write("    " ?? "")))..write("accDescr {\n" ?? "")))..write(description! ?? "")))..write("\n}\n" ?? ""));
			} else {
				QuadrantWriter.checkLine(description!, "accessibility description", false);
				(((((((body..write("    " ?? "")))..write("accDescr: " ?? "")))..write(description! ?? "")))..writeCharCode(10));
			}
		}
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			QuadrantWriter.checkLine(title!, "title", true);
			(((body..write("    " ?? "")))..write("title" ?? ""));
			if (title!.length > 0) {
				((body..writeCharCode(32))..write(title! ?? ""));
			}
			(body..writeCharCode(10));
		}
		List<QuadrantStatement> t13716_l = document.statements;
		int t13717_n = t13716_l.length;
		for (int t13718_i = 0; t13718_i < t13717_n; t13718_i++) {
			QuadrantStatement statement = t13716_l[t13718_i];
			{
				(body..write("    " ?? ""));
				QuadrantWriter.writeStatement(statement, body);
				(body..writeCharCode(10));
			}
		}
		String written = body.toString();
		QuadrantWriter.checkPrepared(written);
		(output..write(written ?? ""));
	}

	static void writeStatement(QuadrantStatement statement, StringBuffer output) {
		QuadrantAxis? axis = null;
		QuadrantLabel? label = null;
		QuadrantPoint? point = null;
		QuadrantClassDef? classDef = null;
		QuadrantStatement t13719_s = statement;
		if ((axis = t13719_s is QuadrantAxis ? t13719_s as QuadrantAxis : null) != null) {
			(output..write(((axis!.axis == 0) ? "x-axis " : "y-axis ") ?? ""));
			QuadrantWriter.text(axis!.start, output);
			if ((axis!.end != null) && (!axis!.arrow)) {
				throw ArgumentError("ArgumentException");
			}
			if (axis!.arrow) {
				(output..write(" -->" ?? ""));
			}
			String? end = null;
			if ((end = axis!.end) != null) {
				(output..writeCharCode(32));
				QuadrantWriter.text(end!, output);
			}
		} else if ((label = t13719_s is QuadrantLabel ? t13719_s as QuadrantLabel : null) != null) {
			int t13721_p;
			if (((t13721_p = label!.quadrant) < 1) || (t13721_p > 4)) {
				throw ArgumentError("ArgumentException");
			}
			((((output..write("quadrant-" ?? "")))..writeCharCode((48 + label!.quadrant) & 0xFFFF))..writeCharCode(32));
			QuadrantWriter.text(label!.text, output);
		} else if ((point = t13719_s is QuadrantPoint ? t13719_s as QuadrantPoint : null) != null) {
			QuadrantWriter.text(point!.text, output);
			String? className = null;
			if ((className = point!.className) != null) {
				if ((className!.length == 0) || SearchValues.containsAnyExcept(chars(className!), 0, className!.length, QuadrantWriter.WordChars)) {
					throw ArgumentError("ArgumentException");
				}
				(((output..write(":::" ?? "")))..write(className! ?? ""));
			}
			(output..write(": [" ?? ""));
			QuadrantWriter.coordinate(point!.x, output);
			(output..write(", " ?? ""));
			QuadrantWriter.coordinate(point!.y, output);
			(output..writeCharCode(93));
			if (point!.styles.length > 0) {
				(output..writeCharCode(32));
				QuadrantWriter.styles(point!.styles, output);
			}
		} else if ((classDef = t13719_s is QuadrantClassDef ? t13719_s as QuadrantClassDef : null) != null) {
			if (!QuadrantLexer.isRunOf(chars(classDef!.name), 0, classDef!.name.length, (QuadrantToken t) => t.isIdStringToken, (QuadrantToken t) => t.isIdStringToken)) {
				throw ArgumentError("ArgumentException");
			}
			if (classDef!.styles.length == 0) {
				throw ArgumentError("ArgumentException");
			}
			(((((output..write("classDef " ?? "")))..write(classDef!.name ?? "")))..writeCharCode(32));
			QuadrantWriter.styles(classDef!.styles, output);
		} else {
			throw ArgumentError("ArgumentException");
		}
	}

	static void text(String text, StringBuffer output) {
		int t13726_p = StateLexer.trim(chars(text), 0, text.length);
		Uint16List t13723_a = chars(text);
		int t13724_o = t13726_p ~/ 67108864;
		int t13725_n = t13726_p % 67108864;
		if (t13725_n != text.length) {
			throw ArgumentError("ArgumentException");
		}
		if (text.length == 0) {
			(output..write("\" \"" ?? ""));
			return;
		}
		if (QuadrantLexer.isRunOf(chars(text), 0, text.length, (QuadrantToken t) => t.isAlphaNum, (QuadrantToken t) => t.isTextPart)) {
			(output..write(text ?? ""));
			return;
		}
		if (text.contains(String.fromCharCode(34)) || text.startsWith(String.fromCharCode(96))) {
			throw ArgumentError("ArgumentException");
		}
		((((output..writeCharCode(34))..write(text ?? "")))..writeCharCode(34));
	}

	static void coordinate(String value, StringBuffer output) {
		if ((value.length == 0) || (QuadrantLexer.coordinate(chars(value), 0, value.length) != value.length)) {
			throw ArgumentError("ArgumentException");
		}
		(output..write(value ?? ""));
	}

	static void styles(List<String> styles, StringBuffer output) {
		for (int i = 0; i < styles.length; i++) {
			String style = styles[i];
			bool t13731_b = style.length == 0;
			if (!t13731_b) {
				int t13730_p = StateLexer.trim(chars(style), 0, style.length);
				Uint16List t13727_a = chars(style);
				int t13728_o = t13730_p ~/ 67108864;
				int t13729_n = t13730_p % 67108864;
				t13731_b = t13729_n != style.length;
			}
			if ((t13731_b || (!QuadrantLexer.isRunOf(chars(style), 0, style.length, (QuadrantToken t) => t.isStyleComponent, (QuadrantToken t) => t.isStyleComponent))) || (QuadrantDb.styleError(chars(style), 0, style.length) != null)) {
				throw ArgumentError("ArgumentException");
			}
			if (i > 0) {
				(output..write(", " ?? ""));
			}
			(output..write(style ?? ""));
		}
	}

	static void checkLine(String text, String what, bool allowEmpty) {
		bool t13736_b = ((!allowEmpty) && (text.length == 0)) || text.contains(String.fromCharCode(10));
		if (!t13736_b) {
			int t13735_p = StateLexer.trim(chars(text), 0, text.length);
			Uint16List t13732_a = chars(text);
			int t13733_o = t13735_p ~/ 67108864;
			int t13734_n = t13735_p % 67108864;
			t13736_b = t13734_n != text.length;
		}
		if (t13736_b) {
			throw ArgumentError("ArgumentException");
		}
	}

	static void checkPrepared(String text) {
		PooledChars prepared = PooledChars.ofInt(text.length + 16);
		PooledChars restored = PooledChars.ofInt(text.length + 16);
		try {
			FlowchartText.prepare(chars(text), 0, text.length, prepared, false, false);
			int t13741_p = prepared.asSpan();
			Uint16List t13738_a = prepared._items ?? emptyU16;
			int t13739_o = t13741_p ~/ 67108864;
			int t13740_n = t13741_p % 67108864;
			FlowchartText.restore(t13738_a, t13739_o, t13740_n, restored);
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
