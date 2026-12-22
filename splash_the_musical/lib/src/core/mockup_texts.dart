// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupTexts implements IPwtContent {
	late ITextMeasurer measurer;
	static const double LineGap = 0.03271484375;
	static const String Ellipsis = "\u2026";
	final List<MockupTextsEntry> _entries = <MockupTextsEntry>[];

	MockupTexts(ITextMeasurer measurer) {
		this.measurer = measurer;
	}

	int addStringMockupStyle(String text, MockupStyle style) {
		return this.addListMockupStyle(<MockupPiece>[MockupPiece.ofStringMockupStyleMockupNodeBool(text, style, null, false)], style);
	}

	int addListMockupStyle(List<MockupPiece> pieces, MockupStyle style) {
		FontSpec font = MockupTexts.fontOf(style);
		(double, double) t20057_t = this.inlineBox(font, this.lineHeightOf(style, font));
		double strutAbove = t20057_t.$1;
		double strutBelow = t20057_t.$2;
		StringBuffer text = StringBuffer();
		List<MockupSegment> segments = <MockupSegment>[];
		bool keeps = style.keepsSpaces;
		bool space = true;
		List<MockupPiece> t20058_l = pieces;
		int t20059_n = t20058_l.length;
		for (int t20060_i = 0; t20060_i < t20059_n; t20060_i++) {
			MockupPiece piece = t20058_l[t20060_i];
			{
				if (piece.break_) {
					if (!keeps) {
						MockupTexts.trimSpace(text, segments);
					}
					(text..writeCharCode(10));
					space = true;
					continue;
				}
				int start = text.length;
				String t20061_l = piece.text;
				int t20062_n = t20061_l.length;
				for (int t20063_i = 0; t20063_i < t20062_n; t20063_i++) {
					int c = t20061_l.codeUnitAt(t20063_i);
					{
						if (keeps) {
							MockupTexts.keep(text, c);
						} else if (CharIsWhiteSpace.isWhiteSpace(c)) {
							if (!space) {
								(text..writeCharCode(32));
								space = true;
							}
						} else {
							(text..writeCharCode(c));
							space = false;
						}
					}
				}
				if (text.length == start) {
					continue;
				}
				MockupSegment? last = null;
				if (((((segments.length > 0) && ((last = segments[segments.length - 1]) != null)) && (last!.end == start)) && (identical(last!.owner, piece.owner))) && (identical(last!.style, piece.style))) {
					MockupSegment t20065_new = last!.copy();
					t20065_new.length = text.length - last!.start;
					segments[segments.length - 1] = t20065_new;
					continue;
				}
				double above = strutAbove;
				double below = strutBelow;
				MockupNode? t20066_p;
				for (MockupNode? owner = piece.owner; ((t20066_p = owner) != null) && (t20066_p!.isRun == true); owner = owner!.parent) {
					FontSpec ownerFont = MockupTexts.fontOf(owner!.style);
					(double, double) t20068_t = this.inlineBox(ownerFont, this.lineHeightOf(owner!.style, ownerFont));
					double a = t20068_t.$1;
					double b = t20068_t.$2;
					double t20069_d = math.max(above, a);
					double t20070_d = math.max(below, b);
					above = t20069_d;
					below = t20070_d;
				}
				segments.add(MockupSegment(start, text.length - start, piece.style, MockupTexts.fontOf(piece.style), piece.owner, above, below));
			}
		}
		if (!keeps) {
			MockupTexts.trimSpace(text, segments);
		}
		if ((text.length > 0) && (text.toString().codeUnitAt(text.length - 1) == 10)) {
			StringBuilderMembers.setLength(text, text.length - 1);
			MockupTexts.shorten(segments, text.length);
		}
		this._entries.add(MockupTextsEntry(style.uppercase ? InvariantCase.toUpperInvariantString(text.toString()) : text.toString(), List<MockupSegment?>.of(<MockupSegment?>[...segments], growable: false), font, this.lineHeightOf(style, font), strutAbove, style.noWrap, keeps, style.letterSpacing));
		return this._entries.length - 1;
	}

	static void keep(StringBuffer text, int c) {
		if (c == 9) {
			int column = 0;
			while ((column < text.length) && (text.toString().codeUnitAt((text.length - 1) - column) != 10)) {
				column++;
			}
			StringBuilderAppend.append(text, 32, 8 - (column.remainder(8)));
		} else if (c != 13) {
			(text..writeCharCode(c));
		}
	}

	static void trimSpace(StringBuffer text, List<MockupSegment> segments) {
		if ((text.length == 0) || (text.toString().codeUnitAt(text.length - 1) != 32)) {
			return;
		}
		StringBuilderMembers.setLength(text, text.length - 1);
		MockupTexts.shorten(segments, text.length);
	}

	static void shorten(List<MockupSegment> segments, int end) {
		if ((segments.length == 0) || (segments[segments.length - 1].end <= end)) {
			return;
		}
		MockupSegment last = segments[segments.length - 1];
		if (last.start >= end) {
			segments.removeAt(segments.length - 1);
		} else {
			MockupSegment t20071_new = last.copy();
			t20071_new.length = end - last.start;
			segments[segments.length - 1] = t20071_new;
		}
	}

	String text(int index) {
		return this._entries[index].text;
	}

	FontSpec font(int index) {
		return this._entries[index].font;
	}

	double lineHeightInt(int index) {
		return this._entries[index].lineHeight;
	}

	double lineHeightMockupStyle(MockupStyle style) {
		return this.lineHeightOf(style, MockupTexts.fontOf(style));
	}

	double letterSpacing(int index) {
		return this._entries[index].letterSpacing;
	}

	List<MockupSegment> segments(int index) {
		return this._entries[index].segments.cast<MockupSegment>();
	}

	bool hasRuns(int index) {
		MockupTextsEntry entry = this._entries[index];
		List<MockupSegment?> segments = entry.segments;
		return (((segments.length > 1) || ((segments.length == 1) && (segments[0]!.owner != null))) || entry.keepsSpaces) || entry.text.contains(String.fromCharCode(10));
	}

	bool keepsSpaces(int index) {
		return this._entries[index].keepsSpaces;
	}

	(double, double, double) lineBox(int index) {
		MockupTextsEntry entry = this._entries[index];
		(double, double) t20072_t = this.glyphs(entry.font);
		double ascent = t20072_t.$1;
		double height = t20072_t.$2;
		return (entry.strutAbove - ascent, ascent, height);
	}

	double baseline(int index) {
		return this._entries[index].strutAbove;
	}

	(double, double) glyphs(FontSpec font) {
		TextMetrics metrics = this.measurer.measure(chars("x"), 0, 1, font);
		double ascent = MockupTexts.whole(metrics.ascent);
		return (ascent, ascent + MockupTexts.whole(metrics.descent));
	}

	double widthIntCharSpan(int index, Uint16List text_a, int text_o, int text_n) {
		MockupTextsEntry entry = this._entries[index];
		double width = this.measurer.measure(text_a, text_o, text_n, entry.font).width;
		return (entry.letterSpacing == 0.0) ? width : (width + (entry.letterSpacing * (MockupTexts.characters(text_a, text_o, text_n).toDouble())));
	}

	double widthIntIntInt(int index, int start, int end) {
		return this.rangeWidth(this._entries[index], start, end);
	}

	int kept(int index, int start, int length, double room) {
		MockupTextsEntry entry = this._entries[index];
		if (this.rangeWidth(entry, start, start + length) <= (room + 0.01)) {
			return -1;
		}
		double ellipsis = this.widthIntCharSpan(index, chars("\u2026"), 0, 1);
		for (int keep = length - 1; keep > 0; keep--) {
			if ((!CharSurrogate.isHighSurrogate(entry.text.codeUnitAt((start + keep) - 1))) && ((this.rangeWidth(entry, start, start + keep) + ellipsis) <= room)) {
				return keep;
			}
		}
		return 0;
	}

	static int characters(Uint16List text_a, int text_o, int text_n) {
		int count = 0;
		Uint16List t20073_a = text_a;
		int t20074_o = text_o;
		int t20075_n = text_n;
		for (int t20076_i = 0; t20076_i < t20075_n; t20076_i++) {
			int c = t20073_a[t20074_o + t20076_i];
			{
				count += CharSurrogate.isLowSurrogate(c) ? 0 : 1;
			}
		}
		return count;
	}

	double minWidth(int content) {
		MockupTextsEntry entry = this._entries[content];
		if (entry.noWrap) {
			return this.maxWidth(content);
		}
		double widest = 0.0;
		Uint16List text_a = chars(entry.text);
		int text_o = 0;
		int text_n = text_a.length;
		int at = 0;
		while (at < text_n) {
			(int, int) t20077_t = MockupTexts.nextBreak(text_a, text_o, text_n, at);
			int end = t20077_t.$1;
			int next = t20077_t.$2;
			widest = math.max(widest, this.rangeWidth(entry, at, end));
			at = next;
		}
		return widest;
	}

	double maxWidth(int content) {
		MockupTextsEntry entry = this._entries[content];
		Uint16List text_a = chars(entry.text);
		int text_o = 0;
		int text_n = text_a.length;
		double widest = 0.0;
		int start = 0;
		while (true) {
			int end = MockupTexts.hardEnd(text_a, text_o, text_n, start);
			widest = math.max(widest, this.rangeWidth(entry, start, end));
			if (end == text_n) {
				return widest;
			}
			start = end + 1;
		}
	}

	static int hardEnd(Uint16List text_a, int text_o, int text_n, int start) {
		int at = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + start, text_n - start, 10);
		return (at < 0) ? text_n : (start + at);
	}

	double height(int content, double width) {
		List<MockupLine> lines = this.lines(content, width);
		return (lines.length == 0) ? 0.0 : (lines[lines.length - 1].top + lines[lines.length - 1].height);
	}

	List<MockupLine> lines(int index, double width) {
		MockupTextsEntry entry = this._entries[index];
		if ((entry.lines != null) && (entry.linesWidth == width)) {
			return entry.lines!;
		}
		Uint16List text_a = chars(entry.text);
		int text_o = 0;
		int text_n = text_a.length;
		List<MockupLine> lines = <MockupLine>[];
		int from = 0;
		while (text_n > 0) {
			int to = MockupTexts.hardEnd(text_a, text_o, text_n, from);
			this.wrap(entry, lines, from, to, width);
			if (to == text_n) {
				break;
			}
			from = to + 1;
		}
		entry.lines = lines;
		entry.linesWidth = width;
		return lines;
	}

	void wrap(MockupTextsEntry entry, List<MockupLine> lines, int from, int to, double width) {
		if (entry.noWrap || (to == from)) {
			MockupTexts.addLine(entry, lines, from, to, this.rangeWidth(entry, from, to));
			return;
		}
		Uint16List text_a = chars(entry.text);
		int text_o = 0;
		int text_n = to;
		int start = from;
		int end = -1;
		double lineWidth = 0.0;
		int at = from;
		while (at < to) {
			(int, int) t20078_t = MockupTexts.nextBreak(text_a, text_o, text_n, at);
			int pieceEnd = t20078_t.$1;
			int next = t20078_t.$2;
			double candidate = this.rangeWidth(entry, start, pieceEnd);
			if ((end >= 0) && (candidate > (width + 0.01))) {
				MockupTexts.addLine(entry, lines, start, end, lineWidth);
				start = at;
				candidate = this.rangeWidth(entry, start, pieceEnd);
			}
			end = pieceEnd;
			lineWidth = candidate;
			at = next;
		}
		MockupTexts.addLine(entry, lines, start, end, lineWidth);
	}

	void fragments(int index, MockupLine line, List<MockupFragment> into) {
		MockupTextsEntry entry = this._entries[index];
		int end = line.start + line.length;
		List<MockupSegment?> t20079_a = entry.segments;
		int t20080_o = 0;
		int t20081_n = entry.segments.length;
		for (int t20082_i = 0; t20082_i < t20081_n; t20082_i++) {
			MockupSegment segment = t20079_a[t20080_o + t20082_i]!;
			{
				int from = math.max(line.start, segment.start);
				int to = math.min(end, segment.end);
				if (to > from) {
					into.add(MockupFragment.ofMockupSegmentIntIntDoubleDouble(segment, from, to - from, this.rangeWidth(entry, line.start, from), this.rangeWidth(entry, from, to)));
				}
			}
		}
	}

	static void addLine(MockupTextsEntry entry, List<MockupLine> lines, int start, int end, double width) {
		double above = entry.strutAbove;
		double below = entry.lineHeight - entry.strutAbove;
		List<MockupSegment?> t20083_a = entry.segments;
		int t20084_o = 0;
		int t20085_n = entry.segments.length;
		for (int t20086_i = 0; t20086_i < t20085_n; t20086_i++) {
			MockupSegment segment = t20083_a[t20084_o + t20086_i]!;
			{
				if ((segment.start < end) && (segment.end > start)) {
					above = math.max(above, segment.above);
					below = math.max(below, segment.below);
				}
			}
		}
		double top = (lines.length == 0) ? 0.0 : (lines[lines.length - 1].top + lines[lines.length - 1].height);
		lines.add(MockupLine.ofIntIntDoubleDoubleDoubleDouble(start, end - start, width, top, above + below, above));
	}

	double rangeWidth(MockupTextsEntry entry, int start, int end) {
		if (end <= start) {
			return 0.0;
		}
		Uint16List text_a = chars(entry.text);
		int text_o = 0;
		int text_n = text_a.length;
		double width = 0.0;
		List<MockupSegment?> t20087_a = entry.segments;
		int t20088_o = 0;
		int t20089_n = entry.segments.length;
		for (int t20090_i = 0; t20090_i < t20089_n; t20090_i++) {
			MockupSegment segment = t20087_a[t20088_o + t20090_i]!;
			{
				int from = math.max(start, segment.start);
				int to = math.min(end, segment.end);
				if (to > from) {
					width += this.measurer.measure(text_a, text_o + from, to - from, segment.font).width;
				}
			}
		}
		return (entry.letterSpacing == 0.0) ? width : (width + (entry.letterSpacing * (MockupTexts.characters(text_a, text_o + start, end - start).toDouble())));
	}

	static FontSpec fontOf(MockupStyle style) {
		return FontSpec.ofStringDoubleIntFontStyle(style.fontFamily, style.fontSize, style.fontWeight, style.italic ? 1 : 0);
	}

	double lineHeightOf(MockupStyle style, FontSpec font) {
		if (style.lineHeight == 0.0) {
			TextMetrics metrics = this.measurer.measure(chars("x"), 0, 1, font);
			return (MockupTexts.whole(metrics.ascent) + MockupTexts.whole(metrics.descent)) + MockupTexts.whole(0.03271484375 * font.size);
		}
		return style.lineHeightIsFactor ? (style.lineHeight * font.size) : style.lineHeight;
	}

	(double, double) inlineBox(FontSpec font, double lineHeight) {
		(double, double) t20091_t = this.glyphs(font);
		double ascent = t20091_t.$1;
		double height = t20091_t.$2;
		double above = ((lineHeight - height) / 2.0).floorToDouble() + ascent;
		return (above, lineHeight - above);
	}

	static (int, int) nextBreak(Uint16List text_a, int text_o, int text_n, int from) {
		for (int i = from; i < (text_n - 1); i++) {
			int c = text_a[text_o + i];
			int next = text_a[text_o + (i + 1)];
			if ((c == 32) || (c == 10)) {
				return (i, i + 1);
			}
			if ((next == 32) || (next == 10)) {
				continue;
			}
			bool breaks = (c == 45) ? (((i > from) && CharCategory.isLetterOrDigit(text_a[text_o + (i - 1)])) && CharCategory.isLetter(next)) : (((c == 63) || (c == 33)) ? CharCategory.isLetterOrDigit(next) : ((c == 8211) ? true : ((c == 8212) ? (next != 8212) : (next == 8212))));
			if (breaks) {
				return (i + 1, i + 1);
			}
		}
		return (text_n, text_n);
	}

	static double whole(double value) {
		return MathRound.roundIn(value, 0, 1);
	}
}
