// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4Module extends DiagramModule<C4Document, C4Layout> {
	static final C4Module instance = C4Module();
	static final List<String?> AnywhereKeywords = C4Module.buildAnywhereKeywords();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return C4Animation.scope(document as C4Document);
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
		return C4Animation.target(layout as C4Layout, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return C4Animation.place(layout as C4Layout, element);
	}

	@override
	MermaidDocument strip(MermaidDocument document, StrictStyler styler) {
		return C4Strict.strip(document as C4Document, styler);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return C4Styles.rules(config);
	}

	static List<String?> buildAnywhereKeywords() {
		return <String?>["C4Container", "C4Component", "C4Dynamic", "C4Deployment"];
	}

	@override
	String get diagramType {
		return "c4";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		if (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("C4Context"), 0, 9)) {
			return true;
		}
		List<String?> t7732_a = C4Module.AnywhereKeywords;
		int t7733_o = 0;
		int t7734_n = C4Module.AnywhereKeywords.length;
		for (int t7735_i = 0; t7735_i < t7734_n; t7735_i++) {
			String keyword = t7732_a[t7733_o + t7735_i]!;
			{
				if (CharSpan.containsCharSpanCharSpan(text_a, text_o, text_n, chars(keyword), 0, keyword.length)) {
					return true;
				}
			}
		}
		return false;
	}

	@override
	C4Document? asDocument(MermaidDocument document) {
		return document is C4Document ? document as C4Document : null;
	}

	@override
	C4Layout? asLayout(DiagramLayout layout) {
		return layout is C4Layout ? layout as C4Layout : null;
	}

	@override
	C4Document? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return C4Parser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(C4Document document, StringBuffer output) {
		C4Writer.write(document, output);
	}

	@override
	C4Layout layout(C4Document document, DiagramRenderContext context) {
		return C4LayoutStep.run(document, context);
	}

	@override
	void render(C4Document document, C4Layout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		String? labelBox = context.look.opaqueEdgeLabels ? EdgeLabelBackground.opaquePaint(context.config, null) : null;
		C4Renderer.render(layout, svg, context.svgId, context.checkpoint, context.styles, (labelBox == null) ? null : (labelBox!, context.textMeasurer), context.animation, context.states, context.messages);
	}
}
