// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'string_repeat.dart';

abstract final class StringPad {

	static String padLeftStringInt(String text, int totalWidth) {
		return StringPad.padLeftStringIntChar(text, totalWidth, 32);
	}

	static String padLeftStringIntChar(String text, int totalWidth, int paddingChar) {
		if (totalWidth < 0) {
			throw ArgumentError("Non-negative number required.");
		}
		return (totalWidth <= text.length) ? text : "${StringRepeat.repeat(paddingChar, totalWidth - text.length)}${text}";
	}

	static String padRightStringInt(String text, int totalWidth) {
		return StringPad.padRightStringIntChar(text, totalWidth, 32);
	}

	static String padRightStringIntChar(String text, int totalWidth, int paddingChar) {
		if (totalWidth < 0) {
			throw ArgumentError("Non-negative number required.");
		}
		return (totalWidth <= text.length) ? text : "${text}${StringRepeat.repeat(paddingChar, totalWidth - text.length)}";
	}
}
