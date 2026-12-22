// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceLexer {
	static const int Initial = 0;
	static const int IdCondition = 1;
	static const int AliasCondition = 2;
	static const int LineCondition = 3;
	static const int ConfigCondition = 4;
	static const int AccTitleCondition = 5;
	static const int AccDescrCondition = 6;
	static const int AccDescrMultiline = 7;
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	PooledBytes _conditions = PooledBytes();
	int _at = 0;
	bool _done = false;
	static final List<(String, int)?> Arrows = SequenceLexer.buildArrows();

	SequenceLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t14810_o = text_o;
		int t14811_n = text_n;
		this.text_a = text_a;
		this._text_o = t14810_o;
		this._text_n = t14811_n;
		this._conditions = PooledBytes.ofInt(8);
		this._conditions.add(0);
	}

	SequenceLexer();

	SequenceLexer._copy(SequenceLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._conditions = other._conditions.copy();
		this._at = other._at;
		this._done = other._done;
	}

	SequenceLexer copy() {
		return SequenceLexer._copy(this);
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<SequenceToken> tokens) {
		SequenceLexer lexer = SequenceLexer.ofCharSpan(text_a, text_o, text_n);
		try {
			while (true) {
				SequenceToken token = lexer.next();
				tokens.add(token);
				int t14813_p;
				if (((t14813_p = token.kind) == 0) || (t14813_p == 1)) {
					if (token.kind != 0) {
						tokens.add(SequenceToken.ofSequenceTokenKindIntIntByte(0, text_n, 0, 0));
					}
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

	SequenceToken next() {
		while (true) {
			if (this._done) {
				return SequenceToken.ofSequenceTokenKindIntIntByte(0, this._text_n, 0, 0);
			}
			if (this._at >= this._text_n) {
				this._done = true;
			}
			int t14814_s;
			SequenceToken token = ((t14814_s = this.condition) == 0) ? this.initialRule() : ((t14814_s == 1) ? this.idRule() : ((t14814_s == 2) ? this.aliasRule() : ((t14814_s == 3) ? this.lineRule() : ((t14814_s == 4) ? this.configRule() : (((t14814_s == 5) || (t14814_s == 6)) ? this.accValueRule() : this.accDescrMultilineRule())))));
			if (token.kind == 0) {
				return (this._at >= this._text_n) ? (SequenceToken.ofSequenceTokenKindIntIntByte(0, this._text_n, 0, 0)) : (SequenceToken.ofSequenceTokenKindIntIntByte(1, this._at, 0, 0));
			}
			int t14815_p;
			if (!(((t14815_p = token.kind) == 2) || (t14815_p == 3))) {
				return token;
			}
		}
	}

	SequenceToken take(int kind, int length, int value) {
		SequenceToken token = SequenceToken.ofSequenceTokenKindIntIntByte(kind, this._at, length, value);
		this._at += length;
		return token;
	}

	SequenceToken initialRule() {
		Int32List length = Int32List(1);
		Int32List value = Int32List(1);
		int kind = SequenceLexer.matchInitial(this.text_a, this._text_o, this._text_n, this._at, length, value);
		if ((((((((((((kind == 11) || (kind == 13)) || (kind == 14)) || (kind == 15)) || (kind == 16)) || (kind == 17)) || (kind == 18)) || (kind == 19)) || (kind == 20)) || (kind == 21)) || (kind == 22)) || (kind == 23)) {
			this.push(3);
		} else if (((((kind == 7) || (kind == 8)) || (kind == 10)) || (kind == 34)) || (kind == 35)) {
			this.push(1);
		} else if (kind == 38) {
			this.push(5);
		} else if (kind == 40) {
			this.push(6);
		} else if (kind == 3) {
			this.push(7);
		} else if (kind == 46) {
			{
				int start = this._at;
				this._at += length[0];
				int trimmed_p = StateLexer.trim(this.text_a, this._text_o + start, length[0]);
				Uint16List trimmed_a = this.text_a;
				int trimmed_o = trimmed_p ~/ 67108864;
				int trimmed_n = trimmed_p % 67108864;
				int t14819_p = StateLexer.trimStart(this.text_a, this._text_o + start, length[0]);
				Uint16List t14816_a = this.text_a;
				int t14817_o = t14819_p ~/ 67108864;
				int t14818_n = t14819_p % 67108864;
				int lead = t14818_n;
				return SequenceToken.ofSequenceTokenKindIntIntByte(46, start + (length[0] - lead), trimmed_n, 0);
			}
		}
		return this.take(kind, length[0], value[0]);
	}

	static int matchInitial(Uint16List text_a, int text_o, int text_n, int at, Int32List length, Int32List value) {
		value[0] = 0;
		length[0] = 0;
		if (at >= text_n) {
			return 4;
		}
		int c = text_a[text_o + at];
		if (c == 10) {
			length[0] = SequenceLexer.runOf(text_a, text_o, text_n, at, 10);
			return 4;
		}
		if (PreambleParser.isSpace(c)) {
			int end = at;
			while ((end < text_n) && PreambleParser.isSpace(text_a[text_o + end])) {
				end++;
			}
			length[0] = end - at;
			return 2;
		}
		if (((c == 35) || ((c == 37) && (SequenceLexer.at(text_a, text_o, text_n, at + 1) != 123))) || (((c != 125) && (SequenceLexer.at(text_a, text_o, text_n, at + 1) == 37)) && (SequenceLexer.at(text_a, text_o, text_n, at + 2) == 37))) {
			length[0] = SequenceLexer.lineLength(text_a, text_o, text_n, at);
			return 2;
		}
		length[0] = SequenceLexer.numLength(text_a, text_o, text_n, at);
		if (length[0] > 0) {
			return 47;
		}
		int keyword = SequenceLexer.keywordAt(text_a, text_o, text_n, at, length);
		if (keyword != 0) {
			return keyword;
		}
		if (c == 44) {
			length[0] = 1;
			return 45;
		} else if (c == 59) {
			length[0] = 1;
			return 4;
		}
		length[0] = SequenceLexer.actorLength(text_a, text_o, text_n, at);
		if (length[0] > 0) {
			return 46;
		}
		Int32List arrow = Int32List(1);
		length[0] = SequenceLexer.arrowLength(text_a, text_o, text_n, at, arrow);
		if (length[0] > 0) {
			value[0] = arrow[0] & 0xFF;
			return 51;
		}
		if (c == 58) {
			int end = at + 1;
			int t14820_p;
			while ((end < text_n) && (!((((t14820_p = text_a[text_o + end]) == 35) || (t14820_p == 10)) || (t14820_p == 59)))) {
				end++;
			}
			length[0] = end - at;
			return 52;
		} else if (c == 43) {
			length[0] = 1;
			return 53;
		} else if (c == 45) {
			length[0] = 1;
			return 54;
		} else if ((c == 40) && (SequenceLexer.at(text_a, text_o, text_n, at + 1) == 41)) {
			length[0] = 2;
			return 55;
		}
		length[0] = 1;
		return 5;
	}

	static int keywordAt(Uint16List text_a, int text_o, int text_n, int at, Int32List length) {
		Uint16List word_a = text_a;
		int word_o = text_o + at;
		int word_n = text_n - at;
		int wordLength = 0;
		while ((wordLength < word_n) && SequenceLexer.isKeywordChar(word_a[word_o + wordLength])) {
			wordLength++;
		}
		length[0] = wordLength;
		int t14821_o = word_o;
		int t14822_n = wordLength;
		word_a = word_a;
		word_o = t14821_o;
		word_n = t14822_n;
		if ((wordLength == 3) && SequenceLexer.is_(word_a, word_o, word_n, "box")) {
			return 11;
		} else if ((wordLength == 3) && SequenceLexer.is_(word_a, word_o, word_n, "opt")) {
			return 15;
		} else if ((wordLength == 3) && SequenceLexer.is_(word_a, word_o, word_n, "alt")) {
			return 16;
		} else if ((wordLength == 3) && SequenceLexer.is_(word_a, word_o, word_n, "par")) {
			return 18;
		} else if ((wordLength == 3) && SequenceLexer.is_(word_a, word_o, word_n, "and")) {
			return 20;
		} else if ((wordLength == 3) && SequenceLexer.is_(word_a, word_o, word_n, "end")) {
			return 24;
		} else if ((wordLength == 3) && SequenceLexer.is_(word_a, word_o, word_n, "off")) {
			return 44;
		} else if ((wordLength == 4) && SequenceLexer.is_(word_a, word_o, word_n, "loop")) {
			return 13;
		} else if ((wordLength == 4) && SequenceLexer.is_(word_a, word_o, word_n, "rect")) {
			return 14;
		} else if ((wordLength == 4) && SequenceLexer.is_(word_a, word_o, word_n, "else")) {
			return 17;
		} else if ((wordLength == 4) && SequenceLexer.is_(word_a, word_o, word_n, "over")) {
			return 32;
		} else if ((wordLength == 4) && SequenceLexer.is_(word_a, word_o, word_n, "note")) {
			return 33;
		} else if ((wordLength == 4) && (SequenceLexer.is_(word_a, word_o, word_n, "left") && SequenceLexer.of(text_a, text_o, text_n, at + 4))) {
			length[0] = 7;
			return 26;
		} else if ((wordLength == 4) && (SequenceLexer.is_(word_a, word_o, word_n, "link") && SequenceLexer.linkFollows(text_a, text_o, text_n, at + 4))) {
			return 29;
		} else if ((wordLength == 5) && SequenceLexer.is_(word_a, word_o, word_n, "actor")) {
			return 8;
		} else if ((wordLength == 5) && SequenceLexer.is_(word_a, word_o, word_n, "break")) {
			return 23;
		} else if ((wordLength == 5) && (SequenceLexer.is_(word_a, word_o, word_n, "right") && SequenceLexer.of(text_a, text_o, text_n, at + 5))) {
			length[0] = 8;
			return 27;
		} else if ((wordLength == 5) && (SequenceLexer.is_(word_a, word_o, word_n, "links") && SequenceLexer.linkFollows(text_a, text_o, text_n, at + 5))) {
			return 28;
		} else if ((wordLength == 5) && SequenceLexer.is_(word_a, word_o, word_n, "title")) {
			return SequenceLexer.titleRule(text_a, text_o, text_n, at, length);
		} else if ((wordLength == 6) && SequenceLexer.is_(word_a, word_o, word_n, "create")) {
			return 9;
		} else if ((wordLength == 6) && SequenceLexer.is_(word_a, word_o, word_n, "option")) {
			return 22;
		} else if ((wordLength == 7) && SequenceLexer.is_(word_a, word_o, word_n, "destroy")) {
			return 10;
		} else if ((wordLength == 7) && (SequenceLexer.is_(word_a, word_o, word_n, "details") && SequenceLexer.linkFollows(text_a, text_o, text_n, at + 7))) {
			return 31;
		} else if ((wordLength == 8) && SequenceLexer.is_(word_a, word_o, word_n, "par_over")) {
			return 19;
		} else if ((wordLength == 8) && SequenceLexer.is_(word_a, word_o, word_n, "critical")) {
			return 21;
		} else if ((wordLength == 8) && SequenceLexer.is_(word_a, word_o, word_n, "activate")) {
			return 34;
		} else if ((wordLength == 8) && SequenceLexer.is_(word_a, word_o, word_n, "acctitle")) {
			return SequenceLexer.accRule(text_a, text_o, text_n, at + 8, 38, at, length);
		} else if ((wordLength == 8) && SequenceLexer.is_(word_a, word_o, word_n, "accdescr")) {
			return SequenceLexer.accRule(text_a, text_o, text_n, at + 8, 40, at, length);
		} else if ((wordLength == 10) && SequenceLexer.is_(word_a, word_o, word_n, "deactivate")) {
			return 35;
		} else if ((wordLength == 10) && (SequenceLexer.is_(word_a, word_o, word_n, "properties") && SequenceLexer.linkFollows(text_a, text_o, text_n, at + 10))) {
			return 30;
		} else if ((wordLength == 10) && SequenceLexer.is_(word_a, word_o, word_n, "autonumber")) {
			return 43;
		} else if ((wordLength == 11) && SequenceLexer.is_(word_a, word_o, word_n, "participant")) {
			return 7;
		} else if ((wordLength == 15) && SequenceLexer.is_(word_a, word_o, word_n, "sequencediagram")) {
			return 6;
		}
		length[0] = 0;
		return 0;
	}

	static bool of(Uint16List text_a, int text_o, int text_n, int at) {
		return (((SequenceLexer.at(text_a, text_o, text_n, at) == 32) && (SequenceLexer.lower(SequenceLexer.at(text_a, text_o, text_n, at + 1)) == 111)) && (SequenceLexer.lower(SequenceLexer.at(text_a, text_o, text_n, at + 2)) == 102)) && (!SequenceLexer.isKeywordChar(SequenceLexer.at(text_a, text_o, text_n, at + 3)));
	}

	static bool linkFollows(Uint16List text_a, int text_o, int text_n, int at) {
		int end = at;
		int t14823_p;
		while ((end < text_n) && (((t14823_p = text_a[text_o + end]) == 32) || (t14823_p == 9))) {
			end++;
		}
		int t14824_p = 0;
		return (((end > at) && (end < text_n)) && (!(((((((((((((t14824_p = text_a[text_o + end]) == 47) || (t14824_p == 92)) || (t14824_p == 43)) || (t14824_p == 40)) || (t14824_p == 41)) || (t14824_p == 60)) || (t14824_p == 62)) || (t14824_p == 58)) || (t14824_p == 10)) || (t14824_p == 44)) || (t14824_p == 59)) || (t14824_p == 45)))) && (!PreambleParser.isSpace(text_a[text_o + end]));
	}

	static int titleRule(Uint16List text_a, int text_o, int text_n, int at, Int32List length) {
		length[0] = 0;
		int kind = 36;
		int after = at + 5;
		if (SequenceLexer.at(text_a, text_o, text_n, after) == 58) {
			kind = 37;
			after++;
		}
		if ((after >= text_n) || (!PreambleParser.isSpace(text_a[text_o + after]))) {
			return 0;
		}
		int end = after + 1;
		int t14825_p;
		while ((end < text_n) && (!((((t14825_p = text_a[text_o + end]) == 35) || (t14825_p == 10)) || (t14825_p == 59)))) {
			end++;
		}
		if (end == (after + 1)) {
			return 0;
		}
		length[0] = end - at;
		return kind;
	}

	static int accRule(Uint16List text_a, int text_o, int text_n, int after, int kind, int at, Int32List length) {
		length[0] = 0;
		int end = SequenceLexer.skipSpace(text_a, text_o, text_n, after);
		int c = SequenceLexer.at(text_a, text_o, text_n, end);
		if (c == 58) {
			length[0] = SequenceLexer.skipSpace(text_a, text_o, text_n, end + 1) - at;
			return kind;
		}
		if ((c == 123) && (kind == 40)) {
			length[0] = SequenceLexer.skipSpace(text_a, text_o, text_n, end + 1) - at;
			return 3;
		}
		return 0;
	}

	static int numLength(Uint16List text_a, int text_o, int text_n, int at) {
		int digits = 0;
		while (((at + digits) < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + (at + digits)])) {
			digits++;
		}
		if (SequenceLexer.at(text_a, text_o, text_n, at + digits) == 46) {
			int fraction = 0;
			while (((fraction < 2) && ((((at + digits) + 1) + fraction) < text_n)) && CharIsAscii.isAsciiDigit(text_a[text_o + (((at + digits) + 1) + fraction)])) {
				fraction++;
			}
			for (int n = fraction; n >= 1; n--) {
				if (SequenceLexer.numberEnds(text_a, text_o, text_n, ((at + digits) + 1) + n)) {
					return (digits + 1) + n;
				}
			}
		}
		return ((digits > 0) && SequenceLexer.numberEnds(text_a, text_o, text_n, at + digits)) ? digits : 0;
	}

	static bool numberEnds(Uint16List text_a, int text_o, int text_n, int at) {
		int t14826_p = 0;
		return (at < text_n) && (((t14826_p = text_a[text_o + at]) == 32) || (t14826_p == 10));
	}

	static int actorLength(Uint16List text_a, int text_o, int text_n, int at) {
		int end = at;
		while ((end < text_n) && SequenceLexer.isActorStart(text_a[text_o + end])) {
			end++;
		}
		if (end == at) {
			return 0;
		}
		while (!SequenceLexer.endsActor(text_a, text_o, text_n, end)) {
			int run = ((end < text_n) && (text_a[text_o + end] == 45)) ? (end + 1) : end;
			int stop = run;
			while ((stop < text_n) && SequenceLexer.isActorRest(text_a[text_o + stop])) {
				stop++;
			}
			if (stop == run) {
				break;
			}
			end = stop;
		}
		return end - at;
	}

	static bool isActorStart(int c) {
		return !((((((((((((c == 47) || (c == 92)) || (c == 43)) || (c == 40)) || (c == 41)) || (c == 60)) || (c == 45)) || (c == 62)) || (c == 58)) || (c == 10)) || (c == 44)) || (c == 59));
	}

	static bool isActorRest(int c) {
		return !((((((((c == 43) || (c == 60)) || (c == 45)) || (c == 62)) || (c == 58)) || (c == 10)) || (c == 44)) || (c == 59));
	}

	static bool endsActor(Uint16List text_a, int text_o, int text_n, int at) {
		int a = SequenceLexer.at(text_a, text_o, text_n, at);
		int b = SequenceLexer.at(text_a, text_o, text_n, at + 1);
		int c = SequenceLexer.at(text_a, text_o, text_n, at + 2);
		return (a == 45) ? (((((((b == 120) || (b == 88)) || (b == 45)) || (b == 41)) || (b == 92)) || (b == 47)) || ((b == 124) && ((c == 92) || (c == 47)))) : ((a == 47) ? (((b == 124) && (c == 45)) || ((b == 47) && (c == 45))) : ((a == 92) ? (((b == 124) && (c == 45)) || ((b == 92) && (c == 45))) : ((a == 40) ? (b == 41) : false)));
	}

	static int arrowLength(Uint16List text_a, int text_o, int text_n, int at, Int32List arrow) {
		Uint16List rest_a = text_a;
		int rest_o = text_o + at;
		int rest_n = text_n - at;
		List<(String, int)?> t14827_l = SequenceLexer.Arrows;
		int t14828_n = t14827_l.length;
		for (int t14829_i = 0; t14829_i < t14828_n; t14829_i++) {
			(String, int) t14830_e = t14827_l[t14829_i]!;
			String pattern = t14830_e.$1;
			int value = t14830_e.$2;
			{
				if (SequenceLexer.startsWithFolded(rest_a, rest_o, rest_n, pattern!)) {
					arrow[0] = value;
					return pattern!.length;
				}
			}
		}
		arrow[0] = 0;
		return 0;
	}

	static List<(String, int)?> buildArrows() {
		return <(String, int)?>[("->>", 0), ("<<->>", 33), ("-->>", 1), ("<<-->>", 34), ("->", 5), ("-->", 6), ("-x", 3), ("--x", 4), ("-)", 24), ("--)", 25), ("--|\\", 51), ("--|/", 52), ("--\\\\", 53), ("--//", 54), ("/|--", 55), ("\\|--", 56), ("//--", 57), ("\\\\--", 58), ("-|\\", 41), ("-|/", 42), ("-\\\\", 43), ("-//", 44), ("/|-", 45), ("\\|-", 46), ("//-", 47), ("\\\\-", 48)];
	}

	SequenceToken idRule() {
		Int32List length = Int32List(1);
		Int32List next = Int32List(1);
		int kind = SequenceLexer.matchId(this.text_a, this._text_o, this._text_n, this._at, length, next);
		int t14831_s = next[0];
		if (t14831_s == 1) {
			this.push(4);
		} else if (t14831_s == 2) {
			this.push(2);
		} else if (t14831_s == 3) {
			this.pop();
		}
		if ((kind == 46) || (kind == 5)) {
			int start = this._at;
			this._at += length[0];
			Uint16List match_a = this.text_a;
			int match_o = this._text_o + start;
			int match_n = length[0];
			int t14835_p = StateLexer.trimStart(match_a, match_o, match_n);
			Uint16List t14832_a = match_a;
			int t14833_o = t14835_p ~/ 67108864;
			int t14834_n = t14835_p % 67108864;
			int lead = match_n - t14834_n;
			int t14839_p = StateLexer.trim(match_a, match_o, match_n);
			Uint16List t14836_a = match_a;
			int t14837_o = t14839_p ~/ 67108864;
			int t14838_n = t14839_p % 67108864;
			return SequenceToken.ofSequenceTokenKindIntIntByte(kind, start + lead, t14838_n, 0);
		}
		return this.take(kind, length[0], 0);
	}

	static int matchId(Uint16List text_a, int text_o, int text_n, int at, Int32List length, Int32List next) {
		next[0] = 0;
		length[0] = 0;
		if (at >= text_n) {
			return 0;
		}
		int c = text_a[text_o + at];
		if ((c != 10) && PreambleParser.isSpace(c)) {
			length[0] = SequenceLexer.sameLineSpace(text_a, text_o, text_n, at) - at;
			return 2;
		}
		if (c == 35) {
			length[0] = SequenceLexer.lineLength(text_a, text_o, text_n, at);
			return 2;
		}
		if ((c == 64) && (SequenceLexer.at(text_a, text_o, text_n, at + 1) == 123)) {
			length[0] = 2;
			next[0] = 1;
			return 48;
		}
		int word = at;
		while (((word < text_n) && SequenceLexer.isIdChar(text_a[text_o + word])) && (!PreambleParser.isSpace(text_a[text_o + word]))) {
			word++;
		}
		if (word > at) {
			int space = SequenceLexer.skipSpace(text_a, text_o, text_n, word);
			if ((SequenceLexer.at(text_a, text_o, text_n, space) == 64) && (SequenceLexer.at(text_a, text_o, text_n, space + 1) == 123)) {
				length[0] = word - at;
				return 46;
			}
			if ((space > word) && SequenceLexer.asFollows(text_a, text_o, text_n, space)) {
				length[0] = word - at;
				next[0] = 2;
				return 46;
			}
		}
		int run = at;
		while ((run < text_n) && SequenceLexer.isIdChar(text_a[text_o + run])) {
			run++;
		}
		if (run > at) {
			int t14840_p = 0;
			bool follows = (run >= text_n) || (((t14840_p = text_a[text_o + run]) == 10) || (t14840_p == 59));
			if (run >= text_n) {
				length[0] = run - at;
				next[0] = 3;
				return 46;
			}
			for (int end = run; end > at; end--) {
				if (end < run) {
					int d = text_a[text_o + end];
					follows = (d == 35) || (PreambleParser.isSpace(d) && follows);
				}
				if (follows) {
					length[0] = end - at;
					next[0] = 3;
					return 46;
				}
			}
		}
		next[0] = 3;
		if (SequenceLexer.at(text_a, text_o, text_n, run) == 60) {
			length[0] = SequenceLexer.lineLength(text_a, text_o, text_n, at);
			return 5;
		}
		length[0] = SequenceLexer.lineLength(text_a, text_o, text_n, at);
		if (length[0] == 0) {
			next[0] = 0;
			return 0;
		}
		return 5;
	}

	static bool isIdChar(int c) {
		return !(((((((c == 60) || (c == 62)) || (c == 58)) || (c == 10)) || (c == 44)) || (c == 59)) || (c == 64));
	}

	static bool asFollows(Uint16List text_a, int text_o, int text_n, int at) {
		return (((SequenceLexer.lower(SequenceLexer.at(text_a, text_o, text_n, at)) == 97) && (SequenceLexer.lower(SequenceLexer.at(text_a, text_o, text_n, at + 1)) == 115)) && ((at + 2) < text_n)) && PreambleParser.isSpace(text_a[text_o + (at + 2)]);
	}

	SequenceToken aliasRule() {
		int c = SequenceLexer.at(this.text_a, this._text_o, this._text_n, this._at);
		if (((c != 10) && (this._at < this._text_n)) && PreambleParser.isSpace(c)) {
			return this.take(2, SequenceLexer.sameLineSpace(this.text_a, this._text_o, this._text_n, this._at) - this._at, 0);
		}
		if (c == 35) {
			return this.take(2, SequenceLexer.lineLength(this.text_a, this._text_o, this._text_n, this._at), 0);
		}
		this.pop();
		this.pop();
		if (((SequenceLexer.lower(c) == 97) && (SequenceLexer.lower(SequenceLexer.at(this.text_a, this._text_o, this._text_n, this._at + 1)) == 115)) && (!SequenceLexer.isKeywordChar(SequenceLexer.at(this.text_a, this._text_o, this._text_n, this._at + 2)))) {
			this.push(3);
			return this.take(12, 2, 0);
		}
		return this.take(4, 0, 0);
	}

	SequenceToken lineRule() {
		int c = SequenceLexer.at(this.text_a, this._text_o, this._text_n, this._at);
		if (((c != 10) && (this._at < this._text_n)) && PreambleParser.isSpace(c)) {
			return this.take(2, SequenceLexer.sameLineSpace(this.text_a, this._text_o, this._text_n, this._at) - this._at, 0);
		}
		if (c == 35) {
			return this.take(2, SequenceLexer.lineLength(this.text_a, this._text_o, this._text_n, this._at), 0);
		}
		int end = this._at;
		int t14841_p;
		while ((end < this._text_n) && (!((((t14841_p = this.text_a[this._text_o + end]) == 35) || (t14841_p == 10)) || (t14841_p == 59)))) {
			end++;
		}
		this.pop();
		return this.take(25, end - this._at, 0);
	}

	SequenceToken configRule() {
		if (this._at >= this._text_n) {
			return SequenceToken.ofSequenceTokenKindIntIntByte(0, this._at, 0, 0);
		}
		if (this.text_a[this._text_o + this._at] != 125) {
			int end = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + this._at, this._text_n - this._at, 125);
			return this.take(49, (end < 0) ? (this._text_n - this._at) : end, 0);
		}
		this.pop();
		int space = SequenceLexer.skipSpace(this.text_a, this._text_o, this._text_n, this._at + 1);
		if ((space > (this._at + 1)) && SequenceLexer.asFollows(this.text_a, this._text_o, this._text_n, space)) {
			this.push(2);
		} else {
			this.pop();
		}
		return this.take(50, 1, 0);
	}

	SequenceToken accValueRule() {
		int kind = (this.condition == 5) ? 39 : 41;
		this.pop();
		return this.take(kind, SequenceLexer.lineLength(this.text_a, this._text_o, this._text_n, this._at), 0);
	}

	SequenceToken accDescrMultilineRule() {
		if (SequenceLexer.at(this.text_a, this._text_o, this._text_n, this._at) == 125) {
			this.pop();
			return this.take(2, 1, 0);
		}
		int end = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + this._at, this._text_n - this._at, 125);
		return this.take(42, (end < 0) ? (this._text_n - this._at) : end, 0);
	}

	static int at(Uint16List text_a, int text_o, int text_n, int at) {
		return (at < text_n) ? text_a[text_o + at] : 0;
	}

	static int runOf(Uint16List text_a, int text_o, int text_n, int at, int c) {
		int end = at;
		while ((end < text_n) && (text_a[text_o + end] == c)) {
			end++;
		}
		return end - at;
	}

	static int lineLength(Uint16List text_a, int text_o, int text_n, int at) {
		int end = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + at, text_n - at, 10);
		return (end < 0) ? (text_n - at) : end;
	}

	static int skipSpace(Uint16List text_a, int text_o, int text_n, int at) {
		while ((at < text_n) && PreambleParser.isSpace(text_a[text_o + at])) {
			at++;
		}
		return at;
	}

	static int sameLineSpace(Uint16List text_a, int text_o, int text_n, int at) {
		while (((at < text_n) && (text_a[text_o + at] != 10)) && PreambleParser.isSpace(text_a[text_o + at])) {
			at++;
		}
		return at;
	}

	static bool isKeywordChar(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}

	static int lower(int c) {
		return CharIsAscii.isAsciiLetterUpper(c) ? ((c + 32) & 0xFFFF) : c;
	}

	static bool is_(Uint16List word_a, int word_o, int word_n, String keyword) {
		for (int i = 0; i < keyword.length; i++) {
			if (SequenceLexer.lower(word_a[word_o + i]) != keyword.codeUnitAt(i)) {
				return false;
			}
		}
		return true;
	}

	static bool startsWithFolded(Uint16List text_a, int text_o, int text_n, String pattern) {
		if (text_n < pattern.length) {
			return false;
		}
		for (int i = 0; i < pattern.length; i++) {
			if (SequenceLexer.lower(text_a[text_o + i]) != pattern.codeUnitAt(i)) {
				return false;
			}
		}
		return true;
	}
}
