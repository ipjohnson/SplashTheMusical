// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class VennModule extends DiagramModule<VennDocument, VennLayout> {
	static final VennModule instance = VennModule();
	static const String NoSetMessage = "Cannot read properties of undefined (reading 'set')";

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return VennAnimation.scope(document as VennDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return VennAnimation.order(document as VennDocument, scope);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "point";
	}

	@override
	PointPick? point(MermaidDocument document, AnimationScope scope) {
		List<ScopeElement> labelled = <ScopeElement>[];
		List<ScopeElement> t17381_l = scope.regions;
		int t17382_n = t17381_l.length;
		for (int t17383_i = 0; t17383_i < t17382_n; t17383_i++) {
			ScopeElement region = t17381_l[t17383_i];
			{
				if (region.label.length > 0) {
					labelled.add(region);
				}
			}
		}
		return PointPick.of((labelled.length > 0) ? labelled : scope.biggest);
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return VennAnimation.target(layout as VennLayout, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return VennAnimation.place(layout as VennLayout, element);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return VennStyles.rules(config);
	}

	@override
	String get diagramType {
		return "venn";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("venn-beta"), 0, 9);
	}

	@override
	VennDocument? asDocument(MermaidDocument document) {
		return document is VennDocument ? document as VennDocument : null;
	}

	@override
	VennLayout? asLayout(DiagramLayout layout) {
		return layout is VennLayout ? layout as VennLayout : null;
	}

	@override
	VennDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return VennParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(VennDocument document, StringBuffer output) {
		VennWriter.write(document, output);
	}

	@override
	VennLayout layout(VennDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (document.subsets.length == 0) {
			throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "Cannot read properties of undefined (reading 'set')", 0, 0));
		}
		return VennLayoutStep.run(document, context);
	}

	@override
	void render(VennDocument document, VennLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		VennRenderer.render(layout, svg, context.animation, context.states);
	}
}
