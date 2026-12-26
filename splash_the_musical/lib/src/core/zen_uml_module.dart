// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlModule extends DiagramModule<ZenUmlDocument, ZenUmlLayout> {
	static final ZenUmlModule instance = ZenUmlModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return ZenUmlAnimation.scope(document as ZenUmlDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return AnimationOrder.messages(scope);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "walk";
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return ZenUmlAnimation.target(layout as ZenUmlLayout, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return ZenUmlAnimation.place(layout as ZenUmlLayout, element);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return ZenUmlStyles.rules();
	}

	@override
	String get diagramType {
		return "zenuml";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("zenuml"), 0, 6);
	}

	@override
	ZenUmlDocument? asDocument(MermaidDocument document) {
		return document is ZenUmlDocument ? document as ZenUmlDocument : null;
	}

	@override
	ZenUmlLayout? asLayout(DiagramLayout layout) {
		return layout is ZenUmlLayout ? layout as ZenUmlLayout : null;
	}

	@override
	ZenUmlDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return ZenUmlParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(ZenUmlDocument document, StringBuffer output) {
		ZenUmlWriter.write(document, output);
	}

	@override
	ZenUmlLayout layout(ZenUmlDocument document, DiagramRenderContext context) {
		return ZenUmlLayoutStep.run(document, context);
	}

	@override
	void render(ZenUmlDocument document, ZenUmlLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		ZenUmlRenderer.render(layout, svg, context.checkpoint, context.animation, context.states, context.messages);
	}
}
