// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class YamlSpan {
	int line = 0;
	int column = 0;
	int length = 0;

	YamlSpan.ofIntIntInt(int Line, int Column, int Length) {
		this.line = Line;
		this.column = Column;
		this.length = Length;
	}

	YamlSpan();

	YamlSpan._copy(YamlSpan other) {
		this.line = other.line;
		this.column = other.column;
		this.length = other.length;
	}

	YamlSpan copy() {
		return YamlSpan._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is YamlSpan && this.line == other.line && this.column == other.column && this.length == other.length;
	}

	@override
	int get hashCode => Object.hash(this.line, this.column, this.length);
}
