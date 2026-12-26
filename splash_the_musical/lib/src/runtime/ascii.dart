// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:math' as math;
import 'dart:typed_data';

abstract final class Ascii {

	static bool isValidCharSpan(Uint16List value_a, int value_o, int value_n) {
		Uint16List t23077_a = value_a;
		int t23078_o = value_o;
		int t23079_n = value_n;
		for (int t23080_i = 0; t23080_i < t23079_n; t23080_i++) {
			int c = t23077_a[t23078_o + t23080_i];
			{
				if (c > 127) {
					return false;
				}
			}
		}
		return true;
	}

	static bool isValidByteSpan(Int32List value_a, int value_o, int value_n) {
		Int32List t23081_a = value_a;
		int t23082_o = value_o;
		int t23083_n = value_n;
		for (int t23084_i = 0; t23084_i < t23083_n; t23084_i++) {
			int b = t23081_a[t23082_o + t23084_i];
			{
				if (b > 127) {
					return false;
				}
			}
		}
		return true;
	}

	static bool isValidChar(int value) {
		return value <= 127;
	}

	static bool isValidByte(int value) {
		return value <= 127;
	}

	static int fromUtf16(Uint16List source_a, int source_o, int source_n, Int32List destination_a, int destination_o, int destination_n, Int32List bytesWritten) {
		int count = math.min(source_n, destination_n);
		int i = 0;
		while ((i < count) && (source_a[source_o + i] <= 127)) {
			destination_a[destination_o + i] = source_a[source_o + i] & 0xFF;
			i++;
		}
		bytesWritten[0] = i;
		if (i < count) {
			return 3;
		}
		return (destination_n >= source_n) ? 0 : 1;
	}

	static int toUtf16(Int32List source_a, int source_o, int source_n, Uint16List destination_a, int destination_o, int destination_n, Int32List charsWritten) {
		int count = math.min(source_n, destination_n);
		int i = 0;
		while ((i < count) && (source_a[source_o + i] <= 127)) {
			destination_a[destination_o + i] = source_a[source_o + i] & 0xFFFF;
			i++;
		}
		charsWritten[0] = i;
		if (i < count) {
			return 3;
		}
		return (destination_n >= source_n) ? 0 : 1;
	}

	static bool equalsIgnoreCase(Uint16List left_a, int left_o, int left_n, Uint16List right_a, int right_o, int right_n) {
		if (left_n != right_n) {
			return false;
		}
		for (int i = 0; i < left_n; i++) {
			int a = left_a[left_o + i];
			int b = right_a[right_o + i];
			if ((a > 127) || (b > 127)) {
				return false;
			}
			if ((a != b) && (Ascii.lower(a) != Ascii.lower(b))) {
				return false;
			}
		}
		return true;
	}

	static int lower(int c) {
		return ((c >= 65) && (c <= 90)) ? ((c + 32) & 0xFFFF) : c;
	}
}
