// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class HtmlAttribute {
	late String name;
	late String value;
	int line = 0;
	int column = 0;
	int valueLine = 0;
	int valueColumn = 0;
	bool hasValue = false;
	int valueLength = 0;

	HtmlAttribute(String Name, String Value, int Line, int Column, int ValueLine, int ValueColumn) {
		this.name = Name;
		this.value = Value;
		this.line = Line;
		this.column = Column;
		this.valueLine = ValueLine;
		this.valueColumn = ValueColumn;
	}

	HtmlAttribute._copy(HtmlAttribute other) {
		this.name = other.name;
		this.value = other.value;
		this.line = other.line;
		this.column = other.column;
		this.valueLine = other.valueLine;
		this.valueColumn = other.valueColumn;
		this.hasValue = other.hasValue;
		this.valueLength = other.valueLength;
	}

	HtmlAttribute copy() {
		return HtmlAttribute._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is HtmlAttribute && this.name == other.name && this.value == other.value && this.line == other.line && this.column == other.column && this.valueLine == other.valueLine && this.valueColumn == other.valueColumn && this.hasValue == other.hasValue && this.valueLength == other.valueLength;
	}

	@override
	int get hashCode => Object.hash(this.name, this.value, this.line, this.column, this.valueLine, this.valueColumn, this.hasValue, this.valueLength);
}
