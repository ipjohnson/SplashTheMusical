// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

import 'string_chars.dart';

abstract final class IntParse {

	static int parseString(String s) {
		if (s == null) {
			throw ArgumentError("ArgumentNullException: s");
		}
		Int32List value = Int32List(1);
		int outcome = IntParse.scan(s, value);
		if (outcome == 1) {
			throw FormatException("The input string was not in a correct format.");
		}
		if (outcome == 2) {
			throw Exception("OverflowException: Value was either too large or too small for an Int32.");
		}
		return value[0];
	}

	static bool tryParseStringOutInt(String? s, Int32List result) {
		if (s == null) {
			result[0] = 0;
			return false;
		}
		return IntParse.scan(s!, result) == 0;
	}

	static int parseStringInt(String s, int styles) {
		if (s == null) {
			throw ArgumentError("ArgumentNullException: s");
		}
		return IntParse.parseCharSpanInt(chars(s), 0, s.length, styles);
	}

	static int parseCharSpanInt(Uint16List s_a, int s_o, int s_n, int styles) {
		List<int> magnitude = List<int>.filled(1, 0);
		List<bool> negative = List<bool>.filled(1, false);
		int outcome = IntParse.scanSpan(s_a, s_o, s_n, styles, true, magnitude, negative);
		if (outcome == 1) {
			throw FormatException("The input string was not in a correct format.");
		}
		if (outcome == 2) {
			throw Exception("OverflowException: Value was either too large or too small for an Int32.");
		}
		return IntParse.toInt(magnitude[0], negative[0], styles);
	}

	static bool tryParseStringIntOutInt(String? s, int styles, Int32List result) {
		if (s == null) {
			result[0] = 0;
			return false;
		}
		return IntParse.tryParseCharSpanIntOutInt(chars(s!), 0, s!.length, styles, result);
	}

	static bool tryParseCharSpanIntOutInt(Uint16List s_a, int s_o, int s_n, int styles, Int32List result) {
		List<int> magnitude = List<int>.filled(1, 0);
		List<bool> negative = List<bool>.filled(1, false);
		if (IntParse.scanSpan(s_a, s_o, s_n, styles, true, magnitude, negative) != 0) {
			result[0] = 0;
			return false;
		}
		result[0] = IntParse.toInt(magnitude[0], negative[0], styles);
		return true;
	}

	static int parseUIntStringInt(String s, int styles) {
		if (s == null) {
			throw ArgumentError("ArgumentNullException: s");
		}
		return IntParse.parseUIntCharSpanInt(chars(s), 0, s.length, styles);
	}

	static int parseUIntCharSpanInt(Uint16List s_a, int s_o, int s_n, int styles) {
		List<int> magnitude = List<int>.filled(1, 0);
		int outcome = IntParse.scanSpan(s_a, s_o, s_n, styles, false, magnitude, List<bool>.filled(1, false));
		if (outcome == 1) {
			throw FormatException("The input string was not in a correct format.");
		}
		if (outcome == 2) {
			throw Exception("OverflowException: Value was either too large or too small for a UInt32.");
		}
		return magnitude[0];
	}

	static bool tryParseUIntStringIntOutUInt(String? s, int styles, List<int> result) {
		if (s == null) {
			result[0] = 0;
			return false;
		}
		return IntParse.tryParseUIntCharSpanIntOutUInt(chars(s!), 0, s!.length, styles, result);
	}

	static bool tryParseUIntCharSpanIntOutUInt(Uint16List s_a, int s_o, int s_n, int styles, List<int> result) {
		List<int> magnitude = List<int>.filled(1, 0);
		if (IntParse.scanSpan(s_a, s_o, s_n, styles, false, magnitude, List<bool>.filled(1, false)) != 0) {
			result[0] = 0;
			return false;
		}
		result[0] = magnitude[0];
		return true;
	}

	static int parseUShortStringInt(String s, int styles) {
		if (s == null) {
			throw ArgumentError("ArgumentNullException: s");
		}
		return IntParse.parseUShortCharSpanInt(chars(s), 0, s.length, styles);
	}

	static int parseUShortCharSpanInt(Uint16List s_a, int s_o, int s_n, int styles) {
		List<int> magnitude = List<int>.filled(1, 0);
		int outcome = IntParse.scanSpan(s_a, s_o, s_n, styles, false, magnitude, List<bool>.filled(1, false));
		if (outcome == 1) {
			throw FormatException("The input string was not in a correct format.");
		}
		if ((outcome == 2) || (magnitude[0] > 65535)) {
			throw Exception("OverflowException: Value was either too large or too small for a UInt16.");
		}
		return magnitude[0] & 0xFFFF;
	}

	static bool tryParseUShortStringIntOutUInt16(String? s, int styles, Int32List result) {
		if (s == null) {
			result[0] = 0;
			return false;
		}
		return IntParse.tryParseUShortCharSpanIntOutUInt16(chars(s!), 0, s!.length, styles, result);
	}

	static bool tryParseUShortCharSpanIntOutUInt16(Uint16List s_a, int s_o, int s_n, int styles, Int32List result) {
		List<int> magnitude = List<int>.filled(1, 0);
		if ((IntParse.scanSpan(s_a, s_o, s_n, styles, false, magnitude, List<bool>.filled(1, false)) != 0) || (magnitude[0] > 65535)) {
			result[0] = 0;
			return false;
		}
		result[0] = magnitude[0] & 0xFFFF;
		return true;
	}

	static int toInt(int magnitude, bool negative, int styles) {
		if ((styles & 512) != 0) {
			return magnitude.toSigned(32);
		}
		if (!negative) {
			return magnitude.toSigned(32);
		}
		return (magnitude == 2147483648) ? (-2147483648) : (-(magnitude.toSigned(32)));
	}

	static int scan(String s, Int32List value) {
		value[0] = 0;
		int at = 0;
		int end = s.length;
		while ((at < end) && IntParse.isWhite(s.codeUnitAt(at))) {
			at++;
		}
		bool negative = false;
		if ((at < end) && ((s.codeUnitAt(at) == 45) || (s.codeUnitAt(at) == 43))) {
			negative = s.codeUnitAt(at) == 45;
			at++;
		}
		if ((at == end) || (!IntParse.isDigit(s.codeUnitAt(at)))) {
			return 1;
		}
		int sum = 0;
		bool overflowed = false;
		while ((at < end) && IntParse.isDigit(s.codeUnitAt(at))) {
			int digit = s.codeUnitAt(at) - 48;
			if ((sum < (-214748364)) || ((sum == (-214748364)) && (digit > 8))) {
				overflowed = true;
			} else if (!overflowed) {
				sum = (sum * 10) - digit;
			}
			at++;
		}
		while ((at < end) && IntParse.isWhite(s.codeUnitAt(at))) {
			at++;
		}
		while ((at < end) && (s.codeUnitAt(at) == 0)) {
			at++;
		}
		if (at < end) {
			return 1;
		}
		if ((!negative) && (sum == (-2147483648))) {
			overflowed = true;
		}
		if (overflowed) {
			return 2;
		}
		value[0] = negative ? sum : (-sum);
		return 0;
	}

	static int scanSpan(Uint16List s_a, int s_o, int s_n, int styles, bool signed, List<int> magnitude, List<bool> negative) {
		magnitude[0] = 0;
		negative[0] = false;
		int at = 0;
		int end = s_n;
		if ((styles & 1) != 0) {
			while ((at < end) && IntParse.isWhite(s_a[s_o + at])) {
				at++;
			}
		}
		bool hex = (styles & 512) != 0;
		if ((((!hex) && ((styles & 4) != 0)) && (at < end)) && ((s_a[s_o + at] == 45) || (s_a[s_o + at] == 43))) {
			negative[0] = s_a[s_o + at] == 45;
			at++;
		}
		if ((at == end) || (IntParse.hexDigit(s_a[s_o + at], hex) < 0)) {
			return 1;
		}
		int sum = 0;
		bool overflowed = false;
		int significant = 0;
		while (at < end) {
			int digit = IntParse.hexDigit(s_a[s_o + at], hex);
			if (digit < 0) {
				break;
			}
			if (hex) {
				if ((significant > 0) || (digit > 0)) {
					significant++;
				}
				if (significant > 8) {
					overflowed = true;
				} else {
					sum = ((sum << 4).toUnsigned(32)) | (digit.toUnsigned(32));
				}
			} else if ((sum > 429496729) || ((sum == 429496729) && (digit > 5))) {
				overflowed = true;
			} else if (!overflowed) {
				sum = (sum * 10) + (digit.toUnsigned(32));
			}
			at++;
		}
		if ((at < end) && IntParse.isWhite(s_a[s_o + at])) {
			if ((styles & 2) == 0) {
				return 1;
			}
			while ((at < end) && IntParse.isWhite(s_a[s_o + at])) {
				at++;
			}
		}
		while ((at < end) && (s_a[s_o + at] == 0)) {
			at++;
		}
		if (at < end) {
			return 1;
		}
		if (((!hex) && signed) && (sum > (negative[0] ? 2147483648 : 2147483647))) {
			overflowed = true;
		}
		if ((((!hex) && (!signed)) && negative[0]) && (sum != 0)) {
			overflowed = true;
		}
		if (overflowed) {
			return 2;
		}
		magnitude[0] = sum;
		return 0;
	}

	static int hexDigit(int c, bool hex) {
		if ((c >= 48) && (c <= 57)) {
			return c - 48;
		}
		if (!hex) {
			return -1;
		}
		if ((c >= 97) && (c <= 102)) {
			return (c - 97) + 10;
		}
		if ((c >= 65) && (c <= 70)) {
			return (c - 65) + 10;
		}
		return -1;
	}

	static bool isWhite(int c) {
		return (c == 32) || ((c >= 9) && (c <= 13));
	}

	static bool isDigit(int c) {
		return (c >= 48) && (c <= 57);
	}
}
