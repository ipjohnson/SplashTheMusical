// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SankeyLayoutStep {
	static const double LabelFontSize = 14.0;
	static const double LabelGap = 6.0;
	static const double ValuePadding = 15.0;
	static const double DefaultWidth = 600.0;
	static final List<String?> Tableau10 = SankeyLayoutStep.buildTableau10();

	static List<String?> buildTableau10() {
		return <String?>["#4e79a7", "#f28e2c", "#e15759", "#76b7b2", "#59a14f", "#edc949", "#af7aa1", "#ff9da7", "#9c755f", "#bab0ab"];
	}

	static SankeyLayout run(SankeyDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		MermaidConfig config = context.config;
		SankeyDiagramConfig sankey = config.sankey;
		double width = sankey.width ?? 600.0;
		double height = sankey.height ?? 600.0;
		bool showValues = sankey.showValues ?? true;
		String prefix = sankey.prefix ?? "";
		String suffix = sankey.suffix ?? "";
		bool outlined = sankey.labelStyle == "outlined";
		Map<String, String>? nodeColors = sankey.nodeColors;
		String linkColor = sankey.linkColor ?? "gradient";
		SankeyDb db = SankeyDb.from(document);
		SankeyGraph graph = SankeyGraph();
		List<SankeyNode?> nodes = List<SankeyNode?>.filled(db.nodes.length, null);
		for (int i = 0; i < nodes.length; i++) {
			nodes[i] = graph.addNode();
		}
		List<SankeyDbLink> t14607_l = db.links;
		int t14608_n = t14607_l.length;
		for (int t14609_i = 0; t14609_i < t14608_n; t14609_i++) {
			SankeyDbLink link = t14607_l[t14609_i];
			{
				graph.addLink(nodes[link.source]!, nodes[link.target]!, link.value);
			}
		}
		SankeyOptions options = SankeyOptions();
		options.x1 = width;
		options.y1 = height;
		options.nodeWidth = sankey.nodeWidth ?? 10.0;
		options.nodePadding = (sankey.nodePadding ?? 12.0) + (showValues ? 15.0 : 0.0);
		String? t14610_s;
		options.align = ((t14610_s = sankey.nodeAlignment) == "left") ? 1 : ((t14610_s == "right") ? 2 : ((t14610_s == "center") ? 3 : 0));
		try {
			layout$.SankeyLayout.run(graph, options, context.layoutCheck());
		} catch (t14611_e) {
			if (t14611_e is SankeyException) {
				SankeyException e = t14611_e;
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, e.message, 0, 0));
			} else {
				rethrow;
			}
		}
		int centralLayer = SankeyLayoutStep.centralLayer(graph);
		Map<String, int> scheme = <String, int>{};
		String? colorFn(String id) {
			String color;
			List<String?> custom = List<String?>.filled(1, null);
			if ((nodeColors != null) && (dictionaryTryGetValue<String, String>(nodeColors!, id, custom, null))) {
				color = custom[0]!;
			} else {
				Int32List index = Int32List(1);
				if (!(dictionaryTryGetValue<String, int>(scheme, id, index, 0))) {
					index[0] = scheme.length;
					dictionaryAdd(scheme, id, index[0]);
				}
				color = SankeyLayoutStep.Tableau10[index[0].remainder(SankeyLayoutStep.Tableau10.length)]!;
			}
			return SvgValues.isAllowedPaint(chars(color), 0, color.length) ? color : null;
		}
		int uid = 0;
		List<SankeyNodeDrawing?> nodeDrawings = List<SankeyNodeDrawing?>.filled(nodes.length, null);
		for (int i = 0; i < nodes.length; i++) {
			SankeyNode? node = nodes[i];
			String id = db.nodes[i];
			nodeDrawings[i] = SankeyNodeDrawing(id, "${context.svgId}-node-${++uid}", node!.x0, node!.y0, node!.x1, node!.y1, colorFn(id));
		}
		FontSpec font = FontSpec.ofStringDoubleIntFontStyle(SankeyLayoutStep.fontFamily(config), 14.0, 400, 0);
		double dy = showValues ? 0.0 : 4.8999999999999995;
		List<SankeyLabelDrawing?> labels = List<SankeyLabelDrawing?>.filled(nodes.length, null);
		for (int i = 0; i < nodes.length; i++) {
			SankeyNode? node = nodes[i];
			String id = db.nodes[i];
			String text = showValues ? "${id} ${prefix}${JsNumber.toString_(JsMath.round(node!.value * 100.0) / 100.0)}${suffix}" : id;
			bool anchorEnd = outlined ? (node!.layer < centralLayer) : (!(node!.x0 < (width / 2.0)));
			double x = anchorEnd ? (node!.x0 - 6.0) : (node!.x1 + 6.0);
			double y = (node!.y1 + node!.y0) / 2.0;
			TextMetrics metrics = SankeyLayoutStep.drawn(context.textMeasurer, text, font);
			double baseline = y + dy;
			SankeyBox box = SankeyBox.ofDoubleDoubleDoubleDouble(anchorEnd ? (x - metrics.width) : x, baseline - metrics.ascent, metrics.width, metrics.height);
			labels[i] = SankeyLabelDrawing(text, x, y, anchorEnd, box);
		}
		List<SankeyLinkDrawing?> links = List<SankeyLinkDrawing?>.filled(graph.links.length, null);
		StringBuffer path = StringBuffer();
		for (int i = 0; i < links.length; i++) {
			layout$.SankeyLink link = graph.links[i];
			String source = db.nodes[link.source.index];
			String target = db.nodes[link.target.index];
			String? gradientId = null;
			String? startColor = null;
			String? endColor = null;
			String? stroke;
			if (linkColor == "gradient") {
				gradientId = "${context.svgId}-linearGradient-${++uid}";
				startColor = colorFn(source);
				endColor = colorFn(target);
				stroke = "url(#${gradientId!})";
			} else if (linkColor == "source") {
				stroke = colorFn(source);
			} else if (linkColor == "target") {
				stroke = colorFn(target);
			} else {
				stroke = SvgValues.isAllowedPaint(chars(linkColor), 0, linkColor.length) ? linkColor : null;
			}
			double x0 = link.source.x1;
			double x1 = link.target.x0;
			(path..clear());
			PathWriter writer = PathWriter.ofStringBuilderNullableInt(path, null);
			writer.moveTo(x0, link.y0);
			double middle = (x0 + x1) / 2.0;
			writer.bezierCurveTo(middle, link.y0, middle, link.y1, x1, link.y1);
			SankeyBox box = SankeyBox.ofDoubleDoubleDoubleDouble(math.min(x0, x1), math.min(link.y0, link.y1), (x1 - x0).abs(), (link.y1 - link.y0).abs());
			links[i] = SankeyLinkDrawing(source, target, gradientId, x0, x1, startColor, endColor, path.toString(), stroke, math.max(1.0, link.width), box);
		}
		SankeyLayoutStepBounds bounds = SankeyLayoutStepBounds();
		List<SankeyNodeDrawing?> t14612_a = nodeDrawings;
		int t14613_o = 0;
		int t14614_n = nodeDrawings.length;
		for (int t14615_i = 0; t14615_i < t14614_n; t14615_i++) {
			SankeyNodeDrawing node = t14612_a[t14613_o + t14615_i]!;
			{
				bounds.add(node.x0, node.y0, node.x1, node.y1);
			}
		}
		List<SankeyLabelDrawing?> t14616_a = labels;
		int t14617_o = 0;
		int t14618_n = labels.length;
		for (int t14619_i = 0; t14619_i < t14618_n; t14619_i++) {
			SankeyLabelDrawing label = t14616_a[t14617_o + t14619_i]!;
			{
				bounds.add(label.box.x, label.box.y, label.box.x + label.box.width, label.box.y + label.box.height);
			}
		}
		List<SankeyLinkDrawing?> t14620_a = links;
		int t14621_o = 0;
		int t14622_n = links.length;
		for (int t14623_i = 0; t14623_i < t14622_n; t14623_i++) {
			SankeyLinkDrawing link = t14620_a[t14621_o + t14623_i]!;
			{
				bounds.add(link.box.x, link.box.y, link.box.x + link.box.width, link.box.y + link.box.height);
			}
		}
		SvgViewBox viewBox = bounds.empty ? (SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 0.0)) : (SvgViewBox.ofDoubleDoubleDoubleDouble(bounds.MinX, bounds.MinY, bounds.MaxX - bounds.MinX, bounds.MaxY - bounds.MinY));
		SankeyLayout t14624_new = SankeyLayout(viewBox.width, (sankey.useMaxWidth ?? false) ? null : viewBox.height);
		t14624_new.viewBox = viewBox;
		t14624_new.nodes = nodeDrawings.cast<SankeyNodeDrawing>();
		t14624_new.labels = labels.cast<SankeyLabelDrawing>();
		t14624_new.outlined = outlined;
		t14624_new.labelDy = showValues ? "0em" : "0.35em";
		t14624_new.links = links.cast<SankeyLinkDrawing>();
		return t14624_new;
	}

	static int centralLayer(SankeyGraph graph) {
		double maxValue = 0.0;
		int layer = 0;
		List<SankeyNode> t14625_l = graph.nodes;
		int t14626_n = t14625_l.length;
		for (int t14627_i = 0; t14627_i < t14626_n; t14627_i++) {
			SankeyNode node = t14625_l[t14627_i];
			{
				if (node.value > maxValue) {
					maxValue = node.value;
					layer = node.layer;
				}
			}
		}
		return layer;
	}

	static String fontFamily(MermaidConfig config) {
		MermaidValue? variables = config.themeVariables;
		MermaidValue? value = ((variables != null) && (variables!.kind == 5)) ? variables!.getItem("fontFamily") : null;
		MermaidValue? font = null;
		return StringTrim.trimEndStringChar((((font = value) != null) && (font!.kind == 3)) ? font!.string : (config.fontFamily ?? ""), 59);
	}

	static TextMetrics drawn(ITextMeasurer measurer, String text, FontSpec font) {
		String collapsed = StringJoin.joinCharStringArray(32, StringSplit.splitStringCharArrayBoolBool(text, Uint16List.fromList([32, 9, 10, 13]), true, false));
		TextMetrics metrics = measurer.measure(chars(collapsed), 0, collapsed.length, font);
		return TextMetrics.ofDoubleDoubleDouble((metrics.width * 64.0).ceilToDouble() / 64.0, JsMath.round(metrics.ascent), JsMath.round(metrics.descent));
	}
}
