// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaLexer {
	static final SearchValues LineEnds = SearchValues(Uint16List.fromList([10, 13, 8232, 8233]), 0, 4);
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	int _at = 0;
	bool _done = false;

	IshikawaLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t12585_o = text_o;
		int t12586_n = text_n;
		this.text_a = text_a;
		this._text_o = t12585_o;
		this._text_n = t12586_n;
	}

	IshikawaLexer();

	IshikawaLexer._copy(IshikawaLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._at = other._at;
		this._done = other._done;
	}

	IshikawaLexer copy() {
		return IshikawaLexer._copy(this);
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<IshikawaToken> tokens) {
		IshikawaLexer lexer = IshikawaLexer.ofCharSpan(text_a, text_o, text_n);
		while (true) {
			IshikawaToken token = lexer.next();
			tokens.add(token);
			if (token.kind == 0) {
				return;
			}
		}
	}

	static int keywordLength(Uint16List text_a, int text_o, int text_n) {
		if (IshikawaLexer.keyword(text_a, text_o, text_n, "ishikawa-beta")) {
			return "ishikawa-beta".length;
		}
		return IshikawaLexer.keyword(text_a, text_o, text_n, "ishikawa") ? "ishikawa".length : 0;
	}

	static int commentLength(Uint16List text_a, int text_o, int text_n) {
		int at = IshikawaLexer.spaceLength(text_a, text_o, text_n);
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o + at, text_n - at, chars("%%"), 0, 2)) {
			return 0;
		}
		at += 2;
		int end = SearchValues.indexOfAny(text_a, text_o + at, text_n - at, IshikawaLexer.LineEnds);
		return (end < 0) ? text_n : (at + end);
	}

	static int spaceLength(Uint16List text_a, int text_o, int text_n) {
		int at = 0;
		while ((at < text_n) && PreambleParser.isSpace(text_a[text_o + at])) {
			at++;
		}
		return at;
	}

	IshikawaToken next() {
		if (this._done) {
			return IshikawaToken.ofIshikawaTokenKindIntInt(0, this._text_n, 0);
		}
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		if (rest_n == 0) {
			this._done = true;
			return IshikawaToken.ofIshikawaTokenKindIntInt(1, this._at, 0);
		}
		int t12587_p;
		if ((t12587_p = IshikawaLexer.commentLength(rest_a, rest_o, rest_n)) > 0) {
			return this.token(3, t12587_p);
		}
		int t12588_p;
		if ((t12588_p = IshikawaLexer.keywordLength(rest_a, rest_o, rest_n)) > 0) {
			return this.token(2, t12588_p);
		}
		int space = IshikawaLexer.spaceLength(rest_a, rest_o, rest_n);
		int t12589_p = 0;
		if ((space > 1) && ((t12589_p = CharSpan.lastIndexOfCharSpanChar(rest_a, rest_o + 1, space - 1, 10)) >= 0)) {
			return this.token(3, t12589_p + 2);
		}
		if (rest_a[rest_o] == 10) {
			int newlines = CharSpan.indexOfAnyExceptCharSpanChar(rest_a, rest_o, rest_n, 10);
			return this.token(4, (newlines < 0) ? rest_n : newlines);
		}
		if (space > 0) {
			return this.token(5, space);
		}
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 10);
		return this.token(6, (lineEnd < 0) ? rest_n : lineEnd);
	}

	IshikawaToken token(int kind, int length) {
		IshikawaToken token = IshikawaToken.ofIshikawaTokenKindIntInt(kind, this._at, length);
		this._at += length;
		return token;
	}

	static bool keyword(Uint16List text_a, int text_o, int text_n, String keyword) {
		return ((text_n >= keyword.length) && Ascii.equalsIgnoreCase(text_a, text_o, keyword.length, chars(keyword), 0, keyword.length)) && ((text_n == keyword.length) || (!(CharIsAscii.isAsciiLetterOrDigit(text_a[text_o + keyword.length]) || (text_a[text_o + keyword.length] == 95))));
	}
}
