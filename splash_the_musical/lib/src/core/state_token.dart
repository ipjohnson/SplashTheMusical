// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateToken {
	int kind = 0;
	int start = 0;
	int length = 0;
	int direction = 0;

	StateToken.ofStateTokenKindIntIntByte(int Kind, int Start, int Length, int Direction) {
		this.kind = Kind;
		this.start = Start;
		this.length = Length;
		this.direction = Direction;
	}

	StateToken();

	StateToken._copy(StateToken other) {
		this.kind = other.kind;
		this.start = other.start;
		this.length = other.length;
		this.direction = other.direction;
	}

	StateToken copy() {
		return StateToken._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is StateToken && this.kind == other.kind && this.start == other.start && this.length == other.length && this.direction == other.direction;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.start, this.length, this.direction);

	int get end {
		return this.start + this.length;
	}

	int text(Uint16List text_a, int text_o, int text_n) {
		return (text_o + this.start) * 67108864 + this.length;
	}
}
