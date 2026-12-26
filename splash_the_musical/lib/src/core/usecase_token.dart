// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseToken {
	int kind = 0;
	int start = 0;
	int length = 0;

	UsecaseToken.ofUsecaseTokenKindIntInt(int Kind, int Start, int Length) {
		this.kind = Kind;
		this.start = Start;
		this.length = Length;
	}

	UsecaseToken();

	UsecaseToken._copy(UsecaseToken other) {
		this.kind = other.kind;
		this.start = other.start;
		this.length = other.length;
	}

	UsecaseToken copy() {
		return UsecaseToken._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseToken && this.kind == other.kind && this.start == other.start && this.length == other.length;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.start, this.length);

	int get end {
		return this.start + this.length;
	}

	int text(Uint16List text_a, int text_o, int text_n) {
		return (text_o + this.start) * 67108864 + this.length;
	}

	bool get isWord {
		int t16783_p;
		return (((t16783_p = this.kind) >= 9) && (t16783_p <= 28)) || (t16783_p == 53);
	}

	bool get isLabelText {
		int t16784_p = 0;
		return this.isWord || ((((((((((((((t16784_p = this.kind) == 54) || (t16784_p == 41)) || (t16784_p == 48)) || (t16784_p == 49)) || (t16784_p == 50)) || (t16784_p == 52)) || (t16784_p == 55)) || (t16784_p == 56)) || (t16784_p == 57)) || (t16784_p == 58)) || (t16784_p == 59)) || (t16784_p == 60)) || (t16784_p == 61));
	}

	bool get isLabel {
		int t16785_p = 0;
		return this.isLabelText || (((t16785_p = this.kind) == 51) || (t16785_p == 2));
	}
}
