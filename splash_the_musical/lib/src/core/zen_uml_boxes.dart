// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ZenUmlBoxes {
	static const String FontFamily = "Helvetica, Verdana, serif";
	static const double TitleY = 16.75;

	static List<ZenUmlBox> of(ZenUmlLayout layout, ITextMeasurer measurer) {
		List<ZenUmlBox> boxes = <ZenUmlBox>[];
		String? title = null;
		ZenUmlRect? t18214_p = null;
		if (((title = layout.title) != null) && ((t18214_p = ZenUmlBoxes.text(measurer, title!, 5.0, 16.75, 16.0, 600, 0.0, 1, null)) != null)) {
			boxes.add(ZenUmlBox("title", title!, t18214_p!));
		}
		double dx = layout.contentX;
		double dy = layout.contentY;
		void add(String kind, String name, ZenUmlRect? rect) {
			if (rect != null) {
				boxes.add(ZenUmlBox(kind, name, rect!.offset(dx, dy)));
			}
		}
		List<ZenUmlParticipantGeometry> t18215_l = layout.participants;
		int t18216_n = t18215_l.length;
		for (int t18217_i = 0; t18217_i < t18216_n; t18217_i++) {
			ZenUmlParticipantGeometry p = t18215_l[t18217_i];
			{
				add("participant", p.name, ZenUmlBoxes.participant(measurer, p));
			}
		}
		List<ZenUmlGroupGeometry> t18218_l = layout.groups;
		int t18219_n = t18218_l.length;
		for (int t18220_i = 0; t18220_i < t18219_n; t18220_i++) {
			ZenUmlGroupGeometry g = t18218_l[t18220_i];
			{
				ZenUmlRect rect = ZenUmlRect.ofDoubleDoubleDoubleDouble(g.x - 0.5, g.y - 2.0, g.width + 1.0, g.height + 1.5);
				add("group", g.name, ZenUmlBoxes.union(rect, ZenUmlBoxes.text(measurer, g.name, g.x + (g.width / 2.0), g.y + 10.0, 13.0, 400, 0.5, 2, null)));
			}
		}
		List<ZenUmlMessageGeometry> t18221_l = layout.messages;
		int t18222_n = t18221_l.length;
		for (int t18223_i = 0; t18223_i < t18222_n; t18223_i++) {
			ZenUmlMessageGeometry m = t18221_l[t18223_i];
			{
				add("message", "${m.from} --> ${m.to}", ZenUmlBoxes.message(measurer, m));
			}
		}
		List<ZenUmlSelfCallGeometry> t18224_l = layout.selfCalls;
		int t18225_n = t18224_l.length;
		for (int t18226_i = 0; t18226_i < t18225_n; t18226_i++) {
			ZenUmlSelfCallGeometry s = t18224_l[t18226_i];
			{
				add("message", "${s.participant} --> ${s.participant}", ZenUmlBoxes.selfCall(measurer, s));
			}
		}
		List<ZenUmlCreationGeometry> t18227_l = layout.creations;
		int t18228_n = t18227_l.length;
		for (int t18229_i = 0; t18229_i < t18228_n; t18229_i++) {
			ZenUmlCreationGeometry c = t18227_l[t18229_i];
			{
				add("message", "${c.message.from} --> ${c.message.to}", ZenUmlBoxes.creation(measurer, c));
			}
		}
		List<ZenUmlReturnGeometry> t18230_l = layout.returns;
		int t18231_n = t18230_l.length;
		for (int t18232_i = 0; t18232_i < t18231_n; t18232_i++) {
			ZenUmlReturnGeometry r = t18230_l[t18232_i];
			{
				add("message", "${r.from} --> ${r.to}", ZenUmlBoxes.return_(measurer, r));
			}
		}
		List<ZenUmlFragmentGeometry> t18233_l = layout.fragments;
		int t18234_n = t18233_l.length;
		for (int t18235_i = 0; t18235_i < t18234_n; t18235_i++) {
			ZenUmlFragmentGeometry f = t18233_l[t18235_i];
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
		List<(String, double)> t18237_l = parts;
		int t18238_n = t18237_l.length;
		for (int t18239_i = 0; t18239_i < t18238_n; t18239_i++) {
			(String, double) t18240_e = t18237_l[t18239_i];
			String text = t18240_e.$1;
			double dx = t18240_e.$2;
			{
				width += dx + ZenUmlBoxes.advance(measurer, text!, 14.0, 400);
			}
		}
		ZenUmlRect? t18241_p;
		if ((t18241_p = ZenUmlBoxes.text(measurer, c.message.label, d.labelX, d.labelY, 14.0, 400, 0.5, 0, null)) != null) {
			ZenUmlRect t18242_new = t18241_p!.copy();
			t18242_new.x = d.labelX - (width / 2.0);
			t18242_new.width = width;
			rect = rect.union(t18242_new);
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
