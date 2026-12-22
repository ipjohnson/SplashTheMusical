// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CoseRandom {
	late final double Function() _mathRandom;
	int seed = 0;
	int mathRandomCalls = 0;

	CoseRandom(int seed, double Function()? mathRandom) {
		this.seed = seed;
		this._mathRandom = mathRandom ?? CoseRandom.mulberry32(1);
	}

	static double Function() mulberry32(int seed) {
		int state = seed;
		return () {
			state = (state + 1831565813).toSigned(32);
			int t = ((((state ^ (((state.toUnsigned(32)) >> 15).toSigned(32))).toUnsigned(32)) * ((1 | state).toUnsigned(32))).toUnsigned(32)).toSigned(32);
			t = ((t + (((((t ^ (((t.toUnsigned(32)) >> 7).toSigned(32))).toUnsigned(32)) * ((61 | t).toUnsigned(32))).toUnsigned(32)).toSigned(32))).toSigned(32)) ^ t;
			return (((t ^ (((t.toUnsigned(32)) >> 14).toSigned(32))).toUnsigned(32)).toDouble()) / 4294967296.0;
		};
	}

	double nextDouble(bool nodeMath) {
		double x = (nodeMath ? JsMath.sin(this.seed.toDouble()) : JsMath.chromiumSin(this.seed.toDouble())) * 10000.0;
		this.seed++;
		return x - x.floorToDouble();
	}

	double mathRandom() {
		this.mathRandomCalls++;
		return this._mathRandom();
	}
}
