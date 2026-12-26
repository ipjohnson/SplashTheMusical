// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantToken {
	int kind = 0;
	int start = 0;
	int length = 0;
	int value = 0;

	QuadrantToken.ofQuadrantTokenKindIntIntByte(int Kind, int Start, int Length, int Value) {
		this.kind = Kind;
		this.start = Start;
		this.length = Length;
		this.value = Value;
	}

	QuadrantToken();

	QuadrantToken._copy(QuadrantToken other) {
		this.kind = other.kind;
		this.start = other.start;
		this.length = other.length;
		this.value = other.value;
	}

	QuadrantToken copy() {
		return QuadrantToken._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is QuadrantToken && this.kind == other.kind && this.start == other.start && this.length == other.length && this.value == other.value;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.start, this.length, this.value);

	int text(Uint16List text_a, int text_o, int text_n) {
		return (text_o + this.start) * 67108864 + this.length;
	}

	bool get isAlphaNum {
		int t13717_p;
		return ((((((((((((t13717_p = this.kind) == 38) || (t13717_p == 35)) || (t13717_p == 37)) || (t13717_p == 25)) || (t13717_p == 29)) || (t13717_p == 28)) || (t13717_p == 30)) || (t13717_p == 31)) || (t13717_p == 34)) || (t13717_p == 32)) || (t13717_p == 33)) || (t13717_p == 26);
	}

	bool get isTextPart {
		int t13718_p = 0;
		return this.isAlphaNum || (((t13718_p = this.kind) == 5) || (t13718_p == 36));
	}

	bool get isStyleComponent {
		int t13719_p;
		return ((((((t13719_p = this.kind) == 25) || (t13719_p == 37)) || (t13719_p == 27)) || (t13719_p == 5)) || (t13719_p == 32)) || (t13719_p == 36);
	}

	bool get isIdStringToken {
		int t13720_p;
		return (((((((((t13720_p = this.kind) == 25) || (t13720_p == 37)) || (t13720_p == 36)) || (t13720_p == 29)) || (t13720_p == 27)) || (t13720_p == 35)) || (t13720_p == 32)) || (t13720_p == 31)) || (t13720_p == 26);
	}
}
