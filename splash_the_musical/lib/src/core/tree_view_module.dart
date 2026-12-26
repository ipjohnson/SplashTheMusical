// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreeViewModule extends DiagramModule<TreeViewDocument, TreeViewLayout> {
	static final TreeViewModule instance = TreeViewModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return TreeViewAnimation.scope(document as TreeViewDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return AnimationOrder.tree(scope, from);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "build";
	}

	@override
	PointPick? point(MermaidDocument document, AnimationScope scope) {
		return AnimationOrder.treePoint(scope);
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return AnimationTarget();
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return TreeViewAnimation.place(layout as TreeViewLayout, element);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return TreeViewStyles.rules(config);
	}

	@override
	String get diagramType {
		return "treeView";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("treeView-beta"), 0, 13);
	}

	@override
	TreeViewDocument? asDocument(MermaidDocument document) {
		return document is TreeViewDocument ? document as TreeViewDocument : null;
	}

	@override
	TreeViewLayout? asLayout(DiagramLayout layout) {
		return layout is TreeViewLayout ? layout as TreeViewLayout : null;
	}

	@override
	TreeViewDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return TreeViewParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(TreeViewDocument document, StringBuffer output) {
		TreeViewWriter.write(document, output);
	}

	@override
	TreeViewLayout layout(TreeViewDocument document, DiagramRenderContext context) {
		return TreeViewLayoutStep.run(document, context);
	}

	@override
	void render(TreeViewDocument document, TreeViewLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		TreeViewRenderer.render(layout, svg, context.svgId, context.animation, context.states);
	}
}
