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
		List<KanbanSectionDrawing> t13067_l = layout.sections;
		int t13068_n = t13067_l.length;
		for (int t13069_i = 0; t13069_i < t13068_n; t13069_i++) {
			KanbanSectionDrawing section = t13067_l[t13069_i];
			{
				bool first = drawn.add(section.id);
				svg.startElementString("g");
				SvgValueHandler t13070_h = SvgValueHandler.ofIntIntSvgWriter(26, 1, svg);
				t13070_h.appendLiteral("cluster undefined section-");
				t13070_h.appendFormattedInt(section.number);
				svg.writeAttributeStringSvgValueHandler("class", t13070_h);
				SvgValueHandler t13071_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
				t13071_h.appendFormattedString(svgId);
				t13071_h.appendLiteral("-");
				t13071_h.appendFormattedString(section.id);
				svg.writeAttributeStringSvgValueHandler("id", t13071_h);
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
		List<KanbanCardDrawing> t13072_l = layout.cards;
		int t13073_n = t13072_l.length;
		for (int t13074_i = 0; t13074_i < t13073_n; t13074_i++) {
			KanbanCardDrawing card = t13072_l[t13074_i];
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
			List<KanbanCardDrawing> t13075_l = layout.cards;
			int t13076_n = t13075_l.length;
			for (int t13077_i = 0; t13077_i < t13076_n; t13077_i++) {
				KanbanCardDrawing card = t13075_l[t13077_i];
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
		List<KanbanCardDrawing> t13078_l = cards;
		int t13079_n = t13078_l.length;
		for (int t13080_i = 0; t13080_i < t13079_n; t13080_i++) {
			KanbanCardDrawing card = t13078_l[t13080_i];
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
		SvgValueHandler t13081_h = SvgValueHandler.ofIntIntSvgWriter(1, 2, svg);
		t13081_h.appendFormattedString(svgId);
		t13081_h.appendLiteral("-");
		t13081_h.appendFormattedString(card.id);
		svg.writeAttributeStringSvgValueHandler("id", t13081_h);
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
		KanbanPriorityLine? t13082_p;
		if ((t13082_p = card.priority) != null) {
			svg.startElementString("line");
			svg.writeAttributeStringDouble("x1", t13082_p!.x);
			svg.writeAttributeStringDouble("y1", t13082_p!.y1);
			svg.writeAttributeStringDouble("x2", t13082_p!.x);
			svg.writeAttributeStringDouble("y2", t13082_p!.y2);
			svg.writeAttributeStringString("stroke-width", "4");
			String? stroke = null;
			if ((stroke = t13082_p!.stroke) != null) {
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
