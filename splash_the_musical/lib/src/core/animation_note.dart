// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationNote extends AnimationValue {
	late String text;
	int? role = null;

	AnimationNote(String Text, int? Role) {
		this.text = Text;
		this.role = Role;
	}

	AnimationNote._copy(AnimationNote other) : super._copy(other) {
		this.text = other.text;
		this.role = other.role;
	}

	AnimationNote copy() {
		return AnimationNote._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return super == other && other is AnimationNote && this.text == other.text && this.role == other.role;
	}

	@override
	int get hashCode => Object.hash(super.hashCode, this.text, this.role);
}
