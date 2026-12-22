// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantLexerResult {
	int kind = 0;
	late QuadrantToken value;

	QuadrantLexerResult.ofQuadrantLexerMatchQuadrantToken(int Kind, QuadrantToken Value) {
		this.kind = Kind;
		this.value = Value;
	}

	QuadrantLexerResult();

	QuadrantLexerResult._copy(QuadrantLexerResult other) {
		this.kind = other.kind;
		this.value = other.value;
	}

	QuadrantLexerResult copy() {
		return QuadrantLexerResult._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is QuadrantLexerResult && this.kind == other.kind && this.value == other.value;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.value);
}
