// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

abstract final class StringRemove {

	static String removeStringInt(String text, int startIndex) {
		if ((startIndex < 0) || (startIndex > text.length)) {
			throw ArgumentError("startIndex must be less than length of string.");
		}
		return text.substring(0, 0 + startIndex);
	}

	static String removeStringIntInt(String text, int startIndex, int count) {
		if (((startIndex < 0) || (count < 0)) || (count > (text.length - startIndex))) {
			throw ArgumentError("Index and count must refer to a location within the string.");
		}
		return (count == 0) ? text : "${text.substring(0, 0 + startIndex)}${text.substring(startIndex + count)}";
	}
}
