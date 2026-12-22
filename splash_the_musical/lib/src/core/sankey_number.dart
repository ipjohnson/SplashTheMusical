// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SankeyNumber {

	static double parseFloat(Uint16List text_a, int text_o, int text_n) {
		int at = 0;
		while ((at < text_n) && PreambleParser.isSpace(text_a[text_o + at])) {
			at++;
		}
		int t14463_o = text_o + at;
		int t14464_n = text_n - at;
		text_a = text_a;
		text_o = t14463_o;
		text_n = t14464_n;
		Int32List end = Int32List(1);
		end[0] = 0;
		bool negative = false;
		int t14465_p = 0;
		if ((end[0] < text_n) && (((t14465_p = text_a[text_o + end[0]]) == 43) || (t14465_p == 45))) {
			negative = text_a[text_o + end[0]] == 45;
			end[0]++;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o + end[0], text_n - end[0], chars("Infinity"), 0, 8)) {
			return negative ? double.negativeInfinity : double.infinity;
		}
		int digits = SankeyNumber.digits(text_a, text_o, text_n, end);
		if ((end[0] < text_n) && (text_a[text_o + end[0]] == 46)) {
			int point = end[0];
			end[0]++;
			digits += SankeyNumber.digits(text_a, text_o, text_n, end);
			if (digits == 0) {
				end[0] = point;
			}
		}
		if (digits == 0) {
			return double.nan;
		}
		int t14466_p = 0;
		if ((end[0] < text_n) && (((t14466_p = text_a[text_o + end[0]]) == 101) || (t14466_p == 69))) {
			Int32List exponent = Int32List(1);
			exponent[0] = end[0] + 1;
			int t14467_p = 0;
			if ((exponent[0] < text_n) && (((t14467_p = text_a[text_o + exponent[0]]) == 43) || (t14467_p == 45))) {
				exponent[0]++;
			}
			if (SankeyNumber.digits(text_a, text_o, text_n, exponent) > 0) {
				end[0] = exponent[0];
			}
		}
		return doubleParseSpan(text_a, text_o, end[0], 167);
	}

	static String format(double value) {
		return ((value == 0.0) && DoubleTests.isNegative(value)) ? "-0" : JsNumber.toString_(value);
	}

	static int digits(Uint16List text_a, int text_o, int text_n, Int32List at) {
		int start = at[0];
		while ((at[0] < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + at[0]])) {
			at[0]++;
		}
		return at[0] - start;
	}
}
