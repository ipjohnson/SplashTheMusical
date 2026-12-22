// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class JsNumberParse {
	static final Float64List PowersOfTen = Float64List.fromList([1.0, 10.0, 100.0, 1000.0, 10000.0, 100000.0, 1000000.0, 10000000.0, 100000000.0, 1000000000.0, 10000000000.0, 100000000000.0, 1000000000000.0, 10000000000000.0, 100000000000000.0, 1000000000000000.0, 10000000000000000.0, 1E+17, 1E+18, 1E+19, 1E+20, 1E+21, 1E+22]);

	static bool tryExact(Uint16List text_a, int text_o, int text_n, Float64List value) {
		value[0] = 0.0;
		int at = 0;
		bool negative = false;
		int t18915_p = 0;
		if ((at < text_n) && (((t18915_p = text_a[text_o + at]) == 45) || (t18915_p == 43))) {
			negative = text_a[text_o + at] == 45;
			at++;
		}
		int digits = 0;
		int count = 0;
		int scale = 0;
		bool point = false;
		for (; at < text_n; at++) {
			int c = text_a[text_o + at];
			if (CharIsAscii.isAsciiDigit(c)) {
				if ((digits ^ (-9223372036854775807 - 1)) > (900719925474098 ^ (-9223372036854775807 - 1))) {
					return false;
				}
				digits = (digits * 10) + ((c - 48).toUnsigned(32));
				count++;
				if (point) {
					scale--;
				}
			} else if ((c == 46) && (!point)) {
				point = true;
			} else {
				break;
			}
		}
		if (count == 0) {
			return false;
		}
		int t18916_p = 0;
		if ((at < text_n) && (((t18916_p = text_a[text_o + at]) == 101) || (t18916_p == 69))) {
			at++;
			bool exponentNegative = false;
			int t18917_p = 0;
			if ((at < text_n) && (((t18917_p = text_a[text_o + at]) == 45) || (t18917_p == 43))) {
				exponentNegative = text_a[text_o + at] == 45;
				at++;
			}
			int exponent = 0;
			int exponentDigits = 0;
			for (; (at < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + at]); at++) {
				if (exponent > 1000) {
					return false;
				}
				exponent = (exponent * 10) + (text_a[text_o + at] - 48);
				exponentDigits++;
			}
			if (exponentDigits == 0) {
				return false;
			}
			scale += exponentNegative ? (-exponent) : exponent;
		}
		if (((at != text_n) || (scale < (-22))) || (scale > 22)) {
			return false;
		}
		double magnitude = (scale >= 0) ? ((BigInt.from(digits).toUnsigned(64).toDouble()) * JsNumberParse.PowersOfTen[scale]) : ((BigInt.from(digits).toUnsigned(64).toDouble()) / JsNumberParse.PowersOfTen[-scale]);
		value[0] = negative ? (-magnitude) : magnitude;
		return true;
	}
}
