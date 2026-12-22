// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class BlockLexer {
	static final List<String?> NodeStarts = BlockLexer.buildNodeStarts();
	static final List<String?> NodeEnds = BlockLexer.buildNodeEnds();
	static final List<String?> Directions = BlockLexer.buildDirections();
	late Uint16List text_a;
	int _text_o = 0;
	int _text_n = 0;
	PooledBytes _conditions = PooledBytes();
	int _at = 0;
	bool _done = false;

	BlockLexer.ofCharSpan(Uint16List text_a, int text_o, int text_n) {
		int t7273_o = text_o;
		int t7274_n = text_n;
		this.text_a = text_a;
		this._text_o = t7273_o;
		this._text_n = t7274_n;
		this._conditions = PooledBytes.ofInt(8);
		this._conditions.add(0);
	}

	BlockLexer();

	BlockLexer._copy(BlockLexer other) {
		this.text_a = other.text_a;
		this._text_o = other._text_o;
		this._text_n = other._text_n;
		this._conditions = other._conditions.copy();
		this._at = other._at;
		this._done = other._done;
	}

	BlockLexer copy() {
		return BlockLexer._copy(this);
	}

	static List<String?> buildNodeStarts() {
		return <String?>["-)", "(-", "))", ")", "(((", "((", "{{", "{", ">", "([", "(", "[[", "[|", "[(", ")))", "[\\", "[/", "["];
	}

	static List<String?> buildNodeEnds() {
		return <String?>["(((", ")))", "))", "}}", "}", "(-", "-)", "((", "]]", "(", "])", "\\]", "/]", ")]", ")", "]>", "]"];
	}

	static List<String?> buildDirections() {
		return <String?>["right", "left", "x", "y", "up", "down"];
	}

	static void lex(Uint16List text_a, int text_o, int text_n, PooledList<BlockToken> tokens) {
		BlockLexer lexer = BlockLexer.ofCharSpan(text_a, text_o, text_n);
		try {
			while (true) {
				BlockToken token = lexer.next();
				tokens.add(token);
				int t7276_p;
				if ((((t7276_p = token.kind) == 0) || (t7276_p == 1)) || (t7276_p == 2)) {
					if (token.kind != 0) {
						tokens.add(BlockToken.ofBlockTokenKindIntInt(0, text_n, 0));
					}
					return;
				}
			}
		} finally {
			lexer._conditions.dispose();
		}
	}

	static bool isNodeIdChar(int c) {
		return (!(((((((((((c == 40) || (c == 91)) || (c == 10)) || (c == 45)) || (c == 41)) || (c == 123)) || (c == 125)) || (c == 60)) || (c == 62)) || (c == 58)) || (c == 61))) && (!StateLexer.isSpace(c));
	}

	static int wordLength(Uint16List text_a, int text_o, int text_n, int at) {
		int end = at;
		while ((end < text_n) && StateLexer.isWordChar(text_a[text_o + end])) {
			end++;
		}
		return end - at;
	}

	static int entityIdsLength(Uint16List text_a, int text_o, int text_n) {
		int end = BlockLexer.wordLength(text_a, text_o, text_n, 0);
		if (end == 0) {
			return 0;
		}
		while ((end < text_n) && (text_a[text_o + end] == 44)) {
			int word = BlockLexer.spaceEnd(text_a, text_o, text_n, end + 1);
			int length = BlockLexer.wordLength(text_a, text_o, text_n, word);
			if (length == 0) {
				break;
			}
			end = word + length;
		}
		return end;
	}

	int get condition {
		return this._conditions.getItem(this._conditions.count - 1);
	}

	void push(int condition) {
		this._conditions.add(condition);
	}

	void pop() {
		this._conditions.truncate(this._conditions.count - 1);
	}

	BlockToken next() {
		while (true) {
			if (this._done) {
				return BlockToken.ofBlockTokenKindIntInt(0, this._text_n, 0);
			}
			if (this._at >= this._text_n) {
				this._done = true;
			}
			Int32List start = Int32List(1);
			start[0] = this._at;
			int t7277_s;
			int? kind = ((t7277_s = this.condition) == 0) ? this.initialRule() : ((t7277_s == 1) ? this.stringRule() : ((t7277_s == 2) ? this.markdownRule() : ((t7277_s == 3) ? this.nodeRule() : ((t7277_s == 4) ? this.blockArrowRule() : ((t7277_s == 5) ? this.directionRule(start) : ((t7277_s == 6) ? this.linkLabelRule() : ((t7277_s == 7) ? this.classDefRule() : ((((t7277_s == 8) || (t7277_s == 10)) || (t7277_s == 12)) ? this.restOfLine() : ((t7277_s == 9) ? this.entityIds(25, 10) : ((t7277_s == 11) ? this.entityIds(28, 12) : this.accDescrRule()))))))))));
			if (kind == null) {
				continue;
			}
			if ((kind! == 1) && (this._at >= this._text_n)) {
				return BlockToken.ofBlockTokenKindIntInt(0, this._text_n, 0);
			}
			return (kind! == 6) ? (BlockToken.ofBlockTokenKindIntInt(kind!, this._at - this.digitsBefore(this._at), this.digitsBefore(this._at))) : ((kind! == 8) ? (BlockToken.ofBlockTokenKindIntInt(kind!, this._at - this.digitsBefore(this._at), this.digitsBefore(this._at))) : ((kind! == 20) ? (BlockToken.ofBlockTokenKindIntInt(kind!, start[0] + 1, (this._at - start[0]) - 1)) : (BlockToken.ofBlockTokenKindIntInt(kind!, start[0], this._at - start[0]))));
		}
	}

	int digitsBefore(int end) {
		int at = end;
		while ((at > 0) && CharIsAscii.isAsciiDigit(this.text_a[this._text_o + (at - 1)])) {
			at--;
		}
		return end - at;
	}

	int? initialRule() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		if (BlockLexer.keyword(rest_a, rest_o, rest_n, "block-beta")) {
			this._at += 10;
			return 4;
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("block:"), 0, 6)) {
			this._at += 6;
			return 5;
		}
		if (BlockLexer.keyword(rest_a, rest_o, rest_n, "block")) {
			this._at += 5;
			return 4;
		}
		if ((!(rest_n == 0)) && StateLexer.isSpace(rest_a[rest_o])) {
			this._at = BlockLexer.spaceEnd(this.text_a, this._text_o, this._text_n, this._at);
			return null;
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("columns"), 0, 7)) {
			int space = BlockLexer.spaceEnd(this.text_a, this._text_o, this._text_n, this._at + 7);
			if (space > (this._at + 7)) {
				Uint16List after_a = this.text_a;
				int after_o = this._text_o + space;
				int after_n = this._text_n - space;
				if (BlockLexer.keyword(after_a, after_o, after_n, "auto")) {
					this._at = space + 4;
					return 7;
				}
				int digits = BlockLexer.digitLength(after_a, after_o, after_n);
				if (digits > 0) {
					this._at = space + digits;
					return 6;
				}
			}
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("\"`"), 0, 2)) {
			this._at += 2;
			this.push(2);
			return null;
		}
		if (CharSpan.startsWithCharSpanChar(rest_a, rest_o, rest_n, 34)) {
			this._at++;
			this.push(1);
			return null;
		}
		int t7278_p = 0;
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("space:"), 0, 6) && ((t7278_p = BlockLexer.digitLength(rest_a, rest_o + 6, rest_n - 6)) > 0)) {
			this._at += 6 + t7278_p;
			return 8;
		}
		if (BlockLexer.keyword(rest_a, rest_o, rest_n, "space")) {
			this._at += 5;
			return 8;
		}
		if ((BlockLexer.keyword(rest_a, rest_o, rest_n, "default") || BlockLexer.keyword(rest_a, rest_o, rest_n, "linkStyle")) || BlockLexer.keyword(rest_a, rest_o, rest_n, "interpolate")) {
			return 2;
		}
		Int32List classDefLength = Int32List(1);
		if (BlockLexer.wordThenSpace(rest_a, rest_o, rest_n, "classDef", classDefLength)) {
			this._at += classDefLength[0];
			this.push(7);
			return 21;
		}
		Int32List classLength = Int32List(1);
		if (BlockLexer.wordThenSpace(rest_a, rest_o, rest_n, "class", classLength)) {
			this._at += classLength[0];
			this.push(9);
			return 24;
		}
		Int32List styleLength = Int32List(1);
		if (BlockLexer.wordThenSpace(rest_a, rest_o, rest_n, "style", styleLength)) {
			this._at += styleLength[0];
			this.push(11);
			return 27;
		}
		List<int?> accessibility = List<int?>.filled(1, null);
		if (this.accessibilityRule(rest_a, rest_o, rest_n, accessibility)) {
			return accessibility[0];
		}
		if (BlockLexer.keyword(rest_a, rest_o, rest_n, "end")) {
			this._at = BlockLexer.spaceEnd(this.text_a, this._text_o, this._text_n, this._at + 3);
			return 9;
		}
		int t7279_p;
		if ((t7279_p = BlockLexer.match(rest_a, rest_o, rest_n, BlockLexer.NodeStarts)) > 0) {
			this._at += t7279_p;
			this.push(3);
			return 11;
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("<["), 0, 2)) {
			this._at += 2;
			this.push(4);
			return 13;
		}
		int id = 0;
		while ((id < rest_n) && BlockLexer.isNodeIdChar(rest_a[rest_o + id])) {
			id++;
		}
		if (id > 0) {
			this._at += id;
			return 10;
		}
		if (rest_n == 0) {
			return 3;
		}
		List<bool> startsLabel = List<bool>.filled(1, false);
		int t7280_p;
		if ((t7280_p = BlockLexer.linkLength(this.text_a, this._text_o, this._text_n, this._at, true, startsLabel)) > 0) {
			this._at += t7280_p;
			if (startsLabel[0]) {
				this.push(6);
				return 18;
			}
			return 17;
		}
		int t7281_p = 0;
		if ((rest_a[rest_o] == 58) && ((t7281_p = BlockLexer.digitLength(rest_a, rest_o + 1, rest_n - 1)) > 0)) {
			this._at += 1 + t7281_p;
			return 20;
		}
		return 1;
	}

	bool accessibilityRule(Uint16List rest_a, int rest_o, int rest_n, List<int?> kind) {
		kind[0] = null;
		bool isTitle = CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("accTitle"), 0, 8);
		if ((!isTitle) && (!CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("accDescr"), 0, 8))) {
			return false;
		}
		int after = BlockLexer.spaceEnd(this.text_a, this._text_o, this._text_n, this._at + 8);
		if ((after < this._text_n) && (this.text_a[this._text_o + after] == 58)) {
			kind[0] = 2;
			return true;
		}
		if (((!isTitle) && (after < this._text_n)) && (this.text_a[this._text_o + after] == 123)) {
			this._at = BlockLexer.spaceEnd(this.text_a, this._text_o, this._text_n, after + 1);
			this.push(13);
			return true;
		}
		return false;
	}

	int? accDescrRule() {
		if ((this._at < this._text_n) && (this.text_a[this._text_o + this._at] == 125)) {
			this._at++;
			this.pop();
			return null;
		}
		return 2;
	}

	int? stringRule() {
		if ((this._at < this._text_n) && (this.text_a[this._text_o + this._at] == 34)) {
			this._at++;
			this.pop();
			return null;
		}
		int end = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + this._at, this._text_n - this._at, 34);
		this._at = (end < 0) ? this._text_n : (this._at + end);
		return 16;
	}

	int? markdownRule() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		int t7282_p = 0;
		if ((!(rest_n == 0)) && (!(((t7282_p = rest_a[rest_o]) == 96) || (t7282_p == 34)))) {
			return 2;
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("`\""), 0, 2)) {
			this._at += 2;
			this.pop();
			return null;
		}
		return 1;
	}

	int? nodeRule() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		int t7283_p;
		if ((t7283_p = BlockLexer.match(rest_a, rest_o, rest_n, BlockLexer.NodeEnds)) > 0) {
			this._at += t7283_p;
			this.pop();
			return 12;
		}
		return this.quoteStarts(rest_a, rest_o, rest_n) ? null : 1;
	}

	bool quoteStarts(Uint16List rest_a, int rest_o, int rest_n) {
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("\"`"), 0, 2)) {
			this._at += 2;
			this.push(2);
			return true;
		}
		if (CharSpan.startsWithCharSpanChar(rest_a, rest_o, rest_n, 34)) {
			this._at++;
			this.push(1);
			return true;
		}
		return false;
	}

	int? blockArrowRule() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		if (this.quoteStarts(rest_a, rest_o, rest_n)) {
			return null;
		}
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("]>"), 0, 2)) {
			int open = BlockLexer.spaceEnd(this.text_a, this._text_o, this._text_n, this._at + 2);
			if ((open < this._text_n) && (this.text_a[this._text_o + open] == 40)) {
				this._at = open + 1;
				this.push(5);
				return null;
			}
		}
		return 1;
	}

	int? directionRule(Int32List start) {
		int at = this._at;
		if ((at < this._text_n) && (this.text_a[this._text_o + at] == 44)) {
			at++;
		}
		int word = BlockLexer.spaceEnd(this.text_a, this._text_o, this._text_n, at);
		List<String?> t7284_a = BlockLexer.Directions;
		int t7285_o = 0;
		int t7286_n = BlockLexer.Directions.length;
		for (int t7287_i = 0; t7287_i < t7286_n; t7287_i++) {
			String direction = t7284_a[t7285_o + t7287_i]!;
			{
				if (CharSpan.startsWithCharSpanCharSpan(this.text_a, this._text_o + word, this._text_n - word, chars(direction), 0, direction.length)) {
					if (this.text_a[this._text_o + this._at] == 44) {
						start[0] = word;
					}
					this._at = BlockLexer.spaceEnd(this.text_a, this._text_o, this._text_n, word + direction.length);
					return 15;
				}
			}
		}
		if ((this._at < this._text_n) && (this.text_a[this._text_o + this._at] == 41)) {
			this._at = BlockLexer.spaceEnd(this.text_a, this._text_o, this._text_n, this._at + 1);
			this.pop();
			this.pop();
			return 14;
		}
		return 1;
	}

	int? linkLabelRule() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("\"`"), 0, 2)) {
			this._at += 2;
			this.push(2);
			return null;
		}
		if (CharSpan.startsWithCharSpanChar(rest_a, rest_o, rest_n, 34)) {
			this._at++;
			this.push(1);
			return 19;
		}
		int t7288_p;
		if ((t7288_p = BlockLexer.linkLength(this.text_a, this._text_o, this._text_n, this._at, false, List<bool>.filled(1, false))) > 0) {
			this._at += t7288_p;
			this.pop();
			return 17;
		}
		return 1;
	}

	int? classDefRule() {
		Uint16List rest_a = this.text_a;
		int rest_o = this._text_o + this._at;
		int rest_n = this._text_n - this._at;
		if (BlockLexer.wordThenSpace(rest_a, rest_o, rest_n, "DEFAULT", Int32List(1))) {
			return 2;
		}
		int word = BlockLexer.wordLength(this.text_a, this._text_o, this._text_n, this._at);
		int space = BlockLexer.spaceEnd(this.text_a, this._text_o, this._text_n, this._at + word);
		if ((word == 0) || (space == (this._at + word))) {
			return 1;
		}
		this._at = space;
		this.pop();
		this.push(8);
		return 22;
	}

	int? restOfLine() {
		int condition = this.condition;
		int end = SpanIndexOf.indexOfCharSpanChar(this.text_a, this._text_o + this._at, this._text_n - this._at, 10);
		this._at = (end < 0) ? this._text_n : (this._at + end);
		this.pop();
		return (condition == 8) ? 23 : ((condition == 10) ? 26 : 29);
	}

	int? entityIds(int kind, int next) {
		int length = BlockLexer.entityIdsLength(this.text_a, this._text_o + this._at, this._text_n - this._at);
		if (length == 0) {
			return 1;
		}
		this._at += length;
		this.pop();
		this.push(next);
		return kind;
	}

	static int linkLength(Uint16List text_a, int text_o, int text_n, int at, bool initial, List<bool> startsLabel) {
		startsLabel[0] = false;
		int head = BlockLexer.spaceEnd(text_a, text_o, text_n, at);
		int t7289_p = 0;
		int body = ((head < text_n) && ((((t7289_p = text_a[text_o + head]) == 120) || (t7289_p == 111)) || (t7289_p == 60))) ? (head + 1) : head;
		int end;
		if ((((end = BlockLexer.repeated(text_a, text_o, text_n, body, 45)) > 0) || ((end = BlockLexer.repeated(text_a, text_o, text_n, body, 61)) > 0)) || ((end = BlockLexer.dotted(text_a, text_o, text_n, body)) > 0)) {
			return BlockLexer.spaceEnd(text_a, text_o, text_n, end) - at;
		}
		if (!initial) {
			return 0;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o + head, text_n - head, chars("~~~"), 0, 3)) {
			end = head + 3;
			while ((end < text_n) && (text_a[text_o + end] == 126)) {
				end++;
			}
			return BlockLexer.spaceEnd(text_a, text_o, text_n, end) - at;
		}
		Uint16List rest_a = text_a;
		int rest_o = text_o + body;
		int rest_n = text_n - body;
		if ((CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("--"), 0, 2) || CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("=="), 0, 2)) || CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("-."), 0, 2)) {
			startsLabel[0] = true;
			return BlockLexer.spaceEnd(text_a, text_o, text_n, body + 2) - at;
		}
		return 0;
	}

	static int repeated(Uint16List text_a, int text_o, int text_n, int at, int line) {
		int end = at;
		while ((end < text_n) && (text_a[text_o + end] == line)) {
			end++;
		}
		int run = end - at;
		int t7290_p = 0;
		if (((run >= 2) && (end < text_n)) && ((((t7290_p = text_a[text_o + end]) == 120) || (t7290_p == 111)) || (t7290_p == 62))) {
			return end + 1;
		}
		return (run >= 3) ? end : 0;
	}

	static int dotted(Uint16List text_a, int text_o, int text_n, int at) {
		int dots = ((at < text_n) && (text_a[text_o + at] == 45)) ? (at + 1) : at;
		int end = dots;
		while ((end < text_n) && (text_a[text_o + end] == 46)) {
			end++;
		}
		if (((end == dots) || (end >= text_n)) || (text_a[text_o + end] != 45)) {
			return 0;
		}
		end++;
		int t7291_p = 0;
		return ((end < text_n) && ((((t7291_p = text_a[text_o + end]) == 120) || (t7291_p == 111)) || (t7291_p == 62))) ? (end + 1) : end;
	}

	static bool keyword(Uint16List text_a, int text_o, int text_n, String word) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(word), 0, word.length) && ((text_n == word.length) || (!StateLexer.isWordChar(text_a[text_o + word.length])));
	}

	static bool wordThenSpace(Uint16List text_a, int text_o, int text_n, String word, Int32List length) {
		length[0] = 0;
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(word), 0, word.length)) {
			return false;
		}
		int end = BlockLexer.spaceEnd(text_a, text_o, text_n, word.length);
		if (end == word.length) {
			return false;
		}
		length[0] = end;
		return true;
	}

	static int match(Uint16List text_a, int text_o, int text_n, List<String?> options) {
		List<String?> t7292_a = options;
		int t7293_o = 0;
		int t7294_n = options.length;
		for (int t7295_i = 0; t7295_i < t7294_n; t7295_i++) {
			String option = t7292_a[t7293_o + t7295_i]!;
			{
				if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(option), 0, option.length)) {
					return option.length;
				}
			}
		}
		return 0;
	}

	static int digitLength(Uint16List text_a, int text_o, int text_n) {
		int end = 0;
		while ((end < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + end])) {
			end++;
		}
		return end;
	}

	static int spaceEnd(Uint16List text_a, int text_o, int text_n, int at) {
		while ((at < text_n) && StateLexer.isSpace(text_a[text_o + at])) {
			at++;
		}
		return at;
	}
}
