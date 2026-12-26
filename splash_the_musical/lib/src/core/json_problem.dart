// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JsonProblem {
	int kind = 0;
	late String message;
	int offset = 0;
	int line = 0;
	int column = 0;

	JsonProblem.ofJsonProblemKindStringIntIntInt(int Kind, String Message, int Offset, int Line, int Column) {
		this.kind = Kind;
		this.message = Message;
		this.offset = Offset;
		this.line = Line;
		this.column = Column;
	}

	JsonProblem();

	JsonProblem._copy(JsonProblem other) {
		this.kind = other.kind;
		this.message = other.message;
		this.offset = other.offset;
		this.line = other.line;
		this.column = other.column;
	}

	JsonProblem copy() {
		return JsonProblem._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JsonProblem && this.kind == other.kind && this.message == other.message && this.offset == other.offset && this.line == other.line && this.column == other.column;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.message, this.offset, this.line, this.column);
}
