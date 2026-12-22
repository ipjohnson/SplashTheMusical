// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CompactOutputRemovable {
	int start = 0;
	int end = 0;
	String? id = null;
	int from = 0;
	bool definition = false;

	CompactOutputRemovable.ofIntIntStringIntBool(int Start, int End, String? Id, int From, bool Definition) {
		this.start = Start;
		this.end = End;
		this.id = Id;
		this.from = From;
		this.definition = Definition;
	}

	CompactOutputRemovable();

	CompactOutputRemovable._copy(CompactOutputRemovable other) {
		this.start = other.start;
		this.end = other.end;
		this.id = other.id;
		this.from = other.from;
		this.definition = other.definition;
	}

	CompactOutputRemovable copy() {
		return CompactOutputRemovable._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CompactOutputRemovable && this.start == other.start && this.end == other.end && this.id == other.id && this.from == other.from && this.definition == other.definition;
	}

	@override
	int get hashCode => Object.hash(this.start, this.end, this.id, this.from, this.definition);
}
