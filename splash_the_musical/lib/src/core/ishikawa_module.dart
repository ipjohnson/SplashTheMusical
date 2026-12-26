// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaModule extends DiagramModule<IshikawaDocument, IshikawaLayout> {
	static final IshikawaModule instance = IshikawaModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return IshikawaAnimation.scope(document as IshikawaDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return IshikawaAnimation.order(scope, from);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "build";
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return AnimationTarget();
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return IshikawaAnimation.place(layout as IshikawaLayout, element);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return IshikawaStyles.rules(config);
	}

	@override
	String get diagramType {
		return "ishikawa";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return IshikawaLexer.keywordLength(text_a, text_o, text_n) > 0;
	}

	@override
	IshikawaDocument? asDocument(MermaidDocument document) {
		return document is IshikawaDocument ? document as IshikawaDocument : null;
	}

	@override
	IshikawaLayout? asLayout(DiagramLayout layout) {
		return layout is IshikawaLayout ? layout as IshikawaLayout : null;
	}

	@override
	IshikawaDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return IshikawaParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(IshikawaDocument document, StringBuffer output) {
		IshikawaWriter.write(document, output);
	}

	@override
	IshikawaLayout layout(IshikawaDocument document, DiagramRenderContext context) {
		return IshikawaLayoutStep.run(document, context);
	}

	@override
	void render(IshikawaDocument document, IshikawaLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		IshikawaRenderer.render(layout, svg, context.animation, context.states, context.scaled);
	}
}
