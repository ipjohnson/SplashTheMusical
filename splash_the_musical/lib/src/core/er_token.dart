// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ErToken {
	int kind = 0;
	int start = 0;
	int length = 0;
	int value = 0;

	ErToken.ofErTokenKindIntIntByte(int Kind, int Start, int Length, int Value) {
		this.kind = Kind;
		this.start = Start;
		this.length = Length;
		this.value = Value;
	}

	ErToken();

	ErToken._copy(ErToken other) {
		this.kind = other.kind;
		this.start = other.start;
		this.length = other.length;
		this.value = other.value;
	}

	ErToken copy() {
		return ErToken._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ErToken && this.kind == other.kind && this.start == other.start && this.length == other.length && this.value == other.value;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.start, this.length, this.value);

	int text(Uint16List text_a, int text_o, int text_n) {
		return (text_o + this.start) * 67108864 + this.length;
	}

	bool get isEntityName {
		int t8887_p;
		return (((((t8887_p = this.kind) == 4) || (t8887_p == 25)) || (t8887_p == 24)) || (t8887_p == 22)) || (t8887_p == 23);
	}
}
