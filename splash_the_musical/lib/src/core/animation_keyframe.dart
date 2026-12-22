// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationKeyframe {
	late TimeSpan at;
	late AnimationValue value;
	late AnimationEase ease;

	AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan At, AnimationValue Value, AnimationEase Ease) {
		this.at = At;
		this.value = Value;
		this.ease = Ease;
	}

	AnimationKeyframe();

	AnimationKeyframe._copy(AnimationKeyframe other) {
		this.at = other.at;
		this.value = other.value;
		this.ease = other.ease;
	}

	AnimationKeyframe copy() {
		return AnimationKeyframe._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationKeyframe && this.at == other.at && this.value == other.value && this.ease == other.ease;
	}

	@override
	int get hashCode => Object.hash(this.at, this.value, this.ease);
}
