// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MermaidText {
	static const String LineBreak = "<br/>";
	static const String SvgSpaces = " \t\r\n";

	static bool hasBreaks(Uint16List text_a, int text_o, int text_n) {
		for (int i = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 60); i >= 0; i = MermaidText.next(text_a, text_o, text_n, i + 1)) {
			if (MermaidText.breakLength(text_a, text_o + i, text_n - i) > 0) {
				return true;
			}
		}
		return false;
	}

	static MermaidTextLineEnumerator splitBreaks(Uint16List text_a, int text_o, int text_n) {
		return MermaidTextLineEnumerator.ofCharSpan(text_a, text_o, text_n);
	}

	static TextDimensions calculateTextDimensions(Uint16List text_a, int text_o, int text_n, FontSpec font, ITextMeasurer? measurer) {
		if (text_n == 0) {
			return TextDimensions();
		}
		measurer = measurer ?? TextMeasurer.default_;
		FontSpec t22645_new = font.copy();
		t22645_new.family = "sans-serif";
		TextDimensions sansSerif = MermaidText.dimensions(text_a, text_o, text_n, t22645_new, measurer!);
		TextDimensions family = MermaidText.dimensions(text_a, text_o, text_n, font, measurer!);
		return (((sansSerif.height > family.height) && (sansSerif.width > family.width)) && (sansSerif.lineHeight > family.lineHeight)) ? sansSerif : family;
	}

	static double calculateTextWidth(Uint16List text_a, int text_o, int text_n, FontSpec font, ITextMeasurer? measurer) {
		return MermaidText.calculateTextDimensions(text_a, text_o, text_n, font, measurer).width;
	}

	static String wrapLabelStringDoubleFontSpecITextMeasurerString(String label, double maxWidth, FontSpec font, ITextMeasurer? measurer, String joinWith) {
		return MermaidText.wrapLabelStringDoubleFontSpecITextMeasurerCheckpointString(label, maxWidth, font, measurer, Checkpoint(), joinWith);
	}

	static String wrapLabelStringDoubleFontSpecITextMeasurerCheckpointString(String label, double maxWidth, FontSpec font, ITextMeasurer? measurer, Checkpoint checkpoint, String joinWith) {
		if ((label.length == 0) || MermaidText.hasBreaks(chars(label), 0, label.length)) {
			return label;
		}
		List<String?> words = StringSplit.splitStringCharBoolBool(label, 32, true, false);
		List<String> completed = <String>[];
		String nextLine = "";
		List<String?> t22646_a = words;
		int t22647_o = 0;
		int t22648_n = words.length;
		for (int t22649_i = 0; t22649_i < t22648_n; t22649_i++) {
			String word = t22646_a[t22647_o + t22649_i]!;
			{
				checkpoint.check(0, 0);
				double wordLength = MermaidText.calculateTextWidth(chars("${word} "), 0, "${word} ".length, font, measurer);
				double nextLineLength = MermaidText.calculateTextWidth(chars(nextLine), 0, nextLine.length, font, measurer);
				if (wordLength > maxWidth) {
					(List<String>, String) t22650_t = MermaidText.breakStringStringDoubleFontSpecITextMeasurerStringCheckpoint(word, maxWidth, font, measurer, "-", checkpoint);
					List<String>? hyphenated = t22650_t.$1;
					String? remaining = t22650_t.$2;
					completed.add(nextLine);
					listAddRange(completed, hyphenated!);
					nextLine = remaining!;
				} else if ((nextLineLength + wordLength) >= maxWidth) {
					completed.add(nextLine);
					nextLine = word;
				} else {
					nextLine = (nextLine.length == 0) ? word : "${nextLine} ${word}";
				}
			}
		}
		completed.add(nextLine);
		ListMembers.removeAll<String>(completed, (String line) => line.length == 0);
		return StringJoin.joinStringIEnumerable(joinWith, completed);
	}

	static (List<String>, String) breakStringStringDoubleFontSpecITextMeasurerString(String word, double maxWidth, FontSpec font, ITextMeasurer? measurer, String hyphen) {
		return MermaidText.breakStringStringDoubleFontSpecITextMeasurerStringCheckpoint(word, maxWidth, font, measurer, hyphen, Checkpoint());
	}

	static (List<String>, String) breakStringStringDoubleFontSpecITextMeasurerStringCheckpoint(String word, double maxWidth, FontSpec font, ITextMeasurer? measurer, String hyphen, Checkpoint checkpoint) {
		List<String> lines = <String>[];
		StringBuffer current = StringBuffer();
		int end = 0;
		String t22652_t = word;
		int t22653_i = 0;
		while (t22653_i < t22652_t.length) {
			Rune character = Rune.enumeratedAt(t22652_t, t22653_i);
			t22653_i = t22653_i + character.utf16SequenceLength;
			{
				checkpoint.check(0, 0);
				int t22654_b = character.utf16SequenceLength;
				(current..write(word.substring(end, end + t22654_b) ?? ""));
				end += character.utf16SequenceLength;
				String nextLine = current.toString();
				if (MermaidText.calculateTextWidth(chars(nextLine), 0, nextLine.length, font, measurer) >= maxWidth) {
					lines.add((end == word.length) ? nextLine : "${nextLine}${hyphen}");
					(current..clear());
				}
			}
		}
		return (lines, current.toString());
	}

	static TextDimensions dimensions(Uint16List text_a, int text_o, int text_n, FontSpec font, ITextMeasurer measurer) {
		double width = 0.0;
		double height = 0.0;
		double lineHeight = 0.0;
		MermaidTextLineEnumerator t22655_e = MermaidText.splitBreaks(text_a, text_o, text_n).getEnumerator();
		while (t22655_e.moveNext()) {
			Uint16List line_a = t22655_e.current_a;
			int line_o = t22655_e.current_o;
			int line_n = t22655_e.current_n;
			{
				List<Uint16List?> rented = List<Uint16List?>.filled(1, null);
				(Uint16List, int, int) t22659_r = MermaidText.collapseSpaces(line_a, line_o, line_n, rented);
				Uint16List t22656_a = t22659_r.$1;
				int t22657_o = t22659_r.$2;
				int t22658_n = t22659_r.$3;
				TextMetrics metrics = measurer.measure(t22656_a, t22657_o, t22658_n, font);
				if (rented[0] != null) {
					rented[0];
				}
				width = MathRound.roundIn(math.max(width, metrics.width), 0, 1);
				double lineBox = MathRound.roundIn(metrics.ascent, 0, 1) + MathRound.roundIn(metrics.descent, 0, 1);
				height += lineBox;
				lineHeight = MathRound.roundIn(math.max(lineHeight, lineBox), 0, 1);
			}
		}
		return TextDimensions.ofDoubleDoubleDouble(width, height, lineHeight);
	}

	static (Uint16List, int, int) collapseSpaces(Uint16List line_a, int line_o, int line_n, List<Uint16List?> rented) {
		rented[0] = null;
		int t22660_p = CharSpan.trimCharSpanCharSpan(line_a, line_o, line_n, chars(" \t\r\n"), 0, 4);
		int t22661_o = t22660_p ~/ 67108864;
		int t22662_n = t22660_p % 67108864;
		Uint16List trimmed_a = line_a;
		int trimmed_o = t22661_o;
		int trimmed_n = t22662_n;
		if ((CharSpan.indexOfAnyCharSpanCharSpan(trimmed_a, trimmed_o, trimmed_n, chars(" \t\r\n"), 0, 4) < 0) || (!MermaidText.hasCollapsible(trimmed_a, trimmed_o, trimmed_n))) {
			return (trimmed_a, trimmed_o, trimmed_n);
		}
		rented[0] = Uint16List(ArrayPool.rentLength(trimmed_n));
		int length = 0;
		bool space = false;
		Uint16List t22663_a = trimmed_a;
		int t22664_o = trimmed_o;
		int t22665_n = trimmed_n;
		for (int t22666_i = 0; t22666_i < t22665_n; t22666_i++) {
			int c = t22663_a[t22664_o + t22666_i];
			{
				if (" \t\r\n".contains(String.fromCharCode(c))) {
					space = true;
					continue;
				}
				if (space) {
					rented[0]![length++] = 32;
					space = false;
				}
				rented[0]![length++] = c;
			}
		}
		return (rented[0]!, 0, length);
	}

	static bool hasCollapsible(Uint16List text_a, int text_o, int text_n) {
		for (int i = 0; i < text_n; i++) {
			if ((text_a[text_o + i] != 32) && " \t\r\n".contains(String.fromCharCode(text_a[text_o + i]))) {
				return true;
			}
			if (((text_a[text_o + i] == 32) && ((i + 1) < text_n)) && (text_a[text_o + (i + 1)] == 32)) {
				return true;
			}
		}
		return false;
	}

	static int next(Uint16List text_a, int text_o, int text_n, int from) {
		int at = SpanIndexOf.indexOfCharSpanChar(text_a, text_o + from, text_n - from, 60);
		return (at < 0) ? (-1) : (from + at);
	}

	static int breakLength(Uint16List text_a, int text_o, int text_n) {
		int i = 1;
		if ((i < text_n) && (text_a[text_o + i] == 47)) {
			i++;
		}
		if ((((i + 1) >= text_n) || ((text_a[text_o + i] | 32) != 98)) || ((text_a[text_o + (i + 1)] | 32) != 114)) {
			return 0;
		}
		i += 2;
		while ((i < text_n) && MermaidText.isRegexSpace(text_a[text_o + i])) {
			i++;
		}
		if ((i < text_n) && (text_a[text_o + i] == 47)) {
			i++;
		}
		return ((i < text_n) && (text_a[text_o + i] == 62)) ? (i + 1) : 0;
	}

	static bool isRegexSpace(int c) {
		return (c == 65279) || ((c != 133) && CharIsWhiteSpace.isWhiteSpace(c));
	}
}
