// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassLexer {
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	late Int32List directions_a;
	int _directions_o = 0;
	int _directions_n = 0;
	PooledBytes _conditions = PooledBytes();
	int _at = 0;
	bool _done = false;
	int _directionLineStart = 0;
	int _directionLineEnd = 0;

	ClassLexer.ofCharSpanIntSpan(Uint16List text_a, int text_o, int text_n, Int32List directions_a, int directions_o, int directions_n) {
		this._directionLineEnd = -1;
		int t8007_o = text_o;
		int t8008_n = text_n;
		this.text_a = text_a;
		this._text_o = t8007_o;
		this._text_n = t8008_n;
		int t8009_o = directions_o;
		int t8010_n = directions_n;
		this.directions_a = directions_a;
		this._directions_o = t8009_o;
		this._directions_n = t8010_n;
		this._conditions = PooledBytes.ofInt(8);
		this._conditions.add(0);
	}

	ClassLexer();

	ClassLexer._copy(ClassLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this.directions_a = other.directions_a;
		this._directions_o = other._directions_o;
		this._directions_n = other._directions_n;
		this._conditions = other._conditions.copy();
		this._at = other._at;
		this._done = other._done;
		this._directionLineStart = other._directionLineStart;
		this._directionLineEnd = other._directionLineEnd;
	}

	ClassLexer copy() {
		return ClassLexer._copy(this);
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<ClassToken> tokens) {
		Int32List t8011_a = Int32List(8);
		ClassLexer lexer = ClassLexer.ofCharSpanIntSpan(text_a, text_o, text_n, t8011_a, 0, t8011_a.length);
		try {
			while (true) {
				ClassToken token = lexer.next();
				tokens.add(token);
				int t8013_p;
				if (((t8013_p = token.kind) == 0) || (t8013_p == 1)) {
					if (token.kind != 0) {
						tokens.add(ClassToken.ofClassTokenKindIntIntByte(0, text_n, 0, 0));
					}
					return;
				}
			}
		} finally {
			lexer._conditions.dispose();
		}
	}

	static bool readsAsName(String text) {
		return ClassLexer.readsAs(text, true);
	}

	static bool readsAsAlphaNum(String text) {
		return ClassLexer.readsAs(text, false);
	}

	static bool readsAsAlpha(String text) {
		return ((text.length > 0) && ClassLexer.readsAs(text, false)) && ClassLexer.isWordChar(text.codeUnitAt(0));
	}

	static bool readsAs(String text, bool name) {
		if (text.length == 0) {
			return false;
		}
		String line = "${text}\n";
		PooledList<ClassToken> tokens = PooledList<ClassToken>.ofInt(16);
		try {
			ClassLexer.lex(chars(line), 0, line.length, tokens);
			int span_p = tokens.asSpan();
			List<ClassToken?> span_a = tokens._items ?? (const <ClassToken?>[]);
			int span_o = span_p ~/ 67108864;
			int span_n = span_p % 67108864;
			int count = span_n - 3;
			if ((((count < 1) || ((!name) && (count != 1))) || (span_a[span_o + count]!.kind != 3)) || (span_a[span_o + count]!.start != text.length)) {
				return false;
			}
			int length = 0;
			for (int i = 0; i < count; i++) {
				ClassToken token = span_a[span_o + i]!;
				bool isDot = token.kind == 46;
				int t8015_p = 0;
				if (((token.start != length) || (isDot && (((i == 0) || (i == (count - 1))) || (span_a[span_o + (i - 1)]!.kind == 46)))) || ((!isDot) && (!((((t8015_p = token.kind) == 53) || (t8015_p == 45)) || (t8015_p == 57))))) {
					return false;
				}
				length = token.end;
			}
			return length == text.length;
		} finally {
			tokens.dispose();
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

	ClassToken next() {
		while (true) {
			if (this._done) {
				return ClassToken.ofClassTokenKindIntIntByte(0, this._text_n, 0, 0);
			}
			if (this._at >= this._text_n) {
				this._done = true;
			}
			int before = this._at;
			int condition = this.condition;
			int depth = this._conditions.count;
			List<bool> matched = List<bool>.filled(1, false);
			ClassToken token = this.rule(matched);
			if (!matched[0]) {
				return (this._at >= this._text_n) ? (ClassToken.ofClassTokenKindIntIntByte(0, this._text_n, 0, 0)) : (ClassToken.ofClassTokenKindIntIntByte(1, this._at, 0, 0));
			}
			if (!(token.kind == 0)) {
				return token;
			}
			if ((((this._at == before) && (this.condition == condition)) && (this._conditions.count == depth)) && (!this._done)) {
				return ClassToken.ofClassTokenKindIntIntByte(1, this._at, 0, 0);
			}
		}
	}

	ClassToken rule(List<bool> matched) {
		matched[0] = true;
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		int t8017_s = this.condition;
		if (t8017_s == 0) {
			return this.initialRule(rest_a, rest_o, rest_n, matched);
		} else if (t8017_s == 1) {
			if ((rest_n > 0) && (rest_a[rest_o] == 34)) {
				this.pop();
				return this.skip(1);
			}
			return this.token(14, ClassLexer.notAny(rest_a, rest_o, rest_n, 34));
		} else if (t8017_s == 4) {
			if ((rest_n > 0) && (rest_a[rest_o] == 40)) {
				int close = 1;
				while ((close < rest_n) && ClassLexer.isSpace(rest_a[rest_o + close])) {
					close++;
				}
				this.pop();
				if ((close < rest_n) && (rest_a[rest_o + close] == 41)) {
					return this.skip(close + 1);
				}
				this.push(5);
				return this.skip(1);
			}
			return this.token(12, ClassLexer.notAny(rest_a, rest_o, rest_n, 40));
		} else if (t8017_s == 5) {
			if ((rest_n > 0) && (rest_a[rest_o] == 41)) {
				this.pop();
				return this.skip(1);
			}
			return this.token(13, ClassLexer.notAny(rest_a, rest_o, rest_n, 41));
		} else if (t8017_s == 6) {
			this.pop();
			return this.token(7, ClassLexer.notAny(rest_a, rest_o, rest_n, 10));
		} else if (t8017_s == 7) {
			this.pop();
			return this.token(9, ClassLexer.notAny(rest_a, rest_o, rest_n, 10));
		} else if (t8017_s == 8) {
			if ((rest_n > 0) && (rest_a[rest_o] == 125)) {
				this.pop();
				return this.skip(1);
			}
			return this.token(10, ClassLexer.notAny(rest_a, rest_o, rest_n, 125));
		} else if (t8017_s == 10) {
			return this.classBodyRule(rest_a, rest_o, rest_n);
		} else {
			return this.stateRule(rest_a, rest_o, rest_n, matched);
		}
	}

	ClassToken initialRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		Int32List direction = Int32List(1);
		Int32List length = Int32List(1);
		if (this.directionRule(direction, length)) {
			return ClassToken.ofClassTokenKindIntIntByte(5, this.advance(length[0]), length[0], direction[0]);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("%%"), 0, 2)) {
			int end = ClassLexer.notAny(rest_a, rest_o, rest_n, 10);
			int t8018_p;
			while ((end < rest_n) && (((t8018_p = rest_a[rest_o + end]) == 13) || (t8018_p == 10))) {
				end++;
			}
			return this.skip(end);
		}
		int t8019_p;
		if ((t8019_p = ClassLexer.accessibilityKeyword(rest_a, rest_o, rest_n, "accTitle", 58)) > 0) {
			this.push(6);
			return this.token(6, t8019_p);
		}
		int t8020_p;
		if ((t8020_p = ClassLexer.accessibilityKeyword(rest_a, rest_o, rest_n, "accDescr", 58)) > 0) {
			this.push(7);
			return this.token(8, t8020_p);
		}
		int t8021_p;
		if ((t8021_p = ClassLexer.accessibilityKeyword(rest_a, rest_o, rest_n, "accDescr", 123)) > 0) {
			this.push(8);
			return this.skip(t8021_p);
		}
		int t8022_p;
		if ((t8022_p = ClassLexer.newlineRule(rest_a, rest_o, rest_n)) > 0) {
			return this.token(3, t8022_p);
		}
		int t8023_p;
		if ((t8023_p = ClassLexer.spaces(rest_a, rest_o, rest_n)) > 0) {
			return this.skip(t8023_p);
		}
		if (ClassLexer.keyword(rest_a, rest_o, rest_n, "classDiagram-v2")) {
			return this.token(4, 15);
		}
		if (ClassLexer.keyword(rest_a, rest_o, rest_n, "classDiagram")) {
			return this.token(4, 12);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[*]"), 0, 3)) {
			return this.token(11, 3);
		}
		int t8024_p = 0;
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("call"), 0, 4) && ((t8024_p = ClassLexer.spaces(rest_a, rest_o + 4, rest_n - 4)) > 0)) {
			this.push(4);
			return this.skip(4 + t8024_p);
		}
		if ((rest_n > 0) && (rest_a[rest_o] == 34)) {
			this.push(1);
			return this.skip(1);
		}
		if (ClassLexer.keyword(rest_a, rest_o, rest_n, "style")) {
			return this.token(15, 5);
		}
		if (ClassLexer.keyword(rest_a, rest_o, rest_n, "classDef")) {
			return this.token(16, 8);
		}
		if (ClassLexer.keyword(rest_a, rest_o, rest_n, "namespace")) {
			this.push(11);
			return this.token(17, 9);
		}
		if (ClassLexer.keyword(rest_a, rest_o, rest_n, "class")) {
			this.push(9);
			return this.token(21, 5);
		}
		return this.commonRule(rest_a, rest_o, rest_n, 0, matched);
	}

	ClassToken stateRule(Uint16List rest_a, int rest_o, int rest_n, List<bool> matched) {
		matched[0] = true;
		int condition = this.condition;
		if ((rest_n > 0) && (rest_a[rest_o] == 34)) {
			this.push(1);
			return this.skip(1);
		}
		if (condition == 11) {
			if (ClassLexer.keyword(rest_a, rest_o, rest_n, "namespace")) {
				this.push(11);
				return this.token(17, 9);
			}
			int t8025_p;
			if ((t8025_p = ClassLexer.newlineRule(rest_a, rest_o, rest_n)) > 0) {
				this.pop();
				return this.token(3, t8025_p);
			}
			int t8026_p;
			if ((t8026_p = ClassLexer.spaces(rest_a, rest_o, rest_n)) > 0) {
				return this.skip(t8026_p);
			}
			if ((rest_n > 0) && (rest_a[rest_o] == 123)) {
				this.push(12);
				return this.token(18, 1);
			}
			if ((rest_n > 0) && (rest_a[rest_o] == 125)) {
				this.pop();
				return this.skip(0);
			}
		} else if (condition == 12) {
			if (ClassLexer.keyword(rest_a, rest_o, rest_n, "namespace")) {
				this.push(11);
				return this.token(17, 9);
			}
			if ((rest_n > 0) && (rest_a[rest_o] == 125)) {
				this.pop();
				return this.token(19, 1);
			}
			if (rest_n == 0) {
				return this.token(20, 0);
			}
			int t8027_p;
			if ((t8027_p = ClassLexer.newlineRule(rest_a, rest_o, rest_n)) > 0) {
				return this.token(3, t8027_p);
			}
			int t8028_p;
			if ((t8028_p = ClassLexer.spaces(rest_a, rest_o, rest_n)) > 0) {
				return this.skip(t8028_p);
			}
			if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[*]"), 0, 3)) {
				return this.token(11, 3);
			}
			if (ClassLexer.keyword(rest_a, rest_o, rest_n, "class")) {
				this.push(9);
				return this.token(21, 5);
			}
		} else if (condition == 9) {
			int t8029_p;
			if ((t8029_p = ClassLexer.newlineRule(rest_a, rest_o, rest_n)) > 0) {
				this.pop();
				return this.token(3, t8029_p);
			}
			int t8030_p;
			if ((t8030_p = ClassLexer.spaces(rest_a, rest_o, rest_n)) > 0) {
				return this.skip(t8030_p);
			}
			if ((rest_n > 0) && (rest_a[rest_o] == 125)) {
				this.pop();
				this.pop();
				return this.token(19, 1);
			}
			if ((rest_n > 0) && (rest_a[rest_o] == 123)) {
				this.push(10);
				return this.token(18, 1);
			}
		}
		return this.commonRule(rest_a, rest_o, rest_n, condition, matched);
	}

	ClassToken classBodyRule(Uint16List rest_a, int rest_o, int rest_n) {
		if (rest_n == 0) {
			return this.token(20, 0);
		}
		int t8031_s = rest_a[rest_o];
		if (t8031_s == 34) {
			this.push(1);
			return this.skip(1);
		} else if (t8031_s == 125) {
			this.pop();
			return this.token(19, 1);
		} else if (t8031_s == 123) {
			return this.token(22, 1);
		} else if (t8031_s == 10) {
			return this.skip(1);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("[*]"), 0, 3)) {
			return this.token(11, 3);
		}
		int length = CharSpan.indexOfAnyCharSpanCharCharChar(rest_a, rest_o, rest_n, 123, 125, 10);
		return this.token(23, (length < 0) ? rest_n : length);
	}

	ClassToken commonRule(Uint16List rest_a, int rest_o, int rest_n, int condition, List<bool> matched) {
		matched[0] = true;
		if (ClassLexer.keyword(rest_a, rest_o, rest_n, "cssClass")) {
			return this.token(24, 8);
		}
		if (ClassLexer.keyword(rest_a, rest_o, rest_n, "callback")) {
			return this.token(25, 8);
		}
		if (ClassLexer.keyword(rest_a, rest_o, rest_n, "link")) {
			return this.token(26, 4);
		}
		if (ClassLexer.keyword(rest_a, rest_o, rest_n, "click")) {
			return this.token(27, 5);
		}
		if (ClassLexer.keyword(rest_a, rest_o, rest_n, "note for")) {
			return this.token(28, 8);
		}
		if (ClassLexer.keyword(rest_a, rest_o, rest_n, "note")) {
			return this.token(29, 4);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("<<"), 0, 2)) {
			return this.token(30, 2);
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(">>"), 0, 2)) {
			return this.token(31, 2);
		}
		if (ClassLexer.keyword(rest_a, rest_o, rest_n, "href")) {
			return this.token(32, 4);
		}
		if (condition == 3) {
			if ((rest_n > 0) && (rest_a[rest_o] == 126)) {
				this.pop();
				return this.skip(1);
			}
			return this.token(33, ClassLexer.notAny(rest_a, rest_o, rest_n, 126));
		}
		if ((rest_n > 0) && (rest_a[rest_o] == 126)) {
			this.push(3);
			return this.skip(1);
		}
		if (condition == 2) {
			if ((rest_n > 0) && (rest_a[rest_o] == 96)) {
				this.pop();
				return this.skip(1);
			}
			int t8032_p;
			if ((t8032_p = ClassLexer.notAny(rest_a, rest_o, rest_n, 96)) > 0) {
				return this.token(34, t8032_p);
			}
		}
		if ((rest_n > 0) && (rest_a[rest_o] == 96)) {
			this.push(2);
			return this.skip(1);
		}
		if (((ClassLexer.keyword(rest_a, rest_o, rest_n, "_self") || ClassLexer.keyword(rest_a, rest_o, rest_n, "_blank")) || ClassLexer.keyword(rest_a, rest_o, rest_n, "_parent")) || ClassLexer.keyword(rest_a, rest_o, rest_n, "_top")) {
			return this.token(35, ClassLexer.wordLength(rest_a, rest_o, rest_n));
		}
		if (rest_n == 0) {
			return this.token(2, 0);
		}
		int next = (rest_n > 1) ? rest_a[rest_o + 1] : 0;
		int t8033_s = rest_a[rest_o];
		if ((t8033_s == 60) && (next == 124)) {
			return this.token(36, 2);
		} else if ((t8033_s == 124) && (next == 62)) {
			return this.token(36, 2);
		} else if (t8033_s == 62) {
			return this.token(37, 1);
		} else if (t8033_s == 60) {
			return this.token(37, 1);
		} else if (t8033_s == 42) {
			return this.token(38, 1);
		} else if ((t8033_s == 111) && ((rest_n == 1) || (!ClassLexer.isWordChar(next)))) {
			return this.token(39, 1);
		} else if ((t8033_s == 40) && (next == 41)) {
			return this.token(40, 2);
		} else if ((t8033_s == 45) && (next == 45)) {
			return this.token(41, 2);
		} else if ((t8033_s == 46) && (next == 46)) {
			return this.token(42, 2);
		} else if (t8033_s == 58) {
			int label = 1;
			int t8034_p;
			while ((label < rest_n) && (!((((t8034_p = rest_a[rest_o + label]) == 58) || (t8034_p == 10)) || (t8034_p == 59)))) {
				label++;
			}
			if (label > 1) {
				return this.token(43, label);
			}
			if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(":::"), 0, 3)) {
				return this.token(44, 3);
			}
			if (condition == 0) {
				return this.token(48, 1);
			}
		} else if (t8033_s == 45) {
			return this.token(45, 1);
		} else if (t8033_s == 46) {
			return this.token(46, 1);
		} else if (t8033_s == 43) {
			return this.token(47, 1);
		} else if ((t8033_s == 44) && (condition == 0)) {
			return this.token(49, 1);
		} else if ((t8033_s == 35) && (condition == 0)) {
			return this.token(50, 1);
		} else if (t8033_s == 37) {
			return this.token(51, 1);
		} else if (t8033_s == 61) {
			return this.token(52, 1);
		} else if (t8033_s == 91) {
			return this.token(54, 1);
		} else if (t8033_s == 93) {
			return this.token(55, 1);
		}
		int t8035_p;
		if ((t8035_p = ClassLexer.wordLength(rest_a, rest_o, rest_n)) > 0) {
			return this.token(53, t8035_p);
		}
		int t8036_s = rest_a[rest_o];
		if ((((((((((((((((t8036_s == 33) || (t8036_s == 34)) || (t8036_s == 35)) || (t8036_s == 36)) || (t8036_s == 37)) || (t8036_s == 38)) || (t8036_s == 39)) || (t8036_s == 42)) || (t8036_s == 43)) || (t8036_s == 44)) || (t8036_s == 45)) || (t8036_s == 46)) || (t8036_s == 96)) || (t8036_s == 63)) || (t8036_s == 92)) || (t8036_s == 47)) {
			return this.token(56, 1);
		}
		if (ClassLexer.isUnicodeText(rest_a[rest_o])) {
			return this.token(57, 1);
		}
		if (ClassLexer.isSpace(rest_a[rest_o])) {
			return this.token(58, 1);
		}
		matched[0] = false;
		return ClassToken();
	}

	bool directionRule(Int32List direction, Int32List length) {
		if ((this._at < this._directionLineStart) || (this._at > this._directionLineEnd)) {
			this.findDirections();
		}
		for (direction[0] = 0; direction[0] < 4; direction[0] = (direction[0] + 1) & 0xFF) {
			if (this.directions_a[this._directions_o + (direction[0] * 2)] >= this._at) {
				length[0] = this.directions_a[this._directions_o + ((direction[0] * 2) + 1)] - this._at;
				return true;
			}
		}
		length[0] = 0;
		return false;
	}

	void findDirections() {
		int lineEnd = this._at;
		while ((lineEnd < this._text_n) && (!ClassLexer.isLineTerminator(this.text_a[this._text_o + lineEnd]))) {
			lineEnd++;
		}
		this._directionLineStart = this._at;
		this._directionLineEnd = lineEnd;
		for (int direction = 0; direction < 4; direction++) {
			int t8037_s;
			String name = ((t8037_s = direction) == 0) ? "TB" : ((t8037_s == 1) ? "BT" : ((t8037_s == 2) ? "RL" : "LR"));
			this.directions_a[this._directions_o + (direction * 2)] = -1;
			Uint16List search_a = this.text_a;
			int search_o = this._text_o + this._at;
			int search_n = lineEnd - this._at;
			int at;
			while ((at = CharSpan.lastIndexOfCharSpanCharSpan(search_a, search_o, search_n, chars("direction"), 0, 9)) >= 0) {
				int after = (this._at + at) + 9;
				int spaces = ClassLexer.spaces(this.text_a, this._text_o + after, this._text_n - after);
				if ((spaces > 0) && CharSpan.startsWithCharSpanCharSpan(this.text_a, this._text_o + (after + spaces), this._text_n - (after + spaces), chars(name), 0, name.length)) {
					int end = (after + spaces) + 2;
					this.directions_a[this._directions_o + (direction * 2)] = this._at + at;
					this.directions_a[this._directions_o + ((direction * 2) + 1)] = end + ClassLexer.notAny(this.text_a, this._text_o + end, this._text_n - end, 10);
					break;
				}
				int t8038_o = search_o;
				int t8039_n = at;
				search_a = search_a;
				search_o = t8038_o;
				search_n = t8039_n;
			}
		}
	}

	static int accessibilityKeyword(Uint16List rest_a, int rest_o, int rest_n, String keyword, int mark) {
		if (!CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(keyword), 0, keyword.length)) {
			return 0;
		}
		int at = keyword.length + ClassLexer.spaces(rest_a, rest_o + keyword.length, rest_n - keyword.length);
		if ((at >= rest_n) || (rest_a[rest_o + at] != mark)) {
			return 0;
		}
		at++;
		return at + ClassLexer.spaces(rest_a, rest_o + at, rest_n - at);
	}

	static int newlineRule(Uint16List rest_a, int rest_o, int rest_n) {
		int spaces = ClassLexer.spaces(rest_a, rest_o, rest_n);
		int lastFeed = CharSpan.lastIndexOfCharSpanChar(rest_a, rest_o, spaces, 10);
		return (lastFeed < 0) ? 0 : (lastFeed + 1);
	}

	static bool keyword(Uint16List rest_a, int rest_o, int rest_n, String keyword) {
		return CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars(keyword), 0, keyword.length) && ((rest_n == keyword.length) || (!ClassLexer.isWordChar(rest_a[rest_o + keyword.length])));
	}

	static int spaces(Uint16List text_a, int text_o, int text_n) {
		int at = 0;
		while ((at < text_n) && ClassLexer.isSpace(text_a[text_o + at])) {
			at++;
		}
		return at;
	}

	static int wordLength(Uint16List text_a, int text_o, int text_n) {
		int at = 0;
		while ((at < text_n) && ClassLexer.isWordChar(text_a[text_o + at])) {
			at++;
		}
		return at;
	}

	static int notAny(Uint16List text_a, int text_o, int text_n, int value) {
		int at = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, value);
		return (at < 0) ? text_n : at;
	}

	int advance(int length) {
		int start = this._at;
		this._at += length;
		return start;
	}

	ClassToken token(int kind, int length) {
		return ClassToken.ofClassTokenKindIntIntByte(kind, this.advance(length), length, 0);
	}

	ClassToken skip(int length) {
		this._at += length;
		return ClassToken.ofClassTokenKindIntIntByte(0, this._at, 0, 0);
	}

	static bool isLineTerminator(int c) {
		return (((c == 10) || (c == 13)) || (c == 8232)) || (c == 8233);
	}

	static bool isSpace(int c) {
		return PreambleParser.isSpace(c);
	}

	static bool isWordChar(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}

	static bool isUnicodeText(int c) {
		int low = 0;
		int high = ("\u00aa\u00aa\u00b5\u00b5\u00ba\u00ba\u00c0\u00d6\u00d8\u00f6\u00f8\u02c1\u02c6\u02d1\u02e0\u02e4\u02ec\u02ec\u02ee\u02ee\u0370\u0374\u0376\u0376\u0377\u0377\u037a\u037d\u0386\u0386\u0388\u038a\u038c\u038c\u038e\u03a1\u03a3\u03f5\u03f7\u0481\u048a\u0527\u0531\u0556\u0559\u0559\u0561\u0587\u05d0\u05ea\u05f0\u05f2\u0620\u064a\u066e\u066e\u066f\u066f\u0671\u06d3\u06d5\u06d5\u06e5\u06e5\u06e6\u06e6\u06ee\u06ee\u06ef\u06ef\u06fa\u06fc\u06ff\u06ff\u0710\u0710\u0712\u072f\u074d\u07a5\u07b1\u07b1\u07ca\u07ea\u07f4\u07f4\u07f5\u07f5\u07fa\u07fa\u0800\u0815\u081a\u081a\u0824\u0824\u0828\u0828\u0840\u0858\u08a0\u08a0\u08a2\u08ac\u0904\u0939\u093d\u093d\u0950\u0950\u0958\u0961\u0971\u0977\u0979\u097f\u0985\u098c\u098f\u098f\u0990\u0990\u0993\u09a8\u09aa\u09b0\u09b2\u09b2\u09b6\u09b9\u09bd\u09bd\u09ce\u09ce\u09dc\u09dc\u09dd\u09dd\u09df\u09e1\u09f0\u09f0\u09f1\u09f1\u0a05\u0a0a\u0a0f\u0a0f\u0a10\u0a10\u0a13\u0a28\u0a2a\u0a30\u0a32\u0a32\u0a33\u0a33\u0a35\u0a35\u0a36\u0a36\u0a38\u0a38\u0a39\u0a39\u0a59\u0a5c\u0a5e\u0a5e\u0a72\u0a74\u0a85\u0a8d\u0a8f\u0a91\u0a93\u0aa8\u0aaa\u0ab0\u0ab2\u0ab2\u0ab3\u0ab3\u0ab5\u0ab9\u0abd\u0abd\u0ad0\u0ad0\u0ae0\u0ae0\u0ae1\u0ae1\u0b05\u0b0c\u0b0f\u0b0f\u0b10\u0b10\u0b13\u0b28\u0b2a\u0b30\u0b32\u0b32\u0b33\u0b33\u0b35\u0b39\u0b3d\u0b3d\u0b5c\u0b5c\u0b5d\u0b5d\u0b5f\u0b61\u0b71\u0b71\u0b83\u0b83\u0b85\u0b8a\u0b8e\u0b90\u0b92\u0b95\u0b99\u0b99\u0b9a\u0b9a\u0b9c\u0b9c\u0b9e\u0b9e\u0b9f\u0b9f\u0ba3\u0ba3\u0ba4\u0ba4\u0ba8\u0baa\u0bae\u0bb9\u0bd0\u0bd0\u0c05\u0c0c\u0c0e\u0c10\u0c12\u0c28\u0c2a\u0c33\u0c35\u0c39\u0c3d\u0c3d\u0c58\u0c58\u0c59\u0c59\u0c60\u0c60\u0c61\u0c61\u0c85\u0c8c\u0c8e\u0c90\u0c92\u0ca8\u0caa\u0cb3\u0cb5\u0cb9\u0cbd\u0cbd\u0cde\u0cde\u0ce0\u0ce0\u0ce1\u0ce1\u0cf1\u0cf1\u0cf2\u0cf2\u0d05\u0d0c\u0d0e\u0d10\u0d12\u0d3a\u0d3d\u0d3d\u0d4e\u0d4e\u0d60\u0d60\u0d61\u0d61\u0d7a\u0d7f\u0d85\u0d96\u0d9a\u0db1\u0db3\u0dbb\u0dbd\u0dbd\u0dc0\u0dc6\u0e01\u0e30\u0e32\u0e32\u0e33\u0e33\u0e40\u0e46\u0e81\u0e81\u0e82\u0e82\u0e84\u0e84\u0e87\u0e87\u0e88\u0e88\u0e8a\u0e8a\u0e8d\u0e8d\u0e94\u0e97\u0e99\u0e9f\u0ea1\u0ea3\u0ea5\u0ea5\u0ea7\u0ea7\u0eaa\u0eaa\u0eab\u0eab\u0ead\u0eb0\u0eb2\u0eb2\u0eb3\u0eb3\u0ebd\u0ebd\u0ec0\u0ec4\u0ec6\u0ec6\u0edc\u0edf\u0f00\u0f00\u0f40\u0f47\u0f49\u0f6c\u0f88\u0f8c\u1000\u102a\u103f\u103f\u1050\u1055\u105a\u105d\u1061\u1061\u1065\u1065\u1066\u1066\u106e\u1070\u1075\u1081\u108e\u108e\u10a0\u10c5\u10c7\u10c7\u10cd\u10cd\u10d0\u10fa\u10fc\u1248\u124a\u124d\u1250\u1256\u1258\u1258\u125a\u125d\u1260\u1288\u128a\u128d\u1290\u12b0\u12b2\u12b5\u12b8\u12be\u12c0\u12c0\u12c2\u12c5\u12c8\u12d6\u12d8\u1310\u1312\u1315\u1318\u135a\u1380\u138f\u13a0\u13f4\u1401\u166c\u166f\u167f\u1681\u169a\u16a0\u16ea\u1700\u170c\u170e\u1711\u1720\u1731\u1740\u1751\u1760\u176c\u176e\u1770\u1780\u17b3\u17d7\u17d7\u17dc\u17dc\u1820\u1877\u1880\u18a8\u18aa\u18aa\u18b0\u18f5\u1900\u191c\u1950\u196d\u1970\u1974\u1980\u19ab\u19c1\u19c7\u1a00\u1a16\u1a20\u1a54\u1aa7\u1aa7\u1b05\u1b33\u1b45\u1b4b\u1b83\u1ba0\u1bae\u1bae\u1baf\u1baf\u1bba\u1be5\u1c00\u1c23\u1c4d\u1c4f\u1c5a\u1c7d\u1ce9\u1cec\u1cee\u1cf1\u1cf5\u1cf5\u1cf6\u1cf6\u1d00\u1dbf\u1e00\u1f15\u1f18\u1f1d\u1f20\u1f45\u1f48\u1f4d\u1f50\u1f57\u1f59\u1f59\u1f5b\u1f5b\u1f5d\u1f5d\u1f5f\u1f7d\u1f80\u1fb4\u1fb6\u1fbc\u1fbe\u1fbe\u1fc2\u1fc4\u1fc6\u1fcc\u1fd0\u1fd3\u1fd6\u1fdb\u1fe0\u1fec\u1ff2\u1ff4\u1ff6\u1ffc\u2071\u2071\u207f\u207f\u2090\u209c\u2102\u2102\u2107\u2107\u210a\u2113\u2115\u2115\u2119\u211d\u2124\u2124\u2126\u2126\u2128\u2128\u212a\u212d\u212f\u2139\u213c\u213f\u2145\u2149\u214e\u214e\u2183\u2183\u2184\u2184\u2c00\u2c2e\u2c30\u2c5e\u2c60\u2ce4\u2ceb\u2cee\u2cf2\u2cf2\u2cf3\u2cf3\u2d00\u2d25\u2d27\u2d27\u2d2d\u2d2d\u2d30\u2d67\u2d6f\u2d6f\u2d80\u2d96\u2da0\u2da6\u2da8\u2dae\u2db0\u2db6\u2db8\u2dbe\u2dc0\u2dc6\u2dc8\u2dce\u2dd0\u2dd6\u2dd8\u2dde\u2e2f\u2e2f\u3005\u3005\u3006\u3006\u3031\u3035\u303b\u303b\u303c\u303c\u3041\u3096\u309d\u309f\u30a1\u30fa\u30fc\u30ff\u3105\u312d\u3131\u318e\u31a0\u31ba\u31f0\u31ff\u3400\u4db5\u4e00\u9fcc\ua000\ua48c\ua4d0\ua4fd\ua500\ua60c\ua610\ua61f\ua62a\ua62a\ua62b\ua62b\ua640\ua66e\ua67f\ua697\ua6a0\ua6e5\ua717\ua71f\ua722\ua788\ua78b\ua78e\ua790\ua793\ua7a0\ua7aa\ua7f8\ua801\ua803\ua805\ua807\ua80a\ua80c\ua822\ua840\ua873\ua882\ua8b3\ua8f2\ua8f7\ua8fb\ua8fb\ua90a\ua925\ua930\ua946\ua960\ua97c\ua984\ua9b2\ua9cf\ua9cf\uaa00\uaa28\uaa40\uaa42\uaa44\uaa4b\uaa60\uaa76\uaa7a\uaa7a\uaa80\uaaaf\uaab1\uaab1\uaab5\uaab5\uaab6\uaab6\uaab9\uaabd\uaac0\uaac0\uaac2\uaac2\uaadb\uaadd\uaae0\uaaea\uaaf2\uaaf4\uab01\uab06\uab09\uab0e\uab11\uab16\uab20\uab26\uab28\uab2e\uabc0\uabe2\uac00\ud7a3\ud7b0\ud7c6\ud7cb\ud7fb\uf900\ufa6d\ufa70\ufad9\ufb00\ufb06\ufb13\ufb17\ufb1d\ufb1d\ufb1f\ufb28\ufb2a\ufb36\ufb38\ufb3c\ufb3e\ufb3e\ufb40\ufb40\ufb41\ufb41\ufb43\ufb43\ufb44\ufb44\ufb46\ufbb1\ufbd3\ufd3d\ufd50\ufd8f\ufd92\ufdc7\ufdf0\ufdfb\ufe70\ufe74\ufe76\ufefc\uff21\uff3a\uff41\uff5a\uff66\uffbe\uffc2\uffc7\uffca\uffcf\uffd2\uffd7\uffda\uffdc".length ~/ 2) - 1;
		while (low <= high) {
			int middle = (low + high) ~/ 2;
			if (c < "\u00aa\u00aa\u00b5\u00b5\u00ba\u00ba\u00c0\u00d6\u00d8\u00f6\u00f8\u02c1\u02c6\u02d1\u02e0\u02e4\u02ec\u02ec\u02ee\u02ee\u0370\u0374\u0376\u0376\u0377\u0377\u037a\u037d\u0386\u0386\u0388\u038a\u038c\u038c\u038e\u03a1\u03a3\u03f5\u03f7\u0481\u048a\u0527\u0531\u0556\u0559\u0559\u0561\u0587\u05d0\u05ea\u05f0\u05f2\u0620\u064a\u066e\u066e\u066f\u066f\u0671\u06d3\u06d5\u06d5\u06e5\u06e5\u06e6\u06e6\u06ee\u06ee\u06ef\u06ef\u06fa\u06fc\u06ff\u06ff\u0710\u0710\u0712\u072f\u074d\u07a5\u07b1\u07b1\u07ca\u07ea\u07f4\u07f4\u07f5\u07f5\u07fa\u07fa\u0800\u0815\u081a\u081a\u0824\u0824\u0828\u0828\u0840\u0858\u08a0\u08a0\u08a2\u08ac\u0904\u0939\u093d\u093d\u0950\u0950\u0958\u0961\u0971\u0977\u0979\u097f\u0985\u098c\u098f\u098f\u0990\u0990\u0993\u09a8\u09aa\u09b0\u09b2\u09b2\u09b6\u09b9\u09bd\u09bd\u09ce\u09ce\u09dc\u09dc\u09dd\u09dd\u09df\u09e1\u09f0\u09f0\u09f1\u09f1\u0a05\u0a0a\u0a0f\u0a0f\u0a10\u0a10\u0a13\u0a28\u0a2a\u0a30\u0a32\u0a32\u0a33\u0a33\u0a35\u0a35\u0a36\u0a36\u0a38\u0a38\u0a39\u0a39\u0a59\u0a5c\u0a5e\u0a5e\u0a72\u0a74\u0a85\u0a8d\u0a8f\u0a91\u0a93\u0aa8\u0aaa\u0ab0\u0ab2\u0ab2\u0ab3\u0ab3\u0ab5\u0ab9\u0abd\u0abd\u0ad0\u0ad0\u0ae0\u0ae0\u0ae1\u0ae1\u0b05\u0b0c\u0b0f\u0b0f\u0b10\u0b10\u0b13\u0b28\u0b2a\u0b30\u0b32\u0b32\u0b33\u0b33\u0b35\u0b39\u0b3d\u0b3d\u0b5c\u0b5c\u0b5d\u0b5d\u0b5f\u0b61\u0b71\u0b71\u0b83\u0b83\u0b85\u0b8a\u0b8e\u0b90\u0b92\u0b95\u0b99\u0b99\u0b9a\u0b9a\u0b9c\u0b9c\u0b9e\u0b9e\u0b9f\u0b9f\u0ba3\u0ba3\u0ba4\u0ba4\u0ba8\u0baa\u0bae\u0bb9\u0bd0\u0bd0\u0c05\u0c0c\u0c0e\u0c10\u0c12\u0c28\u0c2a\u0c33\u0c35\u0c39\u0c3d\u0c3d\u0c58\u0c58\u0c59\u0c59\u0c60\u0c60\u0c61\u0c61\u0c85\u0c8c\u0c8e\u0c90\u0c92\u0ca8\u0caa\u0cb3\u0cb5\u0cb9\u0cbd\u0cbd\u0cde\u0cde\u0ce0\u0ce0\u0ce1\u0ce1\u0cf1\u0cf1\u0cf2\u0cf2\u0d05\u0d0c\u0d0e\u0d10\u0d12\u0d3a\u0d3d\u0d3d\u0d4e\u0d4e\u0d60\u0d60\u0d61\u0d61\u0d7a\u0d7f\u0d85\u0d96\u0d9a\u0db1\u0db3\u0dbb\u0dbd\u0dbd\u0dc0\u0dc6\u0e01\u0e30\u0e32\u0e32\u0e33\u0e33\u0e40\u0e46\u0e81\u0e81\u0e82\u0e82\u0e84\u0e84\u0e87\u0e87\u0e88\u0e88\u0e8a\u0e8a\u0e8d\u0e8d\u0e94\u0e97\u0e99\u0e9f\u0ea1\u0ea3\u0ea5\u0ea5\u0ea7\u0ea7\u0eaa\u0eaa\u0eab\u0eab\u0ead\u0eb0\u0eb2\u0eb2\u0eb3\u0eb3\u0ebd\u0ebd\u0ec0\u0ec4\u0ec6\u0ec6\u0edc\u0edf\u0f00\u0f00\u0f40\u0f47\u0f49\u0f6c\u0f88\u0f8c\u1000\u102a\u103f\u103f\u1050\u1055\u105a\u105d\u1061\u1061\u1065\u1065\u1066\u1066\u106e\u1070\u1075\u1081\u108e\u108e\u10a0\u10c5\u10c7\u10c7\u10cd\u10cd\u10d0\u10fa\u10fc\u1248\u124a\u124d\u1250\u1256\u1258\u1258\u125a\u125d\u1260\u1288\u128a\u128d\u1290\u12b0\u12b2\u12b5\u12b8\u12be\u12c0\u12c0\u12c2\u12c5\u12c8\u12d6\u12d8\u1310\u1312\u1315\u1318\u135a\u1380\u138f\u13a0\u13f4\u1401\u166c\u166f\u167f\u1681\u169a\u16a0\u16ea\u1700\u170c\u170e\u1711\u1720\u1731\u1740\u1751\u1760\u176c\u176e\u1770\u1780\u17b3\u17d7\u17d7\u17dc\u17dc\u1820\u1877\u1880\u18a8\u18aa\u18aa\u18b0\u18f5\u1900\u191c\u1950\u196d\u1970\u1974\u1980\u19ab\u19c1\u19c7\u1a00\u1a16\u1a20\u1a54\u1aa7\u1aa7\u1b05\u1b33\u1b45\u1b4b\u1b83\u1ba0\u1bae\u1bae\u1baf\u1baf\u1bba\u1be5\u1c00\u1c23\u1c4d\u1c4f\u1c5a\u1c7d\u1ce9\u1cec\u1cee\u1cf1\u1cf5\u1cf5\u1cf6\u1cf6\u1d00\u1dbf\u1e00\u1f15\u1f18\u1f1d\u1f20\u1f45\u1f48\u1f4d\u1f50\u1f57\u1f59\u1f59\u1f5b\u1f5b\u1f5d\u1f5d\u1f5f\u1f7d\u1f80\u1fb4\u1fb6\u1fbc\u1fbe\u1fbe\u1fc2\u1fc4\u1fc6\u1fcc\u1fd0\u1fd3\u1fd6\u1fdb\u1fe0\u1fec\u1ff2\u1ff4\u1ff6\u1ffc\u2071\u2071\u207f\u207f\u2090\u209c\u2102\u2102\u2107\u2107\u210a\u2113\u2115\u2115\u2119\u211d\u2124\u2124\u2126\u2126\u2128\u2128\u212a\u212d\u212f\u2139\u213c\u213f\u2145\u2149\u214e\u214e\u2183\u2183\u2184\u2184\u2c00\u2c2e\u2c30\u2c5e\u2c60\u2ce4\u2ceb\u2cee\u2cf2\u2cf2\u2cf3\u2cf3\u2d00\u2d25\u2d27\u2d27\u2d2d\u2d2d\u2d30\u2d67\u2d6f\u2d6f\u2d80\u2d96\u2da0\u2da6\u2da8\u2dae\u2db0\u2db6\u2db8\u2dbe\u2dc0\u2dc6\u2dc8\u2dce\u2dd0\u2dd6\u2dd8\u2dde\u2e2f\u2e2f\u3005\u3005\u3006\u3006\u3031\u3035\u303b\u303b\u303c\u303c\u3041\u3096\u309d\u309f\u30a1\u30fa\u30fc\u30ff\u3105\u312d\u3131\u318e\u31a0\u31ba\u31f0\u31ff\u3400\u4db5\u4e00\u9fcc\ua000\ua48c\ua4d0\ua4fd\ua500\ua60c\ua610\ua61f\ua62a\ua62a\ua62b\ua62b\ua640\ua66e\ua67f\ua697\ua6a0\ua6e5\ua717\ua71f\ua722\ua788\ua78b\ua78e\ua790\ua793\ua7a0\ua7aa\ua7f8\ua801\ua803\ua805\ua807\ua80a\ua80c\ua822\ua840\ua873\ua882\ua8b3\ua8f2\ua8f7\ua8fb\ua8fb\ua90a\ua925\ua930\ua946\ua960\ua97c\ua984\ua9b2\ua9cf\ua9cf\uaa00\uaa28\uaa40\uaa42\uaa44\uaa4b\uaa60\uaa76\uaa7a\uaa7a\uaa80\uaaaf\uaab1\uaab1\uaab5\uaab5\uaab6\uaab6\uaab9\uaabd\uaac0\uaac0\uaac2\uaac2\uaadb\uaadd\uaae0\uaaea\uaaf2\uaaf4\uab01\uab06\uab09\uab0e\uab11\uab16\uab20\uab26\uab28\uab2e\uabc0\uabe2\uac00\ud7a3\ud7b0\ud7c6\ud7cb\ud7fb\uf900\ufa6d\ufa70\ufad9\ufb00\ufb06\ufb13\ufb17\ufb1d\ufb1d\ufb1f\ufb28\ufb2a\ufb36\ufb38\ufb3c\ufb3e\ufb3e\ufb40\ufb40\ufb41\ufb41\ufb43\ufb43\ufb44\ufb44\ufb46\ufbb1\ufbd3\ufd3d\ufd50\ufd8f\ufd92\ufdc7\ufdf0\ufdfb\ufe70\ufe74\ufe76\ufefc\uff21\uff3a\uff41\uff5a\uff66\uffbe\uffc2\uffc7\uffca\uffcf\uffd2\uffd7\uffda\uffdc".codeUnitAt(middle * 2)) {
				high = middle - 1;
			} else if (c > "\u00aa\u00aa\u00b5\u00b5\u00ba\u00ba\u00c0\u00d6\u00d8\u00f6\u00f8\u02c1\u02c6\u02d1\u02e0\u02e4\u02ec\u02ec\u02ee\u02ee\u0370\u0374\u0376\u0376\u0377\u0377\u037a\u037d\u0386\u0386\u0388\u038a\u038c\u038c\u038e\u03a1\u03a3\u03f5\u03f7\u0481\u048a\u0527\u0531\u0556\u0559\u0559\u0561\u0587\u05d0\u05ea\u05f0\u05f2\u0620\u064a\u066e\u066e\u066f\u066f\u0671\u06d3\u06d5\u06d5\u06e5\u06e5\u06e6\u06e6\u06ee\u06ee\u06ef\u06ef\u06fa\u06fc\u06ff\u06ff\u0710\u0710\u0712\u072f\u074d\u07a5\u07b1\u07b1\u07ca\u07ea\u07f4\u07f4\u07f5\u07f5\u07fa\u07fa\u0800\u0815\u081a\u081a\u0824\u0824\u0828\u0828\u0840\u0858\u08a0\u08a0\u08a2\u08ac\u0904\u0939\u093d\u093d\u0950\u0950\u0958\u0961\u0971\u0977\u0979\u097f\u0985\u098c\u098f\u098f\u0990\u0990\u0993\u09a8\u09aa\u09b0\u09b2\u09b2\u09b6\u09b9\u09bd\u09bd\u09ce\u09ce\u09dc\u09dc\u09dd\u09dd\u09df\u09e1\u09f0\u09f0\u09f1\u09f1\u0a05\u0a0a\u0a0f\u0a0f\u0a10\u0a10\u0a13\u0a28\u0a2a\u0a30\u0a32\u0a32\u0a33\u0a33\u0a35\u0a35\u0a36\u0a36\u0a38\u0a38\u0a39\u0a39\u0a59\u0a5c\u0a5e\u0a5e\u0a72\u0a74\u0a85\u0a8d\u0a8f\u0a91\u0a93\u0aa8\u0aaa\u0ab0\u0ab2\u0ab2\u0ab3\u0ab3\u0ab5\u0ab9\u0abd\u0abd\u0ad0\u0ad0\u0ae0\u0ae0\u0ae1\u0ae1\u0b05\u0b0c\u0b0f\u0b0f\u0b10\u0b10\u0b13\u0b28\u0b2a\u0b30\u0b32\u0b32\u0b33\u0b33\u0b35\u0b39\u0b3d\u0b3d\u0b5c\u0b5c\u0b5d\u0b5d\u0b5f\u0b61\u0b71\u0b71\u0b83\u0b83\u0b85\u0b8a\u0b8e\u0b90\u0b92\u0b95\u0b99\u0b99\u0b9a\u0b9a\u0b9c\u0b9c\u0b9e\u0b9e\u0b9f\u0b9f\u0ba3\u0ba3\u0ba4\u0ba4\u0ba8\u0baa\u0bae\u0bb9\u0bd0\u0bd0\u0c05\u0c0c\u0c0e\u0c10\u0c12\u0c28\u0c2a\u0c33\u0c35\u0c39\u0c3d\u0c3d\u0c58\u0c58\u0c59\u0c59\u0c60\u0c60\u0c61\u0c61\u0c85\u0c8c\u0c8e\u0c90\u0c92\u0ca8\u0caa\u0cb3\u0cb5\u0cb9\u0cbd\u0cbd\u0cde\u0cde\u0ce0\u0ce0\u0ce1\u0ce1\u0cf1\u0cf1\u0cf2\u0cf2\u0d05\u0d0c\u0d0e\u0d10\u0d12\u0d3a\u0d3d\u0d3d\u0d4e\u0d4e\u0d60\u0d60\u0d61\u0d61\u0d7a\u0d7f\u0d85\u0d96\u0d9a\u0db1\u0db3\u0dbb\u0dbd\u0dbd\u0dc0\u0dc6\u0e01\u0e30\u0e32\u0e32\u0e33\u0e33\u0e40\u0e46\u0e81\u0e81\u0e82\u0e82\u0e84\u0e84\u0e87\u0e87\u0e88\u0e88\u0e8a\u0e8a\u0e8d\u0e8d\u0e94\u0e97\u0e99\u0e9f\u0ea1\u0ea3\u0ea5\u0ea5\u0ea7\u0ea7\u0eaa\u0eaa\u0eab\u0eab\u0ead\u0eb0\u0eb2\u0eb2\u0eb3\u0eb3\u0ebd\u0ebd\u0ec0\u0ec4\u0ec6\u0ec6\u0edc\u0edf\u0f00\u0f00\u0f40\u0f47\u0f49\u0f6c\u0f88\u0f8c\u1000\u102a\u103f\u103f\u1050\u1055\u105a\u105d\u1061\u1061\u1065\u1065\u1066\u1066\u106e\u1070\u1075\u1081\u108e\u108e\u10a0\u10c5\u10c7\u10c7\u10cd\u10cd\u10d0\u10fa\u10fc\u1248\u124a\u124d\u1250\u1256\u1258\u1258\u125a\u125d\u1260\u1288\u128a\u128d\u1290\u12b0\u12b2\u12b5\u12b8\u12be\u12c0\u12c0\u12c2\u12c5\u12c8\u12d6\u12d8\u1310\u1312\u1315\u1318\u135a\u1380\u138f\u13a0\u13f4\u1401\u166c\u166f\u167f\u1681\u169a\u16a0\u16ea\u1700\u170c\u170e\u1711\u1720\u1731\u1740\u1751\u1760\u176c\u176e\u1770\u1780\u17b3\u17d7\u17d7\u17dc\u17dc\u1820\u1877\u1880\u18a8\u18aa\u18aa\u18b0\u18f5\u1900\u191c\u1950\u196d\u1970\u1974\u1980\u19ab\u19c1\u19c7\u1a00\u1a16\u1a20\u1a54\u1aa7\u1aa7\u1b05\u1b33\u1b45\u1b4b\u1b83\u1ba0\u1bae\u1bae\u1baf\u1baf\u1bba\u1be5\u1c00\u1c23\u1c4d\u1c4f\u1c5a\u1c7d\u1ce9\u1cec\u1cee\u1cf1\u1cf5\u1cf5\u1cf6\u1cf6\u1d00\u1dbf\u1e00\u1f15\u1f18\u1f1d\u1f20\u1f45\u1f48\u1f4d\u1f50\u1f57\u1f59\u1f59\u1f5b\u1f5b\u1f5d\u1f5d\u1f5f\u1f7d\u1f80\u1fb4\u1fb6\u1fbc\u1fbe\u1fbe\u1fc2\u1fc4\u1fc6\u1fcc\u1fd0\u1fd3\u1fd6\u1fdb\u1fe0\u1fec\u1ff2\u1ff4\u1ff6\u1ffc\u2071\u2071\u207f\u207f\u2090\u209c\u2102\u2102\u2107\u2107\u210a\u2113\u2115\u2115\u2119\u211d\u2124\u2124\u2126\u2126\u2128\u2128\u212a\u212d\u212f\u2139\u213c\u213f\u2145\u2149\u214e\u214e\u2183\u2183\u2184\u2184\u2c00\u2c2e\u2c30\u2c5e\u2c60\u2ce4\u2ceb\u2cee\u2cf2\u2cf2\u2cf3\u2cf3\u2d00\u2d25\u2d27\u2d27\u2d2d\u2d2d\u2d30\u2d67\u2d6f\u2d6f\u2d80\u2d96\u2da0\u2da6\u2da8\u2dae\u2db0\u2db6\u2db8\u2dbe\u2dc0\u2dc6\u2dc8\u2dce\u2dd0\u2dd6\u2dd8\u2dde\u2e2f\u2e2f\u3005\u3005\u3006\u3006\u3031\u3035\u303b\u303b\u303c\u303c\u3041\u3096\u309d\u309f\u30a1\u30fa\u30fc\u30ff\u3105\u312d\u3131\u318e\u31a0\u31ba\u31f0\u31ff\u3400\u4db5\u4e00\u9fcc\ua000\ua48c\ua4d0\ua4fd\ua500\ua60c\ua610\ua61f\ua62a\ua62a\ua62b\ua62b\ua640\ua66e\ua67f\ua697\ua6a0\ua6e5\ua717\ua71f\ua722\ua788\ua78b\ua78e\ua790\ua793\ua7a0\ua7aa\ua7f8\ua801\ua803\ua805\ua807\ua80a\ua80c\ua822\ua840\ua873\ua882\ua8b3\ua8f2\ua8f7\ua8fb\ua8fb\ua90a\ua925\ua930\ua946\ua960\ua97c\ua984\ua9b2\ua9cf\ua9cf\uaa00\uaa28\uaa40\uaa42\uaa44\uaa4b\uaa60\uaa76\uaa7a\uaa7a\uaa80\uaaaf\uaab1\uaab1\uaab5\uaab5\uaab6\uaab6\uaab9\uaabd\uaac0\uaac0\uaac2\uaac2\uaadb\uaadd\uaae0\uaaea\uaaf2\uaaf4\uab01\uab06\uab09\uab0e\uab11\uab16\uab20\uab26\uab28\uab2e\uabc0\uabe2\uac00\ud7a3\ud7b0\ud7c6\ud7cb\ud7fb\uf900\ufa6d\ufa70\ufad9\ufb00\ufb06\ufb13\ufb17\ufb1d\ufb1d\ufb1f\ufb28\ufb2a\ufb36\ufb38\ufb3c\ufb3e\ufb3e\ufb40\ufb40\ufb41\ufb41\ufb43\ufb43\ufb44\ufb44\ufb46\ufbb1\ufbd3\ufd3d\ufd50\ufd8f\ufd92\ufdc7\ufdf0\ufdfb\ufe70\ufe74\ufe76\ufefc\uff21\uff3a\uff41\uff5a\uff66\uffbe\uffc2\uffc7\uffca\uffcf\uffd2\uffd7\uffda\uffdc".codeUnitAt((middle * 2) + 1)) {
				low = middle + 1;
			} else {
				return true;
			}
		}
		return false;
	}

	static int trim(Uint16List text_a, int text_o, int text_n) {
		int start = 0;
		while ((start < text_n) && ClassLexer.isSpace(text_a[text_o + start])) {
			start++;
		}
		int end = text_n;
		while ((end > start) && ClassLexer.isSpace(text_a[text_o + (end - 1)])) {
			end--;
		}
		return (text_o + start) * 67108864 + (end - start);
	}
}
