// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CynefinLexer {
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;

	CynefinLexer.ofCharSpan(Uint16List source_a, int source_o, int source_n) {
		int t8420_o = source_o;
		int t8421_n = source_n;
		this.source_a = source_a;
		this._source_o = t8420_o;
		this._source_n = t8421_n;
	}

	CynefinLexer();

	CynefinLexer._copy(CynefinLexer other) {
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
	}

	CynefinLexer copy() {
		return CynefinLexer._copy(this);
	}

	static String? lex(Uint16List source_a, int source_o, int source_n, int start, PooledList<CynefinToken> tokens) {
		CynefinLexer lexer = CynefinLexer.ofCharSpan(source_a, source_o, source_n);
		String? error = null;
		int at = start;
		while (at < source_n) {
			List<int?> kind = List<int?>.filled(1, null);
			Int32List length = Int32List(1);
			if (lexer.match(at, kind, length)) {
				int? t8422_p;
				if ((t8422_p = kind[0]) != null) {
					tokens.add(CynefinToken.ofCynefinTokenKindIntInt(t8422_p!, at, length[0]));
				}
				at += length[0];
				continue;
			}
			int skipped = at + 1;
			while ((skipped < source_n) && (!lexer.match(skipped, List<int?>.filled(1, null), Int32List(1)))) {
				skipped++;
			}
			if (error == null) {
				(int, int) t8423_t = TextPosition.of(source_a, source_o, source_n, at);
				int line = t8423_t.$1;
				int column = t8423_t.$2;
				error = "Lexer error on line ${line}, column ${column}: unexpected character: ->${String.fromCharCode(source_a[source_o + at])}<- at offset: ${at}, skipped ${skipped - at} characters.";
			}
			at = skipped;
		}
		tokens.add(CynefinToken.ofCynefinTokenKindIntInt(10, source_n, 0));
		return error;
	}

	static int keywordLength(Uint16List text_a, int text_o, int text_n) {
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("cynefin-beta"), 0, 12)) {
			return 0;
		}
		Uint16List after_a = text_a;
		int after_o = text_o + "cynefin-beta".length;
		int after_n = text_n - "cynefin-beta".length;
		if ((!(after_n == 0)) && (after_a[after_o] == 58)) {
			return "cynefin-beta".length + 1;
		}
		return (((after_n == 0) || PreambleParser.isSpace(after_a[after_o])) || CharSpan.startsWithCharSpanCharSpan(after_a, after_o, after_n, chars("%%"), 0, 2)) ? "cynefin-beta".length : 0;
	}

	static int domain(Uint16List token_a, int token_o, int token_n) {
		return CharSpan.isText(token_a, token_o, token_n, "complex") ? 0 : (CharSpan.isText(token_a, token_o, token_n, "complicated") ? 1 : (CharSpan.isText(token_a, token_o, token_n, "clear") ? 2 : (CharSpan.isText(token_a, token_o, token_n, "chaotic") ? 3 : 4)));
	}

	static String name(int domain) {
		return (domain == 0) ? "complex" : ((domain == 1) ? "complicated" : ((domain == 2) ? "clear" : ((domain == 3) ? "chaotic" : ((domain == 4) ? "confusion" : (throw ArgumentError("ArgumentOutOfRangeException: domain"))))));
	}

	bool match(int at, List<int?> kind, Int32List length) {
		Uint16List text_a = this.source_a;
		int text_o = this._source_o + at;
		int text_n = this._source_n - at;
		kind[0] = null;
		if ((length[0] = CynefinLexer.keywordLength(text_a, text_o, text_n)) > 0) {
			kind[0] = (length[0] > "cynefin-beta".length) ? 0 : 1;
			return true;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("-->"), 0, 3)) {
			kind[0] = 2;
			length[0] = 3;
			return true;
		}
		if (text_a[text_o] == 58) {
			kind[0] = 3;
			length[0] = 1;
			return true;
		}
		if ((length[0] = CynefinLexer.domainName(text_a, text_o, text_n)) > 0) {
			kind[0] = 4;
			return true;
		}
		int indent = CynefinLexer.indent(text_a, text_o, text_n);
		Uint16List statement_a = text_a;
		int statement_o = text_o + indent;
		int statement_n = text_n - indent;
		if ((length[0] = CommonTerminals.accDescr(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 5;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.accTitle(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 6;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.title(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 7;
			length[0] += indent;
			return true;
		}
		if ((length[0] = CommonTerminals.string(text_a, text_o, text_n)) > 0) {
			kind[0] = 8;
			return true;
		}
		int t8424_p;
		if (((t8424_p = text_a[text_o]) == 10) || (t8424_p == 13)) {
			kind[0] = 9;
			length[0] = CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("\r\n"), 0, 2) ? 2 : 1;
			return true;
		}
		if (indent > 0) {
			length[0] = indent;
			return true;
		}
		return (length[0] = CommonTerminals.hidden(text_a, text_o, text_n)) > 0;
	}

	static int domainName(Uint16List text_a, int text_o, int text_n) {
		if (text_a[text_o] != 99) {
			return 0;
		}
		List<String?> t8425_a = <String?>["complex", "complicated", "clear", "chaotic", "confusion"];
		int t8426_o = 0;
		int t8427_n = 5;
		for (int t8428_i = 0; t8428_i < t8427_n; t8428_i++) {
			String name = t8425_a[t8426_o + t8428_i]!;
			{
				if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(name), 0, name.length)) {
					return name.length;
				}
			}
		}
		return 0;
	}

	static int indent(Uint16List text_a, int text_o, int text_n) {
		int indent = 0;
		int t8429_p;
		while ((indent < text_n) && (((t8429_p = text_a[text_o + indent]) == 32) || (t8429_p == 9))) {
			indent++;
		}
		return indent;
	}
}
