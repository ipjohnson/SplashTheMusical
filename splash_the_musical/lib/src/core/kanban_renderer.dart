// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class KanbanRenderer {

	static void render(KanbanLayout layout, SvgWriter svg, String svgId, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "sections");
		Set<String> drawn = <String>{};
		List<KanbanSectionDrawing> t12959_l = layout.sections;
		int t12960_n = t12959_l.length;
		for (int t12961_i = 0; t12961_i < t12960_n; t12961_i++) {
			KanbanSectionDrawing section = t12959_l[t12961_i];
			{
				bool first = drawn.add(section.id);
				svg.startElementString("g");
				SvgValueHandler t12962_h = SvgValueHandler.ofIntIntSvgWriter(26, 1, svg);
				t12962_h.appendLiteral("cluster undefined section-");
				t12962_h.appendFormattedInt(section.number);
				svg.writeAttributeStringSvgValueHandler("class", t12962_h);
				SvgValueHandler t12963_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
				t12963_h.appendFormattedString(svgId);
				t12963_h.appendLiteral("-");
				t12963_h.appendFormattedString(section.id);
				svg.writeAttributeStringSvgValueHandler("id", t12963_h);
				svg.writeAttributeStringString("data-look", layout.look);
				svg.beginLayer(section.id);
				bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(section.id, 0));
				KanbanRenderer.writeRect(svg, section.x, section.y, section.width, section.height);
				if ((first && (messages != null)) && messages!.drawsGrown(section.id)) {
					AnimationStylesheet.endGroup(svg, animated);
					svg.endLayer();
					messages!.writeGrown(svg, section.id, (SvgWriter writer, (double, double, double, double) box) => KanbanRenderer.writeRect(writer, box.$1, box.$2, box.$3, box.$4));
					svg.beginLayer(section.id);
					animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(section.id, 0));
				}
				KanbanRenderer.writeLabel(svg, section.label, "cluster-label", layout.fontSize, false);
				AnimationStylesheet.endGroup(svg, animated);
				svg.endLayer();
				if (first) {
					if (messages != null) {
						messages!.writeTokens(svg, section.id);
					}
				}
				svg.endElement();
			}
		}
		svg.endElement();
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "items");
		List<KanbanCardDrawing> t12964_l = layout.cards;
		int t12965_n = t12964_l.length;
		for (int t12966_i = 0; t12966_i < t12965_n; t12966_i++) {
			KanbanCardDrawing card = t12964_l[t12966_i];
			{
				svg.beginLayer(card.id);
				bool animated = AnimationStylesheet.startGroup(svg, (animation == null) ? null : animation!.classOf(card.id, 0));
				KanbanRenderer.writeCard(svg, card, svgId, layout.fontSize);
				AnimationStylesheet.endGroup(svg, animated);
				svg.endLayer();
			}
		}
		svg.endElement();
		if ((states != null) && KanbanRenderer.drawsAny(layout.cards, states!)) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-states");
			Set<String> seen = <String>{};
			List<KanbanCardDrawing> t12967_l = layout.cards;
			int t12968_n = t12967_l.length;
			for (int t12969_i = 0; t12969_i < t12968_n; t12969_i++) {
				KanbanCardDrawing card = t12967_l[t12969_i];
				{
					if (seen.add(card.id)) {
						states!.writeOn(svg, card.id, card.x, card.y, card.width, card.height);
					}
				}
			}
			svg.endElement();
		}
	}

	static bool drawsAny(List<KanbanCardDrawing> cards, StateDrawing states) {
		List<KanbanCardDrawing> t12970_l = cards;
		int t12971_n = t12970_l.length;
		for (int t12972_i = 0; t12972_i < t12971_n; t12972_i++) {
			KanbanCardDrawing card = t12970_l[t12972_i];
			{
				if (states.drawsString(card.id)) {
					return true;
				}
			}
		}
		return false;
	}

	static void writeRect(SvgWriter svg, double x, double y, double width, double height) {
		svg.startElementString("rect");
		svg.writeAttributeStringDouble("rx", 5.0);
		svg.writeAttributeStringDouble("ry", 5.0);
		svg.writeAttributeStringDouble("x", x);
		svg.writeAttributeStringDouble("y", y);
		svg.writeAttributeStringDouble("width", width);
		svg.writeAttributeStringDouble("height", height);
		svg.endElement();
	}

	static void writeCard(SvgWriter svg, KanbanCardDrawing card, String svgId, double fontSize) {
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "node undefined");
		SvgValueHandler t12973_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
		t12973_h.appendFormattedString(svgId);
		t12973_h.appendLiteral("-");
		t12973_h.appendFormattedString(card.id);
		svg.writeAttributeStringSvgValueHandler("id", t12973_h);
		svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(card.x, card.y, ", "));
		svg.startElementString("rect");
		svg.writeAttributeStringString("class", "basic label-container __APA__");
		svg.writeAttributeStringDouble("rx", 5.0);
		svg.writeAttributeStringDouble("ry", 5.0);
		svg.writeAttributeStringDouble("x", (-card.width) / 2.0);
		svg.writeAttributeStringDouble("y", (-card.height) / 2.0);
		svg.writeAttributeStringDouble("width", card.width);
		svg.writeAttributeStringDouble("height", card.height);
		svg.endElement();
		if (card.ticketLinked && card.ticket.box.hasText) {
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "kanban-ticket-link");
			KanbanRenderer.writeLabel(svg, card.ticket, "label", fontSize, true);
			svg.endElement();
		}
		KanbanRenderer.writeLabel(svg, card.title, "label", fontSize, false);
		if (!card.ticketLinked) {
			KanbanRenderer.writeLabel(svg, card.ticket, "label", fontSize, false);
		}
		KanbanRenderer.writeLabel(svg, card.assigned, "label", fontSize, false);
		KanbanPriorityLine? t12974_p;
		if ((t12974_p = card.priority) != null) {
			svg.startElementString("line");
			svg.writeAttributeStringDouble("x1", t12974_p!.x);
			svg.writeAttributeStringDouble("y1", t12974_p!.y1);
			svg.writeAttributeStringDouble("x2", t12974_p!.x);
			svg.writeAttributeStringDouble("y2", t12974_p!.y2);
			svg.writeAttributeStringString("stroke-width", "4");
			String? stroke = null;
			if ((stroke = t12974_p!.stroke) != null) {
				svg.writeAttributeStringString("stroke", stroke!);
			}
			svg.endElement();
		}
		svg.endElement();
	}

	static void writeLabel(SvgWriter svg, KanbanLabel label, String cls, double fontSize, bool underline) {
		FlowchartLabelBox box = label.box;
		if (!box.hasText) {
			return;
		}
		svg.startElementString("g");
		svg.writeAttributeStringString("class", cls);
		svg.writeAttributeStringT<SvgTranslate>("transform", SvgTranslate.ofDoubleDoubleString(label.x, label.y, ", "));
		svg.startElementString("text");
		svg.writeAttributeStringString("text-anchor", box.alignStart ? "start" : "middle");
		svg.writeAttributeStringDouble("font-size", fontSize);
		if (underline) {
			svg.writeAttributeStringString("text-decoration", "underline");
		}
		double baseline = (box.lineHeight / 2.0) + (fontSize * 0.35);
		for (int i = 0; i < box.lines.length; i++) {
			List<LabelRun> line = box.lines[i];
			for (int j = 0; j < line.length; j++) {
				LabelRun run = line[j];
				svg.startElementString("tspan");
				if (j == 0) {
					svg.writeAttributeStringDouble("x", box.alignStart ? 0.0 : (box.width / 2.0));
					svg.writeAttributeStringDouble("y", ((i.toDouble()) * box.lineHeight) + baseline);
				}
				if (run.bold) {
					svg.writeAttributeStringString("font-weight", "bold");
				}
				if (run.italic) {
					svg.writeAttributeStringString("font-style", "italic");
				}
				svg.writeText(chars(run.text), 0, run.text.length);
				svg.endElement();
			}
		}
		svg.endElement();
		svg.endElement();
	}
}
