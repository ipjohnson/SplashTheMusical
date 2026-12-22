// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class LangiumError {

	static void add(DiagramParseContext context, String message, Uint16List source_a, int source_o, int source_n, Uint16List text_a, int text_o, int text_n, String? lexerError, int tokenStart, int tokenLength, Int32List lines_a, int lines_o, int lines_n) {
		int start;
		int length;
		(int, int)? t13109_p;
		if ((t13109_p = LangiumError.skipped(lexerError)) != null) {
			(int, int) t13110_t = t13109_p!;
			start = t13110_t.$1;
			length = t13110_t.$2;
		} else if (tokenStart >= 0) {
			start = math.min(tokenStart, text_n);
			length = DiagramParseContext.tokenLength(text_a, text_o, text_n, tokenStart, tokenLength);
		} else {
			(int, int) t13111_t = TextPosition.of(source_a, source_o, source_n, context.bodyStart);
			int bodyLine = t13111_t.$1;
			int bodyColumn = t13111_t.$2;
			context.addErrorStringIntInt(message, bodyLine, bodyColumn);
			return;
		}
		(int, int) t13112_t = TextPosition.of(text_a, text_o, text_n, start);
		int line = t13112_t.$1;
		int column = t13112_t.$2;
		if ((line >= 1) && (line <= lines_n)) {
			line = lines_a[lines_o + (line - 1)];
		}
		context.addErrorStringIntIntInt(message, (line + TextPosition.of(source_a, source_o, source_n, context.bodyStart).$1) - 1, column, length);
	}

	static (int, int)? skipped(String? message) {
		if (message == null) {
			return null;
		}
		int at = message!.indexOf("at offset: ");
		if (at < 0) {
			return null;
		}
		at += "at offset: ".length;
		int comma = message!.indexOf(", skipped ", at);
		Int32List offset = Int32List(1);
		if ((comma < 0) || (!IntParse.tryParseCharSpanIntOutInt(chars(message!), at, comma - at, 0, offset))) {
			return null;
		}
		int count = comma + ", skipped ".length;
		int end = count;
		while ((end < message!.length) && CharIsAscii.isAsciiDigit(message!.codeUnitAt(end))) {
			end++;
		}
		Int32List skipped = Int32List(1);
		return IntParse.tryParseCharSpanIntOutInt(chars(message!), count, end - count, 0, skipped) ? (offset[0], skipped[0]) : null;
	}
}
