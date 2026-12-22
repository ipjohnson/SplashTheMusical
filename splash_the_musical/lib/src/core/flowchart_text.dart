// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartText {
	static const int Ligature = 64258;
	static final SearchValues Rewritten = SearchValues(chars("\r<%#"), 0, 4);

	static void prepare(Uint16List body_a, int body_o, int body_n, PooledChars output, bool foldSpaceAfterBraces, bool keepComments) {
		if (((!foldSpaceAfterBraces) && (!SearchValues.containsAny(body_a, body_o, body_n, FlowchartText.Rewritten))) && ((body_n == 0) || (!PreambleParser.isSpace(body_a[body_o])))) {
			output.addRange(body_a, body_o, body_n);
			output.add(10);
			return;
		}
		PooledChars first = PooledChars.ofInt(body_n + 1);
		PooledChars second = PooledChars.ofInt(body_n + 1);
		try {
			FlowchartText.foldLineBreaks(body_a, body_o, body_n, first);
			int t11403_p = first.asSpan();
			Uint16List t11400_a = first._items ?? emptyU16;
			int t11401_o = t11403_p ~/ 67108864;
			int t11402_n = t11403_p % 67108864;
			FlowchartText.quoteTagAttributes(t11400_a, t11401_o, t11402_n, second);
			first.truncate(0);
			int t11407_p = second.asSpan();
			Uint16List t11404_a = second._items ?? emptyU16;
			int t11405_o = t11407_p ~/ 67108864;
			int t11406_n = t11407_p % 67108864;
			FlowchartText.removeDirectives(t11404_a, t11405_o, t11406_n, first);
			second.truncate(0);
			if (keepComments) {
				int t11411_p = first.asSpan();
				Uint16List t11408_a = first._items ?? emptyU16;
				int t11409_o = t11411_p ~/ 67108864;
				int t11410_n = t11411_p % 67108864;
				second.addRange(t11408_a, t11409_o, t11410_n);
			} else {
				int t11415_p = first.asSpan();
				Uint16List t11412_a = first._items ?? emptyU16;
				int t11413_o = t11415_p ~/ 67108864;
				int t11414_n = t11415_p % 67108864;
				FlowchartText.cleanupComments(t11412_a, t11413_o, t11414_n, second);
			}
			if (!foldSpaceAfterBraces) {
				int t11419_p = second.asSpan();
				Uint16List t11416_a = second._items ?? emptyU16;
				int t11417_o = t11419_p ~/ 67108864;
				int t11418_n = t11419_p % 67108864;
				FlowchartText.encodeEntities(t11416_a, t11417_o, t11418_n, output);
				output.add(10);
				return;
			}
			first.truncate(0);
			int t11423_p = second.asSpan();
			Uint16List t11420_a = second._items ?? emptyU16;
			int t11421_o = t11423_p ~/ 67108864;
			int t11422_n = t11423_p % 67108864;
			FlowchartText.encodeEntities(t11420_a, t11421_o, t11422_n, first);
			first.add(10);
			int t11427_p = first.asSpan();
			Uint16List t11424_a = first._items ?? emptyU16;
			int t11425_o = t11427_p ~/ 67108864;
			int t11426_n = t11427_p % 67108864;
			FlowchartText.foldSpaceAfterBraces(t11424_a, t11425_o, t11426_n, output, keepComments);
		} finally {
			first.dispose();
			second.dispose();
		}
	}

	static bool hasPlaceholder(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.containsCharSpanChar(text_a, text_o, text_n, 64258);
	}

	static void restore(Uint16List text_a, int text_o, int text_n, PooledChars output) {
		int at;
		while ((at = CharSpan.indexOfAnyCharSpanCharChar(text_a, text_o, text_n, 64258, 182)) >= 0) {
			output.addRange(text_a, text_o, at);
			Uint16List rest_a = text_a;
			int rest_o = text_o + at;
			int rest_n = text_n - at;
			if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("\ufb02\u00b0\u00b0"), 0, 3)) {
				output.add(35);
				int t11428_o = rest_o + "\ufb02\u00b0\u00b0".length;
				int t11429_n = rest_n - "\ufb02\u00b0\u00b0".length;
				text_a = rest_a;
				text_o = t11428_o;
				text_n = t11429_n;
			} else if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("\ufb02\u00b0"), 0, 2)) {
				output.add(35);
				int t11430_o = rest_o + "\ufb02\u00b0".length;
				int t11431_n = rest_n - "\ufb02\u00b0".length;
				text_a = rest_a;
				text_o = t11430_o;
				text_n = t11431_n;
			} else if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("\u00b6\u00df"), 0, 2)) {
				output.add(59);
				int t11432_o = rest_o + "\u00b6\u00df".length;
				int t11433_n = rest_n - "\u00b6\u00df".length;
				text_a = rest_a;
				text_o = t11432_o;
				text_n = t11433_n;
			} else {
				output.add(rest_a[rest_o]);
				int t11434_o = rest_o + 1;
				int t11435_n = rest_n - 1;
				text_a = rest_a;
				text_o = t11434_o;
				text_n = t11435_n;
			}
		}
		output.addRange(text_a, text_o, text_n);
	}

	static bool isWordChar(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}

	static void foldLineBreaks(Uint16List text_a, int text_o, int text_n, PooledChars output) {
		int at;
		while ((at = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 13)) >= 0) {
			output.addRange(text_a, text_o, at);
			output.add(10);
			int t11436_o = text_o + (at + 1);
			int t11437_n = text_n - (at + 1);
			text_a = text_a;
			text_o = t11436_o;
			text_n = t11437_n;
			if ((!(text_n == 0)) && (text_a[text_o] == 10)) {
				int t11438_o = text_o + 1;
				int t11439_n = text_n - 1;
				text_a = text_a;
				text_o = t11438_o;
				text_n = t11439_n;
			}
		}
		output.addRange(text_a, text_o, text_n);
	}

	static void quoteTagAttributes(Uint16List text_a, int text_o, int text_n, PooledChars output) {
		int at = 0;
		while (at < text_n) {
			int open = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + at, text_n - at, 60);
			if (open < 0) {
				break;
			}
			open += at;
			int nameEnd = open + 1;
			while ((nameEnd < text_n) && FlowchartText.isWordChar(text_a[text_o + nameEnd])) {
				nameEnd++;
			}
			int close = (nameEnd > (open + 1)) ? SpanIndexOf.indexOfCharSpanChar(text_a, text_o + nameEnd, text_n - nameEnd, 62) : (-1);
			if (close < 0) {
				output.addRange(text_a, text_o + at, (open + 1) - at);
				at = open + 1;
				continue;
			}
			close += nameEnd;
			output.addRange(text_a, text_o + at, nameEnd - at);
			Uint16List attributes_a = text_a;
			int attributes_o = text_o + nameEnd;
			int attributes_n = close - nameEnd;
			int quote;
			while ((quote = CharSpan.indexOf(attributes_a, attributes_o, attributes_n, chars("=\""), 0, 2)) >= 0) {
				int end = SpanIndexOf.indexOfCharSpanChar(attributes_a, attributes_o + (quote + 2), attributes_n - (quote + 2), 34);
				if (end < 0) {
					output.addRange(attributes_a, attributes_o, quote + 1);
					int t11440_o = attributes_o + (quote + 1);
					int t11441_n = attributes_n - (quote + 1);
					attributes_a = attributes_a;
					attributes_o = t11440_o;
					attributes_n = t11441_n;
					continue;
				}
				output.addRange(attributes_a, attributes_o, quote);
				output.add(61);
				output.add(39);
				output.addRange(attributes_a, attributes_o + (quote + 2), end);
				output.add(39);
				int t11442_o = attributes_o + (((quote + 2) + end) + 1);
				int t11443_n = attributes_n - (((quote + 2) + end) + 1);
				attributes_a = attributes_a;
				attributes_o = t11442_o;
				attributes_n = t11443_n;
			}
			output.addRange(attributes_a, attributes_o, attributes_n);
			output.add(62);
			at = close + 1;
		}
		output.addRange(text_a, text_o + at, text_n - at);
	}

	static void removeDirectives(Uint16List text_a, int text_o, int text_n, PooledChars output) {
		int at;
		while ((at = CharSpan.indexOf(text_a, text_o, text_n, chars("%%{"), 0, 3)) >= 0) {
			output.addRange(text_a, text_o, at);
			int length = DirectiveReader.matchLength(text_a, text_o + at, text_n - at);
			if (length == 0) {
				output.add(37);
				length = 1;
			}
			int t11444_o = text_o + (at + length);
			int t11445_n = text_n - (at + length);
			text_a = text_a;
			text_o = t11444_o;
			text_n = t11445_n;
		}
		output.addRange(text_a, text_o, text_n);
	}

	static void cleanupComments(Uint16List text_a, int text_o, int text_n, PooledChars output) {
		int lineStart = 0;
		while (lineStart < text_n) {
			int content = lineStart;
			while ((content < text_n) && PreambleParser.isSpace(text_a[text_o + content])) {
				content++;
			}
			int lineEnd = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + content, text_n - content, 10);
			int next = (lineEnd < 0) ? text_n : ((content + lineEnd) + 1);
			int t11446_p = 0;
			bool isComment = (CharSpan.startsWithCharSpanCharSpan(text_a, text_o + content, text_n - content, chars("%%"), 0, 2) && ((content + 2) < text_n)) && ((!((t11446_p = text_a[text_o + (content + 2)]) == 123)) && (!(t11446_p == 10)));
			if (!isComment) {
				output.addRange(text_a, text_o + lineStart, next - lineStart);
			}
			lineStart = next;
		}
		int start = 0;
		while ((start < output.count) && PreambleParser.isSpace(output.getItem(start))) {
			start++;
		}
		if (start > 0) {
			int t11450_p = output.asSpan();
			Uint16List t11447_a = output._items ?? emptyU16;
			int t11448_o = t11450_p ~/ 67108864;
			int t11449_n = t11450_p % 67108864;
			Uint16List kept_a = t11447_a;
			int kept_o = t11448_o + start;
			int kept_n = t11449_n - start;
			int t11454_p = output.asSpan();
			Uint16List t11451_a = output._items ?? emptyU16;
			int t11452_o = t11454_p ~/ 67108864;
			int t11453_n = t11454_p % 67108864;
			t11451_a.setRange(t11452_o, t11452_o + kept_n, kept_a, kept_o);
			output.truncate(kept_n);
		}
	}

	static void encodeEntities(Uint16List text_a, int text_o, int text_n, PooledChars output) {
		if (!CharSpan.containsCharSpanChar(text_a, text_o, text_n, 35)) {
			output.addRange(text_a, text_o, text_n);
			return;
		}
		PooledChars line = PooledChars.ofInt(0);
		try {
			while (true) {
				int end = CharSpan.indexOfAnyCharSpanCharCharChar(text_a, text_o, text_n, 10, 8232, 8233);
				Uint16List segment_a = text_a;
				int segment_o = text_o;
				int segment_n = (end < 0) ? text_n : end;
				if (CharSpan.containsCharSpanChar(segment_a, segment_o, segment_n, 35)) {
					line.truncate(0);
					line.addRange(segment_a, segment_o, segment_n);
					FlowchartText.dropSemicolon(line, "style");
					FlowchartText.dropSemicolon(line, "classDef");
					int t11459_p = line.asSpan();
					Uint16List t11456_a = line._items ?? emptyU16;
					int t11457_o = t11459_p ~/ 67108864;
					int t11458_n = t11459_p % 67108864;
					FlowchartText.replaceEntities(t11456_a, t11457_o, t11458_n, output);
				} else {
					output.addRange(segment_a, segment_o, segment_n);
				}
				if (end < 0) {
					return;
				}
				output.add(text_a[text_o + end]);
				int t11460_o = text_o + (end + 1);
				int t11461_n = text_n - (end + 1);
				text_a = text_a;
				text_o = t11460_o;
				text_n = t11461_n;
			}
		} finally {
			line.dispose();
		}
	}

	static void dropSemicolon(PooledChars line, String keyword) {
		int text_p = line.asSpan();
		Uint16List text_a = line._items ?? emptyU16;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		int start = CharSpan.indexOf(text_a, text_o, text_n, chars(keyword), 0, keyword.length);
		int semicolon = CharSpan.lastIndexOfCharSpanChar(text_a, text_o, text_n, 59);
		if ((start < 0) || (semicolon < 0)) {
			return;
		}
		int colonFrom = start + keyword.length;
		for (int hash = colonFrom + 1; hash < semicolon; hash++) {
			if (text_a[text_o + hash] != 35) {
				continue;
			}
			for (int colon = hash - 1; (colon >= colonFrom) && (!PreambleParser.isSpace(text_a[text_o + colon])); colon--) {
				if (text_a[text_o + colon] == 58) {
					text_a.setRange(text_o + semicolon, (text_o + semicolon) + (text_n - (semicolon + 1)), text_a, text_o + (semicolon + 1));
					line.truncate(line.count - 1);
					return;
				}
			}
		}
	}

	static void replaceEntities(Uint16List text_a, int text_o, int text_n, PooledChars output) {
		int at;
		while ((at = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 35)) >= 0) {
			output.addRange(text_a, text_o, at);
			int nameEnd = at + 1;
			while ((nameEnd < text_n) && FlowchartText.isWordChar(text_a[text_o + nameEnd])) {
				nameEnd++;
			}
			if (((nameEnd == (at + 1)) || (nameEnd == text_n)) || (text_a[text_o + nameEnd] != 59)) {
				output.add(35);
				int t11462_o = text_o + (at + 1);
				int t11463_n = text_n - (at + 1);
				text_a = text_a;
				text_o = t11462_o;
				text_n = t11463_n;
				continue;
			}
			Uint16List name_a = text_a;
			int name_o = text_o + (at + 1);
			int name_n = nameEnd - (at + 1);
			Uint16List t11464_a = chars(FlowchartText.isDigits(name_a, name_o, name_n) ? "\ufb02\u00b0\u00b0" : "\ufb02\u00b0");
			output.addRange(t11464_a, 0, t11464_a.length);
			output.addRange(name_a, name_o, name_n);
			output.addRange(chars("\u00b6\u00df"), 0, 2);
			int t11465_o = text_o + (nameEnd + 1);
			int t11466_n = text_n - (nameEnd + 1);
			text_a = text_a;
			text_o = t11465_o;
			text_n = t11466_n;
		}
		output.addRange(text_a, text_o, text_n);
	}

	static bool isDigits(Uint16List text_a, int text_o, int text_n) {
		Uint16List t11467_a = text_a;
		int t11468_o = text_o;
		int t11469_n = text_n;
		for (int t11470_i = 0; t11470_i < t11469_n; t11470_i++) {
			int c = t11467_a[t11468_o + t11470_i];
			{
				if (!CharIsAscii.isAsciiDigit(c)) {
					return false;
				}
			}
		}
		return true;
	}

	static void foldSpaceAfterBraces(Uint16List text_a, int text_o, int text_n, PooledChars output, bool horizontalOnly) {
		int at;
		while ((at = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 125)) >= 0) {
			output.addRange(text_a, text_o, at + 1);
			int spaceEnd = at + 1;
			int lastBreak = -1;
			while ((spaceEnd < text_n) && PreambleParser.isSpace(text_a[text_o + spaceEnd])) {
				if (text_a[text_o + spaceEnd] == 10) {
					lastBreak = spaceEnd;
					if (horizontalOnly) {
						break;
					}
				}
				spaceEnd++;
			}
			if (lastBreak < 0) {
				int t11471_o = text_o + (at + 1);
				int t11472_n = text_n - (at + 1);
				text_a = text_a;
				text_o = t11471_o;
				text_n = t11472_n;
				continue;
			}
			output.add(10);
			int t11473_o = text_o + (lastBreak + 1);
			int t11474_n = text_n - (lastBreak + 1);
			text_a = text_a;
			text_o = t11473_o;
			text_n = t11474_n;
		}
		output.addRange(text_a, text_o, text_n);
	}
}
