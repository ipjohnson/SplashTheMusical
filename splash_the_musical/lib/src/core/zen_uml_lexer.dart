// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlLexer {
	static final List<String?> Units = ZenUmlLexer.buildUnits();
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	int _at = 0;
	int _lineStart = 0;

	ZenUmlLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t18463_o = text_o;
		int t18464_n = text_n;
		this.text_a = text_a;
		this._text_o = t18463_o;
		this._text_n = t18464_n;
	}

	ZenUmlLexer();

	ZenUmlLexer._copy(ZenUmlLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._at = other._at;
		this._lineStart = other._lineStart;
	}

	ZenUmlLexer copy() {
		return ZenUmlLexer._copy(this);
	}

	static List<String?> buildUnits() {
		return <String?>["milliseconds", "millisecond", "ms", "seconds", "second", "secs", "sec", "s", "minutes", "minute", "mins", "min", "hours", "hour", "hrs", "hr", "h", "days", "day", "d", "weeks", "week", "w", "KiB", "MiB", "GiB", "TiB", "KB", "MB", "GB", "TB", "kb", "mb", "gb", "tb", "B", "rem", "em", "px", "mm", "cm", "km", "m", "mg", "kg", "g"];
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<ZenUmlToken> tokens) {
		ZenUmlLexer lexer = ZenUmlLexer.ofCharSpan(text_a, text_o, text_n);
		lexer.run(tokens);
	}

	static bool isBareName(Uint16List text_a, int text_o, int text_n) {
		if (text_n == 0) {
			return false;
		}
		ZenUmlLexer lexer = ZenUmlLexer.ofCharSpan(text_a, text_o, text_n);
		lexer._lineStart = -1;
		ZenUmlToken token = lexer.next();
		int t18465_p = 0;
		return (token.length == text_n) && (((t18465_p = token.kind) == 63) || (t18465_p == 68));
	}

	void run(PooledList<ZenUmlToken> tokens) {
		while (this._at < this._text_n) {
			ZenUmlToken token = this.next();
			tokens.add(token);
			this._at = token.end;
			if (token.kind == 8) {
				this.restOfLine(tokens, 9, 10);
			} else if (token.kind == 5) {
				this.restOfLine(tokens, 6, 7);
			} else if (token.kind == 2) {
				this._lineStart = this._at;
			}
		}
		tokens.add(ZenUmlToken.ofZenUmlTokenKindIntInt(0, this._text_n, 0));
	}

	void restOfLine(PooledList<ZenUmlToken> tokens, int content, int end) {
		int stop = this._at + ZenUmlLexer.lineLength(this.text_a, this._text_o + this._at, this._text_n - this._at);
		if (stop > this._at) {
			tokens.add(ZenUmlToken.ofZenUmlTokenKindIntInt(content, this._at, stop - this._at));
			this._at = stop;
		}
		if (this._at < this._text_n) {
			tokens.add(ZenUmlToken.ofZenUmlTokenKindIntInt(end, this._at, 1));
			this._at++;
			this._lineStart = this._at;
		}
	}

	ZenUmlToken next() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		int c = rest_a[rest_o];
		List<ZenUmlToken?> best = List<ZenUmlToken?>.filled(1, null);
		best[0] = ZenUmlToken.ofZenUmlTokenKindIntInt(71, this._at, 0);
		if ((c == 32) || (c == 9)) {
			ZenUmlLexer.offer(best, 1, ZenUmlLexer.spaces(rest_a, rest_o, rest_n));
		} else if ((c == 13) || (c == 10)) {
			return ZenUmlToken.ofZenUmlTokenKindIntInt(2, this._at, 1);
		} else if (c == 58) {
			return ZenUmlToken.ofZenUmlTokenKindIntInt(8, this._at, 1);
		} else if (c == 60) {
			ZenUmlLexer.offer(best, 11, CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("<<"), 0, 2) ? 2 : 0);
			ZenUmlLexer.offer(best, 23, 1);
			ZenUmlLexer.offer(best, 25, CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("<="), 0, 2) ? 2 : 0);
		} else if (c == 62) {
			ZenUmlLexer.offer(best, 12, CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(">>"), 0, 2) ? 2 : 0);
			ZenUmlLexer.offer(best, 22, 1);
			ZenUmlLexer.offer(best, 24, CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(">="), 0, 2) ? 2 : 0);
		} else if (c == 45) {
			ZenUmlLexer.offer(best, 13, CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("-->"), 0, 3) ? 3 : 0);
			ZenUmlLexer.offer(best, 14, CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("->"), 0, 2) ? 2 : 0);
			ZenUmlLexer.offer(best, 27, 1);
		} else if (c == 35) {
			int hex = ZenUmlLexer.hexDigits(rest_a, rest_o + 1, rest_n - 1);
			ZenUmlLexer.offer(best, 15, (hex > 0) ? (hex + 1) : 0);
		} else if (c == 91) {
			ZenUmlLexer.offer(best, 16, 1);
		} else if (c == 93) {
			ZenUmlLexer.offer(best, 17, 1);
		} else if (c == 124) {
			ZenUmlLexer.offer(best, 18, CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("||"), 0, 2) ? 2 : 0);
		} else if (c == 38) {
			ZenUmlLexer.offer(best, 19, CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("&&"), 0, 2) ? 2 : 0);
		} else if (c == 61) {
			ZenUmlLexer.offer(best, 20, CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("=="), 0, 2) ? 2 : 0);
			ZenUmlLexer.offer(best, 35, 1);
		} else if (c == 33) {
			ZenUmlLexer.offer(best, 21, CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("!="), 0, 2) ? 2 : 0);
			ZenUmlLexer.offer(best, 32, 1);
		} else if (c == 43) {
			ZenUmlLexer.offer(best, 26, 1);
		} else if (c == 42) {
			ZenUmlLexer.offer(best, 28, 1);
		} else if (c == 47) {
			ZenUmlLexer.offer(best, 29, 1);
			ZenUmlLexer.offer(best, 4, CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("//"), 0, 2) ? ZenUmlLexer.lineLength(rest_a, rest_o, rest_n) : 0);
		} else if (c == 37) {
			ZenUmlLexer.offer(best, 30, 1);
		} else if (c == 94) {
			ZenUmlLexer.offer(best, 31, 1);
		} else if (c == 59) {
			ZenUmlLexer.offer(best, 33, 1);
		} else if (c == 44) {
			ZenUmlLexer.offer(best, 34, 1);
		} else if (c == 40) {
			ZenUmlLexer.offer(best, 36, 1);
		} else if (c == 41) {
			ZenUmlLexer.offer(best, 37, 1);
		} else if (c == 123) {
			ZenUmlLexer.offer(best, 38, 1);
		} else if (c == 125) {
			ZenUmlLexer.offer(best, 39, 1);
		} else if (c == 64) {
			int annotation = 1 + ZenUmlLexer.annotationChars(rest_a, rest_o + 1, rest_n - 1);
			ZenUmlLexer.offer(best, ZenUmlLexer.annotationKind(rest_a, rest_o, annotation), annotation);
		} else if (c == 46) {
			ZenUmlLexer.offer(best, 62, 1);
			ZenUmlLexer.number(rest_a, rest_o, rest_n, 0, best);
		} else if (c == 34) {
			ZenUmlLexer.string(rest_a, rest_o, rest_n, best);
		} else if (c == 36) {
			int money = ZenUmlLexer.money(rest_a, rest_o + 1, rest_n - 1);
			ZenUmlLexer.offer(best, 66, (money > 0) ? (money + 1) : 0);
		} else {
			if (CharIsAscii.isAsciiDigit(c)) {
				ZenUmlLexer.number(rest_a, rest_o, rest_n, ZenUmlLexer.digits(rest_a, rest_o, rest_n), best);
			} else if (ZenUmlLexer.isNameStart(c)) {
				int length = 1 + ZenUmlLexer.nameParts(rest_a, rest_o + 1, rest_n - 1);
				ZenUmlLexer.offer(best, this.word(rest_a, rest_o, length), length);
			}
		}
		ZenUmlLexer.offer(best, 71, 1);
		if (this._at == this._lineStart) {
			ZenUmlLexer.offer(best, 72, ZenUmlLexer.divider(rest_a, rest_o, rest_n));
		}
		return best[0]!;
	}

	static void offer(List<ZenUmlToken?> best, int kind, int length) {
		if (length > best[0]!.length) {
			best[0] = ZenUmlToken.ofZenUmlTokenKindIntInt(kind, best[0]!.start, length);
		}
	}

	int word(Uint16List word_a, int word_o, int word_n) {
		return (((CharSpan.isText(word_a, word_o, word_n, "const") || CharSpan.isText(word_a, word_o, word_n, "readonly")) || CharSpan.isText(word_a, word_o, word_n, "static")) || CharSpan.isText(word_a, word_o, word_n, "await")) ? 3 : ((CharSpan.isText(word_a, word_o, word_n, "title") && this.isTitle()) ? 5 : (CharSpan.isText(word_a, word_o, word_n, "true") ? 40 : (CharSpan.isText(word_a, word_o, word_n, "false") ? 41 : ((CharSpan.isText(word_a, word_o, word_n, "nil") || CharSpan.isText(word_a, word_o, word_n, "null")) ? 42 : (CharSpan.isText(word_a, word_o, word_n, "if") ? 43 : (CharSpan.isText(word_a, word_o, word_n, "else") ? 44 : (((((CharSpan.isText(word_a, word_o, word_n, "while") || CharSpan.isText(word_a, word_o, word_n, "for")) || CharSpan.isText(word_a, word_o, word_n, "foreach")) || CharSpan.isText(word_a, word_o, word_n, "forEach")) || CharSpan.isText(word_a, word_o, word_n, "loop")) ? 45 : (CharSpan.isText(word_a, word_o, word_n, "return") ? 46 : (CharSpan.isText(word_a, word_o, word_n, "new") ? 47 : (CharSpan.isText(word_a, word_o, word_n, "par") ? 48 : (CharSpan.isText(word_a, word_o, word_n, "group") ? 49 : (CharSpan.isText(word_a, word_o, word_n, "opt") ? 50 : (CharSpan.isText(word_a, word_o, word_n, "critical") ? 51 : ((CharSpan.isText(word_a, word_o, word_n, "section") || CharSpan.isText(word_a, word_o, word_n, "frame")) ? 52 : (CharSpan.isText(word_a, word_o, word_n, "ref") ? 53 : (CharSpan.isText(word_a, word_o, word_n, "as") ? 54 : (CharSpan.isText(word_a, word_o, word_n, "try") ? 55 : (CharSpan.isText(word_a, word_o, word_n, "catch") ? 56 : (CharSpan.isText(word_a, word_o, word_n, "finally") ? 57 : (CharSpan.isText(word_a, word_o, word_n, "in") ? 58 : 63))))))))))))))))))));
	}

	bool isTitle() {
		int at = 0;
		while (at < this._at) {
			if (CharSpan.startsWithCharSpanCharSpan(this.text_a, this._text_o + at, this._text_n - at, chars("//"), 0, 2)) {
				int end = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + at, this._at - at, 10);
				if (end < 0) {
					return false;
				}
				at += end + 1;
			} else if (PreambleParser.isSpace(this.text_a[this._text_o + at])) {
				at++;
			} else {
				return false;
			}
		}
		int next = this._at + "title".length;
		int t18466_p;
		while ((next < this._text_n) && (((t18466_p = this.text_a[this._text_o + next]) == 32) || (t18466_p == 9))) {
			next++;
		}
		int t18467_p = 0;
		return (next >= this._text_n) || (!((((t18467_p = this.text_a[this._text_o + next]) == 46) || (t18467_p == 61)) || (t18467_p == 40)));
	}

	static int annotationKind(Uint16List text_a, int text_o, int text_n) {
		return (CharSpan.isText(text_a, text_o, text_n, "@Starter") || CharSpan.isText(text_a, text_o, text_n, "@starter")) ? 59 : ((((CharSpan.isText(text_a, text_o, text_n, "@Return") || CharSpan.isText(text_a, text_o, text_n, "@return")) || CharSpan.isText(text_a, text_o, text_n, "@Reply")) || CharSpan.isText(text_a, text_o, text_n, "@reply")) ? 60 : 61);
	}

	static void number(Uint16List rest_a, int rest_o, int rest_n, int digits, List<ZenUmlToken?> best) {
		if (digits > 0) {
			ZenUmlLexer.offer(best, 64, digits);
			int fraction = ((digits < rest_n) && (rest_a[rest_o + digits] == 46)) ? ((digits + 1) + ZenUmlLexer.digits(rest_a, rest_o + (digits + 1), rest_n - (digits + 1))) : 0;
			ZenUmlLexer.offer(best, 65, fraction);
			ZenUmlLexer.unit(rest_a, rest_o, rest_n, digits, best);
			if (fraction > 0) {
				ZenUmlLexer.unit(rest_a, rest_o, rest_n, fraction, best);
			}
			if ((digits < rest_n) && ZenUmlLexer.isLetter(rest_a[rest_o + digits])) {
				ZenUmlLexer.offer(best, 68, (digits + 1) + ZenUmlLexer.nameParts(rest_a, rest_o + (digits + 1), rest_n - (digits + 1)));
			}
			return;
		}
		int after = 1 + ZenUmlLexer.digits(rest_a, rest_o + 1, rest_n - 1);
		if (after > 1) {
			ZenUmlLexer.offer(best, 65, ZenUmlLexer.predicatedFraction(rest_a, rest_o, rest_n, after));
			ZenUmlLexer.unit(rest_a, rest_o, rest_n, after, best);
		}
	}

	static int predicatedFraction(Uint16List rest_a, int rest_o, int rest_n, int after) {
		for (int end = after; end > 1; end--) {
			if ((end >= rest_n) || (!ZenUmlLexer.isNameStart(rest_a[rest_o + end]))) {
				return end;
			}
		}
		return 0;
	}

	static void unit(Uint16List rest_a, int rest_o, int rest_n, int at, List<ZenUmlToken?> best) {
		List<String?> t18468_a = ZenUmlLexer.Units;
		int t18469_o = 0;
		int t18470_n = ZenUmlLexer.Units.length;
		for (int t18471_i = 0; t18471_i < t18470_n; t18471_i++) {
			String unit = t18468_a[t18469_o + t18471_i]!;
			{
				if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o + at, rest_n - at, chars(unit), 0, unit.length)) {
					ZenUmlLexer.offer(best, 67, at + unit.length);
				}
			}
		}
	}

	static int money(Uint16List rest_a, int rest_o, int rest_n) {
		int digits = ZenUmlLexer.digits(rest_a, rest_o, rest_n);
		if (digits > 0) {
			return ((digits < rest_n) && (rest_a[rest_o + digits] == 46)) ? ((digits + 1) + ZenUmlLexer.digits(rest_a, rest_o + (digits + 1), rest_n - (digits + 1))) : digits;
		}
		return ((rest_n > 1) && (rest_a[rest_o] == 46)) ? ZenUmlLexer.predicatedFraction(rest_a, rest_o, rest_n, 1 + ZenUmlLexer.digits(rest_a, rest_o + 1, rest_n - 1)) : 0;
	}

	static void string(Uint16List rest_a, int rest_o, int rest_n, List<ZenUmlToken?> best) {
		int closed = 0;
		int at = 1;
		int t18472_p;
		while ((at < rest_n) && (!(((t18472_p = rest_a[rest_o + at]) == 13) || (t18472_p == 10)))) {
			if (rest_a[rest_o + at] == 34) {
				closed = at + 1;
				if (((at + 1) < rest_n) && (rest_a[rest_o + (at + 1)] == 34)) {
					at += 2;
					continue;
				}
				break;
			}
			at++;
		}
		ZenUmlLexer.offer(best, 69, closed);
		ZenUmlLexer.offer(best, 70, at);
	}

	static int divider(Uint16List rest_a, int rest_o, int rest_n) {
		int space = ZenUmlLexer.spaces(rest_a, rest_o, rest_n);
		return CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o + space, rest_n - space, chars("=="), 0, 2) ? (space + ZenUmlLexer.lineLength(rest_a, rest_o + space, rest_n - space)) : 0;
	}

	static int lineLength(Uint16List rest_a, int rest_o, int rest_n) {
		int end = CharSpan.indexOfAnyCharSpanCharChar(rest_a, rest_o, rest_n, 13, 10);
		return (end < 0) ? rest_n : end;
	}

	static int spaces(Uint16List text_a, int text_o, int text_n) {
		int at = 0;
		int t18473_p;
		while ((at < text_n) && (((t18473_p = text_a[text_o + at]) == 32) || (t18473_p == 9))) {
			at++;
		}
		return at;
	}

	static int digits(Uint16List text_a, int text_o, int text_n) {
		int at = 0;
		while ((at < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + at])) {
			at++;
		}
		return at;
	}

	static int hexDigits(Uint16List text_a, int text_o, int text_n) {
		int at = 0;
		while ((at < text_n) && CharIsAscii.isAsciiHexDigit(text_a[text_o + at])) {
			at++;
		}
		return at;
	}

	static int annotationChars(Uint16List text_a, int text_o, int text_n) {
		int at = 0;
		while ((at < text_n) && (CharIsAscii.isAsciiLetterOrDigit(text_a[text_o + at]) || (text_a[text_o + at] == 95))) {
			at++;
		}
		return at;
	}

	static int nameParts(Uint16List text_a, int text_o, int text_n) {
		int at = 0;
		while ((at < text_n) && ZenUmlLexer.isNamePart(text_a[text_o + at])) {
			at++;
		}
		return at;
	}

	static bool isLetter(int c) {
		int t18474_p;
		return (((((t18474_p = CharCategory.getUnicodeCategoryChar(c)) == 0) || (t18474_p == 1)) || (t18474_p == 2)) || (t18474_p == 3)) || (t18474_p == 4);
	}

	static bool isNameStart(int c) {
		return (c == 95) || ZenUmlLexer.isLetter(c);
	}

	static bool isNamePart(int c) {
		return ZenUmlLexer.isNameStart(c) || (CharCategory.getUnicodeCategoryChar(c) == 8);
	}
}
