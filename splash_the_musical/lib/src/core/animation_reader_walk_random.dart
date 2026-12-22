// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderWalkRandom {
	int _state = 0;
	double _pair = 0.0;

	AnimationReaderWalkRandom.ofUInt(int seed) {
		this._state = (seed * 2654435769) + 2135587861;
	}

	AnimationReaderWalkRandom();

	AnimationReaderWalkRandom._copy(AnimationReaderWalkRandom other) {
		this._state = other._state;
		this._pair = other._pair;
	}

	AnimationReaderWalkRandom copy() {
		return AnimationReaderWalkRandom._copy(this);
	}

	double gap(int index, int count) {
		if ((index.remainder(2)) == 1) {
			return 0.18 - this._pair;
		}
		if ((index + 1) >= count) {
			return 0.18;
		}
		double spread = MathRound.roundDoubleInt(this.next() * 0.08, 3);
		this._pair = (this.next() < 0.5) ? spread : (-spread);
		return 0.18 + this._pair;
	}

	double next() {
		this._state = this._state ^ ((this._state << 13).toUnsigned(32));
		this._state = this._state ^ (this._state >> 17);
		this._state = this._state ^ ((this._state << 5).toUnsigned(32));
		return (this._state.toDouble()) / 4294967296.0;
	}
}
