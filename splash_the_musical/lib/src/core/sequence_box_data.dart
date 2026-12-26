// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SequenceBoxData {
	static const String Transparent = "transparent";
	static final SearchValues LineTerminators = SearchValues(Uint16List.fromList([10, 13, 8232, 8233]), 0, 4);
	static final Set<String> Keywords = <String>{"transparent", "currentcolor", "inherit", "initial", "unset", "revert", "accentcolor", "accentcolortext", "activetext", "buttonborder", "buttonface", "buttontext", "canvas", "canvastext", "field", "fieldtext", "graytext", "highlight", "highlighttext", "linktext", "mark", "marktext", "selecteditem", "selecteditemtext", "visitedtext", "activeborder", "activecaption", "appworkspace", "background", "buttonhighlight", "buttonshadow", "captiontext", "inactiveborder", "inactivecaption", "inactivecaptiontext", "infobackground", "infotext", "menu", "menutext", "scrollbar", "threeddarkshadow", "threedface", "threedhighlight", "threedlightshadow", "threedshadow", "window", "windowframe", "windowtext"};

	static void parse(Uint16List line_a, int line_o, int line_n, List<Uint16List?> color_a, Int32List color_o, Int32List color_n, List<Uint16List?> title_a, Int32List title_o, Int32List title_n, List<bool?> wrap) {
		int t14720_o = 0;
		int t14721_n = 0;
		color_a[0] = Uint16List.fromList([]);
		color_o[0] = t14720_o;
		color_n[0] = t14721_n;
		int t14722_o = 0;
		int t14723_n = 0;
		title_a[0] = Uint16List.fromList([]);
		title_o[0] = t14722_o;
		title_n[0] = t14723_n;
		wrap[0] = null;
		if (SearchValues.containsAny(line_a, line_o, line_n, SequenceBoxData.LineTerminators)) {
			return;
		}
		int first = SequenceBoxData.functionLength(line_a, line_o, line_n);
		if (first == 0) {
			while ((first < line_n) && FlowchartText.isWordChar(line_a[line_o + first])) {
				first++;
			}
		}
		Uint16List rest_a = line_a;
		int rest_o = line_o + first;
		int rest_n = line_n - first;
		int t14727_p = StateLexer.trim(line_a, line_o, first);
		Uint16List? t14724_a = line_a;
		int t14725_o = t14727_p ~/ 67108864;
		int t14726_n = t14727_p % 67108864;
		color_a[0] = t14724_a;
		color_o[0] = t14725_o;
		color_n[0] = t14726_n;
		bool hasTitle = !(rest_n == 0);
		int titleText_p = StateLexer.trim(rest_a, rest_o, rest_n);
		Uint16List titleText_a = rest_a;
		int titleText_o = titleText_p ~/ 67108864;
		int titleText_n = titleText_p % 67108864;
		if ((!(color_n[0] == 0)) && (!SequenceBoxData.supportsColor(color_a[0]!, color_o[0], color_n[0]))) {
			int t14728_o = 0;
			int t14729_n = 0;
			color_a[0] = Uint16List.fromList([]);
			color_o[0] = t14728_o;
			color_n[0] = t14729_n;
			hasTitle = true;
			int t14733_p = StateLexer.trim(line_a, line_o, line_n);
			Uint16List t14730_a = line_a;
			int t14731_o = t14733_p ~/ 67108864;
			int t14732_n = t14733_p % 67108864;
			titleText_a = t14730_a;
			titleText_o = t14731_o;
			titleText_n = t14732_n;
		}
		if (hasTitle) {
			int t14737_p = SequenceText.parseMessage(titleText_a, titleText_o, titleText_n, wrap);
			Uint16List? t14734_a = titleText_a;
			int t14735_o = t14737_p ~/ 67108864;
			int t14736_n = t14737_p % 67108864;
			title_a[0] = t14734_a;
			title_o[0] = t14735_o;
			title_n[0] = t14736_n;
		}
	}

	static int functionLength(Uint16List line_a, int line_o, int line_n) {
		if ((!CharSpan.startsWithCharSpanCharSpan(line_a, line_o, line_n, chars("rgb"), 0, 3)) && (!CharSpan.startsWithCharSpanCharSpan(line_a, line_o, line_n, chars("hsl"), 0, 3))) {
			return 0;
		}
		int at = ((line_n > 3) && (line_a[line_o + 3] == 97)) ? 4 : 3;
		while (true) {
			int open = at;
			while ((open < line_n) && PreambleParser.isSpace(line_a[line_o + open])) {
				open++;
			}
			if ((open < line_n) && (line_a[line_o + open] == 40)) {
				int close = CharSpan.lastIndexOfCharSpanChar(line_a, line_o, line_n, 41);
				return (close > open) ? (close + 1) : 0;
			}
			if (at == 4) {
				at = 3;
				continue;
			}
			return 0;
		}
	}

	static bool supportsColor(Uint16List color_a, int color_o, int color_n) {
		int lower_n = 32;
		int lower_o = stack.allocU16(lower_n);
		Uint16List lower_a = stack.u16;
		final lower_ma = lower_a;
		final lower_mo = lower_o;
		try {
			if ((color_n <= lower_n) && (SpanIndexOf.indexOfCharSpanChar(color_a, color_o, color_n, 40) < 0)) {
				int length = InvariantCase.toLowerInvariantCharSpanCharSpan(color_a, color_o, color_n, lower_a, lower_o, lower_n);
				Uint16List name_a = lower_a;
				int name_o = lower_o;
				int name_n = length;
				return CssDeclaration.ColorNames.contains(String.fromCharCodes(name_a, name_o, name_o + name_n)) || SequenceBoxData.Keywords.contains(String.fromCharCodes(name_a, name_o, name_o + name_n));
			}
			return SequenceBoxData.isColorFunction(color_a, color_o, color_n);
		} finally {
			stack.freeU16(lower_ma, lower_mo);
		}
	}

	static bool isColorFunction(Uint16List color_a, int color_o, int color_n) {
		int open = SpanIndexOf.indexOfCharSpanChar(color_a, color_o, color_n, 40);
		if ((open < 3) || (color_a[color_o + (color_n - 1)] != 41)) {
			return false;
		}
		Uint16List name_a = color_a;
		int name_o = color_o;
		int name_n = open;
		bool hsl = CharSpan.isText(name_a, name_o, name_n, "hsl") || CharSpan.isText(name_a, name_o, name_n, "hsla");
		if ((!hsl) && (!(CharSpan.isText(name_a, name_o, name_n, "rgb") || CharSpan.isText(name_a, name_o, name_n, "rgba")))) {
			return false;
		}
		Uint16List inner_a = color_a;
		int inner_o = color_o + (open + 1);
		int inner_n = (color_n - 1) - (open + 1);
		if (CharSpan.indexOfAnyCharSpanCharChar(inner_a, inner_o, inner_n, 40, 41) >= 0) {
			return false;
		}
		return (SpanIndexOf.indexOfCharSpanChar(inner_a, inner_o, inner_n, 44) >= 0) ? SequenceBoxData.isLegacy(inner_a, inner_o, inner_n, hsl) : SequenceBoxData.isModern(inner_a, inner_o, inner_n, hsl);
	}

	static bool isLegacy(Uint16List inner_a, int inner_o, int inner_n, bool hsl) {
		List<Range?> t14738_a = Range.newArray(5);
		List<Range?> parts_a = t14738_a;
		int parts_o = 0;
		int parts_n = t14738_a.length;
		int count = CharSpan.splitCharSpanRangeSpanCharBoolBool(inner_a, inner_o, inner_n, parts_a, parts_o, parts_n, 44, false, false);
		if (!((count == 3) || (count == 4))) {
			return false;
		}
		int percentages = 0;
		for (int i = 0; i < count; i++) {
			int part__p = StateLexer.trim(inner_a, inner_o + parts_a[parts_o + i]!.offsetIn(inner_n), parts_a[parts_o + i]!.lengthIn(inner_n));
			Uint16List part__a = inner_a;
			int part__o = part__p ~/ 67108864;
			int part__n = part__p % 67108864;
			if ((part__n == 0) || (CharSpan.indexOfAnyCharSpanCharCharChar(part__a, part__o, part__n, 32, 9, 47) >= 0)) {
				return false;
			}
			int kind = SequenceBoxData.value(part__a, part__o, part__n);
			if (i == 3) {
				if (!((kind == 1) || (kind == 2))) {
					return false;
				}
			} else if (hsl) {
				if ((i == 0) ? (!((kind == 1) || (kind == 3))) : (kind != 2)) {
					return false;
				}
			} else if ((kind == 1) || (kind == 2)) {
				percentages += (kind == 2) ? 1 : 0;
			} else {
				return false;
			}
		}
		int t14739_p = 0;
		return hsl || (((t14739_p = percentages) == 0) || (t14739_p == 3));
	}

	static bool isModern(Uint16List inner_a, int inner_o, int inner_n, bool hsl) {
		int values = 0;
		bool slash = false;
		int alpha = 0;
		Uint16List t14740_a = inner_a;
		int t14741_o = inner_o;
		int t14742_n = inner_n;
		Uint16List t14743_a = chars(" \t\n\u000c/");
		int t14744_o = 0;
		int t14745_n = 5;
		int t14746_s = 0;
		int t14747_e = CharSpan.splitAnyEnd(t14740_a, t14741_o, t14742_n, t14746_s, t14743_a, t14744_o, t14745_n);
		for (; t14746_s <= t14742_n; t14746_s = t14747_e + 1, t14747_e = CharSpan.splitAnyEnd(t14740_a, t14741_o, t14742_n, t14746_s, t14743_a, t14744_o, t14745_n)) {
			{
				Uint16List word_a = inner_a;
				int word_o = inner_o + t14746_s;
				int word_n = t14747_e - t14746_s;
				int end = t14747_e;
				bool isSlash = (end < inner_n) && (inner_a[inner_o + end] == 47);
				if (!(word_n == 0)) {
					int kind = SequenceBoxData.value(word_a, word_o, word_n);
					if (slash) {
						if ((alpha > 0) || (!(((kind == 1) || (kind == 2)) || (kind == 4)))) {
							return false;
						}
						alpha++;
					} else {
						bool allowed = (hsl && (values == 0)) ? (((kind == 1) || (kind == 3)) || (kind == 4)) : (((kind == 1) || (kind == 2)) || (kind == 4));
						if ((!allowed) || (values == 3)) {
							return false;
						}
						values++;
					}
				}
				if (isSlash) {
					if (slash || (values != 3)) {
						return false;
					}
					slash = true;
				}
			}
		}
		return (values == 3) && ((!slash) || (alpha == 1));
	}

	static int value(Uint16List text_a, int text_o, int text_n) {
		if (CharSpan.sequenceEqualIgnoreCase(text_a, text_o, text_n, chars("none"), 0, 4)) {
			return 4;
		}
		int at = 0;
		int t14748_p = 0;
		if ((at < text_n) && (((t14748_p = text_a[text_o + at]) == 43) || (t14748_p == 45))) {
			at++;
		}
		int digits = 0;
		while ((at < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + at])) {
			at++;
			digits++;
		}
		if ((at < text_n) && (text_a[text_o + at] == 46)) {
			int fraction = 0;
			at++;
			while ((at < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + at])) {
				at++;
				fraction++;
			}
			if (fraction == 0) {
				return 0;
			}
			digits += fraction;
		}
		if (digits == 0) {
			return 0;
		}
		int t14749_p = 0;
		int t14750_p = 0;
		if ((((at + 1) < text_n) && (((t14749_p = text_a[text_o + at]) == 101) || (t14749_p == 69))) && (CharIsAscii.isAsciiDigit(text_a[text_o + (at + 1)]) || (((((t14750_p = text_a[text_o + (at + 1)]) == 43) || (t14750_p == 45)) && ((at + 2) < text_n)) && CharIsAscii.isAsciiDigit(text_a[text_o + (at + 2)])))) {
			int t14751_p;
			at += (((t14751_p = text_a[text_o + (at + 1)]) == 43) || (t14751_p == 45)) ? 2 : 1;
			while ((at < text_n) && CharIsAscii.isAsciiDigit(text_a[text_o + at])) {
				at++;
			}
		}
		Uint16List unit_a = text_a;
		int unit_o = text_o + at;
		int unit_n = text_n - at;
		if (unit_n == 0) {
			return 1;
		}
		if (CharSpan.isText(unit_a, unit_o, unit_n, "%")) {
			return 2;
		}
		return (((CharSpan.sequenceEqualIgnoreCase(unit_a, unit_o, unit_n, chars("deg"), 0, 3) || CharSpan.sequenceEqualIgnoreCase(unit_a, unit_o, unit_n, chars("grad"), 0, 4)) || CharSpan.sequenceEqualIgnoreCase(unit_a, unit_o, unit_n, chars("rad"), 0, 3)) || CharSpan.sequenceEqualIgnoreCase(unit_a, unit_o, unit_n, chars("turn"), 0, 4)) ? 3 : 0;
	}
}
