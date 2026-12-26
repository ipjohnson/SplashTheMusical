// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PieModule extends DiagramModule<PieDocument, PieLayout> {
	static final PieModule instance = PieModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return PieAnimation.scope(document as PieDocument);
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
		List<PieSliceDrawing> slices = (layout as PieLayout).slices;
		for (int i = 0; i < slices.length; i++) {
			if (PieAnimation.sliceId(i) == element.id) {
				return AnimationTarget.ofStringStringStringDouble(slices[i].fill, null, null, 1.0);
			}
		}
		return AnimationTarget();
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return PieAnimation.place(layout as PieLayout, element);
	}

	@override
	(double, double)? followerNudge(DiagramLayout layout) {
		return (layout as PieLayout).legendNudge;
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return PieStyles.rules(config);
	}

	@override
	String get diagramType {
		return "pie";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("pie"), 0, 3);
	}

	@override
	PieDocument? asDocument(MermaidDocument document) {
		return document is PieDocument ? document as PieDocument : null;
	}

	@override
	PieLayout? asLayout(DiagramLayout layout) {
		return layout is PieLayout ? layout as PieLayout : null;
	}

	@override
	PieDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return PieParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(PieDocument document, StringBuffer output) {
		PieWriter.write(document, output);
	}

	@override
	PieLayout layout(PieDocument document, DiagramRenderContext context) {
		return PieLayoutStep.run(document, context);
	}

	@override
	void render(PieDocument document, PieLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		PieRenderer.render(layout, svg, context.animation, context.states);
	}
}
