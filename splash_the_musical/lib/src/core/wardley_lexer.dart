// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyLexer {
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;

	WardleyLexer.ofCharSpan(Uint16List source_a, int source_o, int source_n) {
		int t17539_o = source_o;
		int t17540_n = source_n;
		this.source_a = source_a;
		this._source_o = t17539_o;
		this._source_n = t17540_n;
	}

	WardleyLexer();

	WardleyLexer._copy(WardleyLexer other) {
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
	}

	WardleyLexer copy() {
		return WardleyLexer._copy(this);
	}

	static String? lex(Uint16List source_a, int source_o, int source_n, PooledList<WardleyToken> tokens) {
		WardleyLexer lexer = WardleyLexer.ofCharSpan(source_a, source_o, source_n);
		String? error = null;
		int at = 0;
		while (at < source_n) {
			List<int?> kind = List<int?>.filled(1, null);
			Int32List length = Int32List(1);
			if (lexer.match(at, kind, length)) {
				int? t17541_p;
				if ((t17541_p = kind[0]) != null) {
					tokens.add(WardleyToken.ofWardleyTokenKindIntInt(t17541_p!, at, length[0]));
				}
				at += length[0];
				continue;
			}
			int skipped = at + 1;
			while ((skipped < source_n) && (!lexer.match(skipped, List<int?>.filled(1, null), Int32List(1)))) {
				skipped++;
			}
			if (error == null) {
				(int, int) t17542_t = TextPosition.of(source_a, source_o, source_n, at);
				int line = t17542_t.$1;
				int column = t17542_t.$2;
				error = "Lexer error on line ${line}, column ${column}: unexpected character: ->${String.fromCharCode(source_a[source_o + at])}<- at offset: ${at}, skipped ${skipped - at} characters.";
			}
			at = skipped;
		}
		tokens.add(WardleyToken.ofWardleyTokenKindIntInt(38, source_n, 0));
		return error;
	}

	bool match(int at, List<int?> kind, Int32List length) {
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + at;
		int text_n = this._source_n - at;
		length[0] = 1;
		int t17543_s;
		kind[0] = ((t17543_s = text_a[text_o]) == 91) ? 0 : ((t17543_s == 44) ? 1 : ((t17543_s == 93) ? 2 : ((t17543_s == 64) ? 3 : ((t17543_s == 47) ? 4 : ((t17543_s == 40) ? 5 : ((t17543_s == 41) ? 6 : ((t17543_s == 123) ? 8 : ((t17543_s == 125) ? 9 : null))))))));
		if (kind[0] != null) {
			return true;
		}
		if (text_a[text_o] == 45) {
			return WardleyLexer.minus(text_a, text_o, text_n, kind, length);
		}
		if ((length[0] = WardleyLexer.number(text_a, text_o, text_n)) > 0) {
			kind[0] = 10;
			return true;
		}
		if ((length[0] = WardleyLexer.linkPort(text_a, text_o, text_n)) > 0) {
			kind[0] = 12;
			return true;
		}
		if ((length[0] = WardleyLexer.linkArrow(text_a, text_o, text_n)) > 0) {
			kind[0] = 13;
			return true;
		}
		int t17544_p = 0;
		if (((text_a[text_o] == 59) && (text_n > 1)) && (!(((t17544_p = text_a[text_o + 1]) == 10) || (t17544_p == 13)))) {
			int lineEnd = CharSpan.indexOfAnyCharSpanCharChar(text_a, text_o, text_n, 10, 13);
			length[0] = (lineEnd < 0) ? text_n : lineEnd;
			kind[0] = 14;
			return true;
		}
		if ((length[0] = WardleyLexer.strategy(text_a, text_o, text_n)) > 0) {
			kind[0] = 15;
			return true;
		}
		Int32List keyword = Int32List(1);
		int t17545_p;
		if ((t17545_p = WardleyLexer.keyword(text_a, text_o, text_n, keyword)) > 0) {
			kind[0] = keyword[0];
			length[0] = t17545_p;
			return true;
		}
		if ((length[0] = WardleyLexer.name(text_a, text_o, text_n)) > 0) {
			kind[0] = 30;
			return true;
		}
		int t17546_p;
		if (((t17546_p = text_a[text_o]) == 32) || (t17546_p == 9)) {
			length[0] = 1;
			int t17547_p;
			while ((length[0] < text_n) && (((t17547_p = text_a[text_o + length[0]]) == 32) || (t17547_p == 9))) {
				length[0]++;
			}
			return true;
		}
		if ((length[0] = CommonTerminals.accDescr(text_a, text_o, text_n)) > 0) {
			kind[0] = 31;
			return true;
		}
		if ((length[0] = CommonTerminals.accTitle(text_a, text_o, text_n)) > 0) {
			kind[0] = 32;
			return true;
		}
		if ((length[0] = CommonTerminals.title(text_a, text_o, text_n)) > 0) {
			kind[0] = 33;
			return true;
		}
		if ((length[0] = PacketLexer.int_(text_a, text_o, text_n)) > 0) {
			kind[0] = 34;
			return true;
		}
		if ((length[0] = CommonTerminals.string(text_a, text_o, text_n)) > 0) {
			kind[0] = 35;
			return true;
		}
		if ((length[0] = WardleyLexer.id(text_a, text_o, text_n)) > 0) {
			kind[0] = 36;
			return true;
		}
		if ((text_a[text_o] == 10) || CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("\r\n"), 0, 2)) {
			kind[0] = 37;
			length[0] = (text_a[text_o] == 10) ? 1 : 2;
			return true;
		}
		return (length[0] = CommonTerminals.hidden(text_a, text_o, text_n)) > 0;
	}

	static bool minus(Uint16List text_a, int text_o, int text_n, List<int?> kind, Int32List length) {
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("->"), 0, 2)) {
			kind[0] = 11;
			length[0] = 2;
			return true;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("-->"), 0, 3) || CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("-.->"), 0, 4)) {
			kind[0] = 13;
			length[0] = (text_a[text_o + 1] == 45) ? 3 : 4;
			return true;
		}
		int t17548_p = 0;
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("---"), 0, 3) && ((t17548_p = CommonTerminals.yaml(text_a, text_o, text_n)) > 0)) {
			kind[0] = null;
			length[0] = t17548_p;
			return true;
		}
		kind[0] = 7;
		length[0] = 1;
		return true;
	}

	static int number(Uint16List text_a, int text_o, int text_n) {
		int digits = 0;
		while ((digits < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + digits])) {
			digits++;
		}
		if ((((digits == 0) || ((digits + 1) >= text_n)) || (text_a[text_o + digits] != 46)) || (!CharIsAscii.isAsciiDigit(text_a[text_o + (digits + 1)]))) {
			return 0;
		}
		int end = digits + 2;
		while ((end < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + end])) {
			end++;
		}
		return end;
	}

	static int linkPort(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("+<>"), 0, 3) ? 3 : ((CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("+>"), 0, 2) || CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("+<"), 0, 2)) ? 2 : 0);
	}

	static int linkArrow(Uint16List text_a, int text_o, int text_n) {
		if (text_a[text_o] == 62) {
			return 1;
		}
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("+'"), 0, 2)) {
			return 0;
		}
		int close = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + 2, text_n - 2, 39);
		if (close < 0) {
			return 0;
		}
		int end = close + 3;
		int t17549_p = 0;
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o + end, text_n - end, chars("<>"), 0, 2) ? (end + 2) : (((end < text_n) && (((t17549_p = text_a[text_o + end]) == 60) || (t17549_p == 62))) ? (end + 1) : 0);
	}

	static int strategy(Uint16List text_a, int text_o, int text_n) {
		List<String?> t17550_a = <String?>["build", "buy", "outsource", "market"];
		int t17551_o = 0;
		int t17552_n = 4;
		for (int t17553_i = 0; t17553_i < t17552_n; t17553_i++) {
			String word = t17550_a[t17551_o + t17553_i]!;
			{
				if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(word), 0, word.length)) {
					return word.length;
				}
			}
		}
		return 0;
	}

	static int keyword(Uint16List text_a, int text_o, int text_n, Int32List kind) {
		List<(String, int)?> keywords_a = <(String, int)?>[("wardley-beta", 16), ("size", 17), ("evolution", 18), ("anchor", 19), ("component", 20), ("label", 21), ("inertia", 22), ("evolve", 23), ("pipeline", 24), ("note", 25), ("annotations", 26), ("annotation", 27), ("accelerator", 28), ("deaccelerator", 29)];
		int keywords_o = 0;
		int keywords_n = 14;
		kind[0] = 0;
		int t17554_p = 0;
		if ((text_n == 0) || (!(((((((((((t17554_p = text_a[text_o]) == 119) || (t17554_p == 115)) || (t17554_p == 101)) || (t17554_p == 97)) || (t17554_p == 99)) || (t17554_p == 108)) || (t17554_p == 105)) || (t17554_p == 112)) || (t17554_p == 110)) || (t17554_p == 100)))) {
			return 0;
		}
		List<(String, int)?> t17555_a = keywords_a;
		int t17556_o = keywords_o;
		int t17557_n = keywords_n;
		for (int t17558_i = 0; t17558_i < t17557_n; t17558_i++) {
			(String, int) t17559_e = t17555_a[t17556_o + t17558_i]!;
			String keyword_1 = t17559_e.$1;
			int keyword_2 = t17559_e.$2;
			{
				String word = keyword_1;
				int wordKind = keyword_2;
				if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(word), 0, word.length)) {
					kind[0] = wordKind;
					return word.length;
				}
			}
		}
		return 0;
	}

	static int name(Uint16List text_a, int text_o, int text_n) {
		if ((((!CharIsAscii.isAsciiLetter(text_a[text_o])) || ((CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("title"), 0, 5) && (text_n > 5)) && PreambleParser.isSpace(text_a[text_o + 5]))) || CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("accTitle"), 0, 8)) || CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("accDescr"), 0, 8)) {
			return 0;
		}
		int end = WardleyLexer.word(text_a, text_o, text_n, 1);
		while (true) {
			int next = end;
			int t17560_p;
			while ((next < text_n) && (((t17560_p = text_a[text_o + next]) == 32) || (t17560_p == 9))) {
				next++;
			}
			if (((next == end) || (next == text_n)) || (!(CharIsAscii.isAsciiLetter(text_a[text_o + next]) || (text_a[text_o + next] == 40)))) {
				return end;
			}
			end = WardleyLexer.word(text_a, text_o, text_n, next + 1);
		}
	}

	static int word(Uint16List text_a, int text_o, int text_n, int at) {
		while ((at < text_n) && (WardleyLexer.isNameChar(text_a[text_o + at]) || ((text_a[text_o + at] == 45) && (((at + 1) == text_n) || (text_a[text_o + (at + 1)] != 62))))) {
			at++;
		}
		return at;
	}

	static bool isNameChar(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || ((((c == 95) || (c == 40)) || (c == 41)) || (c == 38));
	}

	static int id(Uint16List text_a, int text_o, int text_n) {
		if (!WardleyLexer.isWordChar(text_a[text_o])) {
			return 0;
		}
		int length = 1;
		for (int at = 1; (at < text_n) && (WardleyLexer.isWordChar(text_a[text_o + at]) || (text_a[text_o + at] == 45)); at++) {
			if (text_a[text_o + at] != 45) {
				length = at + 1;
			}
		}
		return length;
	}

	static bool isWordChar(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}
}
