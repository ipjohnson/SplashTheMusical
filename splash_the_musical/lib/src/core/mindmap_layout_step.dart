// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MindmapLayoutStep {
	static const String CoseBilkent = "cose-bilkent";
	static const String DiagramType = "mindmap";

	static MindmapLayout run(MindmapDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		MermaidConfig config = context.config;
		MindmapDiagramConfig mindmap = config.mindmap;
		FlowchartMeasure measure = MindmapLayoutStep.measure(context);
		FlowchartStyle style = EdgeLabelBackground.inLook(MindmapLayoutStep.style(config, measure), context, null);
		(List<MindmapLayoutNode>, List<FlowEdge>) t13013_t = MindmapData.get(document, config);
		List<MindmapLayoutNode>? nodes = t13013_t.$1;
		List<FlowEdge>? edges = t13013_t.$2;
		if (nodes!.length == 0) {
			return MindmapLayout(0.0, null, null, style);
		}
		FlowchartDagre painter = FlowchartDagre(measure, "mindmap", 0.0, 0.0, context);
		FlowchartDrawing root = MindmapLayoutStep.draw(measure, painter, nodes!, edges!, MindmapLayoutStep.layoutName(context), context);
		ShapeBounds bounds = root.bounds();
		if (bounds.isEmpty) {
			bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 0.0);
		}
		double padding = mindmap.padding ?? 10.0;
		double width = bounds.width + (padding * 2.0);
		double height = bounds.height + (padding * 2.0);
		MindmapLayout t13014_new = MindmapLayout(width, (!(mindmap.useMaxWidth ?? true)) ? height : null, root, style);
		t13014_new.viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(bounds.minX - padding, bounds.minY - padding, width, height);
		return t13014_new;
	}

	static String layoutName(DiagramRenderContext context) {
		bool sets(MermaidValue? config) {
			List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
			return (((config != null) && (config!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(config!.entries, "layout", value, null))) && (value[0]!.kind != 0);
		}
		MermaidStyleKey key = context.styles.key;
		return (sets(key.documentConfig) || sets(key.siteConfig)) ? (context.config.layout ?? "cose-bilkent") : "cose-bilkent";
	}

	static FlowchartDrawing draw(FlowchartMeasure measure, FlowchartDagre painter, List<MindmapLayoutNode> nodes, List<FlowEdge> edges, String layout, DiagramRenderContext context) {
		if (layout != "cose-bilkent") {
			if ((GraphLayoutChoice.hostEngine(layout, context) != null) || ((layout == "dagre") || (layout == "elk"))) {
				List<FlowNode> flowNodes = <FlowNode>[];
				List<MindmapLayoutNode> t13016_l = nodes;
				int t13017_n = t13016_l.length;
				for (int t13018_i = 0; t13018_i < t13017_n; t13018_i++) {
					MindmapLayoutNode node = t13016_l[t13018_i];
					{
						flowNodes.add(node.node);
					}
				}
				return GraphDrawing.draw(measure, painter, flowNodes, edges, "TB", 50.0, 50.0, context, null);
			}
			context.report(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "STM has no layout ${layout}, so the mindmap is laid out with cose-bilkent.", 0, 0));
		}
		return MindmapLayoutStep.cose(measure, painter, nodes, edges, context);
	}

	static (List<CoseLayoutNode?>, List<CoseLayoutEdge?>) coseInputMindmapDocumentDiagramRenderContext(MindmapDocument document, DiagramRenderContext context) {
		(List<MindmapLayoutNode>, List<FlowEdge>) t13019_t = MindmapData.get(document, context.config);
		List<MindmapLayoutNode>? nodes = t13019_t.$1;
		List<FlowEdge>? edges = t13019_t.$2;
		return MindmapLayoutStep.coseInputFlowchartMeasureListListDiagramRenderContext(MindmapLayoutStep.measure(context), nodes!, edges!, context);
	}

	static FlowchartMeasure measure(DiagramRenderContext context) {
		FlowchartMeasure t13021_new = FlowchartMeasure(context.config, context.svgId, "mindmap", context.textMeasurer, null, (context.config.flowchart.wrappingWidth, 0.0), context.checkpoint);
		t13021_new.svgLabelsStartAnchored = true;
		return t13021_new;
	}

	static (List<CoseLayoutNode?>, List<CoseLayoutEdge?>) coseInputFlowchartMeasureListListDiagramRenderContext(FlowchartMeasure measure, List<MindmapLayoutNode> nodes, List<FlowEdge> edges, DiagramRenderContext context) {
		List<CoseLayoutNode?> input = List<CoseLayoutNode?>.filled(nodes.length, null);
		for (int i = 0; i < nodes.length; i++) {
			context.checkpoint.check(0, 0);
			MindmapLayoutNode entry = nodes[i];
			FlowNode node = entry.node;
			measure.node(node, "TB", entry.width, entry.height, null);
			input[i] = CoseLayoutNode.ofStringDoubleDoubleNullableDoubleNullableDouble(node.id, floatRound(node.width), floatRound(node.height), null, null);
		}
		List<CoseLayoutEdge?> links = List<CoseLayoutEdge?>.filled(edges.length, null);
		for (int i = 0; i < edges.length; i++) {
			links[i] = CoseLayoutEdge.ofStringStringString(edges[i].id, edges[i].start, edges[i].end);
		}
		return (input, links);
	}

	static FlowchartDrawing cose(FlowchartMeasure measure, FlowchartDagre painter, List<MindmapLayoutNode> nodes, List<FlowEdge> edges, DiagramRenderContext context) {
		(List<CoseLayoutNode?>, List<CoseLayoutEdge?>) t13022_t = MindmapLayoutStep.coseInputFlowchartMeasureListListDiagramRenderContext(measure, nodes, edges, context);
		List<CoseLayoutNode?>? input = t13022_t.$1;
		List<CoseLayoutEdge?>? links = t13022_t.$2;
		(List<CosePositionedNode?>, List<CosePositionedEdge?>) t13023_t = CoseBilkentLayout.execute(input!.cast<CoseLayoutNode>(), links!.cast<CoseLayoutEdge>(), CoseRandom(1, null), context.layoutCheck());
		List<CosePositionedNode?>? placed = t13023_t.$1;
		List<CosePositionedEdge?>? routes = t13023_t.$2;
		context.checkpoint.check(0, 0);
		FlowchartDrawing drawing = FlowchartDrawing();
		for (int i = 0; i < nodes.length; i++) {
			FlowNode node = nodes[i].node;
			node.x = placed![i]!.x;
			node.y = placed![i]!.y;
			drawing.nodes.add(painter.nodeDrawing(node));
		}
		for (int i = 0; i < edges.length; i++) {
			FlowEdge edge = edges[i];
			CosePositionedEdge route = routes![i]!;
			edge.points = <PathPoint>[PathPoint.ofDoubleDouble(route.startX, route.startY), PathPoint.ofDoubleDouble(route.midX, route.midY), PathPoint.ofDoubleDouble(route.endX, route.endY)];
			drawing.edges.add(painter.skipIntersectEdge(edge));
		}
		return drawing;
	}

	static FlowchartStyle style(MermaidConfig config, FlowchartMeasure measure) {
		MermaidValue? variables = null;
		MermaidValue? useGradient = null;
		FlowchartStyle t13024_new = FlowchartStyle("mindmap", measure.look, null, null, null, null, null, null, measure.font.size);
		t13024_new.theme = config.theme;
		t13024_new.markers = 7;
		t13024_new.gradient = (((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && ((useGradient = variables!.getItem("useGradient")) != null)) && PreambleParser.isTruthy(useGradient!)) ? (MindmapLayoutStep.theme(config, "gradientStart"), MindmapLayoutStep.theme(config, "gradientStop")) : null;
		return t13024_new;
	}

	static String? theme(MermaidConfig config, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		return ((((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) && (value[0]!.kind == 3)) && SvgValues.isAllowedPaint(chars(value[0]!.string), 0, value[0]!.string.length)) ? value[0]!.string : null;
	}
}
