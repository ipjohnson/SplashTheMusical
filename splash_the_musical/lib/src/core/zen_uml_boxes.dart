// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ZenUmlBoxes {
	static const String FontFamily = "Helvetica, Verdana, serif";
	static const double TitleY = 16.75;

	static List<ZenUmlBox> of(ZenUmlLayout layout, ITextMeasurer measurer) {
		List<ZenUmlBox> boxes = <ZenUmlBox>[];
		String? title = null;
		ZenUmlRect? t18047_p = null;
		if (((title = layout.title) != null) && ((t18047_p = ZenUmlBoxes.text(measurer, title!, 5.0, 16.75, 16.0, 600, 0.0, 1, null)) != null)) {
			boxes.add(ZenUmlBox("title", title!, t18047_p!));
		}
		double dx = layout.contentX;
		double dy = layout.contentY;
		void add(String kind, String name, ZenUmlRect? rect) {
			if (rect != null) {
				boxes.add(ZenUmlBox(kind, name, rect!.offset(dx, dy)));
			}
		}
		List<ZenUmlParticipantGeometry> t18048_l = layout.participants;
		int t18049_n = t18048_l.length;
		for (int t18050_i = 0; t18050_i < t18049_n; t18050_i++) {
			ZenUmlParticipantGeometry p = t18048_l[t18050_i];
			{
				add("participant", p.name, ZenUmlBoxes.participant(measurer, p));
			}
		}
		List<ZenUmlGroupGeometry> t18051_l = layout.groups;
		int t18052_n = t18051_l.length;
		for (int t18053_i = 0; t18053_i < t18052_n; t18053_i++) {
			ZenUmlGroupGeometry g = t18051_l[t18053_i];
			{
				ZenUmlRect rect = ZenUmlRect.ofDoubleDoubleDoubleDouble(g.x - 0.5, g.y - 2.0, g.width + 1.0, g.height + 1.5);
				add("group", g.name, ZenUmlBoxes.union(rect, ZenUmlBoxes.text(measurer, g.name, g.x + (g.width / 2.0), g.y + 10.0, 13.0, 400, 0.5, 2, null)));
			}
		}
		List<ZenUmlMessageGeometry> t18054_l = layout.messages;
		int t18055_n = t18054_l.length;
		for (int t18056_i = 0; t18056_i < t18055_n; t18056_i++) {
			ZenUmlMessageGeometry m = t18054_l[t18056_i];
			{
				add("message", "${m.from} --> ${m.to}", ZenUmlBoxes.message(measurer, m));
			}
		}
		List<ZenUmlSelfCallGeometry> t18057_l = layout.selfCalls;
		int t18058_n = t18057_l.length;
		for (int t18059_i = 0; t18059_i < t18058_n; t18059_i++) {
			ZenUmlSelfCallGeometry s = t18057_l[t18059_i];
			{
				add("message", "${s.participant} --> ${s.participant}", ZenUmlBoxes.selfCall(measurer, s));
			}
		}
		List<ZenUmlCreationGeometry> t18060_l = layout.creations;
		int t18061_n = t18060_l.length;
		for (int t18062_i = 0; t18062_i < t18061_n; t18062_i++) {
			ZenUmlCreationGeometry c = t18060_l[t18062_i];
			{
				add("message", "${c.message.from} --> ${c.message.to}", ZenUmlBoxes.creation(measurer, c));
			}
		}
		List<ZenUmlReturnGeometry> t18063_l = layout.returns;
		int t18064_n = t18063_l.length;
		for (int t18065_i = 0; t18065_i < t18064_n; t18065_i++) {
			ZenUmlReturnGeometry r = t18063_l[t18065_i];
			{
				add("message", "${r.from} --> ${r.to}", ZenUmlBoxes.return_(measurer, r));
			}
		}
		List<ZenUmlFragmentGeometry> t18066_l = layout.fragments;
		int t18067_n = t18066_l.length;
		for (int t18068_i = 0; t18068_i < t18067_n; t18068_i++) {
			ZenUmlFragmentGeometry f = t18066_l[t18068_i];
			{
				String kind = (f.kind == "tcf") ? "try" : f.kind;
				String condition = ZenUmlBoxes.norm(f.label);
				add("fragment", (condition.length > 0) ? "${kind} ${condition}" : kind, ZenUmlBoxes.fragment(measurer, f));
			}
		}
		return boxes;
	}

	static ZenUmlRect? text(ITextMeasurer measurer, String text, double x, double y, double size, int weight, double anchor, int baseline, double? width) {
		String shown = ZenUmlBoxes.norm(text);
		if (shown.length == 0) {
			return null;
		}
		TextMetrics metrics = measurer.measure(chars(shown), 0, shown.length, FontSpec.ofStringDoubleIntFontStyle("Helvetica, Verdana, serif", size, weight, 0));
		double advance = width ?? ((metrics.width * 64.0).ceilToDouble() / 64.0);
		double ascent = (metrics.ascent + 0.5).floorToDouble();
		double descent = (metrics.descent + 0.5).floorToDouble();
		double line = (baseline == 1) ? (y + ((ascent - descent) / 2.0)) : ((baseline == 2) ? (y + ((size * 0.5283203125) / 2.0)) : y);
		return ZenUmlRect.ofDoubleDoubleDoubleDouble(x - (advance * anchor), line - ascent, advance, ascent + descent);
	}

	static double advance(ITextMeasurer measurer, String text, double size, int weight) {
		String shown = ZenUmlBoxes.norm(text);
		return (shown.length == 0) ? 0.0 : ((measurer.measure(chars(shown), 0, shown.length, FontSpec.ofStringDoubleIntFontStyle("Helvetica, Verdana, serif", size, weight, 0)).width * 64.0).ceilToDouble() / 64.0);
	}

	static String norm(String text) {
		return StringJoin.joinCharStringArray(32, StringSplit.splitStringCharArrayBoolBool(text, Uint16List.fromList([32, 9, 10, 13]), true, false));
	}

	static ZenUmlRect union(ZenUmlRect rect, ZenUmlRect? other) {
		return (other != null) ? rect.union(other!) : rect;
	}

	static ZenUmlRect participant(ITextMeasurer measurer, ZenUmlParticipantGeometry p) {
		ZenUmlRect rect = ZenUmlRect.ofDoubleDoubleDoubleDouble((p.x - (p.width / 2.0)) + 1.0, p.y + 1.0, p.width - 2.0, p.height - 2.0);
		if (p.isStarter) {
			return rect;
		}
		ZenUmlRendererLabelPlace label = ZenUmlRenderer.participantLabel(p);
		rect = ZenUmlBoxes.union(rect, ZenUmlBoxes.text(measurer, p.label, label.x, label.y, 16.0, 400, label.anchor, 1, p.name.contains(String.fromCharCode(58)) ? p.labelWidth : null));
		String? stereotype = null;
		if ((stereotype = p.stereotype) != null) {
			rect = ZenUmlBoxes.union(rect, ZenUmlBoxes.text(measurer, "\u00ab${stereotype!}\u00bb", label.stereotypeX, label.stereotypeY, 16.0, 400, 0.5, 1, null));
		}
		return rect;
	}

	static ZenUmlRect message(ITextMeasurer measurer, ZenUmlMessageGeometry m) {
		ZenUmlRendererMessageEnds d = ZenUmlRenderer.messageDrawing(m);
		ZenUmlRect rect = ZenUmlRect.fromEdges(math.min(d.x1, d.x2), d.lineY, math.max(d.x1, d.x2), d.lineY);
		rect = rect.union(ZenUmlBoxes.arrowHead(d.x2, d.lineY, m.isReverse));
		rect = ZenUmlBoxes.union(rect, ZenUmlBoxes.text(measurer, m.label, d.labelX, d.labelY, 14.0, 400, 0.5, 0, null));
		return ZenUmlBoxes.union(rect, ZenUmlBoxes.number(measurer, m.number, math.min(d.x1, d.x2) - 4.0, d.labelY));
	}

	static ZenUmlRect arrowHead(double tipX, double tipY, bool pointsLeft) {
		double svgX = pointsLeft ? tipX : (tipX - 7.0);
		double svgY = tipY - 5.0;
		double left = pointsLeft ? (svgX + 0.85) : (svgX + 1.0);
		return ZenUmlRect.ofDoubleDoubleDoubleDouble(left, svgY + 1.75, 5.15, 6.5);
	}

	static ZenUmlRect? number(ITextMeasurer measurer, String? number, double x, double y) {
		return (number == null) ? null : ZenUmlBoxes.text(measurer, number!, x, y, 12.0, 100, 1.0, 0, null);
	}

	static ZenUmlRect selfCall(ITextMeasurer measurer, ZenUmlSelfCallGeometry s) {
		double svgX = s.x + 1.0;
		double svgY = s.y + ((s.open ? 20 : 14).toDouble());
		ZenUmlRect rect = ZenUmlRect.ofDoubleDoubleDoubleDouble(svgX, svgY + 2.0, 28.0, 16.25);
		rect = ZenUmlBoxes.union(rect, ZenUmlBoxes.text(measurer, StringTrim.trimString(s.label), s.x + 6.0, s.y + ((s.open ? 15 : 12).toDouble()), 14.0, 400, 0.0, 0, null));
		return ZenUmlBoxes.union(rect, ZenUmlBoxes.number(measurer, s.number, s.x - 3.0, s.y + 12.0));
	}

	static ZenUmlRect creation(ITextMeasurer measurer, ZenUmlCreationGeometry c) {
		ZenUmlRendererCreationEnds d = ZenUmlRenderer.creationDrawing(c);
		ZenUmlRect rect = ZenUmlRect.fromEdges(math.min(d.fromX, d.toX), c.message.y, math.max(d.fromX, d.toX), c.message.y);
		double arrowX = d.toX + (((d.isRtl ? 1 : (-1)).toDouble()) * 5.15);
		rect = rect.union(ZenUmlRect.fromEdges(math.min(arrowX, d.toX), c.message.y - 3.25, math.max(arrowX, d.toX), c.message.y + 3.25));
		List<(String, double)> parts = ZenUmlRenderer.creationLabel(c.message.label);
		double width = 0.0;
		List<(String, double)> t18070_l = parts;
		int t18071_n = t18070_l.length;
		for (int t18072_i = 0; t18072_i < t18071_n; t18072_i++) {
			(String, double) t18073_e = t18070_l[t18072_i];
			String text = t18073_e.$1;
			double dx = t18073_e.$2;
			{
				width += dx + ZenUmlBoxes.advance(measurer, text!, 14.0, 400);
			}
		}
		ZenUmlRect? t18074_p;
		if ((t18074_p = ZenUmlBoxes.text(measurer, c.message.label, d.labelX, d.labelY, 14.0, 400, 0.5, 0, null)) != null) {
			ZenUmlRect t18075_new = t18074_p!.copy();
			t18075_new.x = d.labelX - (width / 2.0);
			t18075_new.width = width;
			rect = rect.union(t18075_new);
		}
		return ZenUmlBoxes.union(rect, ZenUmlBoxes.number(measurer, c.message.number, math.min(d.fromX, d.toX) - 4.0, d.labelY));
	}

	static ZenUmlRect return_(ITextMeasurer measurer, ZenUmlReturnGeometry r) {
		if (r.isSelf) {
			double iconX = r.fromX + 4.0;
			ZenUmlRect icon = ZenUmlRect.ofDoubleDoubleDoubleDouble(iconX, r.y - 12.0, 12.0, 12.0);
			return ZenUmlBoxes.union(icon, ZenUmlBoxes.text(measurer, r.label, iconX + 16.0, r.y - 1.0, 14.0, 400, 0.0, 0, null));
		}
		ZenUmlRendererReturnEnds d = ZenUmlRenderer.returnDrawing(r);
		ZenUmlRect rect = ZenUmlRect.fromEdges(math.min(r.fromX, r.toX), d.lineY, math.max(r.fromX, r.toX), d.lineY);
		rect = rect.union(ZenUmlRect.fromEdges(math.min(d.arrowX, r.toX), d.lineY - 3.25, math.max(d.arrowX, r.toX), d.lineY + 3.25));
		rect = ZenUmlBoxes.union(rect, ZenUmlBoxes.text(measurer, r.label, d.labelX, d.labelY, 14.0, 400, 0.5, 0, null));
		return ZenUmlBoxes.union(rect, ZenUmlBoxes.number(measurer, r.number, math.min(r.fromX, r.toX) - 4.0, d.labelY));
	}

	static ZenUmlRect fragment(ITextMeasurer measurer, ZenUmlFragmentGeometry f) {
		ZenUmlRect rect = ZenUmlRect.ofDoubleDoubleDoubleDouble(f.x + 0.5, f.y + 0.5, f.width - 1.0, f.height - 1.0);
		rect = rect.union(ZenUmlRect.ofDoubleDoubleDoubleDouble(f.x + 1.0, f.headerY, f.width - 2.0, 25.0));
		rect = ZenUmlBoxes.union(rect, ZenUmlBoxes.text(measurer, ZenUmlRenderer.kindLabel(f.kind), f.x + 27.0, f.headerY + 12.0, 14.0, 600, 0.0, 1, null));
		rect = ZenUmlBoxes.union(rect, (f.number == null) ? null : ZenUmlBoxes.text(measurer, f.number!, f.x - 3.0, f.headerY + 8.0, 12.0, 100, 1.0, 1, null));
		if (f.label.length > 0) {
			rect = ZenUmlBoxes.bracketed(measurer, rect, f.x + 1.0, f.headerY + 40.0, f.label, f.labelWidth);
		}
		for (int i = 1; i < f.sections.length; i++) {
			ZenUmlSectionGeometry section = f.sections[i];
			if (section.label.length == 0) {
				continue;
			}
			double labelY = section.y + 16.0;
			String? inner = null;
			if (((inner = section.innerLabel) != null) && (section.label != "[else]")) {
				rect = ZenUmlBoxes.bracketed(measurer, rect, f.x + 1.0, labelY, inner!, section.innerLabelWidth);
				continue;
			}
			String? keyword = null;
			if ((keyword = section.keyword) != null) {
				double keywordX = f.x + 5.0;
				double keywordWidth = section.keywordWidth ?? 0.0;
				rect = rect.union(ZenUmlRect.ofDoubleDoubleDoubleDouble(keywordX - 4.0, section.y + 1.0, (keywordWidth + (section.detailWidth ?? 0.0)) + 16.0, 20.0));
				rect = ZenUmlBoxes.union(rect, ZenUmlBoxes.text(measurer, keyword!, keywordX, labelY, 14.0, 400, 0.0, 0, null));
				rect = ZenUmlBoxes.union(rect, ZenUmlBoxes.text(measurer, section.detail ?? "", (keywordX + keywordWidth) + 8.0, labelY, 14.0, 400, 0.0, 0, null));
				continue;
			}
			if (section.label != "[else]") {
				rect = rect.union(ZenUmlRect.ofDoubleDoubleDoubleDouble(f.x + 1.0, section.y + 1.0, (section.labelWidth ?? 0.0) + 8.0, 20.0));
			}
			rect = ZenUmlBoxes.union(rect, ZenUmlBoxes.text(measurer, section.label, f.x + 5.0, labelY, 14.0, 400, 0.0, 0, null));
		}
		return rect;
	}

	static ZenUmlRect bracketed(ITextMeasurer measurer, ZenUmlRect rect, double x, double y, String inner, double? innerWidth) {
		double innerX = (x + 3.89) + 4.0;
		rect = ZenUmlBoxes.union(rect, ZenUmlBoxes.text(measurer, "[", x, y, 14.0, 400, 0.0, 0, null));
		rect = ZenUmlBoxes.union(rect, ZenUmlBoxes.text(measurer, inner, innerX, y, 14.0, 400, 0.0, 0, null));
		return ZenUmlBoxes.union(rect, ZenUmlBoxes.text(measurer, "]", (innerX + (innerWidth ?? 0.0)) + 4.0, y, 14.0, 400, 0.0, 0, null));
	}
}
