// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class Mulberry32 {
	int _state = 0;

	Mulberry32(int seed) {
		this._state = seed;
	}

	double next() {
		{
			this._state = (this._state + 1831565813).toUnsigned(32);
			int t = ((this._state ^ (this._state >> 15)) * (1 | this._state)).toUnsigned(32);
			t = ((t + (((t ^ (t >> 7)) * (61 | t)).toUnsigned(32))).toUnsigned(32)) ^ t;
			return ((t ^ (t >> 14)).toDouble()) / 4294967296.0;
		}
	}
}
