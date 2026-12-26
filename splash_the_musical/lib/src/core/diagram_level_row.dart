// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DiagramLevelRow {
	late String name;
	String? focus = null;

	DiagramLevelRow(String Name, String? Focus) {
		this.name = Name;
		this.focus = Focus;
	}

	DiagramLevelRow._copy(DiagramLevelRow other) {
		this.name = other.name;
		this.focus = other.focus;
	}

	DiagramLevelRow copy() {
		return DiagramLevelRow._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DiagramLevelRow && this.name == other.name && this.focus == other.focus;
	}

	@override
	int get hashCode => Object.hash(this.name, this.focus);
}
