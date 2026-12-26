// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SankeyModule extends DiagramModule<SankeyDocument, SankeyLayout> {
	static final SankeyModule instance = SankeyModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return SankeyAnimation.scope(document as SankeyDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return AnimationOrder.graph(scope, scope.children, from, null);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "flow";
	}

	@override
	PointPick? point(MermaidDocument document, AnimationScope scope) {
		return PointPick.of(scope.biggest);
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return SankeyAnimation.target(layout as SankeyLayout, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return SankeyAnimation.place(layout as SankeyLayout, element);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return SankeyStyles.rules(config);
	}

	@override
	String get diagramType {
		return "sankey";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("sankey"), 0, 6);
	}

	@override
	SankeyDocument? asDocument(MermaidDocument document) {
		return document is SankeyDocument ? document as SankeyDocument : null;
	}

	@override
	SankeyLayout? asLayout(DiagramLayout layout) {
		return layout is SankeyLayout ? layout as SankeyLayout : null;
	}

	@override
	SankeyDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return SankeyParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(SankeyDocument document, StringBuffer output) {
		SankeyWriter.write(document, output);
	}

	@override
	SankeyLayout layout(SankeyDocument document, DiagramRenderContext context) {
		return SankeyLayoutStep.run(document, context);
	}

	@override
	void render(SankeyDocument document, SankeyLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		SankeyRenderer.render(layout, svg, context.animation, context.states, context.messages);
	}
}
