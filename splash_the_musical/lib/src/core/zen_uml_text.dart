// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ZenUmlText {

	static String formatCharSpan(Uint16List text_a, int text_o, int text_n) {
		PooledChars output = PooledChars.ofInt(text_n);
		try {
			ZenUmlText.formatCharSpanPooledChars(text_a, text_o, text_n, output);
			int t18730_p = output.asSpan();
			Uint16List t18727_a = output._items ?? emptyU16;
			int t18728_o = t18730_p ~/ 67108864;
			int t18729_n = t18730_p % 67108864;
			return String.fromCharCodes(t18727_a, t18728_o, t18728_o + t18729_n);
		} finally {
			output.dispose();
		}
	}

	static void formatCharSpanPooledChars(Uint16List text_a, int text_o, int text_n, PooledChars output) {
		int start = output.count;
		PooledChars collapsed = PooledChars.ofInt(text_n);
		try {
			Uint16List t18732_a = text_a;
			int t18733_o = text_o;
			int t18734_n = text_n;
			for (int t18735_i = 0; t18735_i < t18734_n; t18735_i++) {
				int c = t18732_a[t18733_o + t18735_i];
				{
					if (!PreambleParser.isSpace(c)) {
						collapsed.add(c);
					} else if ((collapsed.count == 0) || (collapsed.getItem(collapsed.count - 1) != 32)) {
						collapsed.add(32);
					}
				}
			}
			int spaced_p = collapsed.asSpan();
			Uint16List spaced_a = collapsed._items ?? emptyU16;
			int spaced_o = spaced_p ~/ 67108864;
			int spaced_n = spaced_p % 67108864;
			PooledChars punctuated = PooledChars.ofInt(spaced_n);
			try {
				for (int i = 0; i < spaced_n; i++) {
					int t18737_p = 0;
					int t18738_p = 0;
					if ((spaced_a[spaced_o + i] != 32) || (!(((i > 0) && ((((t18737_p = spaced_a[spaced_o + (i - 1)]) == 44) || (t18737_p == 59)) || (t18737_p == 46))) || (((i + 1) < spaced_n) && ((((t18738_p = spaced_a[spaced_o + (i + 1)]) == 44) || (t18738_p == 59)) || (t18738_p == 46)))))) {
						punctuated.add(spaced_a[spaced_o + i]);
					}
				}
				int marked_p = punctuated.asSpan();
				Uint16List marked_a = punctuated._items ?? emptyU16;
				int marked_o = marked_p ~/ 67108864;
				int marked_n = marked_p % 67108864;
				for (int i = 0; i < marked_n; i++) {
					int t18739_p = 0;
					if ((marked_a[marked_o + i] != 32) || (!(((i > 0) && (marked_a[marked_o + (i - 1)] == 40)) || (((i + 1) < marked_n) && (((t18739_p = marked_a[marked_o + (i + 1)]) == 40) || (t18739_p == 41)))))) {
						output.add(marked_a[marked_o + i]);
					}
				}
			} finally {
				punctuated.dispose();
			}
		} finally {
			collapsed.dispose();
		}
		if ((output.count > start) && (output.getItem(output.count - 1) == 32)) {
			output.truncate(output.count - 1);
		}
		int t18743_p = output.asSpan();
		Uint16List t18740_a = output._items ?? emptyU16;
		int t18741_o = t18743_p ~/ 67108864;
		int t18742_n = t18743_p % 67108864;
		Uint16List formatted_a = t18740_a;
		int formatted_o = t18741_o + start;
		int formatted_n = t18742_n - start;
		if (((formatted_n >= 2) && (formatted_a[formatted_o] == 34)) && (formatted_a[formatted_o + (formatted_n - 1)] == 34)) {
			formatted_a.setRange(formatted_o, formatted_o + ((formatted_n - 1) - 1), formatted_a, formatted_o + 1);
			output.truncate(output.count - 2);
		}
	}

	static List<String> markdownLines(String text) {
		if (text == null) {
			throw ArgumentError("ArgumentNullException: text");
		}
		List<String> lines = <String>[];
		List<String?> t18744_a = text.split(String.fromCharCode(10));
		int t18745_o = 0;
		int t18746_n = t18744_a.length;
		for (int t18747_i = 0; t18747_i < t18746_n; t18747_i++) {
			String line = t18744_a[t18745_o + t18747_i]!;
			{
				int t18751_p = ZenUmlText.trim(chars(line), 0, line.length);
				Uint16List t18748_a = chars(line);
				int t18749_o = t18751_p ~/ 67108864;
				int t18750_n = t18751_p % 67108864;
				if (t18750_n == 0) {
					continue;
				}
				lines.add(ZenUmlText.startsBlock(line) ? line : ZenUmlText.inline(line));
			}
		}
		return lines;
	}

	static bool startsBlock(String line) {
		int at = 0;
		while (((at < line.length) && (at < 3)) && (line.codeUnitAt(at) == 32)) {
			at++;
		}
		Uint16List rest_a = chars(line);
		int rest_o = at;
		int rest_n = line.length - at;
		if (rest_n == 0) {
			return false;
		}
		int t18752_p;
		if (((t18752_p = rest_a[rest_o]) == 35) || (t18752_p == 62)) {
			return true;
		}
		int t18753_p;
		if ((((t18753_p = rest_a[rest_o]) == 45) || (t18753_p == 42)) || (t18753_p == 43)) {
			int t18754_p = 0;
			return (rest_n == 1) || (((t18754_p = rest_a[rest_o + 1]) == 32) || (t18754_p == 9));
		}
		int digits = 0;
		while (((digits < rest_n) && (digits < 9)) && CharIsAscii.isAsciiDigit(rest_a[rest_o + digits])) {
			digits++;
		}
		int t18755_p = 0;
		int t18756_p = 0;
		return (((digits > 0) && (digits < rest_n)) && (((t18755_p = rest_a[rest_o + digits]) == 46) || (t18755_p == 41))) && (((digits + 1) == rest_n) || (((t18756_p = rest_a[rest_o + (digits + 1)]) == 32) || (t18756_p == 9)));
	}

	static String inline(String text) {
		int t18757_b = text.length;
		StringBuffer output = StringBuffer();
		int at = 0;
		while (at < text.length) {
			int c = text.codeUnitAt(at);
			int t18758_p = 0;
			if ((((c == 92) && ((at + 1) < text.length)) && (((t18758_p = text.codeUnitAt(at + 1)) > 32) && (t18758_p < 127))) && (!CharIsAscii.isAsciiLetterOrDigit(text.codeUnitAt(at + 1)))) {
				((output..writeCharCode(c))..writeCharCode(text.codeUnitAt(at + 1)));
				at += 2;
				continue;
			}
			if (c == 96) {
				int run = ZenUmlText.run(text, at, 96);
				int close = text.indexOf(StringRepeat.repeat(96, run), at + run);
				while ((close >= 0) && (((close + run) < text.length) && (text.codeUnitAt(close + run) == 96))) {
					close = text.indexOf(StringRepeat.repeat(96, run), close + ZenUmlText.run(text, close, 96));
				}
				if (close < 0) {
					StringBuilderAppend.append(output, 96, run);
					at += run;
					continue;
				}
				Uint16List code_a = chars(text);
				int code_o = at + run;
				int code_n = (close - at) - run;
				bool t18762_b = ((code_n > 2) && (code_a[code_o] == 32)) && (code_a[code_o + (code_n - 1)] == 32);
				if (t18762_b) {
					int t18759_p = CharSpan.trimCharSpanChar(code_a, code_o, code_n, 32);
					int t18760_o = t18759_p ~/ 67108864;
					int t18761_n = t18759_p % 67108864;
					t18762_b = !(t18761_n == 0);
				}
				if (t18762_b) {
					int t18763_o = code_o + 1;
					int t18764_n = (code_n - 1) - 1;
					code_a = code_a;
					code_o = t18763_o;
					code_n = t18764_n;
				}
				(output..write((String.fromCharCodes(code_a, code_o, code_o + code_n)) ?? ""));
				at = close + run;
				continue;
			}
			(String, int)? t18765_p = null;
			if (((c == 42) || (c == 95)) && ((t18765_p = ZenUmlText.emphasis(text, at)) != null)) {
				(output..write(ZenUmlText.inline(t18765_p!.$1) ?? ""));
				at = t18765_p!.$2;
				continue;
			}
			(output..writeCharCode(c));
			at++;
		}
		return output.toString();
	}

	static (String, int)? emphasis(String text, int at) {
		int mark = text.codeUnitAt(at);
		int run = ZenUmlText.run(text, at, mark);
		if (((mark == 95) && (at > 0)) && CharCategory.isLetterOrDigit(text.codeUnitAt(at - 1))) {
			return null;
		}
		for (int width = math.min(run, 2); width >= 1; width--) {
			int open = at + width;
			if ((open >= text.length) || PreambleParser.isSpace(text.codeUnitAt(open))) {
				continue;
			}
			String delimiter = StringRepeat.repeat(mark, width);
			for (int close = text.indexOf(delimiter, open + 1); close >= 0; close = text.indexOf(delimiter, close + 1)) {
				int end = close + width;
				if (PreambleParser.isSpace(text.codeUnitAt(close - 1)) || (((end < text.length) && (text.codeUnitAt(end) == mark)) && (width == 1))) {
					continue;
				}
				if (((mark == 95) && (end < text.length)) && CharCategory.isLetterOrDigit(text.codeUnitAt(end))) {
					continue;
				}
				return (text.substring(open, close), end);
			}
		}
		return null;
	}

	static int run(String text, int at, int c) {
		int end = at;
		while ((end < text.length) && (text.codeUnitAt(end) == c)) {
			end++;
		}
		return end - at;
	}

	static int trim(Uint16List text_a, int text_o, int text_n) {
		int start = 0;
		while ((start < text_n) && PreambleParser.isSpace(text_a[text_o + start])) {
			start++;
		}
		int end = text_n;
		while ((end > start) && PreambleParser.isSpace(text_a[text_o + (end - 1)])) {
			end--;
		}
		return (text_o + start) * 67108864 + (end - start);
	}
}
