// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationDate extends AnimationValue {
	double time = 0.0;

	AnimationDate(double Time) {
		this.time = Time;
	}

	AnimationDate._copy(AnimationDate other) : super._copy(other) {
		this.time = other.time;
	}

	AnimationDate copy() {
		return AnimationDate._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return super == other && other is AnimationDate && (this.time == other.time || (this.time.isNaN && other.time.isNaN));
	}

	@override
	int get hashCode => Object.hash(super.hashCode, this.time);
}
