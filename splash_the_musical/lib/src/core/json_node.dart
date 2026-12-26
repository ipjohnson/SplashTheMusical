// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JsonNode {
	int kind = 0;
	int line = 0;
	int column = 0;
	int offset = 0;
	int length = 0;
	String? text = null;
	double number = 0.0;
	bool boolean_ = false;
	List<JsonNode> items = <JsonNode>[];
	List<JsonMember> members = <JsonMember>[];

	JsonNode(int kind, int line, int column, int offset, int length) {
		this.kind = kind;
		this.line = line;
		this.column = column;
		this.offset = offset;
		this.length = length;
	}

	JsonNode? get(String key) {
		for (int i = this.members.length - 1; i >= 0; i--) {
			if (this.members[i].key == key) {
				return this.members[i].value;
			}
		}
		return null;
	}

	static JsonNode newNull(int line, int column, int offset) {
		return JsonNode(0, line, column, offset, 4);
	}

	static JsonNode newBoolean(bool value, int line, int column, int offset) {
		JsonNode t21108_new = JsonNode(1, line, column, offset, value ? 4 : 5);
		t21108_new.boolean_ = value;
		return t21108_new;
	}

	static JsonNode newNumber(double value, String text, int line, int column, int offset) {
		JsonNode t21109_new = JsonNode(2, line, column, offset, text.length);
		t21109_new.number = value;
		t21109_new.text = text;
		return t21109_new;
	}

	static JsonNode newString(String value, int line, int column, int offset, int length) {
		JsonNode t21110_new = JsonNode(3, line, column, offset, length);
		t21110_new.text = value;
		return t21110_new;
	}

	static JsonNode newArray(List<JsonNode> items, int line, int column, int offset, int length) {
		JsonNode t21111_new = JsonNode(4, line, column, offset, length);
		t21111_new.items = items;
		return t21111_new;
	}

	static JsonNode newObject(List<JsonMember> members, int line, int column, int offset, int length) {
		JsonNode t21112_new = JsonNode(5, line, column, offset, length);
		t21112_new.members = members;
		return t21112_new;
	}
}
