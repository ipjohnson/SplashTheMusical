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
		double? t12958_p;
		double width = ((((t12958_p = config.kanban.sectionWidth) != null) && (t12958_p! != 0.0)) && (!t12958_p!.isNaN)) ? t12958_p! : 200.0;
		double titleTop = config.flowchart.subGraphTitleMargin.top ?? 0.0;
		String? t12959_p;
		bool linked = ((t12959_p = config.kanban.ticketBaseUrl) != null) && (t12959_p!.length > 0);
		List<(KanbanDataNode, double, FlowchartLabelBox)> titles = <(KanbanDataNode, double, FlowchartLabelBox)>[];
		double maxLabelHeight = 25.0;
		List<KanbanDataNode> t12961_l = nodes;
		int t12962_n = t12961_l.length;
		for (int t12963_i = 0; t12963_i < t12962_n; t12963_i++) {
			KanbanDataNode node = t12961_l[t12963_i];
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
			(KanbanDataNode, double, FlowchartLabelBox) t12964_t = titles[i];
			KanbanDataNode? section = t12964_t.$1;
			double x = t12964_t.$2;
			FlowchartLabelBox? label = t12964_t.$3;
			double y = top;
			for (int j = 0; j < nodes.length; j++) {
				KanbanDataNode? item = null;
				if ((!(((item = nodes[j]) != null) && (item!.isGroup == false))) || (item!.parentId != section!.id)) {
					continue;
				}
				context.checkpoint.check(0, 0);
				Float64List t12967_r = Float64List(1);
				t12967_r[0] = heights[j];
				(KanbanCardDrawing, double, double) t12968_v;
				try {
					t12968_v = KanbanLayoutStep.card(measure, item!, width - 15.0, linked, t12967_r);
				} finally {
					heights[j] = t12967_r[0];
				}
				(KanbanCardDrawing, double, double) t12970_t = t12968_v;
				KanbanCardDrawing? card = t12970_t.$1;
				double boxTop = t12970_t.$2;
				double boxHeight = t12970_t.$3;
				double centre = y + (boxHeight / 2.0);
				KanbanCardDrawing t12971_new = card!.copy();
				t12971_new.x = x;
				t12971_new.y = centre;
				t12971_new.column = section!.id;
				t12971_new.stack_ = boxHeight;
				card = t12971_new;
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
		(double, double, double, double) t12972_t = bounds.box();
		double minX = t12972_t.$1;
		double minY = t12972_t.$2;
		double drawnWidth = t12972_t.$3;
		double drawnHeight = t12972_t.$4;
		double svgWidth = drawnWidth + (padding * 2.0);
		double svgHeight = drawnHeight + (padding * 2.0);
		bool useMaxWidth = config.mindmap.useMaxWidth ?? (config.kanban.useMaxWidth ?? true);
		KanbanLayout t12973_new = KanbanLayout(svgWidth, useMaxWidth ? null : svgHeight, sections, cards);
		t12973_new.viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(minX - padding, minY - padding, svgWidth, svgHeight);
		t12973_new.look = config.look ?? "classic";
		t12973_new.fontSize = measure.font.size;
		t12973_new.cardsTop = top;
		t12973_new.titleExtra = maxLabelHeight - 25.0;
		t12973_new.padding = padding;
		return t12973_new;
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
		String? t12974_p;
		KanbanCardDrawing card = KanbanCardDrawing(item.id, 0.0, 0.0, width, totalHeight, KanbanLayoutStep.placed(title, 10.0 - (width / 2.0), (-heightAdjust) - (title.height / 2.0)), KanbanLayoutStep.placed(ticket, 10.0 - (width / 2.0), (-heightAdjust) + (title.height / 2.0)), linked && (((t12974_p = item.ticket) != null) && (t12974_p!.length > 0)), KanbanLayoutStep.placed(assigned, ((10.0 + (width / 2.0)) - assigned.width) - 20.0, (-heightAdjust) + (title.height / 2.0)), (((priority = item.priority) != null) && (priority!.length > 0)) ? (KanbanPriorityLine.ofDoubleDoubleDoubleString(x + 2.0, y + lineY, (y + totalHeight) - lineY, KanbanLayoutStep.stroke(priority!))) : null);
		double boxTop = y;
		double boxBottom = y + totalHeight;
		List<KanbanLabel?> t12978_a = <KanbanLabel?>[card.title, card.ticket, card.assigned];
		int t12979_o = 0;
		int t12980_n = 3;
		for (int t12981_i = 0; t12981_i < t12980_n; t12981_i++) {
			KanbanLabel label = t12978_a[t12979_o + t12981_i]!;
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
