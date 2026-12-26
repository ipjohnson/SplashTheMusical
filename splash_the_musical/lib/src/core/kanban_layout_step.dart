// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class KanbanLayoutStep {
	static const String DiagramType = "kanban";
	static const double Padding = 10.0;
	static const double TitleHeight = 25.0;
	static const double LabelPadding = 10.0;
	static const double CornerRadius = 5.0;
	static const double CardGap = 5.0;

	static KanbanLayout run(KanbanDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		MermaidConfig config = context.config;
		List<KanbanDataNode> nodes = KanbanData.from(document).nodes;
		FlowchartMeasure measure = FlowchartMeasure(config, context.svgId, "kanban", context.textMeasurer, null, null, context.checkpoint);
		double? t12850_p;
		double width = ((((t12850_p = config.kanban.sectionWidth) != null) && (t12850_p! != 0.0)) && (!t12850_p!.isNaN)) ? t12850_p! : 200.0;
		double titleTop = config.flowchart.subGraphTitleMargin.top ?? 0.0;
		String? t12851_p;
		bool linked = ((t12851_p = config.kanban.ticketBaseUrl) != null) && (t12851_p!.length > 0);
		List<(KanbanDataNode, double, FlowchartLabelBox)> titles = <(KanbanDataNode, double, FlowchartLabelBox)>[];
		double maxLabelHeight = 25.0;
		List<KanbanDataNode> t12853_l = nodes;
		int t12854_n = t12853_l.length;
		for (int t12855_i = 0; t12855_i < t12854_n; t12855_i++) {
			KanbanDataNode node = t12853_l[t12855_i];
			{
				if (!node.isGroup) {
					continue;
				}
				context.checkpoint.check(0, 0);
				int count = titles.length + 1;
				double x = (width * (count.toDouble())) + ((((count - 1).toDouble()) * 10.0) / 2.0);
				FlowchartLabelBox label = measure.text(node.label, 2, width, measure.edgeHtmlLabels, null);
				maxLabelHeight = math.max(maxLabelHeight, label.height);
				titles.add((node, x, label));
			}
		}
		KanbanLayoutStepBounds bounds = KanbanLayoutStepBounds();
		List<KanbanSectionDrawing> sections = <KanbanSectionDrawing>[];
		List<KanbanCardDrawing> cards = <KanbanCardDrawing>[];
		Float64List heights = Float64List(nodes.length);
		double top = (((-width) * 3.0) / 2.0) + maxLabelHeight;
		for (int i = 0; i < titles.length; i++) {
			(KanbanDataNode, double, FlowchartLabelBox) t12856_t = titles[i];
			KanbanDataNode? section = t12856_t.$1;
			double x = t12856_t.$2;
			FlowchartLabelBox? label = t12856_t.$3;
			double y = top;
			for (int j = 0; j < nodes.length; j++) {
				KanbanDataNode? item = null;
				if ((!(((item = nodes[j]) != null) && (item!.isGroup == false))) || (item!.parentId != section!.id)) {
					continue;
				}
				context.checkpoint.check(0, 0);
				Float64List t12859_r = Float64List(1);
				t12859_r[0] = heights[j];
				(KanbanCardDrawing, double, double) t12860_v;
				try {
					t12860_v = KanbanLayoutStep.card(measure, item!, width - 15.0, linked, t12859_r);
				} finally {
					heights[j] = t12859_r[0];
				}
				(KanbanCardDrawing, double, double) t12862_t = t12860_v;
				KanbanCardDrawing? card = t12862_t.$1;
				double boxTop = t12862_t.$2;
				double boxHeight = t12862_t.$3;
				double centre = y + (boxHeight / 2.0);
				KanbanCardDrawing t12863_new = card!.copy();
				t12863_new.x = x;
				t12863_new.y = centre;
				t12863_new.column = section!.id;
				t12863_new.stack_ = boxHeight;
				card = t12863_new;
				cards.add(card!);
				bounds.addCard(card!, boxTop + centre, boxHeight);
				y = (centre + (boxHeight / 2.0)) + 5.0;
			}
			double rect_1 = x - (width / 2.0);
			double rect_2 = ((-width) * 3.0) / 2.0;
			double height = math.max((y - top) + 30.0, 50.0) + (maxLabelHeight - 25.0);
			KanbanLabel title = KanbanLabel.ofFlowchartLabelBoxDoubleDouble(label!, (x - (label!.width / 2.0)) + label!.x, ((((-width) * 3.0) / 2.0) + titleTop) + label!.y);
			sections.add(KanbanSectionDrawing(section!.id, i + 1, rect_1, rect_2, width, height, title));
			bounds.add(rect_1, rect_2, width, height);
			bounds.addLabel(title, 0.0, 0.0);
		}
		double padding = config.mindmap.padding ?? (config.kanban.padding ?? 10.0);
		(double, double, double, double) t12864_t = bounds.box();
		double minX = t12864_t.$1;
		double minY = t12864_t.$2;
		double drawnWidth = t12864_t.$3;
		double drawnHeight = t12864_t.$4;
		double svgWidth = drawnWidth + (padding * 2.0);
		double svgHeight = drawnHeight + (padding * 2.0);
		bool useMaxWidth = config.mindmap.useMaxWidth ?? (config.kanban.useMaxWidth ?? true);
		KanbanLayout t12865_new = KanbanLayout(svgWidth, useMaxWidth ? null : svgHeight, sections, cards);
		t12865_new.viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(minX - padding, minY - padding, svgWidth, svgHeight);
		t12865_new.look = config.look ?? "classic";
		t12865_new.fontSize = measure.font.size;
		t12865_new.cardsTop = top;
		t12865_new.titleExtra = maxLabelHeight - 25.0;
		t12865_new.padding = padding;
		return t12865_new;
	}

	static double columnHeight(double stack_, double titleExtra) {
		return math.max(stack_ + 30.0, 50.0) + titleExtra;
	}

	static (KanbanCardDrawing, double, double) card(FlowchartMeasure measure, KanbanDataNode item, double width, bool linked, Float64List drawnHeight) {
		double labelWidth = width - 10.0;
		FlowchartLabelBox title = measure.text(item.label, 2, labelWidth, measure.nodeHtmlLabels, null);
		FlowchartLabelBox ticket = measure.text(item.ticket ?? "", 2, labelWidth, measure.edgeHtmlLabels, null);
		FlowchartLabelBox assigned = measure.text(item.assigned ?? "", 2, labelWidth, measure.edgeHtmlLabels, null);
		double heightAdjust = math.max(ticket.height, assigned.height) / 2.0;
		double totalHeight = math.max(title.height + 20.0, drawnHeight[0]) + heightAdjust;
		drawnHeight[0] = totalHeight;
		double x = (-width) / 2.0;
		double y = (-totalHeight) / 2.0;
		double lineY = 2.5.floorToDouble();
		String? priority = null;
		String? t12866_p;
		KanbanCardDrawing card = KanbanCardDrawing(item.id, 0.0, 0.0, width, totalHeight, KanbanLayoutStep.placed(title, 10.0 - (width / 2.0), (-heightAdjust) - (title.height / 2.0)), KanbanLayoutStep.placed(ticket, 10.0 - (width / 2.0), (-heightAdjust) + (title.height / 2.0)), linked && (((t12866_p = item.ticket) != null) && (t12866_p!.length > 0)), KanbanLayoutStep.placed(assigned, ((10.0 + (width / 2.0)) - assigned.width) - 20.0, (-heightAdjust) + (title.height / 2.0)), (((priority = item.priority) != null) && (priority!.length > 0)) ? (KanbanPriorityLine.ofDoubleDoubleDoubleString(x + 2.0, y + lineY, (y + totalHeight) - lineY, KanbanLayoutStep.stroke(priority!))) : null);
		double boxTop = y;
		double boxBottom = y + totalHeight;
		List<KanbanLabel?> t12870_a = <KanbanLabel?>[card.title, card.ticket, card.assigned];
		int t12871_o = 0;
		int t12872_n = 3;
		for (int t12873_i = 0; t12873_i < t12872_n; t12873_i++) {
			KanbanLabel label = t12870_a[t12871_o + t12873_i]!;
			{
				if (label.box.hasText) {
					boxTop = math.min(boxTop, label.y);
					boxBottom = math.max(boxBottom, label.y + label.box.height);
				}
			}
		}
		return (card, boxTop, boxBottom - boxTop);
	}

	static KanbanLabel placed(FlowchartLabelBox box, double x, double y) {
		box.alignStart = box.html;
		return KanbanLabel.ofFlowchartLabelBoxDoubleDouble(box, x + box.x, y + box.y);
	}

	static String? stroke(String priority) {
		return (priority == "Very High") ? "red" : ((priority == "High") ? "orange" : ((priority == "Low") ? "blue" : ((priority == "Very Low") ? "lightblue" : null)));
	}
}
