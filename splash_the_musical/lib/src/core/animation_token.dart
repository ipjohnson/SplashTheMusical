// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationToken {
	late String text;
	int? role = null;

	AnimationToken(String Text, int? Role) {
		this.text = Text;
		this.role = Role;
	}

	AnimationToken._copy(AnimationToken other) {
		this.text = other.text;
		this.role = other.role;
	}

	AnimationToken copy() {
		return AnimationToken._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationToken && this.text == other.text && this.role == other.role;
	}

	@override
	int get hashCode => Object.hash(this.text, this.role);
}
