// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

abstract final class StringBuilderAppend {

	static StringBuffer append(StringBuffer builder, int value, int repeatCount) {
		if (repeatCount < 0) {
			throw ArgumentError("Count cannot be less than zero.");
		}
		for (int i = 0; i < repeatCount; i++) {
			(builder..writeCharCode(value));
		}
		return builder;
	}
}
