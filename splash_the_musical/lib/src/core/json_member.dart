// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JsonMember {
	late String key;
	int offset = 0;
	int line = 0;
	int column = 0;
	late JsonNode value;

	JsonMember.ofStringIntIntIntJsonNode(String Key, int Offset, int Line, int Column, JsonNode Value) {
		this.key = Key;
		this.offset = Offset;
		this.line = Line;
		this.column = Column;
		this.value = Value;
	}

	JsonMember();

	JsonMember._copy(JsonMember other) {
		this.key = other.key;
		this.offset = other.offset;
		this.line = other.line;
		this.column = other.column;
		this.value = other.value;
	}

	JsonMember copy() {
		return JsonMember._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JsonMember && this.key == other.key && this.offset == other.offset && this.line == other.line && this.column == other.column && this.value == other.value;
	}

	@override
	int get hashCode => Object.hash(this.key, this.offset, this.line, this.column, this.value);
}
