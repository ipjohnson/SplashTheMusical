// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapModule extends DiagramModule<TreemapDocument, TreemapLayout> {
	static final TreemapModule instance = TreemapModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return TreemapAnimation.scope(document as TreemapDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return TreemapAnimation.order(document as TreemapDocument, scope);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "point";
	}

	@override
	PointPick? point(MermaidDocument document, AnimationScope scope) {
		return PointPick.of(scope.biggest);
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return TreemapAnimation.target(layout as TreemapLayout, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return TreemapAnimation.place(layout as TreemapLayout, element);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return TreemapStyles.rules(config);
	}

	@override
	String get diagramType {
		return "treemap";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("treemap"), 0, 7);
	}

	@override
	TreemapDocument? asDocument(MermaidDocument document) {
		return document is TreemapDocument ? document as TreemapDocument : null;
	}

	@override
	TreemapLayout? asLayout(DiagramLayout layout) {
		return layout is TreemapLayout ? layout as TreemapLayout : null;
	}

	@override
	TreemapDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return TreemapParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(TreemapDocument document, StringBuffer output) {
		TreemapWriter.write(document, output);
	}

	@override
	TreemapLayout layout(TreemapDocument document, DiagramRenderContext context) {
		TreemapLayout layout = TreemapLayoutStep.run(document, context);
		layout.document = document;
		return layout;
	}

	@override
	void render(TreemapDocument document, TreemapLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		TreemapRenderer.render(layout, svg, context.svgId, context.animation, context.states);
	}
}
