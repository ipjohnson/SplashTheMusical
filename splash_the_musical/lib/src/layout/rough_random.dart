// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class RoughRandom {
	double Function()? unseeded = null;
	int seed = 0;

	RoughRandom(int seed, double Function()? unseeded) {
		this.unseeded = unseeded;
		this.seed = seed;
	}

	double next() {
		if (this.seed != 0) {
			this.seed = (48271 * this.seed).toSigned(32);
			return ((this.seed & 2147483647).toDouble()) / 2147483648.0;
		}
		double Function()? random = null;
		return ((random = this.unseeded) != null) ? random!() : (throw StateError("roughjs draws from Math.random when the seed is 0, and RoughOptions.Unseeded is not set."));
	}
}
