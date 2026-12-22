// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class StringReplace {

	static String replaceStringStringString(String text, String oldValue, String? newValue) {
		if (oldValue.length == 0) {
			throw ArgumentError("String cannot be of zero length.");
		}
		int at = text.indexOf(oldValue);
		if (at < 0) {
			return text;
		}
		StringBuffer replaced = StringBuffer();
		int start = 0;
		while (at >= 0) {
			int t22127_b = at - start;
			(replaced..write(text.substring(start, start + t22127_b) ?? ""));
			(replaced..write(newValue ?? ""));
			start = at + oldValue.length;
			at = text.indexOf(oldValue, start);
		}
		(replaced..write(text.substring(start) ?? ""));
		return replaced.toString();
	}

	static String replaceStringCharChar(String text, int oldChar, int newChar) {
		if ((oldChar == newChar) || (text.indexOf(String.fromCharCode(oldChar)) < 0)) {
			return text;
		}
		Uint16List chars_ = Uint16List(text.length);
		for (int i = 0; i < text.length; i++) {
			int c = text.codeUnitAt(i);
			chars_[i] = (c == oldChar) ? newChar : c;
		}
		return String.fromCharCodes(chars_, 0, chars_.length);
	}
}
