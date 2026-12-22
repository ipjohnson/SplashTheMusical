// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationText extends AnimationValue {
	late String text;

	AnimationText(String Text) {
		this.text = Text;
	}

	AnimationText._copy(AnimationText other) : super._copy(other) {
		this.text = other.text;
	}

	AnimationText copy() {
		return AnimationText._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return super == other && other is AnimationText && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(super.hashCode, this.text);
}
