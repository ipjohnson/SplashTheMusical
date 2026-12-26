// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadLexer {
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;
	int _notation = 0;

	RailroadLexer.ofCharSpanRailroadNotation(Uint16List source_a, int source_o, int source_n, int notation) {
		int t14121_o = source_o;
		int t14122_n = source_n;
		this.source_a = source_a;
		this._source_o = t14121_o;
		this._source_n = t14122_n;
		this._notation = notation;
	}

	RailroadLexer();

	RailroadLexer._copy(RailroadLexer other) {
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
		this._notation = other._notation;
	}

	RailroadLexer copy() {
		return RailroadLexer._copy(this);
	}

	static String? lex(Uint16List source_a, int source_o, int source_n, int notation, PooledList<RailroadToken> tokens) {
		RailroadLexer lexer = RailroadLexer.ofCharSpanRailroadNotation(source_a, source_o, source_n, notation);
		String? error = null;
		int at = 0;
		while (at < source_n) {
			List<int?> kind = List<int?>.filled(1, null);
			Int32List length = Int32List(1);
			if (lexer.match(at, kind, length)) {
				int? t14123_p;
				if ((t14123_p = kind[0]) != null) {
					tokens.add(RailroadToken.ofRailroadTokenKindIntInt(t14123_p!, at, length[0]));
				}
				at += length[0];
				continue;
			}
			int skipped = at + 1;
			while ((skipped < source_n) && (!lexer.match(skipped, List<int?>.filled(1, null), Int32List(1)))) {
				skipped++;
			}
			if (error == null) {
				(int, int) t14124_t = TextPosition.of(source_a, source_o, source_n, at);
				int line = t14124_t.$1;
				int column = t14124_t.$2;
				error = "Lexer error on line ${line}, column ${column}: unexpected character: ->${String.fromCharCode(source_a[source_o + at])}<- at offset: ${at}, skipped ${skipped - at} characters.";
			}
			at = skipped;
		}
		tokens.add(RailroadToken.ofRailroadTokenKindIntInt(38, source_n, 0));
		return error;
	}

	static String header(int notation) {
		return (notation == 0) ? "railroad-beta" : ((notation == 1) ? "railroad-ebnf-beta" : ((notation == 2) ? "railroad-abnf-beta" : ((notation == 3) ? "railroad-peg-beta" : (throw ArgumentError("ArgumentOutOfRangeException: notation")))));
	}

	static int idLength(Uint16List text_a, int text_o, int text_n, int notation) {
		bool underscore = notation != 2;
		if ((text_n == 0) || (!(CharIsAscii.isAsciiLetter(text_a[text_o]) || (underscore && (text_a[text_o] == 95))))) {
			return 0;
		}
		int length = 1;
		while ((length < text_n) && ((CharIsAscii.isAsciiLetterOrDigit(text_a[text_o + length]) || (text_a[text_o + length] == 45)) || (underscore && (text_a[text_o + length] == 95)))) {
			length++;
		}
		return length;
	}

	static int abnfString(Uint16List text_a, int text_o, int text_n) {
		if ((text_n == 0) || (text_a[text_o] != 34)) {
			return 0;
		}
		int close = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + 1, text_n - 1, 34);
		return (close < 0) ? 0 : (close + 2);
	}

	static int numVal(Uint16List text_a, int text_o, int text_n) {
		int t14125_p = 0;
		if ((((text_n < 3) || (text_a[text_o] != 37)) || (!(((((((t14125_p = text_a[text_o + 1]) == 120) || (t14125_p == 88)) || (t14125_p == 100)) || (t14125_p == 68)) || (t14125_p == 98)) || (t14125_p == 66)))) || (!CharIsAscii.isAsciiHexDigit(text_a[text_o + 2]))) {
			return 0;
		}
		int length = 3;
		while (true) {
			while ((length < text_n) && CharIsAscii.isAsciiHexDigit(text_a[text_o + length])) {
				length++;
			}
			int t14126_p = 0;
			if ((((length + 1) < text_n) && (((t14126_p = text_a[text_o + length]) == 45) || (t14126_p == 46))) && CharIsAscii.isAsciiHexDigit(text_a[text_o + (length + 1)])) {
				length += 2;
				continue;
			}
			return length;
		}
	}

	static int repeat(Uint16List text_a, int text_o, int text_n) {
		int star = RailroadLexer.digits(text_a, text_o, text_n);
		if ((star == text_n) || (text_a[text_o + star] != 42)) {
			return 0;
		}
		return (star + 1) + RailroadLexer.digits(text_a, text_o + (star + 1), text_n - (star + 1));
	}

	static int digits(Uint16List text_a, int text_o, int text_n) {
		int length = 0;
		while ((length < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + length])) {
			length++;
		}
		return length;
	}

	static int? keyword(Uint16List word_a, int word_o, int word_n) {
		return CharSpan.isText(word_a, word_o, word_n, "sequence") ? 21 : (CharSpan.isText(word_a, word_o, word_n, "choice") ? 22 : (CharSpan.isText(word_a, word_o, word_n, "optional") ? 23 : (CharSpan.isText(word_a, word_o, word_n, "oneOrMore") ? 24 : (CharSpan.isText(word_a, word_o, word_n, "zeroOrMore") ? 25 : (CharSpan.isText(word_a, word_o, word_n, "terminal") ? 26 : (CharSpan.isText(word_a, word_o, word_n, "nonterminal") ? 27 : (CharSpan.isText(word_a, word_o, word_n, "special") ? 28 : null)))))));
	}

	static int specialSequence(Uint16List text_a, int text_o, int text_n) {
		if ((text_n == 0) || (text_a[text_o] != 63)) {
			return 0;
		}
		bool visible = false;
		for (int at = 1; at < text_n; at++) {
			int t14127_s = text_a[text_o + at];
			if (t14127_s == 59) {
				return 0;
			} else if (t14127_s == 63) {
				return visible ? (at + 1) : 0;
			} else if (!PreambleParser.isSpace(t14127_s)) {
				visible = true;
			}
		}
		return 0;
	}

	bool match(int at, List<int?> kind, Int32List length) {
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + at;
		int text_n = this._source_n - at;
		kind[0] = null;
		length[0] = 0;
		int t14128_p;
		while ((length[0] < text_n) && (((((t14128_p = text_a[text_o + length[0]]) == 9) || (t14128_p == 32)) || (t14128_p == 13)) || (t14128_p == 10))) {
			length[0]++;
		}
		if (length[0] > 0) {
			return true;
		}
		String header = RailroadLexer.header(this._notation);
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(header), 0, header.length) && (((text_n == header.length) || PreambleParser.isSpace(text_a[text_o + header.length])) || CharSpan.startsWithCharSpanCharSpan(text_a, text_o + header.length, text_n - header.length, chars("%%"), 0, 2))) {
			kind[0] = 0;
			length[0] = header.length;
			return true;
		}
		int t14129_s;
		bool keyword = ((t14129_s = this._notation) == 0) ? RailroadLexer.railroadKeyword(text_a, text_o, text_n, kind, length) : ((t14129_s == 1) ? RailroadLexer.ebnfKeyword(text_a, text_o, text_n, kind, length) : ((t14129_s == 2) ? RailroadLexer.abnfKeyword(text_a, text_o, text_n, kind, length) : RailroadLexer.pegKeyword(text_a, text_o, text_n, kind, length)));
		if (keyword) {
			return true;
		}
		if ((length[0] = CommonTerminals.title(text_a, text_o, text_n)) > 0) {
			kind[0] = 29;
			return true;
		}
		if ((length[0] = CommonTerminals.accTitle(text_a, text_o, text_n)) > 0) {
			kind[0] = 30;
			return true;
		}
		if ((length[0] = CommonTerminals.accDescr(text_a, text_o, text_n)) > 0) {
			kind[0] = 31;
			return true;
		}
		if ((length[0] = RailroadLexer.idLength(text_a, text_o, text_n, this._notation)) > 0) {
			kind[0] = 32;
			return true;
		}
		if ((length[0] = (this._notation == 2) ? RailroadLexer.abnfString(text_a, text_o, text_n) : CommonTerminals.string(text_a, text_o, text_n)) > 0) {
			kind[0] = 33;
			return true;
		}
		if ((this._notation == 2) && RailroadLexer.abnfTerminal(text_a, text_o, text_n, kind, length)) {
			return true;
		}
		if ((length[0] = CommonTerminals.hidden(text_a, text_o, text_n)) > 0) {
			return true;
		}
		int t14130_s;
		return ((t14130_s = this._notation) == 2) ? false : ((t14130_s == 3) ? ((text_a[text_o] == 35) && ((length[0] = RailroadLexer.lineLength(text_a, text_o, text_n)) > 0)) : ((length[0] = RailroadLexer.comment(text_a, text_o, text_n, "/*", "*/")) > 0));
	}

	static bool abnfTerminal(Uint16List text_a, int text_o, int text_n, List<int?> kind, Int32List length) {
		if ((length[0] = RailroadLexer.numVal(text_a, text_o, text_n)) > 0) {
			kind[0] = 35;
			return true;
		}
		if ((length[0] = RailroadLexer.repeat(text_a, text_o, text_n)) > 0) {
			kind[0] = 36;
			return true;
		}
		length[0] = RailroadLexer.digits(text_a, text_o, text_n);
		kind[0] = (length[0] > 0) ? 37 : null;
		return length[0] > 0;
	}

	static int lineLength(Uint16List text_a, int text_o, int text_n) {
		int end = CharSpan.indexOfAnyCharSpanCharChar(text_a, text_o, text_n, 13, 10);
		return (end < 0) ? text_n : end;
	}

	static bool abnfKeyword(Uint16List text_a, int text_o, int text_n, List<int?> kind, Int32List length) {
		if (text_a[text_o] == 59) {
			length[0] = RailroadLexer.lineLength(text_a, text_o, text_n);
			kind[0] = (length[0] == 1) ? 3 : null;
			return true;
		}
		length[0] = 1;
		int t14131_s;
		kind[0] = ((t14131_s = text_a[text_o]) == 61) ? 1 : ((t14131_s == 47) ? 16 : ((t14131_s == 40) ? 5 : ((t14131_s == 41) ? 6 : ((t14131_s == 91) ? 7 : ((t14131_s == 93) ? 8 : null)))));
		return kind[0] != null;
	}

	static bool pegKeyword(Uint16List text_a, int text_o, int text_n, List<int?> kind, Int32List length) {
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("<-"), 0, 2)) {
			kind[0] = 17;
			length[0] = 2;
			return true;
		}
		length[0] = 1;
		int t14132_s;
		kind[0] = ((t14132_s = text_a[text_o]) == 59) ? 3 : ((t14132_s == 47) ? 16 : ((t14132_s == 38) ? 18 : ((t14132_s == 33) ? 19 : ((t14132_s == 63) ? 12 : ((t14132_s == 42) ? 13 : ((t14132_s == 43) ? 14 : ((t14132_s == 40) ? 5 : ((t14132_s == 41) ? 6 : ((t14132_s == 46) ? 20 : null)))))))));
		return kind[0] != null;
	}

	static bool railroadKeyword(Uint16List text_a, int text_o, int text_n, List<int?> kind, Int32List length) {
		int t14133_s;
		kind[0] = ((t14133_s = text_a[text_o]) == 61) ? 1 : ((t14133_s == 59) ? 3 : ((t14133_s == 40) ? 5 : ((t14133_s == 44) ? 4 : ((t14133_s == 41) ? 6 : null))));
		length[0] = 1;
		if (kind[0] != null) {
			return true;
		}
		length[0] = RailroadLexer.idLength(text_a, text_o, text_n, 0);
		kind[0] = (length[0] > 0) ? RailroadLexer.keyword(text_a, text_o, length[0]) : null;
		return kind[0] != null;
	}

	static bool ebnfKeyword(Uint16List text_a, int text_o, int text_n, List<int?> kind, Int32List length) {
		length[0] = 1;
		int t14134_s = text_a[text_o];
		if ((t14134_s == 58) && CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("::="), 0, 3)) {
			kind[0] = 2;
			length[0] = 3;
			return true;
		} else if ((t14134_s == 40) && ((length[0] = RailroadLexer.comment(text_a, text_o, text_n, "(*", "*)")) > 0)) {
			kind[0] = null;
			return true;
		} else if ((t14134_s == 63) && ((length[0] = RailroadLexer.specialSequence(text_a, text_o, text_n)) > 0)) {
			kind[0] = 34;
			return true;
		} else if ((t14134_s == 45) && (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("---"), 0, 3) && ((length[0] = CommonTerminals.yaml(text_a, text_o, text_n)) > 0))) {
			kind[0] = null;
			return true;
		}
		length[0] = 1;
		int t14135_s;
		kind[0] = ((t14135_s = text_a[text_o]) == 61) ? 1 : ((t14135_s == 59) ? 3 : ((t14135_s == 124) ? 11 : ((t14135_s == 44) ? 4 : ((t14135_s == 40) ? 5 : ((t14135_s == 41) ? 6 : ((t14135_s == 91) ? 7 : ((t14135_s == 93) ? 8 : ((t14135_s == 123) ? 9 : ((t14135_s == 125) ? 10 : ((t14135_s == 63) ? 12 : ((t14135_s == 42) ? 13 : ((t14135_s == 43) ? 14 : ((t14135_s == 45) ? 15 : null)))))))))))));
		return kind[0] != null;
	}

	static int comment(Uint16List text_a, int text_o, int text_n, String open, String close) {
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(open), 0, open.length)) {
			return 0;
		}
		int end = CharSpan.indexOf(text_a, text_o + open.length, text_n - open.length, chars(close), 0, close.length);
		return (end < 0) ? 0 : ((open.length + end) + close.length);
	}
}
