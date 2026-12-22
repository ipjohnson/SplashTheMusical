// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ErLexer {
	static const int Initial = 0;
	static const int Block = 1;
	static const int BlockBackquote = 2;
	static const int AccTitleCondition = 3;
	static const int AccDescrCondition = 4;
	static const int AccDescrMultiline = 5;
	static const int StyleCondition = 6;
	static final SearchValues LineEnds = SearchValues(Uint16List.fromList([10, 13, 8232, 8233]), 0, 4);
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	PooledBytes _conditions = PooledBytes();
	int _at = 0;
	bool _done = false;
	int _directionLineEnd = 0;
	Int32List _directions = Int32List(8);
	static final SearchValues NotInEntityName = SearchValues(chars("\"%\r\n\u000b\u0008\\"), 0, 7);

	ErLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t8888_o = text_o;
		int t8889_n = text_n;
		this.text_a = text_a;
		this._text_o = t8888_o;
		this._text_n = t8889_n;
		this._conditions = PooledBytes.ofInt(8);
		this._conditions.add(0);
		this._directionLineEnd = -1;
	}

	ErLexer();

	ErLexer._copy(ErLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._conditions = other._conditions.copy();
		this._at = other._at;
		this._done = other._done;
		this._directionLineEnd = other._directionLineEnd;
		this._directions = other._directions;
	}

	ErLexer copy() {
		return ErLexer._copy(this);
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<ErToken> tokens) {
		ErLexer lexer = ErLexer.ofCharSpan(text_a, text_o, text_n);
		try {
			while (true) {
				ErToken token = lexer.next();
				tokens.add(token);
				int t8891_p;
				if (((t8891_p = token.kind) == 0) || (t8891_p == 1)) {
					if (token.kind != 0) {
						tokens.add(ErToken.ofErTokenKindIntIntByte(0, text_n, 0, 0));
					}
					return;
				}
			}
		} finally {
			lexer._conditions.dispose();
		}
	}

	static bool isBareEntityName(Uint16List text_a, int text_o, int text_n) {
		if (((text_n == 0) || (!ErLexer.isUnicodeTextChar(text_a[text_o]))) || CharIsAscii.isAsciiDigit(text_a[text_o])) {
			return false;
		}
		Uint16List t8892_a = text_a;
		int t8893_o = text_o;
		int t8894_n = text_n;
		for (int t8895_i = 0; t8895_i < t8894_n; t8895_i++) {
			int c = t8892_a[t8893_o + t8895_i];
			{
				if (!ErLexer.isUnicodeTextChar(c)) {
					return false;
				}
			}
		}
		ErLexer lexer = ErLexer.ofCharSpan(text_a, text_o, text_n);
		try {
			List<bool> matched = List<bool>.filled(1, false);
			ErToken token = lexer.initialRule(text_a, text_o, text_n, matched);
			return (matched[0] && (token.kind == 25)) && (token.length == text_n);
		} finally {
			lexer._conditions.dispose();
		}
	}

	static bool isBareAttributeWord(Uint16List text_a, int text_o, int text_n) {
		if (((text_n == 0) || (!ErLexer.isAttributeWordStart(text_a[text_o]))) || CharSpan.containsCharSpanChar(text_a, text_o, text_n, 126)) {
			return false;
		}
		Uint16List t8897_a = text_a;
		int t8898_o = text_o + 1;
		int t8899_n = text_n - 1;
		for (int t8900_i = 0; t8900_i < t8899_n; t8900_i++) {
			int c = t8897_a[t8898_o + t8900_i];
			{
				if (!ErLexer.isAttributeWordChar(c)) {
					return false;
				}
			}
		}
		return ErLexer.keyLength(text_a, text_o, text_n, 0) == 0;
	}

	static bool isTildeWord(Uint16List text_a, int text_o, int text_n) {
		return ((!SearchValues.containsAny(text_a, text_o, text_n, ErLexer.LineEnds)) && (ErLexer.keyLength(text_a, text_o, text_n, 0) == 0)) && (ErLexer.tildeWord(text_a, text_o, text_n) == text_n);
	}

	static bool startsTildeWord(Uint16List text_a, int text_o, int text_n) {
		return ErLexer.tildeWord(text_a, text_o, text_n) > 0;
	}

	static bool isQuotedEntityName(Uint16List text_a, int text_o, int text_n) {
		return (!(text_n == 0)) && (!SearchValues.containsAny(text_a, text_o, text_n, ErLexer.NotInEntityName));
	}

	static bool isStyleText(Uint16List text_a, int text_o, int text_n) {
		Uint16List t8901_a = text_a;
		int t8902_o = text_o;
		int t8903_n = text_n;
		for (int t8904_i = 0; t8904_i < t8903_n; t8904_i++) {
			int c = t8901_a[t8902_o + t8904_i];
			{
				if (!ErLexer.isStyleTextChar(c)) {
					return false;
				}
			}
		}
		return !(text_n == 0);
	}

	static bool isStyle(Uint16List text_a, int text_o, int text_n) {
		Uint16List t8905_a = text_a;
		int t8906_o = text_o;
		int t8907_n = text_n;
		for (int t8908_i = 0; t8908_i < t8907_n; t8908_i++) {
			int c = t8905_a[t8906_o + t8908_i];
			{
				if ((!ErLexer.isStyleTextChar(c)) && (!((c == 58) || (c == 35)))) {
					return false;
				}
			}
		}
		return !(text_n == 0);
	}

	static bool isAttributeKey(Uint16List text_a, int text_o, int text_n) {
		return (text_n == 2) && (ErLexer.keyLength(text_a, text_o, text_n, 0) == 2);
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

	ErToken next() {
		while (true) {
			if (this._done) {
				return ErToken.ofErTokenKindIntIntByte(0, this._text_n, 0, 0);
			}
			if (this._at >= this._text_n) {
				this._done = true;
			}
			int before = this._at;
			int condition = this.condition;
			int depth = this._conditions.count;
			List<bool> matched = List<bool>.filled(1, false);
			ErToken token = this.rule(matched);
			if (!matched[0]) {
				return (this._at >= this._text_n) ? (ErToken.ofErTokenKindIntIntByte(0, this._text_n, 0, 0)) : (ErToken.ofErTokenKindIntIntByte(1, this._at, 0, 0));
			}
			if (!(token.kind == 0)) {
				return token;
			}
			if ((((this._at == before) && (this.condition == condition)) && (this._conditions.count == depth)) && (!this._done)) {
				return ErToken.ofErTokenKindIntIntByte(1, this._at, 0, 0);
			}
		}
	}

	ErToken rule(List<bool> matched) {
		matched[0] = true;
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		int t8910_s = this.condition;
		if (t8910_s == 0) {
			return this.initialRule(rest_a, rest_o, rest_n, matched);
		} else if (t8910_s == 1) {
			return this.blockRule(rest_a, rest_o, rest_n, matched);
		} else if (t8910_s == 2) {
			if ((rest_n > 0) && (rest_a[rest_o] == 96)) {
				this.pop();
				return this.skip(1);
			}
			int t8911_p;
			if ((t8911_p = ErLexer.notAny(rest_a, rest_o, rest_n, 96)) > 0) {
				return this.token(27, t8911_p, 0);
			}
		} else if (t8910_s == 3) {
			this.pop();
			return this.token(33, ErLexer.notAny(rest_a, rest_o, rest_n, 10), 0);
		} else if (t8910_s == 4) {
			this.pop();
			return this.token(35, ErLexer.notAny(rest_a, rest_o, rest_n, 10), 0);
		} else if (t8910_s == 5) {
			if ((rest_n > 0) && (rest_a[rest_o] == 125)) {
				this.pop();
				return this.skip(1);
			}
			return this.token(36, ErLexer.notAny(rest_a, rest_o, rest_n, 125), 0);
		} else if (t8910_s == 6) {
			return this.styleRule(rest_a, rest_o, rest_n, matched);
		}
		matched[0] = false;
		return ErToken();
	}

	ErToken initialRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		if (rest_n == 0) {
			return this.token(2, 0, 0);
		}
		Int32List accessibility = Int32List(1);
		int t8912_p = 0;
		if (((rest_a[rest_o] | 32) == 97) && ((t8912_p = this.accessibilityRule(rest_a, rest_o, rest_n, accessibility)) > 0)) {
			return (accessibility[0] == 0) ? this.skip(t8912_p) : this.token(accessibility[0], t8912_p, 0);
		}
		Int32List direction = Int32List(1);
		int t8913_p;
		if ((t8913_p = this.directionRule(rest_a, rest_o, rest_n, direction)) > 0) {
			return this.token(37, t8913_p, direction[0]);
		}
		int c = rest_a[rest_o];
		if (((c == 32) || (c == 9)) || (c == 13)) {
			{
				int length = 1;
				int t8914_p;
				while ((length < rest_n) && ((((t8914_p = rest_a[rest_o + length]) == 32) || (t8914_p == 9)) || (t8914_p == 13))) {
					length++;
				}
				return this.skip(length);
			}
		} else if (c == 10) {
			{
				int length = 1;
				while ((length < rest_n) && (rest_a[rest_o + length] == 10)) {
					length++;
				}
				return this.token(3, length, 0);
			}
		} else if (c == 34) {
			int close = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o + 1, rest_n - 1, 34);
			if (close >= 0) {
				Uint16List inner_a = rest_a;
				int inner_o = rest_o + 1;
				int inner_n = close;
				return this.token(((inner_n > 0) && (!SearchValues.containsAny(inner_a, inner_o, inner_n, ErLexer.NotInEntityName))) ? 4 : 5, close + 2, 0);
			}
		} else if (c == 123) {
			this.push(1);
			return this.token(7, 1, 0);
		} else if (c == 35) {
			return this.token(9, 1, 0);
		} else if (c == 44) {
			return this.token(10, 1, 0);
		} else if (c == 58) {
			return CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(":::"), 0, 3) ? this.token(11, 3, 0) : this.token(12, 1, 0);
		} else if (c == 91) {
			return this.token(13, 1, 0);
		} else if (c == 93) {
			return this.token(14, 1, 0);
		}
		if (ErLexer.keyword(rest_a, rest_o, rest_n, "erDiagram")) {
			return this.token(6, 9, 0);
		}
		if (ErLexer.keyword(rest_a, rest_o, rest_n, "style")) {
			this.push(6);
			return this.token(15, 5, 0);
		}
		if (ErLexer.keyword(rest_a, rest_o, rest_n, "classDef")) {
			this.push(6);
			return this.token(16, 8, 0);
		}
		if (ErLexer.keyword(rest_a, rest_o, rest_n, "class")) {
			return this.token(17, 5, 0);
		}
		if (ErLexer.keyword(rest_a, rest_o, rest_n, "subgraph")) {
			return this.token(18, 8, 0);
		}
		if (ErLexer.keyword(rest_a, rest_o, rest_n, "end")) {
			return this.token(19, 3 + ErLexer.spaces(rest_a, rest_o + 3, rest_n - 3), 0);
		}
		ErToken t8915_p;
		if (!((t8915_p = this.cardinalityRule(rest_a, rest_o, rest_n)).kind == 0)) {
			return t8915_p;
		}
		int text = ErLexer.unicodeText(rest_a, rest_o, rest_n);
		return (text > 0) ? this.token(25, text, 0) : this.token(31, 1, 0);
	}

	ErToken cardinalityRule(Uint16List rest_a, int rest_o, int rest_n) {
		int c = rest_a[rest_o];
		int next = (rest_n > 1) ? rest_a[rest_o + 1] : 0;
		int t8917_s = c | 32;
		if (t8917_s == 111) {
			if (ErLexer.keyword(rest_a, rest_o, rest_n, "one or zero")) {
				return this.cardinality(1, 11);
			}
			if (ErLexer.keyword(rest_a, rest_o, rest_n, "one or more") || ErLexer.keyword(rest_a, rest_o, rest_n, "one or many")) {
				return this.cardinality(2, 11);
			}
		} else if ((t8917_s == 49) && (next == 43)) {
			return this.cardinality(2, 2);
		} else if ((t8917_s == 124) && ErLexer.keyword(rest_a, rest_o, rest_n, "|o")) {
			return this.cardinality(1, 2);
		} else if (t8917_s == 122) {
			if (ErLexer.keyword(rest_a, rest_o, rest_n, "zero or one")) {
				return this.cardinality(1, 11);
			}
			if (ErLexer.keyword(rest_a, rest_o, rest_n, "zero or more") || ErLexer.keyword(rest_a, rest_o, rest_n, "zero or many")) {
				return this.cardinality(3, 12);
			}
		} else if ((t8917_s == 48) && (next == 43)) {
			return this.cardinality(3, 2);
		} else if ((t8917_s == 125) && ErLexer.keyword(rest_a, rest_o, rest_n, "}o")) {
			return this.cardinality(3, 2);
		}
		if ((c | 32) == 109) {
			if (ErLexer.startsWith(rest_a, rest_o, rest_n, "many(0)")) {
				return this.cardinality(3, 7);
			}
			if (ErLexer.startsWith(rest_a, rest_o, rest_n, "many(1)")) {
				return this.cardinality(2, 7);
			}
			if (ErLexer.keyword(rest_a, rest_o, rest_n, "many")) {
				return this.cardinality(3, 4);
			}
		}
		if ((c == 125) && (next == 124)) {
			return this.cardinality(2, 2);
		}
		if ((c | 32) == 111) {
			if (ErLexer.keyword(rest_a, rest_o, rest_n, "one")) {
				return this.cardinality(0, 3);
			}
			if (ErLexer.keyword(rest_a, rest_o, rest_n, "only one")) {
				return this.cardinality(0, 8);
			}
		}
		if (CharIsAscii.isAsciiDigit(c)) {
			int digits = ErLexer.digits(rest_a, rest_o, rest_n);
			int t8918_p = 0;
			if (((digits < rest_n) && (rest_a[rest_o + digits] == 46)) && ((t8918_p = ErLexer.digits(rest_a, rest_o + (digits + 1), rest_n - (digits + 1))) > 0)) {
				return this.token(22, (digits + 1) + t8918_p, 0);
			}
			if (c == 49) {
				Uint16List after_a = rest_a;
				int after_o = rest_o + 1;
				int after_n = rest_n - 1;
				int space = ErLexer.spaces(after_a, after_o, after_n);
				int t8919_p = 0;
				if (((space > 0) && (space < after_n)) && ((CharIsAscii.isAsciiLetter(after_a[after_o + space]) || ((((t8919_p = after_a[after_o + space]) == 95) || (t8919_p == 34)) || (t8919_p == 39))) || CharIsAscii.isAsciiDigit(after_a[after_o + space]))) {
					return this.cardinality(0, 1);
				}
				if (((CharSpan.startsWithCharSpanCharSpan(after_a, after_o, after_n, chars("--"), 0, 2) || CharSpan.startsWithCharSpanCharSpan(after_a, after_o, after_n, chars(".."), 0, 2)) || CharSpan.startsWithCharSpanCharSpan(after_a, after_o, after_n, chars(".-"), 0, 2)) || CharSpan.startsWithCharSpanCharSpan(after_a, after_o, after_n, chars("-."), 0, 2)) {
					return this.cardinality(0, 1);
				}
				if ((after_n == 0) || (!ErLexer.isWordChar(after_a[after_o]))) {
					return this.token(23, 1, 0);
				}
			}
			return this.token(24, digits, 0);
		}
		if ((c == 124) && (next == 124)) {
			return this.cardinality(0, 2);
		} else if (((c == 111) || (c == 79)) && (next == 124)) {
			return this.cardinality(1, 2);
		} else if (((c == 111) || (c == 79)) && (next == 123)) {
			return this.cardinality(3, 2);
		} else if ((c == 124) && (next == 123)) {
			return this.cardinality(2, 2);
		} else if (((c == 117) || (c == 85)) && (((next == 46) || (next == 45)) || (next == 124))) {
			return this.cardinality(4, 1);
		} else if ((c == 46) && (next == 46)) {
			return this.identification(false, 2);
		} else if ((c == 45) && (next == 45)) {
			return this.identification(true, 2);
		}
		if (ErLexer.keyword(rest_a, rest_o, rest_n, "to")) {
			return this.identification(true, 2);
		}
		if (ErLexer.keyword(rest_a, rest_o, rest_n, "optionally to")) {
			return this.identification(false, 13);
		}
		if (((c == 46) && (next == 45)) || ((c == 45) && (next == 46))) {
			return this.identification(false, 2);
		}
		return ErToken();
	}

	ErToken blockRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		if (rest_n == 0) {
			matched[0] = false;
			return ErToken();
		}
		int t8920_p;
		if ((t8920_p = ErLexer.spaces(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t8920_p);
		}
		int t8921_p;
		if ((t8921_p = ErLexer.keyLength(this.text_a, this._text_o, this._text_n, this._at)) > 0) {
			return this.token(26, t8921_p, 0);
		}
		int t8922_p;
		if ((t8922_p = ErLexer.tildeWord(rest_a, rest_o, rest_n)) > 0) {
			return this.token(27, t8922_p, 0);
		}
		if (ErLexer.isAttributeWordStart(rest_a[rest_o])) {
			int length = 1;
			while ((length < rest_n) && ErLexer.isAttributeWordChar(rest_a[rest_o + length])) {
				length++;
			}
			return this.token(27, length, 0);
		}
		int t8923_s = rest_a[rest_o];
		if (t8923_s == 96) {
			this.push(2);
			return this.skip(1);
		} else if (t8923_s == 34) {
			int close = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o + 1, rest_n - 1, 34);
			if (close >= 0) {
				return this.token(28, close + 2, 0);
			}
		} else if (t8923_s == 125) {
			this.pop();
			return this.token(8, 1, 0);
		}
		return this.token(31, 1, 0);
	}

	ErToken styleRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		if (rest_n == 0) {
			matched[0] = false;
			return ErToken();
		}
		int c = rest_a[rest_o];
		if (c == 10) {
			int length = 1;
			while ((length < rest_n) && (rest_a[rest_o + length] == 10)) {
				length++;
			}
			this.pop();
			return this.token(3, length, 0);
		}
		int t8924_p;
		if ((t8924_p = ErLexer.spaces(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t8924_p);
		}
		if (c == 58) {
			return this.token(12, 1, 0);
		} else if (c == 44) {
			return this.token(10, 1, 0);
		} else if (c == 35) {
			return this.token(9, 1, 0);
		}
		int text = 0;
		while ((text < rest_n) && ErLexer.isStyleTextChar(rest_a[rest_o + text])) {
			text++;
		}
		if (text > 0) {
			return this.token(29, text, 0);
		}
		if (c == 59) {
			return this.token(30, 1, 0);
		}
		matched[0] = false;
		return ErToken();
	}

	int directionRule(Uint16List rest_a, int rest_o, int rest_n, Int32List direction) {
		direction[0] = 0;
		if (this._at > this._directionLineEnd) {
			this.findDirections();
		}
		for (direction[0] = 0; direction[0] < 4; direction[0] = (direction[0] + 1) & 0xFF) {
			if (this._directions[direction[0] * 2] >= this._at) {
				return this._directions[(direction[0] * 2) + 1] - this._at;
			}
		}
		return 0;
	}

	void findDirections() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		int lineLength = SearchValues.indexOfAny(rest_a, rest_o, rest_n, ErLexer.LineEnds);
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
			for (int at = CharSpan.lastIndexOfIgnoreCase(line_a, line_o, line_n, chars("direction"), 0, 9); at >= 0; at = CharSpan.lastIndexOfIgnoreCase(line_a, line_o, at, chars("direction"), 0, 9)) {
				int after = at + 9;
				int space = ErLexer.spaces(rest_a, rest_o + after, rest_n - after);
				if ((space > 0) && ErLexer.startsWith(rest_a, rest_o + (after + space), rest_n - (after + space), names_a[names_o + direction]!)) {
					int end = (after + space) + 2;
					this._directions[direction * 2] = this._at + at;
					this._directions[(direction * 2) + 1] = (this._at + end) + ErLexer.notAny(rest_a, rest_o + end, rest_n - end, 10);
					break;
				}
			}
		}
	}

	int accessibilityRule(Uint16List rest_a, int rest_o, int rest_n, Int32List kind) {
		kind[0] = 0;
		bool isTitle = ErLexer.startsWith(rest_a, rest_o, rest_n, "accTitle");
		if ((!isTitle) && (!ErLexer.startsWith(rest_a, rest_o, rest_n, "accDescr"))) {
			return 0;
		}
		int at = 8 + ErLexer.spaces(rest_a, rest_o + 8, rest_n - 8);
		if (at >= rest_n) {
			return 0;
		}
		if (rest_a[rest_o + at] == 58) {
			at++;
			at += ErLexer.spaces(rest_a, rest_o + at, rest_n - at);
			kind[0] = isTitle ? 32 : 34;
			this.push(isTitle ? 3 : 4);
			return at;
		}
		if ((!isTitle) && (rest_a[rest_o + at] == 123)) {
			at++;
			at += ErLexer.spaces(rest_a, rest_o + at, rest_n - at);
			this.push(5);
			return at;
		}
		return 0;
	}

	static int keyLength(Uint16List text_a, int text_o, int text_n, int at) {
		if ((at > 0) && ErLexer.isWordChar(text_a[text_o + (at - 1)])) {
			return 0;
		}
		Uint16List rest_a = text_a;
		int rest_o = text_o + at;
		int rest_n = text_n - at;
		int t8925_p = 0;
		if (((rest_n < 2) || ((rest_a[rest_o + 1] | 32) != 107)) || (!((((t8925_p = rest_a[rest_o] | 32) == 112) || (t8925_p == 102)) || (t8925_p == 117)))) {
			return 0;
		}
		return ((rest_n == 2) || (!ErLexer.isWordChar(rest_a[rest_o + 2]))) ? 2 : 0;
	}

	static int tildeWord(Uint16List rest_a, int rest_o, int rest_n) {
		int lineLength = SearchValues.indexOfAny(rest_a, rest_o, rest_n, ErLexer.LineEnds);
		Uint16List line_a = rest_a;
		int line_o = rest_o;
		int line_n = (lineLength < 0) ? rest_n : lineLength;
		int last = CharSpan.lastIndexOfCharSpanChar(line_a, line_o, line_n, 126);
		if (last <= 0) {
			return 0;
		}
		int word = 0;
		while ((word < rest_n) && (!PreambleParser.isSpace(rest_a[rest_o + word]))) {
			word++;
		}
		int t8926_s = math.min(word, last);
		if (SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, t8926_s, 126) < 0) {
			return 0;
		}
		int end = last + 1;
		while ((end < rest_n) && (!PreambleParser.isSpace(rest_a[rest_o + end]))) {
			end++;
		}
		return end;
	}

	ErToken cardinality(int cardinality, int length) {
		return this.token(20, length, cardinality & 0xFF);
	}

	ErToken identification(bool identifying, int length) {
		return this.token(21, length, identifying ? 1 : 0);
	}

	ErToken token(int kind, int length, int value) {
		ErToken token = ErToken.ofErTokenKindIntIntByte(kind, this._at, length, value);
		this._at += length;
		return token;
	}

	ErToken skip(int length) {
		this._at += length;
		return ErToken();
	}

	static bool keyword(Uint16List rest_a, int rest_o, int rest_n, String keyword) {
		return ErLexer.startsWith(rest_a, rest_o, rest_n, keyword) && ((rest_n == keyword.length) || (!ErLexer.isWordChar(rest_a[rest_o + keyword.length])));
	}

	static bool startsWith(Uint16List rest_a, int rest_o, int rest_n, String text) {
		return ((rest_n >= text.length) && ((rest_a[rest_o] >= 128) || ((rest_a[rest_o] | 32) == (text.codeUnitAt(0) | 32)))) && CharSpan.startsWithIgnoreCase(rest_a, rest_o, rest_n, chars(text), 0, text.length);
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

	static int digits(Uint16List rest_a, int rest_o, int rest_n) {
		int at = 0;
		while ((at < rest_n) && CharIsAscii.isAsciiDigit(rest_a[rest_o + at])) {
			at++;
		}
		return at;
	}

	static int unicodeText(Uint16List rest_a, int rest_o, int rest_n) {
		int at = 0;
		while ((at < rest_n) && ErLexer.isUnicodeTextChar(rest_a[rest_o + at])) {
			at++;
		}
		return at;
	}

	static bool isWordChar(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}

	static bool isUnicodeTextChar(int c) {
		return ((c >= 128) || ErLexer.isWordChar(c)) || (((c == 45) || (c == 42)) || (c == 46));
	}

	static bool isStyleTextChar(int c) {
		return ((c >= 128) || ErLexer.isWordChar(c)) || ((c == 45) || (c == 42));
	}

	static bool isAttributeWordStart(int c) {
		return ((c >= 192) || CharIsAscii.isAsciiLetter(c)) || ((c == 42) || (c == 95));
	}

	static bool isAttributeWordChar(int c) {
		return ((c >= 192) || CharIsAscii.isAsciiLetterOrDigit(c)) || (((((((((c == 45) || (c == 95)) || (c == 91)) || (c == 93)) || (c == 40)) || (c == 41)) || (c == 46)) || (c == 44)) || (c == 42));
	}
}
