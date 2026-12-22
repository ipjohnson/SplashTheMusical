// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AgentflowLayoutStep {
	static const String DiagramType = "agentflow";

	static ElkGraph elkInput(AgentflowDocument document, DiagramRenderContext context) {
		(FlowchartMeasure, List<FlowNode>, List<FlowEdge>) t6106_t = AgentflowLayoutStep.data(document, context);
		FlowchartMeasure? measure = t6106_t.$1;
		List<FlowNode>? nodes = t6106_t.$2;
		List<FlowEdge>? edges = t6106_t.$3;
		return (FlowchartElk(measure!)).input(nodes!, edges!, document.direction, context.config, null);
	}

	static (FlowchartMeasure, List<FlowNode>, List<FlowEdge>) data(AgentflowDocument document, DiagramRenderContext context) {
		MermaidConfig config = context.config;
		AgentflowDiagramConfig agentflow = config.agentflow;
		FlowchartMeasure measure = FlowchartMeasure(config, context.svgId, "agentflow", context.textMeasurer, null, (agentflow.wrappingWidth, agentflow.minNodeWidth), context.checkpoint);
		measure.handDrawn = HandDrawn.for_(config, context);
		(List<FlowNode>, List<FlowEdge>) t6107_t = AgentflowData.get(document, config);
		List<FlowNode>? nodes = t6107_t.$1;
		List<FlowEdge>? edges = t6107_t.$2;
		return (measure, nodes!, edges!);
	}

	static AgentflowLayout run(AgentflowDocument document, DiagramRenderContext context, ElkResult Function(ElkGraph)? elk) {
		MermaidConfig config = context.config;
		AgentflowDiagramConfig agentflow = config.agentflow;
		FlowchartDiagramConfig flowchart = config.flowchart;
		(FlowchartMeasure, List<FlowNode>, List<FlowEdge>) t6108_t = AgentflowLayoutStep.data(document, context);
		FlowchartMeasure? measure = t6108_t.$1;
		List<FlowNode>? nodes = t6108_t.$2;
		List<FlowEdge>? edges = t6108_t.$3;
		FlowchartDagre painter = FlowchartDagre(measure!, "agentflow", flowchart.subGraphTitleMargin.top ?? 0.0, flowchart.subGraphTitleMargin.bottom ?? 0.0, context);
		FlowchartDrawing root = GraphDrawing.draw(measure!, painter, nodes!, edges!, document.direction, AgentflowLayoutStep.spacing(agentflow.nodeSpacing), AgentflowLayoutStep.spacing(agentflow.rankSpacing), context, elk);
		ShapeBounds bounds = root.bounds();
		if (bounds.isEmpty) {
			bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 0.0);
		}
		FlowchartTitle? title = null;
		ShapeBounds titleBox = ShapeBounds.none;
		if (!((document.title ?? "").isEmpty)) {
			double y = -(agentflow.titleTopMargin ?? 0.0);
			title = FlowchartTitle(document.title!, bounds.minX + (bounds.width / 2.0), y, "agentflowTitleText");
			TextMetrics metrics = context.textMeasurer.measure(chars(document.title!), 0, document.title!.length, FontSpec.ofStringDoubleIntFontStyle(measure!.font.family, 18.0, 400, 0));
			titleBox = ShapeBounds.ofDoubleDoubleDoubleDouble(title!.x - (metrics.width / 2.0), y - metrics.ascent, title!.x + (metrics.width / 2.0), y + metrics.descent);
			bounds = bounds.union(titleBox);
		}
		double padding = agentflow.diagramPadding ?? 8.0;
		double width = bounds.width + (padding * 2.0);
		double height = bounds.height + (padding * 2.0);
		SvgViewBox viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(bounds.minX - padding, bounds.minY - padding, width, height);
		FlowchartStyle style = context.styles.layoutValue<(MermaidConfig, FlowchartMeasure), FlowchartStyle>((config, measure!), ((MermaidConfig, FlowchartMeasure) s) => AgentflowLayoutStep.style(s.$1, s.$2), (Object value) => value is FlowchartStyle ? value as FlowchartStyle : null);
		return AgentflowLayout(width, (!(agentflow.useMaxWidth ?? true)) ? height : null, viewBox, root, title, titleBox, style, AgentflowStyles.classes(document));
	}

	static double spacing(double? value) {
		return (((value != null) && (value! != 0.0)) && (!value!.isNaN)) ? value! : 50.0;
	}

	static FlowchartStyle style(MermaidConfig config, FlowchartMeasure measure) {
		FlowchartStyle t6109_new = FlowchartStyle("agentflow", measure.look, AgentflowLayoutStep.theme(config, "mainBkg"), AgentflowLayoutStep.theme(config, "nodeBorder"), AgentflowLayoutStep.theme(config, "clusterBkg"), AgentflowLayoutStep.theme(config, "clusterBorder"), AgentflowLayoutStep.theme(config, "lineColor"), AgentflowLayoutStep.theme(config, "nodeTextColor") ?? AgentflowLayoutStep.theme(config, "textColor"), measure.font.size);
		t6109_new.theme = config.theme;
		t6109_new.markers = 5;
		t6109_new.edgeLabelBackground = EdgeLabelBackground.of(AgentflowLayoutStep.theme(config, "edgeLabelBackground"), AgentflowLayoutStep.theme(config, "edgeLabelBackground"), measure.edgeHtmlLabels, 1);
		t6109_new.pictureLabelBackground = PictureLabelBackground.of(AgentflowLayoutStep.theme(config, "edgeLabelBackground"));
		return t6109_new;
	}

	static String? theme(MermaidConfig config, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		return ((((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) && (value[0]!.kind == 3)) && SvgValues.isAllowedPaint(chars(value[0]!.string), 0, value[0]!.string.length)) ? value[0]!.string : null;
	}
}
