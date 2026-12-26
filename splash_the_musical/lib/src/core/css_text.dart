// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class CssText {

	static void appendStylis(StringBuffer builder, Uint16List text_a, int text_o, int text_n) {
		int start = builder.length;
		int depth = 0;
		int quote = 0;
		for (int i = 0; i < text_n; i++) {
			int c = text_a[text_o + i];
			if (quote != 0) {
				(builder..writeCharCode(c));
				if (c == quote) {
					quote = 0;
				}
				continue;
			}
			if ((c == 34) || (c == 39)) {
				quote = c;
				(builder..writeCharCode(c));
				continue;
			}
			if (depth > 0) {
				(builder..writeCharCode(c));
				depth += (c == 40) ? 1 : ((c == 41) ? (-1) : 0);
				continue;
			}
			if (!CssText.isWhitespace(c)) {
				depth = (c == 40) ? 1 : 0;
				(builder..writeCharCode(c));
				continue;
			}
			int next = i + 1;
			while ((next < text_n) && CssText.isWhitespace(text_a[text_o + next])) {
				next++;
			}
			i = next - 1;
			if ((builder.length == start) || (next == text_n)) {
				continue;
			}
			int previous = builder.toString().codeUnitAt(builder.length - 1);
			int t21912_p = 0;
			if ((((((((((((previous == 33) || (previous == 43)) || (previous == 44)) || (previous == 47)) || (previous == 62)) || (previous == 64)) || (previous == 126)) || (previous == 59)) || (previous == 123)) || (previous == 125)) || (previous == 58)) || (((((((((((t21912_p = text_a[text_o + next]) == 33) || (t21912_p == 43)) || (t21912_p == 44)) || (t21912_p == 47)) || (t21912_p == 62)) || (t21912_p == 64)) || (t21912_p == 126)) || (t21912_p == 59)) || (t21912_p == 123)) || (t21912_p == 125))) {
				continue;
			}
			(builder..writeCharCode(32));
		}
	}

	static bool isWhitespace(int c) {
		return ((((c == 32) || (c == 9)) || (c == 10)) || (c == 13)) || (c == 12);
	}

	static bool isIdentifier(Uint16List text_a, int text_o, int text_n) {
		if ((((text_n == 0) || CharSpan.isText(text_a, text_o, text_n, "-")) || CharIsAscii.isAsciiDigit(text_a[text_o])) || ((text_a[text_o] == 45) && CharIsAscii.isAsciiDigit(text_a[text_o + 1]))) {
			return false;
		}
		Uint16List t21913_a = text_a;
		int t21914_o = text_o;
		int t21915_n = text_n;
		for (int t21916_i = 0; t21916_i < t21915_n; t21916_i++) {
			int c = t21913_a[t21914_o + t21916_i];
			{
				if (!CssText.isNameChar(c)) {
					return false;
				}
			}
		}
		return true;
	}

	static bool isOneOfIgnoreCase(Uint16List text_a, int text_o, int text_n, List<String?> names) {
		List<String?> t21917_a = names;
		int t21918_o = 0;
		int t21919_n = names.length;
		for (int t21920_i = 0; t21920_i < t21919_n; t21920_i++) {
			String name = t21917_a[t21918_o + t21920_i]!;
			{
				if (CharSpan.sequenceEqualIgnoreCase(text_a, text_o, text_n, chars(name), 0, name.length)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool isNameChar(int c) {
		return (CharIsAscii.isAsciiLetterOrDigit(c) || ((c == 45) || (c == 95))) || (((c > 127) && (!CharIsWhiteSpace.isWhiteSpace(c))) && (!CharCategory.isControl(c)));
	}

	static String number(double value) {
		return (value == 0.0) ? "0" : StringReplace.replaceStringCharChar(DoubleFormat.general(value, 6), 69, 101);
	}
}
