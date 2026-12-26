// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class Token {
	int kind = 0;
	int start = 0;
	int length = 0;
	int flags = 0;

	Token.ofTokenKindIntIntTokenFlags(int Kind, int Start, int Length, int Flags) {
		this.kind = Kind;
		this.start = Start;
		this.length = Length;
		this.flags = Flags;
	}

	Token();

	Token._copy(Token other) {
		this.kind = other.kind;
		this.start = other.start;
		this.length = other.length;
		this.flags = other.flags;
	}

	Token copy() {
		return Token._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is Token && this.kind == other.kind && this.start == other.start && this.length == other.length && this.flags == other.flags;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.start, this.length, this.flags);

	int get end {
		return this.start + this.length;
	}

	int text(Uint16List source_a, int source_o, int source_n) {
		return (source_o + this.start) * 67108864 + this.length;
	}

	String toText(Uint16List source_a, int source_o, int source_n) {
		String t21256_c;
		if ((this.flags & 1) != 0) {
			int t21251_p = this.text(source_a, source_o, source_n);
			Uint16List t21248_a = source_a;
			int t21249_o = t21251_p ~/ 67108864;
			int t21250_n = t21251_p % 67108864;
			t21256_c = EntityCodes.decodeCharSpan(t21248_a, t21249_o, t21250_n);
		} else {
			int t21255_p = this.text(source_a, source_o, source_n);
			Uint16List t21252_a = source_a;
			int t21253_o = t21255_p ~/ 67108864;
			int t21254_n = t21255_p % 67108864;
			t21256_c = String.fromCharCodes(t21252_a, t21253_o, t21253_o + t21254_n);
		}
		return t21256_c;
	}
}
