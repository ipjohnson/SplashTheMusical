// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class RequirementLayoutStep {
	static const String DiagramType = "requirement";

	static ElkGraph elkInput(RequirementDocument document, DiagramRenderContext context) {
		(FlowchartMeasure, RequirementDb, List<FlowNode>, List<FlowEdge>) t14235_t = RequirementLayoutStep.data(document, context);
		FlowchartMeasure? measure = t14235_t.$1;
		RequirementDb? db = t14235_t.$2;
		List<FlowNode>? nodes = t14235_t.$3;
		List<FlowEdge>? edges = t14235_t.$4;
		return (FlowchartElk(measure!)).input(nodes!, edges!, db!.direction, context.config, null);
	}

	static (FlowchartMeasure, RequirementDb, List<FlowNode>, List<FlowEdge>) data(RequirementDocument document, DiagramRenderContext context) {
		MermaidConfig config = context.config;
		FlowchartMeasure measure = FlowchartMeasure(config, context.svgId, "requirement", context.textMeasurer, null, null, context.checkpoint);
		measure.handDrawn = HandDrawn.for_(config, context);
		RequirementDb db = RequirementDb.from(document);
		FontSpec configFont = FontSpec.ofStringDoubleIntFontStyle(StringTrim.trimEndStringChar(config.fontFamily ?? "Arial", 59), config.fontSize ?? 12.0, 400, 0);
		(List<FlowNode>, List<FlowEdge>) t14236_t = RequirementData.get(db, config.flowchart.curve, configFont);
		List<FlowNode>? nodes = t14236_t.$1;
		List<FlowEdge>? edges = t14236_t.$2;
		return (measure, db, nodes!, edges!);
	}

	static RequirementLayout run(RequirementDocument document, DiagramRenderContext context, ElkResult Function(ElkGraph)? elk) {
		MermaidConfig config = context.config;
		StateDiagramConfig state = config.state;
		FlowchartDiagramConfig flowchart = config.flowchart;
		(FlowchartMeasure, RequirementDb, List<FlowNode>, List<FlowEdge>) t14237_t = RequirementLayoutStep.data(document, context);
		FlowchartMeasure? measure = t14237_t.$1;
		RequirementDb? db = t14237_t.$2;
		List<FlowNode>? nodes = t14237_t.$3;
		List<FlowEdge>? edges = t14237_t.$4;
		FlowchartDagre dagre = FlowchartDagre(measure!, "requirement", flowchart.subGraphTitleMargin.top ?? 0.0, flowchart.subGraphTitleMargin.bottom ?? 0.0, context);
		FlowchartDrawing root = GraphDrawing.draw(measure!, dagre, nodes!, edges!, db!.direction, state.nodeSpacing ?? 50.0, state.rankSpacing ?? 50.0, context, elk);
		ShapeBounds bounds = root.bounds();
		if (bounds.isEmpty) {
			bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 0.0);
		}
		FlowchartTitle? title = null;
		if (!((document.title ?? "").isEmpty)) {
			double y = -(state.titleTopMargin ?? 25.0);
			title = FlowchartTitle(document.title!, bounds.minX + (bounds.width / 2.0), y, "requirementDiagramTitleText");
			TextMetrics metrics = context.textMeasurer.measure(chars(document.title!), 0, document.title!.length, FontSpec.ofStringDoubleIntFontStyle(measure!.font.family, measure!.font.size, 400, 0));
			bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(title!.x - (metrics.width / 2.0), y - (metrics.ascent + 0.5).floorToDouble(), title!.x + (metrics.width / 2.0), y + (metrics.descent + 0.5).floorToDouble()));
		}
		double width = bounds.width + 16.0;
		double height = bounds.height + 16.0;
		SvgViewBox viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(bounds.minX - 8.0, bounds.minY - 8.0, width, height);
		FlowchartStyle style = FlowchartStyle("requirement", measure!.look, RequirementLayoutStep.theme(config, "mainBkg"), RequirementLayoutStep.theme(config, "nodeBorder"), RequirementLayoutStep.theme(config, "clusterBkg") ?? RequirementLayoutStep.theme(config, "mainBkg"), RequirementLayoutStep.theme(config, "clusterBorder") ?? RequirementLayoutStep.theme(config, "nodeBorder"), RequirementLayoutStep.theme(config, "lineColor"), RequirementLayoutStep.theme(config, "nodeTextColor") ?? RequirementLayoutStep.theme(config, "textColor"), measure!.font.size);
		style.theme = config.theme;
		style.markers = 4;
		style.gradient = FlowchartStyles.lookGradient(config);
		style.markerStrokeWidth = FlowchartStyles.strokeWidth(config);
		style.edgeLabelBackground = EdgeLabelBackground.of(RequirementLayoutStep.theme(config, "requirementEdgeLabelBackground") ?? RequirementLayoutStep.theme(config, "edgeLabelBackground"), RequirementLayoutStep.theme(config, "edgeLabelBackground"), measure!.edgeHtmlLabels, 1);
		return RequirementLayout(width, (!(state.useMaxWidth ?? true)) ? height : null, viewBox, root, title, style, dagre.inputs, <StyleClass>[]);
	}

	static String? theme(MermaidConfig config, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		return ((((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) && (value[0]!.kind == 3)) && SvgValues.isAllowedPaint(chars(value[0]!.string), 0, value[0]!.string.length)) ? value[0]!.string : null;
	}
}
