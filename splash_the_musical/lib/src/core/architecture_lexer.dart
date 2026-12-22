// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ArchitectureLexer {
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;

	ArchitectureLexer.ofCharSpan(Uint16List source_a, int source_o, int source_n) {
		int t6838_o = source_o;
		int t6839_n = source_n;
		this.source_a = source_a;
		this._source_o = t6838_o;
		this._source_n = t6839_n;
	}

	ArchitectureLexer();

	ArchitectureLexer._copy(ArchitectureLexer other) {
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
	}

	ArchitectureLexer copy() {
		return ArchitectureLexer._copy(this);
	}

	static String? lex(Uint16List source_a, int source_o, int source_n, int start, PooledList<ArchitectureToken> tokens) {
		ArchitectureLexer lexer = ArchitectureLexer.ofCharSpan(source_a, source_o, source_n);
		String? error = null;
		int at = start;
		while (at < source_n) {
			List<int?> kind = List<int?>.filled(1, null);
			Int32List length = Int32List(1);
			if (lexer.matchIntOutNullableArchitectureTokenKindOutInt(at, kind, length)) {
				int? t6840_p;
				if ((t6840_p = kind[0]) != null) {
					tokens.add(ArchitectureToken.ofArchitectureTokenKindIntInt(t6840_p!, at, length[0]));
				}
				at += length[0];
				continue;
			}
			int skipped = at + 1;
			while ((skipped < source_n) && (!lexer.matchIntOutNullableArchitectureTokenKindOutInt(skipped, List<int?>.filled(1, null), Int32List(1)))) {
				skipped++;
			}
			if (error == null) {
				(int, int) t6841_t = TextPosition.of(source_a, source_o, source_n, at);
				int line = t6841_t.$1;
				int column = t6841_t.$2;
				error = "Lexer error on line ${line}, column ${column}: unexpected character: ->${String.fromCharCode(source_a[source_o + at])}<- at offset: ${at}, skipped ${skipped - at} characters.";
			}
			at = skipped;
		}
		tokens.add(ArchitectureToken.ofArchitectureTokenKindIntInt(22, source_n, 0));
		return error;
	}

	static bool matchCharSpanOutNullableArchitectureTokenKindOutInt(Uint16List text_a, int text_o, int text_n, List<int?> kind, Int32List length) {
		return (ArchitectureLexer.ofCharSpan(text_a, text_o, text_n)).matchIntOutNullableArchitectureTokenKindOutInt(0, kind, length);
	}

	bool matchIntOutNullableArchitectureTokenKindOutInt(int at, List<int?> kind, Int32List length) {
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + at;
		int text_n = this._source_n - at;
		kind[0] = null;
		length[0] = 0;
		if (text_n == 0) {
			return false;
		}
		int id = ArchitectureLexer.id(text_a, text_o, text_n);
		int? t6842_p;
		if ((t6842_p = ArchitectureLexer.keyword(text_a, text_o, text_n, id)) != null) {
			if (((t6842_p! == 7) || (t6842_p! == 10)) && CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("---"), 0, 3)) {
				length[0] = CommonTerminals.hidden(text_a, text_o, text_n);
				if (length[0] > 0) {
					return true;
				}
			}
			kind[0] = t6842_p!;
			length[0] = (t6842_p! == 7) ? 2 : (((t6842_p! == 9) || (t6842_p! == 10)) ? 1 : id);
			return true;
		}
		int first = text_a[text_o];
		if ((((first == 76) || (first == 82)) || (first == 84)) || (first == 66)) {
			kind[0] = 11;
			length[0] = 1;
			return true;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("{group}"), 0, 7)) {
			kind[0] = 12;
			length[0] = "{group}".length;
			return true;
		}
		if ((first == 60) || (first == 62)) {
			kind[0] = 13;
			length[0] = 1;
			return true;
		}
		int indent = ArchitectureLexer.indent(text_a, text_o, text_n);
		Uint16List statement_a = text_a;
		int statement_o = text_o + indent;
		int statement_n = text_n - indent;
		if ((length[0] = CommonTerminals.accDescr(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 14;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.accTitle(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 15;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.title(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 16;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.string(text_a, text_o, text_n)) > 0) {
			kind[0] = 17;
			return true;
		}
		if (id > 0) {
			kind[0] = 18;
			length[0] = id;
			return true;
		}
		if ((first == 10) || (first == 13)) {
			kind[0] = 19;
			length[0] = CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("\r\n"), 0, 2) ? 2 : 1;
			return true;
		}
		if (indent > 0) {
			length[0] = indent;
			return true;
		}
		if ((length[0] = CommonTerminals.hidden(text_a, text_o, text_n)) > 0) {
			return true;
		}
		if ((length[0] = ArchitectureLexer.icon(text_a, text_o, text_n)) > 0) {
			kind[0] = 20;
			return true;
		}
		if ((length[0] = ArchitectureLexer.archTitle(text_a, text_o, text_n)) > 0) {
			kind[0] = 21;
			return true;
		}
		return false;
	}

	static int? keyword(Uint16List text_a, int text_o, int text_n, int id) {
		if (id > 0) {
			Uint16List word_a = text_a;
			int word_o = text_o;
			int word_n = id;
			return CharSpan.isText(word_a, word_o, word_n, "architecture-beta") ? 0 : (CharSpan.isText(word_a, word_o, word_n, "junction") ? 1 : (CharSpan.isText(word_a, word_o, word_n, "service") ? 2 : (CharSpan.isText(word_a, word_o, word_n, "column") ? 3 : (CharSpan.isText(word_a, word_o, word_n, "group") ? 4 : (CharSpan.isText(word_a, word_o, word_n, "align") ? 5 : (CharSpan.isText(word_a, word_o, word_n, "row") ? 6 : (CharSpan.isText(word_a, word_o, word_n, "in") ? 8 : null)))))));
		}
		int t6843_s;
		return ((t6843_s = text_a[text_o]) == 45) ? (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("--"), 0, 2) ? 7 : 10) : ((t6843_s == 58) ? 9 : null);
	}

	static int id(Uint16List text_a, int text_o, int text_n) {
		if ((text_n == 0) || (!ArchitectureLexer.isWord(text_a[text_o]))) {
			return 0;
		}
		int end = 1;
		int last = 1;
		while ((end < text_n) && (ArchitectureLexer.isWord(text_a[text_o + end]) || (text_a[text_o + end] == 45))) {
			end++;
			if (text_a[text_o + (end - 1)] != 45) {
				last = end;
			}
		}
		return last;
	}

	static int icon(Uint16List text_a, int text_o, int text_n) {
		if ((text_n == 0) || (text_a[text_o] != 40)) {
			return 0;
		}
		int end = 1;
		int t6844_p;
		while ((end < text_n) && (ArchitectureLexer.isWord(text_a[text_o + end]) || (((t6844_p = text_a[text_o + end]) == 45) || (t6844_p == 58)))) {
			end++;
		}
		return (((end > 1) && (end < text_n)) && (text_a[text_o + end] == 41)) ? (end + 1) : 0;
	}

	static int archTitle(Uint16List text_a, int text_o, int text_n) {
		if ((text_n == 0) || (text_a[text_o] != 91)) {
			return 0;
		}
		int quoted = CommonTerminals.string(text_a, text_o + 1, text_n - 1);
		if (((quoted > 0) && ((1 + quoted) < text_n)) && (text_a[text_o + (1 + quoted)] == 93)) {
			return quoted + 2;
		}
		int end = 1;
		int t6845_p;
		while ((end < text_n) && (!(((((t6845_p = text_a[text_o + end]) == 91) || (t6845_p == 93)) || (t6845_p == 13)) || (t6845_p == 10)))) {
			end++;
		}
		return (((end > 1) && (end < text_n)) && (text_a[text_o + end] == 93)) ? (end + 1) : 0;
	}

	static int indent(Uint16List text_a, int text_o, int text_n) {
		int indent = 0;
		int t6846_p;
		while ((indent < text_n) && (((t6846_p = text_a[text_o + indent]) == 32) || (t6846_p == 9))) {
			indent++;
		}
		return indent;
	}

	static bool isWord(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}
}
