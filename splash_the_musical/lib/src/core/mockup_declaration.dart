// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupDeclaration {
	late String property;
	late String value;
	int line = 0;
	int column = 0;
	int length = 0;
	String? file = null;

	MockupDeclaration(String Property, String Value, int Line, int Column, int Length) {
		this.property = Property;
		this.value = Value;
		this.line = Line;
		this.column = Column;
		this.length = Length;
	}

	MockupDeclaration._copy(MockupDeclaration other) {
		this.property = other.property;
		this.value = other.value;
		this.line = other.line;
		this.column = other.column;
		this.length = other.length;
		this.file = other.file;
	}

	MockupDeclaration copy() {
		return MockupDeclaration._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupDeclaration && this.property == other.property && this.value == other.value && this.line == other.line && this.column == other.column && this.length == other.length && this.file == other.file;
	}

	@override
	int get hashCode => Object.hash(this.property, this.value, this.line, this.column, this.length, this.file);

	MockupDeclaration in_(String file) {
		MockupDeclaration t19580_new = MockupDeclaration(this.property, this.value, this.line, this.column, this.length);
		t19580_new.file = file;
		return t19580_new;
	}
}
