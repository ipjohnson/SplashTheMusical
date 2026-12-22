// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderKeyDraft {
	AnimationReaderTimeRef at = AnimationReaderTimeRef();
	late final AnimationValue value;
	AnimationEase ease = AnimationEase();
	TimeSpan time = TimeSpan();
	bool dropped = false;

	AnimationReaderKeyDraft(AnimationReaderTimeRef at, AnimationValue value, AnimationEase ease) {
		this.at = at;
		this.value = value;
		this.ease = ease;
	}
}
