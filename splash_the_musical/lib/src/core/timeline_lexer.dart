// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TimelineLexer {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	PooledBytes _conditions = PooledBytes();
	int _at = 0;
	bool _done = false;

	TimelineLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t15831_o = text_o;
		int t15832_n = text_n;
		this.text_a = text_a;
		this._text_o = t15831_o;
		this._text_n = t15832_n;
		this._conditions = PooledBytes.ofInt(4);
		this._conditions.add(0);
	}

	TimelineLexer();

	TimelineLexer._copy(TimelineLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._conditions = other._conditions.copy();
		this._at = other._at;
		this._done = other._done;
	}

	TimelineLexer copy() {
		return TimelineLexer._copy(this);
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<TimelineToken> tokens) {
		TimelineLexer lexer = TimelineLexer.ofCharSpan(text_a, text_o, text_n);
		try {
			while (true) {
				TimelineToken token = lexer.next();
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

	TimelineToken next() {
		while (true) {
			if (this._done) {
				return TimelineToken.ofTimelineTokenKindIntInt(0, this._text_n, 0);
			}
			if (this._at >= this._text_n) {
				this._done = true;
			}
			int t15835_s;
			TimelineToken token = ((t15835_s = this.condition) == 0) ? this.initialRule() : ((t15835_s == 1) ? this.lineValue(9) : ((t15835_s == 2) ? this.lineValue(11) : this.multilineRule()));
			if (token.kind != 2) {
				return token;
			}
		}
	}

	TimelineToken take(int kind, int length) {
		TimelineToken token = TimelineToken.ofTimelineTokenKindIntInt(kind, this._at, length);
		this._at += length;
		return token;
	}

	TimelineToken skip(int length) {
		this._at += length;
		return TimelineToken.ofTimelineTokenKindIntInt(2, this._at, 0);
	}

	TimelineToken initialRule() {
		Uint16List text_a = this.text_a;
		int text_o = this._text_o;
		int text_n = this._text_n;
		int at = this._at;
		if (at >= text_n) {
			return this.take(1, 0);
		}
		int c = text_a[text_o + at];
		int next = this.at(at + 1);
		if (((c == 37) && (next == 37)) && (this.at(at + 2) != 123)) {
			return this.skip(this.lineEnd(at) - at);
		}
		if (((c != 125) && (next == 37)) && (this.at(at + 2) == 37)) {
			return this.skip(this.lineEnd(at + 1) - at);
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
		if (GanttLexer.isKeyword(text_a, text_o, text_n, at, "timeline")) {
			int direction = at + "timeline".length;
			int t15836_p;
			while ((direction < text_n) && (((t15836_p = text_a[text_o + direction]) == 32) || (t15836_p == 9))) {
				direction++;
			}
			if (direction > (at + "timeline".length)) {
				if (TimelineLexer.isWord(text_a, text_o, text_n, direction, "lr")) {
					return this.take(5, (direction + 2) - at);
				}
				if (TimelineLexer.isWord(text_a, text_o, text_n, direction, "td")) {
					return this.take(6, (direction + 2) - at);
				}
			}
			if (TimelineLexer.isWord(text_a, text_o, text_n, at, "timeline")) {
				return this.take(4, "timeline".length);
			}
		}
		if ((GanttLexer.isKeyword(text_a, text_o, text_n, at, "title") && PreambleParser.isSpace(this.at(at + 5))) && (this.lineEnd(at + 6) > (at + 6))) {
			return this.take(7, this.lineEnd(at + 6) - at);
		}
		if (GanttLexer.isKeyword(text_a, text_o, text_n, at, "acctitle")) {
			int end = this.skipSpace(at + "acctitle".length);
			if (this.at(end) == 58) {
				this.push(1);
				return this.take(8, this.skipSpace(end + 1) - at);
			}
		}
		if (GanttLexer.isKeyword(text_a, text_o, text_n, at, "accdescr")) {
			int end = this.skipSpace(at + "accdescr".length);
			if (this.at(end) == 58) {
				this.push(2);
				return this.take(10, this.skipSpace(end + 1) - at);
			}
			if (this.at(end) == 123) {
				this.push(3);
				return this.skip(this.skipSpace(end + 1) - at);
			}
		}
		if (GanttLexer.isKeyword(text_a, text_o, text_n, at, "section") && PreambleParser.isSpace(this.at(at + 7))) {
			int end = at + 8;
			int t15837_p;
			while ((end < text_n) && (!(((t15837_p = text_a[text_o + end]) == 58) || (t15837_p == 10)))) {
				end++;
			}
			if (end > (at + 8)) {
				return this.take(13, end - at);
			}
		}
		if (c == 58) {
			int t15838_p = 0;
			return ((PreambleParser.isSpace(next) && ((identical(t15838_p = this.eventEnd(at + 2), t15838_p)) || true)) && (t15838_p > (at + 2))) ? this.take(14, t15838_p - at) : this.take(16, 1);
		}
		int periodEnd = at;
		int t15839_p;
		while ((periodEnd < text_n) && (!((((t15839_p = text_a[text_o + periodEnd]) == 35) || (t15839_p == 58)) || (t15839_p == 10)))) {
			periodEnd++;
		}
		return this.take(15, periodEnd - at);
	}

	int eventEnd(int at) {
		int end = at;
		while (end < this._text_n) {
			int c = this.text_a[this._text_o + end];
			if ((c == 10) || ((c == 58) && PreambleParser.isSpace(this.at(end + 1)))) {
				break;
			}
			end++;
		}
		return end;
	}

	TimelineToken lineValue(int kind) {
		this.pop();
		return this.take(kind, this.lineEnd(this._at) - this._at);
	}

	TimelineToken multilineRule() {
		if (this.at(this._at) == 125) {
			this.pop();
			return this.skip(1);
		}
		int close = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + this._at, this._text_n - this._at, 125);
		return this.take(12, (close < 0) ? (this._text_n - this._at) : close);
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

	static bool isWord(Uint16List text_a, int text_o, int text_n, int at, String keyword) {
		return GanttLexer.isKeyword(text_a, text_o, text_n, at, keyword) && (((at + keyword.length) >= text_n) || (!(CharIsAscii.isAsciiLetterOrDigit(text_a[text_o + (at + keyword.length)]) || (text_a[text_o + (at + keyword.length)] == 95))));
	}
}
