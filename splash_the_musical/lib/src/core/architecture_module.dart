// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ArchitectureModule extends DiagramModule<ArchitectureDocument, ArchitectureLayout> {
	static final ArchitectureModule instance = ArchitectureModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return ArchitectureAnimation.scope(document as ArchitectureDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return AnimationOrder.graph(scope, scope.children, from, null);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "walk";
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return ArchitectureAnimation.target(layout as ArchitectureLayout, context.config, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return ArchitectureAnimation.place(layout as ArchitectureLayout, element);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return ArchitectureStyles.rules(config);
	}

	@override
	String get diagramType {
		return "architecture";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("architecture"), 0, 12);
	}

	@override
	ArchitectureDocument? asDocument(MermaidDocument document) {
		return document is ArchitectureDocument ? document as ArchitectureDocument : null;
	}

	@override
	ArchitectureLayout? asLayout(DiagramLayout layout) {
		return layout is ArchitectureLayout ? layout as ArchitectureLayout : null;
	}

	@override
	ArchitectureDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return ArchitectureParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(ArchitectureDocument document, StringBuffer output) {
		ArchitectureWriter.write(document, output);
	}

	@override
	ArchitectureLayout layout(ArchitectureDocument document, DiagramRenderContext context) {
		return ArchitectureLayoutStep.runArchitectureDocumentDiagramRenderContext(document, context);
	}

	@override
	void render(ArchitectureDocument document, ArchitectureLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		ArchitectureRenderer.render(layout, svg, context);
	}

	static String? duplicateElementId(ArchitectureDocument document) {
		if (document.edges.length == 0) {
			return null;
		}
		Set<String> ids = <String>{};
		List<ArchitectureGroup> t6847_l = document.groups;
		int t6848_n = t6847_l.length;
		for (int t6849_i = 0; t6849_i < t6848_n; t6849_i++) {
			ArchitectureGroup group = t6847_l[t6849_i];
			{
				ids.add(group.id);
			}
		}
		List<ArchitectureService> t6850_l = document.services;
		int t6851_n = t6850_l.length;
		for (int t6852_i = 0; t6852_i < t6851_n; t6852_i++) {
			ArchitectureService service = t6850_l[t6852_i];
			{
				ids.add(service.id);
			}
		}
		List<ArchitectureJunction> t6853_l = document.junctions;
		int t6854_n = t6853_l.length;
		for (int t6855_i = 0; t6855_i < t6854_n; t6855_i++) {
			ArchitectureJunction junction = t6853_l[t6855_i];
			{
				ids.add(junction.id);
			}
		}
		List<ArchitectureEdge> t6856_l = document.edges;
		int t6857_n = t6856_l.length;
		for (int t6858_i = 0; t6858_i < t6857_n; t6858_i++) {
			ArchitectureEdge edge = t6856_l[t6858_i];
			{
				String id = "${edge.lhsId}-${edge.rhsId}";
				if (!ids.add(id)) {
					return id;
				}
			}
		}
		return null;
	}
}
