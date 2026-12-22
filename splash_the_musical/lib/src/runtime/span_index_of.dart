// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class SpanIndexOf {

	static int indexOfIntSpanInt(Int32List span_a, int span_o, int span_n, int value) {
		for (int i = 0; i < span_n; i++) {
			if (span_a[span_o + i] == value) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfAnyIntSpanIntInt(Int32List span_a, int span_o, int span_n, int first, int second) {
		for (int i = 0; i < span_n; i++) {
			if ((span_a[span_o + i] == first) || (span_a[span_o + i] == second)) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfAnyIntSpanIntIntInt(Int32List span_a, int span_o, int span_n, int first, int second, int third) {
		for (int i = 0; i < span_n; i++) {
			if (((span_a[span_o + i] == first) || (span_a[span_o + i] == second)) || (span_a[span_o + i] == third)) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfDoubleSpanDouble(Float64List span_a, int span_o, int span_n, double value) {
		for (int i = 0; i < span_n; i++) {
			double a = span_a[span_o + i];
			if ((a == value) || (a.isNaN && value.isNaN)) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfCharSpanChar(Uint16List span_a, int span_o, int span_n, int value) {
		for (int i = 0; i < span_n; i++) {
			if (span_a[span_o + i] == value) {
				return i;
			}
		}
		return -1;
	}

	static int indexOfStringSpanString(List<String?> span_a, int span_o, int span_n, String value) {
		for (int i = 0; i < span_n; i++) {
			if (span_a[span_o + i]! == value) {
				return i;
			}
		}
		return -1;
	}
}
