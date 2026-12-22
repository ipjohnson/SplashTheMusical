// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RequirementLexer {
	static const int Initial = 0;
	static const int StringCondition = 1;
	static const int StyleCondition = 2;
	static const int AccTitleCondition = 3;
	static const int AccDescrCondition = 4;
	static const int AccDescrMultiline = 5;
	static final SearchValues LineEnds = SearchValues(Uint16List.fromList([10, 13, 8232, 8233]), 0, 4);
	static final SearchValues UnquotedEnds = SearchValues(chars(":,\r\n{<>-="), 0, 9);
	static final SearchValues TitleEnds = SearchValues(chars("#\n;"), 0, 3);
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	PooledBytes _conditions = PooledBytes();
	int _at = 0;
	bool _done = false;
	int _directionLineEnd = 0;
	Int32List _directions = Int32List(8);

	RequirementLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t14241_o = text_o;
		int t14242_n = text_n;
		this.text_a = text_a;
		this._text_o = t14241_o;
		this._text_n = t14242_n;
		this._conditions = PooledBytes.ofInt(8);
		this._conditions.add(0);
		this._directionLineEnd = -1;
	}

	RequirementLexer();

	RequirementLexer._copy(RequirementLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._conditions = other._conditions.copy();
		this._at = other._at;
		this._done = other._done;
		this._directionLineEnd = other._directionLineEnd;
		this._directions = other._directions;
	}

	RequirementLexer copy() {
		return RequirementLexer._copy(this);
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<RequirementToken> tokens) {
		RequirementLexer lexer = RequirementLexer.ofCharSpan(text_a, text_o, text_n);
		try {
			while (true) {
				RequirementToken token = lexer.next();
				tokens.add(token);
				int t14244_p;
				if (((t14244_p = token.kind) == 0) || (t14244_p == 1)) {
					if (token.kind != 0) {
						tokens.add(RequirementToken.ofRequirementTokenKindIntIntByte(0, text_n, 0, 0));
					}
					return;
				}
			}
		} finally {
			lexer._conditions.dispose();
		}
	}

	static int keyword(Uint16List word_a, int word_o, int word_n, Int32List value) {
		value[0] = 0;
		if ((word_n == 2) && RequirementLexer.is_(word_a, word_o, word_n, "id")) {
			return 16;
		} else if ((word_n == 3) && RequirementLexer.is_(word_a, word_o, word_n, "low")) {
			return RequirementLexer.value(21, 0, value);
		} else if ((word_n == 4) && RequirementLexer.is_(word_a, word_o, word_n, "text")) {
			return 17;
		} else if ((word_n == 4) && RequirementLexer.is_(word_a, word_o, word_n, "risk")) {
			return 18;
		} else if ((word_n == 4) && RequirementLexer.is_(word_a, word_o, word_n, "high")) {
			return RequirementLexer.value(21, 2, value);
		} else if ((word_n == 4) && RequirementLexer.is_(word_a, word_o, word_n, "test")) {
			return RequirementLexer.value(22, 3, value);
		} else if ((word_n == 4) && RequirementLexer.is_(word_a, word_o, word_n, "type")) {
			return 25;
		} else if ((word_n == 5) && RequirementLexer.is_(word_a, word_o, word_n, "style")) {
			return 27;
		} else if ((word_n == 5) && RequirementLexer.is_(word_a, word_o, word_n, "class")) {
			return 29;
		} else if ((word_n == 6) && RequirementLexer.is_(word_a, word_o, word_n, "medium")) {
			return RequirementLexer.value(21, 1, value);
		} else if ((word_n == 6) && RequirementLexer.is_(word_a, word_o, word_n, "copies")) {
			return RequirementLexer.value(24, 1, value);
		} else if ((word_n == 6) && RequirementLexer.is_(word_a, word_o, word_n, "docref")) {
			return 26;
		} else if ((word_n == 6) && RequirementLexer.is_(word_a, word_o, word_n, "traces")) {
			return RequirementLexer.value(24, 6, value);
		} else if ((word_n == 7) && RequirementLexer.is_(word_a, word_o, word_n, "element")) {
			return 23;
		} else if ((word_n == 7) && RequirementLexer.is_(word_a, word_o, word_n, "derives")) {
			return RequirementLexer.value(24, 2, value);
		} else if ((word_n == 7) && RequirementLexer.is_(word_a, word_o, word_n, "refines")) {
			return RequirementLexer.value(24, 5, value);
		} else if ((word_n == 8) && RequirementLexer.is_(word_a, word_o, word_n, "analysis")) {
			return RequirementLexer.value(22, 0, value);
		} else if ((word_n == 8) && RequirementLexer.is_(word_a, word_o, word_n, "contains")) {
			return RequirementLexer.value(24, 0, value);
		} else if ((word_n == 8) && RequirementLexer.is_(word_a, word_o, word_n, "verifies")) {
			return RequirementLexer.value(24, 4, value);
		} else if ((word_n == 8) && RequirementLexer.is_(word_a, word_o, word_n, "classDef")) {
			return 28;
		} else if ((word_n == 9) && RequirementLexer.is_(word_a, word_o, word_n, "satisfies")) {
			return RequirementLexer.value(24, 3, value);
		} else if ((word_n == 10) && RequirementLexer.is_(word_a, word_o, word_n, "inspection")) {
			return RequirementLexer.value(22, 2, value);
		} else if ((word_n == 11) && RequirementLexer.is_(word_a, word_o, word_n, "requirement")) {
			return RequirementLexer.value(20, 0, value);
		} else if ((word_n == 12) && RequirementLexer.is_(word_a, word_o, word_n, "verifyMethod")) {
			return 19;
		} else if ((word_n == 13) && RequirementLexer.is_(word_a, word_o, word_n, "demonstration")) {
			return RequirementLexer.value(22, 1, value);
		} else if ((word_n == 16) && RequirementLexer.is_(word_a, word_o, word_n, "designConstraint")) {
			return RequirementLexer.value(20, 5, value);
		} else if ((word_n == 18) && RequirementLexer.is_(word_a, word_o, word_n, "requirementDiagram")) {
			return 11;
		} else if ((word_n == 19) && RequirementLexer.is_(word_a, word_o, word_n, "physicalRequirement")) {
			return RequirementLexer.value(20, 4, value);
		} else if ((word_n == 20) && RequirementLexer.is_(word_a, word_o, word_n, "interfaceRequirement")) {
			return RequirementLexer.value(20, 2, value);
		} else if ((word_n == 21) && RequirementLexer.is_(word_a, word_o, word_n, "functionalRequirement")) {
			return RequirementLexer.value(20, 1, value);
		} else if ((word_n == 22) && RequirementLexer.is_(word_a, word_o, word_n, "performanceRequirement")) {
			return RequirementLexer.value(20, 3, value);
		} else {
			return 0;
		}
	}

	static bool isUnquoted(Uint16List text_a, int text_o, int text_n) {
		bool t14249_b = (((!(text_n == 0)) && FlowchartText.isWordChar(text_a[text_o])) && (!SearchValues.containsAny(text_a, text_o, text_n, RequirementLexer.UnquotedEnds))) && (!SearchValues.containsAny(text_a, text_o, text_n, RequirementLexer.LineEnds));
		if (t14249_b) {
			int t14248_p = StateLexer.trim(text_a, text_o, text_n);
			Uint16List t14245_a = text_a;
			int t14246_o = t14248_p ~/ 67108864;
			int t14247_n = t14248_p % 67108864;
			t14249_b = t14247_n == text_n;
		}
		bool t14251_b = t14249_b;
		if (t14251_b) {
			int t14250_s = RequirementLexer.wordLength(text_a, text_o, text_n);
			t14251_b = RequirementLexer.keyword(text_a, text_o, t14250_s, Int32List(1)) == 0;
		}
		return t14251_b && (RequirementLexer.titleRule(text_a, text_o, text_n) == 0);
	}

	static bool isAlpha(Uint16List text_a, int text_o, int text_n) {
		return (!(text_n == 0)) && (RequirementLexer.wordLength(text_a, text_o, text_n) == text_n);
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

	RequirementToken next() {
		while (true) {
			if (this._done) {
				return RequirementToken.ofRequirementTokenKindIntIntByte(0, this._text_n, 0, 0);
			}
			if (this._at >= this._text_n) {
				this._done = true;
			}
			int before = this._at;
			int condition = this.condition;
			int depth = this._conditions.count;
			List<bool> matched = List<bool>.filled(1, false);
			RequirementToken token = this.rule(matched);
			if (!matched[0]) {
				return (this._at >= this._text_n) ? (RequirementToken.ofRequirementTokenKindIntIntByte(0, this._text_n, 0, 0)) : (RequirementToken.ofRequirementTokenKindIntIntByte(1, this._at, 0, 0));
			}
			if (!(token.kind == 0)) {
				return token;
			}
			if ((((this._at == before) && (this.condition == condition)) && (this._conditions.count == depth)) && (!this._done)) {
				return RequirementToken.ofRequirementTokenKindIntIntByte(1, this._at, 0, 0);
			}
		}
	}

	RequirementToken rule(List<bool> matched) {
		matched[0] = true;
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		int t14253_s = this.condition;
		if (t14253_s == 0) {
			return this.initialRule(rest_a, rest_o, rest_n, matched);
		} else if (t14253_s == 1) {
			if ((rest_n > 0) && (rest_a[rest_o] == 34)) {
				this.pop();
				return this.skip(1);
			}
			return this.token(33, RequirementLexer.notAny(rest_a, rest_o, rest_n, 34), 0);
		} else if (t14253_s == 2) {
			return this.styleRule(rest_a, rest_o, rest_n, matched);
		} else if (t14253_s == 3) {
			this.pop();
			return this.token(6, RequirementLexer.notAny(rest_a, rest_o, rest_n, 10), 0);
		} else if (t14253_s == 4) {
			this.pop();
			return this.token(8, RequirementLexer.notAny(rest_a, rest_o, rest_n, 10), 0);
		} else if (t14253_s == 5) {
			if ((rest_n > 0) && (rest_a[rest_o] == 125)) {
				this.pop();
				return this.skip(1);
			}
			return this.token(9, RequirementLexer.notAny(rest_a, rest_o, rest_n, 125), 0);
		}
		matched[0] = false;
		return RequirementToken();
	}

	RequirementToken initialRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		if (rest_n == 0) {
			return this.token(2, 0, 0);
		}
		int t14254_p;
		if ((t14254_p = RequirementLexer.titleRule(rest_a, rest_o, rest_n)) > 0) {
			return this.token(4, t14254_p, 0);
		}
		Int32List accessibility = Int32List(1);
		int t14255_p = 0;
		if (((rest_a[rest_o] | 32) == 97) && ((t14255_p = this.accessibilityRule(rest_a, rest_o, rest_n, accessibility)) > 0)) {
			return (accessibility[0] == 0) ? this.skip(t14255_p) : this.token(accessibility[0], t14255_p, 0);
		}
		Int32List direction = Int32List(1);
		int t14256_p;
		if ((t14256_p = this.directionRule(direction)) > 0) {
			return this.token(10, t14256_p, direction[0]);
		}
		int c = rest_a[rest_o];
		if (c == 10) {
			int length = 1;
			while ((length < rest_n) && (rest_a[rest_o + length] == 10)) {
				length++;
			}
			return this.token(3, length, 0);
		}
		int t14257_p;
		if ((t14257_p = RequirementLexer.spaces(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t14257_p);
		}
		if ((c == 35) || (((c == 37) && (rest_n > 1)) && (rest_a[rest_o + 1] == 37))) {
			return this.skip(RequirementLexer.notAny(rest_a, rest_o, rest_n, 10));
		}
		int word = RequirementLexer.wordLength(rest_a, rest_o, rest_n);
		Int32List value = Int32List(1);
		int t14258_p = 0;
		if ((word > 0) && (!((t14258_p = RequirementLexer.keyword(rest_a, rest_o, word, value)) == 0))) {
			if (((t14258_p == 27) || (t14258_p == 28)) || (t14258_p == 29)) {
				this.push(2);
			}
			return this.token(t14258_p, word, value[0]);
		}
		if (c == 123) {
			return this.token(12, 1, 0);
		} else if (c == 125) {
			return this.token(13, 1, 0);
		} else if (c == 58) {
			return CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(":::"), 0, 3) ? this.token(14, 3, 0) : this.token(15, 1, 0);
		} else if ((c == 60) && ((rest_n > 1) && (rest_a[rest_o + 1] == 45))) {
			return this.token(30, 2, 0);
		} else if (c == 45) {
			return ((rest_n > 1) && (rest_a[rest_o + 1] == 62)) ? this.token(31, 2, 0) : this.token(32, 1, 0);
		} else if (c == 34) {
			this.push(1);
			return this.skip(1);
		} else if (c == 44) {
			return this.token(36, 1, 0);
		}
		if (word > 0) {
			int end = SearchValues.indexOfAny(rest_a, rest_o + 1, rest_n - 1, RequirementLexer.UnquotedEnds);
			int length = (end < 0) ? rest_n : (end + 1);
			int t14262_p = StateLexer.trim(rest_a, rest_o, length);
			Uint16List t14259_a = rest_a;
			int t14260_o = t14262_p ~/ 67108864;
			int t14261_n = t14262_p % 67108864;
			int trimmed = t14261_n;
			RequirementToken token = RequirementToken.ofRequirementTokenKindIntIntByte(34, this._at, trimmed, 0);
			this._at += length;
			return token;
		}
		matched[0] = false;
		return RequirementToken();
	}

	RequirementToken styleRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		if (rest_n == 0) {
			matched[0] = false;
			return RequirementToken();
		}
		int t14263_p;
		if ((t14263_p = RequirementLexer.wordLength(rest_a, rest_o, rest_n)) > 0) {
			return this.token(35, t14263_p, 0);
		}
		int t14264_s = rest_a[rest_o];
		if (t14264_s == 58) {
			return this.token(37, 1, 0);
		} else if (t14264_s == 59) {
			return this.token(38, 1, 0);
		} else if (t14264_s == 37) {
			return this.token(39, 1, 0);
		} else if (t14264_s == 45) {
			return this.token(40, 1, 0);
		} else if (t14264_s == 35) {
			return this.token(41, 1, 0);
		} else if (t14264_s == 32) {
			return this.skip(1);
		} else if (t14264_s == 34) {
			this.push(1);
			return this.skip(1);
		} else if (t14264_s == 10) {
			this.pop();
			return this.skip(1);
		} else if (t14264_s == 44) {
			return this.token(36, 1, 0);
		}
		matched[0] = false;
		return RequirementToken();
	}

	static int titleRule(Uint16List rest_a, int rest_o, int rest_n) {
		if (((rest_n < 7) || (!RequirementLexer.startsWith(rest_a, rest_o, rest_n, "title"))) || (!PreambleParser.isSpace(rest_a[rest_o + 5]))) {
			return 0;
		}
		int end = SearchValues.indexOfAny(rest_a, rest_o + 6, rest_n - 6, RequirementLexer.TitleEnds);
		int length = (end < 0) ? (rest_n - 6) : end;
		return (length > 0) ? (6 + length) : 0;
	}

	int directionRule(Int32List direction) {
		if (this._at > this._directionLineEnd) {
			this.findDirections();
		}
		for (direction[0] = 0; direction[0] < 4; direction[0] = (direction[0] + 1) & 0xFF) {
			if (this._directions[direction[0] * 2] >= this._at) {
				return this._directions[(direction[0] * 2) + 1] - this._at;
			}
		}
		direction[0] = 0;
		return 0;
	}

	void findDirections() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		int lineLength = SearchValues.indexOfAny(rest_a, rest_o, rest_n, RequirementLexer.LineEnds);
		lineLength = (lineLength < 0) ? rest_n : lineLength;
		this._directionLineEnd = this._at + lineLength;
		Uint16List line_a = rest_a;
		int line_o = rest_o;
		int line_n = lineLength;
		List<String?> names_a = <String?>["TB", "BT", "RL", "LR"];
		int names_o = 0;
		int names_n = 4;
		for (int direction = 0; direction < names_n; direction++) {
			this._directions[direction * 2] = -1;
		}
		int found = 0;
		for (int at = RequirementLexer.lastIndexOfDirection(line_a, line_o, line_n); (at >= 0) && (found < names_n); at = RequirementLexer.lastIndexOfDirection(line_a, line_o, at)) {
			int after = at + 9;
			int space = RequirementLexer.spaces(rest_a, rest_o + after, rest_n - after);
			if (space == 0) {
				continue;
			}
			for (int direction = 0; direction < names_n; direction++) {
				if ((this._directions[direction * 2] < 0) && RequirementLexer.startsWith(rest_a, rest_o + (after + space), rest_n - (after + space), names_a[names_o + direction]!)) {
					int end = (after + space) + 2;
					this._directions[direction * 2] = this._at + at;
					this._directions[(direction * 2) + 1] = (this._at + end) + RequirementLexer.notAny(rest_a, rest_o + end, rest_n - end, 10);
					found++;
				}
			}
		}
	}

	static int lastIndexOfDirection(Uint16List line_a, int line_o, int line_n) {
		for (int end = line_n; end > 0; ) {
			int at = CharSpan.lastIndexOfAnyCharSpanCharChar(line_a, line_o, end, 100, 68);
			if (at < 0) {
				return -1;
			}
			if (RequirementLexer.startsWith(line_a, line_o + at, line_n - at, "direction")) {
				return at;
			}
			end = at;
		}
		return -1;
	}

	int accessibilityRule(Uint16List rest_a, int rest_o, int rest_n, Int32List kind) {
		kind[0] = 0;
		bool isTitle = RequirementLexer.startsWith(rest_a, rest_o, rest_n, "accTitle");
		if ((!isTitle) && (!RequirementLexer.startsWith(rest_a, rest_o, rest_n, "accDescr"))) {
			return 0;
		}
		int at = 8 + RequirementLexer.spaces(rest_a, rest_o + 8, rest_n - 8);
		if (at >= rest_n) {
			return 0;
		}
		if (rest_a[rest_o + at] == 58) {
			at++;
			at += RequirementLexer.spaces(rest_a, rest_o + at, rest_n - at);
			kind[0] = isTitle ? 5 : 7;
			this.push(isTitle ? 3 : 4);
			return at;
		}
		if ((!isTitle) && (rest_a[rest_o + at] == 123)) {
			at++;
			at += RequirementLexer.spaces(rest_a, rest_o + at, rest_n - at);
			this.push(5);
			return at;
		}
		return 0;
	}

	RequirementToken token(int kind, int length, int value) {
		RequirementToken token = RequirementToken.ofRequirementTokenKindIntIntByte(kind, this._at, length, value);
		this._at += length;
		return token;
	}

	RequirementToken skip(int length) {
		this._at += length;
		return RequirementToken();
	}

	static int value(int kind, int value, Int32List result) {
		result[0] = value;
		return kind;
	}

	static bool is_(Uint16List word_a, int word_o, int word_n, String keyword) {
		return RequirementLexer.startsWith(word_a, word_o, word_n, keyword);
	}

	static bool startsWith(Uint16List rest_a, int rest_o, int rest_n, String text) {
		if (rest_n < text.length) {
			return false;
		}
		for (int i = 0; i < text.length; i++) {
			int c = rest_a[rest_o + i];
			if ((c >= 128) || ((c | 32) != (text.codeUnitAt(i) | 32))) {
				return false;
			}
		}
		return true;
	}

	static int wordLength(Uint16List rest_a, int rest_o, int rest_n) {
		int at = 0;
		while ((at < rest_n) && FlowchartText.isWordChar(rest_a[rest_o + at])) {
			at++;
		}
		return at;
	}

	static int notAny(Uint16List rest_a, int rest_o, int rest_n, int stop) {
		int at = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, stop);
		return (at < 0) ? rest_n : at;
	}

	static int spaces(Uint16List rest_a, int rest_o, int rest_n) {
		int at = 0;
		while ((at < rest_n) && PreambleParser.isSpace(rest_a[rest_o + at])) {
			at++;
		}
		return at;
	}
}
