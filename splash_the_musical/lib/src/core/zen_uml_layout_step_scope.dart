// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlLayoutStepScope {
	String? owner = null;
	String? returnTo = null;
	bool inOccurrence = false;

	ZenUmlLayoutStepScope.ofStringStringBool(String? Owner, String? ReturnTo, bool InOccurrence) {
		this.owner = Owner;
		this.returnTo = ReturnTo;
		this.inOccurrence = InOccurrence;
	}

	ZenUmlLayoutStepScope();

	ZenUmlLayoutStepScope._copy(ZenUmlLayoutStepScope other) {
		this.owner = other.owner;
		this.returnTo = other.returnTo;
		this.inOccurrence = other.inOccurrence;
	}

	ZenUmlLayoutStepScope copy() {
		return ZenUmlLayoutStepScope._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlLayoutStepScope && this.owner == other.owner && this.returnTo == other.returnTo && this.inOccurrence == other.inOccurrence;
	}

	@override
	int get hashCode => Object.hash(this.owner, this.returnTo, this.inOccurrence);
}
