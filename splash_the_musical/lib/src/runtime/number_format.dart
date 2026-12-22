// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class NumberFormat {

	static bool tryFormatIntCharSpanOutInt(int value, Uint16List destination_a, int destination_o, int destination_n, Int32List charsWritten) {
		int count = (value < 0) ? 1 : 0;
		int rest = value;
		do {
			count++;
			rest = rest ~/ 10;
		} while (rest != 0);
		if (count > destination_n) {
			charsWritten[0] = 0;
			return false;
		}
		if (value < 0) {
			destination_a[destination_o] = 45;
		}
		rest = value;
		int at = count - 1;
		do {
			int digit = rest.remainder(10);
			destination_a[destination_o + at] = (48 + ((digit < 0) ? (-digit) : digit)) & 0xFFFF;
			at--;
			rest = rest ~/ 10;
		} while (rest != 0);
		charsWritten[0] = count;
		return true;
	}

	static bool tryFormatUInt(int value, Uint16List destination_a, int destination_o, int destination_n, Int32List charsWritten) {
		int count = 0;
		int rest = value;
		do {
			count++;
			rest = rest ~/ 10;
		} while (rest != 0);
		if (count > destination_n) {
			charsWritten[0] = 0;
			return false;
		}
		rest = value;
		for (int at = count - 1; at >= 0; at--) {
			destination_a[destination_o + at] = (48 + ((rest.remainder(10)).toSigned(32))) & 0xFFFF;
			rest = rest ~/ 10;
		}
		charsWritten[0] = count;
		return true;
	}

	static bool tryFormatLongCharSpanOutInt(int value, Uint16List destination_a, int destination_o, int destination_n, Int32List charsWritten) {
		int count = (value < 0) ? 1 : 0;
		int rest = value;
		do {
			count++;
			rest = rest ~/ 10;
		} while (rest != 0);
		if (count > destination_n) {
			charsWritten[0] = 0;
			return false;
		}
		if (value < 0) {
			destination_a[destination_o] = 45;
		}
		rest = value;
		int at = count - 1;
		do {
			int digit = (rest.remainder(10)).toSigned(32);
			destination_a[destination_o + at] = (48 + ((digit < 0) ? (-digit) : digit)) & 0xFFFF;
			at--;
			rest = rest ~/ 10;
		} while (rest != 0);
		charsWritten[0] = count;
		return true;
	}

	static String toDecimal(int value, int digits) {
		String text = (value < 0) ? ((value == (-2147483648)) ? "2147483648" : (-value).toString()) : value.toString();
		while (text.length < digits) {
			text = "0${text}";
		}
		return (value < 0) ? "-${text}" : text;
	}

	static String toHex(int value, int digits, bool upper) {
		return NumberFormat.toHexUInt(value.toUnsigned(32), digits, upper);
	}

	static String toHexUInt(int value, int digits, bool upper) {
		String letters = upper ? "0123456789ABCDEF" : "0123456789abcdef";
		String text = "";
		int rest = value;
		do {
			text = "${String.fromCharCode(letters.codeUnitAt((rest & 15).toSigned(32)))}${text}";
			rest = rest >> 4;
		} while (rest != 0);
		while (text.length < digits) {
			text = "0${text}";
		}
		return text;
	}

	static String toGrouped(int value) {
		String text = "";
		int rest = value;
		int count = 0;
		do {
			if ((count > 0) && ((count.remainder(3)) == 0)) {
				text = ",${text}";
			}
			int digit = (rest.remainder(10)).toSigned(32);
			text = "${String.fromCharCode((48 + ((digit < 0) ? (-digit) : digit)) & 0xFFFF)}${text}";
			rest = rest ~/ 10;
			count++;
		} while (rest != 0);
		return (value < 0) ? "-${text}" : text;
	}
}
