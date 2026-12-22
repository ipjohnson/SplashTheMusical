// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseDbNote {
	late String id;
	late String target;
	late UsecaseText label;

	UsecaseDbNote(String Id, String Target, UsecaseText Label) {
		this.id = Id;
		this.target = Target;
		this.label = Label;
	}

	UsecaseDbNote._copy(UsecaseDbNote other) {
		this.id = other.id;
		this.target = other.target;
		this.label = other.label;
	}

	UsecaseDbNote copy() {
		return UsecaseDbNote._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseDbNote && this.id == other.id && this.target == other.target && this.label == other.label;
	}

	@override
	int get hashCode => Object.hash(this.id, this.target, this.label);
}
