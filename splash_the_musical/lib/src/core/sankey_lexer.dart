// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SankeyLexer {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	int _at = 0;

	SankeyLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t14461_o = text_o;
		int t14462_n = text_n;
		this.text_a = text_a;
		this._text_o = t14461_o;
		this._text_n = t14462_n;
	}

	SankeyLexer();

	SankeyLexer._copy(SankeyLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._at = other._at;
	}

	SankeyLexer copy() {
		return SankeyLexer._copy(this);
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<SankeyToken> tokens) {
		SankeyLexer lexer = SankeyLexer.ofCharSpan(text_a, text_o, text_n);
		if (!lexer.header(tokens)) {
			tokens.add(SankeyToken.ofSankeyTokenKindIntInt(1, 0, 0));
			tokens.add(SankeyToken.ofSankeyTokenKindIntInt(0, 0, 0));
			return;
		}
		lexer.csv(tokens);
	}

	bool header(PooledList<SankeyToken> tokens) {
		int length = this.keyword("sankey-beta") ? "sankey-beta".length : (this.keyword("sankey") ? "sankey".length : 0);
		if (length == 0) {
			return false;
		}
		tokens.add(SankeyToken.ofSankeyTokenKindIntInt(2, 0, length));
		this._at = length;
		return true;
	}

	bool keyword(String keyword) {
		return ((this._text_n >= keyword.length) && Ascii.equalsIgnoreCase(this.text_a, this._text_o, keyword.length, chars(keyword), 0, keyword.length)) && ((this._text_n == keyword.length) || (!SankeyLexer.isWordChar(this.text_a[this._text_o + keyword.length])));
	}

	void csv(PooledList<SankeyToken> tokens) {
		while (true) {
			if (this._at == this._text_n) {
				this.add(tokens, 3, 0);
				this.add(tokens, 0, 0);
				return;
			}
			int c = this.text_a[this._text_o + this._at];
			if (c == 10) {
				this.add(tokens, 4, 1);
			} else if (((c == 13) && ((this._at + 1) < this._text_n)) && (this.text_a[this._text_o + (this._at + 1)] == 10)) {
				this.add(tokens, 4, 2);
			} else if (c == 44) {
				this.add(tokens, 5, 1);
			} else if (c == 34) {
				this.add(tokens, 6, 1);
				if (!this.escaped(tokens)) {
					return;
				}
			} else {
				int end = this._at;
				while ((end < this._text_n) && SankeyLexer.isTextData(this.text_a[this._text_o + end])) {
					end++;
				}
				int length = end - this._at;
				this.add(tokens, 8, length);
				if (length == 0) {
					this.add(tokens, 1, 0);
					this.add(tokens, 0, 0);
					return;
				}
			}
		}
	}

	bool escaped(PooledList<SankeyToken> tokens) {
		while (true) {
			if (this._at == this._text_n) {
				this.add(tokens, 7, 0);
				this.add(tokens, 0, 0);
				return false;
			}
			if ((this.text_a[this._text_o + this._at] == 34) && (((this._at + 1) == this._text_n) || (this.text_a[this._text_o + (this._at + 1)] != 34))) {
				this.add(tokens, 6, 1);
				return true;
			}
			int end = this._at;
			while (end < this._text_n) {
				int c = this.text_a[this._text_o + end];
				if (SankeyLexer.isTextData(c) || (((c == 44) || (c == 13)) || (c == 10))) {
					end++;
				} else if (((c == 34) && ((end + 1) < this._text_n)) && (this.text_a[this._text_o + (end + 1)] == 34)) {
					end += 2;
				} else {
					break;
				}
			}
			int length = end - this._at;
			this.add(tokens, 7, length);
			if (length == 0) {
				this.add(tokens, 1, 0);
				this.add(tokens, 0, 0);
				return false;
			}
		}
	}

	void add(PooledList<SankeyToken> tokens, int kind, int length) {
		tokens.add(SankeyToken.ofSankeyTokenKindIntInt(kind, this._at, length));
		this._at += length;
	}

	static bool isTextData(int c) {
		return (((c >= 32) && (c <= 126)) && (!(c == 34))) && (!(c == 44));
	}

	static bool isWordChar(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}
}
