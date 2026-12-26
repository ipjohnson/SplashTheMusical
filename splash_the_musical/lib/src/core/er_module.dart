// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ErModule extends DiagramModule<ErDocument, ErLayout> {
	static final ErModule instance = ErModule();

	@override
	MermaidDocument strip(MermaidDocument document, StrictStyler styler) {
		return ErStrict.strip(document as ErDocument, styler);
	}

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return AnimationScope.ofErDb(ErDb.from(document as ErDocument));
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		Map<String, List<String>> children = <String, List<String>>{};
		List<ErDbSubgraph> t8793_l = ErDb.from(document as ErDocument).subgraphs;
		int t8794_n = t8793_l.length;
		for (int t8795_i = 0; t8795_i < t8794_n; t8795_i++) {
			ErDbSubgraph subgraph = t8793_l[t8795_i];
			{
				dictionaryTryAdd(children, subgraph.id, subgraph.nodes);
			}
		}
		return AnimationOrder.graph(scope, children, from, null);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "build";
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		ErLayout drawn = layout as ErLayout;
		return FlowchartRenderer.targetOf(drawn.root, drawn.style, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return FlowchartRenderer.placeOf((layout as ErLayout).root, element, 0.0, 0.0);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return ErStyles.rules(config);
	}

	@override
	String get diagramType {
		return "er";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("erDiagram"), 0, 9);
	}

	@override
	ErDocument? asDocument(MermaidDocument document) {
		return document is ErDocument ? document as ErDocument : null;
	}

	@override
	ErLayout? asLayout(DiagramLayout layout) {
		return layout is ErLayout ? layout as ErLayout : null;
	}

	@override
	ErDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return ErParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(ErDocument document, StringBuffer output) {
		ErWriter.write(document, output);
	}

	@override
	ErLayout layout(ErDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return ErLayoutStep.run(document, context, null);
	}

	@override
	void render(ErDocument document, ErLayout layout, SvgWriter svg, DiagramRenderContext context) {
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
