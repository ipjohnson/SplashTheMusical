// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class StateLayoutStep {

	static StateLayout run(StateDocument document, DiagramRenderContext context, ElkResult Function(ElkGraph)? elk) {
		MermaidConfig config = context.config;
		StateDiagramConfig state = config.state;
		FlowchartDiagramConfig flowchart = config.flowchart;
		(FlowchartMeasure, StateData, List<FlowNode>, List<FlowEdge>) t15472_t = StateLayoutStep.data(document, context);
		FlowchartMeasure? measure = t15472_t.$1;
		StateData? data = t15472_t.$2;
		List<FlowNode>? nodes = t15472_t.$3;
		List<FlowEdge>? edges = t15472_t.$4;
		if (data!.nodes.any((StateDataNode n) => n.shape == null)) {
			throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "No such shape: undefined. Please check your syntax.", 0, 0));
		}
		FlowchartDagre dagre = FlowchartDagre(measure!, "stateDiagram", flowchart.subGraphTitleMargin.top ?? 0.0, flowchart.subGraphTitleMargin.bottom ?? 0.0, context);
		FlowchartDrawing root = GraphDrawing.draw(measure!, dagre, nodes!, edges!, data!.rootDirection, StateLayoutStep.spacing(state.nodeSpacing), StateLayoutStep.spacing(state.rankSpacing), context, elk);
		ShapeBounds bounds = root.bounds();
		if (bounds.isEmpty) {
			bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 0.0);
		}
		FlowchartTitle? title = null;
		if (!((document.title ?? "").isEmpty)) {
			double y = -(state.titleTopMargin ?? 25.0);
			title = FlowchartTitle(document.title!, bounds.minX + (bounds.width / 2.0), y, "statediagramTitleText");
			TextMetrics metrics = context.textMeasurer.measure(chars(document.title!), 0, document.title!.length, FontSpec.ofStringDoubleIntFontStyle(measure!.font.family, 18.0, 400, 0));
			bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(title!.x - (metrics.width / 2.0), y - metrics.ascent, title!.x + (metrics.width / 2.0), y + metrics.descent));
		}
		double width = bounds.width + 16.0;
		double height = bounds.height + 16.0;
		SvgViewBox viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(bounds.minX - 8.0, bounds.minY - 8.0, width, height);
		FlowchartStyle style = FlowchartStyle("stateDiagram", measure!.look, StateLayoutStep.theme(config, "mainBkg"), StateLayoutStep.theme(config, "nodeBorder"), StateLayoutStep.theme(config, "compositeTitleBackground"), StateLayoutStep.theme(config, "nodeBorder"), StateLayoutStep.theme(config, "transitionColor") ?? StateLayoutStep.theme(config, "lineColor"), StateLayoutStep.theme(config, "stateLabelColor") ?? StateLayoutStep.theme(config, "textColor"), measure!.font.size);
		style.theme = config.theme;
		style.markers = 2;
		style.stateCorners = StateStyles.corners(config, measure!.look);
		style.gradient = FlowchartStyles.lookGradient(config);
		style.edgeLabelBackground = EdgeLabelBackground.of(StateLayoutStep.theme(config, "edgeLabelBackground"), StateLayoutStep.theme(config, "labelBackgroundColor") ?? StateLayoutStep.theme(config, "edgeLabelBackground"), measure!.edgeHtmlLabels, 1);
		return StateLayout(width, (!(state.useMaxWidth ?? true)) ? height : null, viewBox, root, title, style, dagre.inputs, StateStyles.classes(data!));
	}

	static ElkGraph elkInput(StateDocument document, DiagramRenderContext context) {
		(FlowchartMeasure, StateData, List<FlowNode>, List<FlowEdge>) t15473_t = StateLayoutStep.data(document, context);
		FlowchartMeasure? measure = t15473_t.$1;
		StateData? data = t15473_t.$2;
		List<FlowNode>? nodes = t15473_t.$3;
		List<FlowEdge>? edges = t15473_t.$4;
		return (FlowchartElk(measure!)).input(nodes!, edges!, data!.rootDirection, context.config, null);
	}

	static (FlowchartMeasure, StateData, List<FlowNode>, List<FlowEdge>) data(StateDocument document, DiagramRenderContext context) {
		MermaidConfig config = context.config;
		StateDiagramConfig state = config.state;
		FlowchartMeasure measure = FlowchartMeasure(config, context.svgId, "stateDiagram", context.textMeasurer, null, (state.wrappingWidth, state.minNodeWidth), context.checkpoint);
		measure.handDrawn = HandDrawn.for_(config, context);
		StateData data = StateData.from(document, measure.look);
		if (measure.handDrawn != null) {
			measure.handDrawn!.skip(2 * data.generatedIds);
		}
		(List<FlowNode>, List<FlowEdge>) t15474_t = StateLayoutStep.get(data, config.flowchart.padding, config.flowchart.curve);
		List<FlowNode>? nodes = t15474_t.$1;
		List<FlowEdge>? edges = t15474_t.$2;
		return (measure, data, nodes!, edges!);
	}

	static (List<FlowNode>, List<FlowEdge>) get(StateData data, double? flowchartPadding, String? curve) {
		List<FlowNode> nodes = <FlowNode>[];
		List<StateDataNode> t15475_l = data.nodes;
		int t15476_n = t15475_l.length;
		for (int t15477_i = 0; t15477_i < t15476_n; t15477_i++) {
			StateDataNode node = t15475_l[t15477_i];
			{
				FlowNode t15478_new = FlowNode();
				t15478_new.id = node.id;
				t15478_new.isGroup = node.isGroup;
				t15478_new.label = node.label[0];
				t15478_new.description = StateLayoutStep.description(node.label).cast<String>();
				t15478_new.labelType = (node.shape == "noteGroup") ? 1 : 2;
				t15478_new.parentId = node.parentId;
				String? t15479_p;
				t15478_new.shape = (((t15479_p = node.shape) == null) || (t15479_p == "rect")) ? "roundedRect" : node.shape!;
				t15478_new.dir = (node.isGroup && (node.shape != "noteGroup")) ? (node.direction ?? "TB") : null;
				t15478_new.padding = node.padding ?? (flowchartPadding ?? 0.0);
				t15478_new.domId = node.domId;
				t15478_new.classes = node.cssClasses;
				t15478_new.cssStyles = node.cssStyles;
				t15478_new.cssCompiledStyles = node.cssCompiledStyles;
				t15478_new.colorIndex = node.colorIndex;
				t15478_new.isSubgraph = node.isGroup;
				nodes.add(t15478_new);
			}
		}
		List<FlowEdge> edges = <FlowEdge>[];
		for (int i = 0; i < data.edges.length; i++) {
			StateDataEdge edge = data.edges[i];
			FlowEdge t15480_new = FlowEdge();
			t15480_new.id = edge.id;
			t15480_new.index = i;
			t15480_new.start = edge.start;
			t15480_new.end = edge.end;
			t15480_new.label = edge.label;
			t15480_new.labelType = 2;
			t15480_new.arrowTypeStart = "none";
			t15480_new.arrowTypeEnd = edge.arrowTypeEnd;
			t15480_new.curve = curve;
			t15480_new.classes = edge.isNoteEdge ? "transition note-edge" : "transition";
			t15480_new.styles = <String>["fill:none"];
			t15480_new.pattern = edge.isNoteEdge ? "dashed" : null;
			edges.add(t15480_new);
		}
		return (nodes, edges);
	}

	static List<String?> description(List<String> label) {
		List<String?> description = List<String?>.filled(math.max(0, label.length - 1), null);
		for (int i = 0; i < description.length; i++) {
			description[i] = label[i + 1];
		}
		return description;
	}

	static double spacing(double? value) {
		return (((value != null) && (value! != 0.0)) && (!value!.isNaN)) ? value! : 50.0;
	}

	static String? theme(MermaidConfig config, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		return ((((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) && (value[0]!.kind == 3)) && SvgValues.isAllowedPaint(chars(value[0]!.string), 0, value[0]!.string.length)) ? value[0]!.string : null;
	}
}
