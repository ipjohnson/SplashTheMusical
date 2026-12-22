// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class VennLexer {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	int _at = 0;
	bool _bol = false;
	bool _consumeIndentText = false;
	bool indentMode = false;

	VennLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t17200_o = text_o;
		int t17201_n = text_n;
		this.text_a = text_a;
		this._text_o = t17200_o;
		this._text_n = t17201_n;
	}

	VennLexer();

	VennLexer._copy(VennLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._at = other._at;
		this._bol = other._bol;
		this._consumeIndentText = other._consumeIndentText;
		this.indentMode = other.indentMode;
	}

	VennLexer copy() {
		return VennLexer._copy(this);
	}

	VennToken next() {
		while (true) {
			int start = this._at;
			if (start >= this._text_n) {
				return VennToken.ofVennTokenKindIntInt(1, this._text_n, 0);
			}
			Uint16List rest_a = this.text_a;
			int rest_o = this._text_o + start;
			int rest_n = this._text_n - start;
			if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("%%"), 0, 2) && ((rest_n == 2) || (rest_a[rest_o + 2] != 123))) {
				this._at += VennLexer.lineLength(rest_a, rest_o, rest_n);
				continue;
			}
			if ((((rest_a[rest_o] != 125) && (rest_n >= 3)) && (rest_a[rest_o + 1] == 37)) && (rest_a[rest_o + 2] == 37)) {
				this._at += 1 + VennLexer.lineLength(rest_a, rest_o + 1, rest_n - 1);
				continue;
			}
			if (this._bol) {
				int indent = VennLexer.spacesAndTabs(rest_a, rest_o, rest_n);
				if (indent > 0) {
					Uint16List after_a = rest_a;
					int after_o = rest_o + indent;
					int after_n = rest_n - indent;
					this._at += indent;
					int t17202_p = 0;
					if ((!(after_n == 0)) && (((t17202_p = after_a[after_o]) == 10) || (t17202_p == 13))) {
						continue;
					}
					if ((VennLexer.keyword(after_a, after_o, after_n, "text") > 0) && this.indentMode) {
						this._consumeIndentText = true;
						this._bol = false;
						return VennToken.ofVennTokenKindIntInt(8, start, indent);
					}
					continue;
				}
				int t17203_p;
				if (!(((t17203_p = rest_a[rest_o]) == 10) || (t17203_p == 13))) {
					this.indentMode = false;
					this._bol = false;
					continue;
				}
			}
			int t17204_p;
			if (((t17204_p = rest_a[rest_o]) == 10) || (t17204_p == 13)) {
				int length = 1;
				int t17205_p;
				while ((length < rest_n) && (((t17205_p = rest_a[rest_o + length]) == 10) || (t17205_p == 13))) {
					length++;
				}
				this._at += length;
				this._bol = true;
				return VennToken.ofVennTokenKindIntInt(2, start, length);
			}
			if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("%%"), 0, 2)) {
				this._at += VennLexer.lineLength(rest_a, rest_o, rest_n);
				continue;
			}
			int t17206_p;
			if (((t17206_p = rest_a[rest_o]) == 32) || (t17206_p == 9)) {
				this._at += VennLexer.spacesAndTabs(rest_a, rest_o, rest_n);
				continue;
			}
			(int, int) t17207_t = VennLexer.match(rest_a, rest_o, rest_n);
			int kind = t17207_t.$1;
			int matched = t17207_t.$2;
			if ((kind == 7) && this._consumeIndentText) {
				this._consumeIndentText = false;
				this._at += matched;
				continue;
			}
			this._at += matched;
			return VennToken.ofVennTokenKindIntInt(kind, start, matched);
		}
	}

	static (int, int) match(Uint16List text_a, int text_o, int text_n) {
		int length;
		if ((length = VennLexer.titleLength(text_a, text_o, text_n)) > 0) {
			return (3, length);
		}
		if ((length = VennLexer.keyword(text_a, text_o, text_n, "venn-beta")) > 0) {
			return (4, length);
		}
		if ((length = VennLexer.keyword(text_a, text_o, text_n, "set")) > 0) {
			return (5, length);
		}
		if ((length = VennLexer.keyword(text_a, text_o, text_n, "union")) > 0) {
			return (6, length);
		}
		if ((length = VennLexer.keyword(text_a, text_o, text_n, "text")) > 0) {
			return (7, length);
		}
		if ((length = VennLexer.keyword(text_a, text_o, text_n, "style")) > 0) {
			return (9, length);
		}
		if ((length = VennLexer.bracketLabel(text_a, text_o, text_n)) > 0) {
			return (10, length);
		}
		if ((length = VennLexer.numeric(text_a, text_o, text_n)) > 0) {
			return (11, length);
		}
		if ((length = VennLexer.hexColor(text_a, text_o, text_n)) > 0) {
			return (12, length);
		}
		if ((length = VennLexer.rgb(text_a, text_o, text_n, "rgba(", 4)) > 0) {
			return (13, length);
		}
		if ((length = VennLexer.rgb(text_a, text_o, text_n, "rgb(", 3)) > 0) {
			return (14, length);
		}
		if ((length = VennLexer.identifier(text_a, text_o, text_n)) > 0) {
			return (15, length);
		}
		if (text_a[text_o] == 34) {
			int close = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + 1, text_n - 1, 34);
			if (close >= 0) {
				return (16, close + 2);
			}
		}
		int t17208_s;
		return ((t17208_s = text_a[text_o]) == 44) ? (17, 1) : ((t17208_s == 58) ? (18, 1) : (0, 0));
	}

	static int titleLength(Uint16List text_a, int text_o, int text_n) {
		if (((!VennLexer.startsWithIgnoreCase(text_a, text_o, text_n, "title")) || (text_n < 7)) || (!PreambleParser.isSpace(text_a[text_o + 5]))) {
			return 0;
		}
		int length = 6;
		int t17210_p;
		while ((length < text_n) && (!((((t17210_p = text_a[text_o + length]) == 35) || (t17210_p == 10)) || (t17210_p == 59)))) {
			length++;
		}
		return (length > 6) ? length : 0;
	}

	static int keyword(Uint16List text_a, int text_o, int text_n, String keyword) {
		return (VennLexer.startsWithIgnoreCase(text_a, text_o, text_n, keyword) && ((text_n == keyword.length) || (!VennLexer.isWordChar(text_a[text_o + keyword.length])))) ? keyword.length : 0;
	}

	static int bracketLabel(Uint16List text_a, int text_o, int text_n) {
		if (text_a[text_o] != 91) {
			return 0;
		}
		if ((text_n > 1) && (text_a[text_o + 1] == 34)) {
			int close = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + 2, text_n - 2, 34);
			if (((close >= 0) && ((3 + close) < text_n)) && (text_a[text_o + (3 + close)] == 93)) {
				return close + 4;
			}
		}
		int end = 1;
		int t17211_p;
		while ((end < text_n) && (!(((t17211_p = text_a[text_o + end]) == 93) || (t17211_p == 34)))) {
			end++;
		}
		return (((end > 1) && (end < text_n)) && (text_a[text_o + end] == 93)) ? (end + 1) : 0;
	}

	static int numeric(Uint16List text_a, int text_o, int text_n) {
		int t17212_p;
		int sign = (((t17212_p = text_a[text_o]) == 43) || (t17212_p == 45)) ? 1 : 0;
		int digits = VennLexer.digits(text_a, text_o + sign, text_n - sign);
		if (digits > 0) {
			int end = sign + digits;
			if ((end < text_n) && (text_a[text_o + end] == 46)) {
				int fraction = VennLexer.digits(text_a, text_o + (end + 1), text_n - (end + 1));
				if (fraction > 0) {
					end += 1 + fraction;
				}
			}
			return end;
		}
		if ((sign < text_n) && (text_a[text_o + sign] == 46)) {
			int fraction = VennLexer.digits(text_a, text_o + (sign + 1), text_n - (sign + 1));
			return (fraction > 0) ? ((sign + 1) + fraction) : 0;
		}
		return 0;
	}

	static int hexColor(Uint16List text_a, int text_o, int text_n) {
		if (text_a[text_o] != 35) {
			return 0;
		}
		int length = 1;
		while (((length < text_n) && (length < 9)) && CharIsAscii.isAsciiHexDigit(text_a[text_o + length])) {
			length++;
		}
		return (length >= 4) ? length : 0;
	}

	static int rgb(Uint16List text_a, int text_o, int text_n, String open, int count) {
		if (!VennLexer.startsWithIgnoreCase(text_a, text_o, text_n, open)) {
			return 0;
		}
		int at = open.length;
		for (int i = 0; i < count; i++) {
			at = VennLexer.skipSpace(text_a, text_o, text_n, at);
			int number = at;
			while ((at < text_n) && (CharIsAscii.isAsciiDigit(text_a[text_o + at]) || (text_a[text_o + at] == 46))) {
				at++;
			}
			if (at == number) {
				return 0;
			}
			at = VennLexer.skipSpace(text_a, text_o, text_n, at);
			int separator = (i < (count - 1)) ? 44 : 41;
			if ((at >= text_n) || (text_a[text_o + at] != separator)) {
				return 0;
			}
			at++;
		}
		return at;
	}

	static int identifier(Uint16List text_a, int text_o, int text_n) {
		if ((!CharIsAscii.isAsciiLetter(text_a[text_o])) && (text_a[text_o] != 95)) {
			return 0;
		}
		int length = 1;
		while ((length < text_n) && (VennLexer.isWordChar(text_a[text_o + length]) || (text_a[text_o + length] == 45))) {
			length++;
		}
		return length;
	}

	static int skipSpace(Uint16List text_a, int text_o, int text_n, int at) {
		while ((at < text_n) && PreambleParser.isSpace(text_a[text_o + at])) {
			at++;
		}
		return at;
	}

	static int digits(Uint16List text_a, int text_o, int text_n) {
		int count = 0;
		while ((count < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + count])) {
			count++;
		}
		return count;
	}

	static int spacesAndTabs(Uint16List text_a, int text_o, int text_n) {
		int count = 0;
		int t17213_p;
		while ((count < text_n) && (((t17213_p = text_a[text_o + count]) == 32) || (t17213_p == 9))) {
			count++;
		}
		return count;
	}

	static int lineLength(Uint16List text_a, int text_o, int text_n) {
		int end = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 10);
		return (end < 0) ? text_n : end;
	}

	static bool isWordChar(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}

	static bool startsWithIgnoreCase(Uint16List text_a, int text_o, int text_n, String prefix) {
		if (text_n < prefix.length) {
			return false;
		}
		for (int i = 0; i < prefix.length; i++) {
			int c = text_a[text_o + i];
			int p = prefix.codeUnitAt(i);
			if ((c != p) && (!(CharIsAscii.isAsciiLetter(p) && ((c | 32) == p)))) {
				return false;
			}
		}
		return true;
	}
}
