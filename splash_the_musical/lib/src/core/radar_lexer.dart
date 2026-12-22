// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RadarLexer {
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;

	RadarLexer.ofCharSpan(Uint16List source_a, int source_o, int source_n) {
		int t13769_o = source_o;
		int t13770_n = source_n;
		this.source_a = source_a;
		this._source_o = t13769_o;
		this._source_n = t13770_n;
	}

	RadarLexer();

	RadarLexer._copy(RadarLexer other) {
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
	}

	RadarLexer copy() {
		return RadarLexer._copy(this);
	}

	static String? lex(Uint16List source_a, int source_o, int source_n, int start, PooledList<RadarToken> tokens) {
		RadarLexer lexer = RadarLexer.ofCharSpan(source_a, source_o, source_n);
		String? error = null;
		int at = start;
		while (at < source_n) {
			List<int?> kind = List<int?>.filled(1, null);
			Int32List length = Int32List(1);
			if (lexer.match(at, kind, length)) {
				int? t13771_p;
				if ((t13771_p = kind[0]) != null) {
					tokens.add(RadarToken.ofRadarTokenKindIntInt(t13771_p!, at, length[0]));
				}
				at += length[0];
				continue;
			}
			int skipped = at + 1;
			while ((skipped < source_n) && (!lexer.match(skipped, List<int?>.filled(1, null), Int32List(1)))) {
				skipped++;
			}
			if (error == null) {
				(int, int) t13772_t = TextPosition.of(source_a, source_o, source_n, at);
				int line = t13772_t.$1;
				int column = t13772_t.$2;
				error = "Lexer error on line ${line}, column ${column}: unexpected character: ->${String.fromCharCode(source_a[source_o + at])}<- at offset: ${at}, skipped ${skipped - at} characters.";
			}
			at = skipped;
		}
		tokens.add(RadarToken.ofRadarTokenKindIntInt(24, source_n, 0));
		return error;
	}

	static bool isId(Uint16List source_a, int source_o, int source_n, int at, int length) {
		List<int?> kind = List<int?>.filled(1, null);
		Int32List matched = Int32List(1);
		return ((RadarLexer.ofCharSpan(source_a, source_o, source_n)).match(at, kind, matched) && ((kind[0] != null) && (kind[0]! == 22))) && (matched[0] == length);
	}

	bool match(int at, List<int?> kind, Int32List length) {
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + at;
		int text_n = this._source_n - at;
		Int32List keyword = Int32List(1);
		if (RadarLexer.keyword(text_a, text_o, text_n, keyword, length)) {
			int id = RadarLexer.id(text_a, text_o, text_n);
			kind[0] = (id > length[0]) ? 22 : keyword[0];
			length[0] = math.max(id, length[0]);
			return true;
		}
		kind[0] = null;
		if ((length[0] = RadarLexer.either(text_a, text_o, text_n, "circle", "polygon")) > 0) {
			kind[0] = 15;
			return true;
		}
		if ((length[0] = RadarLexer.either(text_a, text_o, text_n, "true", "false")) > 0) {
			kind[0] = 16;
			return true;
		}
		int indent = RadarLexer.indent(text_a, text_o, text_n);
		Uint16List statement_a = text_a;
		int statement_o = text_o + indent;
		int statement_n = text_n - indent;
		if ((length[0] = CommonTerminals.accDescr(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 17;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.accTitle(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 18;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.title(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 19;
			length[0] += indent;
			return true;
		}
		if ((length[0] = RadarLexer.number(text_a, text_o, text_n)) > 0) {
			kind[0] = 20;
			return true;
		}
		if ((length[0] = CommonTerminals.string(text_a, text_o, text_n)) > 0) {
			kind[0] = 21;
			return true;
		}
		if ((length[0] = RadarLexer.id(text_a, text_o, text_n)) > 0) {
			kind[0] = 22;
			return true;
		}
		int t13773_p;
		if (((t13773_p = text_a[text_o]) == 10) || (t13773_p == 13)) {
			kind[0] = 23;
			length[0] = CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("\r\n"), 0, 2) ? 2 : 1;
			return true;
		}
		if (indent > 0) {
			length[0] = indent;
			return true;
		}
		return (length[0] = CommonTerminals.hidden(text_a, text_o, text_n)) > 0;
	}

	static bool keyword(Uint16List text_a, int text_o, int text_n, Int32List kind, Int32List length) {
		int t13774_s;
		kind[0] = (((t13774_s = text_a[text_o]) == 114) && CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("radar-beta:"), 0, 11)) ? 0 : (((t13774_s == 114) && (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("radar-beta"), 0, 10) && RadarLexer.atSpaceOrComment(text_a, text_o + "radar-beta".length, text_n - "radar-beta".length))) ? 1 : (((t13774_s == 115) && CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("showLegend"), 0, 10)) ? 2 : (((t13774_s == 103) && CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("graticule"), 0, 9)) ? 3 : (((t13774_s == 99) && CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("curve"), 0, 5)) ? 4 : (((t13774_s == 116) && CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("ticks"), 0, 5)) ? 5 : (((t13774_s == 97) && CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("axis"), 0, 4)) ? 6 : (((t13774_s == 109) && CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("max"), 0, 3)) ? 7 : (((t13774_s == 109) && CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("min"), 0, 3)) ? 8 : ((t13774_s == 58) ? 9 : ((t13774_s == 44) ? 10 : ((t13774_s == 91) ? 11 : ((t13774_s == 93) ? 12 : ((t13774_s == 123) ? 13 : ((t13774_s == 125) ? 14 : 24))))))))))))));
		int t13775_s;
		length[0] = ((t13775_s = kind[0]) == 24) ? 0 : ((t13775_s == 0) ? "radar-beta:".length : ((t13775_s == 1) ? "radar-beta".length : ((t13775_s == 2) ? "showLegend".length : ((t13775_s == 3) ? "graticule".length : (((t13775_s == 4) || (t13775_s == 5)) ? 5 : ((t13775_s == 6) ? 4 : (((t13775_s == 7) || (t13775_s == 8)) ? 3 : 1)))))));
		return length[0] > 0;
	}

	static bool atSpaceOrComment(Uint16List after_a, int after_o, int after_n) {
		return ((after_n == 0) || PreambleParser.isSpace(after_a[after_o])) || CharSpan.startsWithCharSpanCharSpan(after_a, after_o, after_n, chars("%%"), 0, 2);
	}

	static int either(Uint16List text_a, int text_o, int text_n, String first, String second) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(first), 0, first.length) ? first.length : (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(second), 0, second.length) ? second.length : 0);
	}

	static int indent(Uint16List text_a, int text_o, int text_n) {
		int indent = 0;
		int t13776_p;
		while ((indent < text_n) && (((t13776_p = text_a[text_o + indent]) == 32) || (t13776_p == 9))) {
			indent++;
		}
		return indent;
	}

	static int number(Uint16List text_a, int text_o, int text_n) {
		int digits = RadarLexer.digits(text_a, text_o, text_n);
		if (digits == 0) {
			return 0;
		}
		if ((digits < text_n) && (text_a[text_o + digits] == 46)) {
			int fraction = RadarLexer.digits(text_a, text_o + (digits + 1), text_n - (digits + 1));
			for (int taken = fraction; taken > 0; taken--) {
				int end = (digits + 1) + taken;
				if ((end == text_n) || (text_a[text_o + end] != 46)) {
					return end;
				}
			}
		}
		if (text_a[text_o] == 48) {
			return 1;
		}
		for (int taken = digits; taken > 0; taken--) {
			if ((taken == text_n) || (text_a[text_o + taken] != 46)) {
				return taken;
			}
		}
		return 0;
	}

	static int id(Uint16List text_a, int text_o, int text_n) {
		if ((text_n == 0) || (!RadarLexer.isWord(text_a[text_o]))) {
			return 0;
		}
		int length = 1;
		for (int at = 1; (at < text_n) && (RadarLexer.isWord(text_a[text_o + at]) || (text_a[text_o + at] == 45)); at++) {
			if (RadarLexer.isWord(text_a[text_o + at])) {
				length = at + 1;
			}
		}
		return length;
	}

	static bool isWord(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}

	static int digits(Uint16List text_a, int text_o, int text_n) {
		int count = 0;
		while ((count < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + count])) {
			count++;
		}
		return count;
	}
}
