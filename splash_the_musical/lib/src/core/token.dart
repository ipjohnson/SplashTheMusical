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
		String t20383_c;
		if ((this.flags & 1) != 0) {
			int t20378_p = this.text(source_a, source_o, source_n);
			Uint16List t20375_a = source_a;
			int t20376_o = t20378_p ~/ 67108864;
			int t20377_n = t20378_p % 67108864;
			t20383_c = EntityCodes.decodeCharSpan(t20375_a, t20376_o, t20377_n);
		} else {
			int t20382_p = this.text(source_a, source_o, source_n);
			Uint16List t20379_a = source_a;
			int t20380_o = t20382_p ~/ 67108864;
			int t20381_n = t20382_p % 67108864;
			t20383_c = String.fromCharCodes(t20379_a, t20380_o, t20380_o + t20381_n);
		}
		return t20383_c;
	}
}
