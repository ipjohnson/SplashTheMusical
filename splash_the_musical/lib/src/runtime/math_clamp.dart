// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

abstract final class MathClamp {

	static int clampIntIntInt(int value, int min, int max) {
		if (min > max) {
			throw ArgumentError("min is greater than max.");
		}
		if (value < min) {
			return min;
		}
		if (value > max) {
			return max;
		}
		return value;
	}

	static double clampDoubleDoubleDouble(double value, double min, double max) {
		if (min > max) {
			throw ArgumentError("min is greater than max.");
		}
		if (value < min) {
			return min;
		}
		if (value > max) {
			return max;
		}
		return value;
	}
}
