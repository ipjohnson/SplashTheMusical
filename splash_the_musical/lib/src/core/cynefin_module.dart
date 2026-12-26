// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CynefinModule extends DiagramModule<CynefinDocument, CynefinLayout> {
	static final CynefinModule instance = CynefinModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return CynefinAnimation.scope(document as CynefinDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return CynefinAnimation.order(document as CynefinDocument, scope);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "build";
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return CynefinAnimation.target(layout as CynefinLayout, context.config, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return CynefinAnimation.place(layout as CynefinLayout, element);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return CynefinStyles.rules(config);
	}

	@override
	String get diagramType {
		return "cynefin";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("cynefin-beta"), 0, 12) && (((text_n == "cynefin-beta".length) || (text_a[text_o + "cynefin-beta".length] == 58)) || PreambleParser.isSpace(text_a[text_o + "cynefin-beta".length]));
	}

	@override
	CynefinDocument? asDocument(MermaidDocument document) {
		return document is CynefinDocument ? document as CynefinDocument : null;
	}

	@override
	CynefinLayout? asLayout(DiagramLayout layout) {
		return layout is CynefinLayout ? layout as CynefinLayout : null;
	}

	@override
	CynefinDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return CynefinParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(CynefinDocument document, StringBuffer output) {
		CynefinWriter.write(document, output);
	}

	@override
	CynefinLayout layout(CynefinDocument document, DiagramRenderContext context) {
		return CynefinLayoutStep.run(document, context);
	}

	@override
	void render(CynefinDocument document, CynefinLayout layout, SvgWriter svg, DiagramRenderContext context) {
		CynefinRenderer.render(layout, svg, context);
	}
}
