// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseModelBuilderNoteDraft {
	int target = 0;
	late UsecaseText text;

	UsecaseModelBuilderNoteDraft.ofIntUsecaseText(int Target, UsecaseText Text) {
		this.target = Target;
		this.text = Text;
	}

	UsecaseModelBuilderNoteDraft();

	UsecaseModelBuilderNoteDraft._copy(UsecaseModelBuilderNoteDraft other) {
		this.target = other.target;
		this.text = other.text;
	}

	UsecaseModelBuilderNoteDraft copy() {
		return UsecaseModelBuilderNoteDraft._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseModelBuilderNoteDraft && this.target == other.target && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.target, this.text);
}
