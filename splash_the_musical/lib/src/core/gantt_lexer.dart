// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttLexer {
	static final List<String?> Days = GanttLexer.buildDays();
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	PooledBytes _conditions = PooledBytes();
	int _at = 0;
	bool _done = false;

	GanttLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t11808_o = text_o;
		int t11809_n = text_n;
		this.text_a = text_a;
		this._text_o = t11808_o;
		this._text_n = t11809_n;
		this._conditions = PooledBytes.ofInt(4);
		this._conditions.add(0);
	}

	GanttLexer();

	GanttLexer._copy(GanttLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._conditions = other._conditions.copy();
		this._at = other._at;
		this._done = other._done;
	}

	GanttLexer copy() {
		return GanttLexer._copy(this);
	}

	static List<String?> buildDays() {
		return <String?>["sunday", "monday", "tuesday", "wednesday", "thursday", "friday", "saturday"];
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<GanttToken> tokens) {
		GanttLexer lexer = GanttLexer.ofCharSpan(text_a, text_o, text_n);
		try {
			while (true) {
				GanttToken token = lexer.next();
				tokens.add(token);
				if (token.kind == 0) {
					return;
				}
				if (token.kind == 3) {
					tokens.add(GanttToken.ofGanttTokenKindIntIntByte(0, text_n, 0, 0));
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

	GanttToken next() {
		while (true) {
			if (this._done) {
				return GanttToken.ofGanttTokenKindIntIntByte(0, this._text_n, 0, 0);
			}
			if (this._at >= this._text_n) {
				this._done = true;
			}
			int t11813_s;
			GanttToken token = ((t11813_s = this.condition) == 0) ? this.initialRule() : ((t11813_s == 1) ? this.lineValue(25) : ((t11813_s == 2) ? this.lineValue(27) : ((t11813_s == 3) ? this.multilineRule() : ((t11813_s == 4) ? this.delimitedRule(34, 32) : ((t11813_s == 5) ? this.callbackNameRule() : ((t11813_s == 6) ? this.delimitedRule(41, 31) : this.clickRule()))))));
			if (token.kind != 2) {
				return token;
			}
		}
	}

	GanttToken take(int kind, int length, int value) {
		GanttToken token = GanttToken.ofGanttTokenKindIntIntByte(kind, this._at, length, value);
		this._at += length;
		return token;
	}

	GanttToken skip(int length) {
		this._at += length;
		return GanttToken.ofGanttTokenKindIntIntByte(2, this._at, 0, 0);
	}

	GanttToken initialRule() {
		Uint16List text_a = this.text_a;
		int text_o = this._text_o;
		int text_n = this._text_n;
		int at = this._at;
		if (at >= text_n) {
			return this.take(1, 0, 0);
		}
		int c = text_a[text_o + at];
		int next = this.at(at + 1);
		if (((c == 37) && (next == 37)) && (this.at(at + 2) == 123)) {
			return this.take(3, 3, 0);
		}
		if (GanttLexer.isKeyword(text_a, text_o, text_n, at, "acctitle")) {
			int end = this.skipSpace(at + "acctitle".length);
			if (this.at(end) == 58) {
				this.push(1);
				return this.take(24, this.skipSpace(end + 1) - at, 0);
			}
		}
		if (GanttLexer.isKeyword(text_a, text_o, text_n, at, "accdescr")) {
			int end = this.skipSpace(at + "accdescr".length);
			if (this.at(end) == 58) {
				this.push(2);
				return this.take(26, this.skipSpace(end + 1) - at, 0);
			}
			if (this.at(end) == 123) {
				this.push(3);
				return this.skip(this.skipSpace(end + 1) - at);
			}
		}
		if ((c == 37) && (next == 37)) {
			return this.skip(this.lineEnd(at) - at);
		}
		if ((c != 125) && (next == 37)) {
			return this.skip(this.lineEnd(at + 1) - at);
		}
		if (c == 37) {
			int end = this.lineEnd(at);
			while ((end < text_n) && (text_a[text_o + end] == 10)) {
				end++;
			}
			return this.skip(end - at);
		}
		if (c == 10) {
			int end = at;
			while ((end < text_n) && (text_a[text_o + end] == 10)) {
				end++;
			}
			return this.take(4, end - at, 0);
		}
		if (PreambleParser.isSpace(c)) {
			return this.skip(this.skipSpace(at) - at);
		}
		if (GanttLexer.isKeyword(text_a, text_o, text_n, at, "href")) {
			int end = this.skipSpace(at + "href".length);
			if ((end > (at + "href".length)) && (this.at(end) == 34)) {
				this.push(4);
				return this.skip((end + 1) - at);
			}
		}
		int t11814_p = 0;
		if ((GanttLexer.isKeyword(text_a, text_o, text_n, at, "call") && ((identical(t11814_p = this.skipSpace(at + "call".length), t11814_p)) || true)) && (t11814_p > (at + "call".length))) {
			this.push(5);
			return this.skip(t11814_p - at);
		}
		int t11815_p = 0;
		if ((GanttLexer.isKeyword(text_a, text_o, text_n, at, "click") && ((identical(t11815_p = this.skipSpace(at + "click".length), t11815_p)) || true)) && (t11815_p > (at + "click".length))) {
			this.push(7);
			return this.skip(t11815_p - at);
		}
		if (GanttLexer.isWord(text_a, text_o, text_n, at, "gantt")) {
			return this.take(5, "gantt".length, 0);
		}
		int t11816_p;
		if ((t11816_p = this.valueLength(at, "dateformat", true)) > 0) {
			return this.take(6, t11816_p, 0);
		}
		if (GanttLexer.isWord(text_a, text_o, text_n, at, "inclusiveenddates")) {
			return this.take(7, "inclusiveEndDates".length, 0);
		}
		if (GanttLexer.isWord(text_a, text_o, text_n, at, "topaxis")) {
			return this.take(8, "topAxis".length, 0);
		}
		int t11817_p;
		if ((t11817_p = this.valueLength(at, "axisformat", true)) > 0) {
			return this.take(9, t11817_p, 0);
		}
		int t11818_p;
		if ((t11818_p = this.valueLength(at, "tickinterval", true)) > 0) {
			return this.take(10, t11818_p, 0);
		}
		int t11819_p;
		if ((t11819_p = this.valueLength(at, "includes", true)) > 0) {
			return this.take(11, t11819_p, 0);
		}
		int t11820_p;
		if ((t11820_p = this.valueLength(at, "excludes", true)) > 0) {
			return this.take(12, t11820_p, 0);
		}
		int t11821_p;
		if ((t11821_p = this.valueLength(at, "todaymarker", false)) > 0) {
			return this.take(13, t11821_p, 0);
		}
		Int32List weekdayLength = Int32List(1);
		int t11822_p;
		if (((identical(t11822_p = this.dayRule(at, "weekday", weekdayLength), t11822_p)) || true) && (weekdayLength[0] > 0)) {
			return this.take(14, weekdayLength[0], t11822_p & 0xFF);
		}
		Int32List weekendLength = Int32List(1);
		int t11823_p;
		if ((((identical(t11823_p = this.dayRule(at, "weekend", weekendLength), t11823_p)) || true) && (weekendLength[0] > 0)) && ((t11823_p == 5) || (t11823_p == 6))) {
			return this.take(15, weekendLength[0], t11823_p & 0xFF);
		}
		if (this.isDate(at)) {
			return this.take(16, 10, 0);
		}
		if ((GanttLexer.isKeyword(text_a, text_o, text_n, at, "title") && PreambleParser.isSpace(this.at(at + 5))) && (this.lineEnd(at + 6) > (at + 6))) {
			return this.take(17, this.lineEnd(at + 6) - at, 0);
		}
		int t11824_p;
		if ((t11824_p = this.valueLength(at, "accdescription", true)) > 0) {
			return this.take(18, t11824_p, 0);
		}
		if ((GanttLexer.isKeyword(text_a, text_o, text_n, at, "section") && PreambleParser.isSpace(this.at(at + 7))) && (this.lineEnd(at + 8) > (at + 8))) {
			return this.take(19, this.lineEnd(at + 8) - at, 0);
		}
		if (c != 58) {
			int end = at;
			int t11825_p;
			while ((end < text_n) && (!(((t11825_p = text_a[text_o + end]) == 58) || (t11825_p == 10)))) {
				end++;
			}
			return this.take(20, end - at, 0);
		}
		int dataEnd = at + 1;
		int t11826_p;
		while ((dataEnd < text_n) && (!((((t11826_p = text_a[text_o + dataEnd]) == 35) || (t11826_p == 10)) || (t11826_p == 59)))) {
			dataEnd++;
		}
		if (dataEnd > (at + 1)) {
			this._at = at + 1;
			return this.take(21, (dataEnd - at) - 1, 0);
		}
		return this.take(22, 1, 0);
	}

	GanttToken lineValue(int kind) {
		this.pop();
		return this.take(kind, this.lineEnd(this._at) - this._at, 0);
	}

	GanttToken multilineRule() {
		if (this.at(this._at) == 125) {
			this.pop();
			return this.skip(1);
		}
		int close = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + this._at, this._text_n - this._at, 125);
		return this.take(28, (close < 0) ? (this._text_n - this._at) : close, 0);
	}

	GanttToken delimitedRule(int close, int kind) {
		if (this.at(this._at) == close) {
			this.pop();
			return this.skip(1);
		}
		int end = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + this._at, this._text_n - this._at, close);
		return this.take(kind, (end < 0) ? (this._text_n - this._at) : end, 0);
	}

	GanttToken callbackNameRule() {
		if (this.at(this._at) == 40) {
			int end = this.skipSpace(this._at + 1);
			this.pop();
			if (this.at(end) == 41) {
				return this.skip((end + 1) - this._at);
			}
			this.push(6);
			return this.skip(1);
		}
		int open = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + this._at, this._text_n - this._at, 40);
		return this.take(30, (open < 0) ? (this._text_n - this._at) : open, 0);
	}

	GanttToken clickRule() {
		if ((this._at < this._text_n) && PreambleParser.isSpace(this.text_a[this._text_o + this._at])) {
			this.pop();
			return this.skip(1);
		}
		int end = this._at;
		while ((end < this._text_n) && (!PreambleParser.isSpace(this.text_a[this._text_o + end]))) {
			end++;
		}
		return this.take(29, end - this._at, 0);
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

	int valueLength(int at, String keyword, bool hashEnds) {
		if ((!GanttLexer.isKeyword(this.text_a, this._text_o, this._text_n, at, keyword)) || (!PreambleParser.isSpace(this.at(at + keyword.length)))) {
			return 0;
		}
		int start = (at + keyword.length) + 1;
		int end = start;
		int t11827_p;
		while (((end < this._text_n) && (!(((t11827_p = this.text_a[this._text_o + end]) == 10) || (t11827_p == 59)))) && (!(hashEnds && (this.text_a[this._text_o + end] == 35)))) {
			end++;
		}
		return (end > start) ? (end - at) : 0;
	}

	int dayRule(int at, String keyword, Int32List length) {
		length[0] = 0;
		if (!GanttLexer.isKeyword(this.text_a, this._text_o, this._text_n, at, keyword)) {
			return 0;
		}
		int dayAt = this.skipSpace(at + keyword.length);
		if (dayAt == (at + keyword.length)) {
			return 0;
		}
		for (int i = 0; i < GanttLexer.Days.length; i++) {
			if (GanttLexer.isWord(this.text_a, this._text_o, this._text_n, dayAt, GanttLexer.Days[i]!)) {
				length[0] = (dayAt + GanttLexer.Days[i]!.length) - at;
				return i;
			}
		}
		return 0;
	}

	bool isDate(int at) {
		if ((at + 10) > this._text_n) {
			return false;
		}
		Uint16List date_a = this.text_a;
		int date_o = this._text_o + at;
		int date_n = 10;
		for (int i = 0; i < 10; i++) {
			int t11828_p;
			if ((((t11828_p = i) == 4) || (t11828_p == 7)) ? (date_a[date_o + i] != 45) : (!CharIsAscii.isAsciiDigit(date_a[date_o + i]))) {
				return false;
			}
		}
		return !GanttLexer.isWordChar(this.at(at + 10));
	}

	static bool isKeyword(Uint16List text_a, int text_o, int text_n, int at, String keyword) {
		if ((at + keyword.length) > text_n) {
			return false;
		}
		for (int i = 0; i < keyword.length; i++) {
			int c = text_a[text_o + (at + i)];
			if ((!CharIsAscii.isAsciiLetter(c)) || ((c | 32) != keyword.codeUnitAt(i))) {
				return false;
			}
		}
		return true;
	}

	static bool isWord(Uint16List text_a, int text_o, int text_n, int at, String keyword) {
		return GanttLexer.isKeyword(text_a, text_o, text_n, at, keyword) && (((at + keyword.length) >= text_n) || (!GanttLexer.isWordChar(text_a[text_o + (at + keyword.length)])));
	}

	static bool isWordChar(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}
}
