// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassModule extends DiagramModule<ClassDocument, ClassLayout> {
	static final ClassModule instance = ClassModule();

	@override
	MermaidDocument strip(MermaidDocument document, StrictStyler styler) {
		return ClassStrict.strip(document as ClassDocument, styler);
	}

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return AnimationScope.ofClassData(ClassData.from(document as ClassDocument, null));
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		Map<String, List<String>> children = <String, List<String>>{};
		for (final ClassDataNamespace space in ClassData.from(document as ClassDocument, null).namespaces.values) {
			{
				dictionaryTryAdd(children, space.id, <String>[...space.classes, ...space.children]);
			}
		}
		return AnimationOrder.graph(scope, children, from, null);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "build";
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		ClassLayout drawn = layout as ClassLayout;
		return FlowchartRenderer.targetOf(drawn.root, drawn.style, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return FlowchartRenderer.placeOf((layout as ClassLayout).root, element, 0.0, 0.0);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return ClassStyles.rules(config);
	}

	@override
	String get diagramType {
		return "classDiagram";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("classDiagram"), 0, 12);
	}

	@override
	ClassDocument? asDocument(MermaidDocument document) {
		return document is ClassDocument ? document as ClassDocument : null;
	}

	@override
	ClassLayout? asLayout(DiagramLayout layout) {
		return layout is ClassLayout ? layout as ClassLayout : null;
	}

	@override
	ClassDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return ClassParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(ClassDocument document, StringBuffer output) {
		ClassWriter.write(document, output);
	}

	@override
	ClassLayout layout(ClassDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return ClassLayoutStep.run(document, context, null);
	}

	@override
	void render(ClassDocument document, ClassLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		FlowchartRenderer.renderFlowchartDrawingFlowchartTitleFlowchartStyleSvgWriterStringCheckpointFlowchartPicturesMermaidStylesAnimationStylesheetStateDrawingMessageDrawing(layout.root, layout.title, EdgeLabelBackground.inLook(layout.style, context, layout.root), svg, context.svgId, context.checkpoint, null, context.styles, context.animation, context.states, context.messages);
	}
}
