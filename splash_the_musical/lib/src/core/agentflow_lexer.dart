// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AgentflowLexer {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	PooledList<int> _states = PooledList<int>();
	int _position = 0;
	bool _firstGraph = false;
	bool _done = false;
	int _directionLineEnd = 0;
	int _lastDirection = 0;
	static final Uint16List NodeStringChars = chars("!\"#\$%&'*+.`?\\_/");
	static final Uint16List TextStops = chars("[](){}|\"");
	static final Uint16List TrapTextStops = chars("\\[](){}/");
	static final Uint16List LineTerminators = chars("\n\r\u2028\u2029");

	AgentflowLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t6112_o = text_o;
		int t6113_n = text_n;
		this.text_a = text_a;
		this._text_o = t6112_o;
		this._text_n = t6113_n;
		this._states = PooledList<int>.ofInt(8);
		this._states.add(0);
		this._firstGraph = true;
		this._directionLineEnd = -1;
	}

	AgentflowLexer();

	AgentflowLexer._copy(AgentflowLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._states = other._states.copy();
		this._position = other._position;
		this._firstGraph = other._firstGraph;
		this._done = other._done;
		this._directionLineEnd = other._directionLineEnd;
		this._lastDirection = other._lastDirection;
	}

	AgentflowLexer copy() {
		return AgentflowLexer._copy(this);
	}

	static int lex(Uint16List text_a, int text_o, int text_n, PooledList<AgentflowToken> tokens) {
		AgentflowLexer lexer = AgentflowLexer.ofCharSpan(text_a, text_o, text_n);
		try {
			while (true) {
				List<AgentflowToken?> token = List<AgentflowToken?>.filled(1, null);
				if (!lexer.next(token)) {
					return lexer._position;
				}
				tokens.add(token[0]!);
				if (token[0]!.kind == 0) {
					return -1;
				}
			}
		} finally {
			lexer._states.dispose();
		}
	}

	int get current {
		return this._states.getItem(this._states.count - 1);
	}

	int get rest {
		return (this._text_o + this._position) * 67108864 + (this._text_n - this._position);
	}

	bool next(List<AgentflowToken?> token) {
		while (true) {
			if (this._done) {
				token[0] = AgentflowToken.ofAgentflowTokenKindIntInt(0, this._text_n, 0);
				return true;
			}
			if (this._position >= this._text_n) {
				this._done = true;
			}
			int start = this._position;
			int t6115_s;
			bool matched = ((t6115_s = this.current) == 0) ? this.matchInitial(token) : ((t6115_s == 1) ? this.matchString(token) : ((t6115_s == 2) ? this.matchMdString(token) : ((t6115_s == 3) ? this.matchLineValue(4, token) : ((t6115_s == 4) ? this.matchLineValue(6, token) : ((t6115_s == 5) ? this.matchAccDescrMultiline(token) : ((t6115_s == 6) ? this.matchDir(token) : ((t6115_s == 7) ? this.matchText(token) : ((t6115_s == 8) ? this.matchEllipseText(token) : ((t6115_s == 9) ? this.matchTrapText(token) : ((t6115_s == 10) ? this.matchEdgeText(token) : ((t6115_s == 11) ? this.matchClick(token) : ((t6115_s == 12) ? this.matchCallbackName(token) : ((t6115_s == 13) ? this.matchCallbackArgs(token) : ((t6115_s == 14) ? this.matchShapeData(token) : this.matchShapeDataString(token)))))))))))))));
			if (!matched) {
				if (start >= this._text_n) {
					token[0] = AgentflowToken.ofAgentflowTokenKindIntInt(0, this._text_n, 0);
					return true;
				}
				token[0] = AgentflowToken();
				return false;
			}
			if (token[0]!.kind != 0) {
				return true;
			}
		}
	}

	bool noToken(List<AgentflowToken?> token) {
		token[0] = AgentflowToken.ofAgentflowTokenKindIntInt(0, this._position, 0);
		return true;
	}

	bool emit(int kind, int length, List<AgentflowToken?> token) {
		token[0] = AgentflowToken.ofAgentflowTokenKindIntInt(kind, this._position, length);
		this._position += length;
		return true;
	}

	void push(int state) {
		this._states.add(state);
	}

	void pop() {
		if (this._states.count > 1) {
			this._states.truncate(this._states.count - 1);
		}
	}

	bool matchInitial(List<AgentflowToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			return this.emit(2, 0, token);
		}
		Int32List length = Int32List(1);
		if ((length[0] = AgentflowLexer.accStatement(rest_a, rest_o, rest_n, "accTitle", 58)) > 0) {
			this.push(3);
			return this.emit(3, length[0], token);
		}
		if ((length[0] = AgentflowLexer.accStatement(rest_a, rest_o, rest_n, "accDescr", 58)) > 0) {
			this.push(4);
			return this.emit(5, length[0], token);
		}
		if ((length[0] = AgentflowLexer.accStatement(rest_a, rest_o, rest_n, "accDescr", 123)) > 0) {
			this._position += length[0];
			this.push(5);
			return this.noToken(token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("@{"), 0, 2)) {
			this.push(14);
			return this.emit(8, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("call"), 0, 4) && ((length[0] = AgentflowLexer.spaceRun(rest_a, rest_o, rest_n, 4)) > 4)) {
			this._position += length[0];
			this.push(12);
			return this.noToken(token);
		}
		if (this.matchQuote(rest_a, rest_o, rest_n, token)) {
			return true;
		}
		int t6116_s;
		int keyword = (((t6116_s = rest_a[rest_o]) == 115) && AgentflowLexer.keyword(rest_a, rest_o, rest_n, "style")) ? 15 : (((t6116_s == 100) && AgentflowLexer.keyword(rest_a, rest_o, rest_n, "default")) ? 16 : (((t6116_s == 108) && AgentflowLexer.keyword(rest_a, rest_o, rest_n, "linkStyle")) ? 17 : (((t6116_s == 105) && AgentflowLexer.keyword(rest_a, rest_o, rest_n, "interpolate")) ? 18 : (((t6116_s == 99) && AgentflowLexer.keyword(rest_a, rest_o, rest_n, "classDef")) ? 19 : (((t6116_s == 99) && AgentflowLexer.keyword(rest_a, rest_o, rest_n, "class")) ? 20 : 0)))));
		if (keyword != 0) {
			return this.emit(keyword, AgentflowLexer.keywordLength(keyword), token);
		}
		if ((CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("href"), 0, 4) && (rest_n > 4)) && PreambleParser.isSpace(rest_a[rest_o + 4])) {
			return this.emit(21, 5, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("click"), 0, 5) && ((length[0] = AgentflowLexer.spaceRun(rest_a, rest_o, rest_n, 5)) > 5)) {
			this._position += length[0];
			this.push(11);
			return this.noToken(token);
		}
		if (AgentflowLexer.keyword(rest_a, rest_o, rest_n, "agentflow-beta")) {
			if (this._firstGraph) {
				this._firstGraph = false;
				this.push(6);
			}
			return this.emit(23, "agentflow-beta".length, token);
		}
		if (AgentflowLexer.keyword(rest_a, rest_o, rest_n, "flow")) {
			return this.emit(24, "flow".length, token);
		}
		if (AgentflowLexer.keyword(rest_a, rest_o, rest_n, "connector")) {
			return this.emit(25, "connector".length, token);
		}
		if (AgentflowLexer.keyword(rest_a, rest_o, rest_n, "global")) {
			return this.emit(26, AgentflowLexer.horizontalSpaceRun(rest_a, rest_o, rest_n, "global".length), token);
		}
		if (AgentflowLexer.keyword(rest_a, rest_o, rest_n, "end")) {
			return this.emit(27, AgentflowLexer.horizontalSpaceRun(rest_a, rest_o, rest_n, "end".length), token);
		}
		List<String?> t6117_a = <String?>["_self", "_blank", "_parent", "_top"];
		int t6118_o = 0;
		int t6119_n = 4;
		for (int t6120_i = 0; t6120_i < t6119_n; t6120_i++) {
			String target = t6117_a[t6118_o + t6120_i]!;
			{
				if (AgentflowLexer.keyword(rest_a, rest_o, rest_n, target)) {
					return this.emit(28, target.length, token);
				}
			}
		}
		Int32List directionKind = Int32List(1);
		if (this.matchDirection(directionKind, length)) {
			return this.emit(directionKind[0], length[0], token);
		}
		if ((length[0] = AgentflowLexer.linkId(rest_a, rest_o, rest_n)) > 0) {
			return this.emit(36, length[0], token);
		}
		if (CharIsAscii.isAsciiDigit(rest_a[rest_o])) {
			length[0] = CharSpan.indexOfAnyExceptInRange(rest_a, rest_o, rest_n, 48, 57);
			return this.emit(37, (length[0] < 0) ? rest_n : length[0], token);
		}
		int t6121_s = rest_a[rest_o];
		if (t6121_s == 35) {
			return this.emit(38, 1, token);
		} else if (t6121_s == 58) {
			return this.emit(CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(":::"), 0, 3) ? 39 : 40, CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(":::"), 0, 3) ? 3 : 1, token);
		} else if (t6121_s == 38) {
			return this.emit(41, 1, token);
		} else if (t6121_s == 59) {
			return this.emit(42, 1, token);
		} else if (t6121_s == 44) {
			return this.emit(43, 1, token);
		} else if (t6121_s == 42) {
			return this.emit(44, 1, token);
		}
		if ((length[0] = AgentflowLexer.link(rest_a, rest_o, rest_n)) > 0) {
			return this.emit(45, length[0], token);
		}
		if ((length[0] = AgentflowLexer.startLink(rest_a, rest_o, rest_n)) > 0) {
			this.push(10);
			return this.emit(46, length[0], token);
		}
		if ((length[0] = AgentflowLexer.dottedLink(rest_a, rest_o, rest_n)) > 0) {
			return this.emit(45, length[0], token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("(-"), 0, 2)) {
			this.push(8);
			return this.emit(48, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("(["), 0, 2)) {
			return this.pushText(51, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[["), 0, 2)) {
			return this.pushText(53, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[|"), 0, 2)) {
			return this.emit(55, 2, token);
		}
		if (rest_a[rest_o] == 62) {
			return this.pushText(56, 1, token);
		}
		if (this.matchOpeningBrackets(rest_a, rest_o, rest_n, token)) {
			return true;
		}
		int t6122_s = rest_a[rest_o];
		if (t6122_s == 60) {
			return this.emit(65, 1, token);
		} else if (t6122_s == 94) {
			return this.emit(66, 1, token);
		} else if ((t6122_s == 92) && ((rest_n > 1) && (rest_a[rest_o + 1] == 124))) {
			return this.emit(67, 2, token);
		} else if ((t6122_s == 118) && AgentflowLexer.keyword(rest_a, rest_o, rest_n, "v")) {
			return this.emit(68, 1, token);
		}
		if ((length[0] = AgentflowLexer.comment(rest_a, rest_o, rest_n, true)) > 0) {
			return this.emit(69, length[0], token);
		}
		if ((length[0] = AgentflowLexer.nodeString(rest_a, rest_o, rest_n)) > 0) {
			return this.emit(70, length[0], token);
		}
		if (rest_a[rest_o] == 45) {
			return this.emit(71, 1, token);
		}
		if (FlowchartLexer.isUnicodeText(rest_a[rest_o])) {
			return this.emit(72, 1, token);
		}
		int t6123_s = rest_a[rest_o];
		if (t6123_s == 124) {
			return this.pushText(73, 1, token);
		} else if (t6123_s == 40) {
			return this.pushText(74, 1, token);
		} else if (t6123_s == 91) {
			return this.pushText(76, 1, token);
		} else if (t6123_s == 123) {
			return this.pushText(78, 1, token);
		} else if (t6123_s == 10) {
			return this.emit(80, AgentflowLexer.newLineRun(rest_a, rest_o, rest_n), token);
		}
		if (PreambleParser.isSpace(rest_a[rest_o])) {
			return this.emit(81, 1, token);
		}
		token[0] = AgentflowToken();
		return false;
	}

	bool matchQuote(Uint16List rest_a, int rest_o, int rest_n, List<AgentflowToken?> token) {
		if ((!(rest_n == 0)) && (rest_a[rest_o] == 34)) {
			this._position += ((rest_n > 1) && (rest_a[rest_o + 1] == 96)) ? 2 : 1;
			this.push(((rest_n > 1) && (rest_a[rest_o + 1] == 96)) ? 2 : 1);
			return this.noToken(token);
		}
		token[0] = AgentflowToken();
		return false;
	}

	bool matchOpeningBrackets(Uint16List rest_a, int rest_o, int rest_n, List<AgentflowToken?> token) {
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[("), 0, 2)) {
			return this.pushText(57, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("((("), 0, 3)) {
			return this.pushText(59, 3, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[/"), 0, 2)) {
			this.push(9);
			return this.emit(61, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[\\"), 0, 2)) {
			this.push(9);
			return this.emit(63, 2, token);
		}
		token[0] = AgentflowToken();
		return false;
	}

	bool matchSharedRules(Uint16List rest_a, int rest_o, int rest_n, bool text, List<AgentflowToken?> token) {
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("(-"), 0, 2)) {
			this.push(8);
			return this.emit(48, 2, token);
		}
		if (text && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("])"), 0, 2)) {
			this.pop();
			return this.emit(52, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("(["), 0, 2)) {
			return this.pushText(51, 2, token);
		}
		if (text && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("]]"), 0, 2)) {
			this.pop();
			return this.emit(54, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[["), 0, 2)) {
			return this.pushText(53, 2, token);
		}
		if (text && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(")]"), 0, 2)) {
			this.pop();
			return this.emit(58, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[("), 0, 2)) {
			return this.pushText(57, 2, token);
		}
		if (text && CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(")))"), 0, 3)) {
			this.pop();
			return this.emit(60, 3, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("((("), 0, 3)) {
			return this.pushText(59, 3, token);
		}
		token[0] = AgentflowToken();
		return false;
	}

	bool matchLastSharedRules(Uint16List rest_a, int rest_o, int rest_n, bool text, List<AgentflowToken?> token) {
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[/"), 0, 2)) {
			this.push(9);
			return this.emit(61, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[\\"), 0, 2)) {
			this.push(9);
			return this.emit(63, 2, token);
		}
		int t6124_s = rest_a[rest_o];
		if ((t6124_s == 124) && text) {
			this.pop();
			return this.emit(73, 1, token);
		} else if (t6124_s == 124) {
			return this.pushText(73, 1, token);
		} else if ((t6124_s == 41) && text) {
			this.pop();
			return this.emit(75, 1, token);
		} else if (t6124_s == 40) {
			return this.pushText(74, 1, token);
		} else if ((t6124_s == 93) && text) {
			this.pop();
			return this.emit(77, 1, token);
		} else if (t6124_s == 91) {
			return this.pushText(76, 1, token);
		} else if ((t6124_s == 125) && text) {
			this.pop();
			return this.emit(79, 1, token);
		} else if (t6124_s == 123) {
			return this.pushText(78, 1, token);
		}
		token[0] = AgentflowToken();
		return false;
	}

	bool pushText(int kind, int length, List<AgentflowToken?> token) {
		this.push(7);
		return this.emit(kind, length, token);
	}

	bool matchString(List<AgentflowToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = AgentflowToken();
			return false;
		}
		if (rest_a[rest_o] != 34) {
			int length = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 34);
			return this.emit(14, (length < 0) ? rest_n : length, token);
		}
		if ((rest_n > 1) && (rest_a[rest_o + 1] == 96)) {
			this._position += 2;
			this.push(2);
			return this.noToken(token);
		}
		this._position++;
		this.pop();
		return this.noToken(token);
	}

	bool matchMdString(List<AgentflowToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = AgentflowToken();
			return false;
		}
		int length = CharSpan.indexOfAnyCharSpanCharChar(rest_a, rest_o, rest_n, 96, 34);
		if (length != 0) {
			return this.emit(13, (length < 0) ? rest_n : length, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("`\""), 0, 2)) {
			this._position += 2;
			this.pop();
			return this.noToken(token);
		}
		if (this.matchQuote(rest_a, rest_o, rest_n, token)) {
			return true;
		}
		token[0] = AgentflowToken();
		return false;
	}

	bool matchLineValue(int kind, List<AgentflowToken?> token) {
		int t6128_p = this.rest;
		Uint16List t6125_a = this.text_a;
		int t6126_o = t6128_p ~/ 67108864;
		int t6127_n = t6128_p % 67108864;
		int length = SpanIndexOf.indexOfCharSpanChar(t6125_a, t6126_o, t6127_n, 10);
		this.pop();
		int t6133_c;
		if (length < 0) {
			int t6132_p = this.rest;
			Uint16List t6129_a = this.text_a;
			int t6130_o = t6132_p ~/ 67108864;
			int t6131_n = t6132_p % 67108864;
			t6133_c = t6131_n;
		} else {
			t6133_c = length;
		}
		return this.emit(kind, t6133_c, token);
	}

	bool matchAccDescrMultiline(List<AgentflowToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if ((!(rest_n == 0)) && (rest_a[rest_o] == 125)) {
			this._position++;
			this.pop();
			return this.noToken(token);
		}
		int length = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 125);
		return this.emit(7, (length < 0) ? rest_n : length, token);
	}

	bool matchDir(List<AgentflowToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int space = 0;
		int lastBreak = -1;
		while ((space < rest_n) && PreambleParser.isSpace(rest_a[rest_o + space])) {
			if (rest_a[rest_o + space] == 10) {
				lastBreak = space;
			}
			space++;
		}
		if (lastBreak >= 0) {
			this.pop();
			return this.emit(29, lastBreak + 1, token);
		}
		Uint16List direction_a = rest_a;
		int direction_o = rest_o + space;
		int direction_n = rest_n - space;
		int length = (((((AgentflowLexer.keyword(direction_a, direction_o, direction_n, "LR") || AgentflowLexer.keyword(direction_a, direction_o, direction_n, "RL")) || AgentflowLexer.keyword(direction_a, direction_o, direction_n, "TB")) || AgentflowLexer.keyword(direction_a, direction_o, direction_n, "BT")) || AgentflowLexer.keyword(direction_a, direction_o, direction_n, "TD")) || AgentflowLexer.keyword(direction_a, direction_o, direction_n, "BR")) ? 2 : (((direction_n >= 1) && (((direction_a[direction_o] == 60) || (direction_a[direction_o] == 62)) || (direction_a[direction_o] == 94))) ? 1 : (AgentflowLexer.keyword(direction_a, direction_o, direction_n, "v") ? 1 : 0));
		if (length > 0) {
			this.pop();
			return this.emit(30, space + length, token);
		}
		token[0] = AgentflowToken();
		return false;
	}

	bool matchText(List<AgentflowToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = AgentflowToken();
			return false;
		}
		if ((this.matchQuote(rest_a, rest_o, rest_n, token) || this.matchSharedRules(rest_a, rest_o, rest_n, true, token)) || this.matchLastSharedRules(rest_a, rest_o, rest_n, true, token)) {
			return true;
		}
		if (this.skipComment(rest_a, rest_o, rest_n)) {
			return this.noToken(token);
		}
		int length = AgentflowLexer.textRun(rest_a, rest_o, rest_n, AgentflowLexer.TextStops, 0, AgentflowLexer.TextStops.length);
		if (length == 0) {
			return false;
		}
		return this.emit(50, length, token);
	}

	bool matchEllipseText(List<AgentflowToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = AgentflowToken();
			return false;
		}
		if (this.matchQuote(rest_a, rest_o, rest_n, token)) {
			return true;
		}
		if (this.skipComment(rest_a, rest_o, rest_n)) {
			return this.noToken(token);
		}
		int t6134_p = 0;
		if (((rest_n > 1) && ((((t6134_p = rest_a[rest_o]) == 45) || (t6134_p == 47)) || (t6134_p == 41))) && (rest_a[rest_o + 1] == 41)) {
			this.pop();
			return this.emit(49, 2, token);
		}
		int t6135_p;
		if ((((((!((t6135_p = rest_a[rest_o]) == 40)) && (!(t6135_p == 41))) && (!(t6135_p == 91))) && (!(t6135_p == 93))) && (!(t6135_p == 123))) && (!(t6135_p == 125))) {
			return this.emit(50, 1, token);
		}
		return this.matchSharedRules(rest_a, rest_o, rest_n, false, token) || this.matchLastSharedRules(rest_a, rest_o, rest_n, false, token);
	}

	bool matchTrapText(List<AgentflowToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = AgentflowToken();
			return false;
		}
		if (this.matchQuote(rest_a, rest_o, rest_n, token) || this.matchSharedRules(rest_a, rest_o, rest_n, false, token)) {
			return true;
		}
		if (this.skipComment(rest_a, rest_o, rest_n)) {
			return this.noToken(token);
		}
		int t6136_p = 0;
		if (((rest_n > 1) && (((((((t6136_p = rest_a[rest_o]) == 92) || (t6136_p == 40)) || (t6136_p == 63)) || (t6136_p == 61)) || (t6136_p == 93)) || (t6136_p == 41))) && (rest_a[rest_o + 1] == 93)) {
			this.pop();
			return this.emit(62, 2, token);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("/]"), 0, 2)) {
			this.pop();
			return this.emit(64, 2, token);
		}
		int t6137_p;
		if (((t6137_p = rest_a[rest_o]) == 47) || (t6137_p == 92)) {
			return this.emit(50, 1, token);
		}
		int run = AgentflowLexer.textRun(rest_a, rest_o, rest_n, AgentflowLexer.TrapTextStops, 0, AgentflowLexer.TrapTextStops.length);
		if (run != 0) {
			return this.emit(50, run, token);
		}
		return this.matchLastSharedRules(rest_a, rest_o, rest_n, false, token);
	}

	bool matchEdgeText(List<AgentflowToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = AgentflowToken();
			return false;
		}
		if (this.matchQuote(rest_a, rest_o, rest_n, token)) {
			return true;
		}
		int link = AgentflowLexer.link(rest_a, rest_o, rest_n);
		if (link > 0) {
			this.pop();
			return this.emit(45, link, token);
		}
		int end = 0;
		while (((end < rest_n) && (rest_a[rest_o + end] != 34)) && ((end == 0) || (AgentflowLexer.link(rest_a, rest_o + end, rest_n - end) == 0))) {
			if (((rest_a[rest_o + end] == 45) && ((end + 1) < rest_n)) && (rest_a[rest_o + (end + 1)] == 45)) {
				break;
			}
			end++;
		}
		if (end == 0) {
			token[0] = AgentflowToken();
			return false;
		}
		return this.emit(47, end, token);
	}

	bool matchClick(List<AgentflowToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if ((!(rest_n == 0)) && PreambleParser.isSpace(rest_a[rest_o])) {
			this._position++;
			this.pop();
			return this.noToken(token);
		}
		int length = 0;
		while ((length < rest_n) && (!PreambleParser.isSpace(rest_a[rest_o + length]))) {
			length++;
		}
		return this.emit(22, length, token);
	}

	bool matchCallbackName(List<AgentflowToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if ((!(rest_n == 0)) && (rest_a[rest_o] == 40)) {
			int close = 1;
			while ((close < rest_n) && PreambleParser.isSpace(rest_a[rest_o + close])) {
				close++;
			}
			this.pop();
			if ((close < rest_n) && (rest_a[rest_o + close] == 41)) {
				this._position += close + 1;
				return this.noToken(token);
			}
			this._position++;
			this.push(13);
			return this.noToken(token);
		}
		int length = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 40);
		return this.emit(11, (length < 0) ? rest_n : length, token);
	}

	bool matchCallbackArgs(List<AgentflowToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if ((!(rest_n == 0)) && (rest_a[rest_o] == 41)) {
			this._position++;
			this.pop();
			return this.noToken(token);
		}
		int length = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 41);
		return this.emit(12, (length < 0) ? rest_n : length, token);
	}

	bool matchShapeData(List<AgentflowToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = AgentflowToken();
			return false;
		}
		int t6138_s = rest_a[rest_o];
		if (t6138_s == 34) {
			this.push(15);
			return this.emit(9, 1, token);
		} else if (t6138_s == 125) {
			this._position++;
			this.pop();
			return this.noToken(token);
		} else if (t6138_s == 94) {
			token[0] = AgentflowToken();
			return false;
		}
		int length = CharSpan.indexOfAnyCharSpanCharCharChar(rest_a, rest_o, rest_n, 125, 94, 34);
		return this.emit(9, (length < 0) ? rest_n : length, token);
	}

	bool matchShapeDataString(List<AgentflowToken?> token) {
		int rest_p = this.rest;
		Uint16List rest_a = this.text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		if (rest_n == 0) {
			token[0] = AgentflowToken();
			return false;
		}
		if (rest_a[rest_o] == 34) {
			this.pop();
			return this.emit(9, 1, token);
		}
		int length = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 34);
		return this.emit(10, (length < 0) ? rest_n : length, token);
	}

	bool matchDirection(Int32List kind, Int32List length) {
		kind[0] = 0;
		length[0] = 0;
		if (this._position > this._directionLineEnd) {
			int t6142_p = this.rest;
			Uint16List t6139_a = this.text_a;
			int t6140_o = t6142_p ~/ 67108864;
			int t6141_n = t6142_p % 67108864;
			int lineEnd = CharSpan.indexOfAnyCharSpanCharSpan(t6139_a, t6140_o, t6141_n, AgentflowLexer.LineTerminators, 0, AgentflowLexer.LineTerminators.length);
			this._directionLineEnd = (lineEnd < 0) ? this._text_n : (this._position + lineEnd);
			int last = CharSpan.lastIndexOfCharSpanCharSpan(this.text_a, this._text_o + this._position, this._directionLineEnd - this._position, chars("direction"), 0, 9);
			this._lastDirection = (last < 0) ? (-1) : (this._position + last);
		}
		if (this._lastDirection < this._position) {
			return false;
		}
		Int32List kinds_a = Int32List.fromList([31, 32, 33, 34, 35]);
		int kinds_o = 0;
		int kinds_n = 5;
		List<String?> names_a = <String?>["TB", "BT", "RL", "LR", "TD"];
		int names_o = 0;
		int names_n = 5;
		Uint16List line_a = this.text_a;
		int line_o = this._text_o + this._position;
		int line_n = this._directionLineEnd - this._position;
		for (int rule = 0; rule < kinds_n; rule++) {
			for (int at = CharSpan.lastIndexOfCharSpanCharSpan(line_a, line_o, line_n, chars("direction"), 0, 9); at >= 0; at = CharSpan.lastIndexOfCharSpanCharSpan(line_a, line_o, at, chars("direction"), 0, 9)) {
				int after = (this._position + at) + "direction".length;
				int space = after;
				while ((space < this._text_n) && PreambleParser.isSpace(this.text_a[this._text_o + space])) {
					space++;
				}
				if ((space > after) && CharSpan.startsWithCharSpanCharSpan(this.text_a, this._text_o + space, this._text_n - space, chars(names_a[names_o + rule]!), 0, names_a[names_o + rule]!.length)) {
					int end = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + space, this._text_n - space, 10);
					kind[0] = kinds_a[kinds_o + rule];
					length[0] = ((end < 0) ? this._text_n : (space + end)) - this._position;
					return true;
				}
			}
		}
		return false;
	}

	bool skipComment(Uint16List rest_a, int rest_o, int rest_n) {
		int length = AgentflowLexer.comment(rest_a, rest_o, rest_n, false);
		if (length == 0) {
			return false;
		}
		this._position += length;
		return true;
	}

	static int comment(Uint16List rest_a, int rest_o, int rest_n, bool leadingSpace) {
		int at = leadingSpace ? AgentflowLexer.horizontalSpaceRun(rest_a, rest_o, rest_n, 0) : 0;
		if ((!CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o + at, rest_n - at, chars("%%"), 0, 2)) || (((at + 2) < rest_n) && (rest_a[rest_o + (at + 2)] == 123))) {
			return 0;
		}
		int end = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o + at, rest_n - at, 10);
		return (end < 0) ? rest_n : (at + end);
	}

	static int textRun(Uint16List rest_a, int rest_o, int rest_n, Uint16List stops_a, int stops_o, int stops_n) {
		int length = 0;
		while (length < rest_n) {
			int c = rest_a[rest_o + length];
			if (c == 37) {
				if (((length + 1) < rest_n) && (rest_a[rest_o + (length + 1)] == 37)) {
					break;
				}
			} else if (CharSpan.containsCharSpanChar(stops_a, stops_o, stops_n, c)) {
				break;
			}
			length++;
		}
		return length;
	}

	static int accStatement(Uint16List rest_a, int rest_o, int rest_n, String name, int mark) {
		if (!CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(name), 0, name.length)) {
			return 0;
		}
		int at = AgentflowLexer.spaceRun(rest_a, rest_o, rest_n, name.length);
		return ((at < rest_n) && (rest_a[rest_o + at] == mark)) ? AgentflowLexer.spaceRun(rest_a, rest_o, rest_n, at + 1) : 0;
	}

	static int spaceRun(Uint16List text_a, int text_o, int text_n, int at) {
		while ((at < text_n) && PreambleParser.isSpace(text_a[text_o + at])) {
			at++;
		}
		return at;
	}

	static int horizontalSpaceRun(Uint16List text_a, int text_o, int text_n, int at) {
		int t6143_p;
		while ((at < text_n) && (((t6143_p = text_a[text_o + at]) == 32) || (t6143_p == 9))) {
			at++;
		}
		return at;
	}

	static bool keyword(Uint16List rest_a, int rest_o, int rest_n, String keyword) {
		return CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(keyword), 0, keyword.length) && (((rest_n == keyword.length) || (!FlowchartText.isWordChar(rest_a[rest_o + keyword.length]))) || (!FlowchartText.isWordChar(keyword.codeUnitAt(keyword.length - 1))));
	}

	static int keywordLength(int kind) {
		return (kind == 15) ? "style".length : ((kind == 16) ? "default".length : ((kind == 17) ? "linkStyle".length : ((kind == 18) ? "interpolate".length : ((kind == 19) ? "classDef".length : "class".length))));
	}

	static int linkId(Uint16List rest_a, int rest_o, int rest_n) {
		int run = 0;
		while (((run < rest_n) && (!PreambleParser.isSpace(rest_a[rest_o + run]))) && (rest_a[rest_o + run] != 34)) {
			run++;
		}
		for (int at = run - 1; at >= 1; at--) {
			int t6144_p = 0;
			if (((rest_a[rest_o + at] == 64) && ((at + 1) < rest_n)) && ((!((t6144_p = rest_a[rest_o + (at + 1)]) == 123)) && (!(t6144_p == 34)))) {
				return at + 1;
			}
		}
		return 0;
	}

	static int link(Uint16List rest_a, int rest_o, int rest_n) {
		int at = AgentflowLexer.spaceRun(rest_a, rest_o, rest_n, 0);
		int end = at;
		while ((end < rest_n) && (rest_a[rest_o + end] == 45)) {
			end++;
		}
		int t6145_p = 0;
		return ((((end - at) >= 2) && (end < rest_n)) && (((t6145_p = rest_a[rest_o + end]) == 120) || (t6145_p == 62))) ? AgentflowLexer.spaceRun(rest_a, rest_o, rest_n, end + 1) : 0;
	}

	static int startLink(Uint16List rest_a, int rest_o, int rest_n) {
		int at = AgentflowLexer.spaceRun(rest_a, rest_o, rest_n, 0);
		return ((((at + 1) < rest_n) && (rest_a[rest_o + at] == 45)) && (rest_a[rest_o + (at + 1)] == 45)) ? AgentflowLexer.spaceRun(rest_a, rest_o, rest_n, at + 2) : 0;
	}

	static int dottedLink(Uint16List rest_a, int rest_o, int rest_n) {
		int at = AgentflowLexer.spaceRun(rest_a, rest_o, rest_n, 0);
		if ((at >= rest_n) || (rest_a[rest_o + at] != 45)) {
			return 0;
		}
		int end = at + 1;
		while ((end < rest_n) && (rest_a[rest_o + end] == 46)) {
			end++;
		}
		return (((end > (at + 1)) && (end < rest_n)) && (rest_a[rest_o + end] == 45)) ? AgentflowLexer.spaceRun(rest_a, rest_o, rest_n, end + 1) : 0;
	}

	static int nodeString(Uint16List rest_a, int rest_o, int rest_n) {
		int length = 0;
		while (length < rest_n) {
			int c = rest_a[rest_o + length];
			if (CharIsAscii.isAsciiLetterOrDigit(c) || CharSpan.containsCharSpanChar(AgentflowLexer.NodeStringChars, 0, AgentflowLexer.NodeStringChars.length, c)) {
				length++;
			} else {
				int t6146_p = 0;
				if (((c == 45) && ((length + 1) < rest_n)) && (((!((t6146_p = rest_a[rest_o + (length + 1)]) == 62)) && (!(t6146_p == 45))) && (!(t6146_p == 46)))) {
					length++;
				} else if ((c == 61) && (((length + 1) >= rest_n) || (rest_a[rest_o + (length + 1)] != 61))) {
					length++;
				} else {
					break;
				}
			}
		}
		return length;
	}

	static int newLineRun(Uint16List rest_a, int rest_o, int rest_n) {
		int length = CharSpan.indexOfAnyExceptCharSpanChar(rest_a, rest_o, rest_n, 10);
		return (length < 0) ? rest_n : length;
	}
}
