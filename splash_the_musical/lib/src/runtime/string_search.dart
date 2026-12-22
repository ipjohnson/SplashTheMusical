// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

abstract final class StringSearch {

	static int indexOfAny(String text, Uint16List anyOf) {
		for (int i = 0; i < text.length; i++) {
			int c = text.codeUnitAt(i);
			for (int j = 0; j < anyOf.length; j++) {
				if (anyOf[j] == c) {
					return i;
				}
			}
		}
		return -1;
	}
}
