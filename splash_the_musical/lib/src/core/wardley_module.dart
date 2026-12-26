// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyModule extends DiagramModule<WardleyDocument, WardleyLayout> {
	static final WardleyModule instance = WardleyModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return WardleyAnimation.scope(document as WardleyDocument);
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
	List<String>? flowPath(MermaidDocument document, AnimationScope scope) {
		List<String>? path = null;
		return (((path = AnimationOrder.longestPath(scope)) != null) && (path!.length >= 2)) ? path! : null;
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return WardleyAnimation.target(layout as WardleyLayout, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return WardleyAnimation.place(layout as WardleyLayout, element);
	}

	@override
	String get diagramType {
		return "wardley";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithIgnoreCase(text_a, text_o, text_n, chars("wardley-beta"), 0, 12);
	}

	@override
	WardleyDocument? asDocument(MermaidDocument document) {
		return document is WardleyDocument ? document as WardleyDocument : null;
	}

	@override
	WardleyLayout? asLayout(DiagramLayout layout) {
		return layout is WardleyLayout ? layout as WardleyLayout : null;
	}

	@override
	WardleyDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return WardleyParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(WardleyDocument document, StringBuffer output) {
		WardleyWriter.write(document, output);
	}

	@override
	WardleyLayout layout(WardleyDocument document, DiagramRenderContext context) {
		return WardleyLayoutStep.run(document, context);
	}

	@override
	void render(WardleyDocument document, WardleyLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		WardleyRenderer.render(layout, svg, context.svgId, context);
	}
}
