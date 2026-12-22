// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class SpanSequence {

	static bool startsWithIntSpanIntSpan(Int32List span_a, int span_o, int span_n, Int32List value_a, int value_o, int value_n) {
		return (value_n <= span_n) && SpanSequence.sameIntSpanIntIntSpan(span_a, span_o, span_n, 0, value_a, value_o, value_n);
	}

	static bool endsWithIntSpanIntSpan(Int32List span_a, int span_o, int span_n, Int32List value_a, int value_o, int value_n) {
		return (value_n <= span_n) && SpanSequence.sameIntSpanIntIntSpan(span_a, span_o, span_n, span_n - value_n, value_a, value_o, value_n);
	}

	static bool sequenceEqualIntSpanIntSpan(Int32List span_a, int span_o, int span_n, Int32List other_a, int other_o, int other_n) {
		return (span_n == other_n) && SpanSequence.sameIntSpanIntIntSpan(span_a, span_o, span_n, 0, other_a, other_o, other_n);
	}

	static bool startsWithDoubleSpanDoubleSpan(Float64List span_a, int span_o, int span_n, Float64List value_a, int value_o, int value_n) {
		return (value_n <= span_n) && SpanSequence.sameDoubleSpanIntDoubleSpan(span_a, span_o, span_n, 0, value_a, value_o, value_n);
	}

	static bool endsWithDoubleSpanDoubleSpan(Float64List span_a, int span_o, int span_n, Float64List value_a, int value_o, int value_n) {
		return (value_n <= span_n) && SpanSequence.sameDoubleSpanIntDoubleSpan(span_a, span_o, span_n, span_n - value_n, value_a, value_o, value_n);
	}

	static bool sequenceEqualDoubleSpanDoubleSpan(Float64List span_a, int span_o, int span_n, Float64List other_a, int other_o, int other_n) {
		return (span_n == other_n) && SpanSequence.sameDoubleSpanIntDoubleSpan(span_a, span_o, span_n, 0, other_a, other_o, other_n);
	}

	static int indexOf(Int32List span_a, int span_o, int span_n, Int32List value_a, int value_o, int value_n) {
		for (int at = 0; at <= (span_n - value_n); at++) {
			if (SpanSequence.sameIntSpanIntIntSpan(span_a, span_o, span_n, at, value_a, value_o, value_n)) {
				return at;
			}
		}
		return -1;
	}

	static bool sameDoubleSpanIntDoubleSpan(Float64List span_a, int span_o, int span_n, int at, Float64List value_a, int value_o, int value_n) {
		for (int i = 0; i < value_n; i++) {
			double a = span_a[span_o + (at + i)];
			double b = value_a[value_o + i];
			if ((a != b) && (!(a.isNaN && b.isNaN))) {
				return false;
			}
		}
		return true;
	}

	static bool sameIntSpanIntIntSpan(Int32List span_a, int span_o, int span_n, int at, Int32List value_a, int value_o, int value_n) {
		for (int i = 0; i < value_n; i++) {
			if (span_a[span_o + (at + i)] != value_a[value_o + i]) {
				return false;
			}
		}
		return true;
	}
}
