// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MindmapLexer {
	static final SearchValues LineEnds = SearchValues(Uint16List.fromList([10, 13, 8232, 8233]), 0, 4);
	static final SearchValues IdEnds = SearchValues(chars("([\n){}"), 0, 6);
	static final SearchValues DescriptionEnds = SearchValues(chars(")](}"), 0, 4);
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	PooledBytes _conditions = PooledBytes();
	int _at = 0;
	bool _done = false;

	MindmapLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t13137_o = text_o;
		int t13138_n = text_n;
		this.text_a = text_a;
		this._text_o = t13137_o;
		this._text_n = t13138_n;
		this._conditions = PooledBytes.ofInt(4);
		this._conditions.add(0);
	}

	MindmapLexer();

	MindmapLexer._copy(MindmapLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._conditions = other._conditions.copy();
		this._at = other._at;
		this._done = other._done;
	}

	MindmapLexer copy() {
		return MindmapLexer._copy(this);
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<MindmapToken> tokens) {
		MindmapLexer lexer = MindmapLexer.ofCharSpan(text_a, text_o, text_n);
		try {
			while (true) {
				MindmapToken token = lexer.next();
				tokens.add(token);
				int t13140_p;
				if (((t13140_p = token.kind) == 0) || (t13140_p == 1)) {
					if (token.kind != 0) {
						tokens.add(MindmapToken.ofMindmapTokenKindIntIntByte(0, text_n, 0, 0));
					}
					return;
				}
			}
		} finally {
			lexer._conditions.dispose();
		}
	}

	static int idLength(Uint16List text_a, int text_o, int text_n) {
		int end = SearchValues.indexOfAny(text_a, text_o, text_n, MindmapLexer.IdEnds);
		return (end < 0) ? text_n : end;
	}

	static bool isBareDescription(Uint16List text_a, int text_o, int text_n) {
		return ((!(text_n == 0)) && (text_a[text_o] != 34)) && (!SearchValues.containsAny(text_a, text_o, text_n, MindmapLexer.DescriptionEnds));
	}

	static int ruleBeforeId(Uint16List text_a, int text_o, int text_n) {
		if (MindmapLexer.commentLength(text_a, text_o, text_n) > 0) {
			return 4;
		}
		if (MindmapLexer.isKeyword(text_a, text_o, text_n)) {
			return 3;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(":::"), 0, 3)) {
			return 8;
		}
		if (MindmapLexer.startsWith(text_a, text_o, text_n, "::icon(")) {
			return 7;
		}
		if ((text_n > 0) && PreambleParser.isSpace(text_a[text_o])) {
			return 6;
		}
		return (MindmapLexer.startBracket(text_a, text_o, text_n, Int32List(1)) > 0) ? 9 : 0;
	}

	static int startBracket(Uint16List text_a, int text_o, int text_n, Int32List bracket) {
		bracket[0] = 0;
		if (text_n == 0) {
			return 0;
		}
		int next = (text_n > 1) ? text_a[text_o + 1] : 0;
		int t13141_s = text_a[text_o];
		if ((t13141_s == 45) && (next == 41)) {
			bracket[0] = 0;
			return 2;
		} else if ((t13141_s == 40) && (next == 45)) {
			bracket[0] = 1;
			return 2;
		} else if ((t13141_s == 41) && (next == 41)) {
			bracket[0] = 2;
			return 2;
		} else if (t13141_s == 41) {
			bracket[0] = 3;
			return 1;
		} else if ((t13141_s == 40) && (next == 40)) {
			bracket[0] = 4;
			return 2;
		} else if ((t13141_s == 123) && (next == 123)) {
			bracket[0] = 5;
			return 2;
		} else if (t13141_s == 40) {
			bracket[0] = 6;
			return 1;
		} else if (t13141_s == 91) {
			bracket[0] = 7;
			return 1;
		} else {
			return 0;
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

	MindmapToken next() {
		while (true) {
			if (this._done) {
				return MindmapToken.ofMindmapTokenKindIntIntByte(0, this._text_n, 0, 0);
			}
			if (this._at >= this._text_n) {
				this._done = true;
			}
			List<bool> matched = List<bool>.filled(1, false);
			MindmapToken token = this.rule(matched);
			if (!matched[0]) {
				return (this._at >= this._text_n) ? (MindmapToken.ofMindmapTokenKindIntIntByte(0, this._text_n, 0, 0)) : (MindmapToken.ofMindmapTokenKindIntIntByte(1, this._at, 0, 0));
			}
			if (!(token.kind == 0)) {
				return token;
			}
		}
	}

	MindmapToken rule(List<bool> matched) {
		matched[0] = true;
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		int t13143_s = this.condition;
		if (t13143_s == 0) {
			return this.initialRule(rest_a, rest_o, rest_n, matched);
		} else if (t13143_s == 1) {
			return this.nodeRule(rest_a, rest_o, rest_n, matched);
		} else if (t13143_s == 2) {
			if (!(rest_n == 0)) {
				if (rest_a[rest_o] == 34) {
					this.pop();
					return this.skip(1);
				}
				return this.token(10, MindmapLexer.notAny(rest_a, rest_o, rest_n, 34), 0);
			}
		} else if (t13143_s == 3) {
			if (!(rest_n == 0)) {
				int t13144_p;
				if (!(((t13144_p = rest_a[rest_o]) == 96) || (t13144_p == 34))) {
					int t13145_p;
					return this.token(10, ((t13145_p = CharSpan.indexOfAnyCharSpanCharChar(rest_a, rest_o, rest_n, 96, 34)) >= 0) ? t13145_p : rest_n, 0);
				}
				if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("`\""), 0, 2)) {
					this.pop();
					return this.skip(2);
				}
			}
		} else if (t13143_s == 4) {
			if (!(rest_n == 0)) {
				if (rest_a[rest_o] == 41) {
					this.pop();
					return this.skip(1);
				}
				return this.token(7, MindmapLexer.notAny(rest_a, rest_o, rest_n, 41), 0);
			}
		} else if (t13143_s == 5) {
			if (!(rest_n == 0)) {
				int t13146_p;
				if (!((t13146_p = SearchValues.indexOfAny(rest_a, rest_o, rest_n, MindmapLexer.LineEnds)) == 0)) {
					this.pop();
					return this.token(8, (t13146_p < 0) ? rest_n : t13146_p, 0);
				}
				if (rest_a[rest_o] == 10) {
					this.pop();
					return this.skip(1);
				}
			}
		}
		matched[0] = false;
		return MindmapToken();
	}

	MindmapToken initialRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		if (rest_n == 0) {
			return this.token(2, 0, 0);
		}
		int t13147_p;
		if ((t13147_p = MindmapLexer.commentLength(rest_a, rest_o, rest_n)) > 0) {
			return this.token(4, t13147_p, 0);
		}
		if (MindmapLexer.isKeyword(rest_a, rest_o, rest_n)) {
			return this.token(3, 7, 0);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(":::"), 0, 3)) {
			this.push(5);
			return this.skip(3);
		}
		if (MindmapLexer.startsWith(rest_a, rest_o, rest_n, "::icon(")) {
			this.push(4);
			return this.skip(7);
		}
		int space = MindmapLexer.spaces(rest_a, rest_o, rest_n);
		int t13148_p = 0;
		if ((space > 1) && ((t13148_p = CharSpan.lastIndexOfCharSpanChar(rest_a, rest_o + 1, space - 1, 10)) >= 0)) {
			return this.token(4, t13148_p + 2, 0);
		}
		if (rest_a[rest_o] == 10) {
			int t13149_p;
			return this.token(5, ((t13149_p = CharSpan.indexOfAnyExceptCharSpanChar(rest_a, rest_o, rest_n, 10)) >= 0) ? t13149_p : rest_n, 0);
		}
		Int32List bracket = Int32List(1);
		int t13150_p;
		if ((t13150_p = MindmapLexer.startBracket(rest_a, rest_o, rest_n, bracket)) > 0) {
			this.push(1);
			return this.token(9, t13150_p, bracket[0]);
		}
		if (space > 0) {
			return this.token(6, space, 0);
		}
		int t13151_p;
		if ((t13151_p = MindmapLexer.idLength(rest_a, rest_o, rest_n)) > 0) {
			return this.token(12, t13151_p, 0);
		}
		matched[0] = false;
		return MindmapToken();
	}

	MindmapToken nodeRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		if (rest_n == 0) {
			matched[0] = false;
			return MindmapToken();
		}
		int next = (rest_n > 1) ? rest_a[rest_o + 1] : 0;
		int t13152_s = rest_a[rest_o];
		if ((t13152_s == 34) && (next == 96)) {
			this.push(3);
			return this.skip(2);
		} else if (t13152_s == 34) {
			this.push(2);
			return this.skip(1);
		} else if (t13152_s == 41) {
			this.pop();
			return (next == 41) ? this.token(11, 2, 0) : this.token(11, 1, 1);
		} else if (t13152_s == 93) {
			this.pop();
			return this.token(11, 1, 0);
		} else if ((t13152_s == 125) && (next == 125)) {
			this.pop();
			return this.token(11, 2, 0);
		} else if (t13152_s == 40) {
			this.pop();
			return this.token(11, ((next == 45) || (next == 40)) ? 2 : 1, 0);
		} else if ((t13152_s == 45) && (next == 41)) {
			this.pop();
			return this.token(11, 2, 0);
		} else if (t13152_s == 125) {
			int t13153_p;
			return this.token(10, ((t13153_p = SearchValues.indexOfAny(rest_a, rest_o, rest_n, MindmapLexer.LineEnds)) >= 0) ? t13153_p : rest_n, 0);
		} else {
			int t13154_p;
			return this.token(10, ((t13154_p = SearchValues.indexOfAny(rest_a, rest_o, rest_n, MindmapLexer.DescriptionEnds)) >= 0) ? t13154_p : rest_n, 0);
		}
	}

	static int commentLength(Uint16List rest_a, int rest_o, int rest_n) {
		int space = MindmapLexer.spaces(rest_a, rest_o, rest_n);
		if (!CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o + space, rest_n - space, chars("%%"), 0, 2)) {
			return 0;
		}
		Uint16List line_a = rest_a;
		int line_o = rest_o + (space + 2);
		int line_n = rest_n - (space + 2);
		int t13155_p;
		return (space + 2) + (((t13155_p = SearchValues.indexOfAny(line_a, line_o, line_n, MindmapLexer.LineEnds)) >= 0) ? t13155_p : line_n);
	}

	static bool isKeyword(Uint16List rest_a, int rest_o, int rest_n) {
		return MindmapLexer.startsWith(rest_a, rest_o, rest_n, "mindmap") && ((rest_n == 7) || (!FlowchartText.isWordChar(rest_a[rest_o + 7])));
	}

	MindmapToken token(int kind, int length, int value) {
		MindmapToken token = MindmapToken.ofMindmapTokenKindIntIntByte(kind, this._at, length, value);
		this._at += length;
		return token;
	}

	MindmapToken skip(int length) {
		this._at += length;
		return MindmapToken();
	}

	static bool startsWith(Uint16List rest_a, int rest_o, int rest_n, String text) {
		if (rest_n < text.length) {
			return false;
		}
		for (int i = 0; i < text.length; i++) {
			int c = rest_a[rest_o + i];
			int want = text.codeUnitAt(i);
			if ((c != want) && (!((CharIsAscii.isAsciiLetter(want) && CharIsAscii.isAsciiLetter(c)) && ((c | 32) == (want | 32))))) {
				return false;
			}
		}
		return true;
	}

	static int notAny(Uint16List rest_a, int rest_o, int rest_n, int stop) {
		int at = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, stop);
		return (at < 0) ? rest_n : at;
	}

	static int spaces(Uint16List rest_a, int rest_o, int rest_n) {
		int at = 0;
		while ((at < rest_n) && PreambleParser.isSpace(rest_a[rest_o + at])) {
			at++;
		}
		return at;
	}
}
