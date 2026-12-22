// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationOn extends AnimationValue {
	static final AnimationOn instance = AnimationOn();

	AnimationOn() {
	}

	AnimationOn._copy(AnimationOn other) : super._copy(other) {
	}

	AnimationOn copy() {
		return AnimationOn._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return super == other && other is AnimationOn;
	}

	@override
	int get hashCode => super.hashCode.hashCode;
}
