// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

abstract final class CheckedMath {

	static int addIntInt(int a, int b) {
		return CheckedMath.fit((a.toDouble()) + (b.toDouble()));
	}

	static int subtractIntInt(int a, int b) {
		return CheckedMath.fit((a.toDouble()) - (b.toDouble()));
	}

	static int multiply(int a, int b) {
		return CheckedMath.fit((a.toDouble()) * (b.toDouble()));
	}

	static int addLongLong(int a, int b) {
		int sum = a + b;
		if (((a ^ sum) & (b ^ sum)) < 0) {
			throw Exception("OverflowException: Arithmetic operation resulted in an overflow.");
		}
		return sum;
	}

	static int subtractLongLong(int a, int b) {
		int difference = a - b;
		if (((a ^ b) & (a ^ difference)) < 0) {
			throw Exception("OverflowException: Arithmetic operation resulted in an overflow.");
		}
		return difference;
	}

	static int fit(double value) {
		if ((value < (-2147483648.0)) || (value > 2147483647.0)) {
			throw Exception("OverflowException: Arithmetic operation resulted in an overflow.");
		}
		return value.toInt();
	}
}
