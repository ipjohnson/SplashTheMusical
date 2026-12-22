// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyLexer {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	PooledBytes _conditions = PooledBytes();
	int _at = 0;
	bool _done = false;

	JourneyLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t12772_o = text_o;
		int t12773_n = text_n;
		this.text_a = text_a;
		this._text_o = t12772_o;
		this._text_n = t12773_n;
		this._conditions = PooledBytes.ofInt(4);
		this._conditions.add(0);
	}

	JourneyLexer();

	JourneyLexer._copy(JourneyLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._conditions = other._conditions.copy();
		this._at = other._at;
		this._done = other._done;
	}

	JourneyLexer copy() {
		return JourneyLexer._copy(this);
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<JourneyToken> tokens) {
		JourneyLexer lexer = JourneyLexer.ofCharSpan(text_a, text_o, text_n);
		try {
			while (true) {
				JourneyToken token = lexer.next();
				tokens.add(token);
				if (token.kind == 0) {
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

	JourneyToken next() {
		while (true) {
			if (this._done) {
				return JourneyToken.ofJourneyTokenKindIntInt(0, this._text_n, 0);
			}
			if (this._at >= this._text_n) {
				this._done = true;
			}
			int t12775_s;
			JourneyToken token = ((t12775_s = this.condition) == 0) ? this.initialRule() : ((t12775_s == 1) ? this.lineValue(7) : ((t12775_s == 2) ? this.lineValue(9) : this.multilineRule()));
			if (token.kind != 2) {
				return token;
			}
		}
	}

	JourneyToken take(int kind, int length) {
		JourneyToken token = JourneyToken.ofJourneyTokenKindIntInt(kind, this._at, length);
		this._at += length;
		return token;
	}

	JourneyToken skip(int length) {
		this._at += length;
		return JourneyToken.ofJourneyTokenKindIntInt(2, this._at, 0);
	}

	JourneyToken initialRule() {
		Uint16List text_a = this.text_a;
		int text_o = this._text_o;
		int text_n = this._text_n;
		int at = this._at;
		if (at >= text_n) {
			return this.take(1, 0);
		}
		int c = text_a[text_o + at];
		int next = this.at(at + 1);
		if ((c == 37) && (next != 123)) {
			return this.skip(this.lineEnd(at) - at);
		}
		if (((c != 125) && (next == 37)) && (this.at(at + 2) == 37)) {
			return this.skip(this.lineEnd(at + 3) - at);
		}
		if (c == 10) {
			int end = at;
			while ((end < text_n) && (text_a[text_o + end] == 10)) {
				end++;
			}
			return this.take(3, end - at);
		}
		if (PreambleParser.isSpace(c)) {
			return this.skip(this.skipSpace(at) - at);
		}
		if (c == 35) {
			return this.skip(this.lineEnd(at) - at);
		}
		if (GanttLexer.isKeyword(text_a, text_o, text_n, at, "journey") && (!JourneyLexer.isWordChar(this.at(at + "journey".length)))) {
			return this.take(4, "journey".length);
		}
		int t12776_p;
		if ((t12776_p = this.valueLength(at, "title", false)) > 0) {
			return this.take(5, t12776_p);
		}
		if (GanttLexer.isKeyword(text_a, text_o, text_n, at, "acctitle")) {
			int end = this.skipSpace(at + "acctitle".length);
			if (this.at(end) == 58) {
				this.push(1);
				return this.take(6, this.skipSpace(end + 1) - at);
			}
		}
		if (GanttLexer.isKeyword(text_a, text_o, text_n, at, "accdescr")) {
			int end = this.skipSpace(at + "accdescr".length);
			if (this.at(end) == 58) {
				this.push(2);
				return this.take(8, this.skipSpace(end + 1) - at);
			}
			if (this.at(end) == 123) {
				this.push(3);
				return this.skip(this.skipSpace(end + 1) - at);
			}
		}
		int t12777_p;
		if ((t12777_p = this.valueLength(at, "section", true)) > 0) {
			return this.take(11, t12777_p);
		}
		if (!((c == 58) || (c == 59))) {
			return this.take(12, this.runLength(at, true));
		}
		if (c == 59) {
			return this.take(15, 1);
		}
		int data = this.runLength(at + 1, false);
		if (data > 0) {
			this._at = at + 1;
			return this.take(13, data);
		}
		return this.take(14, 1);
	}

	JourneyToken lineValue(int kind) {
		this.pop();
		return this.take(kind, this.lineEnd(this._at) - this._at);
	}

	JourneyToken multilineRule() {
		if (this.at(this._at) == 125) {
			this.pop();
			return this.skip(1);
		}
		int close = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + this._at, this._text_n - this._at, 125);
		return this.take(10, (close < 0) ? (this._text_n - this._at) : close);
	}

	int valueLength(int at, String keyword, bool colonEnds) {
		if ((!GanttLexer.isKeyword(this.text_a, this._text_o, this._text_n, at, keyword)) || (!PreambleParser.isSpace(this.at(at + keyword.length)))) {
			return 0;
		}
		int start = (at + keyword.length) + 1;
		int length = this.runLength(start, colonEnds);
		return (length > 0) ? ((start + length) - at) : 0;
	}

	int runLength(int at, bool colonEnds) {
		int end = at;
		int t12778_p;
		while (((end < this._text_n) && (!((((t12778_p = this.text_a[this._text_o + end]) == 35) || (t12778_p == 10)) || (t12778_p == 59)))) && (!(colonEnds && (this.text_a[this._text_o + end] == 58)))) {
			end++;
		}
		return end - at;
	}

	int at(int at) {
		return (at < this._text_n) ? this.text_a[this._text_o + at] : 0;
	}

	int skipSpace(int at) {
		while ((at < this._text_n) && PreambleParser.isSpace(this.text_a[this._text_o + at])) {
			at++;
		}
		return at;
	}

	int lineEnd(int at) {
		if (at >= this._text_n) {
			return this._text_n;
		}
		int end = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + at, this._text_n - at, 10);
		return (end < 0) ? this._text_n : (at + end);
	}

	static bool isWordChar(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}
}
