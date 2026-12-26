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
				bool t13883_b = description!.contains(String.fromCharCode(125));
				if (!t13883_b) {
					int t13882_p = StateLexer.trim(chars(description!), 0, description!.length);
					Uint16List t13879_a = chars(description!);
					int t13880_o = t13882_p ~/ 67108864;
					int t13881_n = t13882_p % 67108864;
					t13883_b = t13881_n != description!.length;
				}
				if (t13883_b) {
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
		List<QuadrantStatement> t13885_l = document.statements;
		int t13886_n = t13885_l.length;
		for (int t13887_i = 0; t13887_i < t13886_n; t13887_i++) {
			QuadrantStatement statement = t13885_l[t13887_i];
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
		QuadrantStatement t13888_s = statement;
		if ((axis = t13888_s is QuadrantAxis ? t13888_s as QuadrantAxis : null) != null) {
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
		} else if ((label = t13888_s is QuadrantLabel ? t13888_s as QuadrantLabel : null) != null) {
			int t13890_p;
			if (((t13890_p = label!.quadrant) < 1) || (t13890_p > 4)) {
				throw ArgumentError("ArgumentException");
			}
			((((output..write("quadrant-" ?? "")))..writeCharCode((48 + label!.quadrant) & 0xFFFF))..writeCharCode(32));
			QuadrantWriter.text(label!.text, output);
		} else if ((point = t13888_s is QuadrantPoint ? t13888_s as QuadrantPoint : null) != null) {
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
		} else if ((classDef = t13888_s is QuadrantClassDef ? t13888_s as QuadrantClassDef : null) != null) {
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
		int t13895_p = StateLexer.trim(chars(text), 0, text.length);
		Uint16List t13892_a = chars(text);
		int t13893_o = t13895_p ~/ 67108864;
		int t13894_n = t13895_p % 67108864;
		if (t13894_n != text.length) {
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
			bool t13900_b = style.length == 0;
			if (!t13900_b) {
				int t13899_p = StateLexer.trim(chars(style), 0, style.length);
				Uint16List t13896_a = chars(style);
				int t13897_o = t13899_p ~/ 67108864;
				int t13898_n = t13899_p % 67108864;
				t13900_b = t13898_n != style.length;
			}
			if ((t13900_b || (!QuadrantLexer.isRunOf(chars(style), 0, style.length, (QuadrantToken t) => t.isStyleComponent, (QuadrantToken t) => t.isStyleComponent))) || (QuadrantDb.styleError(chars(style), 0, style.length) != null)) {
				throw ArgumentError("ArgumentException");
			}
			if (i > 0) {
				(output..write(", " ?? ""));
			}
			(output..write(style ?? ""));
		}
	}

	static void checkLine(String text, String what, bool allowEmpty) {
		bool t13905_b = ((!allowEmpty) && (text.length == 0)) || text.contains(String.fromCharCode(10));
		if (!t13905_b) {
			int t13904_p = StateLexer.trim(chars(text), 0, text.length);
			Uint16List t13901_a = chars(text);
			int t13902_o = t13904_p ~/ 67108864;
			int t13903_n = t13904_p % 67108864;
			t13905_b = t13903_n != text.length;
		}
		if (t13905_b) {
			throw ArgumentError("ArgumentException");
		}
	}

	static void checkPrepared(String text) {
		PooledChars prepared = PooledChars.ofInt(text.length + 16);
		PooledChars restored = PooledChars.ofInt(text.length + 16);
		try {
			FlowchartText.prepare(chars(text), 0, text.length, prepared, false, false);
			int t13910_p = prepared.asSpan();
			Uint16List t13907_a = prepared._items ?? emptyU16;
			int t13908_o = t13910_p ~/ 67108864;
			int t13909_n = t13910_p % 67108864;
			FlowchartText.restore(t13907_a, t13908_o, t13909_n, restored);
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
