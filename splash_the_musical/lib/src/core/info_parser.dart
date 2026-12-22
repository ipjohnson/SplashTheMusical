// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class InfoParser {

	static InfoDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		List<String> lexerErrors = <String>[];
		List<InfoParserToken> tokens = InfoParser.lex(source_a, source_o, source_n, context.bodyStart, lexerErrors);
		InfoDocument document = InfoDocument();
		List<String> parserErrors = <String>[];
		int refused = InfoParser.read(source_a, source_o, source_n, tokens, document, parserErrors);
		if ((lexerErrors.length == 0) && (parserErrors.length == 0)) {
			return document;
		}
		String message = StringTrim.trimString("Parsing failed: ${StringJoin.joinCharIEnumerable(10, lexerErrors)} ${StringJoin.joinCharIEnumerable(10, parserErrors)}");
		(int, int) t12475_t = LangiumError.skipped((lexerErrors.length > 0) ? lexerErrors[0] : null) ?? ((refused < 0) ? (context.bodyStart, 0) : (tokens[refused].start, DiagramParseContext.tokenLength(source_a, source_o, source_n, tokens[refused].start, tokens[refused].length)));
		int start = t12475_t.$1;
		int length = t12475_t.$2;
		(int, int) t12476_t = InfoParser.position(source_a, source_o, source_n, math.min(start, source_n));
		int line = t12476_t.$1;
		int column = t12476_t.$2;
		context.addErrorStringIntIntInt(message, line, column, length);
		return null;
	}

	static int read(Uint16List source_a, int source_o, int source_n, List<InfoParserToken> tokens, InfoDocument document, List<String> errors) {
		int at = InfoParser.skipNewLines(tokens, 0);
		if (tokens[at].kind != 2) {
			errors.add(InfoParser.error(source_a, source_o, source_n, tokens[at], "Expecting token of type 'info' but found `${InfoParser.image(source_a, source_o, source_n, tokens[at])}`."));
			return at;
		}
		at = InfoParser.skipNewLines(tokens, at + 1);
		if (tokens[at].kind == 3) {
			document.showInfo = true;
			at = InfoParser.skipNewLines(tokens, at + 1);
		}
		int t12477_p;
		while ((((t12477_p = tokens[at].kind) == 4) || (t12477_p == 5)) || (t12477_p == 6)) {
			InfoParserToken token = tokens[at];
			Uint16List text_a = source_a;
			int text_o = source_o + token.start;
			int text_n = token.length;
			int t12478_s = token.kind;
			if (t12478_s == 4) {
				document.accessibilityDescription = InfoParser.accDescrValue(text_a, text_o, text_n);
			} else if (t12478_s == 5) {
				int t12479_s = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 58) + 1;
				document.accessibilityTitle = InfoParser.lineValue(text_a, text_o + t12479_s, text_n - t12479_s);
			} else {
				int t12480_s = CharSpan.indexOf(text_a, text_o, text_n, chars("title"), 0, 5) + "title".length;
				document.diagramTitle = InfoParser.lineValue(text_a, text_o + t12480_s, text_n - t12480_s);
			}
			at++;
			if (tokens[at].kind == 1) {
				at = InfoParser.skipNewLines(tokens, at);
			} else if (tokens[at].kind != 7) {
				errors.add(InfoParser.error(source_a, source_o, source_n, tokens[at], "Expecting token of type 'NEWLINE' but found `${InfoParser.image(source_a, source_o, source_n, tokens[at])}`."));
				return at;
			}
		}
		if (tokens[at].kind != 7) {
			errors.add(InfoParser.error(source_a, source_o, source_n, tokens[at], "Redundant input, expecting EOF but found: ${InfoParser.image(source_a, source_o, source_n, tokens[at])}"));
			return at;
		}
		return -1;
	}

	static int skipNewLines(List<InfoParserToken> tokens, int at) {
		while (tokens[at].kind == 1) {
			at++;
		}
		return at;
	}

	static List<InfoParserToken> lex(Uint16List source_a, int source_o, int source_n, int start, List<String> errors) {
		List<InfoParserToken> tokens = <InfoParserToken>[];
		int at = start;
		while (at < source_n) {
			Int32List kind = Int32List(1);
			Int32List length = Int32List(1);
			if (InfoParser.match(source_a, source_o, source_n, at, kind, length)) {
				if (kind[0] != 0) {
					tokens.add(InfoParserToken.ofInfoParserKindIntInt(kind[0], at, length[0]));
				}
				at += length[0];
				continue;
			}
			int skipped = at + 1;
			while ((skipped < source_n) && (!InfoParser.match(source_a, source_o, source_n, skipped, Int32List(1), Int32List(1)))) {
				skipped++;
			}
			(int, int) t12481_t = InfoParser.position(source_a, source_o, source_n, at);
			int line = t12481_t.$1;
			int column = t12481_t.$2;
			errors.add("Lexer error on line ${line}, column ${column}: unexpected character: ->${String.fromCharCode(source_a[source_o + at])}<- at offset: ${at}, skipped ${skipped - at} characters.");
			at = skipped;
		}
		tokens.add(InfoParserToken.ofInfoParserKindIntInt(7, source_n, 0));
		return tokens;
	}

	static bool match(Uint16List source_a, int source_o, int source_n, int at, Int32List kind, Int32List length) {
		Uint16List text_a = source_a;
		int text_o = source_o + at;
		int text_n = source_n - at;
		kind[0] = 0;
		length[0] = InfoParser.keyword(text_a, text_o, text_n, "showInfo");
		if (length[0] > 0) {
			kind[0] = 3;
			return true;
		}
		length[0] = InfoParser.keyword(text_a, text_o, text_n, "info");
		if (length[0] > 0) {
			kind[0] = 2;
			return true;
		}
		int indent = 0;
		int t12482_p;
		while ((indent < text_n) && (((t12482_p = text_a[text_o + indent]) == 32) || (t12482_p == 9))) {
			indent++;
		}
		Uint16List statement_a = text_a;
		int statement_o = text_o + indent;
		int statement_n = text_n - indent;
		if ((length[0] = InfoParser.accDescr(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 4;
			length[0] += indent;
			return true;
		}
		if ((length[0] = InfoParser.accTitle(statement_a, statement_o, statement_n)) > 0) {
			kind[0] = 5;
			length[0] += indent;
			return true;
		}
		if (CharSpan.startsWithCharSpanCharSpan(statement_a, statement_o, statement_n, chars("title"), 0, 5)) {
			kind[0] = 6;
			int t12483_p = 0;
			length[0] = (indent + "title".length) + (((statement_n > 5) && (((t12483_p = statement_a[statement_o + 5]) == 32) || (t12483_p == 9))) ? InfoParser.lineLength(statement_a, statement_o + 5, statement_n - 5) : 0);
			return true;
		}
		if ((text_a[text_o] == 10) || (text_a[text_o] == 13)) {
			kind[0] = 1;
			length[0] = CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("\r\n"), 0, 2) ? 2 : 1;
			return true;
		}
		if (indent > 0) {
			length[0] = indent;
			return true;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("---"), 0, 3) && ((length[0] = CommonTerminals.yaml(text_a, text_o, text_n)) > 0)) {
			return true;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("%%"), 0, 2)) {
			length[0] = DirectiveReader.matchLength(text_a, text_o, text_n);
			if (length[0] == 0) {
				int lineEnd = CharSpan.indexOfAnyCharSpanCharChar(text_a, text_o, text_n, 13, 10);
				length[0] = (lineEnd < 0) ? text_n : lineEnd;
			}
			return true;
		}
		return false;
	}

	static int keyword(Uint16List text_a, int text_o, int text_n, String keyword) {
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars(keyword), 0, keyword.length)) {
			return 0;
		}
		Uint16List after_a = text_a;
		int after_o = text_o + keyword.length;
		int after_n = text_n - keyword.length;
		return (((after_n == 0) || PreambleParser.isSpace(after_a[after_o])) || CharSpan.startsWithCharSpanCharSpan(after_a, after_o, after_n, chars("%%"), 0, 2)) ? keyword.length : 0;
	}

	static int accDescr(Uint16List text_a, int text_o, int text_n) {
		String Name = "accDescr";
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("accDescr"), 0, 8)) {
			return 0;
		}
		int at = "accDescr".length;
		int t12484_p;
		while ((at < text_n) && (((t12484_p = text_a[text_o + at]) == 32) || (t12484_p == 9))) {
			at++;
		}
		if ((at < text_n) && (text_a[text_o + at] == 58)) {
			return (at + 1) + InfoParser.lineLength(text_a, text_o + (at + 1), text_n - (at + 1));
		}
		at = "accDescr".length;
		while ((at < text_n) && PreambleParser.isSpace(text_a[text_o + at])) {
			at++;
		}
		if ((at == text_n) || (text_a[text_o + at] != 123)) {
			return 0;
		}
		int close = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + at, text_n - at, 125);
		return (close < 0) ? 0 : ((at + close) + 1);
	}

	static int accTitle(Uint16List text_a, int text_o, int text_n) {
		String Name = "accTitle";
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("accTitle"), 0, 8)) {
			return 0;
		}
		int at = "accTitle".length;
		int t12485_p;
		while ((at < text_n) && (((t12485_p = text_a[text_o + at]) == 32) || (t12485_p == 9))) {
			at++;
		}
		return ((at < text_n) && (text_a[text_o + at] == 58)) ? ((at + 1) + InfoParser.lineLength(text_a, text_o + (at + 1), text_n - (at + 1))) : 0;
	}

	static int lineLength(Uint16List text_a, int text_o, int text_n) {
		int lineEnd = CharSpan.indexOfAnyCharSpanCharChar(text_a, text_o, text_n, 13, 10);
		Uint16List line_a = text_a;
		int line_o = text_o;
		int line_n = (lineEnd < 0) ? text_n : lineEnd;
		int comment = CharSpan.indexOf(line_a, line_o, line_n, chars("%%"), 0, 2);
		return (comment < 0) ? line_n : comment;
	}

	static String lineValue(Uint16List text_a, int text_o, int text_n) {
		int t12486_p = CharSpan.trimCharSpanCharSpan(text_a, text_o, text_n, chars(" \t\r\n\u000c\u000b"), 0, 6);
		int t12487_o = t12486_p ~/ 67108864;
		int t12488_n = t12486_p % 67108864;
		return InfoParser.foldSpaces(text_a, t12487_o, t12488_n);
	}

	static String accDescrValue(Uint16List text_a, int text_o, int text_n) {
		int open = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 123);
		int colon = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 58);
		if ((colon >= 0) && ((open < 0) || (colon < open))) {
			return InfoParser.lineValue(text_a, text_o + (colon + 1), text_n - (colon + 1));
		}
		Uint16List block_a = text_a;
		int block_o = text_o + (open + 1);
		int block_n = (text_n - 1) - (open + 1);
		StringBuffer lines = StringBuffer();
		while (true) {
			int lineEnd = CharSpan.indexOfAnyCharSpanCharChar(block_a, block_o, block_n, 13, 10);
			int t12489_p = CharSpan.trimCharSpanCharSpan(block_a, block_o, (lineEnd < 0) ? block_n : lineEnd, chars(" \t\u000c\u000b"), 0, 4);
			int t12490_o = t12489_p ~/ 67108864;
			int t12491_n = t12489_p % 67108864;
			Uint16List line_a = block_a;
			int line_o = t12490_o;
			int line_n = t12491_n;
			if (!(line_n == 0)) {
				if (lines.length > 0) {
					(lines..writeCharCode(10));
				}
				(lines..write(InfoParser.foldSpaces(line_a, line_o, line_n) ?? ""));
			}
			if (lineEnd < 0) {
				return lines.toString();
			}
			int t12492_o = block_o + (lineEnd + 1);
			int t12493_n = block_n - (lineEnd + 1);
			block_a = block_a;
			block_o = t12492_o;
			block_n = t12493_n;
		}
	}

	static String foldSpaces(Uint16List text_a, int text_o, int text_n) {
		StringBuffer builder = StringBuffer();
		for (int i = 0; i < text_n; i++) {
			int t12494_p;
			int t12495_p = 0;
			if (((((t12494_p = text_a[text_o + i]) == 32) || (t12494_p == 9)) && ((i + 1) < text_n)) && (((t12495_p = text_a[text_o + (i + 1)]) == 32) || (t12495_p == 9))) {
				int t12496_p;
				while (((i + 1) < text_n) && (((t12496_p = text_a[text_o + (i + 1)]) == 32) || (t12496_p == 9))) {
					i++;
				}
				(builder..writeCharCode(32));
				continue;
			}
			(builder..writeCharCode(text_a[text_o + i]));
		}
		return builder.toString();
	}

	static String image(Uint16List source_a, int source_o, int source_n, InfoParserToken token) {
		return (token.kind == 7) ? "EOF" : (String.fromCharCodes(source_a, source_o + token.start, (source_o + token.start) + token.length));
	}

	static String error(Uint16List source_a, int source_o, int source_n, InfoParserToken token, String message) {
		(int, int) t12497_t = InfoParser.position(source_a, source_o, source_n, token.start);
		int line = t12497_t.$1;
		int column = t12497_t.$2;
		return "Parse error on line ${line}, column ${column}: ${message}";
	}

	static (int, int) position(Uint16List source_a, int source_o, int source_n, int offset) {
		return TextPosition.of(source_a, source_o, source_n, offset);
	}
}
