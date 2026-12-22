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
		int t15314_o = text_o;
		int t15315_n = text_n;
		this.text_a = text_a;
		this._text_o = t15314_o;
		this._text_n = t15315_n;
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
				int t15317_p;
				if ((((t15317_p = token.kind) == 0) || (t15317_p == 1)) || (t15317_p == 2)) {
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
		int t15319_s = this.condition;
		if (t15319_s == 0) {
			return this.initialRule(rest_a, rest_o, rest_n, matched);
		} else if (t15319_s == 19) {
			return this.structRule(rest_a, rest_o, rest_n, matched);
		} else if (t15319_s == 1) {
			return this.stateRule(rest_a, rest_o, rest_n, matched);
		} else if (t15319_s == 2) {
			if ((rest_n > 0) && (rest_a[rest_o] == 34)) {
				this.pop();
				return this.skip(1);
			}
			return this.token(30, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 34), 0);
		} else if (t15319_s == 3) {
			{
				Int32List length = Int32List(1);
				length[0] = StateLexer.notAnyCharSpanCharChar(rest_a, rest_o, rest_n, 10, 123);
				if (!StateLexer.processId(rest_a, rest_o, rest_n, length)) {
					return this.skip(length[0]);
				}
				this.pop();
				return this.token(32, length[0], 0);
			}
		} else if (t15319_s == 4) {
			int digits = StateLexer.digits(rest_a, rest_o, rest_n);
			if (digits > 0) {
				return this.token(11, digits, 0);
			}
			int space = StateLexer.spaces(rest_a, rest_o, rest_n);
			if ((space > 0) && StateLexer.keyword(rest_a, rest_o + space, rest_n - space, "width")) {
				this.pop();
				return this.skip(space + 5);
			}
		} else if (t15319_s == 5) {
			this.pop();
			return this.token(13, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10), 0);
		} else if (t15319_s == 6) {
			this.pop();
			return this.token(15, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10), 0);
		} else if (t15319_s == 7) {
			if ((rest_n > 0) && (rest_a[rest_o] == 125)) {
				this.pop();
				return this.skip(1);
			}
			return this.token(16, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 125), 0);
		} else if (t15319_s == 8) {
			int t15320_p = 0;
			if (StateLexer.startsWith(rest_a, rest_o, rest_n, "default") && ((t15320_p = StateLexer.spaces(rest_a, rest_o + 7, rest_n - 7)) > 0)) {
				this.pop();
				this.push(9);
				return this.token(18, 7 + t15320_p, 0);
			}
			int word = StateLexer.word(rest_a, rest_o, rest_n);
			int t15321_p = 0;
			if ((word > 0) && ((t15321_p = StateLexer.spaces(rest_a, rest_o + word, rest_n - word)) > 0)) {
				this.pop();
				this.push(9);
				return this.token(19, word + t15321_p, 0);
			}
		} else if (t15319_s == 9) {
			this.pop();
			return this.token(20, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10), 0);
		} else if (t15319_s == 10) {
			int length = StateLexer.classIds(rest_a, rest_o, rest_n);
			if (length > 0) {
				this.pop();
				this.push(11);
				return this.token(22, length, 0);
			}
		} else if (t15319_s == 11) {
			this.pop();
			return this.token(23, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10), 0);
		} else if (t15319_s == 12) {
			int ids = 0;
			while ((ids < rest_n) && (StateLexer.isWordChar(rest_a[rest_o + ids]) || (rest_a[rest_o + ids] == 44))) {
				ids++;
			}
			int t15322_p = 0;
			if ((ids > 0) && ((t15322_p = StateLexer.spaces(rest_a, rest_o + ids, rest_n - ids)) > 0)) {
				this.pop();
				this.push(13);
				return this.token(25, ids + t15322_p, 0);
			}
		} else if (t15319_s == 13) {
			this.pop();
			return this.token(26, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10), 0);
		} else if (t15319_s == 14) {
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
		} else if (t15319_s == 15) {
			int space = StateLexer.spaces(rest_a, rest_o, rest_n);
			Int32List id = Int32List(1);
			id[0] = space;
			int t15323_p;
			while (((id[0] < rest_n) && (!((((t15323_p = rest_a[rest_o + id[0]]) == 58) || (t15323_p == 10)) || (t15323_p == 45)))) && (!StateLexer.isSpace(rest_a[rest_o + id[0]]))) {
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
		} else if (t15319_s == 16) {
			return this.noteTextRule(rest_a, rest_o, rest_n, matched);
		} else if (t15319_s == 17) {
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
		} else if (t15319_s == 18) {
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
		int t15324_p = 0;
		if (((rest_n > 0) && (rest_a[rest_o] == 34)) && ((t15324_p = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o + 1, rest_n - 1, 34)) >= 0)) {
			return this.token(7, t15324_p + 2, 0);
		}
		if (StateLexer.keyword(rest_a, rest_o, rest_n, "default")) {
			return this.token(8, 7, 0);
		}
		Int32List direction = Int32List(1);
		int t15325_p;
		if ((t15325_p = this.directionRule(rest_a, rest_o, rest_n, direction)) > 0) {
			return this.token(9, t15325_p, direction[0]);
		}
		if ((rest_n > 0) && (rest_a[rest_o] == 10)) {
			int lines = CharSpan.indexOfAnyExceptCharSpanChar(rest_a, rest_o, rest_n, 10);
			return this.token(3, (lines < 0) ? rest_n : lines, 0);
		}
		int t15326_p;
		if ((t15326_p = StateLexer.spaces(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t15326_p);
		}
		int t15327_p;
		if ((t15327_p = StateLexer.comment(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t15327_p);
		}
		int t15328_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "scale") && ((t15328_p = StateLexer.spaces(rest_a, rest_o + 5, rest_n - 5)) > 0)) {
			this.push(4);
			return this.token(10, 5 + t15328_p, 0);
		}
		Int32List accessibility = Int32List(1);
		int t15329_p;
		if ((t15329_p = this.accessibilityRule(rest_a, rest_o, rest_n, accessibility)) > 0) {
			return (accessibility[0] == 0) ? this.skip(t15329_p) : this.token(accessibility[0], t15329_p, 0);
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
		int t15330_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "note") && ((t15330_p = StateLexer.spaces(rest_a, rest_o + 4, rest_n - 4)) > 0)) {
			this.push(14);
			return this.token(36, 4 + t15330_p, 0);
		}
		int t15331_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "stateDiagram") && ((t15331_p = StateLexer.spaces(rest_a, rest_o + 12, rest_n - 12)) > 0)) {
			return this.token(4, 12 + t15331_p, 0);
		}
		int t15332_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "stateDiagram-v2") && ((t15332_p = StateLexer.spaces(rest_a, rest_o + 15, rest_n - 15)) > 0)) {
			return this.token(4, 15 + t15332_p, 0);
		}
		if (StateLexer.keyword(rest_a, rest_o, rest_n, "hide empty description")) {
			return this.token(40, 22, 0);
		}
		Int32List body = Int32List(1);
		int t15333_p;
		if ((t15333_p = this.stateBodyRule(rest_a, rest_o, rest_n, body)) >= 0) {
			return (body[0] == 0) ? this.skip(t15333_p) : this.tokenAt(body[0], t15333_p);
		}
		if (rest_n == 0) {
			return this.token(3, 0, 0);
		}
		int t15334_p;
		if (!(((((t15334_p = rest_a[rest_o]) == 10) || (t15334_p == 13)) || (t15334_p == 8232)) || (t15334_p == 8233))) {
			return this.token(46, 1, 0);
		}
		matched[0] = false;
		return StateToken();
	}

	StateToken structRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		int t15335_p;
		if ((t15335_p = StateLexer.sameLineSpaces(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t15335_p);
		}
		int t15336_p;
		if ((t15336_p = StateLexer.comment(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t15336_p);
		}
		List<bool> isKeyword = List<bool>.filled(1, false);
		StateToken keyword = this.statementKeyword(rest_a, rest_o, rest_n, isKeyword);
		if (isKeyword[0]) {
			return keyword;
		}
		Int32List direction = Int32List(1);
		int t15337_p;
		if ((t15337_p = this.directionRule(rest_a, rest_o, rest_n, direction)) > 0) {
			return this.token(9, t15337_p, direction[0]);
		}
		if ((rest_n > 0) && (rest_a[rest_o] == 125)) {
			this.pop();
			return this.token(35, 1, 0);
		}
		if ((rest_n > 0) && (rest_a[rest_o] == 10)) {
			return this.skip(1);
		}
		int t15338_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "note") && ((t15338_p = StateLexer.spaces(rest_a, rest_o + 4, rest_n - 4)) > 0)) {
			this.push(14);
			return this.token(36, 4 + t15338_p, 0);
		}
		Int32List body = Int32List(1);
		int t15339_p;
		if ((t15339_p = this.stateBodyRule(rest_a, rest_o, rest_n, body)) >= 0) {
			return (body[0] == 0) ? this.skip(t15339_p) : this.tokenAt(body[0], t15339_p);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("--"), 0, 2)) {
			return this.token(44, 2, 0);
		}
		matched[0] = false;
		return StateToken();
	}

	StateToken statementKeyword(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		int t15340_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "classDef") && ((t15340_p = StateLexer.spaces(rest_a, rest_o + 8, rest_n - 8)) > 0)) {
			this.push(8);
			return this.token(17, 8 + t15340_p, 0);
		}
		int t15341_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "class") && ((t15341_p = StateLexer.spaces(rest_a, rest_o + 5, rest_n - 5)) > 0)) {
			this.push(10);
			return this.token(21, 5 + t15341_p, 0);
		}
		int t15342_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "style") && ((t15342_p = StateLexer.spaces(rest_a, rest_o + 5, rest_n - 5)) > 0)) {
			this.push(12);
			return this.token(24, 5 + t15342_p, 0);
		}
		int t15343_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o, rest_n, "state") && ((t15343_p = StateLexer.spaces(rest_a, rest_o + 5, rest_n - 5)) > 0)) {
			this.push(1);
			return this.skip(5 + t15343_p);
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
		int t15344_p;
		while (((id[0] < rest_n) && (!(((((t15344_p = rest_a[rest_o + id[0]]) == 58) || (t15344_p == 10)) || (t15344_p == 45)) || (t15344_p == 123)))) && (!StateLexer.isSpace(rest_a[rest_o + id[0]]))) {
			id[0]++;
		}
		if (id[0] > 0) {
			kind[0] = StateLexer.processId(rest_a, rest_o, rest_n, id) ? 32 : 0;
			return id[0];
		}
		int t15345_p;
		if ((t15345_p = StateLexer.description(rest_a, rest_o, rest_n)) > 0) {
			kind[0] = 42;
			return t15345_p;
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
			int t15346_p;
			if (!((((t15346_p = rest_a[rest_o + at]) == 58) || (t15346_p == 10)) || (t15346_p == 59))) {
				at++;
			} else {
				int t15347_p = 0;
				if (((rest_a[rest_o + at] == 58) && ((at + 1) < rest_n)) && (!((((t15347_p = rest_a[rest_o + (at + 1)]) == 58) || (t15347_p == 10)) || (t15347_p == 59)))) {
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
		int t15348_p;
		if ((t15348_p = StateLexer.sameLineSpaces(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t15348_p);
		}
		int t15349_p;
		if ((t15349_p = StateLexer.comment(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t15349_p);
		}
		int t15350_s = StateLexer.lineLength(rest_a, rest_o, rest_n);
		Uint16List line_a = rest_a;
		int line_o = rest_o;
		int line_n = t15350_s;
		StateToken? marker = ((CharSpan.indexOf(line_a, line_o, line_n, chars("<<"), 0, 2) < 0) && (CharSpan.indexOf(line_a, line_o, line_n, chars("[["), 0, 2) < 0)) ? null : (this.marker(rest_a, rest_o, rest_n, "<<fork>>", 27) ?? (this.marker(rest_a, rest_o, rest_n, "<<join>>", 28) ?? (this.marker(rest_a, rest_o, rest_n, "<<choice>>", 29) ?? (this.marker(rest_a, rest_o, rest_n, "[[fork]]", 27) ?? (this.marker(rest_a, rest_o, rest_n, "[[join]]", 28) ?? this.marker(rest_a, rest_o, rest_n, "[[choice]]", 29))))));
		if (marker != null) {
			return marker!;
		}
		if ((rest_n > 0) && (rest_a[rest_o] == 34)) {
			this.push(2);
			return this.skip(1);
		}
		int asSpace = StateLexer.spaces(rest_a, rest_o, rest_n);
		int t15351_p = 0;
		if (StateLexer.startsWith(rest_a, rest_o + asSpace, rest_n - asSpace, "as") && ((t15351_p = StateLexer.spaces(rest_a, rest_o + (asSpace + 2), rest_n - (asSpace + 2))) > 0)) {
			this.push(3);
			return this.token(31, (asSpace + 2) + t15351_p, 0);
		}
		if (StateLexer.multiWord(rest_a, rest_o, rest_n)) {
			return this.token(2, StateLexer.notAnyCharSpanChar(rest_a, rest_o, rest_n, 10), 0);
		}
		int composite = 0;
		int t15352_p;
		while (((composite < rest_n) && (!(((t15352_p = rest_a[rest_o + composite]) == 10) || (t15352_p == 123)))) && (!StateLexer.isSpace(rest_a[rest_o + composite]))) {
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
		int t15356_p = StateLexer.trimStart(text_a, text_o, text_n);
		Uint16List t15353_a = text_a;
		int t15354_o = t15356_p ~/ 67108864;
		int t15355_n = t15356_p % 67108864;
		int start = text_n - t15355_n;
		int t15360_p = StateLexer.trimEnd(text_a, text_o, text_n);
		Uint16List t15357_a = text_a;
		int t15358_o = t15360_p ~/ 67108864;
		int t15359_n = t15360_p % 67108864;
		StateToken token = StateToken.ofStateTokenKindIntIntByte(kind, this._at + start, t15359_n - start, 0);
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
		int t15361_s = StateLexer.lineLength(tail_a, tail_o, tail_n);
		return CharSpan.containsCharSpanChar(tail_a, tail_o, t15361_s, 123);
	}

	StateToken noteTextRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		int colon = StateLexer.spaces(rest_a, rest_o, rest_n);
		if ((colon < rest_n) && (rest_a[rest_o + colon] == 58)) {
			int end = colon + 1;
			int t15362_p;
			while ((end < rest_n) && (!((((t15362_p = rest_a[rest_o + end]) == 58) || (t15362_p == 10)) || (t15362_p == 59)))) {
				end++;
			}
			if (end > (colon + 1)) {
				this.pop();
				int t15363_s = math.min(2, end);
				Uint16List text_a = rest_a;
				int text_o = rest_o + t15363_s;
				int text_n = end - t15363_s;
				int t15367_p = StateLexer.trimStart(text_a, text_o, text_n);
				Uint16List t15364_a = text_a;
				int t15365_o = t15367_p ~/ 67108864;
				int t15366_n = t15367_p % 67108864;
				int start = math.min(2, end) + (text_n - t15366_n);
				int t15371_p = StateLexer.trimEnd(text_a, text_o, text_n);
				Uint16List t15368_a = text_a;
				int t15369_o = t15371_p ~/ 67108864;
				int t15370_n = t15371_p % 67108864;
				StateToken token = StateToken.ofStateTokenKindIntIntByte(39, this._at + start, math.max(0, (math.min(2, end) + t15370_n) - start), 0);
				this._at += end;
				return token;
			}
		}
		int t15372_p;
		for (int at = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 10); at >= 0; at = ((t15372_p = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o + (at + 1), rest_n - (at + 1), 10)) >= 0) ? ((at + 1) + t15372_p) : (-1)) {
			int keyword = (at + 1) + StateLexer.spaces(rest_a, rest_o + (at + 1), rest_n - (at + 1));
			if (StateLexer.keyword(rest_a, rest_o + keyword, rest_n - keyword, "end note")) {
				this.pop();
				Uint16List text_a = rest_a;
				int text_o = rest_o;
				int text_n = keyword;
				int t15376_p = StateLexer.trimStart(text_a, text_o, text_n);
				Uint16List t15373_a = text_a;
				int t15374_o = t15376_p ~/ 67108864;
				int t15375_n = t15376_p % 67108864;
				int start = text_n - t15375_n;
				int t15380_p = StateLexer.trimEnd(text_a, text_o, text_n);
				Uint16List t15377_a = text_a;
				int t15378_o = t15380_p ~/ 67108864;
				int t15379_n = t15380_p % 67108864;
				StateToken token = StateToken.ofStateTokenKindIntIntByte(39, this._at + start, math.max(0, t15379_n - start), 0);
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
		int t15381_s = StateLexer.lineLength(rest_a, rest_o, rest_n);
		Uint16List line_a = rest_a;
		int line_o = rest_o;
		int line_n = t15381_s;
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
			int t15385_p = StateLexer.trimStart(text_a, text_o, text_n);
			Uint16List t15382_a = text_a;
			int t15383_o = t15385_p ~/ 67108864;
			int t15384_n = t15385_p % 67108864;
			int start = text_n - t15384_n;
			int t15389_p = StateLexer.trimEnd(text_a, text_o, text_n);
			Uint16List t15386_a = text_a;
			int t15387_o = t15389_p ~/ 67108864;
			int t15388_n = t15389_p % 67108864;
			StateToken token = StateToken.ofStateTokenKindIntIntByte(kind, this._at + start, t15388_n - start, 0);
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
		int t15393_p = StateLexer.trimStart(text_a, text_o, text_n);
		Uint16List t15390_a = text_a;
		int t15391_o = t15393_p ~/ 67108864;
		int t15392_n = t15393_p % 67108864;
		return StateLexer.trimEnd(t15390_a, t15391_o, t15392_n);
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
