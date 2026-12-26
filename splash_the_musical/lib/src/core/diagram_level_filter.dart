// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DiagramLevelFilter {
	late String name;
	late List<int> rows;

	DiagramLevelFilter(String Name, List<int> Rows) {
		this.name = Name;
		this.rows = Rows;
	}

	DiagramLevelFilter._copy(DiagramLevelFilter other) {
		this.name = other.name;
		this.rows = other.rows;
	}

	DiagramLevelFilter copy() {
		return DiagramLevelFilter._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DiagramLevelFilter && this.name == other.name && this.rows == other.rows;
	}

	@override
	int get hashCode => Object.hash(this.name, this.rows);
}
