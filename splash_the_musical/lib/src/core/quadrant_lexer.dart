// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantLexer {
	static const int Initial = 0;
	static const int TitleCondition = 1;
	static const int AccTitleCondition = 2;
	static const int AccDescrCondition = 3;
	static const int AccDescrMultiline = 4;
	static const int MarkdownString = 5;
	static const int StringCondition = 6;
	static const int ClassNameCondition = 7;
	static const int PointStartCondition = 8;
	static const int PointXCondition = 9;
	static const int PointYCondition = 10;
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	PooledBytes _conditions = PooledBytes();
	int _at = 0;
	bool _done = false;

	QuadrantLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t13552_o = text_o;
		int t13553_n = text_n;
		this.text_a = text_a;
		this._text_o = t13552_o;
		this._text_n = t13553_n;
		this._conditions = PooledBytes.ofInt(4);
		this._conditions.add(0);
	}

	QuadrantLexer();

	QuadrantLexer._copy(QuadrantLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._conditions = other._conditions.copy();
		this._at = other._at;
		this._done = other._done;
	}

	QuadrantLexer copy() {
		return QuadrantLexer._copy(this);
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<QuadrantToken> tokens) {
		QuadrantLexer lexer = QuadrantLexer.ofCharSpan(text_a, text_o, text_n);
		try {
			while (true) {
				QuadrantToken token = lexer.next();
				tokens.add(token);
				int t13555_p;
				if (((t13555_p = token.kind) == 0) || (t13555_p == 1)) {
					if (token.kind == 1) {
						tokens.add(QuadrantToken.ofQuadrantTokenKindIntIntByte(0, text_n, 0, 0));
					}
					return;
				}
			}
		} finally {
			lexer._conditions.dispose();
		}
	}

	static bool isRunOf(Uint16List text_a, int text_o, int text_n, bool Function(QuadrantToken) first, bool Function(QuadrantToken) accepts) {
		PooledList<QuadrantToken> tokens = PooledList<QuadrantToken>.ofInt(16);
		try {
			QuadrantLexer.lex(text_a, text_o, text_n, tokens);
			int all_p = tokens.asSpan();
			List<QuadrantToken?> all_a = tokens._items ?? (const <QuadrantToken?>[]);
			int all_o = all_p ~/ 67108864;
			int all_n = all_p % 67108864;
			if (((all_n < 3) || (all_a[all_o + (all_n - 2)]!.kind != 2)) || (!first(all_a[all_o]!))) {
				return false;
			}
			int at = 0;
			List<QuadrantToken?> t13557_a = all_a;
			int t13558_o = all_o;
			int t13559_n = all_n - 2;
			for (int t13560_i = 0; t13560_i < t13559_n; t13560_i++) {
				QuadrantToken token = t13557_a[t13558_o + t13560_i]!;
				{
					if ((token.start != at) || (!accepts(token))) {
						return false;
					}
					at += token.length;
				}
			}
			return at == text_n;
		} finally {
			tokens.dispose();
		}
	}

	static int coordinate(Uint16List text_a, int text_o, int text_n) {
		if (text_n == 0) {
			return 0;
		}
		if (text_a[text_o] == 49) {
			return 1;
		}
		if (text_a[text_o] != 48) {
			return 0;
		}
		if (((text_n < 3) || QuadrantLexer.isLineEnd(text_a[text_o + 1])) || (!CharIsAscii.isAsciiDigit(text_a[text_o + 2]))) {
			return 1;
		}
		return 2 + QuadrantLexer.digits(text_a, text_o + 2, text_n - 2);
	}

	static int digits(Uint16List text_a, int text_o, int text_n) {
		int end = 0;
		while ((end < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + end])) {
			end++;
		}
		return end;
	}

	int get condition {
		return this._conditions.getItem(this._conditions.count - 1);
	}

	int get rest {
		return (this._text_o + this._at) * 67108864 + (this._text_n - this._at);
	}

	QuadrantToken next() {
		while (true) {
			if (this._done) {
				return QuadrantToken.ofQuadrantTokenKindIntIntByte(0, this._text_n, 0, 0);
			}
			if (this._at >= this._text_n) {
				this._done = true;
			}
			int start = this._at;
			Int32List token = Int32List(1);
			Int32List value = Int32List(1);
			int t13561_s;
			QuadrantLexerResult matched = ((t13561_s = this.condition) == 0) ? (this.initialRules(token, value) ? this.token(token[0], start, value[0]) : QuadrantLexer.fail()) : ((t13561_s == 1) ? this.line(8) : ((t13561_s == 2) ? this.line(10) : ((t13561_s == 3) ? this.line(12) : ((t13561_s == 4) ? this.multilineRules() : ((t13561_s == 5) ? this.markdownRules() : ((t13561_s == 6) ? this.stringRules() : ((t13561_s == 7) ? this.classNameRules() : ((t13561_s == 8) ? this.pointStartRules() : ((t13561_s == 9) ? this.pointXRules() : this.pointYRules())))))))));
			int t13562_s = matched.kind;
			if (t13562_s == 2) {
				return matched.value;
			} else if (t13562_s == 1) {
				continue;
			} else {
				return (this._at >= this._text_n) ? (QuadrantToken.ofQuadrantTokenKindIntIntByte(0, this._text_n, 0, 0)) : (QuadrantToken.ofQuadrantTokenKindIntIntByte(1, this._at, 0, 0));
			}
		}
	}

	static QuadrantLexerResult fail() {
		return QuadrantLexerResult.ofQuadrantLexerMatchQuadrantToken(0, QuadrantToken());
	}

	static QuadrantLexerResult skip() {
		return QuadrantLexerResult.ofQuadrantLexerMatchQuadrantToken(1, QuadrantToken());
	}

	QuadrantLexerResult token(int kind, int start, int value) {
		return (kind == 0) ? QuadrantLexer.skip() : (QuadrantLexerResult.ofQuadrantLexerMatchQuadrantToken(2, QuadrantToken.ofQuadrantTokenKindIntIntByte(kind, start, this._at - start, value)));
	}

	bool initialRules(Int32List kind, Int32List value) {
		value[0] = 0;
		kind[0] = 0;
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("%%"), 0, 2) && ((rest_n == 2) || (rest_a[rest_o + 2] != 123))) {
			this._at += QuadrantLexer.lineLength(rest_a, rest_o, rest_n);
			return true;
		}
		if ((((rest_n >= 3) && (rest_a[rest_o] != 125)) && (rest_a[rest_o + 1] == 37)) && (rest_a[rest_o + 2] == 37)) {
			this._at += 3 + QuadrantLexer.lineLength(rest_a, rest_o + 3, rest_n - 3);
			return true;
		}
		int t13563_p = 0;
		if ((rest_n > 0) && (((t13563_p = rest_a[rest_o]) == 10) || (t13563_p == 13))) {
			int end = 1;
			int t13564_p;
			while ((end < rest_n) && (((t13564_p = rest_a[rest_o + end]) == 10) || (t13564_p == 13))) {
				end++;
			}
			this._at += end;
			kind[0] = 3;
			return true;
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("%%"), 0, 2)) {
			this._at += QuadrantLexer.lineLength(rest_a, rest_o, rest_n);
			return true;
		}
		if (QuadrantLexer.keyword(rest_a, rest_o, rest_n, "title") && ((rest_n == 5) || (!StateLexer.isWordChar(rest_a[rest_o + 5])))) {
			this._at += 5;
			this.begin(1);
			kind[0] = 7;
			return true;
		}
		int t13565_p;
		if ((t13565_p = QuadrantLexer.accessibilityRule(rest_a, rest_o, rest_n, "accTitle", 58)) > 0) {
			this._at += t13565_p;
			this.begin(2);
			kind[0] = 9;
			return true;
		}
		int t13566_p;
		if ((t13566_p = QuadrantLexer.accessibilityRule(rest_a, rest_o, rest_n, "accDescr", 58)) > 0) {
			this._at += t13566_p;
			this.begin(3);
			kind[0] = 11;
			return true;
		}
		int t13567_p;
		if ((t13567_p = QuadrantLexer.accessibilityRule(rest_a, rest_o, rest_n, "accDescr", 123)) > 0) {
			this._at += t13567_p;
			this.begin(4);
			return true;
		}
		int spaces = CharSpan.indexOfAnyExceptCharSpanChar(rest_a, rest_o, rest_n, 32);
		Uint16List word_a = (spaces < 0) ? (Uint16List.fromList([])) : rest_a;
		int word_o = (spaces < 0) ? 0 : (rest_o + spaces);
		int word_n = (spaces < 0) ? 0 : (rest_n - spaces);
		if (this.spacedKeyword(word_a, word_o, word_n, "x-axis", spaces, 14, kind) || this.spacedKeyword(word_a, word_o, word_n, "y-axis", spaces, 15, kind)) {
			return true;
		}
		if (((word_n >= 3) && (word_a[word_o] == 45)) && (word_a[word_o + 1] == 45)) {
			int dashes = CharSpan.indexOfAnyExceptCharSpanChar(word_a, word_o, word_n, 45);
			if ((dashes > 0) && (word_a[word_o + dashes] == 62)) {
				this._at += (spaces + dashes) + 1;
				this.skipSpaces();
				kind[0] = 16;
				return true;
			}
		}
		int t13568_p = 0;
		if (((word_n >= 10) && QuadrantLexer.keyword(word_a, word_o, word_n, "quadrant-")) && (((t13568_p = word_a[word_o + 9]) >= 49) && (t13568_p <= 52))) {
			value[0] = (word_a[word_o + 9] - 48) & 0xFF;
			this._at += spaces + 10;
			this.skipSpaces();
			kind[0] = 17;
			return true;
		}
		if (QuadrantLexer.keyword(rest_a, rest_o, rest_n, "classDef") && ((rest_n == 8) || (!StateLexer.isWordChar(rest_a[rest_o + 8])))) {
			this._at += 8;
			kind[0] = 18;
			return true;
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("\"`"), 0, 2)) {
			this._at += 2;
			this.begin(5);
			return true;
		}
		if (CharSpan.startsWithCharSpanChar(rest_a, rest_o, rest_n, 34)) {
			this._at++;
			this.begin(6);
			return true;
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(":::"), 0, 3)) {
			this._at += 3;
			this.begin(7);
			return true;
		}
		int colon = QuadrantLexer.jsSpaces(rest_a, rest_o, rest_n);
		if ((colon < rest_n) && (rest_a[rest_o + colon] == 58)) {
			int bracket = (colon + 1) + QuadrantLexer.jsSpaces(rest_a, rest_o + (colon + 1), rest_n - (colon + 1));
			if ((bracket < rest_n) && (rest_a[rest_o + bracket] == 91)) {
				this._at += (bracket + 1) + QuadrantLexer.jsSpaces(rest_a, rest_o + (bracket + 1), rest_n - (bracket + 1));
				this.begin(8);
				kind[0] = 22;
				return true;
			}
		}
		if (this.spacedKeyword(word_a, word_o, word_n, "quadrantChart", spaces, 6, kind)) {
			return true;
		}
		if (rest_n == 0) {
			kind[0] = 2;
			return true;
		}
		int c = rest_a[rest_o];
		if (CharIsAscii.isAsciiLetter(c)) {
			this._at += QuadrantLexer.letters(rest_a, rest_o, rest_n);
			kind[0] = 25;
			return true;
		}
		if (c > 127) {
			int end = 1;
			while ((end < rest_n) && (rest_a[rest_o + end] > 127)) {
				end++;
			}
			this._at += end;
			kind[0] = 26;
			return true;
		}
		if (CharIsAscii.isAsciiDigit(c)) {
			this._at += QuadrantLexer.digits(rest_a, rest_o, rest_n);
			kind[0] = 37;
			return true;
		}
		kind[0] = (c == 58) ? 27 : ((c == 43) ? 28 : ((c == 44) ? 29 : ((c == 61) ? 30 : ((c == 42) ? 31 : ((c == 35) ? 32 : ((c == 95) ? 33 : ((c == 46) ? 34 : ((c == 38) ? 35 : ((c == 45) ? 36 : ((c == 59) ? 4 : (((((((((c == 33) || (c == 36)) || (c == 37)) || (c == 39)) || (c == 96)) || (c == 63)) || (c == 92)) || (c == 47)) ? 38 : (StateLexer.isSpace(c) ? 5 : 1))))))))))));
		if (kind[0] == 1) {
			kind[0] = 0;
			return false;
		}
		this._at++;
		return true;
	}

	QuadrantLexerResult line(int kind) {
		int start = this._at;
		int t13572_p = this.rest;
		Uint16List t13569_a = this.text_a;
		int t13570_o = t13572_p ~/ 67108864;
		int t13571_n = t13572_p % 67108864;
		this._at += QuadrantLexer.lineLength(t13569_a, t13570_o, t13571_n);
		this.pop();
		return this.token(kind, start, 0);
	}

	QuadrantLexerResult multilineRules() {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (CharSpan.startsWithCharSpanChar(rest_a, rest_o, rest_n, 125)) {
			this._at++;
			this.pop();
			return QuadrantLexer.skip();
		}
		int start = this._at;
		int end = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 125);
		this._at += (end < 0) ? rest_n : end;
		return this.token(13, start, 0);
	}

	QuadrantLexerResult markdownRules() {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int end = CharSpan.indexOfAnyCharSpanCharChar(rest_a, rest_o, rest_n, 96, 34);
		if ((end != 0) && (rest_n > 0)) {
			int start = this._at;
			this._at += (end < 0) ? rest_n : end;
			return this.token(20, start, 0);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("`\""), 0, 2)) {
			this._at += 2;
			this.pop();
			return QuadrantLexer.skip();
		}
		return QuadrantLexer.fail();
	}

	QuadrantLexerResult stringRules() {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (CharSpan.startsWithCharSpanChar(rest_a, rest_o, rest_n, 34)) {
			this._at++;
			this.pop();
			return QuadrantLexer.skip();
		}
		int start = this._at;
		int end = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 34);
		this._at += (end < 0) ? rest_n : end;
		return this.token(19, start, 0);
	}

	QuadrantLexerResult classNameRules() {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int end = 0;
		while ((end < rest_n) && StateLexer.isWordChar(rest_a[rest_o + end])) {
			end++;
		}
		if (end == 0) {
			return QuadrantLexer.fail();
		}
		int start = this._at;
		this._at += end;
		this.pop();
		return this.token(21, start, 0);
	}

	QuadrantLexerResult pointStartRules() {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int number = QuadrantLexer.coordinate(rest_a, rest_o, rest_n);
		if (number > 0) {
			int start = this._at;
			this._at += number;
			this.begin(9);
			return this.token(23, start, 0);
		}
		int bracket = QuadrantLexer.jsSpaces(rest_a, rest_o, rest_n);
		if ((bracket < rest_n) && (rest_a[rest_o + bracket] == 93)) {
			this._at += bracket + 1;
			this.skipSpaces();
			this.pop();
			return QuadrantLexer.skip();
		}
		return QuadrantLexer.fail();
	}

	QuadrantLexerResult pointXRules() {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int comma = QuadrantLexer.jsSpaces(rest_a, rest_o, rest_n);
		if ((comma < rest_n) && (rest_a[rest_o + comma] == 44)) {
			this._at += (comma + 1) + QuadrantLexer.jsSpaces(rest_a, rest_o + (comma + 1), rest_n - (comma + 1));
			this.pop();
			this.begin(10);
			return QuadrantLexer.skip();
		}
		return QuadrantLexer.fail();
	}

	QuadrantLexerResult pointYRules() {
		int t13576_p = this.rest;
		Uint16List t13573_a = this.text_a;
		int t13574_o = t13576_p ~/ 67108864;
		int t13575_n = t13576_p % 67108864;
		int number = QuadrantLexer.coordinate(t13573_a, t13574_o, t13575_n);
		if (number == 0) {
			return QuadrantLexer.fail();
		}
		int start = this._at;
		this._at += number;
		this.pop();
		return this.token(24, start, 0);
	}

	bool spacedKeyword(Uint16List word_a, int word_o, int word_n, String keyword, int spaces, int token, Int32List kind) {
		kind[0] = 0;
		if (!QuadrantLexer.keyword(word_a, word_o, word_n, keyword)) {
			return false;
		}
		this._at += spaces + keyword.length;
		this.skipSpaces();
		kind[0] = token;
		return true;
	}

	static int accessibilityRule(Uint16List rest_a, int rest_o, int rest_n, String name, int mark) {
		if (!QuadrantLexer.keyword(rest_a, rest_o, rest_n, name)) {
			return 0;
		}
		int at = name.length + QuadrantLexer.jsSpaces(rest_a, rest_o + name.length, rest_n - name.length);
		if ((at >= rest_n) || (rest_a[rest_o + at] != mark)) {
			return 0;
		}
		return (at + 1) + QuadrantLexer.jsSpaces(rest_a, rest_o + (at + 1), rest_n - (at + 1));
	}

	static bool keyword(Uint16List text_a, int text_o, int text_n, String keyword) {
		return (text_n >= keyword.length) && Ascii.equalsIgnoreCase(text_a, text_o, keyword.length, chars(keyword), 0, keyword.length);
	}

	static int letters(Uint16List text_a, int text_o, int text_n) {
		int end = 0;
		while ((end < text_n) && CharIsAscii.isAsciiLetter(text_a[text_o + end])) {
			end++;
		}
		return end;
	}

	static int jsSpaces(Uint16List text_a, int text_o, int text_n) {
		int end = 0;
		while ((end < text_n) && StateLexer.isSpace(text_a[text_o + end])) {
			end++;
		}
		return end;
	}

	static int lineLength(Uint16List text_a, int text_o, int text_n) {
		int end = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 10);
		return (end < 0) ? text_n : end;
	}

	static bool isLineEnd(int c) {
		return (((c == 10) || (c == 13)) || (c == 8232)) || (c == 8233);
	}

	void skipSpaces() {
		while ((this._at < this._text_n) && (this.text_a[this._text_o + this._at] == 32)) {
			this._at++;
		}
	}

	void begin(int condition) {
		this._conditions.add(condition);
	}

	void pop() {
		if (this._conditions.count > 1) {
			this._conditions.truncate(this._conditions.count - 1);
		}
	}
}
