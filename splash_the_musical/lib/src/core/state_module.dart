// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateModule extends DiagramModule<StateDocument, StateLayout> {
	static final StateModule instance = StateModule();

	@override
	MermaidDocument strip(MermaidDocument document, StrictStyler styler) {
		return StateStrict.strip(document as StateDocument, styler);
	}

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return AnimationScope.ofStateDocument(document as StateDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return AnimationOrder.graph(scope, scope.children, from, scope.entries);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "walk";
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return StateStyles.rules(config);
	}

	@override
	String get diagramType {
		return "stateDiagram";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("stateDiagram"), 0, 12);
	}

	@override
	StateDocument? asDocument(MermaidDocument document) {
		return document is StateDocument ? document as StateDocument : null;
	}

	@override
	StateLayout? asLayout(DiagramLayout layout) {
		return layout is StateLayout ? layout as StateLayout : null;
	}

	@override
	StateDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return StateParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(StateDocument document, StringBuffer output) {
		StateWriter.write(document, output);
	}

	@override
	StateLayout layout(StateDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return StateLayoutStep.run(document, context, null);
	}

	@override
	void render(StateDocument document, StateLayout layout, SvgWriter svg, DiagramRenderContext context) {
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

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return FlowchartRenderer.targetOf((layout as StateLayout).root, (layout as StateLayout).style, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return FlowchartRenderer.placeOf((layout as StateLayout).root, element, 0.0, 0.0);
	}
}
