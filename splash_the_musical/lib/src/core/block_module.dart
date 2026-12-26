// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class BlockModule extends DiagramModule<BlockDocument, BlockLayout> {
	static final BlockModule instance = BlockModule();

	@override
	MermaidDocument strip(MermaidDocument document, StrictStyler styler) {
		return BlockStrict.strip(document as BlockDocument, styler);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return BlockStyles.rules(config);
	}

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return BlockAnimation.scope(document as BlockDocument);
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
	String get diagramType {
		return "block";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("block"), 0, 5);
	}

	@override
	BlockDocument? asDocument(MermaidDocument document) {
		return document is BlockDocument ? document as BlockDocument : null;
	}

	@override
	BlockLayout? asLayout(DiagramLayout layout) {
		return layout is BlockLayout ? layout as BlockLayout : null;
	}

	@override
	BlockDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return BlockParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(BlockDocument document, StringBuffer output) {
		BlockWriter.write(document, output);
	}

	@override
	BlockLayout layout(BlockDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return BlockLayoutStep.run(document, context);
	}

	@override
	void render(BlockDocument document, BlockLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		FlowchartRenderer.renderBlock(layout.root, EdgeLabelBackground.inLook(layout.style, context, layout.root), svg, context.svgId, context.checkpoint, context.styles, layout.edgeIdPrefix, context.animation, context.states, context.messages);
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		BlockLayout block = layout as BlockLayout;
		return FlowchartRenderer.targetOf(block.root, block.style, BlockAnimation.drawn(block, element, false));
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		BlockLayout block = layout as BlockLayout;
		return FlowchartRenderer.placeOf(block.root, BlockAnimation.drawn(block, element, true), 0.0, 0.0);
	}
}
