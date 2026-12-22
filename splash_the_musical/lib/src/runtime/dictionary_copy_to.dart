// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

abstract final class DictionaryCopyTo {

	static void check(int length, int index, int count) {
		if ((index < 0) || (index > length)) {
			throw ArgumentError("ArgumentOutOfRangeException: index");
		}
		if ((length - index) < count) {
			throw ArgumentError("The array from the index has no room for every element of the collection.");
		}
	}
}
