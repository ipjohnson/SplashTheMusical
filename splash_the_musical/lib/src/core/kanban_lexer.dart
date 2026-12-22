// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class KanbanLexer {
	static const int LineSeparator = 8232;
	static const int ParagraphSeparator = 8233;
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	int _position = 0;
	int _state = 0;

	KanbanLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t12983_o = text_o;
		int t12984_n = text_n;
		this.text_a = text_a;
		this._text_o = t12983_o;
		this._text_n = t12984_n;
	}

	KanbanLexer();

	KanbanLexer._copy(KanbanLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._position = other._position;
		this._state = other._state;
	}

	KanbanLexer copy() {
		return KanbanLexer._copy(this);
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<KanbanToken> tokens) {
		KanbanLexer lexer = KanbanLexer.ofCharSpan(text_a, text_o, text_n);
		while (true) {
			KanbanToken? token = lexer.next();
			if (token == null) {
				continue;
			}
			tokens.add(token!);
			int t12985_p;
			if (((t12985_p = token!.kind) == 0) || (t12985_p == 1)) {
				return;
			}
			if (token!.kind == 2) {
				tokens.add(KanbanToken.ofKanbanTokenKindIntInt(0, text_n, 0));
				return;
			}
		}
	}

	static bool isLineTerminator(int c) {
		return (((c == 10) || (c == 13)) || (c == 8232)) || (c == 8233);
	}

	KanbanToken? next() {
		int t12986_s;
		return ((t12986_s = this._state) == 0) ? this.initial() : ((t12986_s == 1) ? this.node() : ((t12986_s == 2) ? this.string() : ((t12986_s == 3) ? this.markdownString() : ((t12986_s == 4) ? this.class_() : ((t12986_s == 5) ? this.icon() : ((t12986_s == 6) ? this.shapeData() : this.shapeDataString()))))));
	}

	KanbanToken? initial() {
		int p = this._position;
		if (p >= this._text_n) {
			return this.token(2, 0);
		}
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + p;
		int rest_n = this._text_n - p;
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("@{"), 0, 2)) {
			this._state = 6;
			return this.token(13, 2);
		}
		int space = KanbanLexer.spaceRun(rest_a, rest_o, rest_n);
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o + space, rest_n - space, chars("%%"), 0, 2)) {
			return this.token(3, (space + 2) + KanbanLexer.lineLength(rest_a, rest_o + (space + 2), rest_n - (space + 2)));
		}
		if (CharSpan.startsWithIgnoreCase(rest_a, rest_o, rest_n, chars("kanban"), 0, 6) && ((rest_n == 6) || (!FlowchartText.isWordChar(rest_a[rest_o + 6])))) {
			return this.token(5, 6);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(":::"), 0, 3)) {
			this._position += 3;
			this._state = 4;
			return null;
		}
		if (CharSpan.startsWithIgnoreCase(rest_a, rest_o, rest_n, chars("::icon("), 0, 7)) {
			this._position += 7;
			this._state = 5;
			return null;
		}
		int t12987_p = 0;
		if ((space > 1) && ((t12987_p = CharSpan.lastIndexOfCharSpanChar(rest_a, rest_o + 1, space - 1, 10)) >= 0)) {
			return this.token(3, t12987_p + 2);
		}
		if (rest_a[rest_o] == 10) {
			int end = 1;
			while ((end < rest_n) && (rest_a[rest_o + end] == 10)) {
				end++;
			}
			return this.token(4, end);
		}
		int start = (((((((rest_n >= 2) && (rest_a[rest_o] == 45)) && (rest_a[rest_o + 1] == 41)) || (((rest_n >= 2) && (rest_a[rest_o] == 40)) && (rest_a[rest_o + 1] == 45))) || (((rest_n >= 2) && (rest_a[rest_o] == 41)) && (rest_a[rest_o + 1] == 41))) || (((rest_n >= 2) && (rest_a[rest_o] == 40)) && (rest_a[rest_o + 1] == 40))) || (((rest_n >= 2) && (rest_a[rest_o] == 123)) && (rest_a[rest_o + 1] == 123))) ? 2 : (((((rest_n >= 1) && (rest_a[rest_o] == 41)) || ((rest_n >= 1) && (rest_a[rest_o] == 40))) || ((rest_n >= 1) && (rest_a[rest_o] == 91))) ? 1 : 0);
		if (start > 0) {
			this._state = 1;
			return this.token(9, start);
		}
		if (space > 0) {
			return this.token(6, space);
		}
		int id = CharSpan.indexOfAnyCharSpanCharSpan(rest_a, rest_o, rest_n, chars("([\n){}@"), 0, 7);
		return (id == 0) ? this.token(1, 0) : this.token(12, (id < 0) ? rest_n : id);
	}

	KanbanToken? node() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._position;
		int rest_n = this._text_n - this._position;
		if (rest_n == 0) {
			return this.token(0, 0);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("\"`"), 0, 2)) {
			this._position += 2;
			this._state = 3;
			return null;
		}
		if (rest_a[rest_o] == 34) {
			this._position++;
			this._state = 2;
			return null;
		}
		int end = (((((((rest_n >= 2) && (rest_a[rest_o] == 41)) && (rest_a[rest_o + 1] == 41)) || (((rest_n >= 2) && (rest_a[rest_o] == 125)) && (rest_a[rest_o + 1] == 125))) || (((rest_n >= 2) && (rest_a[rest_o] == 40)) && (rest_a[rest_o + 1] == 45))) || (((rest_n >= 2) && (rest_a[rest_o] == 45)) && (rest_a[rest_o + 1] == 41))) || (((rest_n >= 2) && (rest_a[rest_o] == 40)) && (rest_a[rest_o + 1] == 40))) ? 2 : (((((rest_n >= 1) && (rest_a[rest_o] == 41)) || ((rest_n >= 1) && (rest_a[rest_o] == 93))) || ((rest_n >= 1) && (rest_a[rest_o] == 40))) ? 1 : 0);
		if (end > 0) {
			this._state = 0;
			return this.token(11, end);
		}
		int text = CharSpan.indexOfAnyCharSpanCharSpan(rest_a, rest_o, rest_n, chars(")](}"), 0, 4);
		if (text != 0) {
			return this.token(10, (text < 0) ? rest_n : text);
		}
		int line = KanbanLexer.lineLength(rest_a, rest_o, rest_n);
		return this.token((line > 0) ? 10 : 1, line);
	}

	KanbanToken? string() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._position;
		int rest_n = this._text_n - this._position;
		if (rest_n == 0) {
			return this.token(0, 0);
		}
		if (rest_a[rest_o] == 34) {
			this._position++;
			this._state = 1;
			return null;
		}
		int end = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 34);
		return this.token(10, (end < 0) ? rest_n : end);
	}

	KanbanToken? markdownString() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._position;
		int rest_n = this._text_n - this._position;
		if (rest_n == 0) {
			return this.token(0, 0);
		}
		int end = CharSpan.indexOfAnyCharSpanCharSpan(rest_a, rest_o, rest_n, chars("`\""), 0, 2);
		if (end != 0) {
			return this.token(10, (end < 0) ? rest_n : end);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("`\""), 0, 2)) {
			this._position += 2;
			this._state = 1;
			return null;
		}
		return this.token(1, 0);
	}

	KanbanToken? class_() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._position;
		int rest_n = this._text_n - this._position;
		if (rest_n == 0) {
			return this.token(0, 0);
		}
		int line = KanbanLexer.lineLength(rest_a, rest_o, rest_n);
		if (line > 0) {
			this._state = 0;
			return this.token(8, line);
		}
		if (rest_a[rest_o] == 10) {
			this._position++;
			this._state = 0;
			return null;
		}
		return this.token(1, 0);
	}

	KanbanToken? icon() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._position;
		int rest_n = this._text_n - this._position;
		if (rest_n == 0) {
			return this.token(0, 0);
		}
		if (rest_a[rest_o] == 41) {
			this._position++;
			this._state = 0;
			return null;
		}
		int end = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 41);
		return this.token(7, (end < 0) ? rest_n : end);
	}

	KanbanToken? shapeData() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._position;
		int rest_n = this._text_n - this._position;
		if (rest_n == 0) {
			return this.token(0, 0);
		}
		if (rest_a[rest_o] == 34) {
			this._state = 7;
			return this.token(14, 1);
		}
		if (rest_a[rest_o] == 125) {
			this._position++;
			this._state = 0;
			return null;
		}
		int end = CharSpan.indexOfAnyCharSpanCharSpan(rest_a, rest_o, rest_n, chars("}^\""), 0, 3);
		return (end == 0) ? this.token(1, 0) : this.token(14, (end < 0) ? rest_n : end);
	}

	KanbanToken? shapeDataString() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._position;
		int rest_n = this._text_n - this._position;
		if (rest_n == 0) {
			return this.token(0, 0);
		}
		if (rest_a[rest_o] == 34) {
			this._state = 6;
			return this.token(14, 1);
		}
		int end = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 34);
		return this.token(15, (end < 0) ? rest_n : end);
	}

	KanbanToken token(int kind, int length) {
		KanbanToken token = KanbanToken.ofKanbanTokenKindIntInt(kind, this._position, length);
		this._position += length;
		return token;
	}

	static int spaceRun(Uint16List text_a, int text_o, int text_n) {
		int end = 0;
		while ((end < text_n) && PreambleParser.isSpace(text_a[text_o + end])) {
			end++;
		}
		return end;
	}

	static int lineLength(Uint16List text_a, int text_o, int text_n) {
		int end = 0;
		while ((end < text_n) && (!KanbanLexer.isLineTerminator(text_a[text_o + end]))) {
			end++;
		}
		return end;
	}
}
