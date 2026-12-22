// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ScreenStateDraft {
	late String name;
	late ScopeElement frame;
	late List<ScopeElement> elements;

	ScreenStateDraft(String Name, ScopeElement Frame, List<ScopeElement> Elements) {
		this.name = Name;
		this.frame = Frame;
		this.elements = Elements;
	}

	ScreenStateDraft._copy(ScreenStateDraft other) {
		this.name = other.name;
		this.frame = other.frame;
		this.elements = other.elements;
	}

	ScreenStateDraft copy() {
		return ScreenStateDraft._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ScreenStateDraft && this.name == other.name && this.frame == other.frame && this.elements == other.elements;
	}

	@override
	int get hashCode => Object.hash(this.name, this.frame, this.elements);
}
