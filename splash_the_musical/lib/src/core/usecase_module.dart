// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseModule extends DiagramModule<UsecaseDocument, UsecaseLayout> {
	static final UsecaseModule instance = UsecaseModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return UsecaseAnimation.scope(document as UsecaseDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return AnimationOrder.graph(scope, scope.children, from, null);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "walk";
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return UsecaseAnimation.target(layout as UsecaseLayout, context.config, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return FlowchartRenderer.placeOf((layout as UsecaseLayout).root, element, 0.0, 0.0);
	}

	@override
	String get diagramType {
		return "usecase";
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return UsecaseStyles.rules(config);
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("usecase-beta"), 0, 12) && ((text_n == "usecase-beta".length) || CharIsWhiteSpace.isWhiteSpace(text_a[text_o + "usecase-beta".length]));
	}

	@override
	UsecaseDocument? asDocument(MermaidDocument document) {
		return document is UsecaseDocument ? document as UsecaseDocument : null;
	}

	@override
	UsecaseLayout? asLayout(DiagramLayout layout) {
		return layout is UsecaseLayout ? layout as UsecaseLayout : null;
	}

	@override
	UsecaseDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return UsecaseParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(UsecaseDocument document, StringBuffer output) {
		UsecaseWriter.write(document, output);
	}

	@override
	UsecaseLayout layout(UsecaseDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return UsecaseLayoutStep.run(document, context, null);
	}

	@override
	void render(UsecaseDocument document, UsecaseLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		FlowchartRenderer.renderFlowchartDrawingFlowchartTitleFlowchartStyleSvgWriterStringCheckpointFlowchartPicturesMermaidStylesAnimationStylesheetStateDrawingMessageDrawing(layout.root, layout.title, EdgeLabelBackground.inLook(layout.style, context, layout.root), svg, context.svgId, context.checkpoint, FlowchartPictures(context), context.styles, context.animation, context.states, context.messages);
	}
}
