// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartModule extends DiagramModule<FlowchartDocument, FlowchartLayout> {
	static final FlowchartModule v2Instance = FlowchartModule("flowchart-v2");
	static final FlowchartModule elkInstance = FlowchartModule("flowchart-elk");
	static final FlowchartModule swimlaneInstance = FlowchartModule("swimlane");
	static const String FlowchartV2 = "flowchart-v2";
	static const String FlowchartElk_ = "flowchart-elk";
	static const String Swimlane = "swimlane";
	late String _diagramType;

	FlowchartModule(String diagramType) {
		if (((!(diagramType == "flowchart-v2")) && (!(diagramType == "flowchart-elk"))) && (!(diagramType == "swimlane"))) {
			throw ArgumentError("ArgumentException");
		}
		this._diagramType = diagramType;
	}

	@override
	MermaidDocument strip(MermaidDocument document, StrictStyler styler) {
		return FlowchartStrict.strip(document as FlowchartDocument, styler);
	}

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return AnimationScope.ofFlowchartDocument(document as FlowchartDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		Map<String, List<String>> children = <String, List<String>>{};
		List<FlowchartSubgraph> t10565_l = (document as FlowchartDocument).subgraphs;
		int t10566_n = t10565_l.length;
		for (int t10567_i = 0; t10567_i < t10566_n; t10567_i++) {
			FlowchartSubgraph subgraph = t10565_l[t10567_i];
			{
				dictionaryTryAdd(children, subgraph.id, subgraph.nodes);
			}
		}
		return AnimationOrder.graph(scope, children, from, null);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "walk";
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return FlowchartStyles.rules(config);
	}

	@override
	String get diagramType {
		return this._diagramType;
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("flowchart-elk"), 0, 13) ? (this.diagramType == "flowchart-elk") : (FlowchartModule.isSwimlaneKeyword(text_a, text_o, text_n) ? (this.diagramType == "swimlane") : ((this.diagramType == "flowchart-v2") && (CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("flowchart"), 0, 9) || CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("graph"), 0, 5))));
	}

	static bool isSwimlaneKeyword(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("swimlane-beta"), 0, 13) && ((text_n == "swimlane-beta".length) || (!(CharIsAscii.isAsciiLetterOrDigit(text_a[text_o + "swimlane-beta".length]) || (text_a[text_o + "swimlane-beta".length] == 95))));
	}

	@override
	FlowchartDocument? asDocument(MermaidDocument document) {
		return document is FlowchartDocument ? document as FlowchartDocument : null;
	}

	@override
	FlowchartLayout? asLayout(DiagramLayout layout) {
		return layout is FlowchartLayout ? layout as FlowchartLayout : null;
	}

	@override
	FlowchartDocument? parse(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return FlowchartParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(FlowchartDocument document, StringBuffer output) {
		FlowchartWriter.write(document, output);
	}

	@override
	FlowchartLayout layout(FlowchartDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		String? layout = (this.diagramType == "flowchart-elk") ? "elk" : context.config.layout;
		ILayoutEngine? host = null;
		if ((host = GraphLayoutChoice.hostEngine(layout, context)) != null) {
			try {
				return this.layoutWithHost(document, context, host!, GraphLayoutChoice.isElkFallback(layout, host!));
			} catch (t10569_e) {
				if (t10569_e is DreadTooLargeException) {
					DreadTooLargeException e = t10569_e;
					context.report(DreadLayoutEngine.tooLarge(e));
					return this.layoutWithDagre(document, context);
				} else {
					rethrow;
				}
			}
		}
		if ((layout == "swimlane") && document.edges.any((FlowchartEdge e) => e.start == e.end)) {
			throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "Cannot read properties of undefined (reading 'filter')", 0, 0));
		}
		if (layout == "swimlane") {
			return this.layoutWithSwimlane(document, context);
		}
		ElkResult Function(ElkGraph)? engine = GraphDrawing.choose(layout, context);
		return (engine == null) ? this.layoutWithDagre(document, context) : this.layoutFromElk(document, context, engine!);
	}

	FlowchartLayout layoutWithDagre(FlowchartDocument document, DiagramRenderContext context) {
		MermaidConfig config = context.config;
		FlowchartDiagramConfig flowchart = config.flowchart;
		(FlowchartMeasure, List<FlowNode>, List<FlowEdge>, String) t10570_t = this.data(document, context);
		FlowchartMeasure? measure = t10570_t.$1;
		List<FlowNode>? nodes = t10570_t.$2;
		List<FlowEdge>? edges = t10570_t.$3;
		String? direction = t10570_t.$4;
		FlowchartDagre dagre = FlowchartDagre(measure!, this.diagramType, flowchart.subGraphTitleMargin.top ?? 0.0, flowchart.subGraphTitleMargin.bottom ?? 0.0, context);
		FlowchartDrawing root;
		try {
			root = dagre.render(nodes!, edges!, direction!, FlowchartModule.spacing(flowchart.nodeSpacing), FlowchartModule.spacing(flowchart.rankSpacing));
		} catch (t10571_e) {
			if (t10571_e is DagreException) {
				DagreException e = t10571_e;
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, e.message, 0, 0));
			} else {
				rethrow;
			}
		}
		return this.finish(document, context, measure!, root, dagre.inputs);
	}

	FlowchartLayout layoutFromElk(FlowchartDocument document, DiagramRenderContext context, ElkResult Function(ElkGraph) elk) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		if (elk == null) {
			throw ArgumentError("ArgumentNullException: elk");
		}
		MermaidConfig config = context.config;
		FlowchartDiagramConfig flowchart = config.flowchart;
		(FlowchartMeasure, List<FlowNode>, List<FlowEdge>, String) t10572_t = this.data(document, context);
		FlowchartMeasure? measure = t10572_t.$1;
		List<FlowNode>? nodes = t10572_t.$2;
		List<FlowEdge>? edges = t10572_t.$3;
		String? direction = t10572_t.$4;
		if (GraphDrawing.hasParentCycle(nodes!)) {
			return this.layoutWithDagre(document, context);
		}
		ElkGraph graph = (FlowchartElk(measure!)).input(nodes!, edges!, direction!, config, null);
		FlowchartDagre painter = FlowchartDagre(measure!, this.diagramType, flowchart.subGraphTitleMargin.top ?? 0.0, flowchart.subGraphTitleMargin.bottom ?? 0.0, context);
		FlowchartDrawing root = FlowchartElk.draw(graph, elk(graph), painter, config);
		return this.finish(document, context, measure!, root, <DagreInput>[]);
	}

	FlowchartLayout layoutWithSwimlane(FlowchartDocument document, DiagramRenderContext context) {
		FlowchartDiagramConfig flowchart = context.config.flowchart;
		(FlowchartMeasure, List<FlowNode>, List<FlowEdge>, String) t10573_t = this.data(document, context);
		FlowchartMeasure? measure = t10573_t.$1;
		List<FlowNode>? nodes = t10573_t.$2;
		List<FlowEdge>? edges = t10573_t.$3;
		String? direction = t10573_t.$4;
		if (GraphDrawing.hasParentCycle(nodes!)) {
			return this.layoutWithDagre(document, context);
		}
		FlowchartDagre painter = FlowchartDagre(measure!, this.diagramType, flowchart.subGraphTitleMargin.top ?? 0.0, flowchart.subGraphTitleMargin.bottom ?? 0.0, context);
		FlowchartDrawing root = SwimlaneDrawing.draw(nodes!, edges!, document.droppedSubgraphMembers, direction!, context.config, measure!, painter, context.checkpoint);
		return this.finish(document, context, measure!, root, <DagreInput>[]);
	}

	FlowchartLayout layoutWithHost(FlowchartDocument document, DiagramRenderContext context, ILayoutEngine engine, bool elkFallback) {
		FlowchartDiagramConfig flowchart = context.config.flowchart;
		(FlowchartMeasure, List<FlowNode>, List<FlowEdge>, String) t10574_t = this.data(document, context);
		FlowchartMeasure? measure = t10574_t.$1;
		List<FlowNode>? nodes = t10574_t.$2;
		List<FlowEdge>? edges = t10574_t.$3;
		String? direction = t10574_t.$4;
		if (elkFallback && GraphDrawing.edgeClimbsParentCycle(nodes!, edges!)) {
			return this.layoutWithDagre(document, context);
		}
		FlowchartDagre painter = FlowchartDagre(measure!, this.diagramType, flowchart.subGraphTitleMargin.top ?? 0.0, flowchart.subGraphTitleMargin.bottom ?? 0.0, context);
		FlowchartDrawing root = (FlowchartElk(measure!)).layOutWith(engine, nodes!, edges!, direction!, FlowchartModule.spacing(flowchart.nodeSpacing), FlowchartModule.spacing(flowchart.rankSpacing), painter, context);
		return this.finish(document, context, measure!, root, <DagreInput>[]);
	}

	FlowchartLayout finish(FlowchartDocument document, DiagramRenderContext context, FlowchartMeasure measure, FlowchartDrawing root, List<DagreInput> dagreInputs) {
		MermaidConfig config = context.config;
		FlowchartDiagramConfig flowchart = config.flowchart;
		if (context.look.separateEdgeLabels) {
			FlowchartLabelSeparation.apply(root, context.checkpoint);
		}
		if (flowchart.stepNumbers ?? false) {
			FlowchartStepBadges.place(root);
		}
		ShapeBounds bounds = root.bounds();
		if (bounds.isEmpty) {
			bounds = ShapeBounds.ofDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 0.0);
		}
		FlowchartTitle? title = null;
		if (!((document.title ?? "").isEmpty)) {
			double y = -(FlowchartModule.truthy(flowchart.titleTopMargin) ? flowchart.titleTopMargin! : 0.0);
			title = FlowchartTitle(document.title!, bounds.minX + (bounds.width / 2.0), y, "flowchartTitleText");
			TextMetrics metrics = context.textMeasurer.measure(chars(document.title!), 0, document.title!.length, FontSpec.ofStringDoubleIntFontStyle(measure.font.family, 18.0, 400, 0));
			bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(title!.x - (metrics.width / 2.0), y - metrics.ascent, title!.x + (metrics.width / 2.0), y + metrics.descent));
		}
		double padding = flowchart.diagramPadding ?? 8.0;
		double width = bounds.width + (padding * 2.0);
		double height = bounds.height + (padding * 2.0);
		SvgViewBox viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(bounds.minX - padding, bounds.minY - padding, width, height);
		FlowchartStyle style = context.styles.layoutValue<(String, MermaidConfig, FlowchartMeasure), FlowchartStyle>((this.diagramType, config, measure), ((String, MermaidConfig, FlowchartMeasure) s) => FlowchartModule.style(s.$1, s.$2, s.$3), (Object value) => value is FlowchartStyle ? value as FlowchartStyle : null);
		return FlowchartLayout(width, (flowchart.useMaxWidth ?? false) ? null : height, viewBox, root, title, style, dagreInputs, FlowchartStyles.classes(document));
	}

	static FlowchartStyle style(String diagramType, MermaidConfig config, FlowchartMeasure measure) {
		MermaidValue? variables = null;
		MermaidValue? useGradient = null;
		FlowchartStyle t10575_new = FlowchartStyle(diagramType, measure.look, FlowchartModule.themeMermaidConfigString(config, "mainBkg"), FlowchartModule.themeMermaidConfigString(config, "nodeBorder"), FlowchartModule.themeMermaidConfigString(config, "clusterBkg"), FlowchartModule.themeMermaidConfigString(config, "clusterBorder"), FlowchartModule.themeMermaidConfigString(config, "lineColor"), FlowchartModule.themeMermaidConfigString(config, "nodeTextColor") ?? FlowchartModule.themeMermaidConfigString(config, "textColor"), measure.font.size);
		t10575_new.theme = config.theme;
		t10575_new.edgeLabelBackground = EdgeLabelBackground.of(FlowchartModule.themeMermaidConfigString(config, "edgeLabelBackground"), FlowchartModule.themeMermaidConfigString(config, "edgeLabelBackground"), measure.edgeHtmlLabels, 1);
		t10575_new.pictureLabelBackground = PictureLabelBackground.of(FlowchartModule.themeMermaidConfigString(config, "edgeLabelBackground"));
		t10575_new.gradient = (((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && ((useGradient = variables!.getItem("useGradient")) != null)) && PreambleParser.isTruthy(useGradient!)) ? (FlowchartModule.themeMermaidConfigString(config, "gradientStart"), FlowchartModule.themeMermaidConfigString(config, "gradientStop")) : null;
		return t10575_new;
	}

	@override
	void render(FlowchartDocument document, FlowchartLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		FlowchartRenderer.renderFlowchartDrawingFlowchartTitleFlowchartStyleSvgWriterStringCheckpointFlowchartPicturesMermaidStylesAnimationStylesheetStateDrawingMessageDrawing(layout.root, layout.title, EdgeLabelBackground.inLook(layout.style, context), svg, context.svgId, context.checkpoint, FlowchartPictures(context), context.styles, context.animation, context.states, context.messages);
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return FlowchartRenderer.targetOf((layout as FlowchartLayout).root, (layout as FlowchartLayout).style, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return FlowchartRenderer.placeOf((layout as FlowchartLayout).root, element, 0.0, 0.0);
	}

	@override
	EdgeAnimations? edgeAnimations(DiagramLayout layout) {
		return FlowchartEdgeAnimations.of(layout as FlowchartLayout);
	}

	@override
	bool mayAnimateEdges(MermaidDocument document) {
		return FlowchartEdgeAnimations.mayAnimate(document as FlowchartDocument);
	}

	ElkGraph elkInput(FlowchartDocument document, DiagramRenderContext context) {
		(FlowchartMeasure, List<FlowNode>, List<FlowEdge>, String) t10579_t = this.data(document, context);
		FlowchartMeasure? measure = t10579_t.$1;
		List<FlowNode>? nodes = t10579_t.$2;
		List<FlowEdge>? edges = t10579_t.$3;
		String? direction = t10579_t.$4;
		return (FlowchartElk(measure!)).input(nodes!, edges!, direction!, context.config, null);
	}

	(FlowchartMeasure, List<FlowNode>, List<FlowEdge>, String) data(FlowchartDocument document, DiagramRenderContext context) {
		MermaidConfig config = context.config;
		FlowchartDiagramConfig flowchart = config.flowchart;
		FlowchartMeasure measure = FlowchartMeasure(config, context.svgId, this.diagramType, context.textMeasurer, document.classes, null, context.checkpoint);
		measure.handDrawn = HandDrawn.for_(config, context);
		Set<String>? closed = FlowchartCollapse.closed(document, config.dread.collapse, context.collapsedGroups);
		(List<FlowNode>, List<FlowEdge>) t10580_t = FlowchartData.get(document, measure.padding, flowchart.curve, flowchart.stepDuration, flowchart.stepNumbers ?? false, closed);
		List<FlowNode>? nodes = t10580_t.$1;
		List<FlowEdge>? edges = t10580_t.$2;
		String direction = FlowchartModule.direction(document.direction);
		if (flowchart.inheritDir ?? false) {
			List<FlowNode> directed = <FlowNode>[];
			List<FlowNode> t10581_l = nodes!;
			int t10582_n = t10581_l.length;
			for (int t10583_i = 0; t10583_i < t10582_n; t10583_i++) {
				FlowNode n = t10581_l[t10583_i];
				{
					directed.add((n.isGroup && (n.dir == null)) ? FlowchartModule.withDir(n, direction) : n);
				}
			}
			nodes = directed;
		}
		return (measure, nodes!, edges!, direction);
	}

	static String direction(String direction) {
		return (direction == "TD") ? "TB" : direction;
	}

	static double spacing(double? value) {
		return FlowchartModule.truthy(value) ? value! : 50.0;
	}

	static bool truthy(double? value) {
		return ((value != null) && (value! != 0.0)) && (!value!.isNaN);
	}

	static FlowNode withDir(FlowNode node, String dir) {
		FlowNode t10584_new = FlowNode();
		t10584_new.id = node.id;
		t10584_new.isGroup = node.isGroup;
		t10584_new.label = node.label;
		t10584_new.labelType = node.labelType;
		t10584_new.parentId = node.parentId;
		t10584_new.shape = node.shape;
		t10584_new.dir = dir;
		t10584_new.padding = node.padding;
		t10584_new.domId = node.domId;
		t10584_new.classes = node.classes;
		t10584_new.cssStyles = node.cssStyles;
		t10584_new.cssCompiledStyles = node.cssCompiledStyles;
		t10584_new.colorIndex = node.colorIndex;
		t10584_new.isSubgraph = node.isSubgraph;
		return t10584_new;
	}

	static String? themeMermaidConfigString(MermaidConfig config, String name) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		MermaidValue? variables = null;
		return ((((((variables = config.themeVariables) != null) && (variables!.kind == 5)) && (dictionaryTryGetValue<String, MermaidValue>(variables!.entries, name, value, null))) && (value[0]!.kind == 3)) && SvgValues.isAllowedPaint(chars(value[0]!.string), 0, value[0]!.string.length)) ? value[0]!.string : null;
	}
}
