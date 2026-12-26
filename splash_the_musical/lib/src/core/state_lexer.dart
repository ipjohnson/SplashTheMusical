// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateLexer {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	PooledBytes _conditions = PooledBytes();
	int _at = 0;
	bool _done = false;
	int _noDirectionBefore = 0;
	static final SearchValues LineEnds = SearchValues(Uint16List.fromList([10, 13, 8232, 8233]), 0, 4);

	StateLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t15483_o = text_o;
		int t15484_n = text_n;
		this.text_a = text_a;
		this._text_o = t15483_o;
		this._text_n = t15484_n;
		this._conditions = PooledBytes.ofInt(8);
		this._conditions.add(0);
	}

	StateLexer();

	StateLexer._copy(StateLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._conditions = other._conditions.copy();
		this._at = other._at;
		this._done = other._done;
		this._noDirectionBefore = other._noDirectionBefore;
	}

	StateLexer copy() {
		return StateLexer._copy(this);
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<StateToken> tokens) {
		StateLexer lexer = StateLexer.ofCharSpan(text_a, text_o, text_n);
		try {
			while (true) {
				StateToken token = lexer.next();
				tokens.add(token);
				int t15486_p;
				if ((((t15486_p = token.kind) == 0) || (t15486_p == 1)) || (t15486_p == 2)) {
					if (token.kind != 0) {
						tokens.add(StateToken.ofStateTokenKindIntIntByte(0, text_n, 0, 0));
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

	StateToken next() {
		while (true) {
			if (this._done) {
				return StateToken.ofStateTokenKindIntIntByte(0, this._text_n, 0, 0);
			}
			if (this._at >= this._text_n) {
				this._done = true;
			}
			int before = this._at;
			int condition = this.condition;
			int depth = this._conditions.count;
			List<bool> matched = List<bool>.filled(1, false);
			StateToken token = this.rule(matched);
			if (!matched[0]) {
				return (this._at >= this._text_n) ? (StateToken.ofStateTokenKindIntIntByte(0, this._text_n, 0, 0)) : (StateToken.ofStateTokenKindIntIntByte(1, this._at, 0, 0));
			}
			if (!(token.kind == 0)) {
				return token;
			}
			if ((((this._at == before) && (this.condition == condition)) && (this._conditions.count == depth)) && (!this._done)) {
				return StateToken.ofStateTokenKindIntIntByte(1, this._at, 0, 0);
			}
		}
	}

	StateToken rule(List<bool> matched) {
		matched[0] = true;
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		int t15488_s = this.condition;
		if (t15488_s == 0) {
			return this.initialRule(rest_a, rest_o, rest_n, matched);
		} else if (t15488_s == 19) {
			return this.structRule(rest_a, rest_o, rest_n, matched);
		} else if (t15488_s == 1) {
			return this.stateRule(rest_a, rest_o, rest_n, matched);
		} else if (t15488_s == 2) {
			if ((rest_n > 0) && (rest_a[rest_o] == 34)) {
				this.pop();
				return this.skip(1);
			}
			return this.token(30, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 34), 0);
		} else if (t15488_s == 3) {
			{
				Int32List length = Int32List(1);
				length[0] = StateLexer.notAnyCharSpanCharChar(rest_a, rest_o, rest_n, 10, 123);
				if (!StateLexer.processId(rest_a, rest_o, rest_n, length)) {
					return this.skip(length[0]);
				}
				this.pop();
				return this.token(32, length[0], 0);
			}
		} else if (t15488_s == 4) {
			int digits = StateLexer.digits(rest_a, rest_o, rest_n);
			if (digits > 0) {
				return this.token(11, digits, 0);
			}
			int space = StateLexer.spaces(rest_a, rest_o, rest_n);
			if ((space > 0) && StateLexer.keyword(rest_a, rest_o + space, rest_n - space, "width")) {
				this.pop();
				return this.skip(space + 5);
			}
		} else if (t15488_s == 5) {
			this.pop();
			return this.token(13, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10), 0);
		} else if (t15488_s == 6) {
			this.pop();
			return this.token(15, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10), 0);
		} else if (t15488_s == 7) {
			if ((rest_n > 0) && (rest_a[rest_o] == 125)) {
				this.pop();
				return this.skip(1);
			}
			return this.token(16, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 125), 0);
		} else if (t15488_s == 8) {
			int t15489_p = 0;
			if (StateLexer.startsWith(rest_a, rest_o, rest_n, "default") && ((t15489_p = StateLexer.spaces(rest_a, rest_o + 7, rest_n - 7)) > 0)) {
				this.pop();
				this.push(9);
				return this.token(18, 7 + t15489_p, 0);
			}
			int word = StateLexer.word(rest_a, rest_o, rest_n);
			int t15490_p = 0;
			if ((word > 0) && ((t15490_p = StateLexer.spaces(rest_a, rest_o + word, rest_n - word)) > 0)) {
				this.pop();
				this.push(9);
				return this.token(19, word + t15490_p, 0);
			}
		} else if (t15488_s == 9) {
			this.pop();
			return this.token(20, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10), 0);
		} else if (t15488_s == 10) {
			int length = StateLexer.classIds(rest_a, rest_o, rest_n);
			if (length > 0) {
				this.pop();
				this.push(11);
				return this.token(22, length, 0);
			}
		} else if (t15488_s == 11) {
			this.pop();
			return this.token(23, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10), 0);
		} else if (t15488_s == 12) {
			int ids = 0;
			while ((ids < rest_n) && (StateLexer.isWordChar(rest_a[rest_o + ids]) || (rest_a[rest_o + ids] == 44))) {
				ids++;
			}
			int t15491_p = 0;
			if ((ids > 0) && ((t15491_p = StateLexer.spaces(rest_a, rest_o + ids, rest_n - ids)) > 0)) {
				this.pop();
				this.push(13);
				return this.token(25, ids + t15491_p, 0);
			}
		} else if (t15488_s == 13) {
			this.pop();
			return this.token(26, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10), 0);
		} else if (t15488_s == 14) {
			if (StateLexer.keyword(rest_a, rest_o, rest_n, "left of")) {
				this.pop();
				this.push(15);
				return this.token(37, 7, 0);
			}
			if (StateLexer.keyword(rest_a, rest_o, rest_n, "right of")) {
				this.pop();
				this.push(15);
				return this.token(38, 8, 0);
			}
			if ((rest_n > 0) && (rest_a[rest_o] == 34)) {
				this.pop();
				this.push(17);
				return this.skip(1);
			}
		} else if (t15488_s == 15) {
			int space = StateLexer.spaces(rest_a, rest_o, rest_n);
			Int32List id = Int32List(1);
			id[0] = space;
			int t15492_p;
			while (((id[0] < rest_n) && (!((((t15492_p = rest_a[rest_o + id[0]]) == 58) || (t15492_p == 10)) || (t15492_p == 45)))) && (!StateLexer.isSpace(rest_a[rest_o + id[0]]))) {
				id[0]++;
			}
			if (id[0] > space) {
				if (!StateLexer.processId(rest_a, rest_o, rest_n, id)) {
					return this.skip(id[0]);
				}
				this.pop();
				this.push(16);
				return this.token(32, id[0], 0);
			}
		} else if (t15488_s == 16) {
			return this.noteTextRule(rest_a, rest_o, rest_n, matched);
		} else if (t15488_s == 17) {
			{
				int space = StateLexer.spaces(rest_a, rest_o, rest_n);
				if (StateLexer.startsWith(rest_a, rest_o + space, rest_n - space, "as")) {
					this.pop();
					this.push(18);
					return this.token(31, (space + 2) + StateLexer.spaces(rest_a, rest_o + (space + 2), rest_n - (space + 2)), 0);
				}
				if ((rest_n > 0) && (rest_a[rest_o] == 34)) {
					return this.skip(1);
				}
				return this.token(39, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 34), 0);
			}
		} else if (t15488_s == 18) {
			{
				Int32List length = Int32List(1);
				length[0] = StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10);
				if (!StateLexer.processId(rest_a, rest_o, rest_n, length)) {
					return this.skip(length[0]);
				}
				this.pop();
				return this.token(32, length[0], 0);
			}
		}
		matched[0] = false;
		return StateToken();
	}

	StateToken initialRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		if (StateLexer.keyword(rest_a, rest_o, rest_n, "click")) {
			return this.token(5, 5, 0);
		}
		if (StateLexer.keyword(rest_a, rest_o, rest_n, "href")) {
			return this.token(6, 4, 0);
		}
		int t15493_p = 0;
		if (((rest_n > 0) && (rest_a[rest_o] == 34)) && ((t15493_p = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o + 1, rest_n - 1, 34)) >= 0)) {
			return this.token(7, t15493_p + 2, 0);
		}
		if (StateLexer.keyword(rest_a, rest_o, rest_n, "default")) {
			return this.token(8, 7, 0);
		}
		Int32List direction = Int32List(1);
		int t15494_p;
		if ((t15494_p = this.directionRule(rest_a, rest_o, rest_n, direction)) > 0) {
			return this.token(9, t15494_p, direction[0]);
		}
		if ((rest_n > 0) && (rest_a[rest_o] == 10)) {
			int lines = CharSpan.indexOfAnyExceptCharSpanChar(rest_a, rest_o, rest_n, 10);
			return this.token(3, (lines < 0) ? rest_n : lines, 0);
		}
		int t15495_p;
		if ((t15495_p = StateLexer.spaces(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t15495_p);
		}
		int t15496_p;
		if ((t15496_p = StateLexer.comment(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t15496_p);
		}
		int t15497_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "scale") && ((t15497_p = StateLexer.spaces(rest_a, rest_o + 5, rest_n - 5)) > 0)) {
			this.push(4);
			return this.token(10, 5 + t15497_p, 0);
		}
		Int32List accessibility = Int32List(1);
		int t15498_p;
		if ((t15498_p = this.accessibilityRule(rest_a, rest_o, rest_n, accessibility)) > 0) {
			return (accessibility[0] == 0) ? this.skip(t15498_p) : this.token(accessibility[0], t15498_p, 0);
		}
		List<bool> isKeyword = List<bool>.filled(1, false);
		StateToken keyword = this.statementKeyword(rest_a, rest_o, rest_n, isKeyword);
		if (isKeyword[0]) {
			return keyword;
		}
		if ((rest_n > 0) && (rest_a[rest_o] == 123)) {
			this.pop();
			this.push(19);
			return this.token(34, 1, 0);
		}
		int t15499_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "note") && ((t15499_p = StateLexer.spaces(rest_a, rest_o + 4, rest_n - 4)) > 0)) {
			this.push(14);
			return this.token(36, 4 + t15499_p, 0);
		}
		int t15500_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "stateDiagram") && ((t15500_p = StateLexer.spaces(rest_a, rest_o + 12, rest_n - 12)) > 0)) {
			return this.token(4, 12 + t15500_p, 0);
		}
		int t15501_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "stateDiagram-v2") && ((t15501_p = StateLexer.spaces(rest_a, rest_o + 15, rest_n - 15)) > 0)) {
			return this.token(4, 15 + t15501_p, 0);
		}
		if (StateLexer.keyword(rest_a, rest_o, rest_n, "hide empty description")) {
			return this.token(40, 22, 0);
		}
		Int32List body = Int32List(1);
		int t15502_p;
		if ((t15502_p = this.stateBodyRule(rest_a, rest_o, rest_n, body)) >= 0) {
			return (body[0] == 0) ? this.skip(t15502_p) : this.tokenAt(body[0], t15502_p);
		}
		if (rest_n == 0) {
			return this.token(3, 0, 0);
		}
		int t15503_p;
		if (!(((((t15503_p = rest_a[rest_o]) == 10) || (t15503_p == 13)) || (t15503_p == 8232)) || (t15503_p == 8233))) {
			return this.token(46, 1, 0);
		}
		matched[0] = false;
		return StateToken();
	}

	StateToken structRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		int t15504_p;
		if ((t15504_p = StateLexer.sameLineSpaces(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t15504_p);
		}
		int t15505_p;
		if ((t15505_p = StateLexer.comment(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t15505_p);
		}
		List<bool> isKeyword = List<bool>.filled(1, false);
		StateToken keyword = this.statementKeyword(rest_a, rest_o, rest_n, isKeyword);
		if (isKeyword[0]) {
			return keyword;
		}
		Int32List direction = Int32List(1);
		int t15506_p;
		if ((t15506_p = this.directionRule(rest_a, rest_o, rest_n, direction)) > 0) {
			return this.token(9, t15506_p, direction[0]);
		}
		if ((rest_n > 0) && (rest_a[rest_o] == 125)) {
			this.pop();
			return this.token(35, 1, 0);
		}
		if ((rest_n > 0) && (rest_a[rest_o] == 10)) {
			return this.skip(1);
		}
		int t15507_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "note") && ((t15507_p = StateLexer.spaces(rest_a, rest_o + 4, rest_n - 4)) > 0)) {
			this.push(14);
			return this.token(36, 4 + t15507_p, 0);
		}
		Int32List body = Int32List(1);
		int t15508_p;
		if ((t15508_p = this.stateBodyRule(rest_a, rest_o, rest_n, body)) >= 0) {
			return (body[0] == 0) ? this.skip(t15508_p) : this.tokenAt(body[0], t15508_p);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("--"), 0, 2)) {
			return this.token(44, 2, 0);
		}
		matched[0] = false;
		return StateToken();
	}

	StateToken statementKeyword(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		int t15509_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "classDef") && ((t15509_p = StateLexer.spaces(rest_a, rest_o + 8, rest_n - 8)) > 0)) {
			this.push(8);
			return this.token(17, 8 + t15509_p, 0);
		}
		int t15510_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "class") && ((t15510_p = StateLexer.spaces(rest_a, rest_o + 5, rest_n - 5)) > 0)) {
			this.push(10);
			return this.token(21, 5 + t15510_p, 0);
		}
		int t15511_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "style") && ((t15511_p = StateLexer.spaces(rest_a, rest_o + 5, rest_n - 5)) > 0)) {
			this.push(12);
			return this.token(24, 5 + t15511_p, 0);
		}
		int t15512_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "state") && ((t15512_p = StateLexer.spaces(rest_a, rest_o + 5, rest_n - 5)) > 0)) {
			this.push(1);
			return this.skip(5 + t15512_p);
		}
		matched[0] = false;
		return StateToken();
	}

	int stateBodyRule(Uint16List rest_a, int rest_o, int rest_n, Int32List kind) {
		kind[0] = 41;
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[*]"), 0, 3)) {
			return 3;
		}
		Int32List id = Int32List(1);
		id[0] = 0;
		int t15513_p;
		while (((id[0] < rest_n) && (!(((((t15513_p = rest_a[rest_o + id[0]]) == 58) || (t15513_p == 10)) || (t15513_p == 45)) || (t15513_p == 123)))) && (!StateLexer.isSpace(rest_a[rest_o + id[0]]))) {
			id[0]++;
		}
		if (id[0] > 0) {
			kind[0] = StateLexer.processId(rest_a, rest_o, rest_n, id) ? 32 : 0;
			return id[0];
		}
		int t15514_p;
		if ((t15514_p = StateLexer.description(rest_a, rest_o, rest_n)) > 0) {
			kind[0] = 42;
			return t15514_p;
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("-->"), 0, 3)) {
			kind[0] = 43;
			return 3;
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(":::"), 0, 3)) {
			kind[0] = 45;
			return 3;
		}
		return -1;
	}

	static int description(Uint16List rest_a, int rest_o, int rest_n) {
		int at = StateLexer.spaces(rest_a, rest_o, rest_n);
		if ((at >= rest_n) || (rest_a[rest_o + at] != 58)) {
			return 0;
		}
		at++;
		int start = at;
		while (at < rest_n) {
			int t15515_p;
			if (!((((t15515_p = rest_a[rest_o + at]) == 58) || (t15515_p == 10)) || (t15515_p == 59))) {
				at++;
			} else {
				int t15516_p = 0;
				if (((rest_a[rest_o + at] == 58) && ((at + 1) < rest_n)) && (!((((t15516_p = rest_a[rest_o + (at + 1)]) == 58) || (t15516_p == 10)) || (t15516_p == 59)))) {
					at += 2;
				} else {
					break;
				}
			}
		}
		return (at > start) ? at : 0;
	}

	StateToken stateRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		int t15517_p;
		if ((t15517_p = StateLexer.sameLineSpaces(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t15517_p);
		}
		int t15518_p;
		if ((t15518_p = StateLexer.comment(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t15518_p);
		}
		int t15519_s = StateLexer.lineLength(rest_a, rest_o, rest_n);
		Uint16List line_a = rest_a;
		int line_o = rest_o;
		int line_n = t15519_s;
		StateToken? marker = ((CharSpan.indexOf(line_a, line_o, line_n, chars("<<"), 0, 2) < 0) && (CharSpan.indexOf(line_a, line_o, line_n, chars("[["), 0, 2) < 0)) ? null : (this.marker(rest_a, rest_o, rest_n, "<<fork>>", 27) ?? (this.marker(rest_a, rest_o, rest_n, "<<join>>", 28) ?? (this.marker(rest_a, rest_o, rest_n, "<<choice>>", 29) ?? (this.marker(rest_a, rest_o, rest_n, "[[fork]]", 27) ?? (this.marker(rest_a, rest_o, rest_n, "[[join]]", 28) ?? this.marker(rest_a, rest_o, rest_n, "[[choice]]", 29))))));
		if (marker != null) {
			return marker!;
		}
		if ((rest_n > 0) && (rest_a[rest_o] == 34)) {
			this.push(2);
			return this.skip(1);
		}
		int asSpace = StateLexer.spaces(rest_a, rest_o, rest_n);
		int t15520_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o + asSpace, rest_n - asSpace, "as") && ((t15520_p = StateLexer.spaces(rest_a, rest_o + (asSpace + 2), rest_n - (asSpace + 2))) > 0)) {
			this.push(3);
			return this.token(31, (asSpace + 2) + t15520_p, 0);
		}
		if (StateLexer.multiWord(rest_a, rest_o, rest_n)) {
			return this.token(2, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10), 0);
		}
		int composite = 0;
		int t15521_p;
		while (((composite < rest_n) && (!(((t15521_p = rest_a[rest_o + composite]) == 10) || (t15521_p == 123)))) && (!StateLexer.isSpace(rest_a[rest_o + composite]))) {
			composite++;
		}
		if (composite > 0) {
			return this.token(33, composite, 0);
		}
		if ((rest_n > 0) && (rest_a[rest_o] == 10)) {
			this.pop();
			return this.skip(1);
		}
		if ((rest_n > 0) && (rest_a[rest_o] == 123)) {
			this.pop();
			this.push(19);
			return this.token(34, 1, 0);
		}
		matched[0] = false;
		return StateToken();
	}

	StateToken? marker(Uint16List rest_a, int rest_o, int rest_n, String marker, int kind) {
		int line = StateLexer.lineLength(rest_a, rest_o, rest_n);
		int at = CharSpan.lastIndexOfIgnoreCase(rest_a, rest_o, line, chars(marker), 0, marker.length);
		if (at < 0) {
			return null;
		}
		this.pop();
		Uint16List text_a = rest_a;
		int text_o = rest_o;
		int text_n = at;
		int t15525_p = StateLexer.trimStart(text_a, text_o, text_n);
		Uint16List t15522_a = text_a;
		int t15523_o = t15525_p ~/ 67108864;
		int t15524_n = t15525_p % 67108864;
		int start = text_n - t15524_n;
		int t15529_p = StateLexer.trimEnd(text_a, text_o, text_n);
		Uint16List t15526_a = text_a;
		int t15527_o = t15529_p ~/ 67108864;
		int t15528_n = t15529_p % 67108864;
		StateToken token = StateToken.ofStateTokenKindIntIntByte(kind, this._at + start, t15528_n - start, 0);
		this._at += at + marker.length;
		return token;
	}

	static bool multiWord(Uint16List rest_a, int rest_o, int rest_n) {
		int at = StateLexer.word(rest_a, rest_o, rest_n);
		if (at == 0) {
			return false;
		}
		int space = StateLexer.spaces(rest_a, rest_o + at, rest_n - at);
		if (space == 0) {
			return false;
		}
		at += space;
		int second = StateLexer.word(rest_a, rest_o + at, rest_n - at);
		if (second == 0) {
			return false;
		}
		at += second;
		Uint16List tail_a = rest_a;
		int tail_o = rest_o + at;
		int tail_n = rest_n - at;
		int t15530_s = StateLexer.lineLength(tail_a, tail_o, tail_n);
		return CharSpan.containsCharSpanChar(tail_a, tail_o, t15530_s, 123);
	}

	StateToken noteTextRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		int colon = StateLexer.spaces(rest_a, rest_o, rest_n);
		if ((colon < rest_n) && (rest_a[rest_o + colon] == 58)) {
			int end = colon + 1;
			int t15531_p;
			while ((end < rest_n) && (!((((t15531_p = rest_a[rest_o + end]) == 58) || (t15531_p == 10)) || (t15531_p == 59)))) {
				end++;
			}
			if (end > (colon + 1)) {
				this.pop();
				int t15532_s = math.min(2, end);
				Uint16List text_a = rest_a;
				int text_o = rest_o + t15532_s;
				int text_n = end - t15532_s;
				int t15536_p = StateLexer.trimStart(text_a, text_o, text_n);
				Uint16List t15533_a = text_a;
				int t15534_o = t15536_p ~/ 67108864;
				int t15535_n = t15536_p % 67108864;
				int start = math.min(2, end) + (text_n - t15535_n);
				int t15540_p = StateLexer.trimEnd(text_a, text_o, text_n);
				Uint16List t15537_a = text_a;
				int t15538_o = t15540_p ~/ 67108864;
				int t15539_n = t15540_p % 67108864;
				StateToken token = StateToken.ofStateTokenKindIntIntByte(39, this._at + start, math.max(0, (math.min(2, end) + t15539_n) - start), 0);
				this._at += end;
				return token;
			}
		}
		int t15541_p;
		for (int at = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 10); at >= 0; at = ((t15541_p = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o + (at + 1), rest_n - (at + 1), 10)) >= 0) ? ((at + 1) + t15541_p) : (-1)) {
			int keyword = (at + 1) + StateLexer.spaces(rest_a, rest_o + (at + 1), rest_n - (at + 1));
			if (StateLexer.keyword(rest_a, rest_o + keyword, rest_n - keyword, "end note")) {
				this.pop();
				Uint16List text_a = rest_a;
				int text_o = rest_o;
				int text_n = keyword;
				int t15545_p = StateLexer.trimStart(text_a, text_o, text_n);
				Uint16List t15542_a = text_a;
				int t15543_o = t15545_p ~/ 67108864;
				int t15544_n = t15545_p % 67108864;
				int start = text_n - t15544_n;
				int t15549_p = StateLexer.trimEnd(text_a, text_o, text_n);
				Uint16List t15546_a = text_a;
				int t15547_o = t15549_p ~/ 67108864;
				int t15548_n = t15549_p % 67108864;
				StateToken token = StateToken.ofStateTokenKindIntIntByte(39, this._at + start, math.max(0, t15548_n - start), 0);
				this._at += keyword + 8;
				return token;
			}
		}
		matched[0] = false;
		return StateToken();
	}

	int directionRule(Uint16List rest_a, int rest_o, int rest_n, Int32List direction) {
		direction[0] = 0;
		if (this._at < this._noDirectionBefore) {
			return 0;
		}
		int t15550_s = StateLexer.lineLength(rest_a, rest_o, rest_n);
		Uint16List line_a = rest_a;
		int line_o = rest_o;
		int line_n = t15550_s;
		if (CharSpan.indexOfIgnoreCase(line_a, line_o, line_n, chars("direction"), 0, 9) < 0) {
			this._noDirectionBefore = this._at + line_n;
			return 0;
		}
		List<String?> names_a = <String?>["TB", "BT", "RL", "LR"];
		int names_o = 0;
		int names_n = 4;
		for (direction[0] = 0; direction[0] < names_n; direction[0] = (direction[0] + 1) & 0xFF) {
			for (int at = CharSpan.lastIndexOfIgnoreCase(line_a, line_o, line_n, chars("direction"), 0, 9); at >= 0; at = CharSpan.lastIndexOfIgnoreCase(line_a, line_o, at, chars("direction"), 0, 9)) {
				int after = at + 9;
				int space = StateLexer.spaces(rest_a, rest_o + after, rest_n - after);
				if ((space > 0) && StateLexer.startsWith(rest_a, rest_o + (after + space), rest_n - (after + space), names_a[names_o + direction[0]]!)) {
					int end = (after + space) + 2;
					return end + StateLexer.notAnyCharSpanChar(rest_a, rest_o + end, rest_n - end, 10);
				}
			}
		}
		return 0;
	}

	int accessibilityRule(Uint16List rest_a, int rest_o, int rest_n, Int32List kind) {
		kind[0] = 0;
		bool isTitle = StateLexer.startsWith(rest_a, rest_o, rest_n, "accTitle");
		if ((!isTitle) && (!StateLexer.startsWith(rest_a, rest_o, rest_n, "accDescr"))) {
			return 0;
		}
		int at = 8 + StateLexer.spaces(rest_a, rest_o + 8, rest_n - 8);
		if (at >= rest_n) {
			return 0;
		}
		if (rest_a[rest_o + at] == 58) {
			at++;
			at += StateLexer.spaces(rest_a, rest_o + at, rest_n - at);
			kind[0] = isTitle ? 12 : 14;
			this.push(isTitle ? 5 : 6);
			return at;
		}
		if ((!isTitle) && (rest_a[rest_o + at] == 123)) {
			at++;
			at += StateLexer.spaces(rest_a, rest_o + at, rest_n - at);
			this.push(7);
			return at;
		}
		return 0;
	}

	static int classIds(Uint16List rest_a, int rest_o, int rest_n) {
		int at = StateLexer.word(rest_a, rest_o, rest_n);
		if (at == 0) {
			return 0;
		}
		while ((at < rest_n) && (rest_a[rest_o + at] == 44)) {
			int next = (at + 1) + StateLexer.spaces(rest_a, rest_o + (at + 1), rest_n - (at + 1));
			int word = StateLexer.word(rest_a, rest_o + next, rest_n - next);
			if (word == 0) {
				break;
			}
			at = next + word;
		}
		return at;
	}

	static bool processId(Uint16List rest_a, int rest_o, int rest_n, Int32List length) {
		int comment = CharSpan.indexOf(rest_a, rest_o, length[0], chars("%%"), 0, 2);
		if (comment == 0) {
			return false;
		}
		if (comment > 0) {
			length[0] = comment;
		}
		return true;
	}

	static int comment(Uint16List rest_a, int rest_o, int rest_n) {
		if ((rest_n > 0) && (rest_a[rest_o] == 35)) {
			return StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("%%"), 0, 2) && (!((rest_n > 2) && (rest_a[rest_o + 2] == 123)))) {
			return StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10);
		}
		return 0;
	}

	StateToken token(int kind, int length, int direction) {
		StateToken token = StateToken.ofStateTokenKindIntIntByte(kind, this._at, length, direction);
		this._at += length;
		return token;
	}

	StateToken tokenAt(int kind, int length) {
		if (kind == 42) {
			Uint16List text_a = this.text_a;
			int text_o = this._text_o + this._at;
			int text_n = length;
			int t15554_p = StateLexer.trimStart(text_a, text_o, text_n);
			Uint16List t15551_a = text_a;
			int t15552_o = t15554_p ~/ 67108864;
			int t15553_n = t15554_p % 67108864;
			int start = text_n - t15553_n;
			int t15558_p = StateLexer.trimEnd(text_a, text_o, text_n);
			Uint16List t15555_a = text_a;
			int t15556_o = t15558_p ~/ 67108864;
			int t15557_n = t15558_p % 67108864;
			StateToken token = StateToken.ofStateTokenKindIntIntByte(kind, this._at + start, t15557_n - start, 0);
			this._at += length;
			return token;
		}
		return this.token(kind, length, 0);
	}

	StateToken skip(int length) {
		this._at += length;
		return StateToken();
	}

	static bool keyword(Uint16List rest_a, int rest_o, int rest_n, String keyword) {
		return StateLexer.startsWith(rest_a, rest_o, rest_n, keyword) && ((rest_n == keyword.length) || (!StateLexer.isWordChar(rest_a[rest_o + keyword.length])));
	}

	static bool startsWith(Uint16List rest_a, int rest_o, int rest_n, String text) {
		return ((rest_n >= text.length) && ((rest_a[rest_o] >= 128) || ((rest_a[rest_o] | 32) == (text.codeUnitAt(0) | 32)))) && CharSpan.startsWithIgnoreCase(rest_a, rest_o, rest_n, chars(text), 0, text.length);
	}

	static int notAnyCharSpanChar(Uint16List rest_a, int rest_o, int rest_n, int stop) {
		int at = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, stop);
		return (at < 0) ? rest_n : at;
	}

	static int notAnyCharSpanCharChar(Uint16List rest_a, int rest_o, int rest_n, int stop, int other) {
		int at = CharSpan.indexOfAnyCharSpanCharChar(rest_a, rest_o, rest_n, stop, other);
		return (at < 0) ? rest_n : at;
	}

	static int lineLength(Uint16List rest_a, int rest_o, int rest_n) {
		int at = SearchValues.indexOfAny(rest_a, rest_o, rest_n, StateLexer.LineEnds);
		return (at < 0) ? rest_n : at;
	}

	static int spaces(Uint16List rest_a, int rest_o, int rest_n) {
		int at = 0;
		while ((at < rest_n) && StateLexer.isSpace(rest_a[rest_o + at])) {
			at++;
		}
		return at;
	}

	static int sameLineSpaces(Uint16List rest_a, int rest_o, int rest_n) {
		int at = 0;
		while (((at < rest_n) && (rest_a[rest_o + at] != 10)) && StateLexer.isSpace(rest_a[rest_o + at])) {
			at++;
		}
		return at;
	}

	static int word(Uint16List rest_a, int rest_o, int rest_n) {
		int at = 0;
		while ((at < rest_n) && StateLexer.isWordChar(rest_a[rest_o + at])) {
			at++;
		}
		return at;
	}

	static int digits(Uint16List rest_a, int rest_o, int rest_n) {
		int at = 0;
		while ((at < rest_n) && CharIsAscii.isAsciiDigit(rest_a[rest_o + at])) {
			at++;
		}
		return at;
	}

	static bool isSpace(int c) {
		return PreambleParser.isSpace(c);
	}

	static bool isWordChar(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}

	static int trim(Uint16List text_a, int text_o, int text_n) {
		int t15562_p = StateLexer.trimStart(text_a, text_o, text_n);
		Uint16List t15559_a = text_a;
		int t15560_o = t15562_p ~/ 67108864;
		int t15561_n = t15562_p % 67108864;
		return StateLexer.trimEnd(t15559_a, t15560_o, t15561_n);
	}

	static int trimStart(Uint16List text_a, int text_o, int text_n) {
		int at = 0;
		while ((at < text_n) && StateLexer.isSpace(text_a[text_o + at])) {
			at++;
		}
		return (text_o + at) * 67108864 + (text_n - at);
	}

	static int trimEnd(Uint16List text_a, int text_o, int text_n) {
		int end = text_n;
		while ((end > 0) && StateLexer.isSpace(text_a[text_o + (end - 1)])) {
			end--;
		}
		return text_o * 67108864 + end;
	}
}
