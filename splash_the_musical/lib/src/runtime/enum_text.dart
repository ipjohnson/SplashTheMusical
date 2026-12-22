// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'dart:typed_data';

import 'number_format.dart';

abstract final class EnumText {

	static String name(int value, Int32List values, List<String?> names) {
		for (int i = 0; i < values.length; i++) {
			if (values[i] == value) {
				return names[i]!;
			}
		}
		return NumberFormat.toDecimal(value, 0);
	}

	static String flags(int value, Int32List values, List<String?> names) {
		if (value == 0) {
			return ((values.length > 0) && (values[0] == 0)) ? names[0]! : "0";
		}
		int index = values.length - 1;
		while ((index >= 0) && ((values[index].toUnsigned(32)) > (value.toUnsigned(32)))) {
			index--;
		}
		if ((index >= 0) && (values[index] == value)) {
			return names[index]!;
		}
		int rest = value;
		String text = "";
		for (; index >= 0; index--) {
			int current = values[index];
			if ((index == 0) && (current == 0)) {
				break;
			}
			if ((rest & current) == current) {
				rest &= ~current;
				text = (text.length == 0) ? names[index]! : "${names[index]!}, ${text}";
				if (rest == 0) {
					break;
				}
			}
		}
		return (rest == 0) ? text : NumberFormat.toDecimal(value, 0);
	}
}
