// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PacketModule extends DiagramModule<PacketDocument, PacketLayout> {
	static final PacketModule instance = PacketModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return PacketAnimation.scope(document as PacketDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return PacketAnimation.order(scope);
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
		return AnimationTarget();
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return PacketAnimation.place(layout as PacketLayout, element);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return PacketStyles.rules(config);
	}

	@override
	String get diagramType {
		return "packet";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("packet"), 0, 6);
	}

	@override
	PacketDocument? asDocument(MermaidDocument document) {
		return document is PacketDocument ? document as PacketDocument : null;
	}

	@override
	PacketLayout? asLayout(DiagramLayout layout) {
		return layout is PacketLayout ? layout as PacketLayout : null;
	}

	@override
	PacketDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return PacketParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(PacketDocument document, StringBuffer output) {
		PacketWriter.write(document, output);
	}

	@override
	PacketLayout layout(PacketDocument document, DiagramRenderContext context) {
		PacketLayout layout = PacketLayoutStep.run(document, context);
		layout.document = document;
		return layout;
	}

	@override
	void render(PacketDocument document, PacketLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		PacketRenderer.render(layout, svg, context.animation, context.states);
	}
}
