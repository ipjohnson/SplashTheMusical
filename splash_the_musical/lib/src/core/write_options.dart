// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WriteOptions {
	String newLine = "\n";
	static final WriteOptions default_ = WriteOptions();

	WriteOptions();

	WriteOptions._copy(WriteOptions other) {
		this.newLine = other.newLine;
	}

	WriteOptions copy() {
		return WriteOptions._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is WriteOptions && this.newLine == other.newLine;
	}

	@override
	int get hashCode => this.newLine.hashCode;
}
