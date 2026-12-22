// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class CommonTerminals {

	static int accDescr(Uint16List text_a, int text_o, int text_n) {
		String Name = "accDescr";
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("accDescr"), 0, 8)) {
			return 0;
		}
		int at = "accDescr".length;
		int t20212_p;
		while ((at < text_n) && (((t20212_p = text_a[text_o + at]) == 32) || (t20212_p == 9))) {
			at++;
		}
		if ((at < text_n) && (text_a[text_o + at] == 58)) {
			return (at + 1) + CommonTerminals.lineLength(text_a, text_o + (at + 1), text_n - (at + 1));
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
		int t20213_p;
		while ((at < text_n) && (((t20213_p = text_a[text_o + at]) == 32) || (t20213_p == 9))) {
			at++;
		}
		return ((at < text_n) && (text_a[text_o + at] == 58)) ? ((at + 1) + CommonTerminals.lineLength(text_a, text_o + (at + 1), text_n - (at + 1))) : 0;
	}

	static int title(Uint16List text_a, int text_o, int text_n) {
		String Name = "title";
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("title"), 0, 5)) {
			return 0;
		}
		int t20214_p = 0;
		return "title".length + (((text_n > "title".length) && (((t20214_p = text_a[text_o + "title".length]) == 32) || (t20214_p == 9))) ? CommonTerminals.lineLength(text_a, text_o + "title".length, text_n - "title".length) : 0);
	}

	static int string(Uint16List text_a, int text_o, int text_n) {
		int t20215_p = 0;
		if ((text_n == 0) || (!(((t20215_p = text_a[text_o]) == 34) || (t20215_p == 39)))) {
			return 0;
		}
		int quote = text_a[text_o];
		for (int at = 1; at < text_n; at++) {
			int c = text_a[text_o + at];
			if (c == quote) {
				return at + 1;
			}
			if (c == 92) {
				if (((at + 1) == text_n) || CommonTerminals.isLineTerminator(text_a[text_o + (at + 1)])) {
					return 0;
				}
				at++;
			}
		}
		return 0;
	}

	static int hidden(Uint16List text_a, int text_o, int text_n) {
		int length;
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("---"), 0, 3) && ((length = CommonTerminals.yaml(text_a, text_o, text_n)) > 0)) {
			return length;
		}
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("%%"), 0, 2)) {
			return 0;
		}
		length = DirectiveReader.matchLength(text_a, text_o, text_n);
		if (length > 0) {
			return length;
		}
		int lineEnd = CharSpan.indexOfAnyCharSpanCharChar(text_a, text_o, text_n, 13, 10);
		return (lineEnd < 0) ? text_n : lineEnd;
	}

	static void titleValue(Uint16List token_a, int token_o, int token_n, PooledChars output) {
		int t20216_s = CharSpan.indexOf(token_a, token_o, token_n, chars("title"), 0, 5) + "title".length;
		CommonTerminals.lineValue(token_a, token_o + t20216_s, token_n - t20216_s, output);
	}

	static void accTitleValue(Uint16List token_a, int token_o, int token_n, PooledChars output) {
		int t20217_s = SpanIndexOf.indexOfCharSpanChar(token_a, token_o, token_n, 58) + 1;
		CommonTerminals.lineValue(token_a, token_o + t20217_s, token_n - t20217_s, output);
	}

	static void lineValue(Uint16List value_a, int value_o, int value_n, PooledChars output) {
		int t20221_p = CommonTerminals.trim(value_a, value_o, value_n);
		Uint16List t20218_a = value_a;
		int t20219_o = t20221_p ~/ 67108864;
		int t20220_n = t20221_p % 67108864;
		CommonTerminals.fold(t20218_a, t20219_o, t20220_n, output);
	}

	static void accDescrValue(Uint16List token_a, int token_o, int token_n, PooledChars output) {
		int open = SpanIndexOf.indexOfCharSpanChar(token_a, token_o, token_n, 123);
		int colon = SpanIndexOf.indexOfCharSpanChar(token_a, token_o, token_n, 58);
		if ((colon >= 0) && ((open < 0) || (colon < open))) {
			CommonTerminals.lineValue(token_a, token_o + (colon + 1), token_n - (colon + 1), output);
			return;
		}
		Uint16List block_a = token_a;
		int block_o = token_o + (open + 1);
		int block_n = (token_n - 1) - (open + 1);
		bool first = true;
		while (true) {
			int lineEnd = CharSpan.indexOfAnyCharSpanCharChar(block_a, block_o, block_n, 13, 10);
			int line_p = CommonTerminals.trim(block_a, block_o, (lineEnd < 0) ? block_n : lineEnd);
			Uint16List line_a = block_a;
			int line_o = line_p ~/ 67108864;
			int line_n = line_p % 67108864;
			if (!(line_n == 0)) {
				if (!first) {
					output.add(10);
				}
				CommonTerminals.fold(line_a, line_o, line_n, output);
				first = false;
			}
			if (lineEnd < 0) {
				return;
			}
			int t20222_o = block_o + (lineEnd + 1);
			int t20223_n = block_n - (lineEnd + 1);
			block_a = block_a;
			block_o = t20222_o;
			block_n = t20223_n;
		}
	}

	static void stringValue(Uint16List token_a, int token_o, int token_n, PooledChars output) {
		Uint16List inner_a = token_a;
		int inner_o = token_o + 1;
		int inner_n = (token_n - 1) - 1;
		for (int at = 0; at < inner_n; at++) {
			int c = inner_a[inner_o + at];
			if (c != 92) {
				output.add(c);
				continue;
			}
			at++;
			int escaped = inner_a[inner_o + at];
			output.add((escaped == 98) ? 8 : ((escaped == 102) ? 12 : ((escaped == 110) ? 10 : ((escaped == 114) ? 13 : ((escaped == 116) ? 9 : ((escaped == 118) ? 11 : ((escaped == 48) ? 0 : escaped)))))));
		}
	}

	static int trim(Uint16List text_a, int text_o, int text_n) {
		int start = 0;
		int end = text_n;
		while ((start < end) && PreambleParser.isSpace(text_a[text_o + start])) {
			start++;
		}
		while ((end > start) && PreambleParser.isSpace(text_a[text_o + (end - 1)])) {
			end--;
		}
		return (text_o + start) * 67108864 + (end - start);
	}

	static void fold(Uint16List text_a, int text_o, int text_n, PooledChars output) {
		for (int i = 0; i < text_n; i++) {
			int t20224_p;
			int t20225_p = 0;
			if (((((t20224_p = text_a[text_o + i]) == 32) || (t20224_p == 9)) && ((i + 1) < text_n)) && (((t20225_p = text_a[text_o + (i + 1)]) == 32) || (t20225_p == 9))) {
				int t20226_p;
				while (((i + 1) < text_n) && (((t20226_p = text_a[text_o + (i + 1)]) == 32) || (t20226_p == 9))) {
					i++;
				}
				output.add(32);
				continue;
			}
			output.add(text_a[text_o + i]);
		}
	}

	static int lineLength(Uint16List text_a, int text_o, int text_n) {
		int lineEnd = CharSpan.indexOfAnyCharSpanCharChar(text_a, text_o, text_n, 13, 10);
		Uint16List line_a = text_a;
		int line_o = text_o;
		int line_n = (lineEnd < 0) ? text_n : lineEnd;
		int comment = CharSpan.indexOf(line_a, line_o, line_n, chars("%%"), 0, 2);
		return (comment < 0) ? line_n : comment;
	}

	static bool isLineTerminator(int c) {
		return (((c == 10) || (c == 13)) || (c == 8232)) || (c == 8233);
	}

	static int yaml(Uint16List text_a, int text_o, int text_n) {
		int at = 3;
		int t20227_p;
		while ((at < text_n) && (((t20227_p = text_a[text_o + at]) == 32) || (t20227_p == 9))) {
			at++;
		}
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o + at, text_n - at, chars("\r\n"), 0, 2)) {
			at += 2;
		} else if ((at < text_n) && (text_a[text_o + at] == 10)) {
			at++;
		} else {
			return 0;
		}
		for (int close = at + 1; (close + 3) <= text_n; close++) {
			int t20228_p = 0;
			if ((text_a[text_o + (close - 1)] == 10) && ((t20228_p = CommonTerminals.yamlClose(text_a, text_o, text_n, close)) > 0)) {
				return t20228_p;
			}
		}
		return CommonTerminals.yamlClose(text_a, text_o, text_n, at);
	}

	static int yamlClose(Uint16List text_a, int text_o, int text_n, int close) {
		if (!CharSpan.startsWithCharSpanCharSpan(text_a, text_o + close, text_n - close, chars("---"), 0, 3)) {
			return 0;
		}
		int end = close + 3;
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o + end, text_n - end, chars("\r\n"), 0, 2)) {
			return end + 2;
		}
		if ((end == text_n) || PreambleParser.isSpace(text_a[text_o + end])) {
			return ((end < text_n) && (text_a[text_o + end] == 10)) ? (end + 1) : end;
		}
		return 0;
	}
}
