// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupTextPlace {
	int line = 0;
	int column = 0;
	int indent = 0;

	MockupTextPlace.ofIntIntInt(int Line, int Column, int Indent) {
		this.line = Line;
		this.column = Column;
		this.indent = Indent;
	}

	MockupTextPlace();

	MockupTextPlace._copy(MockupTextPlace other) {
		this.line = other.line;
		this.column = other.column;
		this.indent = other.indent;
	}

	MockupTextPlace copy() {
		return MockupTextPlace._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupTextPlace && this.line == other.line && this.column == other.column && this.indent == other.indent;
	}

	@override
	int get hashCode => Object.hash(this.line, this.column, this.indent);

	(int, int) at(Uint16List text_a, int text_o, int text_n, int offset) {
		int lines = 0;
		int lineStart = 0;
		for (int i = 0; (i < offset) && (i < text_n); i++) {
			if (text_a[text_o + i] == 10) {
				lines++;
				lineStart = i + 1;
			}
		}
		return (lines == 0) ? (this.line, this.column + offset) : (this.line + lines, ((this.indent + 1) + offset) - lineStart);
	}
}
