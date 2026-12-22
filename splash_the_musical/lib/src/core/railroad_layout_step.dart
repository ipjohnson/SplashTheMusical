// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RailroadLayoutStep {
	static const double EmptyWidth = 200.0;
	static const double EmptyHeight = 100.0;

	static RailroadLayout run(RailroadDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		RailroadStyleOptions options = RailroadStyleOptions.from(context.config);
		bool useMaxWidth = context.config.railroad.useMaxWidth ?? true;
		FontSpec font = FontSpec.ofStringDoubleIntFontStyle(options.fontFamily, options.fontSize, 400, 0);
		double? cornerRadius = context.look.cornerRadius;
		if (document.rules.length == 0) {
			RailroadLayout t13919_new = RailroadLayout(200.0, useMaxWidth ? null : 100.0, SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, 200.0, 100.0));
			t13919_new.font = font;
			t13919_new.cornerRadius = cornerRadius;
			return t13919_new;
		}
		RailroadLayoutStepBuilder builder = RailroadLayoutStepBuilder(options, context.textMeasurer, font, context.checkpoint);
		List<RailroadAnimationRuleIds> ids = RailroadAnimation.ids(document);
		List<RailroadRuleDrawing> rules = <RailroadRuleDrawing>[];
		double y = options.padding;
		double maxWidth = 0.0;
		for (int i = 0; i < document.rules.length; i++) {
			(RailroadRuleDrawing, double, double) t13920_t = builder.rule(document.rules[i], y);
			RailroadRuleDrawing? drawing = t13920_t.$1;
			double height = t13920_t.$2;
			double width = t13920_t.$3;
			Int32List boxes = Int32List(1);
			boxes[0] = 0;
			RailroadLayoutStep.own(drawing!.definition, ids[i].boxes, boxes);
			RailroadRuleDrawing t13921_new = drawing!.copy();
			t13921_new.owner = ids[i].id;
			rules.add(t13921_new);
			y += height + options.verticalSeparation;
			maxWidth = math.max(maxWidth, width);
		}
		double totalWidth = maxWidth + (options.padding * 2.0);
		double totalHeight = y + options.padding;
		RailroadLayout t13922_new = RailroadLayout(totalWidth, useMaxWidth ? null : totalHeight, SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, totalWidth, totalHeight));
		t13922_new.rules = rules;
		t13922_new.font = font;
		t13922_new.cornerRadius = cornerRadius;
		return t13922_new;
	}

	static void own(RailroadItem item, List<(String, String)> ids, Int32List next) {
		int t13923_p;
		if ((((t13923_p = item.kind) == 0) || (t13923_p == 1)) || (t13923_p == 2)) {
			item.owner = ids[next[0]++].$1;
			return;
		}
		List<RailroadItem> t13924_l = item.children;
		int t13925_n = t13924_l.length;
		for (int t13926_i = 0; t13926_i < t13925_n; t13926_i++) {
			RailroadItem child = t13924_l[t13926_i];
			{
				RailroadLayoutStep.own(child, ids, next);
			}
		}
	}

	static (double, double) measure(ITextMeasurer measurer, String text, FontSpec font) {
		String shown = RailroadLayoutStep.collapse(text);
		if (shown.length == 0) {
			return (0.0, 0.0);
		}
		TextMetrics metrics = measurer.measure(chars(shown), 0, shown.length, font);
		double left = 0.0;
		double right = (metrics.width * 64.0).ceilToDouble() / 64.0;
		double top = -(metrics.ascent + 0.5).floorToDouble();
		double bottom = (metrics.descent + 0.5).floorToDouble();
		FontTableTextMeasurer? inkMeasurer = null;
		TextInk? t13927_p = null;
		if (((inkMeasurer = measurer is FontTableTextMeasurer ? measurer as FontTableTextMeasurer : null) != null) && ((t13927_p = inkMeasurer!.ink(chars(shown), 0, shown.length, font)) != null)) {
			left = math.min(left, t13927_p!.left);
			right = math.max(right, t13927_p!.right);
			top = math.min(top, t13927_p!.top);
			bottom = math.max(bottom, t13927_p!.bottom);
		}
		return (floatRound(right - left), floatRound(bottom - top));
	}

	static String shown(String text) {
		Uint16List t13928_a = chars(FlowchartLabels.sanitizedString(text));
		return EntityCodes.decodeCharSpan(t13928_a, 0, t13928_a.length);
	}

	static String measured(String text) {
		return RailroadLayoutStep.encoded(FlowchartLabels.sanitizedString(text));
	}

	static String collapse(String text) {
		return (CharSpan.indexOfAnyCharSpanCharSpan(chars(text), 0, text.length, chars(" \t\n\r"), 0, 4) < 0) ? text : StringJoin.joinCharStringArray(32, StringSplit.splitStringCharArrayBoolBool(text, Uint16List.fromList([32, 9, 10, 13]), true, false));
	}

	static String encoded(String text) {
		if (!text.contains(String.fromCharCode(35))) {
			return text;
		}
		int t13929_b = text.length + 8;
		StringBuffer builder = StringBuffer();
		int i = 0;
		while (i < text.length) {
			int end = i + 1;
			while (((text.codeUnitAt(i) == 35) && (end < text.length)) && RailroadLayoutStep.isWord(text.codeUnitAt(end))) {
				end++;
			}
			if ((((text.codeUnitAt(i) != 35) || (end == (i + 1))) || (end >= text.length)) || (text.codeUnitAt(end) != 59)) {
				(builder..writeCharCode(text.codeUnitAt(i)));
				i++;
				continue;
			}
			Uint16List inner_a = chars(text);
			int inner_o = i + 1;
			int inner_n = (end - i) - 1;
			(((((builder..write((RailroadLayoutStep.isInteger(inner_a, inner_o, inner_n) ? "\ufb02\u00b0\u00b0" : "\ufb02\u00b0") ?? "")))..write((String.fromCharCodes(inner_a, inner_o, inner_o + inner_n)) ?? "")))..write("\u00b6\u00df" ?? ""));
			i = end + 1;
		}
		return builder.toString();
	}

	static bool isWord(int c) {
		return CharIsAscii.isAsciiLetterOrDigit(c) || (c == 95);
	}

	static bool isInteger(Uint16List text_a, int text_o, int text_n) {
		Uint16List t13930_a = text_a;
		int t13931_o = text_o;
		int t13932_n = text_n;
		for (int t13933_i = 0; t13933_i < t13932_n; t13933_i++) {
			int c = t13930_a[t13931_o + t13933_i];
			{
				if (!CharIsAscii.isAsciiDigit(c)) {
					return false;
				}
			}
		}
		return true;
	}
}
