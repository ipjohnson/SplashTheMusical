// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartLexer {
	static const String MarkdownRule = "`)                                    { this.pushState(md_string); }\n<md_string>(?:(?!`\").)+                  { return MD_STR; }\n<md_string>(?:`";
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	PooledBytes _conditions = PooledBytes();
	int _at = 0;
	int _tokenStart = 0;
	bool _done = false;

	XyChartLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t17849_o = text_o;
		int t17850_n = text_n;
		this.text_a = text_a;
		this._text_o = t17849_o;
		this._text_n = t17850_n;
		this._conditions = PooledBytes.ofInt(8);
		this._conditions.add(0);
	}

	XyChartLexer();

	XyChartLexer._copy(XyChartLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._conditions = other._conditions.copy();
		this._at = other._at;
		this._tokenStart = other._tokenStart;
		this._done = other._done;
	}

	XyChartLexer copy() {
		return XyChartLexer._copy(this);
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<XyChartToken> tokens) {
		XyChartLexer lexer = XyChartLexer.ofCharSpan(text_a, text_o, text_n);
		try {
			while (true) {
				XyChartToken token = lexer.next();
				tokens.add(token);
				int t17852_p;
				if (((t17852_p = token.kind) == 0) || (t17852_p == 1)) {
					if (token.kind != 0) {
						tokens.add(XyChartToken.ofXyChartTokenKindIntInt(0, text_n, 0));
					}
					return;
				}
			}
		} finally {
			lexer._conditions.dispose();
		}
	}

	int get condition {
		return this._conditions.getItem(this._conditions.count - 1);
	}

	void push(int condition) {
		this._conditions.add(condition);
	}

	void pop() {
		if (this._conditions.count > 1) {
			this._conditions.truncate(this._conditions.count - 1);
		}
	}

	XyChartToken next() {
		while (true) {
			if (this._done) {
				return XyChartToken.ofXyChartTokenKindIntInt(0, this._text_n, 0);
			}
			if (this._at >= this._text_n) {
				this._done = true;
			}
			int start = this._at;
			int t17853_s;
			int? kind = ((t17853_s = this.condition) == 5) ? this.stringRules() : (((t17853_s == 6) || (t17853_s == 7)) ? this.accessibilityValue() : ((t17853_s == 8) ? this.multilineRules() : this.inclusiveRules()));
			if (kind != null) {
				return (kind! == 1) ? (XyChartToken.ofXyChartTokenKindIntInt(kind!, start, 0)) : (XyChartToken.ofXyChartTokenKindIntInt(kind!, this._tokenStart, this._at - this._tokenStart));
			}
		}
	}

	int? stringRules() {
		if ((this._at < this._text_n) && (this.text_a[this._text_o + this._at] == 34)) {
			this._at++;
			this.pop();
			return null;
		}
		this._tokenStart = this._at;
		int end = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + this._at, this._text_n - this._at, 34);
		this._at = (end < 0) ? this._text_n : (this._at + end);
		return 21;
	}

	int? accessibilityValue() {
		int kind = (this.condition == 6) ? 9 : 11;
		this._tokenStart = this._at;
		int end = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + this._at, this._text_n - this._at, 10);
		this._at = (end < 0) ? this._text_n : (this._at + end);
		this.pop();
		return kind;
	}

	int? multilineRules() {
		if ((this._at < this._text_n) && (this.text_a[this._text_o + this._at] == 125)) {
			this._at++;
			this.pop();
			return null;
		}
		this._tokenStart = this._at;
		int end = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + this._at, this._text_n - this._at, 125);
		this._at = (end < 0) ? this._text_n : (this._at + end);
		return 12;
	}

	int? inclusiveRules() {
		int condition = this.condition;
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		this._tokenStart = this._at;
		if (rest_n == 0) {
			return 2;
		}
		int c = rest_a[rest_o];
		if (((c == 37) && (rest_n > 1)) && (rest_a[rest_o + 1] == 37)) {
			this._at += XyChartLexer.lineLength(rest_a, rest_o, rest_n);
			return null;
		}
		if ((((c != 125) && (rest_n > 2)) && (rest_a[rest_o + 1] == 37)) && (rest_a[rest_o + 2] == 37)) {
			this._at += 1 + XyChartLexer.lineLength(rest_a, rest_o + 1, rest_n - 1);
			return null;
		}
		if ((c == 10) || (((c == 13) && (rest_n > 1)) && (rest_a[rest_o + 1] == 10))) {
			if ((condition == 1) || (condition == 3)) {
				this._at += (c == 13) ? 2 : 1;
				this.pop();
				return 3;
			}
		}
		if ((c == 10) || (c == 13)) {
			int end = 1;
			int t17854_p;
			while ((end < rest_n) && (((t17854_p = rest_a[rest_o + end]) == 10) || (t17854_p == 13))) {
				end++;
			}
			this._at += end;
			return 3;
		}
		if (XyChartLexer.keyword(rest_a, rest_o, rest_n, "title")) {
			return this.token(5, 7);
		}
		int t17855_p = 0;
		if (XyChartLexer.startsWith(rest_a, rest_o, rest_n, "accTitle") && ((t17855_p = XyChartLexer.accessibilityStart(rest_a, rest_o, rest_n, 58)) > 0)) {
			this.push(6);
			return this.token(t17855_p, 8);
		}
		if (XyChartLexer.startsWith(rest_a, rest_o, rest_n, "accDescr")) {
			int t17856_p;
			if ((t17856_p = XyChartLexer.accessibilityStart(rest_a, rest_o, rest_n, 58)) > 0) {
				this.push(7);
				return this.token(t17856_p, 10);
			}
			int t17857_p;
			if ((t17857_p = XyChartLexer.accessibilityStart(rest_a, rest_o, rest_n, 123)) > 0) {
				this._at += t17857_p;
				this.push(8);
				return null;
			}
		}
		if (XyChartLexer.keyword(rest_a, rest_o, rest_n, "xychart-beta")) {
			return this.token(12, 5);
		}
		if (XyChartLexer.keyword(rest_a, rest_o, rest_n, "xychart")) {
			return this.token(7, 5);
		}
		if (XyChartLexer.startsWith(rest_a, rest_o, rest_n, "vertical")) {
			return this.token(8, 6);
		}
		if (XyChartLexer.startsWith(rest_a, rest_o, rest_n, "horizontal")) {
			return this.token(10, 6);
		}
		if (XyChartLexer.keyword(rest_a, rest_o, rest_n, "x-axis")) {
			this.push(1);
			return this.token(6, 13);
		}
		if (XyChartLexer.keyword(rest_a, rest_o, rest_n, "y-axis")) {
			this.push(1);
			return this.token(6, 14);
		}
		if (condition == 1) {
			if (c == 91) {
				this.push(2);
				return this.token(1, 17);
			}
			if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("-->"), 0, 3)) {
				return this.token(3, 19);
			}
		}
		if (XyChartLexer.keyword(rest_a, rest_o, rest_n, "line")) {
			this.push(3);
			return this.token(4, 15);
		}
		if (XyChartLexer.keyword(rest_a, rest_o, rest_n, "bar")) {
			this.push(3);
			return this.token(3, 16);
		}
		if ((condition == 3) && (c == 91)) {
			this.push(4);
			return this.token(1, 17);
		}
		int t17858_p = 0;
		if (((condition == 1) || (condition == 4)) && ((t17858_p = XyChartLexer.numberLength(rest_a, rest_o, rest_n)) > 0)) {
			return this.token(t17858_p, 20);
		}
		if (((condition == 4) || (condition == 2)) && (c == 93)) {
			this.pop();
			return this.token(1, 18);
		}
		if (XyChartLexer.startsWith(rest_a, rest_o, rest_n, "`)                                    { this.pushState(md_string); }\n<md_string>(?:(?!`\").)+                  { return MD_STR; }\n<md_string>(?:`")) {
			this._at += "`)                                    { this.pushState(md_string); }\n<md_string>(?:(?!`\").)+                  { return MD_STR; }\n<md_string>(?:`".length;
			this.pop();
			return null;
		}
		if (c == 34) {
			this._at++;
			this.push(5);
			return null;
		}
		if (c == 91) {
			return this.token(1, 17);
		} else if (c == 93) {
			return this.token(1, 18);
		}
		if (CharIsAscii.isAsciiLetter(c)) {
			int end = 1;
			while ((end < rest_n) && CharIsAscii.isAsciiLetter(rest_a[rest_o + end])) {
				end++;
			}
			return this.token(end, 24);
		}
		if (c == 58) {
			return this.token(1, 23);
		} else if (c == 43) {
			return this.token(1, 26);
		} else if (c == 44) {
			return this.token(1, 22);
		} else if (c == 61) {
			return this.token(1, 27);
		} else if (c == 42) {
			return this.token(1, 28);
		} else if (c == 35) {
			return this.token(1, 29);
		} else if (c == 95) {
			return this.token(1, 30);
		} else if (c == 46) {
			return this.token(1, 31);
		} else if (c == 38) {
			return this.token(1, 32);
		} else if (c == 45) {
			return this.token(1, 33);
		}
		if (CharIsAscii.isAsciiDigit(c)) {
			return this.token(XyChartLexer.digitsLength(rest_a, rest_o, rest_n, 0), 25);
		}
		if (StateLexer.isSpace(c)) {
			int end = 1;
			while ((end < rest_n) && StateLexer.isSpace(rest_a[rest_o + end])) {
				end++;
			}
			this._at += end;
			return null;
		}
		return (c == 59) ? this.token(1, 4) : 1;
	}

	int token(int length, int kind) {
		this._at += length;
		return kind;
	}

	static int lineLength(Uint16List text_a, int text_o, int text_n) {
		int end = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 10);
		return (end < 0) ? text_n : end;
	}

	static bool startsWith(Uint16List text_a, int text_o, int text_n, String word) {
		return (text_n >= word.length) && Ascii.equalsIgnoreCase(text_a, text_o, word.length, chars(word), 0, word.length);
	}

	static bool keyword(Uint16List text_a, int text_o, int text_n, String word) {
		return XyChartLexer.startsWith(text_a, text_o, text_n, word) && ((text_n == word.length) || (!StateLexer.isWordChar(text_a[text_o + word.length])));
	}

	static int accessibilityStart(Uint16List text_a, int text_o, int text_n, int mark) {
		if (text_n < 8) {
			return 0;
		}
		int at = XyChartLexer.spaceEnd(text_a, text_o, text_n, 8);
		if ((at >= text_n) || (text_a[text_o + at] != mark)) {
			return 0;
		}
		return XyChartLexer.spaceEnd(text_a, text_o, text_n, at + 1);
	}

	static int spaceEnd(Uint16List text_a, int text_o, int text_n, int at) {
		while ((at < text_n) && StateLexer.isSpace(text_a[text_o + at])) {
			at++;
		}
		return at;
	}

	static int digitsLength(Uint16List text_a, int text_o, int text_n, int at) {
		int end = at;
		while ((end < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + end])) {
			end++;
		}
		return end - at;
	}

	static int numberLength(Uint16List text_a, int text_o, int text_n) {
		int t17859_p = 0;
		int at = ((text_n > 0) && (((t17859_p = text_a[text_o]) == 43) || (t17859_p == 45))) ? 1 : 0;
		int digits = XyChartLexer.digitsLength(text_a, text_o, text_n, at);
		if (digits > 0) {
			at += digits;
			if ((((at + 1) < text_n) && (text_a[text_o + at] == 46)) && CharIsAscii.isAsciiDigit(text_a[text_o + (at + 1)])) {
				at += 1 + XyChartLexer.digitsLength(text_a, text_o, text_n, at + 1);
			}
			return at;
		}
		if ((((at + 1) < text_n) && (text_a[text_o + at] == 46)) && CharIsAscii.isAsciiDigit(text_a[text_o + (at + 1)])) {
			return (at + 1) + XyChartLexer.digitsLength(text_a, text_o, text_n, at + 1);
		}
		return 0;
	}
}
