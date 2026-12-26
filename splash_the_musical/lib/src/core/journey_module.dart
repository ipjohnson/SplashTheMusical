// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyModule extends DiagramModule<JourneyDocument, JourneyLayout> {
	static final JourneyModule instance = JourneyModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return JourneyAnimation.scope(document as JourneyDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return JourneyAnimation.order(document as JourneyDocument, scope);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "point";
	}

	@override
	PointPick? point(MermaidDocument document, AnimationScope scope) {
		return (scope.lowest.length > 0) ? PointPick.lowest : null;
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		int tasks = 0;
		List<IJourneyPart> t12671_l = (layout as JourneyLayout).drawing.parts;
		int t12672_n = t12671_l.length;
		for (int t12673_i = 0; t12673_i < t12672_n; t12673_i++) {
			IJourneyPart part_ = t12671_l[t12673_i];
			{
				JourneyTaskPart? task = null;
				if (((task = part_ is JourneyTaskPart ? part_ as JourneyTaskPart : null) != null) && (JourneyAnimation.taskId(tasks++) == element.id)) {
					return AnimationTarget.ofStringStringStringDouble(task!.rect.fill, null, null, 1.0);
				}
			}
		}
		return AnimationTarget();
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		JourneyLayout journey = layout as JourneyLayout;
		return JourneyAnimation.place(journey, journey.sections, element);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return JourneyStyles.rules(config);
	}

	@override
	String get diagramType {
		return "journey";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("journey"), 0, 7);
	}

	@override
	JourneyDocument? asDocument(MermaidDocument document) {
		return document is JourneyDocument ? document as JourneyDocument : null;
	}

	@override
	JourneyLayout? asLayout(DiagramLayout layout) {
		return layout is JourneyLayout ? layout as JourneyLayout : null;
	}

	@override
	JourneyDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return JourneyParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(JourneyDocument document, StringBuffer output) {
		JourneyWriter.write(document, output);
	}

	@override
	JourneyLayout layout(JourneyDocument document, DiagramRenderContext context) {
		return JourneyLayoutStep.run(document, context);
	}

	@override
	void render(JourneyDocument document, JourneyLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		JourneyRenderer.render(layout, svg, layout.sections, context.animation, context.states);
	}
}
