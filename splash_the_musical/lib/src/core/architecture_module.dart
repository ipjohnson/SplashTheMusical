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
	ArchitectureDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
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
		List<ArchitectureGroup> t6899_l = document.groups;
		int t6900_n = t6899_l.length;
		for (int t6901_i = 0; t6901_i < t6900_n; t6901_i++) {
			ArchitectureGroup group = t6899_l[t6901_i];
			{
				ids.add(group.id);
			}
		}
		List<ArchitectureService> t6902_l = document.services;
		int t6903_n = t6902_l.length;
		for (int t6904_i = 0; t6904_i < t6903_n; t6904_i++) {
			ArchitectureService service = t6902_l[t6904_i];
			{
				ids.add(service.id);
			}
		}
		List<ArchitectureJunction> t6905_l = document.junctions;
		int t6906_n = t6905_l.length;
		for (int t6907_i = 0; t6907_i < t6906_n; t6907_i++) {
			ArchitectureJunction junction = t6905_l[t6907_i];
			{
				ids.add(junction.id);
			}
		}
		List<ArchitectureEdge> t6908_l = document.edges;
		int t6909_n = t6908_l.length;
		for (int t6910_i = 0; t6910_i < t6909_n; t6910_i++) {
			ArchitectureEdge edge = t6908_l[t6910_i];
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
