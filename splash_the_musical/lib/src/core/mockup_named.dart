// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupNamed {
	late String name;
	int line = 0;
	int column = 0;

	MockupNamed.ofStringIntInt(String Name, int Line, int Column) {
		this.name = Name;
		this.line = Line;
		this.column = Column;
	}

	MockupNamed();

	MockupNamed._copy(MockupNamed other) {
		this.name = other.name;
		this.line = other.line;
		this.column = other.column;
	}

	MockupNamed copy() {
		return MockupNamed._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupNamed && this.name == other.name && this.line == other.line && this.column == other.column;
	}

	@override
	int get hashCode => Object.hash(this.name, this.line, this.column);
}
