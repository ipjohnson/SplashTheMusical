// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

abstract final class MathScaleB {

	static double scaleB(double x, int n) {
		double y = x;
		if (n > 1023) {
			y *= 8.98846567431158E+307;
			n -= 1023;
			if (n > 1023) {
				y *= 8.98846567431158E+307;
				n -= 1023;
				if (n > 1023) {
					n = 1023;
				}
			}
		} else if (n < (-1022)) {
			y *= 2.004168360008973E-292;
			n += 969;
			if (n < (-1022)) {
				y *= 2.004168360008973E-292;
				n += 969;
				if (n < (-1022)) {
					n = -1022;
				}
			}
		}
		return y * MathScaleB.powerOfTwo(n);
	}

	static double powerOfTwo(int n) {
		double result = 1.0;
		double factor = (n < 0) ? 0.5 : 2.0;
		int rest = (n < 0) ? (-n) : n;
		while (rest > 0) {
			if ((rest & 1) != 0) {
				result *= factor;
			}
			factor *= factor;
			rest >>= 1;
		}
		return result;
	}
}
