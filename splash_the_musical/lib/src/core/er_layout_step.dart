// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ErLayoutStep {

	static ErLayout run(ErDocument document, DiagramRenderContext context, ElkResult Function(ElkGraph)? elk) {
		MermaidConfig config = context.config;
		FlowchartDiagramConfig flowchart = config.flowchart;
		(FlowchartMeasure, ErDb, List<FlowNode>, List<FlowEdge>) t8882_t = ErLayoutStep.data(document, context);
		FlowchartMeasure? measure = t8882_t.$1;
		ErDb? db = t8882_t.$2;
		List<FlowNode>? nodes = t8882_t.$3;
		List<FlowEdge>? edges = t8882_t.$4;
		FlowchartDagre dagre = FlowchartDagre(measure!, "er", flowchart.subGraphTitleMargin.top ?? 0.0, flowchart.subGraphTitleMargin.bottom ?? 0.0, context);
		return ErLayoutStep.finish(document, context, measure!, db!, dagre, nodes!, edges!, elk);
	}

	static ElkGraph elkInput(ErDocument document, DiagramRenderContext context) {
		(FlowchartMeasure, ErDb, List<FlowNode>, List<FlowEdge>) t8883_t = ErLayoutStep.data(document, context);
		FlowchartMeasure? measure = t8883_t.$1;
		ErDb? db = t8883_t.$2;
		List<FlowNode>? nodes = t8883_t.$3;
		List<FlowEdge>? edges = t8883_t.$4;
		return (FlowchartElk(measure!)).input(nodes!, edges!, db!.direction, context.config, null);
	}

	static (FlowchartMeasure, ErDb, List<FlowNode>, List<FlowEdge>) data(ErDocument document, DiagramRenderContext context) {
		MermaidConfig config = context.config;
		ErDiagramConfig er = config.er;
		FlowchartMeasure measure = FlowchartMeasure(config, context.svgId, "er", context.textMeasurer, null, null, context.checkpoint);
		measure.handDrawn = HandDrawn.for_(config, context);
		measure.erBox = ErBoxSettings(er.diagramPadding ?? 10.0, er.entityPadding ?? 6.0, er.minEntityWidth ?? 0.0, ErLayoutStep.theme(config, "rowOdd"), ErLayoutStep.theme(config, "rowEven"), ErLayoutStep.theme(config, "nodeBorder"), !(config.htmlLabels ?? false), FontSpec.ofStringDoubleIntFontStyle(StringTrim.trimEndStringChar(config.fontFamily ?? "Arial", 59), config.fontSize ?? 12.0, 400, 0));
		measure.edgeLabelFontSize = 14.0;
		ErDb db = ErDb.from(document);
		(List<FlowNode>, List<FlowEdge>) t8884_t = ErData.get(db);
		List<FlowNode>? nodes = t8884_t.$1;
		List<FlowEdge>? edges = t8884_t.$2;
		return (measure, db, nodes!, edges!);
	}

	static ErLayout finish(ErDocument document, DiagramRenderContext context, FlowchartMeasure measure, ErDb db, FlowchartDagre dagre, List<FlowNode> nodes, List<FlowEdge> edges, ElkResult Function(ElkGraph)? elk) {
		MermaidConfig config = context.config;
		ErDiagramConfig er = config.er;
		FlowchartDrawing root = GraphDrawing.draw(measure, dagre, nodes, edges, db.direction, ErLayoutStep.spacing(er.nodeSpacing, 140.0), ErLayoutStep.spacing(er.rankSpacing, 80.0), context, elk);
		ShapeBounds bounds = root.bounds();
		if (bounds.isEmpty) {
			bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 0.0);
		}
		FlowchartTitle? title = null;
		if (!((document.title ?? "").isEmpty)) {
			double y = -(er.titleTopMargin ?? 25.0);
			title = FlowchartTitle(document.title!, bounds.minX + (bounds.width / 2.0), y, "erDiagramTitleText");
			TextMetrics metrics = context.textMeasurer.measure(chars(document.title!), 0, document.title!.length, FontSpec.ofStringDoubleIntFontStyle(measure.font.family, measure.font.size, 400, 0));
			bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(title!.x - (metrics.width / 2.0), y - (metrics.ascent + 0.5).floorToDouble(), title!.x + (metrics.width / 2.0), y + (metrics.descent + 0.5).floorToDouble()));
		}
		double width = bounds.width + 16.0;
		double height = bounds.height + 16.0;
		SvgViewBox viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(bounds.minX - 8.0, bounds.minY - 8.0, width, height);
		FlowchartStyle style = FlowchartStyle("er", measure.look, ErLayoutStep.theme(config, "mainBkg"), ErLayoutStep.theme(config, "nodeBorder"), ErLayoutStep.theme(config, "clusterBkg") ?? ErLayoutStep.theme(config, "mainBkg"), ErLayoutStep.theme(config, "clusterBorder") ?? ErLayoutStep.theme(config, "nodeBorder"), ErLayoutStep.theme(config, "lineColor"), ErLayoutStep.theme(config, "nodeTextColor") ?? ErLayoutStep.theme(config, "textColor"), measure.font.size);
		style.theme = config.theme;
		style.markers = 3;
		style.gradient = FlowchartStyles.lookGradient(config);
		style.markerStrokeWidth = FlowchartStyles.strokeWidth(config);
		style.edgeLabelBackground = EdgeLabelBackground.of(ErStyles.htmlLabelBackground(config), ErLayoutStep.theme(config, ErStyles.edgeLabelBackgroundName(config)), measure.edgeHtmlLabels, 1);
		return ErLayout(width, (!(er.useMaxWidth ?? true)) ? height : null, viewBox, root, title, style, dagre.inputs, <StyleClass>[]);
	}

	static double spacing(double? value, double fallback) {
		return (((value != null) && (value! != 0.0)) && (!value!.isNaN)) ? value! : fallback;
	}

	static String? theme(MermaidConfig config, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		return ((((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) && (value[0]!.kind == 3)) && SvgValues.isAllowedPaint(chars(value[0]!.string), 0, value[0]!.string.length)) ? value[0]!.string : null;
	}
}
