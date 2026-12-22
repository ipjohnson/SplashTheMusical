// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JsDateDateToken {
	int kind = 0;
	int value = 0;
	int length = 0;
	int symbol = 0;
	int keyword = 0;

	JsDateDateToken.ofJsDateDateTokenKindIntIntCharJsDateKeywordKind(int Kind, int Value, int Length, int Symbol, int Keyword) {
		this.kind = Kind;
		this.value = Value;
		this.length = Length;
		this.symbol = Symbol;
		this.keyword = Keyword;
	}

	JsDateDateToken();

	JsDateDateToken._copy(JsDateDateToken other) {
		this.kind = other.kind;
		this.value = other.value;
		this.length = other.length;
		this.symbol = other.symbol;
		this.keyword = other.keyword;
	}

	JsDateDateToken copy() {
		return JsDateDateToken._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JsDateDateToken && this.kind == other.kind && this.value == other.value && this.length == other.length && this.symbol == other.symbol && this.keyword == other.keyword;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.value, this.length, this.symbol, this.keyword);

	bool get isNumber {
		return this.kind == 2;
	}

	bool isFixedLengthNumber(int length) {
		return (this.kind == 2) && (this.length == length);
	}

	bool isSymbol(int symbol) {
		return (this.kind == 3) && (this.symbol == symbol);
	}

	bool get isAsciiSign {
		int t18882_p = 0;
		return (this.kind == 3) && (((t18882_p = this.symbol) == 43) || (t18882_p == 45));
	}

	bool get isKeywordZ {
		return (((this.kind == 5) && (this.keyword == 3)) && (this.length == 1)) && (this.value == 0);
	}

	bool get isEndOfInput {
		return this.kind == 0;
	}
}
