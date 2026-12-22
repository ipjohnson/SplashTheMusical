// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

abstract final class MathRound {

	static double roundDouble(double a) {
		if (!(a.abs() < 4503599627370496.0)) {
			return a;
		}
		double floor = a.floorToDouble();
		double fraction = a - floor;
		double rounded = ((fraction < 0.5) || ((fraction == 0.5) && ((floor.remainder(2.0)) == 0.0))) ? floor : (floor + 1.0);
		if ((rounded == 0.0) && (a < 0.0)) {
			return -rounded;
		}
		return rounded;
	}

	static double roundDoubleInt(double value, int digits) {
		return MathRound.roundIn(value, digits, 0);
	}

	static double roundIn(double value, int digits, int mode) {
		if ((digits < 0) || (digits > 15)) {
			throw ArgumentError("ArgumentOutOfRangeException: digits");
		}
		if (!(value.abs() < 10000000000000000.0)) {
			return value;
		}
		if ((mode < 0) || (mode > 4)) {
			throw ArgumentError("ArgumentException: The value is not a valid MidpointRounding.");
		}
		double power = 1.0;
		for (int i = 0; i < digits; i++) {
			power *= 10.0;
		}
		double scaled = value * power;
		if (mode == 0) {
			scaled = MathRound.roundDouble(scaled);
		} else if (mode == 1) {
			scaled = (scaled + (((scaled < 0.0) || ((scaled == 0.0) && ((1.0 / scaled) < 0.0))) ? (-0.49999999999999994) : 0.49999999999999994)).truncateToDouble();
		} else if (mode == 2) {
			scaled = scaled.truncateToDouble();
		} else if (mode == 3) {
			scaled = scaled.floorToDouble();
		} else {
			scaled = scaled.ceilToDouble();
		}
		return scaled / power;
	}
}
