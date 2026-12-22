// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class DoubleFormat {

	static String fixed(double value, int decimals) {
		if (!value.isFinite) {
			return DoubleFormat.special(value);
		}
		Int32List point = Int32List(1);
		String digits = DoubleFormat.exactDigits(value, point);
		digits = DoubleFormat.round(digits, point[0] + decimals, true, point);
		StringBuffer text = StringBuffer();
		if (DoubleFormat.isNegative(value)) {
			(text..writeCharCode(45));
		}
		DoubleFormat.appendInteger(text, digits, point[0]);
		if (decimals > 0) {
			(text..writeCharCode(46));
			for (int i = 0; i < decimals; i++) {
				(text..writeCharCode(DoubleFormat.digitAt(digits, point[0] + i)));
			}
		}
		return text.toString();
	}

	static String places(double value, int places) {
		if (!value.isFinite) {
			return DoubleFormat.special(value);
		}
		Int32List point = Int32List(1);
		String digits = DoubleFormat.exactDigits(value, point);
		digits = DoubleFormat.round(digits, 15, true, point);
		digits = DoubleFormat.round(digits, point[0] + places, false, point);
		StringBuffer text = StringBuffer();
		if (DoubleFormat.isNegative(value)) {
			(text..writeCharCode(45));
		}
		DoubleFormat.appendInteger(text, digits, point[0]);
		if (digits.length > point[0]) {
			(text..writeCharCode(46));
			for (int i = point[0]; i < digits.length; i++) {
				(text..writeCharCode(DoubleFormat.digitAt(digits, i)));
			}
		}
		return text.toString();
	}

	static String general(double value, int precision) {
		if (!value.isFinite) {
			return DoubleFormat.special(value);
		}
		Int32List point = Int32List(1);
		String digits = DoubleFormat.exactDigits(value, point);
		digits = DoubleFormat.round(digits, precision, true, point);
		StringBuffer text = StringBuffer();
		if (DoubleFormat.isNegative(value)) {
			(text..writeCharCode(45));
		}
		if (digits.length == 0) {
			return (text..writeCharCode(48)).toString();
		}
		int exponent = point[0] - 1;
		if ((exponent > (-5)) && (exponent < precision)) {
			DoubleFormat.appendInteger(text, digits, point[0]);
			if (digits.length > point[0]) {
				(text..writeCharCode(46));
				for (int i = point[0]; i < digits.length; i++) {
					(text..writeCharCode(DoubleFormat.digitAt(digits, i)));
				}
			}
			return text.toString();
		}
		(text..writeCharCode(digits.codeUnitAt(0)));
		if (digits.length > 1) {
			((text..writeCharCode(46))..write(digits.substring(1) ?? ""));
		}
		((text..writeCharCode(69))..writeCharCode((exponent < 0) ? 45 : 43));
		int magnitude = (exponent < 0) ? (-exponent) : exponent;
		if (magnitude < 10) {
			(text..writeCharCode(48));
		}
		return (text..write(magnitude)).toString();
	}

	static String special(double value) {
		return value.isNaN ? "NaN" : ((value > 0.0) ? "Infinity" : "-Infinity");
	}

	static bool isNegative(double value) {
		return (value < 0.0) || ((value == 0.0) && ((1.0 / value) < 0.0));
	}

	static int digitAt(String digits, int index) {
		return ((index >= 0) && (index < digits.length)) ? digits.codeUnitAt(index) : 48;
	}

	static void appendInteger(StringBuffer text, String digits, int point) {
		if (point <= 0) {
			(text..writeCharCode(48));
			return;
		}
		for (int i = 0; i < point; i++) {
			(text..writeCharCode(DoubleFormat.digitAt(digits, i)));
		}
	}

	static String exactDigits(double value, Int32List point) {
		double mantissa = (value < 0.0) ? (-value) : value;
		point[0] = 0;
		if (mantissa == 0.0) {
			return "";
		}
		int exponent = 0;
		while (mantissa != mantissa.floorToDouble()) {
			mantissa *= 2.0;
			exponent--;
		}
		while (mantissa >= 9007199254740992.0) {
			mantissa /= 2.0;
			exponent++;
		}
		Int32List limbs = Int32List(200);
		int count = 0;
		while (mantissa > 0.0) {
			double low = mantissa.remainder(10000.0);
			limbs[count] = low.toInt();
			count++;
			mantissa = (mantissa - low) / 10000.0;
		}
		while (exponent > 0) {
			int step = (exponent < 13) ? exponent : 13;
			count = DoubleFormat.multiply(limbs, count, 1 << step);
			exponent -= step;
		}
		int fraction = -exponent;
		while (exponent < 0) {
			int step = ((-exponent) < 6) ? (-exponent) : 6;
			int factor = 1;
			for (int i = 0; i < step; i++) {
				factor *= 5;
			}
			count = DoubleFormat.multiply(limbs, count, factor);
			exponent += step;
		}
		StringBuffer text = StringBuffer();
		(text..write(limbs[count - 1]));
		for (int i = count - 2; i >= 0; i--) {
			int limb = limbs[i];
			((((text..writeCharCode((48 + (limb ~/ 1000)) & 0xFFFF))..writeCharCode((48 + ((limb ~/ 100).remainder(10))) & 0xFFFF))..writeCharCode((48 + ((limb ~/ 10).remainder(10))) & 0xFFFF))..writeCharCode((48 + (limb.remainder(10))) & 0xFFFF));
		}
		String all = text.toString();
		point[0] = all.length - fraction;
		int end = all.length;
		while (all.codeUnitAt(end - 1) == 48) {
			end--;
		}
		return all.substring(0, 0 + end);
	}

	static int multiply(Int32List limbs, int count, int factor) {
		int carry = 0;
		for (int i = 0; i < count; i++) {
			int product = (limbs[i] * factor) + carry;
			limbs[i] = product.remainder(10000);
			carry = product ~/ 10000;
		}
		while (carry > 0) {
			limbs[count] = carry.remainder(10000);
			carry = carry ~/ 10000;
			count++;
		}
		return count;
	}

	static String round(String digits, int keep, bool even, Int32List point) {
		if (keep >= digits.length) {
			return digits;
		}
		if (keep < 0) {
			point[0] = 0;
			return "";
		}
		int next = digits.codeUnitAt(keep);
		bool up = (next > 53) || ((next == 53) && (((!even) || ((keep + 1) < digits.length)) || ((keep > 0) && (((digits.codeUnitAt(keep - 1) - 48).remainder(2)) == 1))));
		Uint16List chars_ = Uint16List(keep);
		for (int i = 0; i < keep; i++) {
			chars_[i] = digits.codeUnitAt(i);
		}
		int at = keep - 1;
		if (up) {
			while ((at >= 0) && (chars_[at] == 57)) {
				at--;
			}
			if (at < 0) {
				point[0]++;
				return "1";
			}
			chars_[at] = (chars_[at] + 1) & 0xFFFF;
		} else {
			while ((at >= 0) && (chars_[at] == 48)) {
				at--;
			}
		}
		if (at < 0) {
			point[0] = 0;
		}
		return String.fromCharCodes(chars_, 0, at + 1);
	}
}
