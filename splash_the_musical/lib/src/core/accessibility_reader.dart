// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AccessibilityReader {

	static bool tryRead(SourceCursor cursor, MermaidDocument document) {
		int source_p = cursor.remaining;
		Uint16List source_a = cursor.source_a;
		int source_o = source_p ~/ 67108864;
		int source_n = source_p % 67108864;
		bool isTitle = CharSpan.startsWithCharSpanCharSpan(source_a, source_o, source_n, chars("accTitle"), 0, 8);
		if ((!isTitle) && (!CharSpan.startsWithCharSpanCharSpan(source_a, source_o, source_n, chars("accDescr"), 0, 8))) {
			return false;
		}
		int at = AccessibilityReader.skipSpace(source_a, source_o, source_n, "accTitle".length);
		if ((at >= source_n) || (!((source_a[source_o + at] == 58) || ((!isTitle) && (source_a[source_o + at] == 123))))) {
			return false;
		}
		bool multiline = source_a[source_o + at] == 123;
		int start = AccessibilityReader.skipSpace(source_a, source_o, source_n, at + 1);
		int end;
		int next;
		if (multiline) {
			int close = SpanIndexOf.indexOfCharSpanChar(source_a, source_o + start, source_n - start, 125);
			end = (close < 0) ? source_n : (start + close);
			next = (close < 0) ? end : (end + 1);
		} else {
			int lineEnd = CharSpan.indexOfAnyCharSpanCharChar(source_a, source_o + start, source_n - start, 13, 10);
			end = next = (lineEnd < 0) ? source_n : (start + lineEnd);
		}
		int t20209_p = CharSpan.trimCharSpan(source_a, source_o + start, end - start);
		int t20210_o = t20209_p ~/ 67108864;
		int t20211_n = t20209_p % 67108864;
		String text = String.fromCharCodes(source_a, t20210_o, t20210_o + t20211_n);
		if (isTitle) {
			document.accessibilityTitle = text;
		} else {
			document.accessibilityDescription = text;
		}
		cursor.advance(next);
		return true;
	}

	static int skipSpace(Uint16List source_a, int source_o, int source_n, int start) {
		int i = start;
		while ((i < source_n) && PreambleParser.isSpace(source_a[source_o + i])) {
			i++;
		}
		return i;
	}
}
