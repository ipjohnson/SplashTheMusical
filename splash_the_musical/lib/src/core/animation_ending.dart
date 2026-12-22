// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationEnding {
	String name = "";
	int? role = null;
	TimeSpan begin = TimeSpan();
	DiagramAnimation animation = DiagramAnimation();

	AnimationEnding() {
	}

	AnimationEnding._copy(AnimationEnding other) {
		this.name = other.name;
		this.role = other.role;
		this.begin = other.begin;
		this.animation = other.animation;
	}

	AnimationEnding copy() {
		return AnimationEnding._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationEnding && this.name == other.name && this.role == other.role && this.begin == other.begin && this.animation == other.animation;
	}

	@override
	int get hashCode => Object.hash(this.name, this.role, this.begin, this.animation);
}
