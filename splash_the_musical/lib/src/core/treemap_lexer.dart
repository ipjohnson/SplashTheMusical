// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapLexer {
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;

	TreemapLexer.ofCharSpan(Uint16List source_a, int source_o, int source_n) {
		int t16352_o = source_o;
		int t16353_n = source_n;
		this.source_a = source_a;
		this._source_o = t16352_o;
		this._source_n = t16353_n;
	}

	TreemapLexer();

	TreemapLexer._copy(TreemapLexer other) {
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
	}

	TreemapLexer copy() {
		return TreemapLexer._copy(this);
	}

	static String? lex(Uint16List source_a, int source_o, int source_n, PooledList<TreemapToken> tokens) {
		TreemapLexer lexer = TreemapLexer.ofCharSpan(source_a, source_o, source_n);
		String? error = null;
		int at = 0;
		while (at < source_n) {
			List<int?> kind = List<int?>.filled(1, null);
			Int32List length = Int32List(1);
			if (lexer.match(at, kind, length)) {
				int? t16354_p;
				if ((t16354_p = kind[0]) != null) {
					tokens.add(TreemapToken.ofTreemapTokenKindIntInt(t16354_p!, at, length[0]));
				}
				at += length[0];
				continue;
			}
			int skipped = at + 1;
			while ((skipped < source_n) && (!lexer.match(skipped, List<int?>.filled(1, null), Int32List(1)))) {
				skipped++;
			}
			if (error == null) {
				(int, int) t16355_t = TextPosition.of(source_a, source_o, source_n, at);
				int line = t16355_t.$1;
				int column = t16355_t.$2;
				error = "Lexer error on line ${line}, column ${column}: unexpected character: ->${String.fromCharCode(source_a[source_o + at])}<- at offset: ${at}, skipped ${skipped - at} characters.";
			}
			at = skipped;
		}
		tokens.add(TreemapToken.ofTreemapTokenKindIntInt(12, source_n, 0));
		return error;
	}

	bool match(int at, List<int?> kind, Int32List length) {
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + at;
		int text_n = this._source_n - at;
		kind[0] = null;
		int indent = TreemapLexer.indent(text_a, text_o, text_n);
		Uint16List statement_a = text_a;
		int statement_o = text_o + indent;
		int statement_n = text_n - indent;
		if ((length[0] = CommonTerminals.accDescr(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 0;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.accTitle(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 1;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.title(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 2;
			length[0] += indent;
			return true;
		}
		if ((length[0] = TreemapLexer.keyword(text_a, text_o, text_n)) > 0) {
			kind[0] = 3;
			return true;
		}
		if ((length[0] = TreemapLexer.classDef(text_a, text_o, text_n, List<Range?>.filled(1, null), List<Range?>.filled(1, null))) > 0) {
			kind[0] = 4;
			return true;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(":::"), 0, 3)) {
			kind[0] = 5;
			length[0] = 3;
			return true;
		}
		int t16356_p;
		if (((t16356_p = text_a[text_o]) == 58) || (t16356_p == 44)) {
			kind[0] = (text_a[text_o] == 58) ? 6 : 7;
			length[0] = 1;
			return true;
		}
		if (indent > 0) {
			kind[0] = 8;
			length[0] = indent;
			return true;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("%%"), 0, 2)) {
			int lineEnd = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 10);
			length[0] = (lineEnd < 0) ? text_n : lineEnd;
			return true;
		}
		if ((text_a[text_o] == 10) || CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("\r\n"), 0, 2)) {
			length[0] = (text_a[text_o] == 10) ? 1 : 2;
			return true;
		}
		if ((length[0] = TreemapLexer.id(text_a, text_o, text_n)) > 0) {
			kind[0] = 9;
			return true;
		}
		if ((length[0] = TreemapLexer.number(text_a, text_o, text_n)) > 0) {
			kind[0] = 10;
			return true;
		}
		if ((length[0] = TreemapLexer.string(text_a, text_o, text_n)) > 0) {
			kind[0] = 11;
			return true;
		}
		return false;
	}

	static int indent(Uint16List text_a, int text_o, int text_n) {
		int indent = 0;
		int t16357_p;
		while ((indent < text_n) && (((t16357_p = text_a[text_o + indent]) == 32) || (t16357_p == 9))) {
			indent++;
		}
		return indent;
	}

	static int keyword(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("treemap-beta"), 0, 12) ? "treemap-beta".length : (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("treemap"), 0, 7) ? "treemap".length : 0);
	}

	static int classDef(Uint16List text_a, int text_o, int text_n, List<Range?> name, List<Range?> styles) {
		String Name = "classDef";
		name[0] = Range.of();
		styles[0] = Range.of();
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("classDef"), 0, 8)) {
			return 0;
		}
		int at = "classDef".length;
		while ((at < text_n) && PreambleParser.isSpace(text_a[text_o + at])) {
			at++;
		}
		if (((at == "classDef".length) || (at == text_n)) || (!TreemapLexer.isIdStart(text_a[text_o + at]))) {
			return 0;
		}
		int nameStart = at;
		at++;
		while ((at < text_n) && TreemapLexer.isIdPart(text_a[text_o + at])) {
			at++;
		}
		if ((at - nameStart) < 2) {
			return 0;
		}
		name[0] = Range.ofIndexIndex(Index.ofIntBool(nameStart, false), Index.ofIntBool(at, false));
		styles[0] = Range.ofIndexIndex(Index.ofIntBool(at, false), Index.ofIntBool(at, false));
		int space = at;
		while ((space < text_n) && PreambleParser.isSpace(text_a[text_o + space])) {
			space++;
		}
		if (space > at) {
			int end = space;
			int t16358_p;
			while ((end < text_n) && (!((((t16358_p = text_a[text_o + end]) == 59) || (t16358_p == 13)) || (t16358_p == 10)))) {
				end++;
			}
			styles[0] = Range.ofIndexIndex(Index.ofIntBool(space, false), Index.ofIntBool(end, false));
			at = end;
		}
		return ((at < text_n) && (text_a[text_o + at] == 59)) ? (at + 1) : at;
	}

	static int id(Uint16List text_a, int text_o, int text_n) {
		if ((text_n == 0) || (!TreemapLexer.isIdStart(text_a[text_o]))) {
			return 0;
		}
		int length = 1;
		while ((length < text_n) && TreemapLexer.isIdPart(text_a[text_o + length])) {
			length++;
		}
		return length;
	}

	static int number(Uint16List text_a, int text_o, int text_n) {
		int length = 0;
		int t16359_p;
		while ((length < text_n) && (CharIsAscii.isAsciiDigit(text_a[text_o + length]) || ((((t16359_p = text_a[text_o + length]) == 95) || (t16359_p == 46)) || (t16359_p == 44)))) {
			length++;
		}
		return length;
	}

	static int string(Uint16List text_a, int text_o, int text_n) {
		int t16360_p;
		if (!(((t16360_p = text_a[text_o]) == 34) || (t16360_p == 39))) {
			return 0;
		}
		int close = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + 1, text_n - 1, text_a[text_o]);
		return (close < 0) ? 0 : (close + 2);
	}

	static bool isIdStart(int c) {
		return CharIsAscii.isAsciiLetter(c) || (c == 95);
	}

	static bool isIdPart(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}
}
