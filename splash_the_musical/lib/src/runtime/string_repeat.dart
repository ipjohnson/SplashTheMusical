// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class StringRepeat {

	static String repeat(int c, int count) {
		if (count < 0) {
			throw ArgumentError("Non-negative number required.");
		}
		Uint16List chars_ = Uint16List(count);
		for (int i = 0; i < count; i++) {
			chars_[i] = c;
		}
		return String.fromCharCodes(chars_, 0, chars_.length);
	}
}
