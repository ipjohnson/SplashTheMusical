// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MindmapModule extends DiagramModule<MindmapDocument, MindmapLayout> {
	static final MindmapModule instance = MindmapModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return MindmapAnimation.scope(document as MindmapDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return AnimationOrder.tree(scope, from);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "build";
	}

	@override
	PointPick? point(MermaidDocument document, AnimationScope scope) {
		return AnimationOrder.treePoint(scope);
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		MindmapLayout drawn = layout as MindmapLayout;
		FlowchartDrawing? root = null;
		return ((root = drawn.root) != null) ? FlowchartRenderer.targetOf(root!, drawn.style, element) : (AnimationTarget());
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		FlowchartDrawing? root = null;
		return ((root = (layout as MindmapLayout).root) != null) ? FlowchartRenderer.placeOf(root!, element, 0.0, 0.0) : null;
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return MindmapStyles.rules(config);
	}

	@override
	String get diagramType {
		return "mindmap";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("mindmap"), 0, 7);
	}

	@override
	MindmapDocument? asDocument(MermaidDocument document) {
		return document is MindmapDocument ? document as MindmapDocument : null;
	}

	@override
	MindmapLayout? asLayout(DiagramLayout layout) {
		return layout is MindmapLayout ? layout as MindmapLayout : null;
	}

	@override
	MindmapDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return MindmapParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(MindmapDocument document, StringBuffer output) {
		MindmapWriter.write(document, output);
	}

	@override
	MindmapLayout layout(MindmapDocument document, DiagramRenderContext context) {
		return MindmapLayoutStep.run(document, context);
	}

	@override
	void render(MindmapDocument document, MindmapLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		FlowchartDrawing? root = null;
		if ((root = layout.root) != null) {
			FlowchartRenderer.renderFlowchartDrawingFlowchartTitleFlowchartStyleSvgWriterStringCheckpointFlowchartPicturesMermaidStylesAnimationStylesheetStateDrawingMessageDrawing(root!, null, layout.style, svg, context.svgId, context.checkpoint, null, context.styles, context.animation, context.states, context.messages);
		}
	}
}
