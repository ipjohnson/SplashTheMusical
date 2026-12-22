// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

abstract final class NumberCompare {

	static int compareToIntInt(int value, int other) {
		if (value < other) {
			return -1;
		}
		if (value > other) {
			return 1;
		}
		return 0;
	}

	static int compareToLongLong(int value, int other) {
		if (value < other) {
			return -1;
		}
		if (value > other) {
			return 1;
		}
		return 0;
	}

	static int compareToDoubleDouble(double value, double other) {
		if (value < other) {
			return -1;
		}
		if (value > other) {
			return 1;
		}
		if (value == other) {
			return 0;
		}
		if (value.isNaN) {
			return other.isNaN ? 0 : (-1);
		}
		return 1;
	}
}
