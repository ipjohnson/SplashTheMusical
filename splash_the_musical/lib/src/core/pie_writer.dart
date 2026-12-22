// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PieWriter {

	static void write(PieDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		StringBuffer body = StringBuffer();
		(body..write((document.showData ? "pie showData\n" : "pie\n") ?? ""));
		String? title = null;
		if ((title = document.diagramTitle) != null) {
			String line = (title!.length > 0) ? "title ${title!}" : "title";
			PieWriter.checkLine(line, title!, 6);
			(((((body..write("    " ?? "")))..write(line ?? "")))..writeCharCode(10));
		}
		String? accTitle = null;
		if ((accTitle = document.accessibilityTitle) != null) {
			PieWriter.checkLine("accTitle: ${accTitle!}", accTitle!, 5);
		}
		String? accDescr = null;
		if ((accDescr = document.accessibilityDescription) != null) {
			if (CharSpan.indexOfAnyCharSpanCharChar(chars(accDescr!), 0, accDescr!.length, 13, 10) < 0) {
				PieWriter.checkLine("accDescr: ${accDescr!}", accDescr!, 4);
			} else {
				PieWriter.checkLine("accDescr {\n${accDescr!}\n}", accDescr!, 4);
			}
		}
		PreambleWriter.writeAccessibility(body, document, "    ");
		List<PieSection> t13469_l = document.sections;
		int t13470_n = t13469_l.length;
		for (int t13471_i = 0; t13471_i < t13470_n; t13471_i++) {
			PieSection section = t13469_l[t13471_i];
			{
				(body..write("    " ?? ""));
				PieWriter.writeLabel(body, section.label);
				(body..write(" : " ?? ""));
				PieWriter.writeNumber(body, section.value);
				(body..writeCharCode(10));
			}
		}
		String written = body.toString();
		if ((written.contains("\ufb02\u00b0") || written.contains("\u00b6\u00df")) || (!PieWriter.survives(written))) {
			throw ArgumentError("ArgumentException");
		}
		(output..write(written ?? ""));
	}

	static void writeLabel(StringBuffer output, String label) {
		(output..writeCharCode(34));
		for (int i = 0; i < label.length; i++) {
			int c = label.codeUnitAt(i);
			if (c == 34) {
				(output..write("\\\"" ?? ""));
			} else if (c == 92) {
				(output..write("\\\\" ?? ""));
			} else if (c == 10) {
				(output..write("\\n" ?? ""));
			} else if (c == 13) {
				(output..write("\\r" ?? ""));
			} else if ((c == 115) && CharSpan.startsWithCharSpanCharSpan(chars(label), i, label.length - i, chars("style"), 0, 5)) {
				(output..write("st\\yle" ?? ""));
				i += "style".length - 1;
			} else if ((c == 99) && CharSpan.startsWithCharSpanCharSpan(chars(label), i, label.length - i, chars("classDef"), 0, 8)) {
				(output..write("cl\\assDef" ?? ""));
				i += "classDef".length - 1;
			} else {
				(output..writeCharCode(c));
			}
		}
		(output..writeCharCode(34));
	}

	static void writeNumber(StringBuffer output, double value) {
		if (value.isNaN || (value < 0.0)) {
			throw ArgumentError("ArgumentException");
		}
		if (value == double.infinity) {
			StringBuilderAppend.append((output..writeCharCode(49)), 48, 309);
			return;
		}
		if (value == 0.0) {
			(output..write((DoubleTests.isNegative(value) ? "-0" : "0") ?? ""));
			return;
		}
		int text_n = 32;
		int text_o = stack.allocU16(text_n);
		Uint16List text_a = stack.u16;
		final text_ma = text_a;
		final text_mo = text_o;
		try {
			int t13472_s = JsNumber.format(value, text_a, text_o, text_n);
			Uint16List js_a = text_a;
			int js_o = text_o;
			int js_n = t13472_s;
			int e = SpanIndexOf.indexOfCharSpanChar(js_a, js_o, js_n, 101);
			if (e < 0) {
				(output..write((String.fromCharCodes(js_a, js_o, js_o + js_n)) ?? ""));
				return;
			}
			Uint16List mantissa_a = js_a;
			int mantissa_o = js_o;
			int mantissa_n = e;
			int exponent = IntParse.parseCharSpanInt(js_a, js_o + (e + 1), js_n - (e + 1), 7);
			int digits_n = 32;
			int digits_o = stack.allocU16(digits_n);
			Uint16List digits_a = stack.u16;
			final digits_ma = digits_a;
			final digits_mo = digits_o;
			try {
				int count = 0;
				Uint16List t13473_a = mantissa_a;
				int t13474_o = mantissa_o;
				int t13475_n = mantissa_n;
				for (int t13476_i = 0; t13476_i < t13475_n; t13476_i++) {
					int c = t13473_a[t13474_o + t13476_i];
					{
						if (c != 46) {
							digits_a[digits_o + (count++)] = c;
						}
					}
				}
				if (exponent > 0) {
					StringBuilderAppend.append((output..write((String.fromCharCodes(digits_a, digits_o, digits_o + count)) ?? "")), 48, math.max(0, (exponent + 1) - count));
					return;
				}
				(StringBuilderAppend.append((output..write("0." ?? "")), 48, (-exponent) - 1)..write((String.fromCharCodes(digits_a, digits_o, digits_o + count)) ?? ""));
			} finally {
				stack.freeU16(digits_ma, digits_mo);
			}
		} finally {
			stack.freeU16(text_ma, text_mo);
		}
	}

	static void checkLine(String statement, String value, int kind) {
		PooledChars read = PooledChars.ofInt(statement.length);
		try {
			int length = (kind == 6) ? CommonTerminals.title(chars(statement), 0, statement.length) : ((kind == 5) ? CommonTerminals.accTitle(chars(statement), 0, statement.length) : CommonTerminals.accDescr(chars(statement), 0, statement.length));
			if (length == statement.length) {
				if (kind == 6) {
					CommonTerminals.titleValue(chars(statement), 0, statement.length, read);
				} else if (kind == 5) {
					CommonTerminals.accTitleValue(chars(statement), 0, statement.length, read);
				} else {
					CommonTerminals.accDescrValue(chars(statement), 0, statement.length, read);
				}
			}
			bool t13482_b = length != statement.length;
			if (!t13482_b) {
				int t13481_p = read.asSpan();
				Uint16List t13478_a = read._items ?? emptyU16;
				int t13479_o = t13481_p ~/ 67108864;
				int t13480_n = t13481_p % 67108864;
				t13482_b = !CharSpan.sequenceEqual(t13478_a, t13479_o, t13480_n, chars(value), 0, value.length);
			}
			if (t13482_b) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			read.dispose();
		}
	}

	static bool survives(String text) {
		PooledChars prepared = PooledChars.ofInt(text.length + 1);
		PooledChars restored = PooledChars.ofInt(text.length + 1);
		try {
			FlowchartText.prepare(chars(text), 0, text.length, prepared, false, false);
			int t13487_p = prepared.asSpan();
			Uint16List t13484_a = prepared._items ?? emptyU16;
			int t13485_o = t13487_p ~/ 67108864;
			int t13486_n = t13487_p % 67108864;
			FlowchartText.restore(t13484_a, t13485_o, t13486_n, restored);
			int t13491_p = restored.asSpan();
			Uint16List t13488_a = restored._items ?? emptyU16;
			int t13489_o = t13491_p ~/ 67108864;
			int t13490_n = t13491_p % 67108864;
			return CharSpan.sequenceEqual(t13488_a, t13489_o, t13490_n, chars("${text}\n"), 0, "${text}\n".length);
		} finally {
			prepared.dispose();
			restored.dispose();
		}
	}
}
