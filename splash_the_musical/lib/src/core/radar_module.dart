// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RadarModule extends DiagramModule<RadarDocument, RadarLayout> {
	static final RadarModule instance = RadarModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return RadarAnimation.scope(document as RadarDocument);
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
		return AnimationTarget();
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return RadarAnimation.place(layout as RadarLayout, element);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return RadarStyles.rules(config);
	}

	@override
	String get diagramType {
		return "radar";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("radar-beta"), 0, 10);
	}

	@override
	RadarDocument? asDocument(MermaidDocument document) {
		return document is RadarDocument ? document as RadarDocument : null;
	}

	@override
	RadarLayout? asLayout(DiagramLayout layout) {
		return layout is RadarLayout ? layout as RadarLayout : null;
	}

	@override
	RadarDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return RadarParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(RadarDocument document, StringBuffer output) {
		RadarWriter.write(document, output);
	}

	@override
	RadarLayout layout(RadarDocument document, DiagramRenderContext context) {
		return RadarLayoutStep.run(document, context);
	}

	@override
	void render(RadarDocument document, RadarLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		RadarRenderer.render(layout, svg, context.animation, context.states);
	}
}
