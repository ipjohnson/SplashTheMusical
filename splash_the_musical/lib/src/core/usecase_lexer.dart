// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseLexer {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	int _at = 0;

	UsecaseLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t16619_o = text_o;
		int t16620_n = text_n;
		this.text_a = text_a;
		this._text_o = t16619_o;
		this._text_n = t16620_n;
	}

	UsecaseLexer();

	UsecaseLexer._copy(UsecaseLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._at = other._at;
	}

	UsecaseLexer copy() {
		return UsecaseLexer._copy(this);
	}

	static int lex(Uint16List text_a, int text_o, int text_n, PooledList<UsecaseToken> tokens) {
		UsecaseLexer lexer = UsecaseLexer.ofCharSpan(text_a, text_o, text_n);
		int mode = 0;
		while (lexer._at < text_n) {
			int t16621_p = 0;
			if ((mode == 0) && (((t16621_p = text_a[text_o + lexer._at]) == 32) || (t16621_p == 9))) {
				lexer._at++;
				continue;
			}
			int t16622_s;
			UsecaseToken token = ((t16622_s = mode) == 1) ? lexer.jsonBody() : ((t16622_s == 2) ? lexer.stereotype() : lexer.default_());
			if (token.length == 0) {
				return lexer._at;
			}
			tokens.add(token);
			lexer._at = token.end;
			int t16623_s;
			mode = ((t16623_s = token.kind) == 8) ? 1 : ((t16623_s == 31) ? 2 : (((((t16623_s == 62) || (t16623_s == 63)) || (t16623_s == 64)) || (t16623_s == 66)) ? 0 : mode));
		}
		tokens.add(UsecaseToken.ofUsecaseTokenKindIntInt(0, text_n, 0));
		return -1;
	}

	static bool isWordChar(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}

	UsecaseToken token(int kind, int length) {
		return UsecaseToken.ofUsecaseTokenKindIntInt(kind, this._at, length);
	}

	UsecaseToken default_() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		int c = rest_a[rest_o];
		if (((c == 34) && (rest_n > 1)) && (rest_a[rest_o + 1] == 96)) {
			for (int i = 2; i < (rest_n - 1); i++) {
				if ((rest_a[rest_o + i] == 96) && (rest_a[rest_o + (i + 1)] == 34)) {
					return this.token(2, i + 2);
				}
			}
			return this.token(3, rest_n);
		}
		if ((((c == 37) && (rest_n > 1)) && (rest_a[rest_o + 1] == 37)) && this.isIndentedLineStart()) {
			int end = CharSpan.indexOfAnyCharSpanCharChar(rest_a, rest_o, rest_n, 10, 13);
			return this.token(4, (end < 0) ? rest_n : end);
		}
		if (c == 10) {
			return this.token(1, 1);
		}
		if (c == 13) {
			return this.token(1, ((rest_n > 1) && (rest_a[rest_o + 1] == 10)) ? 2 : 1);
		}
		UsecaseToken t16624_p = UsecaseToken();
		if (((c == 97) && this.isIndentedLineStart()) && ((t16624_p = this.accessibility(rest_a, rest_o, rest_n)).length > 0)) {
			return t16624_p;
		}
		int t16626_p = 0;
		if ((c == 106) && ((t16626_p = UsecaseLexer.jsonDeclaration(rest_a, rest_o, rest_n)) > 0)) {
			return this.token(8, t16626_p);
		}
		(int, int)? t16627_p;
		if ((t16627_p = UsecaseLexer.keyword(rest_a, rest_o, rest_n)) != null) {
			int word = UsecaseLexer.wordLength(rest_a, rest_o, rest_n);
			return (word > t16627_p!.$2) ? this.token(53, word) : this.token(t16627_p!.$1, t16627_p!.$2);
		}
		UsecaseToken t16628_p;
		if ((t16628_p = this.operator(rest_a, rest_o, rest_n)).length > 0) {
			return t16628_p;
		}
		if (((c == 35) && (rest_n > 1)) && CharIsAscii.isAsciiHexDigit(rest_a[rest_o + 1])) {
			int end = 2;
			while ((end < rest_n) && CharIsAscii.isAsciiHexDigit(rest_a[rest_o + end])) {
				end++;
			}
			return this.token(50, end);
		}
		if ((c == 34) || (c == 39)) {
			int close = CharSpan.indexOfAnyCharSpanCharCharChar(rest_a, rest_o + 1, rest_n - 1, c, 10, 13);
			return ((close >= 0) && (rest_a[rest_o + (close + 1)] == c)) ? this.token(51, close + 2) : (UsecaseToken());
		}
		int t16630_p;
		if ((t16630_p = UsecaseLexer.cssIdentifierLength(rest_a, rest_o, rest_n)) > 0) {
			return this.token(52, t16630_p);
		}
		if (UsecaseLexer.isWordChar(c)) {
			int word = UsecaseLexer.wordLength(rest_a, rest_o, rest_n);
			int number = UsecaseLexer.numberLength(rest_a, rest_o, rest_n);
			return (number > word) ? this.token(54, number) : this.token(53, word);
		}
		int t16631_p;
		if ((t16631_p = UsecaseLexer.numberLength(rest_a, rest_o, rest_n)) > 0) {
			return this.token(54, t16631_p);
		}
		return ((c == 92) && ((rest_n > 1) && (rest_a[rest_o + 1] == 44))) ? this.token(55, 2) : ((c == 45) ? this.token(56, 1) : ((c == 46) ? this.token(57, 1) : ((c == 37) ? this.token(58, 1) : ((((((((((((((c == 33) || (c == 35)) || (c == 36)) || (c == 38)) || (c == 42)) || (c == 43)) || (c == 47)) || (c == 61)) || (c == 63)) || (c == 94)) || (c == 95)) || (c == 124)) || (c == 126)) ? this.token(59, 1) : ((((((c == 59) || (c == 60)) || (c == 62)) || (c == 92)) || (c == 96)) ? this.token(60, 1) : (UsecaseLexer.isLabelSymbol(c) ? this.token(61, UsecaseLexer.symbolLength(rest_a, rest_o, rest_n)) : (UsecaseToken())))))));
	}

	bool isIndentedLineStart() {
		for (int i = this._at - 1; i >= 0; i--) {
			int c = this.text_a[this._text_o + i];
			if ((c == 10) || (c == 13)) {
				return true;
			}
			if ((!(c == 32)) && (!(c == 9))) {
				return false;
			}
		}
		return true;
	}

	UsecaseToken accessibility(Uint16List rest_a, int rest_o, int rest_n) {
		bool isTitle = CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("accTitle"), 0, 8);
		if ((!isTitle) && (!CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("accDescr"), 0, 8))) {
			return UsecaseToken();
		}
		int at = "accTitle".length;
		int t16632_p;
		while ((at < rest_n) && (((t16632_p = rest_a[rest_o + at]) == 32) || (t16632_p == 9))) {
			at++;
		}
		if (((!isTitle) && (at < rest_n)) && (rest_a[rest_o + at] == 123)) {
			int close = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o + (at + 1), rest_n - (at + 1), 125);
			if (close >= 0) {
				return this.token(5, ((at + 1) + close) + 1);
			}
		}
		if ((at < rest_n) && (rest_a[rest_o + at] == 58)) {
			int end = CharSpan.indexOfAnyCharSpanCharChar(rest_a, rest_o, rest_n, 10, 13);
			return this.token(isTitle ? 6 : 7, (end < 0) ? rest_n : end);
		}
		return UsecaseToken();
	}

	static int jsonDeclaration(Uint16List rest_a, int rest_o, int rest_n) {
		if (!CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("json"), 0, 4)) {
			return 0;
		}
		int at = 4;
		int spaces = UsecaseLexer.spaces(rest_a, rest_o, rest_n, at);
		if (spaces == at) {
			return 0;
		}
		at = spaces;
		int word = at;
		while ((at < rest_n) && UsecaseLexer.isWordChar(rest_a[rest_o + at])) {
			at++;
		}
		if (at == word) {
			return 0;
		}
		at = UsecaseLexer.spaces(rest_a, rest_o, rest_n, at);
		if ((at >= rest_n) || (rest_a[rest_o + at] != 64)) {
			return 0;
		}
		at = UsecaseLexer.spaces(rest_a, rest_o, rest_n, at + 1);
		return ((at < rest_n) && (rest_a[rest_o + at] == 123)) ? at : 0;
	}

	static int spaces(Uint16List rest_a, int rest_o, int rest_n, int at) {
		int t16633_p;
		while ((at < rest_n) && (((t16633_p = rest_a[rest_o + at]) == 32) || (t16633_p == 9))) {
			at++;
		}
		return at;
	}

	static (int, int)? keyword(Uint16List rest_a, int rest_o, int rest_n) {
		List<(String, int)?> keywords_a = <(String, int)?>[("usecase-beta", 9), ("actor", 10), ("systemBoundary", 11), ("end", 12), ("direction", 13), ("TD", 14), ("TB", 15), ("BT", 16), ("LR", 17), ("RL", 18), ("note", 19), ("for", 20), ("json", 21), ("classDef", 22), ("class", 23), ("style", 24)];
		int keywords_o = 0;
		int keywords_n = 16;
		List<(String, int)?> t16634_a = keywords_a;
		int t16635_o = keywords_o;
		int t16636_n = keywords_n;
		for (int t16637_i = 0; t16637_i < t16636_n; t16637_i++) {
			(String, int) t16638_e = t16634_a[t16635_o + t16637_i]!;
			String keyword_1 = t16638_e.$1;
			int keyword_2 = t16638_e.$2;
			{
				if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(keyword_1), 0, keyword_1.length)) {
					return (keyword_2, keyword_1.length);
				}
			}
		}
		if (CharSpan.startsWithIgnoreCase(rest_a, rest_o, rest_n, chars("include"), 0, 7)) {
			return (25, "include".length);
		}
		if (CharSpan.startsWithIgnoreCase(rest_a, rest_o, rest_n, chars("extend"), 0, 6)) {
			return (26, "extend".length);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("true"), 0, 4)) {
			return (27, "true".length);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("false"), 0, 5)) {
			return (28, "false".length);
		}
		return null;
	}

	UsecaseToken operator(Uint16List rest_a, int rest_o, int rest_n) {
		int dashes = UsecaseLexer.dashes(rest_a, rest_o, rest_n, 0);
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("--|>"), 0, 4)) {
			return this.token(29, 4);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("..>"), 0, 3)) {
			return this.token(30, 3);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("<<"), 0, 2)) {
			return this.token(31, 2);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(":::"), 0, 3)) {
			return this.token(32, 3);
		}
		if (((dashes >= 2) && (dashes < rest_n)) && (rest_a[rest_o + dashes] == 62)) {
			return this.token(33, dashes + 1);
		}
		if ((rest_a[rest_o] == 60) && ((UsecaseLexer.dashes(rest_a, rest_o, rest_n, 1) - 1) >= 2)) {
			return this.token(34, UsecaseLexer.dashes(rest_a, rest_o, rest_n, 1));
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("--o"), 0, 3)) {
			return this.token(35, 3);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("o--"), 0, 3)) {
			return this.token(36, 3);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("--x"), 0, 3)) {
			return this.token(37, 3);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("x--"), 0, 3)) {
			return this.token(38, 3);
		}
		if (dashes >= 2) {
			return this.token(39, dashes);
		}
		int t16639_s;
		return ((t16639_s = rest_a[rest_o]) == 64) ? (((rest_n > 1) && (rest_a[rest_o + 1] == 123)) ? this.token(40, 2) : this.token(41, 1)) : ((t16639_s == 123) ? this.token(42, 1) : ((t16639_s == 125) ? this.token(43, 1) : ((t16639_s == 91) ? this.token(44, 1) : ((t16639_s == 93) ? this.token(45, 1) : ((t16639_s == 40) ? this.token(46, 1) : ((t16639_s == 41) ? this.token(47, 1) : ((t16639_s == 44) ? this.token(48, 1) : ((t16639_s == 58) ? this.token(49, 1) : (UsecaseToken())))))))));
	}

	static int dashes(Uint16List rest_a, int rest_o, int rest_n, int at) {
		while ((at < rest_n) && (rest_a[rest_o + at] == 45)) {
			at++;
		}
		return at;
	}

	static int cssIdentifierLength(Uint16List rest_a, int rest_o, int rest_n) {
		if ((!CharIsAscii.isAsciiLetter(rest_a[rest_o])) && (rest_a[rest_o] != 95)) {
			return 0;
		}
		int at = UsecaseLexer.wordLength(rest_a, rest_o, rest_n);
		int groups = 0;
		while ((((at + 1) < rest_n) && (rest_a[rest_o + at] == 45)) && UsecaseLexer.isWordChar(rest_a[rest_o + (at + 1)])) {
			at += 1 + UsecaseLexer.wordLength(rest_a, rest_o + (at + 1), rest_n - (at + 1));
			groups++;
		}
		return (groups > 0) ? at : 0;
	}

	static int wordLength(Uint16List rest_a, int rest_o, int rest_n) {
		int at = 0;
		while ((at < rest_n) && UsecaseLexer.isWordChar(rest_a[rest_o + at])) {
			at++;
		}
		return at;
	}

	static int numberLength(Uint16List rest_a, int rest_o, int rest_n) {
		int at = 0;
		while ((at < rest_n) && CharIsAscii.isAsciiDigit(rest_a[rest_o + at])) {
			at++;
		}
		if ((((at + 1) < rest_n) && (rest_a[rest_o + at] == 46)) && CharIsAscii.isAsciiDigit(rest_a[rest_o + (at + 1)])) {
			at += 2;
			while ((at < rest_n) && CharIsAscii.isAsciiDigit(rest_a[rest_o + at])) {
				at++;
			}
		}
		if (at == 0) {
			return 0;
		}
		while ((at < rest_n) && CharIsAscii.isAsciiLetter(rest_a[rest_o + at])) {
			at++;
		}
		return at;
	}

	static bool isLabelSymbol(int c) {
		return (((!(c == 9)) && (!(c == 10))) && (!(c == 13))) && ((c < 32) || (c > 126));
	}

	static int symbolLength(Uint16List rest_a, int rest_o, int rest_n) {
		int at = 0;
		while ((at < rest_n) && UsecaseLexer.isLabelSymbol(rest_a[rest_o + at])) {
			at++;
		}
		return at;
	}

	UsecaseToken jsonBody() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		int depth = 0;
		bool quoted = false;
		bool escaped = false;
		for (int i = 0; i < rest_n; i++) {
			int c = rest_a[rest_o + i];
			if (quoted) {
				if (escaped) {
					escaped = false;
				} else if (c == 92) {
					escaped = true;
				} else if (c == 34) {
					quoted = false;
				}
				continue;
			}
			if (c == 34) {
				quoted = true;
			} else if (c == 123) {
				depth++;
			} else if ((c == 125) && ((--depth) == 0)) {
				return this.token(62, i + 1);
			}
		}
		return this.token(63, rest_n);
	}

	UsecaseToken stereotype() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(">>"), 0, 2)) {
			return this.token(64, 2);
		}
		int end = CharSpan.indexOf(rest_a, rest_o, rest_n, chars(">>"), 0, 2);
		if (((end >= 0) && (CharSpan.indexOfAnyCharSpanCharChar(rest_a, rest_o, end, 10, 13) < 0)) && (!UsecaseLexer.isBlank(rest_a, rest_o, end))) {
			return this.token(65, end);
		}
		int lineEnd = CharSpan.indexOfAnyCharSpanCharChar(rest_a, rest_o, rest_n, 10, 13);
		int length = (lineEnd < 0) ? rest_n : lineEnd;
		return (length > 0) ? this.token(66, length) : (UsecaseToken());
	}

	static bool isBlank(Uint16List text_a, int text_o, int text_n) {
		Uint16List t16640_a = text_a;
		int t16641_o = text_o;
		int t16642_n = text_n;
		for (int t16643_i = 0; t16643_i < t16642_n; t16643_i++) {
			int c = t16640_a[t16641_o + t16643_i];
			{
				if (!PreambleParser.isSpace(c)) {
					return false;
				}
			}
		}
		return true;
	}
}
