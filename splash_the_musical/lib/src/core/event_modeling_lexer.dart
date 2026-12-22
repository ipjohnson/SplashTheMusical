// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class EventModelingLexer {
	static final SearchValues LineTerminators = SearchValues(Uint16List.fromList([10, 13, 8232, 8233]), 0, 4);
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;
	int _lineEnd = 0;
	int _lastBrace = 0;
	int _lastDouble = 0;
	int _lastSingle = 0;
	int _blockFrom = 0;
	int _blockAt = 0;

	EventModelingLexer.ofCharSpan(Uint16List source_a, int source_o, int source_n) {
		this._lineEnd = -1;
		this._blockFrom = -1;
		int t9201_o = source_o;
		int t9202_n = source_n;
		this.source_a = source_a;
		this._source_o = t9201_o;
		this._source_n = t9202_n;
	}

	EventModelingLexer();

	EventModelingLexer._copy(EventModelingLexer other) {
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
		this._lineEnd = other._lineEnd;
		this._lastBrace = other._lastBrace;
		this._lastDouble = other._lastDouble;
		this._lastSingle = other._lastSingle;
		this._blockFrom = other._blockFrom;
		this._blockAt = other._blockAt;
	}

	EventModelingLexer copy() {
		return EventModelingLexer._copy(this);
	}

	static String? lex(Uint16List source_a, int source_o, int source_n, PooledList<EventModelingToken> tokens) {
		EventModelingLexer lexer = EventModelingLexer.ofCharSpan(source_a, source_o, source_n);
		String? error = null;
		int at = 0;
		while (at < source_n) {
			List<int?> kind = List<int?>.filled(1, null);
			Int32List length = Int32List(1);
			if (lexer.match(at, kind, length)) {
				int? t9203_p;
				if ((t9203_p = kind[0]) != null) {
					tokens.add(EventModelingToken.ofEventModelingTokenKindIntInt(t9203_p!, at, length[0]));
				}
				at += length[0];
				continue;
			}
			int skipped = at + 1;
			while ((skipped < source_n) && (!lexer.match(skipped, List<int?>.filled(1, null), Int32List(1)))) {
				skipped++;
			}
			if (error == null) {
				(int, int) t9204_t = TextPosition.of(source_a, source_o, source_n, at);
				int line = t9204_t.$1;
				int column = t9204_t.$2;
				error = "Lexer error on line ${line}, column ${column}: unexpected character: ->${String.fromCharCode(source_a[source_o + at])}<- at offset: ${at}, skipped ${skipped - at} characters.";
			}
			at = skipped;
		}
		tokens.add(EventModelingToken.ofEventModelingTokenKindIntInt(21, source_n, 0));
		return error;
	}

	static int? entityType(Uint16List word_a, int word_o, int word_n) {
		return CharSpan.isText(word_a, word_o, word_n, "rmo") ? 0 : (CharSpan.isText(word_a, word_o, word_n, "readmodel") ? 1 : (CharSpan.isText(word_a, word_o, word_n, "ui") ? 2 : (CharSpan.isText(word_a, word_o, word_n, "cmd") ? 3 : (CharSpan.isText(word_a, word_o, word_n, "command") ? 4 : (CharSpan.isText(word_a, word_o, word_n, "evt") ? 5 : (CharSpan.isText(word_a, word_o, word_n, "event") ? 6 : (CharSpan.isText(word_a, word_o, word_n, "pcr") ? 7 : (CharSpan.isText(word_a, word_o, word_n, "processor") ? 8 : null))))))));
	}

	static String entityTypeName(int type) {
		return (type == 0) ? "rmo" : ((type == 1) ? "readmodel" : ((type == 2) ? "ui" : ((type == 3) ? "cmd" : ((type == 4) ? "command" : ((type == 5) ? "evt" : ((type == 6) ? "event" : ((type == 7) ? "pcr" : ((type == 8) ? "processor" : (throw ArgumentError("ArgumentOutOfRangeException: type"))))))))));
	}

	static int? dataType(Uint16List word_a, int word_o, int word_n) {
		return CharSpan.isText(word_a, word_o, word_n, "json") ? 0 : (CharSpan.isText(word_a, word_o, word_n, "jsobj") ? 1 : (CharSpan.isText(word_a, word_o, word_n, "figma") ? 2 : (CharSpan.isText(word_a, word_o, word_n, "salt") ? 3 : (CharSpan.isText(word_a, word_o, word_n, "uri") ? 4 : (CharSpan.isText(word_a, word_o, word_n, "md") ? 5 : (CharSpan.isText(word_a, word_o, word_n, "html") ? 6 : (CharSpan.isText(word_a, word_o, word_n, "text") ? 7 : null)))))));
	}

	static String dataTypeName(int type) {
		return (type == 0) ? "json" : ((type == 1) ? "jsobj" : ((type == 2) ? "figma" : ((type == 3) ? "salt" : ((type == 4) ? "uri" : ((type == 5) ? "md" : ((type == 6) ? "html" : ((type == 7) ? "text" : (throw ArgumentError("ArgumentOutOfRangeException: type")))))))));
	}

	static int? keywordKind(Uint16List word_a, int word_o, int word_n) {
		return (CharSpan.isText(word_a, word_o, word_n, "tf") || CharSpan.isText(word_a, word_o, word_n, "timeframe")) ? 1 : ((CharSpan.isText(word_a, word_o, word_n, "rf") || CharSpan.isText(word_a, word_o, word_n, "resetframe")) ? 2 : (CharSpan.isText(word_a, word_o, word_n, "entity") ? 3 : (CharSpan.isText(word_a, word_o, word_n, "data") ? 4 : (CharSpan.isText(word_a, word_o, word_n, "note") ? 5 : (CharSpan.isText(word_a, word_o, word_n, "gwt") ? 6 : (CharSpan.isText(word_a, word_o, word_n, "given") ? 7 : (CharSpan.isText(word_a, word_o, word_n, "when") ? 8 : (CharSpan.isText(word_a, word_o, word_n, "then") ? 9 : ((EventModelingLexer.entityType(word_a, word_o, word_n) != null) ? 10 : ((EventModelingLexer.dataType(word_a, word_o, word_n) != null) ? 11 : null))))))))));
	}

	static int word(Uint16List text_a, int text_o, int text_n) {
		if ((text_n == 0) || (!(CharIsAscii.isAsciiLetter(text_a[text_o]) || (text_a[text_o] == 95)))) {
			return 0;
		}
		int length = 1;
		while ((length < text_n) && FlowchartText.isWordChar(text_a[text_o + length])) {
			length++;
		}
		return length;
	}

	static int dataBlockCharSpan(Uint16List text_a, int text_o, int text_n) {
		Int32List from = Int32List(1);
		from[0] = -1;
		Int32List at = Int32List(1);
		at[0] = 0;
		return EventModelingLexer.dataBlockCharSpanIntRefIntRefInt(text_a, text_o, text_n, 0, from, at);
	}

	bool match(int at, List<int?> kind, Int32List length) {
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + at;
		int text_n = this._source_n - at;
		int c = text_a[text_o];
		kind[0] = null;
		if (PreambleParser.isSpace(c)) {
			length[0] = 1;
			while ((length[0] < text_n) && PreambleParser.isSpace(text_a[text_o + length[0]])) {
				length[0]++;
			}
			return true;
		}
		if ((length[0] = EventModelingLexer.word(text_a, text_o, text_n)) > 0) {
			Uint16List word_a = text_a;
			int word_o = text_o;
			int word_n = length[0];
			if (CharSpan.sequenceEqual(word_a, word_o, word_n, chars("eventmodeling"), 0, 13)) {
				Uint16List after_a = text_a;
				int after_o = text_o + length[0];
				int after_n = text_n - length[0];
				kind[0] = (((after_n == 0) || PreambleParser.isSpace(after_a[after_o])) || CharSpan.startsWithCharSpanCharSpan(after_a, after_o, after_n, chars("%%"), 0, 2)) ? 0 : 17;
			} else {
				kind[0] = EventModelingLexer.keywordKind(word_a, word_o, word_n) ?? 17;
			}
			return true;
		}
		if ((c == 45) && CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("->>"), 0, 3)) {
			kind[0] = 12;
			length[0] = 3;
			return true;
		} else if ((c == 91) && CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("[["), 0, 2)) {
			kind[0] = 13;
			length[0] = 2;
			return true;
		} else if ((c == 93) && CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("]]"), 0, 2)) {
			kind[0] = 14;
			length[0] = 2;
			return true;
		} else if (c == 96) {
			kind[0] = 15;
			length[0] = 1;
			return true;
		} else if (c == 46) {
			kind[0] = 16;
			length[0] = 1;
			return true;
		}
		if (CharIsAscii.isAsciiDigit(c)) {
			length[0] = 1;
			while (((length[0] < 3) && (length[0] < text_n)) && CharIsAscii.isAsciiDigit(text_a[text_o + length[0]])) {
				length[0]++;
			}
			kind[0] = 18;
			return true;
		}
		if ((((c == 123) || (c == 34)) || (c == 39)) && ((length[0] = this.dataInline(at)) > 0)) {
			kind[0] = 19;
			return true;
		}
		bool t9209_b = c == 123;
		if (t9209_b) {
			Int32List t9205_r = Int32List(1);
			t9205_r[0] = this._blockFrom;
			Int32List t9206_r = Int32List(1);
			t9206_r[0] = this._blockAt;
			int t9207_v;
			try {
				t9207_v = EventModelingLexer.dataBlockCharSpanIntRefIntRefInt(this.source_a, this._source_o, this._source_n, at, t9205_r, t9206_r);
			} finally {
				this._blockFrom = t9205_r[0];
				this._blockAt = t9206_r[0];
			}
			t9209_b = (length[0] = t9207_v) > 0;
		}
		if (t9209_b) {
			kind[0] = 20;
			return true;
		}
		if ((length[0] = CommonTerminals.hidden(text_a, text_o, text_n)) > 0) {
			return true;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("/*"), 0, 2)) {
			int close = CharSpan.indexOf(text_a, text_o + 2, text_n - 2, chars("*/"), 0, 2);
			length[0] = (close < 0) ? 0 : (close + 4);
			return length[0] > 0;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("//"), 0, 2)) {
			int lineEnd = CharSpan.indexOfAnyCharSpanCharChar(text_a, text_o, text_n, 13, 10);
			length[0] = (lineEnd < 0) ? text_n : lineEnd;
			return true;
		}
		length[0] = 0;
		return false;
	}

	int dataInline(int at) {
		if (at >= this._lineEnd) {
			Uint16List rest_a = this.source_a;
			int rest_o = this._source_o + at;
			int rest_n = this._source_n - at;
			int end = SearchValues.indexOfAny(rest_a, rest_o, rest_n, EventModelingLexer.LineTerminators);
			Uint16List line_a = rest_a;
			int line_o = rest_o;
			int line_n = (end < 0) ? rest_n : end;
			this._lineEnd = at + line_n;
			this._lastBrace = at + CharSpan.lastIndexOfCharSpanChar(line_a, line_o, line_n, 125);
			this._lastDouble = at + CharSpan.lastIndexOfCharSpanChar(line_a, line_o, line_n, 34);
			this._lastSingle = at + CharSpan.lastIndexOfCharSpanChar(line_a, line_o, line_n, 39);
		}
		int t9210_s;
		int last = ((t9210_s = this.source_a[this._source_o + at]) == 123) ? this._lastBrace : ((t9210_s == 34) ? this._lastDouble : this._lastSingle);
		return (last > at) ? ((last - at) + 1) : 0;
	}

	static int dataBlockCharSpanIntRefIntRefInt(Uint16List source_a, int source_o, int source_n, int at, Int32List from, Int32List found) {
		int open = at + 1;
		int t9211_p;
		while ((open < source_n) && (((t9211_p = source_a[source_o + open]) == 32) || (t9211_p == 9))) {
			open++;
		}
		if (CharSpan.startsWithCharSpanCharSpan(source_a, source_o + open, source_n - open, chars("\r\n"), 0, 2)) {
			open += 2;
		} else if ((open < source_n) && (source_a[source_o + open] == 10)) {
			open++;
		} else {
			return 0;
		}
		if (((from[0] < 0) || (from[0] > open)) || ((found[0] >= 0) && (found[0] < open))) {
			from[0] = open;
			found[0] = -1;
			for (int n = EventModelingLexer.lineFeed(source_a, source_o, source_n, open); n >= 0; n = EventModelingLexer.lineFeed(source_a, source_o, source_n, n + 1)) {
				if ((((n + 1) < source_n) && (source_a[source_o + (n + 1)] == 125)) && (EventModelingLexer.terminator(source_a, source_o, source_n, n + 2) > 0)) {
					found[0] = n;
					break;
				}
			}
		}
		if (found[0] >= 0) {
			return EventModelingLexer.terminator(source_a, source_o, source_n, found[0] + 2) - at;
		}
		int t9212_p = 0;
		return (((open < source_n) && (source_a[source_o + open] == 125)) && ((t9212_p = EventModelingLexer.terminator(source_a, source_o, source_n, open + 1)) > 0)) ? (t9212_p - at) : 0;
	}

	static int lineFeed(Uint16List source_a, int source_o, int source_n, int from) {
		int at = SpanIndexOf.indexOfCharSpanChar(source_a, source_o + from, source_n - from, 10);
		return (at < 0) ? (-1) : (from + at);
	}

	static int terminator(Uint16List source_a, int source_o, int source_n, int at) {
		if (CharSpan.startsWithCharSpanCharSpan(source_a, source_o + at, source_n - at, chars("\r\n"), 0, 2)) {
			return at + 2;
		}
		if ((at == source_n) || PreambleParser.isSpace(source_a[source_o + at])) {
			return ((at < source_n) && (source_a[source_o + at] == 10)) ? (at + 1) : at;
		}
		return 0;
	}
}
