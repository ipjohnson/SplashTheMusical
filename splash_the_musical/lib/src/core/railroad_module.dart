// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadModule extends DiagramModule<RailroadDocument, RailroadLayout> {
	static final RailroadModule railroadInstance = RailroadModule.of("railroad");
	static final RailroadModule ebnfInstance = RailroadModule.of("ebnf");
	static final RailroadModule abnfInstance = RailroadModule.of("abnf");
	static final RailroadModule pegInstance = RailroadModule.of("peg");
	int _notation = 0;

	RailroadModule(int notation) {
		RailroadModule.typeOf(notation);
		this._notation = notation;
	}

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return RailroadAnimation.scope(document as RailroadDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return RailroadAnimation.order(scope);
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
		return RailroadAnimation.place(layout as RailroadLayout, element);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return RailroadStyles.rules(config);
	}

	@override
	String get diagramType {
		return RailroadModule.typeOf(this._notation);
	}

	static RailroadModule of(String notation) {
		return RailroadModule((notation == "ebnf") ? 1 : ((notation == "abnf") ? 2 : ((notation == "peg") ? 3 : 0)));
	}

	static String typeOf(int notation) {
		return (notation == 0) ? "railroad" : ((notation == 1) ? "railroadEbnf" : ((notation == 2) ? "railroadAbnf" : ((notation == 3) ? "railroadPeg" : (throw ArgumentError("ArgumentOutOfRangeException: notation")))));
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		int t14136_p = CharSpan.trimStartCharSpan(text_a, text_o, text_n);
		int t14137_o = t14136_p ~/ 67108864;
		int t14138_n = t14136_p % 67108864;
		Uint16List t14139_a = chars(RailroadLexer.header(this._notation));
		return CharSpan.startsWithIgnoreCase(text_a, t14137_o, t14138_n, t14139_a, 0, t14139_a.length);
	}

	@override
	RailroadDocument? asDocument(MermaidDocument document) {
		return document is RailroadDocument ? document as RailroadDocument : null;
	}

	@override
	RailroadLayout? asLayout(DiagramLayout layout) {
		return layout is RailroadLayout ? layout as RailroadLayout : null;
	}

	@override
	RailroadDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return RailroadParser.parse(source_a, source_o, source_n, context, this._notation);
	}

	@override
	void write(RailroadDocument document, StringBuffer output) {
		RailroadWriter.write(document, output);
	}

	@override
	RailroadLayout layout(RailroadDocument document, DiagramRenderContext context) {
		return RailroadLayoutStep.run(document, context);
	}

	@override
	void render(RailroadDocument document, RailroadLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		RailroadRenderer.render(layout, svg, context.animation, context.states, context.scaled);
	}
}
