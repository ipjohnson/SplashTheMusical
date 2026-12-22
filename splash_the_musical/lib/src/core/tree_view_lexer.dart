// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreeViewLexer {
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;

	TreeViewLexer.ofCharSpan(Uint16List source_a, int source_o, int source_n) {
		int t16059_o = source_o;
		int t16060_n = source_n;
		this.source_a = source_a;
		this._source_o = t16059_o;
		this._source_n = t16060_n;
	}

	TreeViewLexer();

	TreeViewLexer._copy(TreeViewLexer other) {
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
	}

	TreeViewLexer copy() {
		return TreeViewLexer._copy(this);
	}

	static String? lex(Uint16List source_a, int source_o, int source_n, PooledList<TreeViewToken> tokens) {
		TreeViewLexer lexer = TreeViewLexer.ofCharSpan(source_a, source_o, source_n);
		String? error = null;
		int at = 0;
		while (at < source_n) {
			List<int?> kind = List<int?>.filled(1, null);
			Int32List length = Int32List(1);
			if (lexer.match(at, kind, length)) {
				int? t16061_p;
				if ((t16061_p = kind[0]) != null) {
					tokens.add(TreeViewToken.ofTreeViewTokenKindIntInt(t16061_p!, at, length[0]));
				}
				at += length[0];
				continue;
			}
			int skipped = at + 1;
			while ((skipped < source_n) && (!lexer.match(skipped, List<int?>.filled(1, null), Int32List(1)))) {
				skipped++;
			}
			if (error == null) {
				(int, int) t16062_t = TextPosition.of(source_a, source_o, source_n, at);
				int line = t16062_t.$1;
				int column = t16062_t.$2;
				error = "Lexer error on line ${line}, column ${column}: unexpected character: ->${String.fromCharCode(source_a[source_o + at])}<- at offset: ${at}, skipped ${skipped - at} characters.";
			}
			at = skipped;
		}
		tokens.add(TreeViewToken.ofTreeViewTokenKindIntInt(10, source_n, 0));
		return error;
	}

	bool match(int at, List<int?> kind, Int32List length) {
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + at;
		int text_n = this._source_n - at;
		kind[0] = null;
		if ((length[0] = TreeViewLexer.keywordLength(text_a, text_o, text_n)) > 0) {
			int bare = TreeViewLexer.bareName(text_a, text_o, text_n);
			kind[0] = (bare > length[0]) ? 9 : 0;
			length[0] = math.max(bare, length[0]);
			return true;
		}
		int indent = TreeViewLexer.indent(text_a, text_o, text_n);
		Uint16List statement_a = text_a;
		int statement_o = text_o + indent;
		int statement_n = text_n - indent;
		if ((length[0] = CommonTerminals.accDescr(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 1;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.accTitle(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 2;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.title(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 3;
			length[0] += indent;
			return true;
		}
		if (indent > 0) {
			if ((length[0] = TreeViewLexer.classAnnotation(statement_a, statement_o, statement_n)) > 0) {
				kind[0] = 4;
			} else if ((length[0] = TreeViewLexer.iconAnnotation(statement_a, statement_o, statement_n)) > 0) {
				kind[0] = 5;
			} else if (CharSpan.startsWithCharSpanCharSpan(statement_a, statement_o, statement_n, chars("##"), 0, 2)) {
				kind[0] = 6;
				length[0] = TreeViewLexer.lineLength(statement_a, statement_o, statement_n);
			} else {
				kind[0] = 7;
				length[0] = 0;
			}
			length[0] += indent;
			return true;
		}
		if ((length[0] = TreeViewLexer.quotedName(text_a, text_o, text_n)) > 0) {
			kind[0] = 8;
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
		if ((length[0] = TreeViewLexer.bareName(text_a, text_o, text_n)) > 0) {
			kind[0] = 9;
			return true;
		}
		return false;
	}

	static int keywordLength(Uint16List text_a, int text_o, int text_n) {
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("treeView-beta"), 0, 13)) {
			return 0;
		}
		Uint16List after_a = text_a;
		int after_o = text_o + "treeView-beta".length;
		int after_n = text_n - "treeView-beta".length;
		return (((after_n == 0) || PreambleParser.isSpace(after_a[after_o])) || CharSpan.startsWithCharSpanCharSpan(after_a, after_o, after_n, chars("%%"), 0, 2)) ? "treeView-beta".length : 0;
	}

	static int indent(Uint16List text_a, int text_o, int text_n) {
		int indent = 0;
		int t16063_p;
		while ((indent < text_n) && (((t16063_p = text_a[text_o + indent]) == 32) || (t16063_p == 9))) {
			indent++;
		}
		return indent;
	}

	static int classAnnotation(Uint16List text_a, int text_o, int text_n) {
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(":::"), 0, 3)) {
			return 0;
		}
		int at = 3 + TreeViewLexer.indent(text_a, text_o + 3, text_n - 3);
		if ((at == text_n) || (!(CharIsAscii.isAsciiLetter(text_a[text_o + at]) || (text_a[text_o + at] == 95)))) {
			return 0;
		}
		return (at + 1) + TreeViewLexer.nameLength(text_a, text_o + (at + 1), text_n - (at + 1));
	}

	static int iconAnnotation(Uint16List text_a, int text_o, int text_n) {
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("icon("), 0, 5)) {
			return 0;
		}
		int at = 5 + TreeViewLexer.nameLength(text_a, text_o + 5, text_n - 5);
		if ((at < text_n) && (text_a[text_o + at] == 58)) {
			int pack = TreeViewLexer.nameLength(text_a, text_o + (at + 1), text_n - (at + 1));
			if (pack > 0) {
				at += 1 + pack;
			}
		}
		return ((at < text_n) && (text_a[text_o + at] == 41)) ? (at + 1) : 0;
	}

	static int quotedName(Uint16List text_a, int text_o, int text_n) {
		int t16064_p = 0;
		if ((text_n == 0) || (!(((t16064_p = text_a[text_o]) == 34) || (t16064_p == 39)))) {
			return 0;
		}
		int close = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + 1, text_n - 1, text_a[text_o]);
		return (close < 0) ? 0 : (close + 2);
	}

	static int bareName(Uint16List text_a, int text_o, int text_n) {
		int t16065_p = 0;
		if (((text_n == 0) || (((((((t16065_p = text_a[text_o]) == 32) || (t16065_p == 9)) || (t16065_p == 10)) || (t16065_p == 13)) || (t16065_p == 34)) || (t16065_p == 39))) || TreeViewLexer.startsAnnotation(text_a, text_o, text_n)) {
			return 0;
		}
		int at = 1;
		int t16066_p;
		while ((at < text_n) && (!(((t16066_p = text_a[text_o + at]) == 10) || (t16066_p == 13)))) {
			int t16067_p;
			if (((t16067_p = text_a[text_o + at]) == 32) || (t16067_p == 9)) {
				int run = at + TreeViewLexer.indent(text_a, text_o + at, text_n - at);
				if (TreeViewLexer.startsAnnotation(text_a, text_o + run, text_n - run) && ((text_a[text_o + run] != 58) || (TreeViewLexer.classAnnotation(text_a, text_o + run, text_n - run) > 0))) {
					break;
				}
				at = run;
				continue;
			}
			at++;
		}
		return at;
	}

	static bool startsAnnotation(Uint16List text_a, int text_o, int text_n) {
		return (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(":::"), 0, 3) || CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("icon("), 0, 5)) || CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("##"), 0, 2);
	}

	static int nameLength(Uint16List text_a, int text_o, int text_n) {
		int length = 0;
		int t16068_p;
		while ((length < text_n) && (CharIsAscii.isAsciiLetterOrDigit(text_a[text_o + length]) || (((t16068_p = text_a[text_o + length]) == 95) || (t16068_p == 45)))) {
			length++;
		}
		return length;
	}

	static int lineLength(Uint16List text_a, int text_o, int text_n) {
		int end = CharSpan.indexOfAnyCharSpanCharChar(text_a, text_o, text_n, 10, 13);
		return (end < 0) ? text_n : end;
	}
}
