// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyLexer {
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;

	WardleyLexer.ofCharSpan(Uint16List source_a, int source_o, int source_n) {
		int t17706_o = source_o;
		int t17707_n = source_n;
		this.source_a = source_a;
		this._source_o = t17706_o;
		this._source_n = t17707_n;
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
				int? t17708_p;
				if ((t17708_p = kind[0]) != null) {
					tokens.add(WardleyToken.ofWardleyTokenKindIntInt(t17708_p!, at, length[0]));
				}
				at += length[0];
				continue;
			}
			int skipped = at + 1;
			while ((skipped < source_n) && (!lexer.match(skipped, List<int?>.filled(1, null), Int32List(1)))) {
				skipped++;
			}
			if (error == null) {
				(int, int) t17709_t = TextPosition.of(source_a, source_o, source_n, at);
				int line = t17709_t.$1;
				int column = t17709_t.$2;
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
		int t17710_s;
		kind[0] = ((t17710_s = text_a[text_o]) == 91) ? 0 : ((t17710_s == 44) ? 1 : ((t17710_s == 93) ? 2 : ((t17710_s == 64) ? 3 : ((t17710_s == 47) ? 4 : ((t17710_s == 40) ? 5 : ((t17710_s == 41) ? 6 : ((t17710_s == 123) ? 8 : ((t17710_s == 125) ? 9 : null))))))));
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
		int t17711_p = 0;
		if (((text_a[text_o] == 59) && (text_n > 1)) && (!(((t17711_p = text_a[text_o + 1]) == 10) || (t17711_p == 13)))) {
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
		int t17712_p;
		if ((t17712_p = WardleyLexer.keyword(text_a, text_o, text_n, keyword)) > 0) {
			kind[0] = keyword[0];
			length[0] = t17712_p;
			return true;
		}
		if ((length[0] = WardleyLexer.name(text_a, text_o, text_n)) > 0) {
			kind[0] = 30;
			return true;
		}
		int t17713_p;
		if (((t17713_p = text_a[text_o]) == 32) || (t17713_p == 9)) {
			length[0] = 1;
			int t17714_p;
			while ((length[0] < text_n) && (((t17714_p = text_a[text_o + length[0]]) == 32) || (t17714_p == 9))) {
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
		int t17715_p = 0;
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("---"), 0, 3) && ((t17715_p = CommonTerminals.yaml(text_a, text_o, text_n)) > 0)) {
			kind[0] = null;
			length[0] = t17715_p;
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
		int t17716_p = 0;
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o + end, text_n - end, chars("<>"), 0, 2) ? (end + 2) : (((end < text_n) && (((t17716_p = text_a[text_o + end]) == 60) || (t17716_p == 62))) ? (end + 1) : 0);
	}

	static int strategy(Uint16List text_a, int text_o, int text_n) {
		List<String?> t17717_a = <String?>["build", "buy", "outsource", "market"];
		int t17718_o = 0;
		int t17719_n = 4;
		for (int t17720_i = 0; t17720_i < t17719_n; t17720_i++) {
			String word = t17717_a[t17718_o + t17720_i]!;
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
		int t17721_p = 0;
		if ((text_n == 0) || (!(((((((((((t17721_p = text_a[text_o]) == 119) || (t17721_p == 115)) || (t17721_p == 101)) || (t17721_p == 97)) || (t17721_p == 99)) || (t17721_p == 108)) || (t17721_p == 105)) || (t17721_p == 112)) || (t17721_p == 110)) || (t17721_p == 100)))) {
			return 0;
		}
		List<(String, int)?> t17722_a = keywords_a;
		int t17723_o = keywords_o;
		int t17724_n = keywords_n;
		for (int t17725_i = 0; t17725_i < t17724_n; t17725_i++) {
			(String, int) t17726_e = t17722_a[t17723_o + t17725_i]!;
			String keyword_1 = t17726_e.$1;
			int keyword_2 = t17726_e.$2;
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
			int t17727_p;
			while ((next < text_n) && (((t17727_p = text_a[text_o + next]) == 32) || (t17727_p == 9))) {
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
