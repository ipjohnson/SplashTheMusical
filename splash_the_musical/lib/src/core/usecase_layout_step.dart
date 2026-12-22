// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class UsecaseLayoutStep {
	static const String DiagramType = "usecase";
	static const double EdgeLabelFontSize = 10.0;

	static ElkGraph elkInput(UsecaseDocument document, DiagramRenderContext context) {
		(FlowchartMeasure, UsecaseDb, List<FlowNode>, List<FlowEdge>) t16609_t = UsecaseLayoutStep.data(document, context);
		FlowchartMeasure? measure = t16609_t.$1;
		UsecaseDb? db = t16609_t.$2;
		List<FlowNode>? nodes = t16609_t.$3;
		List<FlowEdge>? edges = t16609_t.$4;
		return (FlowchartElk(measure!)).input(nodes!, edges!, db!.direction, context.config, null);
	}

	static (FlowchartMeasure, UsecaseDb, List<FlowNode>, List<FlowEdge>) data(UsecaseDocument document, DiagramRenderContext context) {
		MermaidConfig config = context.config;
		UsecaseDiagramConfig usecase = config.usecase;
		FlowchartMeasure measure = FlowchartMeasure(config, context.svgId, "usecase", context.textMeasurer, null, (usecase.wrappingWidth, usecase.minNodeWidth), context.checkpoint);
		measure.edgeLabelFontSize = 10.0;
		measure.edgeLabelPaddingX = 2.0;
		measure.handDrawn = HandDrawn.for_(config, context);
		UsecaseDb db = UsecaseModelBuilder.build(document) ?? (throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "The use case diagram's model is invalid.", 0, 0)));
		FlowchartFont actorFont = UsecaseLayoutStep.font(measure, usecase.actorFontFamily, usecase.actorFontSize ?? 14.0, usecase.actorFontWeight);
		FlowchartFont usecaseFont = UsecaseLayoutStep.font(measure, usecase.usecaseFontFamily, usecase.usecaseFontSize ?? 12.0, usecase.usecaseFontWeight);
		(List<FlowNode>, List<FlowEdge>) t16610_t = UsecaseData.get(db, actorFont, usecaseFont, config.flowchart.wrappingWidth);
		List<FlowNode>? nodes = t16610_t.$1;
		List<FlowEdge>? edges = t16610_t.$2;
		return (measure, db, nodes!, edges!);
	}

	static FlowchartFont font(FlowchartMeasure measure, String? family, double size, String? weight) {
		Int32List number = Int32List(1);
		FlowchartFont t16611_new = FlowchartFont(measure.font.measurer, CharIsWhiteSpace.isNullOrWhiteSpace(family) ? measure.font.family : StringTrim.trimEndStringChar(family!, 59), size);
		t16611_new.checkpoint = measure.font.checkpoint;
		t16611_new.bold = ((weight == "bold") || (weight == "bolder")) || (IntParse.tryParseStringIntOutInt(weight, 0, number) && (number[0] >= 600));
		return t16611_new;
	}

	static UsecaseLayout run(UsecaseDocument document, DiagramRenderContext context, ElkResult Function(ElkGraph)? elk) {
		MermaidConfig config = context.config;
		UsecaseDiagramConfig usecase = config.usecase;
		FlowchartDiagramConfig flowchart = config.flowchart;
		(FlowchartMeasure, UsecaseDb, List<FlowNode>, List<FlowEdge>) t16612_t = UsecaseLayoutStep.data(document, context);
		FlowchartMeasure? measure = t16612_t.$1;
		UsecaseDb? db = t16612_t.$2;
		List<FlowNode>? nodes = t16612_t.$3;
		List<FlowEdge>? edges = t16612_t.$4;
		FlowchartDagre painter = FlowchartDagre(measure!, "usecase", flowchart.subGraphTitleMargin.top ?? 0.0, flowchart.subGraphTitleMargin.bottom ?? 0.0, context);
		FlowchartDrawing root = (nodes!.length == 0) ? (FlowchartDrawing()) : GraphDrawing.draw(measure!, painter, nodes!, edges!, db!.direction, usecase.nodeSpacing ?? 50.0, usecase.rankSpacing ?? 50.0, context, elk);
		ShapeBounds bounds = root.bounds();
		if (bounds.isEmpty) {
			bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 0.0);
		}
		FlowchartTitle? title = null;
		if (!((document.title ?? "").isEmpty)) {
			double y = 0.0;
			title = FlowchartTitle(document.title!, bounds.minX + (bounds.width / 2.0), 0.0, "usecaseDiagramTitleText");
			TextMetrics metrics = context.textMeasurer.measure(chars(document.title!), 0, document.title!.length, FontSpec.ofStringDoubleIntFontStyle(measure!.font.family, measure!.font.size, 400, 0));
			bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(title!.x - (metrics.width / 2.0), 0.0 - (metrics.ascent + 0.5).floorToDouble(), title!.x + (metrics.width / 2.0), 0.0 + (metrics.descent + 0.5).floorToDouble()));
		}
		double padding = usecase.diagramPadding ?? 20.0;
		double width = bounds.width + (padding * 2.0);
		double height = bounds.height + (padding * 2.0);
		SvgViewBox viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(bounds.minX - padding, bounds.minY - padding, width, height);
		FlowchartStyle style = FlowchartStyle("usecase", measure!.look, UsecaseLayoutStep.theme(config, "mainBkg"), UsecaseLayoutStep.theme(config, "nodeBorder"), UsecaseLayoutStep.theme(config, "usecaseBoundaryBkg") ?? UsecaseLayoutStep.theme(config, "clusterBkg"), UsecaseLayoutStep.theme(config, "usecaseBoundaryBorder") ?? UsecaseLayoutStep.theme(config, "clusterBorder"), UsecaseLayoutStep.theme(config, "lineColor"), UsecaseLayoutStep.theme(config, "primaryTextColor") ?? UsecaseLayoutStep.theme(config, "textColor"), measure!.font.size);
		style.theme = config.theme;
		style.markers = 6;
		style.gradient = FlowchartStyles.lookGradient(config);
		style.edgeLabelFontSize = 10.0;
		style.edgeLabelBackground = EdgeLabelBackground.of(UsecaseLayoutStep.theme(config, "edgeLabelBackground"), UsecaseLayoutStep.theme(config, "edgeLabelBackground"), measure!.edgeHtmlLabels, 1);
		bool? t16613_p;
		return UsecaseLayout(width, (((t16613_p = usecase.useMaxWidth) != null) && (t16613_p! == false)) ? height : null, viewBox, root, title, style, <StyleClass>[]);
	}

	static String? theme(MermaidConfig config, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		return ((((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) && (value[0]!.kind == 3)) && SvgValues.isAllowedPaint(chars(value[0]!.string), 0, value[0]!.string.length)) ? value[0]!.string : null;
	}
}
