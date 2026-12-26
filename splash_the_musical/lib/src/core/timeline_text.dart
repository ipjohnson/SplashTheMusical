// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TimelineText {
	late final List<String> lines;
	double left = 0.0;
	double top = 0.0;
	double right = 0.0;
	double bottom = 0.0;

	TimelineText(List<String> lines, double left, double top, double right, double bottom) {
		this.lines = lines;
		this.left = left;
		this.top = top;
		this.right = right;
		this.bottom = bottom;
	}

	double get height {
		return this.bottom - this.top;
	}

	bool get isEmpty {
		return (this.bottom <= this.top) && (this.right <= this.left);
	}

	static TimelineText of(String text, double width, ITextMeasurer measurer, FontSpec font, Checkpoint checkpoint) {
		List<String> words = TimelineText.words(text);
		List<String> raw = <String>[""];
		List<String> line = <String>[];
		List<String> t16114_l = words;
		int t16115_n = t16114_l.length;
		for (int t16116_i = 0; t16116_i < t16115_n; t16116_i++) {
			String word = t16114_l[t16116_i];
			{
				checkpoint.check(0, 0);
				line.add(word);
				String joined = TimelineText.joined(line);
				raw[raw.length - 1] = joined;
				if ((TimelineText.width(joined, measurer, font) > width) || (word == "<br>")) {
					line.removeAt(line.length - 1);
					raw[raw.length - 1] = TimelineText.joined(line);
					line.clear();
					line.add((word == "<br>") ? "" : word);
					raw.add(word);
				}
			}
		}
		List<String?> lines = List<String?>.filled(raw.length, null);
		for (int i = 0; i < raw.length; i++) {
			lines[i] = TimelineText.shown(raw[i]);
		}
		TextMetrics metrics = measurer.measure(chars("x"), 0, 1, font);
		double ascent = JsMath.round(metrics.ascent);
		double descent = JsMath.round(metrics.descent);
		double shift = (metrics.xHeight > 0.0) ? (metrics.xHeight / 2.0) : (font.size / 4.0);
		double? first = null;
		double last = 0.0;
		double baseline = 0.0;
		double half = 0.0;
		String? lastText = null;
		for (int i = 0; i < raw.length; i++) {
			String collapsed = TimelineText.collapsed(TimelineText.measured(raw[i]));
			if (collapsed.length == 0) {
				continue;
			}
			baseline += font.size * (((first == null) && (i == 0)) ? 1.0 : 1.1);
			first = first ?? baseline;
			last = baseline;
			lastText = collapsed;
			half = math.max(half, TimelineText.width(collapsed, measurer, font) / 2.0);
		}
		double? t16117_p;
		if (((t16117_p = first) == null) || (lastText == null)) {
			return TimelineText(lines.cast<String>(), 0.0, 0.0, 0.0, 0.0);
		}
		double ink = 0.0;
		String t16118_l = lastText!;
		int t16119_n = t16118_l.length;
		for (int t16120_i = 0; t16120_i < t16119_n; t16120_i++) {
			int c = t16118_l.codeUnitAt(t16120_i);
			{
				ink = math.max(ink, TimelineText.inkDescent(c) * font.size);
			}
		}
		return TimelineText(lines.cast<String>(), -half, (t16117_p! + shift) - ascent, half, (last + shift) + math.max(descent, ink));
	}

	static double width(String line, ITextMeasurer measurer, FontSpec font) {
		String collapsed = TimelineText.collapsed(TimelineText.measured(line));
		return (collapsed.length == 0) ? 0.0 : ((measurer.measure(chars(collapsed), 0, collapsed.length, font).width * 64.0).ceilToDouble() / 64.0);
	}

	static String shown(String text) {
		return (text.length == 0) ? text : EntityCodes.decodeCharSpan(chars(text), 0, text.length);
	}

	static String measured(String text) {
		return XyChartEntities.encode(text);
	}

	static double inkDescent(int c) {
		return ((c == 40) || (c == 41)) ? 0.20703125 : ((c == 81) ? 0.18896484375 : ((c == 95) ? 0.19873046875 : ((c == 124) ? 0.2119140625 : ((((((((((c == 91) || (c == 93)) || (c == 123)) || (c == 125)) || (c == 103)) || (c == 106)) || (c == 112)) || (c == 113)) || (c == 121)) ? 0.20751953125 : 0.0))));
	}

	static List<String> words(String text) {
		List<String> words = <String>[];
		int start = 0;
		int i = 0;
		while (i < text.length) {
			int end = i;
			while ((end < text.length) && TimelineText.isJsSpace(text.codeUnitAt(end))) {
				end++;
			}
			if ((end == i) && (StringCompareOrdinal.compareOrdinalStringIntStringIntInt(text, i, "<br>", 0, "<br>".length) == 0)) {
				end = i + "<br>".length;
			}
			if (end == i) {
				i++;
				continue;
			}
			words.add(text.substring(start, i));
			words.add(text.substring(i, end));
			start = i = end;
		}
		words.add(text.substring(start, text.length));
		return words;
	}

	static String joined(List<String> line) {
		StringBuffer builder = StringBuffer();
		for (int i = 0; i < line.length; i++) {
			if (i > 0) {
				(builder..writeCharCode(32));
			}
			(builder..write(line[i] ?? ""));
		}
		int start = 0;
		int end = builder.length;
		while ((start < end) && TimelineText.isJsSpace(builder.toString().codeUnitAt(start))) {
			start++;
		}
		while ((end > start) && TimelineText.isJsSpace(builder.toString().codeUnitAt(end - 1))) {
			end--;
		}
		return StringBuilderMembers.substring(builder, start, end - start);
	}

	static String collapsed(String line) {
		int t16121_b = line.length;
		StringBuffer builder = StringBuffer();
		bool space = false;
		String t16122_l = line;
		int t16123_n = t16122_l.length;
		for (int t16124_i = 0; t16124_i < t16123_n; t16124_i++) {
			int c = t16122_l.codeUnitAt(t16124_i);
			{
				if ((((c == 32) || (c == 9)) || (c == 10)) || (c == 13)) {
					space = builder.length > 0;
					continue;
				}
				if (space) {
					(builder..writeCharCode(32));
					space = false;
				}
				(builder..writeCharCode(c));
			}
		}
		return builder.toString();
	}

	static bool isJsSpace(int c) {
		return ((((((((((((((c == 32) || (c == 9)) || (c == 10)) || (c == 11)) || (c == 12)) || (c == 13)) || (c == 160)) || (c == 5760)) || ((c >= 8192) && (c <= 8202))) || (c == 8232)) || (c == 8233)) || (c == 8239)) || (c == 8287)) || (c == 12288)) || (c == 65279);
	}
}
