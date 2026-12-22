// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlSent {
	late String number;
	late String from;
	late String to;
	late String label;
	bool occurs = false;

	ZenUmlSent(String Number, String From, String To, String Label, bool Occurs) {
		this.number = Number;
		this.from = From;
		this.to = To;
		this.label = Label;
		this.occurs = Occurs;
	}

	ZenUmlSent._copy(ZenUmlSent other) {
		this.number = other.number;
		this.from = other.from;
		this.to = other.to;
		this.label = other.label;
		this.occurs = other.occurs;
	}

	ZenUmlSent copy() {
		return ZenUmlSent._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlSent && this.number == other.number && this.from == other.from && this.to == other.to && this.label == other.label && this.occurs == other.occurs;
	}

	@override
	int get hashCode => Object.hash(this.number, this.from, this.to, this.label, this.occurs);
}
