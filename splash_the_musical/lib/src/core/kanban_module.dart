// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class KanbanModule extends DiagramModule<KanbanDocument, KanbanLayout> {
	static final KanbanModule instance = KanbanModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return KanbanAnimation.scope(document as KanbanDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return KanbanAnimation.order(scope);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "point";
	}

	@override
	PointPick? point(MermaidDocument document, AnimationScope scope) {
		return KanbanAnimation.point(scope);
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return AnimationTarget();
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return KanbanAnimation.place(layout as KanbanLayout, element);
	}

	@override
	BoardGeometry board(DiagramLayout layout, DiagramRenderContext context) {
		return KanbanAnimation.board(layout as KanbanLayout);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return KanbanStyles.rules(config);
	}

	@override
	String get diagramType {
		return "kanban";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("kanban"), 0, 6);
	}

	@override
	KanbanDocument? asDocument(MermaidDocument document) {
		return document is KanbanDocument ? document as KanbanDocument : null;
	}

	@override
	KanbanLayout? asLayout(DiagramLayout layout) {
		return layout is KanbanLayout ? layout as KanbanLayout : null;
	}

	@override
	KanbanDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return KanbanParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(KanbanDocument document, StringBuffer output) {
		KanbanWriter.write(document, output);
	}

	@override
	KanbanLayout layout(KanbanDocument document, DiagramRenderContext context) {
		return KanbanLayoutStep.run(document, context);
	}

	@override
	void render(KanbanDocument document, KanbanLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		KanbanRenderer.render(layout, svg, context.svgId, context.animation, context.states, context.messages);
	}
}
