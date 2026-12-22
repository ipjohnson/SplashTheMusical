// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

import 'double_parse.dart';

abstract final class DoubleToString {

	static String format(double value) {
		if (value.isNaN) {
			return "NaN";
		}
		if (value == double.infinity) {
			return "Infinity";
		}
		if (value == double.negativeInfinity) {
			return "-Infinity";
		}
		if (value == 0.0) {
			return ((1.0 / value) < 0.0) ? "-0" : "0";
		}
		double magnitude = (value < 0.0) ? (-value) : value;
		return DoubleToString.layout(value < 0.0, magnitude, magnitude.toString());
	}

	static bool tryFormat(double value, Uint16List destination_a, int destination_o, int destination_n, Int32List charsWritten) {
		String text = DoubleToString.format(value);
		if (text.length > destination_n) {
			charsWritten[0] = 0;
			return false;
		}
		for (int i = 0; i < text.length; i++) {
			destination_a[destination_o + i] = text.codeUnitAt(i);
		}
		charsWritten[0] = text.length;
		return true;
	}

	static String layout(bool negative, double magnitude, String shortest) {
		Uint16List digits = Uint16List(shortest.length);
		int count = 0;
		int scale = 0;
		bool point = false;
		int at = 0;
		while (((at < shortest.length) && (shortest.codeUnitAt(at) != 101)) && (shortest.codeUnitAt(at) != 69)) {
			int c = shortest.codeUnitAt(at);
			at++;
			if (c == 46) {
				point = true;
			} else if ((count == 0) && (c == 48)) {
				if (point) {
					scale--;
				}
			} else {
				digits[count] = c;
				count++;
				if (!point) {
					scale++;
				}
			}
		}
		if (at < shortest.length) {
			at++;
			bool minus = shortest.codeUnitAt(at) == 45;
			if ((shortest.codeUnitAt(at) == 45) || (shortest.codeUnitAt(at) == 43)) {
				at++;
			}
			int exponent = 0;
			while (at < shortest.length) {
				exponent = (exponent * 10) + (shortest.codeUnitAt(at) - 48);
				at++;
			}
			scale += minus ? (-exponent) : exponent;
		}
		while (digits[count - 1] == 48) {
			count--;
		}
		if ((count == 2) && (magnitude < 2.2250738585072014E-308)) {
			int lower = digits[0] - 48;
			int nearer = ((digits[1] - 48) < 5) ? lower : (lower + 1);
			int further = (nearer == lower) ? (lower + 1) : lower;
			int one = DoubleToString.readsBack(nearer, scale, magnitude) ? nearer : (DoubleToString.readsBack(further, scale, magnitude) ? further : 0);
			if (one == 10) {
				digits[0] = 49;
				count = 1;
				scale++;
			} else if (one > 0) {
				digits[0] = (48 + one) & 0xFFFF;
				count = 1;
			}
		}
		Uint16List text = Uint16List(32);
		int length = 0;
		if (negative) {
			text[length] = 45;
			length++;
		}
		int most = (count > 17) ? count : 17;
		if ((scale > most) || (scale < (-3))) {
			text[length] = digits[0];
			length++;
			if (count > 1) {
				text[length] = 46;
				length++;
				for (int i = 1; i < count; i++) {
					text[length] = digits[i];
					length++;
				}
			}
			int power = scale - 1;
			text[length] = 69;
			text[length + 1] = (power < 0) ? 45 : 43;
			length += 2;
			if (power < 0) {
				power = -power;
			}
			if (power >= 100) {
				text[length] = (48 + (power ~/ 100)) & 0xFFFF;
				length++;
				power = power.remainder(100);
			}
			text[length] = (48 + (power ~/ 10)) & 0xFFFF;
			text[length + 1] = (48 + (power.remainder(10))) & 0xFFFF;
			length += 2;
			return String.fromCharCodes(text, 0, length);
		}
		if (scale > 0) {
			for (int i = 0; i < scale; i++) {
				text[length] = (i < count) ? digits[i] : 48;
				length++;
			}
		} else {
			text[length] = 48;
			length++;
		}
		int whole = (scale > 0) ? scale : 0;
		if (count > whole) {
			text[length] = 46;
			length++;
			for (int i = scale; i < 0; i++) {
				text[length] = 48;
				length++;
			}
			for (int i = whole; i < count; i++) {
				text[length] = digits[i];
				length++;
			}
		}
		return String.fromCharCodes(text, 0, length);
	}

	static bool readsBack(int digit, int scale, double magnitude) {
		return (doubleParse("${digit}E${scale - 1}", 167)) == magnitude;
	}
}
