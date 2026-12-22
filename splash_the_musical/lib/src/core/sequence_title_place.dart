// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceTitlePlace {
	late String text;
	double x = 0.0;

	SequenceTitlePlace(String Text, double X) {
		this.text = Text;
		this.x = X;
	}

	SequenceTitlePlace._copy(SequenceTitlePlace other) {
		this.text = other.text;
		this.x = other.x;
	}

	SequenceTitlePlace copy() {
		return SequenceTitlePlace._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SequenceTitlePlace && this.text == other.text && (this.x == other.x || (this.x.isNaN && other.x.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.text, this.x);
}
