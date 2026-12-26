// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RequirementModule extends DiagramModule<RequirementDocument, RequirementLayout> {
	static final RequirementModule instance = RequirementModule();

	@override
	MermaidDocument strip(MermaidDocument document, StrictStyler styler) {
		return RequirementStrict.strip(document as RequirementDocument, styler);
	}

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return AnimationScope.ofRequirementDb(RequirementDb.from(document as RequirementDocument));
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return AnimationOrder.graph(scope, <String, List<String>>{}, from, null);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "build";
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		RequirementLayout drawn = layout as RequirementLayout;
		return FlowchartRenderer.targetOf(drawn.root, drawn.style, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return FlowchartRenderer.placeOf((layout as RequirementLayout).root, element, 0.0, 0.0);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return RequirementStyles.rules(config, config.htmlLabels ?? (config.flowchart.htmlLabels ?? true));
	}

	@override
	String get diagramType {
		return "requirement";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("requirement"), 0, 11);
	}

	@override
	RequirementDocument? asDocument(MermaidDocument document) {
		return document is RequirementDocument ? document as RequirementDocument : null;
	}

	@override
	RequirementLayout? asLayout(DiagramLayout layout) {
		return layout is RequirementLayout ? layout as RequirementLayout : null;
	}

	@override
	RequirementDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return RequirementParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(RequirementDocument document, StringBuffer output) {
		RequirementWriter.write(document, output);
	}

	@override
	RequirementLayout layout(RequirementDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return RequirementLayoutStep.run(document, context, null);
	}

	@override
	void render(RequirementDocument document, RequirementLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		FlowchartRenderer.renderFlowchartDrawingFlowchartTitleFlowchartStyleSvgWriterStringCheckpointFlowchartPicturesMermaidStylesAnimationStylesheetStateDrawingMessageDrawing(layout.root, layout.title, EdgeLabelBackground.inLook(layout.style, context, layout.root), svg, context.svgId, context.checkpoint, null, context.styles, context.animation, context.states, context.messages);
	}
}
