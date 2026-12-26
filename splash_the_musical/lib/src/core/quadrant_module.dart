// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantModule extends DiagramModule<QuadrantDocument, QuadrantLayout> {
	static final QuadrantModule instance = QuadrantModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return QuadrantAnimation.scope(document as QuadrantDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return AnimationOrder.entries(scope);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "point";
	}

	@override
	PointPick? point(MermaidDocument document, AnimationScope scope) {
		return (scope.biggest.length > 0) ? PointPick.biggest : null;
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		QuadrantLayout quadrant = layout as QuadrantLayout;
		for (int i = 0; i < quadrant.points.length; i++) {
			if (QuadrantAnimation.drawnId(quadrant, i) == element.id) {
				return AnimationTarget.ofStringStringStringDouble(quadrant.points[i].fill, quadrant.points[i].stroke, null, 1.0);
			}
		}
		return AnimationTarget();
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return QuadrantAnimation.place(layout as QuadrantLayout, element);
	}

	@override
	MermaidDocument strip(MermaidDocument document, StrictStyler styler) {
		return QuadrantStrict.strip(document as QuadrantDocument, styler);
	}

	@override
	String get diagramType {
		return "quadrantChart";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("quadrantChart"), 0, 13);
	}

	@override
	QuadrantDocument? asDocument(MermaidDocument document) {
		return document is QuadrantDocument ? document as QuadrantDocument : null;
	}

	@override
	QuadrantLayout? asLayout(DiagramLayout layout) {
		return layout is QuadrantLayout ? layout as QuadrantLayout : null;
	}

	@override
	QuadrantDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return QuadrantParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(QuadrantDocument document, StringBuffer output) {
		QuadrantWriter.write(document, output);
	}

	@override
	QuadrantLayout layout(QuadrantDocument document, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return QuadrantLayoutStep.run(document, context.config);
	}

	@override
	void render(QuadrantDocument document, QuadrantLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		QuadrantRenderer.render(layout, svg, context.animation, context.states);
	}
}
