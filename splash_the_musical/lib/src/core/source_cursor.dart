// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SourceCursor {
	static final SearchValues HorizontalSpace = SearchValues(chars(" \t"), 0, 2);
	static final SearchValues Space = SearchValues(chars(" \t\r\n"), 0, 4);
	static final SearchValues LineBreaks = SearchValues(chars("\r\n"), 0, 2);
	static final SearchValues IdentifierChars = SearchValues(chars("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_"), 0, 63);
	static final SearchValues OperatorChars = SearchValues(chars("-=.<>~&|*+!"), 0, 11);
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;
	int _position = 0;
	int _line = 0;
	int _lineStart = 0;
	int _longestFinishedLine = 0;

	SourceCursor.ofCharSpan(Uint16List source_a, int source_o, int source_n) {
		int t21227_o = source_o;
		int t21228_n = source_n;
		this.source_a = source_a;
		this._source_o = t21227_o;
		this._source_n = t21228_n;
		this._line = 1;
	}

	SourceCursor();

	SourceCursor._copy(SourceCursor other) {
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
		this._position = other._position;
		this._line = other._line;
		this._lineStart = other._lineStart;
		this._longestFinishedLine = other._longestFinishedLine;
	}

	SourceCursor copy() {
		return SourceCursor._copy(this);
	}

	int get source {
		return this._source_o * 67108864 + this._source_n;
	}

	int get position {
		return this._position;
	}

	int get line {
		return this._line;
	}

	int get column {
		return (this._position - this._lineStart) + 1;
	}

	bool get isAtEnd {
		return this._position >= this._source_n;
	}

	int get current {
		return this.peek(0);
	}

	int get remaining {
		return (this._source_o + this._position) * 67108864 + (this._source_n - this._position);
	}

	int get longestLine {
		return math.max(this._longestFinishedLine, this._position - this._lineStart);
	}

	int peek(int offset) {
		int index = this._position + offset;
		return ((index.toUnsigned(32)) < (this._source_n.toUnsigned(32))) ? this.source_a[this._source_o + index] : 0;
	}

	void advance(int count) {
		int end = this._position + count;
		int offset = this._position;
		Uint16List rest_a = this.source_a;
		int rest_o = this._source_o + offset;
		int rest_n = end - offset;
		int found;
		while ((found = SearchValues.indexOfAny(rest_a, rest_o, rest_n, SourceCursor.LineBreaks)) >= 0) {
			int at = offset + found;
			if (this.source_a[this._source_o + at] == 10) {
				this.endLine(((at > 0) && (this.source_a[this._source_o + (at - 1)] == 13)) ? (at - 1) : at, at + 1);
			} else if (((at + 1) >= this._source_n) || (this.source_a[this._source_o + (at + 1)] != 10)) {
				this.endLine(at, at + 1);
			}
			offset = at + 1;
			int t21229_o = rest_o + (found + 1);
			int t21230_n = rest_n - (found + 1);
			rest_a = rest_a;
			rest_o = t21229_o;
			rest_n = t21230_n;
		}
		this._position = end;
	}

	void skipWhitespace() {
		int t21234_p = this.remaining;
		Uint16List t21231_a = this.source_a;
		int t21232_o = t21234_p ~/ 67108864;
		int t21233_n = t21234_p % 67108864;
		int found = SearchValues.indexOfAnyExcept(t21231_a, t21232_o, t21233_n, SourceCursor.HorizontalSpace);
		this._position = (found < 0) ? this._source_n : (this._position + found);
	}

	void skipWhitespaceAndLineBreaks() {
		int t21238_p = this.remaining;
		Uint16List t21235_a = this.source_a;
		int t21236_o = t21238_p ~/ 67108864;
		int t21237_n = t21238_p % 67108864;
		int found = SearchValues.indexOfAnyExcept(t21235_a, t21236_o, t21237_n, SourceCursor.Space);
		this.advance((found < 0) ? (this._source_n - this._position) : found);
	}

	bool skipLineBreak() {
		int t21239_s = this.current;
		if (t21239_s == 10) {
			this.advance(1);
			return true;
		} else if (t21239_s == 13) {
			this.advance((this.peek(1) == 10) ? 2 : 1);
			return true;
		} else {
			return false;
		}
	}

	Token readIdentifier() {
		int start = this._position;
		int rest_p = this.remaining;
		Uint16List rest_a = this.source_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int length = SearchValues.indexOfAnyExcept(rest_a, rest_o, rest_n, SourceCursor.IdentifierChars);
		while (((length >= 0) && (rest_a[rest_o + length] >= 128)) && CharCategory.isLetterOrDigit(rest_a[rest_o + length])) {
			int next = SearchValues.indexOfAnyExcept(rest_a, rest_o + (length + 1), rest_n - (length + 1), SourceCursor.IdentifierChars);
			length = (next < 0) ? (-1) : ((length + 1) + next);
		}
		if (length < 0) {
			length = rest_n;
		}
		this._position += length;
		return Token.ofTokenKindIntIntTokenFlags(2, start, length, 0);
	}

	Token readToEndOfLine(int kind) {
		int start = this._position;
		int t21243_p = this.remaining;
		Uint16List t21240_a = this.source_a;
		int t21241_o = t21243_p ~/ 67108864;
		int t21242_n = t21243_p % 67108864;
		int length = SearchValues.indexOfAny(t21240_a, t21241_o, t21242_n, SourceCursor.LineBreaks);
		if (length < 0) {
			length = this._source_n - start;
		}
		this._position += length;
		return Token.ofTokenKindIntIntTokenFlags(kind, start, length, SourceCursor.entityFlag(this.source_a, this._source_o + start, length));
	}

	Token readQuotedString() {
		int start = this._position + 1;
		int length = SpanIndexOf.indexOfCharSpanChar(this.source_a, this._source_o + start, this._source_n - start, 34);
		if (length < 0) {
			return this.readUnterminated(8, start);
		}
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + start;
		int text_n = length;
		this.advance(length + 2);
		return Token.ofTokenKindIntIntTokenFlags(3, start, length, SourceCursor.entityFlag(text_a, text_o, text_n));
	}

	Token readMarkdownString() {
		int start = this._position + 2;
		int length = CharSpan.indexOf(this.source_a, this._source_o + start, this._source_n - start, chars("`\""), 0, 2);
		if (length < 0) {
			return this.readUnterminated(9, start);
		}
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + start;
		int text_n = length;
		this.advance(length + 4);
		return Token.ofTokenKindIntIntTokenFlags(4, start, length, SourceCursor.entityFlag(text_a, text_o, text_n));
	}

	Token readComment() {
		this._position += 2;
		return this.readToEndOfLine(5);
	}

	bool get isAtComment {
		return ((this.current == 37) && (this.peek(1) == 37)) && (this.peek(2) != 123);
	}

	Token nextToken() {
		this.skipWhitespace();
		int start = this._position;
		if (this.isAtEnd) {
			return Token.ofTokenKindIntIntTokenFlags(0, start, 0, 0);
		}
		int c = this.current;
		if ((c == 13) || (c == 10)) {
			this.skipLineBreak();
			return Token.ofTokenKindIntIntTokenFlags(1, start, this._position - start, 0);
		} else if (c == 34) {
			return (this.peek(1) == 96) ? this.readMarkdownString() : this.readQuotedString();
		} else if ((c == 37) && this.isAtComment) {
			return this.readComment();
		}
		if (SourceCursor.IdentifierChars.contains(c) || ((c >= 128) && CharCategory.isLetterOrDigit(c))) {
			return this.readIdentifier();
		}
		if (SourceCursor.OperatorChars.contains(c)) {
			int t21247_p = this.remaining;
			Uint16List t21244_a = this.source_a;
			int t21245_o = t21247_p ~/ 67108864;
			int t21246_n = t21247_p % 67108864;
			int length = SearchValues.indexOfAnyExcept(t21244_a, t21245_o, t21246_n, SourceCursor.OperatorChars);
			this._position += (length < 0) ? (this._source_n - start) : length;
			return Token.ofTokenKindIntIntTokenFlags(6, start, this._position - start, 0);
		}
		this._position++;
		return Token.ofTokenKindIntIntTokenFlags(7, start, 1, 0);
	}

	Token readUnterminated(int kind, int start) {
		int length = this._source_n - start;
		this.advance(this._source_n - this._position);
		return Token.ofTokenKindIntIntTokenFlags(kind, start, length, 0);
	}

	void endLine(int lineEnd, int nextLineStart) {
		this._longestFinishedLine = math.max(this._longestFinishedLine, lineEnd - this._lineStart);
		this._line++;
		this._lineStart = nextLineStart;
	}

	static int entityFlag(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.containsCharSpanChar(text_a, text_o, text_n, 35) ? 1 : 0;
	}
}
