// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationFocus extends AnimationValue {
	bool close = false;
	static final AnimationFocus on = AnimationFocus(false);
	static final AnimationFocus closeIn = AnimationFocus(true);

	AnimationFocus(bool Close) {
		this.close = Close;
	}

	AnimationFocus._copy(AnimationFocus other) : super._copy(other) {
		this.close = other.close;
	}

	AnimationFocus copy() {
		return AnimationFocus._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return super == other && other is AnimationFocus && this.close == other.close;
	}

	@override
	int get hashCode => Object.hash(super.hashCode, this.close);
}
