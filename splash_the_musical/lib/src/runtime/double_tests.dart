// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

abstract final class DoubleTests {

	static bool isInteger(double d) {
		return d.isFinite && (d == d.floorToDouble());
	}

	static bool isNegative(double d) {
		return ((d < 0.0) || ((d == 0.0) && ((1.0 / d) < 0.0))) || d.isNaN;
	}

	static bool equals(double value, double other) {
		return (value == other) || (value.isNaN && other.isNaN);
	}
}
