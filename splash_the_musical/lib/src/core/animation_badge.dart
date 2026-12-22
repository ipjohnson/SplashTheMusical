// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationBadge extends AnimationValue {
	late String text;
	int? role = null;

	AnimationBadge(String Text, int? Role) {
		this.text = Text;
		this.role = Role;
	}

	AnimationBadge._copy(AnimationBadge other) : super._copy(other) {
		this.text = other.text;
		this.role = other.role;
	}

	AnimationBadge copy() {
		return AnimationBadge._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return super == other && other is AnimationBadge && this.text == other.text && this.role == other.role;
	}

	@override
	int get hashCode => Object.hash(super.hashCode, this.text, this.role);
}
