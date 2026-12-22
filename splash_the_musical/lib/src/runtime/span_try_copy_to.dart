// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class SpanTryCopyTo {

	static bool tryCopyToIntSpanIntSpan(Int32List source_a, int source_o, int source_n, Int32List destination_a, int destination_o, int destination_n) {
		if (source_n > destination_n) {
			return false;
		}
		destination_a.setRange(destination_o, destination_o + source_n, source_a, source_o);
		return true;
	}

	static bool tryCopyToDoubleSpanDoubleSpan(Float64List source_a, int source_o, int source_n, Float64List destination_a, int destination_o, int destination_n) {
		if (source_n > destination_n) {
			return false;
		}
		destination_a.setRange(destination_o, destination_o + source_n, source_a, source_o);
		return true;
	}

	static bool tryCopyToCharSpanCharSpan(Uint16List source_a, int source_o, int source_n, Uint16List destination_a, int destination_o, int destination_n) {
		if (source_n > destination_n) {
			return false;
		}
		destination_a.setRange(destination_o, destination_o + source_n, source_a, source_o);
		return true;
	}
}
