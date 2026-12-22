// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

abstract final class ArrayPool {

	static int rentLength(int minimumLength) {
		if (minimumLength < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: minimumLength");
		}
		if (minimumLength == 0) {
			return 0;
		}
		int size = 16;
		while ((size < minimumLength) && (size < 1073741824)) {
			size *= 2;
		}
		return (size >= minimumLength) ? size : minimumLength;
	}
}
