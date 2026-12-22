// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlLayoutStepOwnableMessage {
	String? from = null;
	String? to = null;
	late String signature;
	bool creation = false;

	ZenUmlLayoutStepOwnableMessage(String? From, String? To, String Signature, bool Creation) {
		this.from = From;
		this.to = To;
		this.signature = Signature;
		this.creation = Creation;
	}

	ZenUmlLayoutStepOwnableMessage._copy(ZenUmlLayoutStepOwnableMessage other) {
		this.from = other.from;
		this.to = other.to;
		this.signature = other.signature;
		this.creation = other.creation;
	}

	ZenUmlLayoutStepOwnableMessage copy() {
		return ZenUmlLayoutStepOwnableMessage._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlLayoutStepOwnableMessage && this.from == other.from && this.to == other.to && this.signature == other.signature && this.creation == other.creation;
	}

	@override
	int get hashCode => Object.hash(this.from, this.to, this.signature, this.creation);
}
