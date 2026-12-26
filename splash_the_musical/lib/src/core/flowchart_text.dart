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
			int t11275_p = first.asSpan();
			Uint16List t11272_a = first._items ?? emptyU16;
			int t11273_o = t11275_p ~/ 67108864;
			int t11274_n = t11275_p % 67108864;
			FlowchartText.quoteTagAttributes(t11272_a, t11273_o, t11274_n, second);
			first.truncate(0);
			int t11279_p = second.asSpan();
			Uint16List t11276_a = second._items ?? emptyU16;
			int t11277_o = t11279_p ~/ 67108864;
			int t11278_n = t11279_p % 67108864;
			FlowchartText.removeDirectives(t11276_a, t11277_o, t11278_n, first);
			second.truncate(0);
			if (keepComments) {
				int t11283_p = first.asSpan();
				Uint16List t11280_a = first._items ?? emptyU16;
				int t11281_o = t11283_p ~/ 67108864;
				int t11282_n = t11283_p % 67108864;
				second.addRange(t11280_a, t11281_o, t11282_n);
			} else {
				int t11287_p = first.asSpan();
				Uint16List t11284_a = first._items ?? emptyU16;
				int t11285_o = t11287_p ~/ 67108864;
				int t11286_n = t11287_p % 67108864;
				FlowchartText.cleanupComments(t11284_a, t11285_o, t11286_n, second);
			}
			if (!foldSpaceAfterBraces) {
				int t11291_p = second.asSpan();
				Uint16List t11288_a = second._items ?? emptyU16;
				int t11289_o = t11291_p ~/ 67108864;
				int t11290_n = t11291_p % 67108864;
				FlowchartText.encodeEntities(t11288_a, t11289_o, t11290_n, output);
				output.add(10);
				return;
			}
			first.truncate(0);
			int t11295_p = second.asSpan();
			Uint16List t11292_a = second._items ?? emptyU16;
			int t11293_o = t11295_p ~/ 67108864;
			int t11294_n = t11295_p % 67108864;
			FlowchartText.encodeEntities(t11292_a, t11293_o, t11294_n, first);
			first.add(10);
			int t11299_p = first.asSpan();
			Uint16List t11296_a = first._items ?? emptyU16;
			int t11297_o = t11299_p ~/ 67108864;
			int t11298_n = t11299_p % 67108864;
			FlowchartText.foldSpaceAfterBraces(t11296_a, t11297_o, t11298_n, output, keepComments);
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
				int t11300_o = rest_o + "\ufb02\u00b0\u00b0".length;
				int t11301_n = rest_n - "\ufb02\u00b0\u00b0".length;
				text_a = rest_a;
				text_o = t11300_o;
				text_n = t11301_n;
			} else if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("\ufb02\u00b0"), 0, 2)) {
				output.add(35);
				int t11302_o = rest_o + "\ufb02\u00b0".length;
				int t11303_n = rest_n - "\ufb02\u00b0".length;
				text_a = rest_a;
				text_o = t11302_o;
				text_n = t11303_n;
			} else if (CharSpan.startsWithCharSpanCharSpan(rest_a, rest_o, rest_n, chars("\u00b6\u00df"), 0, 2)) {
				output.add(59);
				int t11304_o = rest_o + "\u00b6\u00df".length;
				int t11305_n = rest_n - "\u00b6\u00df".length;
				text_a = rest_a;
				text_o = t11304_o;
				text_n = t11305_n;
			} else {
				output.add(rest_a[rest_o]);
				int t11306_o = rest_o + 1;
				int t11307_n = rest_n - 1;
				text_a = rest_a;
				text_o = t11306_o;
				text_n = t11307_n;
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
			int t11308_o = text_o + (at + 1);
			int t11309_n = text_n - (at + 1);
			text_a = text_a;
			text_o = t11308_o;
			text_n = t11309_n;
			if ((!(text_n == 0)) && (text_a[text_o] == 10)) {
				int t11310_o = text_o + 1;
				int t11311_n = text_n - 1;
				text_a = text_a;
				text_o = t11310_o;
				text_n = t11311_n;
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
					int t11312_o = attributes_o + (quote + 1);
					int t11313_n = attributes_n - (quote + 1);
					attributes_a = attributes_a;
					attributes_o = t11312_o;
					attributes_n = t11313_n;
					continue;
				}
				output.addRange(attributes_a, attributes_o, quote);
				output.add(61);
				output.add(39);
				output.addRange(attributes_a, attributes_o + (quote + 2), end);
				output.add(39);
				int t11314_o = attributes_o + (((quote + 2) + end) + 1);
				int t11315_n = attributes_n - (((quote + 2) + end) + 1);
				attributes_a = attributes_a;
				attributes_o = t11314_o;
				attributes_n = t11315_n;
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
			int t11316_o = text_o + (at + length);
			int t11317_n = text_n - (at + length);
			text_a = text_a;
			text_o = t11316_o;
			text_n = t11317_n;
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
			int t11318_p = 0;
			bool isComment = (CharSpan.startsWithCharSpanCharSpan(text_a, text_o + content, text_n - content, chars("%%"), 0, 2) && ((content + 2) < text_n)) && ((!((t11318_p = text_a[text_o + (content + 2)]) == 123)) && (!(t11318_p == 10)));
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
			int t11322_p = output.asSpan();
			Uint16List t11319_a = output._items ?? emptyU16;
			int t11320_o = t11322_p ~/ 67108864;
			int t11321_n = t11322_p % 67108864;
			Uint16List kept_a = t11319_a;
			int kept_o = t11320_o + start;
			int kept_n = t11321_n - start;
			int t11326_p = output.asSpan();
			Uint16List t11323_a = output._items ?? emptyU16;
			int t11324_o = t11326_p ~/ 67108864;
			int t11325_n = t11326_p % 67108864;
			t11323_a.setRange(t11324_o, t11324_o + kept_n, kept_a, kept_o);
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
					int t11331_p = line.asSpan();
					Uint16List t11328_a = line._items ?? emptyU16;
					int t11329_o = t11331_p ~/ 67108864;
					int t11330_n = t11331_p % 67108864;
					FlowchartText.replaceEntities(t11328_a, t11329_o, t11330_n, output);
				} else {
					output.addRange(segment_a, segment_o, segment_n);
				}
				if (end < 0) {
					return;
				}
				output.add(text_a[text_o + end]);
				int t11332_o = text_o + (end + 1);
				int t11333_n = text_n - (end + 1);
				text_a = text_a;
				text_o = t11332_o;
				text_n = t11333_n;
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
				int t11334_o = text_o + (at + 1);
				int t11335_n = text_n - (at + 1);
				text_a = text_a;
				text_o = t11334_o;
				text_n = t11335_n;
				continue;
			}
			Uint16List name_a = text_a;
			int name_o = text_o + (at + 1);
			int name_n = nameEnd - (at + 1);
			Uint16List t11336_a = chars(FlowchartText.isDigits(name_a, name_o, name_n) ? "\ufb02\u00b0\u00b0" : "\ufb02\u00b0");
			output.addRange(t11336_a, 0, t11336_a.length);
			output.addRange(name_a, name_o, name_n);
			output.addRange(chars("\u00b6\u00df"), 0, 2);
			int t11337_o = text_o + (nameEnd + 1);
			int t11338_n = text_n - (nameEnd + 1);
			text_a = text_a;
			text_o = t11337_o;
			text_n = t11338_n;
		}
		output.addRange(text_a, text_o, text_n);
	}

	static bool isDigits(Uint16List text_a, int text_o, int text_n) {
		Uint16List t11339_a = text_a;
		int t11340_o = text_o;
		int t11341_n = text_n;
		for (int t11342_i = 0; t11342_i < t11341_n; t11342_i++) {
			int c = t11339_a[t11340_o + t11342_i];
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
				int t11343_o = text_o + (at + 1);
				int t11344_n = text_n - (at + 1);
				text_a = text_a;
				text_o = t11343_o;
				text_n = t11344_n;
				continue;
			}
			output.add(10);
			int t11345_o = text_o + (lastBreak + 1);
			int t11346_n = text_n - (lastBreak + 1);
			text_a = text_a;
			text_o = t11345_o;
			text_n = t11346_n;
		}
		output.addRange(text_a, text_o, text_n);
	}
}
