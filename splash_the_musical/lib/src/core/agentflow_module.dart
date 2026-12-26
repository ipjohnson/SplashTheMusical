// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AgentflowModule extends DiagramModule<AgentflowDocument, AgentflowLayout> {
	static final AgentflowModule instance = AgentflowModule();

	@override
	MermaidDocument strip(MermaidDocument document, StrictStyler styler) {
		return AgentflowStrict.strip(document as AgentflowDocument, styler);
	}

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return AgentflowAnimation.scope(document as AgentflowDocument);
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
		return FlowchartRenderer.targetOf((layout as AgentflowLayout).root, (layout as AgentflowLayout).style, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return FlowchartRenderer.placeOf((layout as AgentflowLayout).root, element, 0.0, 0.0);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return AgentflowStyles.rules(config);
	}

	@override
	String get diagramType {
		return "agentflow";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("agentflow-beta"), 0, 14) && ((text_n == "agentflow-beta".length) || (!FlowchartText.isWordChar(text_a[text_o + "agentflow-beta".length])));
	}

	@override
	AgentflowDocument? asDocument(MermaidDocument document) {
		return document is AgentflowDocument ? document as AgentflowDocument : null;
	}

	@override
	AgentflowLayout? asLayout(DiagramLayout layout) {
		return layout is AgentflowLayout ? layout as AgentflowLayout : null;
	}

	@override
	AgentflowDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return AgentflowParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(AgentflowDocument document, StringBuffer output) {
		AgentflowWriter.write(document, output);
	}

	@override
	AgentflowLayout layout(AgentflowDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		Set<String> ids = <String>{};
		List<AgentflowNode> t6209_l = document.nodes;
		int t6210_n = t6209_l.length;
		for (int t6211_i = 0; t6211_i < t6210_n; t6211_i++) {
			AgentflowNode node = t6209_l[t6211_i];
			{
				ids.add(node.id);
			}
		}
		List<AgentflowFlow> t6212_l = document.flows;
		int t6213_n = t6212_l.length;
		for (int t6214_i = 0; t6214_i < t6213_n; t6214_i++) {
			AgentflowFlow flow = t6212_l[t6214_i];
			{
				ids.add(flow.id);
			}
		}
		List<AgentflowEdge> t6215_l = document.edges;
		int t6216_n = t6215_l.length;
		for (int t6217_i = 0; t6217_i < t6216_n; t6217_i++) {
			AgentflowEdge edge = t6215_l[t6217_i];
			{
				String? missing = (!ids.contains(edge.start)) ? edge.start : ((!ids.contains(edge.end)) ? edge.end : null);
				if (missing != null) {
					throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "org.eclipse.elk.graph.json.JsonImportException: Referenced shape does not exist: ${missing!}", 0, 0));
				}
			}
		}
		return AgentflowLayoutStep.run(document, context, null);
	}

	@override
	void render(AgentflowDocument document, AgentflowLayout layout, SvgWriter svg, DiagramRenderContext context) {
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
