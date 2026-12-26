// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartModule extends DiagramModule<XyChartDocument, XyChartLayout> {
	static final XyChartModule instance = XyChartModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return XyChartAnimation.scope(document as XyChartDocument);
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
		List<XyChartShape> t18027_l = (layout as XyChartLayout).shapes;
		int t18028_n = t18027_l.length;
		for (int t18029_i = 0; t18029_i < t18028_n; t18029_i++) {
			XyChartShape shape = t18027_l[t18029_i];
			{
				int index = -1;
				for (int i = 0; i < shape.owners.length; i++) {
					if (shape.owners[i] == element.id) {
						index = i;
						break;
					}
				}
				if ((index >= 0) && (shape.rects.length > index)) {
					return AnimationTarget.ofStringStringStringDouble(shape.rects[index].fill, null, null, 1.0);
				}
				if ((index >= 0) && (shape.paths.length > 0)) {
					return AnimationTarget.ofStringStringStringDouble(null, shape.paths[0].stroke, null, 1.0);
				}
			}
		}
		return AnimationTarget();
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return XyChartAnimation.place(layout as XyChartLayout, element);
	}

	@override
	Map<String, BarGeometry> bars(DiagramLayout layout) {
		return (layout as XyChartLayout).bars;
	}

	@override
	String get diagramType {
		return "xychart";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("xychart"), 0, 7);
	}

	@override
	XyChartDocument? asDocument(MermaidDocument document) {
		return document is XyChartDocument ? document as XyChartDocument : null;
	}

	@override
	XyChartLayout? asLayout(DiagramLayout layout) {
		return layout is XyChartLayout ? layout as XyChartLayout : null;
	}

	@override
	XyChartDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return XyChartParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(XyChartDocument document, StringBuffer output) {
		XyChartWriter.write(document, output);
	}

	@override
	XyChartLayout layout(XyChartDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		if (!document.statements.any((XyChartStatement s) => s is XyChartPlot)) {
			throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "Cannot read properties of undefined (reading 'data')", 0, 0));
		}
		return XyChartLayoutStep.run(document, context.config, context.textMeasurer);
	}

	@override
	void render(XyChartDocument document, XyChartLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		XyChartRenderer.render(layout, svg, context.animation, context.states, context.messages);
	}
}
