// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4Lexer {
	static final SearchValues LineEnds = SearchValues(Uint16List.fromList([10, 13, 8232, 8233]), 0, 4);
	static final SearchValues TitleEnds = SearchValues(chars("#\n;"), 0, 3);
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	bool _hasDirection = false;
	PooledBytes _conditions = PooledBytes();
	int _at = 0;
	bool _done = false;
	int _directionLineEnd = 0;
	int _lastDirection = 0;

	C4Lexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t7664_o = text_o;
		int t7665_n = text_n;
		this.text_a = text_a;
		this._text_o = t7664_o;
		this._text_n = t7665_n;
		this._hasDirection = CharSpan.containsCharSpanCharSpan(text_a, text_o, text_n, chars("direction"), 0, 9);
		this._conditions = PooledBytes.ofInt(8);
		this._conditions.add(0);
		this._directionLineEnd = -1;
	}

	C4Lexer();

	C4Lexer._copy(C4Lexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._hasDirection = other._hasDirection;
		this._conditions = other._conditions.copy();
		this._at = other._at;
		this._done = other._done;
		this._directionLineEnd = other._directionLineEnd;
		this._lastDirection = other._lastDirection;
	}

	C4Lexer copy() {
		return C4Lexer._copy(this);
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<C4Token> tokens) {
		C4Lexer lexer = C4Lexer.ofCharSpan(text_a, text_o, text_n);
		try {
			while (true) {
				C4Token token = lexer.next();
				tokens.add(token);
				int t7667_p;
				if ((((t7667_p = token.kind) == 0) || (t7667_p == 1)) || (t7667_p == 5)) {
					if (token.kind != 0) {
						tokens.add(C4Token.ofC4TokenKindIntIntByte(0, text_n, 0, 0));
					}
					return;
				}
			}
		} finally {
			lexer._conditions.dispose();
		}
	}

	static int keyword(Uint16List word_a, int word_o, int word_n, Int32List value) {
		value[0] = 0;
		return CharSpan.isText(word_a, word_o, word_n, "C4Context") ? C4Lexer.value(13, 0, value) : (CharSpan.isText(word_a, word_o, word_n, "C4Container") ? C4Lexer.value(13, 1, value) : (CharSpan.isText(word_a, word_o, word_n, "C4Component") ? C4Lexer.value(13, 2, value) : (CharSpan.isText(word_a, word_o, word_n, "C4Dynamic") ? C4Lexer.value(13, 3, value) : (CharSpan.isText(word_a, word_o, word_n, "C4Deployment") ? C4Lexer.value(13, 4, value) : (CharSpan.isText(word_a, word_o, word_n, "Person_Ext") ? C4Lexer.value(14, 1, value) : (CharSpan.isText(word_a, word_o, word_n, "Person") ? C4Lexer.value(14, 0, value) : (CharSpan.isText(word_a, word_o, word_n, "SystemQueue_Ext") ? C4Lexer.value(14, 7, value) : (CharSpan.isText(word_a, word_o, word_n, "SystemDb_Ext") ? C4Lexer.value(14, 6, value) : (CharSpan.isText(word_a, word_o, word_n, "System_Ext") ? C4Lexer.value(14, 5, value) : (CharSpan.isText(word_a, word_o, word_n, "SystemQueue") ? C4Lexer.value(14, 4, value) : (CharSpan.isText(word_a, word_o, word_n, "SystemDb") ? C4Lexer.value(14, 3, value) : (CharSpan.isText(word_a, word_o, word_n, "System") ? C4Lexer.value(14, 2, value) : (CharSpan.isText(word_a, word_o, word_n, "Boundary") ? C4Lexer.value(15, 0, value) : (CharSpan.isText(word_a, word_o, word_n, "Enterprise_Boundary") ? C4Lexer.value(15, 1, value) : (CharSpan.isText(word_a, word_o, word_n, "System_Boundary") ? C4Lexer.value(15, 2, value) : (CharSpan.isText(word_a, word_o, word_n, "ContainerQueue_Ext") ? C4Lexer.value(14, 13, value) : (CharSpan.isText(word_a, word_o, word_n, "ContainerDb_Ext") ? C4Lexer.value(14, 12, value) : (CharSpan.isText(word_a, word_o, word_n, "Container_Ext") ? C4Lexer.value(14, 11, value) : (CharSpan.isText(word_a, word_o, word_n, "ContainerQueue") ? C4Lexer.value(14, 10, value) : (CharSpan.isText(word_a, word_o, word_n, "ContainerDb") ? C4Lexer.value(14, 9, value) : (CharSpan.isText(word_a, word_o, word_n, "Container") ? C4Lexer.value(14, 8, value) : (CharSpan.isText(word_a, word_o, word_n, "Container_Boundary") ? C4Lexer.value(15, 3, value) : (CharSpan.isText(word_a, word_o, word_n, "ComponentQueue_Ext") ? C4Lexer.value(14, 19, value) : (CharSpan.isText(word_a, word_o, word_n, "ComponentDb_Ext") ? C4Lexer.value(14, 18, value) : (CharSpan.isText(word_a, word_o, word_n, "Component_Ext") ? C4Lexer.value(14, 17, value) : (CharSpan.isText(word_a, word_o, word_n, "ComponentQueue") ? C4Lexer.value(14, 16, value) : (CharSpan.isText(word_a, word_o, word_n, "ComponentDb") ? C4Lexer.value(14, 15, value) : (CharSpan.isText(word_a, word_o, word_n, "Component") ? C4Lexer.value(14, 14, value) : (CharSpan.isText(word_a, word_o, word_n, "Deployment_Node") ? C4Lexer.value(15, 4, value) : (CharSpan.isText(word_a, word_o, word_n, "Node") ? C4Lexer.value(15, 5, value) : (CharSpan.isText(word_a, word_o, word_n, "Node_L") ? C4Lexer.value(15, 6, value) : (CharSpan.isText(word_a, word_o, word_n, "Node_R") ? C4Lexer.value(15, 7, value) : (CharSpan.isText(word_a, word_o, word_n, "Rel") ? C4Lexer.value(16, 0, value) : (CharSpan.isText(word_a, word_o, word_n, "BiRel") ? C4Lexer.value(16, 1, value) : (CharSpan.isText(word_a, word_o, word_n, "Rel_Up") ? C4Lexer.value(16, 2, value) : (CharSpan.isText(word_a, word_o, word_n, "Rel_U") ? C4Lexer.value(16, 3, value) : (CharSpan.isText(word_a, word_o, word_n, "Rel_Down") ? C4Lexer.value(16, 4, value) : (CharSpan.isText(word_a, word_o, word_n, "Rel_D") ? C4Lexer.value(16, 5, value) : (CharSpan.isText(word_a, word_o, word_n, "Rel_Left") ? C4Lexer.value(16, 6, value) : (CharSpan.isText(word_a, word_o, word_n, "Rel_L") ? C4Lexer.value(16, 7, value) : (CharSpan.isText(word_a, word_o, word_n, "Rel_Right") ? C4Lexer.value(16, 8, value) : (CharSpan.isText(word_a, word_o, word_n, "Rel_R") ? C4Lexer.value(16, 9, value) : (CharSpan.isText(word_a, word_o, word_n, "Rel_Back") ? C4Lexer.value(16, 10, value) : (CharSpan.isText(word_a, word_o, word_n, "RelIndex") ? C4Lexer.value(16, 11, value) : (CharSpan.isText(word_a, word_o, word_n, "UpdateElementStyle") ? C4Lexer.value(17, 0, value) : (CharSpan.isText(word_a, word_o, word_n, "UpdateRelStyle") ? C4Lexer.value(17, 1, value) : (CharSpan.isText(word_a, word_o, word_n, "UpdateLayoutConfig") ? C4Lexer.value(17, 2, value) : 0)))))))))))))))))))))))))))))))))))))))))))))));
	}

	static int lastDirection(Uint16List text_a, int text_o, int text_n, int at, Int32List lineEnd) {
		int lineStart = at;
		while ((lineStart > 0) && (!C4Lexer.LineEnds.contains(text_a[text_o + (lineStart - 1)]))) {
			lineStart--;
		}
		int length = SearchValues.indexOfAny(text_a, text_o + lineStart, text_n - lineStart, C4Lexer.LineEnds);
		lineEnd[0] = (length < 0) ? text_n : (lineStart + length);
		Uint16List line_a = text_a;
		int line_o = text_o + lineStart;
		int line_n = lineEnd[0] - lineStart;
		for (int start = CharSpan.lastIndexOfCharSpanCharSpan(line_a, line_o, line_n, chars("direction"), 0, 9); start >= 0; start = (start == 0) ? (-1) : CharSpan.lastIndexOfCharSpanCharSpan(line_a, line_o, start + 8, chars("direction"), 0, 9)) {
			int space = (lineStart + start) + 9;
			int next = space;
			while ((next < text_n) && PreambleParser.isSpace(text_a[text_o + next])) {
				next++;
			}
			if (((next > space) && ((next + 2) <= text_n)) && (((CharSpan.isText(text_a, text_o + next, 2, "TB") || CharSpan.isText(text_a, text_o + next, 2, "BT")) || CharSpan.isText(text_a, text_o + next, 2, "RL")) || CharSpan.isText(text_a, text_o + next, 2, "LR"))) {
				return lineStart + start;
			}
		}
		return -1;
	}

	static int value(int kind, int value, Int32List result) {
		result[0] = value;
		return kind;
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

	C4Token next() {
		while (true) {
			if (this._done) {
				return C4Token.ofC4TokenKindIntIntByte(0, this._text_n, 0, 0);
			}
			if (this._at >= this._text_n) {
				this._done = true;
			}
			List<bool> matched = List<bool>.filled(1, false);
			C4Token token = this.rule(matched);
			if (!matched[0]) {
				return (this._at >= this._text_n) ? (C4Token.ofC4TokenKindIntIntByte(0, this._text_n, 0, 0)) : (C4Token.ofC4TokenKindIntIntByte(1, this._at, 0, 0));
			}
			if (!(token.kind == 0)) {
				return token;
			}
		}
	}

	C4Token rule(List<bool> matched) {
		matched[0] = true;
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		int t7669_s = this.condition;
		if (t7669_s == 1) {
			return this.macroRule(rest_a, rest_o, rest_n, matched);
		} else if (t7669_s == 2) {
			return this.attributeRule(rest_a, rest_o, rest_n, matched);
		} else if (t7669_s == 3) {
			if (CharSpan.startsWithCharSpanChar(rest_a, rest_o, rest_n, 34)) {
				this.pop();
				return this.skip(1);
			}
			return this.take(19, C4Lexer.indexOrEnd(rest_a, rest_o, rest_n, 34));
		} else if (t7669_s == 4) {
			{
				C4Token key = this.take(20, C4Lexer.indexOrEnd(rest_a, rest_o, rest_n, 61));
				this.push(5);
				return key;
			}
		} else if (t7669_s == 5) {
			{
				int spaces = 1;
				while ((spaces < rest_n) && (rest_a[rest_o + spaces] == 32)) {
					spaces++;
				}
				if ((CharSpan.startsWithCharSpanChar(rest_a, rest_o, rest_n, 61) && (spaces < rest_n)) && (rest_a[rest_o + spaces] == 34)) {
					this.pop();
					this.push(6);
					return this.skip(spaces + 1);
				}
				matched[0] = false;
				return C4Token();
			}
		} else if (t7669_s == 6) {
			if (CharSpan.startsWithCharSpanChar(rest_a, rest_o, rest_n, 34)) {
				this.pop();
				this.pop();
				return this.skip(1);
			}
			if (!(rest_n == 0)) {
				return this.take(21, C4Lexer.indexOrEnd(rest_a, rest_o, rest_n, 34));
			}
			matched[0] = false;
			return C4Token();
		} else if ((t7669_s == 7) || (t7669_s == 8)) {
			{
				int kind = (this.condition == 7) ? 9 : 11;
				this.pop();
				return this.take(kind, C4Lexer.indexOrEnd(rest_a, rest_o, rest_n, 10));
			}
		} else if (t7669_s == 9) {
			if (CharSpan.startsWithCharSpanChar(rest_a, rest_o, rest_n, 125)) {
				this.pop();
				return this.skip(1);
			}
			return this.take(12, C4Lexer.indexOrEnd(rest_a, rest_o, rest_n, 125));
		} else {
			return this.initialRule(rest_a, rest_o, rest_n, matched);
		}
	}

	C4Token initialRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		if (this._hasDirection && this.directionAt()) {
			return this.take(5, 0);
		}
		int t7670_p;
		if ((t7670_p = C4Lexer.textRule(rest_a, rest_o, rest_n, "title")) > 0) {
			return this.take(6, t7670_p);
		}
		int t7671_p;
		if ((t7671_p = C4Lexer.textRule(rest_a, rest_o, rest_n, "accDescription")) > 0) {
			return this.take(7, t7671_p);
		}
		int t7672_p;
		if ((t7672_p = C4Lexer.accRule(rest_a, rest_o, rest_n, "accTitle", 58)) > 0) {
			this.push(7);
			return this.take(8, t7672_p);
		}
		int t7673_p;
		if ((t7673_p = C4Lexer.accRule(rest_a, rest_o, rest_n, "accDescr", 58)) > 0) {
			this.push(8);
			return this.take(10, t7673_p);
		}
		int t7674_p;
		if ((t7674_p = C4Lexer.accRule(rest_a, rest_o, rest_n, "accDescr", 123)) > 0) {
			this.push(9);
			return this.skip(t7674_p);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("%%"), 0, 2)) {
			int end = C4Lexer.indexOrEnd(rest_a, rest_o, rest_n, 10);
			int t7675_p;
			while ((end < rest_n) && (((t7675_p = rest_a[rest_o + end]) == 10) || (t7675_p == 13))) {
				end++;
			}
			return this.skip(end);
		}
		if ((!(rest_n == 0)) && PreambleParser.isSpace(rest_a[rest_o])) {
			int spaces = 0;
			int newline = -1;
			while ((spaces < rest_n) && PreambleParser.isSpace(rest_a[rest_o + spaces])) {
				if (rest_a[rest_o + spaces] == 10) {
					newline = spaces;
				}
				spaces++;
			}
			return (newline >= 0) ? this.take(4, newline + 1) : this.skip(spaces);
		}
		int word = C4Lexer.wordLength(rest_a, rest_o, rest_n);
		if (word > 0) {
			Int32List value = Int32List(1);
			int kind = C4Lexer.keyword(rest_a, rest_o, word, value);
			if (kind == 0) {
				matched[0] = false;
				return C4Token();
			}
			if (kind != 13) {
				this.push(1);
			}
			C4Token token = C4Token.ofC4TokenKindIntIntByte(kind, this._at, word, value[0]);
			this._at += word;
			return token;
		}
		if (CharSpan.startsWithCharSpanChar(rest_a, rest_o, rest_n, 123)) {
			return this.take(22, 1);
		}
		if (CharSpan.startsWithCharSpanChar(rest_a, rest_o, rest_n, 125)) {
			return this.take(23, 1);
		}
		if (rest_n == 0) {
			return this.take(2, 0);
		}
		matched[0] = false;
		return C4Token();
	}

	C4Token macroRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		if (rest_n == 0) {
			return this.take(3, 0);
		}
		if (rest_a[rest_o] == 40) {
			this.push(2);
			int spaces = 1;
			while ((spaces < rest_n) && (rest_a[rest_o + spaces] == 32)) {
				spaces++;
			}
			return ((spaces < rest_n) && (rest_a[rest_o + spaces] == 44)) ? this.take(18, spaces + 1) : this.skip(1);
		}
		if (rest_a[rest_o] == 41) {
			this.pop();
			this.pop();
			return this.skip(1);
		}
		matched[0] = false;
		return C4Token();
	}

	C4Token attributeRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		if (rest_n == 0) {
			matched[0] = false;
			return C4Token();
		}
		int t7676_s = rest_a[rest_o];
		if (t7676_s == 41) {
			this.pop();
			this.pop();
			return this.skip(1);
		} else if (t7676_s == 44) {
			return CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(",,"), 0, 2) ? this.take(18, 2) : this.skip(1);
		}
		int spaces = 0;
		while ((spaces < rest_n) && (rest_a[rest_o + spaces] == 32)) {
			spaces++;
		}
		if (spaces < rest_n) {
			if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o + spaces, rest_n - spaces, chars("\"\""), 0, 2)) {
				return this.take(18, spaces + 2);
			}
			if (rest_a[rest_o + spaces] == 34) {
				this.push(3);
				return this.skip(spaces + 1);
			}
			if (rest_a[rest_o + spaces] == 36) {
				this.push(4);
				return this.skip(spaces + 1);
			}
		}
		return this.take(19, C4Lexer.indexOrEnd(rest_a, rest_o, rest_n, 44));
	}

	bool directionAt() {
		if ((this._at > this._directionLineEnd) || (this._directionLineEnd < 0)) {
			Int32List t7677_r = Int32List(1);
			t7677_r[0] = this._directionLineEnd;
			int t7678_v;
			try {
				t7678_v = C4Lexer.lastDirection(this.text_a, this._text_o, this._text_n, this._at, t7677_r);
			} finally {
				this._directionLineEnd = t7677_r[0];
			}
			this._lastDirection = t7678_v;
		}
		return this._lastDirection >= this._at;
	}

	static int textRule(Uint16List rest_a, int rest_o, int rest_n, String keyword) {
		if (((!CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(keyword), 0, keyword.length)) || (rest_n <= (keyword.length + 1))) || (!PreambleParser.isSpace(rest_a[rest_o + keyword.length]))) {
			return 0;
		}
		Uint16List text_a = rest_a;
		int text_o = rest_o + (keyword.length + 1);
		int text_n = rest_n - (keyword.length + 1);
		int length = SearchValues.indexOfAny(text_a, text_o, text_n, C4Lexer.TitleEnds);
		length = (length < 0) ? text_n : length;
		return (length == 0) ? 0 : ((keyword.length + 1) + length);
	}

	static int accRule(Uint16List rest_a, int rest_o, int rest_n, String keyword, int mark) {
		if (!CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(keyword), 0, keyword.length)) {
			return 0;
		}
		int at = keyword.length;
		while ((at < rest_n) && PreambleParser.isSpace(rest_a[rest_o + at])) {
			at++;
		}
		if ((at >= rest_n) || (rest_a[rest_o + at] != mark)) {
			return 0;
		}
		at++;
		while ((at < rest_n) && PreambleParser.isSpace(rest_a[rest_o + at])) {
			at++;
		}
		return at;
	}

	static int indexOrEnd(Uint16List rest_a, int rest_o, int rest_n, int c) {
		int at = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, c);
		return (at < 0) ? rest_n : at;
	}

	static int wordLength(Uint16List text_a, int text_o, int text_n) {
		int length = 0;
		while ((length < text_n) && FlowchartText.isWordChar(text_a[text_o + length])) {
			length++;
		}
		return length;
	}

	C4Token take(int kind, int length) {
		C4Token token = C4Token.ofC4TokenKindIntIntByte(kind, this._at, length, 0);
		this._at += length;
		return token;
	}

	C4Token skip(int length) {
		this._at += length;
		return C4Token();
	}
}
