// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class StringTrim {

	static String trimString(String text) {
		return StringTrim.cut(text, StringTrim.startStringCharArray(text, null), StringTrim.endStringCharArray(text, null));
	}

	static String trimStringChar(String text, int trimChar) {
		return StringTrim.cut(text, StringTrim.startStringChar(text, trimChar), StringTrim.endStringChar(text, trimChar));
	}

	static String trimStringCharArray(String text, Uint16List? trimChars) {
		return StringTrim.cut(text, StringTrim.startStringCharArray(text, trimChars), StringTrim.endStringCharArray(text, trimChars));
	}

	static String trimStringCharSpan(String text, Uint16List trimChars_a, int trimChars_o, int trimChars_n) {
		return StringTrim.trimStringCharArray(text, trimChars_a.sublist(trimChars_o, trimChars_o + trimChars_n));
	}

	static String trimStartString(String text) {
		return StringTrim.cut(text, StringTrim.startStringCharArray(text, null), text.length);
	}

	static String trimStartStringChar(String text, int trimChar) {
		return StringTrim.cut(text, StringTrim.startStringChar(text, trimChar), text.length);
	}

	static String trimStartStringCharArray(String text, Uint16List? trimChars) {
		return StringTrim.cut(text, StringTrim.startStringCharArray(text, trimChars), text.length);
	}

	static String trimStartStringCharSpan(String text, Uint16List trimChars_a, int trimChars_o, int trimChars_n) {
		return StringTrim.trimStartStringCharArray(text, trimChars_a.sublist(trimChars_o, trimChars_o + trimChars_n));
	}

	static String trimEndString(String text) {
		return StringTrim.cut(text, 0, StringTrim.endStringCharArray(text, null));
	}

	static String trimEndStringChar(String text, int trimChar) {
		return StringTrim.cut(text, 0, StringTrim.endStringChar(text, trimChar));
	}

	static String trimEndStringCharArray(String text, Uint16List? trimChars) {
		return StringTrim.cut(text, 0, StringTrim.endStringCharArray(text, trimChars));
	}

	static String trimEndStringCharSpan(String text, Uint16List trimChars_a, int trimChars_o, int trimChars_n) {
		return StringTrim.trimEndStringCharArray(text, trimChars_a.sublist(trimChars_o, trimChars_o + trimChars_n));
	}

	static String cut(String text, int start, int end) {
		if ((start == 0) && (end == text.length)) {
			return text;
		}
		String t22133_c;
		if (end <= start) {
			t22133_c = "";
		} else {
			int t22132_b = end - start;
			t22133_c = text.substring(start, start + t22132_b);
		}
		return t22133_c;
	}

	static int startStringCharArray(String text, Uint16List? trimChars) {
		int start = 0;
		while ((start < text.length) && StringTrim.isTrimmed(text.codeUnitAt(start), trimChars)) {
			start++;
		}
		return start;
	}

	static int endStringCharArray(String text, Uint16List? trimChars) {
		int end = text.length;
		while ((end > 0) && StringTrim.isTrimmed(text.codeUnitAt(end - 1), trimChars)) {
			end--;
		}
		return end;
	}

	static int startStringChar(String text, int trimChar) {
		int start = 0;
		while ((start < text.length) && (text.codeUnitAt(start) == trimChar)) {
			start++;
		}
		return start;
	}

	static int endStringChar(String text, int trimChar) {
		int end = text.length;
		while ((end > 0) && (text.codeUnitAt(end - 1) == trimChar)) {
			end--;
		}
		return end;
	}

	static bool isTrimmed(int c, Uint16List? trimChars) {
		if ((trimChars == null) || (trimChars!.length == 0)) {
			return StringTrim.isWhiteSpace(c);
		}
		for (int i = 0; i < trimChars!.length; i++) {
			if (trimChars![i] == c) {
				return true;
			}
		}
		return false;
	}

	static bool isWhiteSpace(int c) {
		return ((((((((((c == 32) || ((c >= 9) && (c <= 13))) || (c == 133)) || (c == 160)) || (c == 5760)) || ((c >= 8192) && (c <= 8202))) || (c == 8232)) || (c == 8233)) || (c == 8239)) || (c == 8287)) || (c == 12288);
	}
}
