// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4Token {
	int kind = 0;
	int start = 0;
	int length = 0;
	int value = 0;

	C4Token.ofC4TokenKindIntIntByte(int Kind, int Start, int Length, int Value) {
		this.kind = Kind;
		this.start = Start;
		this.length = Length;
		this.value = Value;
	}

	C4Token();

	C4Token._copy(C4Token other) {
		this.kind = other.kind;
		this.start = other.start;
		this.length = other.length;
		this.value = other.value;
	}

	C4Token copy() {
		return C4Token._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is C4Token && this.kind == other.kind && this.start == other.start && this.length == other.length && this.value == other.value;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.start, this.length, this.value);

	int text(Uint16List text_a, int text_o, int text_n) {
		return (text_o + this.start) * 67108864 + this.length;
	}

	bool get isAttribute {
		int t7663_p;
		return (((t7663_p = this.kind) == 19) || (t7663_p == 20)) || (t7663_p == 18);
	}
}
