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
			RailroadLayout t14088_new = RailroadLayout(200.0, useMaxWidth ? null : 100.0, SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, 200.0, 100.0));
			t14088_new.font = font;
			t14088_new.cornerRadius = cornerRadius;
			return t14088_new;
		}
		RailroadLayoutStepBuilder builder = RailroadLayoutStepBuilder(options, context.textMeasurer, font, context.checkpoint);
		List<RailroadAnimationRuleIds> ids = RailroadAnimation.ids(document);
		List<RailroadRuleDrawing> rules = <RailroadRuleDrawing>[];
		double y = options.padding;
		double maxWidth = 0.0;
		for (int i = 0; i < document.rules.length; i++) {
			(RailroadRuleDrawing, double, double) t14089_t = builder.rule(document.rules[i], y);
			RailroadRuleDrawing? drawing = t14089_t.$1;
			double height = t14089_t.$2;
			double width = t14089_t.$3;
			Int32List boxes = Int32List(1);
			boxes[0] = 0;
			RailroadLayoutStep.own(drawing!.definition, ids[i].boxes, boxes);
			RailroadRuleDrawing t14090_new = drawing!.copy();
			t14090_new.owner = ids[i].id;
			rules.add(t14090_new);
			y += height + options.verticalSeparation;
			maxWidth = math.max(maxWidth, width);
		}
		double totalWidth = maxWidth + (options.padding * 2.0);
		double totalHeight = y + options.padding;
		RailroadLayout t14091_new = RailroadLayout(totalWidth, useMaxWidth ? null : totalHeight, SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, totalWidth, totalHeight));
		t14091_new.rules = rules;
		t14091_new.font = font;
		t14091_new.cornerRadius = cornerRadius;
		return t14091_new;
	}

	static void own(RailroadItem item, List<(String, String)> ids, Int32List next) {
		int t14092_p;
		if ((((t14092_p = item.kind) == 0) || (t14092_p == 1)) || (t14092_p == 2)) {
			item.owner = ids[next[0]++].$1;
			return;
		}
		List<RailroadItem> t14093_l = item.children;
		int t14094_n = t14093_l.length;
		for (int t14095_i = 0; t14095_i < t14094_n; t14095_i++) {
			RailroadItem child = t14093_l[t14095_i];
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
		TextInk? t14096_p = null;
		if (((inkMeasurer = measurer is FontTableTextMeasurer ? measurer as FontTableTextMeasurer : null) != null) && ((t14096_p = inkMeasurer!.ink(chars(shown), 0, shown.length, font)) != null)) {
			left = math.min(left, t14096_p!.left);
			right = math.max(right, t14096_p!.right);
			top = math.min(top, t14096_p!.top);
			bottom = math.max(bottom, t14096_p!.bottom);
		}
		return (floatRound(right - left), floatRound(bottom - top));
	}

	static String shown(String text) {
		Uint16List t14097_a = chars(FlowchartLabels.sanitizedString(text));
		return EntityCodes.decodeCharSpan(t14097_a, 0, t14097_a.length);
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
		int t14098_b = text.length + 8;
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
		Uint16List t14099_a = text_a;
		int t14100_o = text_o;
		int t14101_n = text_n;
		for (int t14102_i = 0; t14102_i < t14101_n; t14102_i++) {
			int c = t14099_a[t14100_o + t14102_i];
			{
				if (!CharIsAscii.isAsciiDigit(c)) {
					return false;
				}
			}
		}
		return true;
	}
}
