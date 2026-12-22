// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FlowchartLabelText {
	static const double LayoutUnit = 64.0;
	static const int NoBreakSpace = 160;
	static const int EnDash = 8211;
	static const int EmDash = 8212;

	static List<List<LabelRun>> lines(String label, int type, bool html, bool autoWrap) {
		List<List<LabelRun>> lines = <List<LabelRun>>[];
		bool markdown = type == 2;
		List<String> t10230_l = FlowchartLabelText.segments(label, markdown);
		int t10231_n = t10230_l.length;
		for (int t10232_i = 0; t10232_i < t10231_n; t10232_i++) {
			String segment = t10230_l[t10232_i];
			{
				List<LabelRun> runs = <LabelRun>[];
				if (markdown) {
					List<(String, bool, bool)> t10233_l = FlowchartLabelText.markdownRuns(StringTrim.trimStringChar(segment, 32));
					int t10234_n = t10233_l.length;
					for (int t10235_i = 0; t10235_i < t10234_n; t10235_i++) {
						(String, bool, bool) t10236_e = t10233_l[t10235_i];
						String text = t10236_e.$1;
						bool bold = t10236_e.$2;
						bool italic = t10236_e.$3;
						{
							String shown = (html && (!autoWrap)) ? StringReplace.replaceStringCharChar(text!, 32, 160) : text!;
							FlowchartLabelText.addRun(runs, FlowchartLabels.markdownRunText(shown, html), bold, italic);
						}
					}
				} else {
					FlowchartLabelText.addRun(runs, FlowchartLabels.textStringFlowchartLabelTypeBoolList(segment, type, html, null), false, false);
				}
				FlowchartLabelText.trim(runs);
				if ((html && (runs.length > 0)) && FlowchartLabelText.startsWithIconAndSpace(segment)) {
					LabelRun spacedFirst = runs[0].copy();
					spacedFirst.text = " ${runs[0].text}";
					runs[0] = spacedFirst;
					runs.insert(0, LabelRun.ofStringBoolBool("", false, false));
				}
				if ((markdown && (lines.length == 0)) && (runs.length == 0)) {
					continue;
				}
				lines.add(runs);
			}
		}
		while ((lines.length > 0) && (lines[lines.length - 1].length == 0)) {
			lines.removeAt(lines.length - 1);
		}
		return lines;
	}

	static FlowchartLabelBox measure(List<List<LabelRun>> lines, FlowchartFont font, double wrapWidth, double minWidth, bool html, double inset) {
		if (lines.length == 0) {
			return html ? (FlowchartLabelBox(<List<LabelRun>>[], minWidth, 0.0, 0.0, true)) : FlowchartLabelBox.empty(false);
		}
		if (html) {
			double unwrapped = 0.0;
			List<List<LabelRun>> t10237_l = lines;
			int t10238_n = t10237_l.length;
			for (int t10239_i = 0; t10239_i < t10238_n; t10239_i++) {
				List<LabelRun> line = t10237_l[t10239_i];
				{
					font.checkpoint.check(0, 0);
					double lineWidth = 2.0 * inset;
					for (int i = 0; i < line.length; i++) {
						LabelRun run = line[i];
						if ((i == 1) && (line[0].text.length == 0)) {
							LabelRun t10240_new = run.copy();
							t10240_new.text = StringTrim.trimStartStringChar(run.text, 32);
							run = t10240_new;
						}
						lineWidth += FlowchartLabelText.ceiling(font.width(run));
					}
					unwrapped = math.max(unwrapped, lineWidth);
				}
			}
			double lineHeight = font.size * 1.5;
			if (unwrapped < wrapWidth) {
				FlowchartLabelBox t10241_new = FlowchartLabelBox(lines, math.max(unwrapped, minWidth), (lineHeight * (lines.length.toDouble())) + (2.0 * inset), lineHeight, true);
				t10241_new.inset = inset;
				return t10241_new;
			}
			double minContent = 0.0;
			List<List<LabelRun>> t10242_l = lines;
			int t10243_n = t10242_l.length;
			for (int t10244_i = 0; t10244_i < t10243_n; t10244_i++) {
				List<LabelRun> line = t10242_l[t10244_i];
				{
					double start = 0.0;
					List<FlowchartLabelTextWord> t10245_l = FlowchartLabelText.words(line, font);
					int t10246_n = t10245_l.length;
					for (int t10247_i = 0; t10247_i < t10246_n; t10247_i++) {
						FlowchartLabelTextWord word = t10245_l[t10247_i];
						{
							double end = (start + FlowchartLabelText.lineWidth(word.runs, font)) + word.trailing;
							minContent = math.max(minContent, FlowchartLabelText.ceiling(end) - FlowchartLabelText.ceiling(start));
							start = end;
						}
					}
				}
			}
			double width = math.max(wrapWidth, minContent + (2.0 * inset));
			List<List<LabelRun>> wrappedLines = <List<LabelRun>>[];
			List<List<double>?> shifts = List<List<double>?>.filled(1, null);
			shifts[0] = null;
			List<List<LabelRun>> t10248_l = lines;
			int t10249_n = t10248_l.length;
			for (int t10250_i = 0; t10250_i < t10249_n; t10250_i++) {
				List<LabelRun> line = t10248_l[t10250_i];
				{
					listAddRange(wrappedLines, FlowchartLabelText.wrapListFlowchartFontDoubleRefListInt(line, font, width - (2.0 * inset), shifts, wrappedLines.length));
				}
			}
			while ((shifts[0] != null) && (shifts[0]!.length < wrappedLines.length)) {
				shifts[0]!.add(0.0);
			}
			FlowchartLabelBox t10251_new = FlowchartLabelBox(wrappedLines, math.max(width, minWidth), (lineHeight * (wrappedLines.length.toDouble())) + (2.0 * inset), lineHeight, true);
			t10251_new.lineShifts = shifts[0];
			t10251_new.inset = inset;
			return t10251_new;
		}
		List<List<LabelRun>> wrapped = <List<LabelRun>>[];
		double widest = 0.0;
		List<List<LabelRun>> t10252_l = lines;
		int t10253_n = t10252_l.length;
		for (int t10254_i = 0; t10254_i < t10253_n; t10254_i++) {
			List<LabelRun> line = t10252_l[t10254_i];
			{
				List<List<LabelRun>> t10255_l = FlowchartLabelText.wrapListFlowchartFontDouble(line, font, wrapWidth);
				int t10256_n = t10255_l.length;
				for (int t10257_i = 0; t10257_i < t10256_n; t10257_i++) {
					List<LabelRun> part_ = t10255_l[t10257_i];
					{
						widest = math.max(widest, FlowchartLabelText.lineWidth(part_, font));
						wrapped.add(part_);
					}
				}
			}
		}
		double svgLineHeight = font.size * 1.1;
		return FlowchartLabelBox(wrapped, widest, svgLineHeight * (wrapped.length.toDouble()), svgLineHeight, false);
	}

	static FlowchartLabelBox measureSvg(List<List<LabelRun>> lines, FlowchartFont font, double wrapWidth, double minWidth, bool background) {
		List<List<LabelRun>> wrapped = <List<LabelRun>>[];
		List<List<LabelRun>> t10258_l = lines;
		int t10259_n = t10258_l.length;
		for (int t10260_i = 0; t10260_i < t10259_n; t10260_i++) {
			List<LabelRun> line = t10258_l[t10260_i];
			{
				if (FlowchartLabelText.svgLineWidth(line, font) <= wrapWidth) {
					wrapped.add(FlowchartLabelText.spaced(line));
				} else {
					List<List<LabelRun>> t10261_l = FlowchartLabelText.splitLineToFitWidth(line, font, wrapWidth);
					int t10262_n = t10261_l.length;
					for (int t10263_i = 0; t10263_i < t10262_n; t10263_i++) {
						List<LabelRun> part_ = t10261_l[t10263_i];
						{
							wrapped.add(FlowchartLabelText.spaced(part_));
						}
					}
				}
			}
		}
		double lineHeight = font.size * 1.1;
		int first = -1;
		int last = -1;
		double width = 0.0;
		for (int i = 0; i < wrapped.length; i++) {
			double lineWidth = 0.0;
			List<LabelRun> t10264_l = wrapped[i];
			int t10265_n = t10264_l.length;
			for (int t10266_i = 0; t10266_i < t10265_n; t10266_i++) {
				LabelRun word = t10264_l[t10266_i];
				{
					lineWidth += (font.width(word) * 64.0).ceilToDouble() / 64.0;
				}
			}
			if (wrapped[i].length > 0) {
				first = (first < 0) ? i : first;
				last = i;
			}
			width = math.max(width, lineWidth);
		}
		double height = 0.0;
		double top = 0.0;
		if (first >= 0) {
			TextMetrics metrics = font.metrics("");
			double ascent = (metrics.ascent + 0.5).floorToDouble();
			top = (((first.toDouble()) * lineHeight) + font.size) - ascent;
			height = ((((last - first).toDouble()) * lineHeight) + ascent) + (metrics.descent + 0.5).floorToDouble();
		}
		if (background) {
			width += 4.0;
			height += 4.0;
			top -= 2.0;
		}
		width = math.max(width, minWidth);
		FlowchartLabelBox t10267_new = FlowchartLabelBox(wrapped, width, height, lineHeight, false);
		t10267_new.x = (-width) / 2.0;
		t10267_new.y = top;
		return t10267_new;
	}

	static List<LabelRun> spaced(List<LabelRun> words) {
		List<LabelRun> spaced = <LabelRun>[];
		for (int i = 0; i < words.length; i++) {
			LabelRun word = words[i];
			if (i != 0) {
				LabelRun t10268_new = word.copy();
				t10268_new.text = " ${word.text}";
				word = t10268_new;
			}
			spaced.add(word);
		}
		return spaced;
	}

	static double svgLineWidth(List<LabelRun> words, FlowchartFont font) {
		double width = 0.0;
		for (int i = 0; i < words.length; i++) {
			LabelRun word = words[i];
			if (i != 0) {
				LabelRun t10269_new = word.copy();
				t10269_new.text = " ${word.text}";
				word = t10269_new;
			}
			width += font.width(word);
		}
		return width;
	}

	static List<List<LabelRun>> splitLineToFitWidth(List<LabelRun> line, FlowchartFont font, double width) {
		LinkedList<LabelRun> words = LinkedList<LabelRun>.ofIEnumerable(line);
		List<List<LabelRun>> lines = <List<LabelRun>>[];
		List<LabelRun> current = <LabelRun>[];
		LinkedListNode<LabelRun>? node = null;
		while ((node = words.first) != null) {
			font.checkpoint.check(0, 0);
			LabelRun next = node!.value;
			words.removeFirst();
			List<LabelRun> candidate = <LabelRun>[...current, next];
			if (FlowchartLabelText.svgLineWidth(candidate, font) <= width) {
				current = candidate;
				continue;
			}
			if (current.length > 0) {
				lines.add(current);
				words.addFirst(next);
			} else if (next.text.length > 0) {
				(LabelRun, LabelRun) t10271_t = FlowchartLabelText.splitWordToFitWidth(next, font, width);
				LabelRun fits = t10271_t.$1;
				LabelRun rest = t10271_t.$2;
				lines.add(<LabelRun>[fits]);
				if (rest.text.length > 0) {
					words.addFirst(rest);
				}
			}
			current = <LabelRun>[];
		}
		if (current.length > 0) {
			lines.add(current);
		}
		return lines;
	}

	static (LabelRun, LabelRun) splitWordToFitWidth(LabelRun word, FlowchartFont font, double width) {
		int used = 0;
		TextElementEnumerator enumerator = StringInfo.getTextElementEnumerator(word.text);
		while (enumerator.moveNext()) {
			font.checkpoint.check(0, 0);
			int end = enumerator.elementIndex + enumerator.getTextElement().length;
			LabelRun t10272_new = word.copy();
			t10272_new.text = word.text.substring(0, end);
			if (font.width(t10272_new) > width) {
				break;
			}
			used = end;
		}
		if (used == 0) {
			used = StringInfo.getNextTextElementLength(word.text);
		}
		LabelRun head = word.copy();
		head.text = word.text.substring(0, used);
		LabelRun tail = word.copy();
		tail.text = word.text.substring(used, word.text.length);
		return (head, tail);
	}

	static double lineWidth(List<LabelRun> line, FlowchartFont font) {
		double width = 0.0;
		List<LabelRun> t10273_l = line;
		int t10274_n = t10273_l.length;
		for (int t10275_i = 0; t10275_i < t10274_n; t10275_i++) {
			LabelRun run = t10273_l[t10275_i];
			{
				width += font.width(run);
			}
		}
		return width;
	}

	static List<List<LabelRun>> wrapListFlowchartFontDouble(List<LabelRun> line, FlowchartFont font, double width) {
		List<List<double>?> shifts = List<List<double>?>.filled(1, null);
		shifts[0] = null;
		return FlowchartLabelText.wrapListFlowchartFontDoubleRefListInt(line, font, width, shifts, 0);
	}

	static List<List<LabelRun>> wrapListFlowchartFontDoubleRefListInt(List<LabelRun> line, FlowchartFont font, double width, List<List<double>?> shifts, int first) {
		if ((width == double.infinity) || (FlowchartLabelText.lineWidth(line, font) <= width)) {
			return <List<LabelRun>>[line];
		}
		List<List<LabelRun>> result = <List<LabelRun>>[];
		List<LabelRun> current = <LabelRun>[];
		double trailing = 0.0;
		List<FlowchartLabelTextWord> t10276_l = FlowchartLabelText.words(line, font);
		int t10277_n = t10276_l.length;
		for (int t10278_i = 0; t10278_i < t10277_n; t10278_i++) {
			FlowchartLabelTextWord word = t10276_l[t10278_i];
			{
				font.checkpoint.check(0, 0);
				List<LabelRun> candidate = List.of(current);
				FlowchartLabelText.append(candidate, word.runs, word.spaced && (current.length > 0));
				if ((current.length > 0) && ((FlowchartLabelText.lineWidth(candidate, font) + word.trailing) > width)) {
					result.add(current);
					if (word.spaced && (trailing > 0.0)) {
						shifts[0] = shifts[0] ?? (<double>[]);
						while (shifts[0]!.length < ((first + result.length) - 1)) {
							shifts[0]!.add(0.0);
						}
						shifts[0]!.add((-trailing) / 2.0);
					}
					current = <LabelRun>[];
					FlowchartLabelText.append(current, word.runs, false);
				} else {
					current = candidate;
				}
				trailing = word.trailing;
			}
		}
		if (current.length > 0) {
			result.add(current);
		}
		return result;
	}

	static void append(List<LabelRun> line, List<LabelRun> runs, bool spaced) {
		for (int i = 0; i < runs.length; i++) {
			LabelRun run = runs[i];
			if ((i == 0) && spaced) {
				LabelRun t10279_new = run.copy();
				t10279_new.text = " ${run.text}";
				run = t10279_new;
			}
			if ((((line.length > 0) && (line[line.length - 1].text.length > 0)) && (line[line.length - 1].bold == run.bold)) && (line[line.length - 1].italic == run.italic)) {
				LabelRun joined = line[line.length - 1].copy();
				joined.text = "${line[line.length - 1].text}${run.text}";
				line[line.length - 1] = joined;
			} else {
				line.add(run);
			}
		}
	}

	static List<FlowchartLabelTextWord> words(List<LabelRun> line, FlowchartFont font) {
		List<FlowchartLabelTextWord> words = <FlowchartLabelTextWord>[];
		FlowchartLabelTextWord? current = null;
		bool spaced = false;
		int before = 32;
		int beforeThat = 32;
		StringBuffer piece = StringBuffer();
		void flush(LabelRun run) {
			if (piece.length == 0) {
				return;
			}
			if (current == null) {
				current = FlowchartLabelTextWord(spaced && (words.length > 0));
				words.add(current!);
				spaced = false;
			}
			LabelRun t10280_new = run.copy();
			t10280_new.text = piece.toString();
			current!.runs.add(t10280_new);
			(piece..clear());
		}
		List<LabelRun> t10281_l = line;
		int t10282_n = t10281_l.length;
		for (int t10283_i = 0; t10283_i < t10282_n; t10283_i++) {
			LabelRun run = t10281_l[t10283_i];
			{
				if (run.text.length == 0) {
					current = FlowchartLabelTextWord(spaced && (words.length > 0));
					current!.runs.add(run);
					words.add(current!);
					spaced = false;
					continue;
				}
				String t10284_l = run.text;
				int t10285_n = t10284_l.length;
				for (int t10286_i = 0; t10286_i < t10285_n; t10286_i++) {
					int c = t10284_l.codeUnitAt(t10286_i);
					{
						if (c == 32) {
							flush(run);
							if ((current != null) && (!spaced)) {
								LabelRun t10287_new = run.copy();
								t10287_new.text = " ";
								current!.trailing = font.width(t10287_new);
							}
							current = null;
							spaced = true;
						} else if (((current != null) || (piece.length > 0)) && FlowchartLabelText.breakBetween(beforeThat, before, c)) {
							flush(run);
							current = null;
						}
						if (c != 32) {
							(piece..writeCharCode(c));
						}
						beforeThat = before;
						before = c;
					}
				}
				flush(run);
			}
		}
		return words;
	}

	static bool breakBetween(int beforeThat, int before, int c) {
		return ((((((((before == 45) && (beforeThat != 32)) && (c != 45)) && (!CharIsAscii.isAsciiDigit(c))) || (((((before == 46) || (before == 44)) || (before == 58)) || (before == 59)) && (((c == 40) || (c == 91)) || (c == 123)))) || (before == 8211)) || ((before == 8212) != (c == 8212))) || FlowchartLabelText.ideographic(before)) || FlowchartLabelText.ideographic(c);
	}

	static bool ideographic(int c) {
		return (((c >= 12352) && (c <= 12543)) || ((c >= 19968) && (c <= 40959))) || ((c >= 44032) && (c <= 55215));
	}

	static bool startsWithIconAndSpace(String segment) {
		Uint16List t10288_a = chars(segment);
		int t10289_p = CharSpan.trimStartCharSpan(t10288_a, 0, segment.length);
		int t10290_o = t10289_p ~/ 67108864;
		int t10291_n = t10289_p % 67108864;
		Uint16List text_a = t10288_a;
		int text_o = t10290_o;
		int text_n = t10291_n;
		int length = ((text_n > 0) && (text_a[text_o] == 102)) ? FlowchartLabels.iconLength(text_a, text_o, text_n, Int32List(1)) : 0;
		return ((length > 0) && (length < text_n)) && CharIsWhiteSpace.isWhiteSpace(text_a[text_o + length]);
	}

	static double ceiling(double width) {
		return (width * 64.0).ceilToDouble() / 64.0;
	}

	static void addRun(List<LabelRun> runs, String text, bool bold, bool italic) {
		String collapsed = FlowchartLabelText.collapse(text);
		if (collapsed.length > 0) {
			runs.add(LabelRun.ofStringBoolBool(collapsed, bold, italic));
		}
	}

	static String collapse(String text) {
		int t10292_b = text.length;
		StringBuffer builder = StringBuffer();
		bool space = false;
		String t10293_l = text;
		int t10294_n = t10293_l.length;
		for (int t10295_i = 0; t10295_i < t10294_n; t10295_i++) {
			int c = t10293_l.codeUnitAt(t10295_i);
			{
				if (((((c == 32) || (c == 9)) || (c == 10)) || (c == 13)) || (c == 12)) {
					space = true;
					continue;
				}
				if (space) {
					(builder..writeCharCode(32));
					space = false;
				}
				(builder..writeCharCode(c));
			}
		}
		if (space) {
			(builder..writeCharCode(32));
		}
		return builder.toString();
	}

	static void trim(List<LabelRun> runs) {
		while (runs.length > 0) {
			String text = StringTrim.trimStartStringChar(runs[0].text, 32);
			if (text.length > 0) {
				LabelRun trimmed = runs[0].copy();
				trimmed.text = text;
				runs[0] = trimmed;
				break;
			}
			runs.removeAt(0);
		}
		while (runs.length > 0) {
			String text = StringTrim.trimEndStringChar(runs[runs.length - 1].text, 32);
			if (text.length > 0) {
				LabelRun trimmed = runs[runs.length - 1].copy();
				trimmed.text = text;
				runs[runs.length - 1] = trimmed;
				break;
			}
			runs.removeAt(runs.length - 1);
		}
		for (int i = 1; i < runs.length; i++) {
			if (runs[i - 1].text.endsWith(String.fromCharCode(32)) && runs[i].text.startsWith(String.fromCharCode(32))) {
				LabelRun trimmed = runs[i].copy();
				trimmed.text = StringTrim.trimStartStringChar(runs[i].text, 32);
				runs[i] = trimmed;
			}
		}
	}

	static List<String> segments(String label, bool markdown) {
		List<String> segments = <String>[];
		Uint16List span_a = chars(label);
		int span_o = 0;
		int span_n = span_a.length;
		int start = 0;
		int i = 0;
		while (i < span_n) {
			int length = (span_a[span_o + i] == 10) ? 1 : (((((span_a[span_o + i] == 92) && (!markdown)) && ((i + 1) < span_n)) && (span_a[span_o + (i + 1)] == 110)) ? 2 : ((span_a[span_o + i] == 60) ? FlowchartLabelText.breakTagLength(span_a, span_o + i, span_n - i) : 0));
			if (length == 0) {
				i++;
				continue;
			}
			segments.add(String.fromCharCodes(span_a, span_o + start, (span_o + start) + (i - start)));
			i += length;
			if (markdown && (length == 1)) {
				i += FlowchartLabelText.blankLines(span_a, span_o + i, span_n - i);
			}
			start = i;
		}
		segments.add(String.fromCharCodes(span_a, span_o + start, (span_o + start) + (span_n - start)));
		return segments;
	}

	static int blankLines(Uint16List text_a, int text_o, int text_n) {
		int length = 0;
		while (true) {
			int newline = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + length, text_n - length, 10);
			if ((newline < 0) || (!CharSpan.isWhiteSpace(text_a, text_o + length, newline))) {
				return length;
			}
			length += newline + 1;
		}
	}

	static int breakTagLength(Uint16List text_a, int text_o, int text_n) {
		if ((text_n < 4) || (!CharSpan.sequenceEqualIgnoreCase(text_a, text_o + 1, 3 - 1, chars("br"), 0, 2))) {
			return 0;
		}
		int at = 3;
		while ((at < text_n) && CharIsWhiteSpace.isWhiteSpace(text_a[text_o + at])) {
			at++;
		}
		if ((at < text_n) && (text_a[text_o + at] == 47)) {
			at++;
		}
		return ((at < text_n) && (text_a[text_o + at] == 62)) ? (at + 1) : 0;
	}

	static List<(String, bool, bool)> markdownRuns(String line) {
		if (!CharSpan.containsAnyCharSpanCharCharChar(chars(line), 0, line.length, 42, 95, 92)) {
			return (line.length > 0) ? (<(String, bool, bool)>[(line, false, false)]) : (<(String, bool, bool)>[]);
		}
		List<(int, int)> pieces = <(int, int)>[];
		List<FlowchartLabelsDelimiterRun> delimiters = <FlowchartLabelsDelimiterRun>[];
		int textStart = 0;
		for (int i = 0; i < line.length; i++) {
			int c = line.codeUnitAt(i);
			if (FlowchartLabelText.isEscape(chars(line), 0, line.length, i)) {
				i++;
				continue;
			}
			if (!((c == 42) || (c == 95))) {
				continue;
			}
			int length = 1;
			while (((i + length) < line.length) && (line.codeUnitAt(i + length) == c)) {
				length++;
			}
			if (i > textStart) {
				pieces.add((textStart, -1));
			}
			delimiters.add(FlowchartLabelsDelimiterRun.of(c, length, (i > 0) ? line.codeUnitAt(i - 1) : 32, ((i + length) < line.length) ? line.codeUnitAt(i + length) : 32));
			pieces.add((i, delimiters.length - 1));
			i += length - 1;
			textStart = i + 1;
		}
		if (textStart < line.length) {
			pieces.add((textStart, -1));
		}
		List<(int, int, bool)> matches = <(int, int, bool)>[];
		FlowchartLabels.matchEmphasis(delimiters, matches);
		List<bool> opens = List<bool>.filled(delimiters.length, false);
		List<bool> closes = List<bool>.filled(delimiters.length, false);
		List<(int, int, bool)> t10296_l = matches;
		int t10297_n = t10296_l.length;
		for (int t10298_i = 0; t10298_i < t10297_n; t10298_i++) {
			(int, int, bool) t10299_e = t10296_l[t10298_i];
			int opener = t10299_e.$1;
			int closer = t10299_e.$2;
			{
				opens[opener] = true;
				closes[closer] = true;
			}
		}
		List<(String, bool, bool)> runs = <(String, bool, bool)>[];
		StringBuffer text = StringBuffer();
		bool bold = false;
		bool italic = false;
		void flush() {
			if (text.length > 0) {
				runs.add((text.toString(), bold, italic));
				(text..clear());
			}
		}
		int lastRun = -1;
		for (int p = 0; p < pieces.length; p++) {
			(int, int) t10300_t = pieces[p];
			int start = t10300_t.$1;
			int run = t10300_t.$2;
			if ((run >= 0) && closes[run]) {
				flush();
			}
			int end = ((p + 1) < pieces.length) ? pieces[p + 1].$1 : line.length;
			int count = (run < 0) ? (end - start) : delimiters[run].count;
			if (count > 0) {
				bool pieceBold = false;
				bool pieceItalic = false;
				List<(int, int, bool)> t10301_l = matches;
				int t10302_n = t10301_l.length;
				for (int t10303_i = 0; t10303_i < t10302_n; t10303_i++) {
					(int, int, bool) t10304_e = t10301_l[t10303_i];
					int opener = t10304_e.$1;
					int closer = t10304_e.$2;
					bool strong = t10304_e.$3;
					{
						if ((run < 0) ? ((opener <= lastRun) && (lastRun < closer)) : ((opener < run) && (run < closer))) {
							pieceBold |= strong;
							pieceItalic |= !strong;
						}
					}
				}
				if (!((pieceBold == bold) && (pieceItalic == italic))) {
					flush();
					bool t10305_d = pieceBold;
					bool t10306_d = pieceItalic;
					bold = t10305_d;
					italic = t10306_d;
				}
				if (run < 0) {
					FlowchartLabelText.appendUnescaped(chars(line), start, count, text);
				} else {
					(text..write(line.substring(start, start + count) ?? ""));
				}
			}
			if (run >= 0) {
				lastRun = run;
				if (opens[run]) {
					flush();
				}
			}
		}
		flush();
		return runs;
	}

	static bool isEscape(Uint16List text_a, int text_o, int text_n, int i) {
		return (((text_a[text_o + i] == 92) && ((i + 1) < text_n)) && CharIsAscii.isAscii(text_a[text_o + (i + 1)])) && FlowchartLabels.isMarkdownPunctuation(text_a[text_o + (i + 1)]);
	}

	static void appendUnescaped(Uint16List text_a, int text_o, int text_n, StringBuffer output) {
		for (int i = 0; i < text_n; i++) {
			if (FlowchartLabelText.isEscape(text_a, text_o, text_n, i)) {
				i++;
			}
			(output..writeCharCode(text_a[text_o + i]));
		}
	}
}
