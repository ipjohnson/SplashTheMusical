// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class Base64 {

	static Int32List fromBase64String(String s) {
		if (s == null) {
			throw ArgumentError("ArgumentNullException: s");
		}
		Uint16List chars_ = Uint16List(s.length);
		int count = 0;
		String t22080_l = s;
		int t22081_n = t22080_l.length;
		for (int t22082_i = 0; t22082_i < t22081_n; t22082_i++) {
			int c = t22080_l.codeUnitAt(t22082_i);
			{
				if ((((c != 32) && (c != 9)) && (c != 13)) && (c != 10)) {
					chars_[count++] = c;
				}
			}
		}
		if ((count.remainder(4)) != 0) {
			throw FormatException("The input is not a valid Base-64 string as it contains a non-base 64 character, more than two padding characters, or an illegal character among the padding characters.");
		}
		int padding = 0;
		if ((count > 0) && (chars_[count - 1] == 61)) {
			padding = (chars_[count - 2] == 61) ? 2 : 1;
		}
		Int32List bytes = Int32List(((count ~/ 4) * 3) - padding);
		int at = 0;
		for (int i = 0; i < count; i += 4) {
			bool last = (i + 4) == count;
			int a = Base64.sextet(chars_[i]);
			int b = Base64.sextet(chars_[i + 1]);
			int c = (last && (padding == 2)) ? 0 : Base64.sextet(chars_[i + 2]);
			int d = (last && (padding >= 1)) ? 0 : Base64.sextet(chars_[i + 3]);
			bytes[at++] = ((a << 2) | (b >> 4)) & 0xFF;
			if ((!last) || (padding < 2)) {
				bytes[at++] = (((b << 4) | (c >> 2)) & 255) & 0xFF;
			}
			if ((!last) || (padding < 1)) {
				bytes[at++] = (((c << 6) | d) & 255) & 0xFF;
			}
		}
		return bytes;
	}

	static int sextet(int c) {
		if ((c >= 65) && (c <= 90)) {
			return c - 65;
		}
		if ((c >= 97) && (c <= 122)) {
			return (c - 97) + 26;
		}
		if ((c >= 48) && (c <= 57)) {
			return (c - 48) + 52;
		}
		if (c == 43) {
			return 62;
		}
		if (c == 47) {
			return 63;
		}
		throw FormatException("The input is not a valid Base-64 string as it contains a non-base 64 character, more than two padding characters, or an illegal character among the padding characters.");
	}
}
