// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationMeter extends AnimationValue {
	int value = 0;
	int slots = 0;

	AnimationMeter(int Value, int Slots) {
		this.value = Value;
		this.slots = Slots;
	}

	AnimationMeter._copy(AnimationMeter other) : super._copy(other) {
		this.value = other.value;
		this.slots = other.slots;
	}

	AnimationMeter copy() {
		return AnimationMeter._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return super == other && other is AnimationMeter && this.value == other.value && this.slots == other.slots;
	}

	@override
	int get hashCode => Object.hash(super.hashCode, this.value, this.slots);
}
