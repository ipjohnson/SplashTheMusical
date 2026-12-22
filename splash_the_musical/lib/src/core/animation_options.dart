// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationOptions {
	bool enabled = true;
	bool autoplay = true;
	int onProblem = 0;
	String? ending = null;
	static final AnimationOptions default_ = AnimationOptions();

	AnimationOptions();

	AnimationOptions._copy(AnimationOptions other) {
		this.enabled = other.enabled;
		this.autoplay = other.autoplay;
		this.onProblem = other.onProblem;
		this.ending = other.ending;
	}

	AnimationOptions copy() {
		return AnimationOptions._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationOptions && this.enabled == other.enabled && this.autoplay == other.autoplay && this.onProblem == other.onProblem && this.ending == other.ending;
	}

	@override
	int get hashCode => Object.hash(this.enabled, this.autoplay, this.onProblem, this.ending);
}
