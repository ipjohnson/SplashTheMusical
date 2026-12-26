// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class EventModelingModule extends DiagramModule<EventModelingDocument, EventModelingLayout> {
	static final EventModelingModule instance = EventModelingModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return EventModelingAnimation.scope(document as EventModelingDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return EventModelingAnimation.order(scope);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "build";
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return EventModelingAnimation.target(layout as EventModelingLayout, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return EventModelingAnimation.place(layout as EventModelingLayout, element);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return EventModelingStyles.rules(config);
	}

	@override
	String get diagramType {
		return "eventmodeling";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("eventmodeling"), 0, 13);
	}

	@override
	EventModelingDocument? asDocument(MermaidDocument document) {
		return document is EventModelingDocument ? document as EventModelingDocument : null;
	}

	@override
	EventModelingLayout? asLayout(DiagramLayout layout) {
		return layout is EventModelingLayout ? layout as EventModelingLayout : null;
	}

	@override
	EventModelingDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return EventModelingParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(EventModelingDocument document, StringBuffer output) {
		EventModelingWriter.write(document, output);
	}

	@override
	EventModelingLayout layout(EventModelingDocument document, DiagramRenderContext context) {
		return EventModelingLayoutStep.run(document, context);
	}

	@override
	void render(EventModelingDocument document, EventModelingLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		EventModelingRenderer.render(layout, svg, context.checkpoint, context.animation, context.states, context.messages);
	}
}
