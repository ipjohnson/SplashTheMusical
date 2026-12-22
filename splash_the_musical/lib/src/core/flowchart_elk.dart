// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartElk {
	static const String RootId = "root";
	static const String PortsSurrounding = "[top=12,left=12,bottom=12,right=12]";
	static const String SubgraphPadding = "[top=24,left=24,bottom=24,right=24]";
	static const double ContainerPadding = 15.0;
	static const double RectpackingContainerPadding = 10.0;
	static final List<String?> ContainerAlgorithms = FlowchartElk.buildContainerAlgorithms();
	static final List<(String, String)?> RectpackingOptions = FlowchartElk.buildRectpackingOptions();
	static final List<String?> ContainerAlgorithmOverrides = FlowchartElk.algorithmOverrides(<String?>["nodeSize.constraints", "nodeSize.minimum", "elk.algorithm", "elk.aspectRatio", "elk.contentAlignment", "elk.expandNodes", "elk.padding"]);
	static const double UnmeasuredLabelSize = 50.0;
	static const double TerminalLabelMarkerClearance = 6.0;
	static const double TerminalFontSize = 11.0;
	late final FlowchartMeasure _measure;
	static const double DefaultSpacingBase = 20.0;
	static const String SpacingBaseKey = "spacing.baseValue";
	static final List<String?> SpacingKeys = FlowchartElk.buildSpacingKeys();
	static const int OutlinePoints = 24;
	static const String CollapsedGroupShape = "collapsedGroup";
	static const double SubgraphPaddingValue = 24.0;
	static const double PortsSurroundingMargin = 12.0;
	static const double MinEndMarkerSegmentLength = 8.0;
	static const double TerminalJogMax = 16.0;
	static const double TerminalRunMax = 30.0;
	static const double JogEpsilon = 0.01;
	static const double OppositeLabelMinGap = 4.0;
	static const double TerminalLabelFrameClearance = 2.0;
	static const double Epsilon = 1.0;
	static const double PushOut = 10.0;
	static const int OutlineRaySteps = 20;
	static const double DepartureAxisEpsilon = 1E-06;
	static const double JumpRadius = 6.0;

	FlowchartElk(FlowchartMeasure measure) {
		this._measure = measure;
	}

	static List<String?> buildContainerAlgorithms() {
		return <String?>["elk.layered", "elk.box", "elk.rectpacking", "elk.stress", "elk.force", "elk.mrtree", "elk.radial", "elk.sporeOverlap"];
	}

	static List<(String, String)?> buildRectpackingOptions() {
		return <(String, String)?>[("spacing.baseValue", "15"), ("spacing.nodeNode", "15"), ("elk.aspectRatio", "1.6"), ("elk.expandNodes", "true"), ("elk.rectpacking.trybox", "true"), ("elk.rectpacking.packing.compaction.rowHeightReevaluation", "true"), ("elk.rectpacking.packing.compaction.iterations", "10"), ("elk.rectpacking.whiteSpaceElimination.strategy", "EQUAL_BETWEEN_STRUCTURES"), ("elk.rectpacking.widthApproximation.strategy", "SCANLINE")];
	}

	static List<String?> algorithmOverrides(List<String?> options) {
		List<String?> overrides = List<String?>.filled(options.length + FlowchartElk.RectpackingOptions.length, null);
		overrides.setRange(0, options.length, options, 0);
		for (int i = 0; i < FlowchartElk.RectpackingOptions.length; i++) {
			overrides[options.length + i] = FlowchartElk.RectpackingOptions[i]!.$1;
		}
		return overrides;
	}

	static List<(String, String)?> get centerLabelOptions {
		return FlowchartElkElkOptions.CenterLabel;
	}

	static List<(String, String)?> get tailLabelOptions {
		return FlowchartElkElkOptions.TailLabel;
	}

	static List<(String, String)?> get headLabelOptions {
		return FlowchartElkElkOptions.HeadLabel;
	}

	static FlowchartElkPreset get defaultPreset {
		return FlowchartElkPreset.default_;
	}

	static FlowchartElkPreset resolvePreset(String? name) {
		return (name == "legacy") ? (FlowchartElkPreset("NETWORK_SIMPLEX", "BRANDES_KOEPF", "BRANDES_KOEPF", "NONE", "GREEDY")) : ((name == "modelOrder") ? (FlowchartElkPreset("NETWORK_SIMPLEX", "NETWORK_SIMPLEX", "BRANDES_KOEPF", "NONE", "GREEDY_MODEL_ORDER")) : ((name == "depthFirst") ? (FlowchartElkPreset("NETWORK_SIMPLEX", "NETWORK_SIMPLEX", "BRANDES_KOEPF", "NONE", "DEPTH_FIRST")) : FlowchartElk.defaultPreset));
	}

	static String algorithm(String? layout) {
		return ((((((layout == "elk.stress") || (layout == "elk.force")) || (layout == "elk.mrtree")) || (layout == "elk.sporeOverlap")) || (layout == "elk.box")) || (layout == "elk.rectpacking")) ? layout! : "elk.layered";
	}

	ElkGraph input(List<FlowNode> layoutNodes, List<FlowEdge> layoutEdges, String direction, MermaidConfig config, String? algorithm) {
		List<FlowNode> nodes = <FlowNode>[];
		List<FlowNode> t9807_l = layoutNodes;
		int t9808_n = t9807_l.length;
		for (int t9809_i = 0; t9809_i < t9808_n; t9809_i++) {
			FlowNode node = t9807_l[t9809_i];
			{
				nodes.add(node.clone());
			}
		}
		List<FlowEdge> edges = <FlowEdge>[];
		List<FlowEdge> t9810_l = layoutEdges;
		int t9811_n = t9810_l.length;
		for (int t9812_i = 0; t9812_i < t9811_n; t9812_i++) {
			FlowEdge edge = t9810_l[t9812_i];
			{
				edges.add(edge.clone());
			}
		}
		Map<FlowEdge, String> texts = <FlowEdge, String>{};
		List<FlowEdge> t9813_l = edges;
		int t9814_n = t9813_l.length;
		for (int t9815_i = 0; t9815_i < t9814_n; t9815_i++) {
			FlowEdge edge = t9813_l[t9815_i];
			{
				texts[edge] = FlowchartElk.edgeLabelText(edge.label);
				edge.label = FlowchartElk.lineBreaksToLineFeeds(edge.label);
			}
		}
		this.measure(nodes, edges, direction);
		return FlowchartElk.build(nodes, edges, texts, direction, config, algorithm ?? FlowchartElk.algorithm(config.layout));
	}

	void measure(List<FlowNode> nodes, List<FlowEdge> edges, String direction) {
		Map<String, FlowNode> byId = <String, FlowNode>{};
		List<FlowNode> t9816_l = nodes;
		int t9817_n = t9816_l.length;
		for (int t9818_i = 0; t9818_i < t9817_n; t9818_i++) {
			FlowNode node = t9816_l[t9818_i];
			{
				dictionaryTryAdd(byId, node.id, node);
			}
		}
		if (this._measure.handDrawn != null) {
			this._measure.handDrawn!.beginQueue();
		}
		List<FlowNode> t9819_l = nodes;
		int t9820_n = t9819_l.length;
		for (int t9821_i = 0; t9821_i < t9820_n; t9821_i++) {
			FlowNode node = t9819_l[t9821_i];
			{
				if (node.isGroup) {
					node.labelBox = (node.label.length == 0) ? null : this._measure.text(node.label, node.labelType, (node.labelType == 2) ? this._measure.wrappingWidth : double.infinity, this._measure.nodeHtmlLabels, null);
				} else {
					this._measure.node(node, FlowchartElk.nodeDirection(node, byId, direction), null, null, null);
				}
			}
		}
		if (this._measure.handDrawn != null) {
			this._measure.handDrawn!.drawQueued();
		}
		List<FlowEdge> t9822_l = edges;
		int t9823_n = t9822_l.length;
		for (int t9824_i = 0; t9824_i < t9823_n; t9824_i++) {
			FlowEdge edge = t9822_l[t9824_i];
			{
				if (!FlowchartElk.hasEdgeLabel(edge)) {
					continue;
				}
				this._measure.edge(edge);
				List<(String, double, double)> sizes = <(String, double, double)>[];
				List<(String, String)> t9825_l = FlowchartElk.terminalLabels(edge);
				int t9826_n = t9825_l.length;
				for (int t9827_i = 0; t9827_i < t9826_n; t9827_i++) {
					(String, String) t9828_e = t9825_l[t9827_i];
					String key = t9828_e.$1;
					String text = t9828_e.$2;
					{
						(double, double) t9829_t = this.terminalSizeString(text!);
						double size_1 = t9829_t.$1;
						double size_2 = t9829_t.$2;
						sizes.add((key!, size_1, size_2));
					}
				}
				edge.terminalLabelSizes = sizes;
			}
		}
	}

	static String labelText(String text) {
		if ((text.length == 0) || (StringSearch.indexOfAny(text, Uint16List.fromList([35, 60])) < 0)) {
			return text;
		}
		int t9830_b = text.length + 8;
		StringBuffer output = StringBuffer();
		int i = 0;
		while (i < text.length) {
			int c = text.codeUnitAt(i);
			int? t9831_p = null;
			if ((c == 35) && ((t9831_p = FlowchartElk.entity(text, i)) != null)) {
				Uint16List inner_a = chars(text);
				int inner_o = i + 1;
				int inner_n = (t9831_p! - i) - 1;
				(((((output..write((CharSpan.containsAnyExceptCharSpanCharSpan(inner_a, inner_o, inner_n, chars("0123456789"), 0, 10) ? "\ufb02\u00b0" : "\ufb02\u00b0\u00b0") ?? "")))..write((String.fromCharCodes(inner_a, inner_o, inner_o + inner_n)) ?? "")))..write("\u00b6\u00df" ?? ""));
				i = t9831_p! + 1;
			} else {
				int? t9832_p = null;
				if ((c == 60) && ((t9832_p = FlowchartElk.lineBreak(text, i)) != null)) {
					(output..write("<br>" ?? ""));
					i = t9832_p!;
				} else {
					int t9833_p = 0;
					int t9834_p = 0;
					if ((((c == 60) && ((i + 1) < text.length)) && (CharIsAscii.isAsciiLetter(text.codeUnitAt(i + 1)) || ((((t9833_p = text.codeUnitAt(i + 1)) == 47) || (t9833_p == 33)) || (t9833_p == 63)))) && ((t9834_p = text.indexOf(String.fromCharCode(62), i + 1)) > 0)) {
						StringBuilderMembers.append(output, text, i, (t9834_p + 1) - i);
						i = t9834_p + 1;
					} else if (c == 60) {
						(output..write("&lt;" ?? ""));
						i++;
					} else {
						(output..writeCharCode(c));
						i++;
					}
				}
			}
		}
		return output.toString();
	}

	static String edgeLabelText(String text) {
		return FlowchartElk.lineBreaksToLineFeeds(FlowchartElk.labelText(text));
	}

	static String lineBreaksToLineFeeds(String text) {
		if (!text.contains(String.fromCharCode(60))) {
			return text;
		}
		int t9835_b = text.length;
		StringBuffer output = StringBuffer();
		int i = 0;
		while (i < text.length) {
			int? t9836_p = null;
			if ((text.codeUnitAt(i) == 60) && ((t9836_p = FlowchartElk.lineBreak(text, i)) != null)) {
				(output..writeCharCode(10));
				i = t9836_p!;
			} else {
				(output..writeCharCode(text.codeUnitAt(i)));
				i++;
			}
		}
		return output.toString();
	}

	static int? entity(String text, int start) {
		int i = start + 1;
		while ((i < text.length) && (CharIsAscii.isAsciiLetterOrDigit(text.codeUnitAt(i)) || (text.codeUnitAt(i) == 95))) {
			i++;
		}
		return (((i > (start + 1)) && (i < text.length)) && (text.codeUnitAt(i) == 59)) ? i : null;
	}

	static int? lineBreak(String text, int start) {
		int i = start + 1;
		if ((i < text.length) && (text.codeUnitAt(i) == 47)) {
			i++;
		}
		if ((((i + 1) >= text.length) || (InvariantCase.toLowerInvariantChar(text.codeUnitAt(i)) != 98)) || (InvariantCase.toLowerInvariantChar(text.codeUnitAt(i + 1)) != 114)) {
			return null;
		}
		i += 2;
		while ((i < text.length) && CharIsWhiteSpace.isWhiteSpace(text.codeUnitAt(i))) {
			i++;
		}
		if ((i < text.length) && (text.codeUnitAt(i) == 47)) {
			i++;
		}
		return ((i < text.length) && (text.codeUnitAt(i) == 62)) ? (i + 1) : null;
	}

	static bool hasEdgeLabel(FlowEdge edge) {
		return ((((edge.label.length > 0) || (!((edge.startLabelLeft ?? "").isEmpty))) || (!((edge.startLabelRight ?? "").isEmpty))) || (!((edge.endLabelLeft ?? "").isEmpty))) || (!((edge.endLabelRight ?? "").isEmpty));
	}

	static List<(String, String)> terminalLabels(FlowEdge edge) {
		List<(String, String)> labels = <(String, String)>[];
		if (!((edge.startLabelLeft ?? "").isEmpty)) {
			labels.add(("startLeft", edge.startLabelLeft!));
		}
		if (!((edge.startLabelRight ?? "").isEmpty)) {
			labels.add(("startRight", edge.startLabelRight!));
		}
		if (!((edge.endLabelLeft ?? "").isEmpty)) {
			labels.add(("endLeft", edge.endLabelLeft!));
		}
		if (!((edge.endLabelRight ?? "").isEmpty)) {
			labels.add(("endRight", edge.endLabelRight!));
		}
		return labels;
	}

	(double, double) terminalSizeString(String text) {
		FlowchartFont font = FlowchartFont(this._measure.font.measurer, this._measure.font.family, 11.0);
		font.checkpoint = this._measure.font.checkpoint;
		bool html = this._measure.edgeHtmlLabels;
		FlowchartLabelBox box = html ? FlowchartLabelText.measure(FlowchartLabelText.lines(text, 1, true, this._measure.markdownAutoWrap), font, double.infinity, 0.0, true, 0.0) : FlowchartLabelText.measureSvg(FlowchartLabels.svgLines(text, 1), font, double.infinity, 0.0, false);
		return (box.width, box.height);
	}

	static String nodeDirection(FlowNode node, Map<String, FlowNode> byId, String direction) {
		Set<String> seen = <String>{};
		for (FlowNode? current = node; current != null; ) {
			if (!((current!.dir ?? "").isEmpty)) {
				return current!.dir!;
			}
			if (((current!.parentId ?? "").isEmpty) || (!seen.add(current!.parentId!))) {
				break;
			}
			current = byId[current!.parentId!];
		}
		return direction;
	}

	static ElkGraph build(List<FlowNode> nodes, List<FlowEdge> edges, Map<FlowEdge, String> texts, String direction, MermaidConfig config, String algorithm) {
		ElkConfig elk = config.elk;
		ElkGraph graph = ElkGraph();
		graph.root = FlowchartElk.createRoot(elk, algorithm);
		graph.layoutNodes = nodes;
		graph.layoutEdges = edges;
		graph.root.layoutOptions!["elk.direction"] = FlowchartElk.elkDirection(direction);
		FlowchartElk.addSubGraphs(nodes, graph);
		FlowchartElk.addVertices(nodes, graph.root, graph, null);
		FlowchartElk.addEdges(edges, texts, graph, algorithm);
		FlowchartElk.configureSubgraphNodes(nodes, graph, elk, algorithm);
		FlowchartElk.configureCrossHierarchyEdges(graph);
		if (elk.orientFeedbackEdges ?? true) {
			FlowchartElk.reverseSubgraphFeedbackEdges(graph);
		}
		FlowchartElk.orderEdgesByNesting(graph);
		if (elk.keepEntryNodeOnTop ?? false) {
			FlowchartElk.applyCyclicEntryConstraint(nodes, edges, graph);
		}
		return graph;
	}

	static String elkDirection(String? direction) {
		return (direction == "LR") ? "RIGHT" : ((direction == "RL") ? "LEFT" : ((direction == "BT") ? "UP" : "DOWN"));
	}

	static ElkGraphNode createRoot(ElkConfig elk, String algorithm) {
		FlowchartElkPreset preset = FlowchartElk.resolvePreset(elk.preset);
		Map<String, String?> options = <String, String?>{};
		options["elk.hierarchyHandling"] = "INCLUDE_CHILDREN";
		options["elk.algorithm"] = algorithm;
		options["elk.layered.nodePlacement.strategy"] = elk.nodePlacementStrategy ?? preset.placement;
		options["elk.layered.nodePlacement.bk.fixedAlignment"] = elk.nodePlacementAlignment ?? preset.alignment;
		options["elk.layered.mergeEdges"] = FlowchartElk.bool_(elk.mergeEdges);
		options["elk.direction"] = "DOWN";
		options["spacing.baseValue"] = "40";
		options["elk.layered.crossingMinimization.forceNodeModelOrder"] = FlowchartElk.bool_(elk.forceNodeModelOrder);
		options["elk.layered.considerModelOrder.strategy"] = elk.considerModelOrder;
		options["elk.layered.unnecessaryBendpoints"] = "true";
		options["elk.layered.cycleBreaking.strategy"] = elk.cycleBreakingStrategy ?? preset.cycleBreaking;
		options["elk.layered.layering.strategy"] = elk.layeringStrategy ?? preset.layering;
		double? t9837_p;
		options["elk.layered.layering.coffmanGraham.layerBound"] = ((t9837_p = elk.layeringLayerBound) != null) ? JsNumber.toString_(t9837_p!) : null;
		options["elk.layered.wrapping.multiEdge.improveCuts"] = "true";
		options["elk.layered.wrapping.multiEdge.improveWrappedEdges"] = "true";
		options["elk.layered.edgeRouting.selfLoopDistribution"] = "EQUALLY";
		options["elk.layered.mergeHierarchyEdges"] = "true";
		options["elk.spacing.portsSurrounding"] = "[top=12,left=12,bottom=12,right=12]";
		ElkGraphNode t9838_new = ElkGraphNode();
		t9838_new.id = "root";
		t9838_new.layoutOptions = options;
		t9838_new.children = <ElkGraphNode>[];
		return t9838_new;
	}

	static String? bool_(bool? value) {
		return (value != null) ? (value! ? "true" : "false") : null;
	}

	static String? parentOf(FlowNode node) {
		return ((node.parentId ?? "").isEmpty) ? null : node.parentId!;
	}

	static void addSubGraphs(List<FlowNode> nodes, ElkGraph graph) {
		List<FlowNode> t9839_l = nodes;
		int t9840_n = t9839_l.length;
		for (int t9841_i = 0; t9841_i < t9840_n; t9841_i++) {
			FlowNode subgraph = t9839_l[t9841_i];
			{
				if (!subgraph.isGroup) {
					continue;
				}
				List<FlowNode> t9842_l = nodes;
				int t9843_n = t9842_l.length;
				for (int t9844_i = 0; t9844_i < t9843_n; t9844_i++) {
					FlowNode node = t9842_l[t9844_i];
					{
						if (FlowchartElk.parentOf(node) == subgraph.id) {
							graph.parentById[node.id] = subgraph.id;
						}
					}
				}
			}
		}
	}

	static void addVertices(List<FlowNode> nodes, ElkGraphNode parent, ElkGraph graph, String? parentId) {
		List<FlowNode> t9845_l = nodes;
		int t9846_n = t9845_l.length;
		for (int t9847_i = 0; t9847_i < t9846_n; t9847_i++) {
			FlowNode node = t9845_l[t9847_i];
			{
				if (FlowchartElk.parentOf(node) != parentId) {
					continue;
				}
				ElkGraphNode child = ElkGraphNode();
				child.id = node.id;
				child.parent = parent.id;
				child.node = node;
				child.width = node.isGroup ? null : node.width;
				child.height = node.isGroup ? null : node.height;
				child.children = node.isGroup ? (<ElkGraphNode>[]) : null;
				Map<String, String?>? t9848_c;
				if ((!node.isGroup) && node.spreadPorts) {
					Map<String, String?> t9849_new = <String, String?>{};
					t9849_new["elk.portAlignment.default"] = "CENTER";
					t9848_c = t9849_new;
				} else {
					t9848_c = null;
				}
				child.layoutOptions = t9848_c;
				parent.children!.add(child);
				if (graph.nodes.containsKey(node.id)) {
					FlowchartElk.makeEngineId(child, nodes, graph);
				}
				graph.nodes[node.id] = child;
				if (node.isGroup) {
					FlowchartElk.addVertices(nodes, child, graph, node.id);
				}
			}
		}
	}

	static void makeEngineId(ElkGraphNode child, List<FlowNode> nodes, ElkGraph graph) {
		Map<ElkGraphNode, String> made = graph.madeEngineIds = graph.madeEngineIds ?? (<ElkGraphNode, String>{});
		for (int n = 2; ; n++) {
			String candidate = "${child.id}#${n.toString()}";
			if ((!nodes.any((FlowNode node) => node.id == candidate)) && (!made.containsValue(candidate))) {
				dictionaryAdd(made, child, candidate);
				return;
			}
		}
	}

	static void addEdges(List<FlowEdge> edges, Map<FlowEdge, String> texts, ElkGraph graph, String algorithm) {
		List<FlowEdge> t9850_l = edges;
		int t9851_n = t9850_l.length;
		for (int t9852_i = 0; t9852_i < t9851_n; t9852_i++) {
			FlowEdge edge = t9850_l[t9852_i];
			{
				ElkGraphEdge elkEdge = ElkGraphEdge();
				elkEdge.edge = edge;
				elkEdge.source = edge.start;
				elkEdge.target = edge.end;
				elkEdge.declared = graph.edges.length;
				elkEdge.labels.add(ElkGraphLabel(dictionaryGet<FlowEdge, String>(texts, edge), edge.width, edge.height, FlowchartElk.centerLabelOptions.cast<(String, String)>(), null));
				if (algorithm == "elk.layered") {
					List<(String, double, double)> t9853_l = edge.terminalLabelSizes;
					int t9854_n = t9853_l.length;
					for (int t9855_i = 0; t9855_i < t9854_n; t9855_i++) {
						(String, double, double) t9856_e = t9853_l[t9855_i];
						String label_1 = t9856_e.$1;
						double label_2 = t9856_e.$2;
						double label_3 = t9856_e.$3;
						{
							String key = label_1;
							bool atStart = key.startsWith("start");
							String marker = atStart ? edge.arrowTypeStart : edge.arrowTypeEnd;
							double pad = ((!((marker ?? "").isEmpty)) && (marker != "none")) ? 6.0 : 0.0;
							String? text = (key == "startLeft") ? edge.startLabelLeft : ((key == "startRight") ? edge.startLabelRight : ((key == "endLeft") ? edge.endLabelLeft : edge.endLabelRight));
							elkEdge.labels.add(ElkGraphLabel(FlowchartElk.labelText(text ?? ""), label_2 + (2.0 * pad), label_3 + (2.0 * pad), (atStart ? FlowchartElk.tailLabelOptions : FlowchartElk.headLabelOptions).cast<(String, String)>(), key));
						}
					}
				}
				graph.edges.add(elkEdge);
			}
		}
	}

	static bool paintsTitle(String? shape) {
		return !((shape == "noteGroup") || (shape == "divider"));
	}

	static void configureSubgraphNodes(List<FlowNode> nodes, ElkGraph graph, ElkConfig elk, String algorithm) {
		Set<String> parents = Set.of(<String>[...(graph.parentById.values)]);
		List<FlowNode> t9857_l = nodes;
		int t9858_n = t9857_l.length;
		for (int t9859_i = 0; t9859_i < t9858_n; t9859_i++) {
			FlowNode n = t9857_l[t9859_i];
			{
				List<ElkGraphNode?> node = List<ElkGraphNode?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, ElkGraphNode>(graph.nodes, n.id, node, null))) || (!parents.contains(node[0]!.id))) {
					continue;
				}
				FlowNode source = node[0]!.node!;
				(double, double) t9860_t = source.isGroup ? FlowchartElk.labelData(source) : (50.0, 50.0);
				double labelWidth = t9860_t.$1;
				double labelHeight = t9860_t.$2;
				node[0]!.labels.clear();
				node[0]!.labels.add(ElkGraphLabel(FlowchartElk.labelText(source.label), labelWidth, labelHeight, <(String, String)>[], null));
				node[0]!.layoutOptions = FlowchartElk.subgraphOptions(source, labelWidth, elk, algorithm);
				node[0]!.width = null;
				node[0]!.height = null;
			}
		}
	}

	static (double, double) labelData(FlowNode node) {
		FlowchartLabelBox? box = null;
		return ((box = node.labelBox) != null) ? (box!.width, math.max(0.0, box!.height - 2.0)) : (0.0, 0.0);
	}

	static Map<String, String?> subgraphOptions(FlowNode node, double labelWidth, ElkConfig elk, String algorithm) {
		FlowchartElkPreset preset = FlowchartElk.resolvePreset(elk.preset);
		Map<String, String?> options = <String, String?>{};
		if (FlowchartElk.paintsTitle(node.shape)) {
			options["nodeSize.constraints"] = "[MINIMUM_SIZE, NODE_LABELS]";
			options["nodeSize.minimum"] = "(${JsNumber.toString_(labelWidth + node.padding)}, 0)";
		}
		options["spacing.baseValue"] = "24";
		options["elk.layered.spacing.edgeNodeBetweenLayers"] = "30";
		options["elk.spacing.edgeEdge"] = "20";
		options["spacing.nodeNode"] = "50";
		options["elk.padding"] = "[top=24,left=24,bottom=24,right=24]";
		options["nodeLabels.placement"] = "[H_CENTER V_TOP, INSIDE]";
		options["elk.layered.mergeEdges"] = FlowchartElk.bool_(elk.mergeEdges);
		options["elk.layered.nodePlacement.bk.fixedAlignment"] = elk.nodePlacementAlignment ?? preset.alignment;
		options["elk.layered.nodePlacement.strategy"] = elk.nodePlacementStrategy ?? preset.containerPlacement;
		options["elk.layered.cycleBreaking.strategy"] = elk.cycleBreakingStrategy ?? preset.cycleBreaking;
		options["elk.layered.nodePlacement.networkSimplex.nodeFlexibility"] = "PORT_POSITION";
		options["elk.spacing.portsSurrounding"] = "[top=12,left=12,bottom=12,right=12]";
		String? container = null;
		if ((container = FlowchartElk.resolveContainerAlgorithm(node)) != null) {
			(double, double) t9864_t = FlowchartElk.labelData(node);
			double labelW = t9864_t.$1;
			double labelH = t9864_t.$2;
			double minWidth = labelW + (2.0 * node.padding);
			double padTop = labelH + 15.0;
			options["nodeSize.constraints"] = "[MINIMUM_SIZE, NODE_LABELS]";
			options["nodeSize.minimum"] = "(${JsNumber.toString_(minWidth)}, ${JsNumber.toString_(padTop + 15.0)})";
			options["elk.algorithm"] = container!;
			options["elk.hierarchyHandling"] = "SEPARATE_CHILDREN";
			options["elk.aspectRatio"] = "2.0";
			options["elk.contentAlignment"] = "H_CENTER V_TOP";
			options["elk.expandNodes"] = "true";
			options["elk.padding"] = FlowchartElk.containerPaddingValue(padTop, 15.0);
			if (container! == "elk.rectpacking") {
				double rectPadTop = labelH + 10.0;
				List<(String, String)?> t9865_a = FlowchartElk.RectpackingOptions;
				int t9866_o = 0;
				int t9867_n = FlowchartElk.RectpackingOptions.length;
				for (int t9868_i = 0; t9868_i < t9867_n; t9868_i++) {
					(String, String) option = t9865_a[t9866_o + t9868_i]!;
					{
						options[option.$1] = option.$2;
					}
				}
				options["elk.padding"] = FlowchartElk.containerPaddingValue(rectPadTop, 10.0);
				options["nodeSize.minimum"] = "(${JsNumber.toString_(minWidth)}, ${JsNumber.toString_(rectPadTop + 10.0)})";
			}
		} else if (!((node.dir ?? "").isEmpty)) {
			options["elk.algorithm"] = algorithm;
			options["elk.direction"] = FlowchartElk.elkDirection(node.dir!);
			options["elk.hierarchyHandling"] = "SEPARATE_CHILDREN";
		}
		return options;
	}

	static int containerAlgorithmOf(String? requested) {
		return (requested == null) ? 0 : ((ArrayIndexOf.indexOfStringArrayString(FlowchartElk.ContainerAlgorithms, requested!) + 1) & 0xFF);
	}

	static String? resolveContainerAlgorithm(FlowNode node) {
		return (node.containerAlgorithm == 0) ? null : FlowchartElk.ContainerAlgorithms[node.containerAlgorithm - 1]!;
	}

	static String containerPaddingValue(double top, double side) {
		return "[top=${JsNumber.toString_(top)},left=${JsNumber.toString_(side)},bottom=${JsNumber.toString_(side)},right=${JsNumber.toString_(side)}]";
	}

	static void configureCrossHierarchyEdges(ElkGraph graph) {
		List<ElkGraphEdge> t9869_l = graph.edges;
		int t9870_n = t9869_l.length;
		for (int t9871_i = 0; t9871_i < t9870_n; t9871_i++) {
			ElkGraphEdge edge = t9869_l[t9871_i];
			{
				List<ElkGraphNode?> source = List<ElkGraphNode?>.filled(1, null);
				List<ElkGraphNode?> target = List<ElkGraphNode?>.filled(1, null);
				if (((dictionaryTryGetValue<String, ElkGraphNode>(graph.nodes, edge.source, source, null)) && (dictionaryTryGetValue<String, ElkGraphNode>(graph.nodes, edge.target, target, null))) && (FlowchartElk.parentOf(source[0]!.node!) != FlowchartElk.parentOf(target[0]!.node!))) {
					String ancestor = FlowchartElk.commonAncestor(edge.source, edge.target, graph.parentById);
					FlowchartElk.setIncludeChildrenPolicy(graph, edge.source, ancestor);
					FlowchartElk.setIncludeChildrenPolicy(graph, edge.target, ancestor);
				}
			}
		}
	}

	static void setIncludeChildrenPolicy(ElkGraph graph, String nodeId, String ancestorId) {
		List<ElkGraphNode?> node = List<ElkGraphNode?>.filled(1, null);
		while (dictionaryTryGetValue<String, ElkGraphNode>(graph.nodes, nodeId, node, null)) {
			node[0]!.layoutOptions = node[0]!.layoutOptions ?? (<String, String?>{});
			FlowNode source = node[0]!.node!;
			if (((node[0]!.layoutOptions!["elk.hierarchyHandling"]) == "SEPARATE_CHILDREN") && (FlowchartElk.resolveContainerAlgorithm(source) != null)) {
				FlowchartElk.clearContainerAlgorithmOptions(node[0]!.layoutOptions!);
				if (FlowchartElk.paintsTitle(source.shape)) {
					node[0]!.layoutOptions!["nodeSize.constraints"] = "[MINIMUM_SIZE, NODE_LABELS]";
					node[0]!.layoutOptions!["nodeSize.minimum"] = "(${JsNumber.toString_(FlowchartElk.groupTitleLabelWidth(node[0]!) + source.padding)}, 0)";
				}
			}
			node[0]!.layoutOptions!["elk.hierarchyHandling"] = "INCLUDE_CHILDREN";
			String? parent = null;
			if ((node[0]!.id == ancestorId) || ((parent = FlowchartElk.parentOf(source)) == null)) {
				return;
			}
			nodeId = parent!;
		}
	}

	static void clearContainerAlgorithmOptions(Map<String, String?> options) {
		List<String?> t9873_a = FlowchartElk.ContainerAlgorithmOverrides;
		int t9874_o = 0;
		int t9875_n = FlowchartElk.ContainerAlgorithmOverrides.length;
		for (int t9876_i = 0; t9876_i < t9875_n; t9876_i++) {
			String key = t9873_a[t9874_o + t9876_i]!;
			{
				dictionaryRemove(options, key);
			}
		}
		options["spacing.baseValue"] = "24";
		options["spacing.nodeNode"] = "50";
	}

	static double groupTitleLabelWidth(ElkGraphNode node) {
		return node.node!.isGroup ? FlowchartElk.labelData(node.node!).$1 : ((node.labels.length > 0) ? node.labels[0].width : 0.0);
	}

	static String commonAncestor(String id1, String id2, Map<String, String> parentById) {
		if (id1 == id2) {
			String? parent = null;
			return (((parent = parentById[id1]) != null) && (parent!.length > 0)) ? parent! : "root";
		}
		Set<String> visited = <String>{};
		for (String? current = id1; !((current ?? "").isEmpty); current = parentById[current!]) {
			visited.add(current!);
			if (current! == id2) {
				return current!;
			}
		}
		for (String? current = id2; !((current ?? "").isEmpty); current = parentById[current!]) {
			if (visited.contains(current!)) {
				return current!;
			}
		}
		return "root";
	}

	static String childOnPath(String id, String ancestorId, Map<String, String> parentById) {
		String current = id;
		while (((parentById[current]) ?? "root") != ancestorId) {
			current = dictionaryGet<String, String>(parentById, current);
		}
		return current;
	}

	static void reverseSubgraphFeedbackEdges(ElkGraph graph) {
		List<ElkGraphEdge> edges = graph.edges;
		Map<String, String> parentById = graph.parentById;
		List<bool> flags = List<bool>.filled(edges.length, false);
		Map<String, List<(int, String, String, bool)>> levels = <String, List<(int, String, String, bool)>>{};
		List<String> levelOrder = <String>[];
		for (int index = 0; index < edges.length; index++) {
			String? source = edges[index].source;
			String? target = edges[index].target;
			if (source! == target!) {
				continue;
			}
			String ancestor = FlowchartElk.commonAncestor(source!, target!, parentById);
			if ((ancestor == source!) || (ancestor == target!)) {
				continue;
			}
			String from = FlowchartElk.childOnPath(source!, ancestor, parentById);
			String to = FlowchartElk.childOnPath(target!, ancestor, parentById);
			List<List<(int, String, String, bool)>?> level = List<List<(int, String, String, bool)>?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, List<(int, String, String, bool)>>(levels, ancestor, level, null))) {
				level[0] = <(int, String, String, bool)>[];
				dictionaryAdd(levels, ancestor, level[0]!);
				levelOrder.add(ancestor);
			}
			level[0]!.add((index, from, to, (from != source!) || (to != target!)));
		}
		List<String> t9879_l = levelOrder;
		int t9880_n = t9879_l.length;
		for (int t9881_i = 0; t9881_i < t9880_n; t9881_i++) {
			String name = t9879_l[t9881_i];
			{
				List<(int, String, String, bool)> level = dictionaryGet<String, List<(int, String, String, bool)>>(levels, name);
				Map<String, List<(int, String, String, bool)>> successors = <String, List<(int, String, String, bool)>>{};
				List<String> order = <String>[];
				Map<String, int> inDegree = <String, int>{};
				List<(int, String, String, bool)> t9882_l = level;
				int t9883_n = t9882_l.length;
				for (int t9884_i = 0; t9884_i < t9883_n; t9884_i++) {
					(int, String, String, bool) t9885_e = t9882_l[t9884_i];
					int edge_1 = t9885_e.$1;
					String edge_2 = t9885_e.$2;
					String edge_3 = t9885_e.$3;
					bool edge_4 = t9885_e.$4;
					{
						List<String?> t9886_a = <String?>[edge_2, edge_3];
						int t9887_o = 0;
						int t9888_n = t9886_a.length;
						for (int t9889_i = 0; t9889_i < t9888_n; t9889_i++) {
							String node = t9886_a[t9887_o + t9889_i]!;
							{
								if (!successors.containsKey(node)) {
									dictionaryAdd(successors, node, <(int, String, String, bool)>[]);
									order.add(node);
									dictionaryAdd(inDegree, node, 0);
								}
							}
						}
						(dictionaryGet<String, List<(int, String, String, bool)>>(successors, edge_2)).add((edge_1, edge_2, edge_3, edge_4));
						inDegree[edge_3] = (dictionaryGet<String, int>(inDegree, edge_3)) + 1;
					}
				}
				int OnStack = 1;
				int Done = 2;
				Map<String, int> state = <String, int>{};
				List<String> roots = <String>[];
				List<String> t9890_l = order;
				int t9891_n = t9890_l.length;
				for (int t9892_i = 0; t9892_i < t9891_n; t9892_i++) {
					String node = t9890_l[t9892_i];
					{
						if ((dictionaryGet<String, int>(inDegree, node)) == 0) {
							roots.add(node);
						}
					}
				}
				listAddRange(roots, order);
				List<String> t9893_l = roots;
				int t9894_n = t9893_l.length;
				for (int t9895_i = 0; t9895_i < t9894_n; t9895_i++) {
					String root = t9893_l[t9895_i];
					{
						if (state.containsKey(root)) {
							continue;
						}
						state[root] = 1;
						List<(String, int)> stack_ = <(String, int)>[(root, 0)];
						while (stack_.length > 0) {
							(String, int) t9896_t = stack_[stack_.length - 1];
							String? node = t9896_t.$1;
							int next = t9896_t.$2;
							List<(int, String, String, bool)> outgoing = dictionaryGet<String, List<(int, String, String, bool)>>(successors, node!);
							if (next >= outgoing.length) {
								state[node!] = 2;
								stack_.removeAt(stack_.length - 1);
								continue;
							}
							stack_[stack_.length - 1] = (node!, next + 1);
							(int, String, String, bool) t9897_t = outgoing[next];
							int edge_1 = t9897_t.$1;
							String edge_2 = t9897_t.$2;
							String edge_3 = t9897_t.$3;
							bool edge_4 = t9897_t.$4;
							Int32List seen = Int32List(1);
							if (!(dictionaryTryGetValue<String, int>(state, edge_3, seen, 0))) {
								state[edge_3] = 1;
								stack_.add((edge_3, 0));
							} else if (seen[0] == 1) {
								flags[edge_1] = edge_4;
							}
						}
					}
				}
			}
		}
		for (int index = 0; index < edges.length; index++) {
			if (flags[index]) {
				ElkGraphEdge edge = edges[index];
				String t9898_d = edge.target;
				String t9899_d = edge.source;
				edge.source = t9898_d;
				edge.target = t9899_d;
				edge.layoutReversed = true;
			}
		}
	}

	static bool isInside(String id, String ancestorId, Map<String, String> parentById) {
		for (String? current = parentById[id]; current != null; current = parentById[current!]) {
			if (current! == ancestorId) {
				return true;
			}
		}
		return false;
	}

	static void orderEdgesByNesting(ElkGraph graph) {
		List<ElkGraphEdge> edges = graph.edges;
		Map<String, String> parentById = graph.parentById;
		List<int> order = <int>[];
		for (int index = 0; index < edges.length; index++) {
			order.add(index);
		}
		for (int index = 0; index < edges.length; index++) {
			String? source = edges[index].source;
			String? target = edges[index].target;
			int from = order.indexOf(index);
			int to = -1;
			for (int position = 0; position < from; position++) {
				ElkGraphEdge earlier = edges[order[position]];
				if (((earlier.target == target!) && FlowchartElk.isInside(source!, earlier.source, parentById)) || ((earlier.source == source!) && FlowchartElk.isInside(target!, earlier.target, parentById))) {
					to = position;
					break;
				}
			}
			if (to != (-1)) {
				order.removeAt(from);
				order.insert(to, index);
			}
		}
		List<ElkGraphEdge> ordered = <ElkGraphEdge>[];
		List<int> t9900_l = order;
		int t9901_n = t9900_l.length;
		for (int t9902_i = 0; t9902_i < t9901_n; t9902_i++) {
			int index = t9900_l[t9902_i];
			{
				ordered.add(edges[index]);
			}
		}
		graph.edges = ordered;
	}

	static void applyCyclicEntryConstraint(List<FlowNode> nodes, List<FlowEdge> edges, ElkGraph graph) {
		List<String> t9903_l = FlowchartElk.cyclicEntryNodes(nodes, edges);
		int t9904_n = t9903_l.length;
		for (int t9905_i = 0; t9905_i < t9904_n; t9905_i++) {
			String id = t9903_l[t9905_i];
			{
				List<ElkGraphNode?> node = List<ElkGraphNode?>.filled(1, null);
				if (dictionaryTryGetValue<String, ElkGraphNode>(graph.nodes, id, node, null)) {
					node[0]!.layoutOptions = node[0]!.layoutOptions ?? (<String, String?>{});
					node[0]!.layoutOptions!["elk.layered.layering.layerConstraint"] = "FIRST";
				}
			}
		}
	}

	static List<String> cyclicEntryNodes(List<FlowNode> nodes, List<FlowEdge> edges) {
		List<String> entries = <String>[];
		List<List<String>> groups = <List<String>>[];
		Map<String, List<String>> groupOf = <String, List<String>>{};
		List<FlowNode> t9906_l = nodes;
		int t9907_n = t9906_l.length;
		for (int t9908_i = 0; t9908_i < t9907_n; t9908_i++) {
			FlowNode node = t9906_l[t9908_i];
			{
				String key = FlowchartElk.parentOf(node) ?? "\u0000";
				List<List<String>?> group = List<List<String>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<String>>(groupOf, key, group, null))) {
					group[0] = <String>[];
					dictionaryAdd(groupOf, key, group[0]!);
					groups.add(group[0]!);
				}
				group[0]!.add(node.id);
			}
		}
		List<List<String>> t9909_l = groups;
		int t9910_n = t9909_l.length;
		for (int t9911_i = 0; t9911_i < t9910_n; t9911_i++) {
			List<String> ids = t9909_l[t9911_i];
			{
				Set<String> idSet = Set.of(ids);
				Map<String, int> inDegree = <String, int>{};
				List<String> t9912_l = ids;
				int t9913_n = t9912_l.length;
				for (int t9914_i = 0; t9914_i < t9913_n; t9914_i++) {
					String id = t9912_l[t9914_i];
					{
						dictionaryTryAdd(inDegree, id, 0);
					}
				}
				Map<String, List<String>> neighbors = <String, List<String>>{};
				for (final String id in inDegree.keys) {
					{
						dictionaryAdd(neighbors, id, <String>[]);
					}
				}
				List<(String, String)> internalEdges = <(String, String)>[];
				List<FlowEdge> t9915_l = edges;
				int t9916_n = t9915_l.length;
				for (int t9917_i = 0; t9917_i < t9916_n; t9917_i++) {
					FlowEdge edge = t9915_l[t9917_i];
					{
						String? source = edge.start;
						String? target = edge.end;
						if (((((source!.length == 0) || (target!.length == 0)) || (source! == target!)) || (!idSet.contains(source!))) || (!idSet.contains(target!))) {
							continue;
						}
						inDegree[target!] = (dictionaryGet<String, int>(inDegree, target!)) + 1;
						(dictionaryGet<String, List<String>>(neighbors, source!)).add(target!);
						(dictionaryGet<String, List<String>>(neighbors, target!)).add(source!);
						internalEdges.add((source!, target!));
					}
				}
				Map<String, int> component = <String, int>{};
				int componentCount = 0;
				List<String> t9918_l = ids;
				int t9919_n = t9918_l.length;
				for (int t9920_i = 0; t9920_i < t9919_n; t9920_i++) {
					String id = t9918_l[t9920_i];
					{
						if (component.containsKey(id)) {
							continue;
						}
						Stack<String> stack_ = Stack<String>();
						stack_.push(id);
						component[id] = componentCount;
						while (stack_.count > 0) {
							List<String> t9921_l = dictionaryGet<String, List<String>>(neighbors, stack_.pop());
							int t9922_n = t9921_l.length;
							for (int t9923_i = 0; t9923_i < t9922_n; t9923_i++) {
								String next = t9921_l[t9923_i];
								{
									if (dictionaryTryAdd(component, next, componentCount)) {
										stack_.push(next);
									}
								}
							}
						}
						componentCount++;
					}
				}
				List<bool> hasSource = List<bool>.filled(componentCount, false);
				List<String> t9924_l = ids;
				int t9925_n = t9924_l.length;
				for (int t9926_i = 0; t9926_i < t9925_n; t9926_i++) {
					String id = t9924_l[t9926_i];
					{
						if ((dictionaryGet<String, int>(inDegree, id)) == 0) {
							hasSource[dictionaryGet<String, int>(component, id)] = true;
						}
					}
				}
				if (hasSource.every((bool has) => has)) {
					continue;
				}
				Map<String, List<String>> forward = <String, List<String>>{};
				Map<String, int> residual = <String, int>{};
				for (final String id in inDegree.keys) {
					{
						dictionaryAdd(forward, id, <String>[]);
						dictionaryAdd(residual, id, 0);
					}
				}
				List<(String, String)> t9927_l = internalEdges;
				int t9928_n = t9927_l.length;
				for (int t9929_i = 0; t9929_i < t9928_n; t9929_i++) {
					(String, String) t9930_e = t9927_l[t9929_i];
					String source = t9930_e.$1;
					String target = t9930_e.$2;
					{
						if (FlowchartElk.reaches(forward, target!, source!)) {
							continue;
						}
						(dictionaryGet<String, List<String>>(forward, source!)).add(target!);
						residual[target!] = (dictionaryGet<String, int>(residual, target!)) + 1;
					}
				}
				List<bool> nominated = List<bool>.filled(componentCount, false);
				List<String> t9931_l = ids;
				int t9932_n = t9931_l.length;
				for (int t9933_i = 0; t9933_i < t9932_n; t9933_i++) {
					String id = t9931_l[t9933_i];
					{
						int c = dictionaryGet<String, int>(component, id);
						if (((!hasSource[c]) && (!nominated[c])) && ((dictionaryGet<String, int>(residual, id)) == 0)) {
							entries.add(id);
							nominated[c] = true;
						}
					}
				}
			}
		}
		List<String> distinct = <String>[];
		Set<String> seen = <String>{};
		List<String> t9934_l = entries;
		int t9935_n = t9934_l.length;
		for (int t9936_i = 0; t9936_i < t9935_n; t9936_i++) {
			String entry = t9934_l[t9936_i];
			{
				if (seen.add(entry)) {
					distinct.add(entry);
				}
			}
		}
		return distinct;
	}

	static bool reaches(Map<String, List<String>> forward, String from, String to) {
		Set<String> seen = <String>{from};
		Stack<String> stack_ = Stack<String>();
		stack_.push(from);
		while (stack_.count > 0) {
			String current = stack_.pop();
			if (current == to) {
				return true;
			}
			List<String> t9937_l = dictionaryGet<String, List<String>>(forward, current);
			int t9938_n = t9937_l.length;
			for (int t9939_i = 0; t9939_i < t9938_n; t9939_i++) {
				String next = t9937_l[t9939_i];
				{
					if (seen.add(next)) {
						stack_.push(next);
					}
				}
			}
		}
		return false;
	}

	static List<String?> buildSpacingKeys() {
		return <String?>["spacing.nodeNode", "elk.spacing.edgeEdge", "elk.layered.spacing.edgeNodeBetweenLayers"];
	}

	static ElkResult layOut(IElkLayoutEngine engine, ElkGraph graph, DagreScratch? scratch, LayoutCheck? check, Checkpoint checkpoint, double spacing) {
		if (engine == null) {
			throw ArgumentError("ArgumentNullException: engine");
		}
		ElkNode elk = FlowchartElk.engineGraph(graph, spacing);
		try {
			IElkScratchLayoutEngine? own = null;
			if ((own = engine is IElkScratchLayoutEngine ? engine as IElkScratchLayoutEngine : null) != null) {
				own!.layoutElkNodeDagreScratchLayoutCheck(elk, scratch, check);
			} else {
				FlowchartElk.callWithDeadline(checkpoint, (CancellationToken token) => engine.layoutElkNodeCancellationToken(elk, token));
			}
		} catch (t9940_e) {
			if (t9940_e is ElkLayoutException) {
				ElkLayoutException e = t9940_e;
				throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, e.message, 0, 0));
			} else {
				rethrow;
			}
		}
		return ElkResult.from(elk);
	}

	static ElkNode engineGraph(ElkGraph graph, double spacing) {
		if (graph == null) {
			throw ArgumentError("ArgumentNullException: graph");
		}
		ElkNode root = FlowchartElk.engineNode(graph, graph.root, spacing);
		List<ElkEdge?> edges = List<ElkEdge?>.filled(graph.edges.length, null);
		for (int i = 0; i < edges.length; i++) {
			ElkGraphEdge edge = graph.edges[i];
			ElkEdge engineEdge = ElkEdge();
			engineEdge.id = edge.id;
			engineEdge.sources = <String>[edge.source];
			engineEdge.targets = <String>[edge.target];
			engineEdge.labels = FlowchartElk.engineLabels(edge.labels)?.cast<ElkLabel>();
			edges[i] = engineEdge;
		}
		root.edges = edges.cast<ElkEdge>();
		return root;
	}

	static ElkNode engineNode(ElkGraph elk, ElkGraphNode node, double spacing) {
		List<ElkGraphNode>? kids = node.children;
		ElkNode engine = ElkNode();
		engine.id = elk.engineId(node);
		engine.width = node.width;
		engine.height = node.height;
		engine.layoutOptions = FlowchartElk.engineOptions(node.layoutOptions, ((node.parent == null) || ((kids != null) && (kids!.length > 0))) ? spacing : 1.0);
		engine.labels = FlowchartElk.engineLabels(node.labels)?.cast<ElkLabel>();
		node.engine = engine;
		if ((kids != null) && (kids!.length > 0)) {
			List<ElkNode?> children = List<ElkNode?>.filled(kids!.length, null);
			for (int i = 0; i < children.length; i++) {
				children[i] = FlowchartElk.engineNode(elk, kids![i], spacing);
			}
			engine.children = children.cast<ElkNode>();
		}
		return engine;
	}

	static Map<String, String>? engineOptions(Map<String, String?>? options, double spacing) {
		if (spacing == 1.0) {
			if (!((options != null) && (options!.length > 0))) {
				return null;
			}
			for (final MapEntry(value: value) in options!.entries) {
				{
					if (value == null) {
						return FlowchartElkElkOptions(List.of(<(String, String?)>[...(dictionaryPairs<String, String?>(options!))]));
					}
				}
			}
			return options!.cast<String, String>();
		}
		Map<String, String> engine = <String, String>{};
		if (options != null) {
			for (final MapEntry(key: key, value: value) in options!.entries) {
				{
					if (value != null) {
						engine[key] = value!;
					}
				}
			}
		}
		engine["spacing.baseValue"] = FlowchartElk.format((FlowchartElk.number(engine["spacing.baseValue"]) ?? 20.0) * spacing);
		List<String?> t9946_a = FlowchartElk.SpacingKeys;
		int t9947_o = 0;
		int t9948_n = FlowchartElk.SpacingKeys.length;
		for (int t9949_i = 0; t9949_i < t9948_n; t9949_i++) {
			String key = t9946_a[t9947_o + t9949_i]!;
			{
				double? t9950_p;
				if ((t9950_p = FlowchartElk.number(engine[key])) != null) {
					engine[key] = FlowchartElk.format(t9950_p! * spacing);
				}
			}
		}
		return engine;
	}

	static List<ElkLabel?>? engineLabels(List<ElkGraphLabel> labels) {
		if (labels.length == 0) {
			return null;
		}
		List<ElkLabel?> engine = List<ElkLabel?>.filled(labels.length, null);
		for (int i = 0; i < engine.length; i++) {
			ElkGraphLabel label = labels[i];
			ElkLabel engineLabel = ElkLabel();
			engineLabel.text = label.text;
			engineLabel.width = label.width;
			engineLabel.height = label.height;
			engineLabel.layoutOptions = FlowchartElk.labelOptions(label.layoutOptions);
			engine[i] = engineLabel;
		}
		return engine;
	}

	static FlowchartElkElkOptions? labelOptions(List<(String, String)> options) {
		return (options.length == 0) ? null : ((identical(options, FlowchartElkElkOptions.CenterLabel)) ? FlowchartElkElkOptions.Center : ((identical(options, FlowchartElkElkOptions.TailLabel)) ? FlowchartElkElkOptions.Tail : ((identical(options, FlowchartElkElkOptions.HeadLabel)) ? FlowchartElkElkOptions.Head : (FlowchartElkElkOptions(options)))));
	}

	static String format(double value) {
		return DoubleToString.format(value);
	}

	static String? option(Map<String, String?>? options, String key) {
		List<String?> value = List<String?>.filled(1, null);
		return ((options != null) && (dictionaryTryGetValue<String, String?>(options!, key, value, null))) ? value[0] : null;
	}

	static double? number(String? value) {
		Float64List number = Float64List(1);
		bool t9955_b = value != null;
		if (t9955_b) {
			Uint16List t9951_a = chars(value!);
			int t9952_p = CharSpan.trimCharSpan(t9951_a, 0, value!.length);
			int t9953_o = t9952_p ~/ 67108864;
			int t9954_n = t9952_p % 67108864;
			t9955_b = doubleTryParseSpan(t9951_a, t9953_o, t9954_n, 167, number);
		}
		return t9955_b ? number[0] : null;
	}

	FlowchartDrawing layOutWith(ILayoutEngine engine, List<FlowNode> nodes, List<FlowEdge> edges, String direction, double nodeSpacing, double rankSpacing, FlowchartDagre painter, DiagramRenderContext context) {
		if (GraphDrawing.edgeClimbsParentCycle(nodes, edges)) {
			throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "A group holds itself, so the layout ${engine.name} cannot lay out the diagram.", 0, 0));
		}
		ElkGraph graph = this.input(nodes, edges, direction, context.config, "elk.layered");
		List<int>? closed = (engine is DreadLevelsEngine) ? (<int>[]) : null;
		(LayoutGraph, Map<String, int>) t9956_t = FlowchartElk.hostGraph(graph, direction, nodeSpacing, rankSpacing, closed);
		LayoutGraph? host = t9956_t.$1;
		Map<String, int>? groups = t9956_t.$2;
		int nodeCount = host!.nodes.length;
		int groupCount = host!.groups.length;
		ResourceGuard.nodesAfterLayout((nodeCount + groupCount) + 1, context.limits);
		FlowchartElk.call(engine, host!, context, closed);
		return FlowchartElk.drawPlaced(graph, FlowchartElk.hostResult(engine.name, graph, host!, groups!, nodeCount, groupCount), painter);
	}

	static void call(ILayoutEngine engine, LayoutGraph graph, DiagramRenderContext context, List<int>? closed) {
		Checkpoint checkpoint = context.checkpoint;
		checkpoint.check(0, 0);
		if (engine is DreadLevelsEngine) {
			FlowchartElk.callLevels(engine as DreadLevelsEngine, graph, context.config.dread, closed, checkpoint);
		} else if ((engine is DreadLayoutEngine) && (!(identical(context.config.dread, DreadConfig.default_)))) {
			FlowchartElk.callDread(engine as DreadLayoutEngine, graph, (context.scratch == null) ? null : context.scratch!.dagre, context.config.dread, checkpoint);
		} else {
			DreadLayoutEngine? dread = null;
			if ((dread = engine is DreadLayoutEngine ? engine as DreadLayoutEngine : null) != null) {
				DagreScratch? pool = (context.scratch == null) ? null : context.scratch!.dagre;
				FlowchartElk.callWithDeadline(checkpoint, (CancellationToken token) => dread!.layoutLayoutGraphDagreScratchCancellationToken(graph, pool, token));
			} else {
				FlowchartElk.callWithDeadline(checkpoint, (CancellationToken token) => engine.layoutLayoutGraphCancellationToken(graph, token));
			}
		}
		checkpoint.check(0, 0);
	}

	static void callDread(DreadLayoutEngine engine, LayoutGraph graph, DagreScratch? pool, DreadConfig dread, Checkpoint checkpoint) {
		FlowchartElk.callWithDeadline(checkpoint, (CancellationToken token) => engine.layoutLayoutGraphDagreScratchDreadConfigCancellationToken(graph, pool, dread, token));
	}

	static void callLevels(DreadLevelsEngine engine, LayoutGraph graph, DreadConfig dread, List<int>? closed, Checkpoint checkpoint) {
		FlowchartElk.callWithDeadline(checkpoint, (CancellationToken token) => engine.layoutLayoutGraphDreadConfigIReadOnlyListCancellationToken(graph, dread, closed, token));
	}

	static void callWithDeadline(Checkpoint checkpoint, void Function(CancellationToken) call) {
		CancellationTokenSource? deadline = checkpoint.deadlineSource();
		try {
			try {
				call((deadline == null) ? checkpoint.cancellationToken : deadline!.token);
			} catch (t9957_e) {
				if (t9957_e is OperationCanceledException) {
					if (((deadline != null) && (deadline!.isCancellationRequested == true)) && (!checkpoint.cancellationToken.isCancellationRequested)) {
						checkpoint.throwDeadline();
					}
					rethrow;
				} else {
					rethrow;
				}
			}
		} finally {
			if (deadline != null) {
				deadline!.dispose();
			}
		}
	}

	static (LayoutGraph, Map<String, int>) hostGraph(ElkGraph graph, String direction, double nodeSpacing, double rankSpacing, List<int>? closed) {
		LayoutGraph host = LayoutGraph();
		host.direction = FlowchartElk.hostDirection(direction);
		host.nodeSpacing = nodeSpacing;
		host.rankSpacing = rankSpacing;
		Map<String, int> nodes = <String, int>{};
		Map<String, int> groups = <String, int>{};
		FlowchartElk.addHostChildren(graph, graph.root, -1, host, nodes, groups, closed);
		for (int i = 0; i < graph.layoutNodes.length; i++) {
			FlowNode node = graph.layoutNodes[i];
			Int32List index = Int32List(1);
			if (((!node.isGroup) && (dictionaryTryGetValue<String, int>(nodes, node.id, index, 0))) && (host.nodes[index[0]].declared < 0)) {
				host.nodes[index[0]].declared = (node.declared >= 0) ? node.declared : i;
			}
		}
		List<ElkGraphEdge> t9960_l = graph.edges;
		int t9961_n = t9960_l.length;
		for (int t9962_i = 0; t9962_i < t9961_n; t9962_i++) {
			ElkGraphEdge edge = t9960_l[t9962_i];
			{
				(String, String) t9963_t = edge.layoutReversed ? (edge.target, edge.source) : (edge.source, edge.target);
				String? start = t9963_t.$1;
				String? end = t9963_t.$2;
				List<LayoutLabel> labels = <LayoutLabel>[];
				List<ElkGraphLabel> t9964_l = edge.labels;
				int t9965_n = t9964_l.length;
				for (int t9966_i = 0; t9966_i < t9965_n; t9966_i++) {
					ElkGraphLabel label = t9964_l[t9966_i];
					{
						LayoutLabel t9967_new = LayoutLabel();
						t9967_new.placement = FlowchartElk.hostPlacement(label);
						t9967_new.width = label.width;
						t9967_new.height = label.height;
						labels.add(t9967_new);
					}
				}
				LayoutEdge t9968_new = LayoutEdge();
				t9968_new.id = edge.id;
				t9968_new.source = dictionaryGetValueOrDefault<String, int>(nodes, start!, -1);
				t9968_new.target = dictionaryGetValueOrDefault<String, int>(nodes, end!, -1);
				t9968_new.sourceGroup = dictionaryGetValueOrDefault<String, int>(groups, start!, -1);
				t9968_new.targetGroup = dictionaryGetValueOrDefault<String, int>(groups, end!, -1);
				t9968_new.minLength = edge.edge.minLen;
				t9968_new.invisible = edge.edge.stroke == 3;
				t9968_new.line = FlowchartElk.hostLine(edge.edge);
				t9968_new.sourceMarker = MarkerLengths.of(edge.edge.arrowTypeStart);
				t9968_new.targetMarker = MarkerLengths.of(edge.edge.arrowTypeEnd);
				t9968_new.labels = labels;
				t9968_new.declared = edge.declared;
				host.edges.add(t9968_new);
			}
		}
		return (host, groups);
	}

	static int hostLine(FlowEdge edge) {
		int t9969_s;
		return ((t9969_s = edge.stroke) == 3) ? 4 : ((edge.pattern == "dashed") ? 3 : (((edge.pattern == "dotted") || (edge.stroke == 2)) ? 2 : ((t9969_s == 1) ? 1 : 0)));
	}

	static void addHostChildren(ElkGraph graph, ElkGraphNode parent, int group, LayoutGraph host, Map<String, int> nodes, Map<String, int> groups, List<int>? closed) {
		int firstRank = -1;
		List<ElkGraphNode> t9970_l = parent.children ?? (<ElkGraphNode>[]);
		int t9971_n = t9970_l.length;
		for (int t9972_i = 0; t9972_i < t9971_n; t9972_i++) {
			ElkGraphNode child = t9970_l[t9972_i];
			{
				FlowNode node = child.node!;
				if (node.isGroup) {
					(double, double) t9973_t = FlowchartElk.paintsTitle(node.shape) ? FlowchartElk.labelData(node) : (0.0, 0.0);
					double labelWidth = t9973_t.$1;
					double labelHeight = t9973_t.$2;
					int index = host.groups.length;
					LayoutGroup t9974_new = LayoutGroup();
					t9974_new.id = graph.engineId(child);
					t9974_new.group = group;
					t9974_new.labelWidth = labelWidth;
					t9974_new.labelHeight = labelHeight;
					t9974_new.padding = 24.0;
					t9974_new.direction = ((node.dir ?? "").isEmpty) ? null : FlowchartElk.hostDirection(node.dir!);
					host.groups.add(t9974_new);
					if (!nodes.containsKey(child.id)) {
						dictionaryTryAdd(groups, child.id, index);
					}
					if (group >= 0) {
						host.groups[group].groups.add(index);
					}
					FlowchartElk.addHostChildren(graph, child, index, host, nodes, groups, closed);
				} else {
					int index = host.nodes.length;
					LayoutNode t9975_new = LayoutNode();
					t9975_new.id = graph.engineId(child);
					t9975_new.width = child.width ?? 0.0;
					t9975_new.height = child.height ?? 0.0;
					t9975_new.group = group;
					t9975_new.outline = FlowchartElk.outline(node)?.cast<LayoutPoint>();
					host.nodes.add(t9975_new);
					if ((closed != null) && (node.shape == "collapsedGroup")) {
						closed!.add(index);
					}
					if (!groups.containsKey(child.id)) {
						dictionaryTryAdd(nodes, child.id, index);
					}
					if (group >= 0) {
						host.groups[group].nodes.add(index);
					}
					if (FlowchartElk.option(child.layoutOptions, "elk.layered.layering.layerConstraint") == "FIRST") {
						if (firstRank >= 0) {
							host.sameRank.add(LayoutNodePair.ofIntInt(firstRank, index));
						}
						firstRank = index;
					}
				}
			}
		}
	}

	static List<LayoutPoint?>? outline(FlowNode node) {
		ShapeGeometry? geometry = null;
		if (((geometry = node.geometry) == null) || (identical(geometry!.intersect, ShapeIntersect.rect))) {
			return null;
		}
		double reach = (geometry!.width + geometry!.height) + 1.0;
		List<LayoutPoint?> points = List<LayoutPoint?>.filled(24, null);
		for (int i = 0; i < points.length; i++) {
			double angle = (6.283185307179586 * (i.toDouble())) / (points.length.toDouble());
			ShapePoint point = geometry!.intersectFrom(ShapePoint.ofDoubleDouble(0.0, 0.0), ShapePoint.ofDoubleDouble(reach * JsMath.cos(angle), reach * JsMath.sin(angle)));
			if ((!point.x.isFinite) || (!point.y.isFinite)) {
				return null;
			}
			points[i] = LayoutPoint.ofDoubleDouble(point.x, point.y);
		}
		return points;
	}

	static int hostDirection(String direction) {
		return (direction == "BT") ? 1 : ((direction == "LR") ? 2 : ((direction == "RL") ? 3 : 0));
	}

	static int hostPlacement(ElkGraphLabel label) {
		List<(String, String)> t9977_l = label.layoutOptions;
		int t9978_n = t9977_l.length;
		for (int t9979_i = 0; t9979_i < t9978_n; t9979_i++) {
			(String, String) option = t9977_l[t9979_i];
			{
				if (option.$1 == "edgeLabels.placement") {
					String t9980_s;
					return ((t9980_s = option.$2) == "HEAD") ? 1 : ((t9980_s == "TAIL") ? 2 : 0);
				}
			}
		}
		return 0;
	}

	static ElkResult hostResult(String name, ElkGraph graph, LayoutGraph host, Map<String, int> groups, int nodeCount, int groupCount) {
		if (((host.nodes.length != nodeCount) || (host.groups.length != groupCount)) || (host.edges.length != graph.edges.length)) {
			throw StateError("The layout engine ${name} added or removed nodes, groups or edges of the graph.");
		}
		FlowchartElk.finite(name, host.width, host.height, "the graph's size");
		List<ElkPoint?> corners = List<ElkPoint?>.filled(host.groups.length, null);
		for (int i = 0; i < corners.length; i++) {
			LayoutGroup group = host.groups[i];
			FlowchartElk.finite(name, group.x, group.y, "the group ${group.id}");
			FlowchartElk.finite(name, group.width, group.height, "the group ${group.id}");
			corners[i] = ElkPoint.ofDoubleDouble(group.x - (group.width / 2.0), group.y - (group.height / 2.0));
		}
		Map<String, ElkResultBox> boxes = <String, ElkResultBox>{};
		boxes["root"] = ElkResultBox.ofDoubleDoubleDoubleDouble(0.0, 0.0, host.width, host.height);
		for (int i = 0; i < corners.length; i++) {
			LayoutGroup group = host.groups[i];
			ElkPoint parent = (group.group >= 0) ? corners[group.group]! : (ElkPoint());
			boxes[group.id] = ElkResultBox.ofDoubleDoubleDoubleDouble(corners[i]!.x - parent.x, corners[i]!.y - parent.y, group.width, group.height);
		}
		List<LayoutNode> t9981_l = host.nodes;
		int t9982_n = t9981_l.length;
		for (int t9983_i = 0; t9983_i < t9982_n; t9983_i++) {
			LayoutNode node = t9981_l[t9983_i];
			{
				FlowchartElk.finite(name, node.x, node.y, "the node ${node.id}");
				ElkPoint parent = (node.group >= 0) ? corners[node.group]! : (ElkPoint());
				boxes[node.id] = ElkResultBox.ofDoubleDoubleDoubleDouble((node.x - (node.width / 2.0)) - parent.x, (node.y - (node.height / 2.0)) - parent.y, node.width, node.height);
			}
		}
		Map<String, ElkResultRoute> routes = <String, ElkResultRoute>{};
		for (int i = 0; i < graph.edges.length; i++) {
			ElkGraphEdge elk = graph.edges[i];
			LayoutEdge edge = host.edges[i];
			String container = FlowchartElk.commonAncestor(elk.edge.start, elk.edge.end, graph.parentById);
			Int32List index = Int32List(1);
			ElkPoint origin = (dictionaryTryGetValue<String, int>(groups, container, index, 0)) ? corners[index[0]]! : (ElkPoint());
			List<LayoutPoint> t9984_l = edge.points;
			int t9985_n = t9984_l.length;
			for (int t9986_i = 0; t9986_i < t9985_n; t9986_i++) {
				LayoutPoint point = t9984_l[t9986_i];
				{
					FlowchartElk.finite(name, point.x, point.y, "the edge ${edge.id}");
				}
			}
			int first = 0;
			int last = edge.points.length - 1;
			(double, double, double, double) t9987_t = FlowchartElk.endBox(host, edge.source, edge.sourceGroup);
			double source_1 = t9987_t.$1;
			double source_2 = t9987_t.$2;
			double source_3 = t9987_t.$3;
			double source_4 = t9987_t.$4;
			(double, double, double, double) t9988_t = FlowchartElk.endBox(host, edge.target, edge.targetGroup);
			double target_1 = t9988_t.$1;
			double target_2 = t9988_t.$2;
			double target_3 = t9988_t.$3;
			double target_4 = t9988_t.$4;
			while ((first <= last) && FlowchartElk.inside((source_1, source_2, source_3, source_4), edge.points[first])) {
				first++;
			}
			while ((last >= first) && FlowchartElk.inside((target_1, target_2, target_3, target_4), edge.points[last])) {
				last--;
			}
			List<ElkPoint?> points = List<ElkPoint?>.filled((last - first) + 1, null);
			for (int j = 0; j < points.length; j++) {
				LayoutPoint point = edge.points[first + j];
				points[j] = ElkPoint.ofDoubleDouble(point.x - origin.x, point.y - origin.y);
			}
			if (elk.layoutReversed) {
				listReverse(points.cast<ElkPoint>());
			}
			List<ElkResultBox?> labels = List<ElkResultBox?>.filled(edge.labels.length, null);
			for (int j = 0; j < labels.length; j++) {
				LayoutLabel label = edge.labels[j];
				FlowchartElk.finite(name, label.x, label.y, "a label of the edge ${edge.id}");
				labels[j] = ElkResultBox.ofDoubleDoubleDoubleDouble((label.x - (label.width / 2.0)) - origin.x, (label.y - (label.height / 2.0)) - origin.y, label.width, label.height);
			}
			routes[elk.id] = ElkResultRoute(container, points.cast<ElkPoint>(), labels.cast<ElkResultBox>());
		}
		return ElkResult(boxes, routes);
	}

	static (double, double, double, double) endBox(LayoutGraph host, int node, int group) {
		if ((node >= 0) && (node < host.nodes.length)) {
			LayoutNode end = host.nodes[node];
			return (end.x, end.y, end.width, end.height);
		}
		if ((group >= 0) && (group < host.groups.length)) {
			LayoutGroup end = host.groups[group];
			return (end.x, end.y, end.width, end.height);
		}
		return (0.0, 0.0, 0.0, 0.0);
	}

	static bool inside((double, double, double, double) box, LayoutPoint point) {
		return ((point.x - box.$1).abs() < ((box.$3 / 2.0) - 0.5)) && ((point.y - box.$2).abs() < ((box.$4 / 2.0) - 0.5));
	}

	static void finite(String name, double x, double y, String what) {
		if ((!x.isFinite) || (!y.isFinite)) {
			throw StateError("The layout engine ${name} gave ${what} a value that is not finite.");
		}
	}

	static FlowchartDrawing draw(ElkGraph graph, ElkResult result, FlowchartDagre painter, MermaidConfig config) {
		FlowchartElk.applyLayoutResult(graph, result, config.elk.straightenEdges ?? true);
		FlowchartDrawing drawing = FlowchartElk.paint(graph, painter);
		FlowchartElk.applyLineJumps(graph.layoutEdges, drawing, config.elk.lineHops);
		return drawing;
	}

	static FlowchartDrawing drawPlaced(ElkGraph graph, ElkResult result, FlowchartDagre painter) {
		FlowchartElkOutput output = FlowchartElkOutput(graph, result);
		FlowchartElk.markUnplaced(graph);
		FlowchartElk.applyNodePositions(graph.root.children ?? (<ElkGraphNode>[]), output, 0.0, 0.0);
		FlowchartElk.applyEdgeLayout(output, false, true);
		return FlowchartElk.paint(graph, painter);
	}

	static FlowchartDrawing paint(ElkGraph graph, FlowchartDagre painter) {
		FlowchartDrawing drawing = FlowchartDrawing();
		List<FlowNode> t9989_l = FlowchartElk.orderNodesForPaint(graph.layoutNodes);
		int t9990_n = t9989_l.length;
		for (int t9991_i = 0; t9991_i < t9990_n; t9991_i++) {
			FlowNode node = t9989_l[t9991_i];
			{
				if (node.isGroup) {
					drawing.clusters.add(painter.insertCluster(node));
				}
			}
		}
		List<FlowNode> t9992_l = graph.layoutNodes;
		int t9993_n = t9992_l.length;
		for (int t9994_i = 0; t9994_i < t9993_n; t9994_i++) {
			FlowNode node = t9992_l[t9994_i];
			{
				if (!node.isGroup) {
					painter.addNode(drawing, node);
				}
			}
		}
		List<FlowEdge> t9995_l = graph.layoutEdges;
		int t9996_n = t9995_l.length;
		for (int t9997_i = 0; t9997_i < t9996_n; t9997_i++) {
			FlowEdge edge = t9995_l[t9997_i];
			{
				if (edge.points != null) {
					drawing.edges.add(painter.skipIntersectEdge(edge));
				}
			}
		}
		return drawing;
	}

	static void applyLayoutResult(ElkGraph graph, ElkResult result, bool straightenEdges) {
		FlowchartElkOutput output = FlowchartElkOutput(graph, result);
		List<ElkGraphNode> children = graph.root.children ?? (<ElkGraphNode>[]);
		FlowchartElk.markUnplaced(graph);
		FlowchartElk.applyNodePositions(children, output, 0.0, 0.0);
		FlowchartElk.evenGroupFrames(children, output);
		FlowchartElk.applyEdgeLayout(output, straightenEdges, false);
	}

	static void markUnplaced(ElkGraph graph) {
		List<FlowNode> nodes = graph.layoutNodes;
		for (int i = 0; i < nodes.length; i++) {
			nodes[i].unplaced = true;
		}
	}

	static List<FlowNode> orderNodesForPaint(List<FlowNode> nodes) {
		Map<String, FlowNode> byId = <String, FlowNode>{};
		List<FlowNode> t9998_l = nodes;
		int t9999_n = t9998_l.length;
		for (int t10000_i = 0; t10000_i < t9999_n; t10000_i++) {
			FlowNode node = t9998_l[t10000_i];
			{
				byId[node.id] = node;
			}
		}
		List<(int, int, int)> keyed = <(int, int, int)>[];
		for (int i = 0; i < nodes.length; i++) {
			FlowNode node = nodes[i];
			keyed.add((node.isGroup ? 0 : 1, node.isGroup ? FlowchartElk.groupDepth(node, byId) : 0, i));
		}
		keyed.sort(((int, int, int) a, (int, int, int) b) => (a.$1 != b.$1) ? a.$1.compareTo(b.$1) : ((a.$2 != b.$2) ? a.$2.compareTo(b.$2) : a.$3.compareTo(b.$3)));
		List<FlowNode> ordered = <FlowNode>[];
		List<(int, int, int)> t10001_l = keyed;
		int t10002_n = t10001_l.length;
		for (int t10003_i = 0; t10003_i < t10002_n; t10003_i++) {
			(int, int, int) t10004_e = t10001_l[t10003_i];
			int index = t10004_e.$3;
			{
				ordered.add(nodes[index]);
			}
		}
		return ordered;
	}

	static int groupDepth(FlowNode node, Map<String, FlowNode> byId) {
		int depth = 0;
		Set<String> visited = <String>{};
		String? parentId = node.parentId;
		while ((!((parentId ?? "").isEmpty)) && visited.add(parentId!)) {
			List<FlowNode?> parent = List<FlowNode?>.filled(1, null);
			if ((!(dictionaryTryGetValue<String, FlowNode>(byId, parentId!, parent, null))) || (!parent[0]!.isGroup)) {
				break;
			}
			depth++;
			parentId = parent[0]!.parentId;
		}
		return depth;
	}

	static void applyNodePositions(List<ElkGraphNode> nodes, FlowchartElkOutput output, double relX, double relY) {
		List<ElkGraphNode> t10005_l = nodes;
		int t10006_n = t10005_l.length;
		for (int t10007_i = 0; t10007_i < t10006_n; t10007_i++) {
			ElkGraphNode elk = t10005_l[t10007_i];
			{
				List<ElkResultBox?> box = List<ElkResultBox?>.filled(1, null);
				List<FlowchartElkVertex?> vertex = List<FlowchartElkVertex?>.filled(1, null);
				if ((!output.result.tryGetBox(output.graph, elk, box)) || (!(dictionaryTryGetValue<String, FlowchartElkVertex>(output.vertices, elk.id, vertex, null)))) {
					continue;
				}
				if (vertex[0]!.hasOffset && (identical(vertex[0]!.elk, elk))) {
					box[0] = ElkResultBox.ofDoubleDoubleDoubleDouble(vertex[0]!.x, vertex[0]!.y, vertex[0]!.width, vertex[0]!.height);
				}
				bool isGroup = elk.node!.isGroup;
				vertex[0]!.hasOffset = true;
				vertex[0]!.posX = box[0]!.x + relX;
				vertex[0]!.posY = box[0]!.y + relY;
				vertex[0]!.x = vertex[0]!.posX + (box[0]!.width / 2.0);
				vertex[0]!.y = vertex[0]!.posY + (box[0]!.height / 2.0);
				vertex[0]!.width = box[0]!.width;
				vertex[0]!.height = box[0]!.height;
				List<FlowNode?> layoutNode = List<FlowNode?>.filled(1, null);
				if (dictionaryTryGetValue<String, FlowNode>(output.nodeById, elk.id, layoutNode, null)) {
					layoutNode[0]!.unplaced = false;
					layoutNode[0]!.x = vertex[0]!.x;
					layoutNode[0]!.y = vertex[0]!.y;
					layoutNode[0]!.width = isGroup ? math.max(box[0]!.width, FlowchartElk.labelData(elk.node!).$1) : box[0]!.width;
					layoutNode[0]!.height = box[0]!.height;
				}
				if (isGroup) {
					FlowchartElk.applyNodePositions(elk.children ?? (<ElkGraphNode>[]), output, vertex[0]!.posX, vertex[0]!.posY);
				}
			}
		}
	}

	static double groupTitleWidth(FlowNode node) {
		return FlowchartElk.paintsTitle(node.shape) ? (FlowchartElk.labelData(node).$1 + node.padding) : 0.0;
	}

	static void collectDescendantIds(ElkGraphNode node, Set<String> into) {
		List<ElkGraphNode> t10008_l = node.children ?? (<ElkGraphNode>[]);
		int t10009_n = t10008_l.length;
		for (int t10010_i = 0; t10010_i < t10009_n; t10010_i++) {
			ElkGraphNode child = t10008_l[t10010_i];
			{
				into.add(child.id);
				FlowchartElk.collectDescendantIds(child, into);
			}
		}
	}

	static List<PathPoint> internalEdgePoints(FlowchartElkOutput output, Set<String> descendants, String groupId) {
		List<PathPoint> points = <PathPoint>[];
		List<ElkGraphEdge> t10011_l = output.graph.edges;
		int t10012_n = t10011_l.length;
		for (int t10013_i = 0; t10013_i < t10012_n; t10013_i++) {
			ElkGraphEdge edge = t10011_l[t10013_i];
			{
				String? source = edge.source;
				String? target = edge.target;
				bool isInternal = descendants.contains(source!) && descendants.contains(target!);
				bool atStart = source! == groupId;
				bool atEnd = target! == groupId;
				if (((!isInternal) && (!atStart)) && (!atEnd)) {
					continue;
				}
				List<ElkResultRoute?> route = List<ElkResultRoute?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, ElkResultRoute>(output.result.edges, edge.id, route, null))) || (route[0]!.points.length == 0)) {
					continue;
				}
				PathPoint offset = FlowchartElk.calcOffset(source!, target!, output);
				for (int i = 0; i < route[0]!.points.length; i++) {
					bool first = i == 0;
					bool last = i == (route[0]!.points.length - 1);
					if ((isInternal || (first && atStart)) || (last && atEnd)) {
						points.add(PathPoint.ofDoubleDouble(route[0]!.points[i].x + offset.x, route[0]!.points[i].y + offset.y));
					}
				}
			}
		}
		return points;
	}

	static void evenGroupFrames(List<ElkGraphNode> nodes, FlowchartElkOutput output) {
		List<ElkGraphNode> t10014_l = nodes;
		int t10015_n = t10014_l.length;
		for (int t10016_i = 0; t10016_i < t10015_n; t10016_i++) {
			ElkGraphNode elk = t10014_l[t10016_i];
			{
				FlowNode? t10017_p;
				if (!(((t10017_p = elk.node) != null) && (t10017_p!.isGroup == true))) {
					continue;
				}
				List<ElkGraphNode> children = elk.children ?? (<ElkGraphNode>[]);
				FlowchartElk.evenGroupFrames(children, output);
				FlowchartElkVertex? group = output.vertices[elk.id];
				List<FlowchartElkVertex> boxes = <FlowchartElkVertex>[];
				List<ElkGraphNode> t10019_l = children;
				int t10020_n = t10019_l.length;
				for (int t10021_i = 0; t10021_i < t10020_n; t10021_i++) {
					ElkGraphNode child = t10019_l[t10021_i];
					{
						FlowchartElkVertex? box = null;
						if (((((box = output.vertices[child.id]) != null) && (box!.hasOffset == true)) && FlowchartElk.truthy(box!.width)) && FlowchartElk.truthy(box!.height)) {
							boxes.add(box!);
						}
					}
				}
				if ((!((group != null) && (group!.hasOffset == true))) || (boxes.length == 0)) {
					continue;
				}
				Set<String> descendants = <String>{};
				FlowchartElk.collectDescendantIds(elk, descendants);
				List<PathPoint> lane = FlowchartElk.internalEdgePoints(output, descendants, elk.id);
				double minX = double.infinity;
				double maxX = double.negativeInfinity;
				double maxY = double.negativeInfinity;
				List<FlowchartElkVertex> t10025_l = boxes;
				int t10026_n = t10025_l.length;
				for (int t10027_i = 0; t10027_i < t10026_n; t10027_i++) {
					FlowchartElkVertex box = t10025_l[t10027_i];
					{
						minX = math.min(minX, math.min(box.posX, box.posX + box.width));
						maxX = math.max(maxX, math.max(box.posX, box.posX + box.width));
						maxY = math.max(maxY, math.max(box.posY, box.posY + box.height));
					}
				}
				List<PathPoint> t10028_l = lane;
				int t10029_n = t10028_l.length;
				for (int t10030_i = 0; t10030_i < t10029_n; t10030_i++) {
					PathPoint point = t10028_l[t10030_i];
					{
						minX = math.min(minX, point.x);
						maxX = math.max(maxX, point.x);
						maxY = math.max(maxY, point.y);
					}
				}
				double originX = group!.posX;
				double originY = group!.posY;
				double left = math.max(originX, minX - 24.0);
				double right = math.min(originX + group!.width, maxX + 24.0);
				double bottom = math.min(originY + group!.height, maxY + 24.0);
				double top = originY;
				double labelFloor = FlowchartElk.groupTitleWidth(elk.node!);
				double x = left;
				double width = right - left;
				if (width < labelFloor) {
					x -= (labelFloor - width) / 2.0;
					width = labelFloor;
					double originRight = originX + group!.width;
					x = math.max(originX, math.min(x, originRight - width));
					width = math.min(width, group!.width);
				}
				double height = bottom - top;
				if ((height <= 0.0) || (width <= 0.0)) {
					continue;
				}
				group!.elkOrigin = group!.elkOrigin ?? (originX, originY);
				group!.posX = x;
				group!.width = width;
				group!.height = height;
				group!.x = x + (width / 2.0);
				group!.y = top + (height / 2.0);
				List<FlowNode?> layoutNode = List<FlowNode?>.filled(1, null);
				if (dictionaryTryGetValue<String, FlowNode>(output.nodeById, elk.id, layoutNode, null)) {
					layoutNode[0]!.x = group!.x;
					layoutNode[0]!.y = group!.y;
					layoutNode[0]!.width = width;
					layoutNode[0]!.height = height;
				}
			}
		}
	}

	static bool truthy(double value) {
		return (value != 0.0) && (!value.isNaN);
	}

	static PathPoint calcOffset(String source, String target, FlowchartElkOutput output) {
		String ancestor = FlowchartElk.commonAncestor(source, target, output.graph.parentById);
		List<FlowchartElkVertex?> node = List<FlowchartElkVertex?>.filled(1, null);
		if ((ancestor == "root") || (!(dictionaryTryGetValue<String, FlowchartElkVertex>(output.vertices, ancestor, node, null)))) {
			return PathPoint.ofDoubleDouble(0.0, 0.0);
		}
		(double, double)? t10031_p;
		if ((t10031_p = node[0]!.elkOrigin) != null) {
			return PathPoint.ofDoubleDouble(t10031_p!.$1, t10031_p!.$2);
		}
		return node[0]!.hasOffset ? (PathPoint.ofDoubleDouble(node[0]!.posX, node[0]!.posY)) : (PathPoint.ofDoubleDouble(0.0, 0.0));
	}

	static void applyEdgeLayout(FlowchartElkOutput output, bool straightenEdges, bool placed) {
		List<FlowEdge> edges = output.graph.layoutEdges;
		List<FlowchartElkTerminalLabelPort> terminalLabelPorts = <FlowchartElkTerminalLabelPort>[];
		List<FlowEdge> t10032_l = edges;
		int t10033_n = t10032_l.length;
		for (int t10034_i = 0; t10034_i < t10033_n; t10034_i++) {
			FlowEdge edge = t10032_l[t10034_i];
			{
				edge.terminalLabelCenters = null;
			}
		}
		Set<String> aligned = <String>{};
		List<ElkGraphEdge> aligning = placed ? (<ElkGraphEdge>[]) : output.graph.edges;
		List<ElkGraphEdge> t10035_l = aligning;
		int t10036_n = t10035_l.length;
		for (int t10037_i = 0; t10037_i < t10036_n; t10037_i++) {
			ElkGraphEdge elkEdge = t10035_l[t10037_i];
			{
				List<ElkResultRoute?> route = List<ElkResultRoute?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, ElkResultRoute>(output.result.edges, elkEdge.id, route, null))) || (route[0]!.points.length == 0)) {
					continue;
				}
				List<FlowchartElkVertex?> startNode = List<FlowchartElkVertex?>.filled(1, null);
				List<FlowchartElkVertex?> endNode = List<FlowchartElkVertex?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, FlowchartElkVertex>(output.vertices, elkEdge.source, startNode, null))) || (!(dictionaryTryGetValue<String, FlowchartElkVertex>(output.vertices, elkEdge.target, endNode, null)))) {
					continue;
				}
				PathPoint offset = FlowchartElk.calcOffset(elkEdge.edge.start, elkEdge.edge.end, output);
				if (startNode[0]!.node.shape != "rect33") {
					FlowchartElk.alignDegenerateNodeToAnchor(startNode[0]!, FlowchartElk.add(route[0]!.points[0], offset), output, aligned);
				}
				if (endNode[0]!.node.shape != "rect33") {
					FlowchartElk.alignDegenerateNodeToAnchor(endNode[0]!, FlowchartElk.add(route[0]!.points[route[0]!.points.length - 1], offset), output, aligned);
				}
			}
		}
		List<ElkGraphEdge> t10038_l = output.graph.edges;
		int t10039_n = t10038_l.length;
		for (int t10040_i = 0; t10040_i < t10039_n; t10040_i++) {
			ElkGraphEdge elkEdge = t10038_l[t10040_i];
			{
				List<FlowEdge?> layoutEdge = List<FlowEdge?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, FlowEdge>(output.edgeById, elkEdge.id, layoutEdge, null))) {
					continue;
				}
				bool reversed = elkEdge.layoutReversed;
				(String, String) t10041_t = reversed ? (elkEdge.target, elkEdge.source) : (elkEdge.source, elkEdge.target);
				String? startId = t10041_t.$1;
				String? endId = t10041_t.$2;
				List<FlowchartElkVertex?> startNode = List<FlowchartElkVertex?>.filled(1, null);
				List<FlowchartElkVertex?> endNode = List<FlowchartElkVertex?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, FlowchartElkVertex>(output.vertices, startId!, startNode, null))) || (!(dictionaryTryGetValue<String, FlowchartElkVertex>(output.vertices, endId!, endNode, null)))) {
					continue;
				}
				List<ElkResultRoute?> route = List<ElkResultRoute?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, ElkResultRoute>(output.result.edges, elkEdge.id, route, null))) || (route[0]!.points.length == 0)) {
					PathPoint from = FlowchartElk.centre(startNode[0]!);
					PathPoint to = FlowchartElk.centre(endNode[0]!);
					startNode[0]!.x = from.x;
					startNode[0]!.y = from.y;
					endNode[0]!.x = to.x;
					endNode[0]!.y = to.y;
					List<PathPoint> straight = FlowchartElk.sanitizeElkEdgePoints(<PathPoint>[from, to], startNode[0]!, endNode[0]!);
					layoutEdge[0]!.points = straight;
					layoutEdge[0]!.curve = "linear";
					layoutEdge[0]!.x = (straight[0].x + straight[straight.length - 1].x) / 2.0;
					layoutEdge[0]!.y = (straight[0].y + straight[straight.length - 1].y) / 2.0;
					ElkResultBox t10044_p = ElkResultBox();
					List<ElkResultBox> t10043_p;
					ElkResultRoute? t10042_p = null;
					if (placed && (((t10042_p = route[0]) != null) && (((t10043_p = t10042_p!.labels) != null) && ((t10043_p.length >= 1) && ((identical(t10044_p = t10043_p[0], t10044_p)) || true))))) {
						PathPoint at = FlowchartElk.calcOffset(elkEdge.edge.start, elkEdge.edge.end, output);
						layoutEdge[0]!.x = (t10044_p.x + at.x) + (t10044_p.width / 2.0);
						layoutEdge[0]!.y = (t10044_p.y + at.y) + (t10044_p.height / 2.0);
					}
					layoutEdge[0]!.hasPosition = true;
					continue;
				}
				PathPoint offset = FlowchartElk.calcOffset(elkEdge.edge.start, elkEdge.edge.end, output);
				List<PathPoint> points = <PathPoint>[];
				List<ElkPoint> t10045_l = route[0]!.points;
				int t10046_n = t10045_l.length;
				for (int t10047_i = 0; t10047_i < t10046_n; t10047_i++) {
					ElkPoint point = t10045_l[t10047_i];
					{
						points.add(FlowchartElk.add(point, offset));
					}
				}
				if (reversed) {
					listReverse(points);
				}
				PathPoint ports_1 = points[0];
				PathPoint ports_2 = points[points.length - 1];
				startNode[0]!.x = startNode[0]!.posX + (startNode[0]!.width / 2.0);
				startNode[0]!.y = startNode[0]!.posY + (startNode[0]!.height / 2.0);
				endNode[0]!.x = endNode[0]!.posX + (endNode[0]!.width / 2.0);
				endNode[0]!.y = endNode[0]!.posY + (endNode[0]!.height / 2.0);
				if (startNode[0]!.node.shape != "rect33") {
					points.insert(0, PathPoint.ofDoubleDouble(startNode[0]!.x, startNode[0]!.y));
				}
				if (endNode[0]!.node.shape != "rect33") {
					points.add(PathPoint.ofDoubleDouble(endNode[0]!.x, endNode[0]!.y));
				}
				List<PathPoint> clipped = FlowchartElk.sanitizeElkEdgePoints(points, startNode[0]!, endNode[0]!);
				layoutEdge[0]!.points = FlowchartElk.ensureStartMarkerSegmentLength(FlowchartElk.ensureEndMarkerSegmentLength(clipped, FlowchartElk.boundsFor(endNode[0]!), FlowchartElk.markerPathOffset(layoutEdge[0]!.arrowTypeEnd)), FlowchartElk.boundsFor(startNode[0]!), FlowchartElk.markerPathOffset(layoutEdge[0]!.arrowTypeStart));
				if (!placed) {
					layoutEdge[0]!.curve = "rounded";
				}
				if (route[0]!.labels.length > 0) {
					ElkResultBox label = route[0]!.labels[0];
					layoutEdge[0]!.x = (label.x + offset.x) + (label.width / 2.0);
					layoutEdge[0]!.y = (label.y + offset.y) + (label.height / 2.0);
					layoutEdge[0]!.hasPosition = true;
				}
				for (int i = 0; (i < route[0]!.labels.length) && (i < elkEdge.labels.length); i++) {
					ElkResultBox terminal = route[0]!.labels[i];
					String? key = null;
					if (((key = elkEdge.labels[i].terminal) == null) || ((!FlowchartElk.truthy(terminal.x)) && (!FlowchartElk.truthy(terminal.y)))) {
						continue;
					}
					layoutEdge[0]!.terminalLabelCenters = layoutEdge[0]!.terminalLabelCenters ?? (<String, PathPoint>{});
					layoutEdge[0]!.terminalLabelCenters![key!] = PathPoint.ofDoubleDouble((terminal.x + offset.x) + (terminal.width / 2.0), (terminal.y + offset.y) + (terminal.height / 2.0));
				}
				if (layoutEdge[0]!.terminalLabelCenters != null) {
					ListMembers.removeAll<FlowchartElkTerminalLabelPort>(terminalLabelPorts, (FlowchartElkTerminalLabelPort entry) => identical(entry.edge, layoutEdge[0]!));
					terminalLabelPorts.add(FlowchartElkTerminalLabelPort.ofFlowEdgePathPointPathPoint(layoutEdge[0]!, ports_1, ports_2));
				}
			}
		}
		if (placed) {
			return;
		}
		if (straightenEdges) {
			List<(FlowEdge, List<FlowchartElkStraightenedRun>)> t10049_l = FlowchartElk.straightenEdgeTerminals(edges);
			int t10050_n = t10049_l.length;
			for (int t10051_i = 0; t10051_i < t10050_n; t10051_i++) {
				(FlowEdge, List<FlowchartElkStraightenedRun>) t10052_e = t10049_l[t10051_i];
				FlowEdge edge = t10052_e.$1;
				List<FlowchartElkStraightenedRun> runs = t10052_e.$2;
				{
					if (!edge!.hasPosition) {
						continue;
					}
					PathPoint? t10053_p;
					if ((t10053_p = FlowchartElk.projectLabelOntoStraightenedRun(PathPoint.ofDoubleDouble(edge!.x, edge!.y), runs!)) != null) {
						edge!.x = t10053_p!.x;
						edge!.y = t10053_p!.y;
					}
				}
			}
		}
		List<FlowchartElkTerminalLabelPort> t10054_l = terminalLabelPorts;
		int t10055_n = t10054_l.length;
		for (int t10056_i = 0; t10056_i < t10055_n; t10056_i++) {
			FlowchartElkTerminalLabelPort t10057_e = t10054_l[t10056_i];
			FlowEdge? edge = t10057_e.edge;
			PathPoint start = t10057_e.start;
			PathPoint end = t10057_e.end;
			{
				FlowchartElk.followMovedEndpoints(edge!, start, end);
			}
		}
		List<FlowNode> nodes = output.graph.layoutNodes;
		FlowchartElk.slideTerminalLabelsOffFrames(edges, nodes);
		FlowchartElk.putTerminalLabelsOnTheirSide(edges, nodes);
		FlowchartElk.separateOppositeEdgeLabels(edges);
	}

	static PathPoint add(ElkPoint point, PathPoint offset) {
		return PathPoint.ofDoubleDouble(point.x + offset.x, point.y + offset.y);
	}

	static PathPoint centre(FlowchartElkVertex node) {
		return PathPoint.ofDoubleDouble((node.hasOffset ? node.posX : node.x) + (node.width / 2.0), (node.hasOffset ? node.posY : node.y) + (node.height / 2.0));
	}

	static void alignDegenerateNodeToAnchor(FlowchartElkVertex node, PathPoint anchor, FlowchartElkOutput output, Set<String> aligned) {
		double width = node.width;
		double height = node.height;
		double top = node.posY;
		double bottom = top + height;
		double Tolerance = 0.5;
		bool alongWidth = ((anchor.y - top).abs() <= 0.5) || ((anchor.y - bottom).abs() <= 0.5);
		if (((alongWidth ? width : height) >= 24.0) || (!aligned.add(node.id))) {
			return;
		}
		double delta = alongWidth ? (anchor.x - (node.posX + (width / 2.0))) : (anchor.y - (node.posY + (height / 2.0)));
		if (delta.abs() < 0.01) {
			return;
		}
		if (alongWidth) {
			node.posX += delta;
			node.x = node.posX + (width / 2.0);
		} else {
			node.posY += delta;
			node.y = node.posY + (height / 2.0);
		}
		List<FlowNode?> layoutNode = List<FlowNode?>.filled(1, null);
		if (dictionaryTryGetValue<String, FlowNode>(output.nodeById, node.id, layoutNode, null)) {
			layoutNode[0]!.x = node.posX + (width / 2.0);
			layoutNode[0]!.y = node.posY + (height / 2.0);
		}
	}

	static double markerPathOffset(String? arrowType) {
		return math.max(MarkerOffsets.lineOffset(arrowType) ?? 0.0, MarkerOffsets.dashOffset(arrowType) ?? 0.0);
	}

	static FlowchartElkBounds boundsFor(FlowchartElkVertex node) {
		double width = node.isGroup ? math.max(node.width, FlowchartElk.groupTitleWidth(node.node)) : node.width;
		return FlowchartElkBounds.ofDoubleDoubleDoubleDouble(node.posX + (node.width / 2.0), node.posY + (node.height / 2.0), width, node.height);
	}

	static bool onBorder(FlowchartElkBounds bounds, PathPoint p, double tolerance) {
		double left = bounds.x - (bounds.width / 2.0);
		double right = bounds.x + (bounds.width / 2.0);
		double top = bounds.y - (bounds.height / 2.0);
		double bottom = bounds.y + (bounds.height / 2.0);
		bool withinY = (p.y >= (top - tolerance)) && (p.y <= (bottom + tolerance));
		bool withinX = (p.x >= (left - tolerance)) && (p.x <= (right + tolerance));
		return (((((p.x - left).abs() <= tolerance) && withinY) || (((p.x - right).abs() <= tolerance) && withinY)) || (((p.y - top).abs() <= tolerance) && withinX)) || (((p.y - bottom).abs() <= tolerance) && withinX);
	}

	static PathPoint intersection(FlowchartElkBounds node, PathPoint outside, PathPoint inside) {
		double x = node.x;
		double y = node.y;
		double w = node.width / 2.0;
		double h = node.height / 2.0;
		double q = (outside.y - inside.y).abs();
		double r = (outside.x - inside.x).abs();
		if (((y - outside.y).abs() * w) > ((x - outside.x).abs() * h)) {
			double qq = (inside.y < outside.y) ? ((outside.y - h) - y) : ((y - h) - outside.y);
			double rr = (r * qq) / q;
			double resX = (inside.x < outside.x) ? (inside.x + rr) : ((inside.x - r) + rr);
			double resY = (inside.y < outside.y) ? ((inside.y + q) - qq) : ((inside.y - q) + qq);
			if (r == 0.0) {
				resX = outside.x;
			}
			if (q == 0.0) {
				resY = outside.y;
			}
			return PathPoint.ofDoubleDouble(resX, resY);
		}
		double side = (inside.x < outside.x) ? ((outside.x - w) - x) : ((x - w) - outside.x);
		double dq = (q * side) / r;
		double sx = (inside.x < outside.x) ? ((inside.x + r) - side) : ((inside.x - r) + side);
		double sy = (inside.y < outside.y) ? (inside.y + dq) : (inside.y - dq);
		if (r == 0.0) {
			sx = outside.x;
		}
		if (q == 0.0) {
			sy = outside.y;
		}
		return PathPoint.ofDoubleDouble(sx, sy);
	}

	static bool outsideNode(FlowchartElkBounds node, PathPoint point) {
		return ((point.x - node.x).abs() >= (node.width / 2.0)) || ((point.y - node.y).abs() >= (node.height / 2.0));
	}

	static PathPoint ensureTrulyOutside(FlowchartElkBounds bounds, PathPoint p) {
		double dx = (p.x - bounds.x).abs();
		double dy = (p.y - bounds.y).abs();
		if (((dx - (bounds.width / 2.0)).abs() < 1.0) || ((dy - (bounds.height / 2.0)).abs() < 1.0)) {
			double dirX = p.x - bounds.x;
			double dirY = p.y - bounds.y;
			double length = math.sqrt((dirX * dirX) + (dirY * dirY));
			if (length > 0.0) {
				return PathPoint.ofDoubleDouble(bounds.x + ((dirX / length) * (length + 10.0)), bounds.y + ((dirY / length) * (length + 10.0)));
			}
		}
		return p;
	}

	static PathPoint makeInsidePoint(FlowchartElkBounds bounds, PathPoint outside, PathPoint center) {
		bool vertical = (outside.x - bounds.x).abs() < 1.0;
		bool horizontal = (outside.y - bounds.y).abs() < 1.0;
		return PathPoint.ofDoubleDouble(vertical ? outside.x : ((outside.x < bounds.x) ? (bounds.x - (bounds.width / 4.0)) : (bounds.x + (bounds.width / 4.0))), horizontal ? outside.y : center.y);
	}

	static PathPoint? intersect(FlowchartElkVertex node, PathPoint point) {
		ShapeGeometry? geometry = null;
		if (node.isGroup || ((geometry = node.node.geometry) == null)) {
			return null;
		}
		ShapePoint found = geometry!.intersectFrom(ShapePoint.ofDoubleDouble(node.node.x, node.node.y), ShapePoint.ofDoubleDouble(point.x, point.y));
		return PathPoint.ofDoubleDouble(found.x, found.y);
	}

	static PathPoint? tryNodeIntersect(FlowchartElkVertex node, FlowchartElkBounds bounds, PathPoint outside) {
		PathPoint? t10059_p;
		if ((t10059_p = FlowchartElk.intersect(node, outside)) == null) {
			return null;
		}
		if (((outside.x < bounds.x) && (t10059_p!.x > bounds.x)) || ((outside.x > bounds.x) && (t10059_p!.x < bounds.x))) {
			return null;
		}
		return (JsMath.hypot(outside.x - t10059_p!.x, outside.y - t10059_p!.y) <= 1.0) ? null : t10059_p!;
	}

	static PathPoint computeNodeIntersection(FlowchartElkVertex node, FlowchartElkBounds bounds, PathPoint outside, PathPoint center) {
		PathPoint outside2 = FlowchartElk.ensureTrulyOutside(bounds, outside);
		return FlowchartElk.tryNodeIntersect(node, bounds, outside2) ?? FlowchartElk.intersection(bounds, outside2, FlowchartElk.makeInsidePoint(bounds, outside2, center));
	}

	static bool insideOutline(FlowchartElkVertex node, PathPoint centre, PathPoint probe) {
		PathPoint? t10060_p;
		if ((t10060_p = FlowchartElk.intersect(node, probe)) == null) {
			return false;
		}
		double probeDistance = JsMath.hypot(probe.x - centre.x, probe.y - centre.y);
		double outlineDistance = JsMath.hypot(t10060_p!.x - centre.x, t10060_p!.y - centre.y);
		return probeDistance <= (outlineDistance + 1E-09);
	}

	static PathPoint? outlineAttachPoint(FlowchartElkVertex node, FlowchartElkBounds bounds, PathPoint port, PathPoint next) {
		if (node.isGroup || (node.node.geometry == null)) {
			return null;
		}
		double dx = next.x - port.x;
		double dy = next.y - port.y;
		if (((dx == 0.0) && (dy == 0.0)) || ((dx.abs() > 1E-06) && (dy.abs() > 1E-06))) {
			return null;
		}
		PathPoint centre = PathPoint.ofDoubleDouble(bounds.x, bounds.y);
		bool horizontal = dx.abs() > dy.abs();
		PathPoint along(double t) => horizontal ? (PathPoint.ofDoubleDouble(t, port.y)) : (PathPoint.ofDoubleDouble(port.x, t));
		double inner = horizontal ? centre.x : centre.y;
		double outer = horizontal ? port.x : port.y;
		if (!FlowchartElk.insideOutline(node, centre, along(inner))) {
			return null;
		}
		if (FlowchartElk.insideOutline(node, centre, along(outer))) {
			return port;
		}
		for (int step = 0; step < 20; step++) {
			double mid = (inner + outer) / 2.0;
			if (FlowchartElk.insideOutline(node, centre, along(mid))) {
				inner = mid;
			} else {
				outer = mid;
			}
		}
		return along(inner);
	}

	static void replaceEndpoint(List<PathPoint> points, bool start, PathPoint? value, double tolerance) {
		if ((value == null) || (points.length == 0)) {
			return;
		}
		int index = start ? 0 : (points.length - 1);
		if (((points[index].x - value!.x).abs() < tolerance) && ((points[index].y - value!.y).abs() < tolerance)) {
			points.removeAt(index);
		} else {
			points[index] = value!;
		}
	}

	static List<PathPoint> sanitizeElkEdgePoints(List<PathPoint> points, FlowchartElkVertex startNode, FlowchartElkVertex endNode) {
		List<PathPoint> previous = <PathPoint>[...points];
		List<PathPoint> clipped;
		FlowchartElkBounds startBounds = FlowchartElk.boundsFor(startNode);
		FlowchartElkBounds endBounds = FlowchartElk.boundsFor(endNode);
		(PathPoint, bool) t10061_t = FlowchartElk.candidateBorderPoint(previous, startNode, true);
		PathPoint startCandidate = t10061_t.$1;
		bool startCenter = t10061_t.$2;
		(PathPoint, bool) t10062_t = FlowchartElk.candidateBorderPoint(previous, endNode, false);
		PathPoint endCandidate = t10062_t.$1;
		bool endCenter = t10062_t.$2;
		bool skipStart = startNode.isGroup && FlowchartElk.onBorder(startBounds, startCandidate, 0.5);
		bool skipEnd = endNode.isGroup && FlowchartElk.onBorder(endBounds, endCandidate, 0.5);
		if ((skipStart && startCenter) && (previous.length > 0)) {
			previous.removeAt(0);
		}
		if ((skipEnd && endCenter) && (previous.length > 0)) {
			previous.removeAt(previous.length - 1);
		}
		if (startNode.isGroup && (!skipStart)) {
			skipStart = FlowchartElk.clipGroupEndpoint(previous, startBounds, true);
		}
		if (endNode.isGroup && (!skipEnd)) {
			skipEnd = FlowchartElk.clipGroupEndpoint(previous, endBounds, false);
		}
		if (skipStart || skipEnd) {
			if (!skipStart) {
				FlowchartElk.applyStartIntersectionIfNeeded(previous, startNode, startBounds);
			}
			if (!skipEnd) {
				FlowchartElk.applyEndIntersectionIfNeeded(previous, endNode, endBounds);
			}
			clipped = previous;
		} else {
			clipped = FlowchartElk.cutter2(startNode, endNode, previous);
		}
		if ((clipped.length < 2) || clipped.any((PathPoint p) => (!p.x.isFinite) || (!p.y.isFinite))) {
			List<PathPoint> cleaned = <PathPoint>[];
			List<PathPoint> t10063_l = previous;
			int t10064_n = t10063_l.length;
			for (int t10065_i = 0; t10065_i < t10064_n; t10065_i++) {
				PathPoint p = t10063_l[t10065_i];
				{
					if (p.x.isFinite && p.y.isFinite) {
						cleaned.add(p);
					}
				}
			}
			clipped = (cleaned.length >= 2) ? cleaned : previous;
		}
		return FlowchartElk.dedupeConsecutivePoints(clipped);
	}

	static List<PathPoint> dedupeConsecutivePoints(List<PathPoint> points) {
		List<PathPoint> result = <PathPoint>[];
		for (int i = 0; i < points.length; i++) {
			if (((i == 0) || ((points[i].x - points[i - 1].x).abs() > 1E-06)) || ((points[i].y - points[i - 1].y).abs() > 1E-06)) {
				result.add(points[i]);
			}
		}
		return result;
	}

	static (PathPoint, bool) candidateBorderPoint(List<PathPoint> points, FlowchartElkVertex node, bool start) {
		if (points.length == 0) {
			return (PathPoint.ofDoubleDouble(node.x, node.y), true);
		}
		PathPoint end = start ? points[0] : points[points.length - 1];
		bool centerApprox = ((end.x - node.x).abs() < 1E-06) && ((end.y - node.y).abs() < 1E-06);
		PathPoint candidate = (centerApprox && (points.length > 1)) ? (start ? points[1] : points[points.length - 2]) : end;
		return (candidate, centerApprox);
	}

	static bool clipGroupEndpoint(List<PathPoint> points, FlowchartElkBounds bounds, bool start) {
		int step = start ? 1 : (-1);
		int index = start ? 0 : (points.length - 1);
		int terminal = index;
		while (((index >= 0) && (index < points.length)) && (!FlowchartElk.outsideNode(bounds, points[index]))) {
			index += step;
		}
		if (((index == terminal) || (index < 0)) || (index >= points.length)) {
			return false;
		}
		PathPoint outside = points[index];
		PathPoint inside = points[index - step];
		double dx = outside.x - inside.x;
		double dy = outside.y - inside.y;
		double tx = (dx == 0.0) ? double.infinity : (((bounds.x + (((dx.sign.toInt().toDouble()) * bounds.width) / 2.0)) - inside.x) / dx);
		double ty = (dy == 0.0) ? double.infinity : (((bounds.y + (((dy.sign.toInt().toDouble()) * bounds.height) / 2.0)) - inside.y) / dy);
		double t = math.min(tx, ty);
		PathPoint crossing = PathPoint.ofDoubleDouble(inside.x + (t * dx), inside.y + (t * dy));
		if (start) {
			ListMembers.removeRange<PathPoint>(points, 0, index);
			points.insert(0, crossing);
		} else {
			ListMembers.removeRange<PathPoint>(points, index + 1, (points.length - index) - 1);
			points.add(crossing);
		}
		return true;
	}

	static void applyStartIntersectionIfNeeded(List<PathPoint> points, FlowchartElkVertex node, FlowchartElkBounds bounds) {
		int index = points.indexWhere((PathPoint point) => FlowchartElk.outsideNode(bounds, point));
		if (index != (-1)) {
			FlowchartElk.replaceEndpoint(points, true, FlowchartElk.computeNodeIntersection(node, bounds, points[index], points[0]), 0.1);
		}
	}

	static void applyEndIntersectionIfNeeded(List<PathPoint> points, FlowchartElkVertex node, FlowchartElkBounds bounds) {
		int index = ListMembers.findLastIndex<PathPoint>(points, (PathPoint point) => FlowchartElk.outsideNode(bounds, point));
		if (index != (-1)) {
			FlowchartElk.replaceEndpoint(points, false, FlowchartElk.computeNodeIntersection(node, bounds, points[index], points[points.length - 1]), 0.1);
		}
	}

	static PathPoint? attachAlongDepartureAxis(FlowchartElkVertex node, FlowchartElkBounds bounds, List<PathPoint> points, int portIndex, int step) {
		if ((((node.isGroup || (portIndex < 0)) || (portIndex >= points.length)) || ((portIndex + step) < 0)) || ((portIndex + step) >= points.length)) {
			return null;
		}
		return FlowchartElk.outlineAttachPoint(node, bounds, points[portIndex], points[portIndex + step]);
	}

	static List<PathPoint> cutter2(FlowchartElkVertex startNode, FlowchartElkVertex endNode, List<PathPoint> original) {
		FlowchartElkBounds startBounds = FlowchartElk.boundsFor(startNode);
		FlowchartElkBounds endBounds = FlowchartElk.boundsFor(endNode);
		if (original.length == 0) {
			return <PathPoint>[];
		}
		List<PathPoint> points = List.of(original);
		PathPoint startCenter = points[0];
		PathPoint endCenter = points[points.length - 1];
		int firstOutside = points.indexWhere((PathPoint point) => FlowchartElk.outsideNode(startBounds, point));
		if (firstOutside != (-1)) {
			PathPoint intersection = FlowchartElk.attachAlongDepartureAxis(startNode, startBounds, points, firstOutside, 1) ?? FlowchartElk.computeNodeIntersection(startNode, startBounds, points[firstOutside], startCenter);
			FlowchartElk.replaceEndpoint(points, true, intersection, 0.1);
		}
		int outsideIndex = ListMembers.findLastIndex<PathPoint>(points, (PathPoint point) => FlowchartElk.outsideNode(endBounds, point));
		if ((outsideIndex == (-1)) && (points.length > 1)) {
			outsideIndex = points.length - 2;
		}
		if (outsideIndex != (-1)) {
			PathPoint intersection = FlowchartElk.attachAlongDepartureAxis(endNode, endBounds, points, outsideIndex, -1) ?? FlowchartElk.computeNodeIntersection(endNode, endBounds, points[outsideIndex], endCenter);
			FlowchartElk.replaceEndpoint(points, false, intersection, 0.1);
		}
		if (points.length > 1) {
			PathPoint last = points[points.length - 1];
			PathPoint before = points[points.length - 2];
			if (math.sqrt(JsMath.pow(last.x - before.x, 2.0) + JsMath.pow(last.y - before.y, 2.0)) < 2.0) {
				points.removeAt(points.length - 1);
			}
		}
		return points;
	}

	static List<PathPoint> ensureStartMarkerSegmentLength(List<PathPoint> points, FlowchartElkBounds startBounds, double markerOffset) {
		if ((markerOffset <= 0.0) || (points.length < 3)) {
			return points;
		}
		PathPoint start = points[0];
		PathPoint exit = points[1];
		double length = JsMath.hypot(exit.x - start.x, exit.y - start.y);
		if ((length >= math.max(8.0, markerOffset * 2.0)) || (!FlowchartElk.onBorder(startBounds, exit, 1.0))) {
			return points;
		}
		List<PathPoint> trimmed = <PathPoint>[start];
		for (int i = 2; i < points.length; i++) {
			trimmed.add(points[i]);
		}
		return trimmed;
	}

	static List<PathPoint> ensureEndMarkerSegmentLength(List<PathPoint> points, FlowchartElkBounds endBounds, double markerOffset) {
		if ((markerOffset <= 0.0) || (points.length < 3)) {
			return points;
		}
		PathPoint end = points[points.length - 1];
		PathPoint entry = points[points.length - 2];
		double length = JsMath.hypot(end.x - entry.x, end.y - entry.y);
		if ((length >= math.max(8.0, markerOffset * 2.0)) || (!FlowchartElk.onBorder(endBounds, entry, 1.0))) {
			return points;
		}
		List<PathPoint> trimmed = <PathPoint>[];
		for (int i = 0; i < (points.length - 2); i++) {
			trimmed.add(points[i]);
		}
		trimmed.add(end);
		return trimmed;
	}

	static int axisOf(PathPoint a, PathPoint b) {
		double dx = (b.x - a.x).abs();
		double dy = (b.y - a.y).abs();
		return ((dx > 0.01) && (dy <= 0.01)) ? 104 : (((dy > 0.01) && (dx <= 0.01)) ? 118 : 0);
	}

	static (List<PathPoint>, List<FlowchartElkStraightenedRun>) straightenTerminalJogs(List<PathPoint> points) {
		List<FlowchartElkStraightenedRun> runs = <FlowchartElkStraightenedRun>[];
		List<PathPoint> current = points;
		(List<PathPoint>, FlowchartElkStraightenedRun)? t10066_p;
		if ((t10066_p = FlowchartElk.straightenFront(current)) != null) {
			current = t10066_p!.$1;
			runs.add(t10066_p!.$2);
		}
		List<PathPoint> reversed = List.of(current);
		listReverse(reversed);
		(List<PathPoint>, FlowchartElkStraightenedRun)? t10067_p;
		if ((t10067_p = FlowchartElk.straightenFront(reversed)) != null) {
			listReverse(t10067_p!.$1);
			current = t10067_p!.$1;
			runs.add(t10067_p!.$2);
		}
		return (current, runs);
	}

	static (List<PathPoint>, FlowchartElkStraightenedRun)? straightenFront(List<PathPoint> points) {
		if (points.length < 5) {
			return null;
		}
		PathPoint p0 = points[0];
		PathPoint p1 = points[1];
		PathPoint p2 = points[2];
		PathPoint p3 = points[3];
		int axis = FlowchartElk.axisOf(p0, p1);
		if (((axis == 0) || (FlowchartElk.axisOf(p2, p3) != axis)) || (FlowchartElk.axisOf(p1, p2) != ((axis == 104) ? 118 : 104))) {
			return null;
		}
		if (JsMath.hypot(p1.x - p0.x, p1.y - p0.y) > 30.0) {
			return null;
		}
		double jog = (axis == 104) ? (p2.y - p1.y).abs() : (p2.x - p1.x).abs();
		if ((jog < 0.01) || (jog > 16.0)) {
			return null;
		}
		bool forward = (axis == 104) ? (FlowchartElk.jsSign(p1.x - p0.x) == FlowchartElk.jsSign(p3.x - p2.x)) : (FlowchartElk.jsSign(p1.y - p0.y) == FlowchartElk.jsSign(p3.y - p2.y));
		if (!forward) {
			return null;
		}
		int last = 3;
		while (((last + 1) < points.length) && (FlowchartElk.axisOf(points[last], points[last + 1]) == axis)) {
			last++;
		}
		if (last == (points.length - 1)) {
			return null;
		}
		List<PathPoint> moved = List.of(points);
		for (int i = 2; i <= last; i++) {
			moved[i] = (axis == 104) ? (PathPoint.ofDoubleDouble(points[i].x, p0.y)) : (PathPoint.ofDoubleDouble(p0.x, points[i].y));
		}
		FlowchartElkStraightenedRun run = FlowchartElkStraightenedRun.ofPathPointPathPointPathPointPathPoint(points[2], points[last], moved[2], moved[last]);
		ListMembers.removeRange<PathPoint>(moved, 1, 2);
		return (moved, run);
	}

	static double jsSign(double value) {
		return value.isNaN ? double.nan : (((value > 0.0) ? 1 : ((value < 0.0) ? (-1) : 0)).toDouble());
	}

	static bool segmentsCrossStrict(PathPoint a1, PathPoint a2, PathPoint b1, PathPoint b2) {
		double side(PathPoint o, PathPoint p, PathPoint q) => ((p.x - o.x) * (q.y - o.y)) - ((p.y - o.y) * (q.x - o.x));
		double d1 = side(b1, b2, a1);
		double d2 = side(b1, b2, a2);
		double d3 = side(a1, a2, b1);
		double d4 = side(a1, a2, b2);
		return (((d1 > 0.0) && (d2 < 0.0)) || ((d1 < 0.0) && (d2 > 0.0))) && (((d3 > 0.0) && (d4 < 0.0)) || ((d3 < 0.0) && (d4 > 0.0)));
	}

	static int crossingCount(List<PathPoint> a, List<PathPoint> b) {
		int count = 0;
		for (int i = 0; i < (a.length - 1); i++) {
			for (int j = 0; j < (b.length - 1); j++) {
				if (FlowchartElk.segmentsCrossStrict(a[i], a[i + 1], b[j], b[j + 1])) {
					count++;
				}
			}
		}
		return count;
	}

	static double paramOnSegment(PathPoint p, PathPoint a, PathPoint b) {
		double abx = b.x - a.x;
		double aby = b.y - a.y;
		double lengthSquared = (abx * abx) + (aby * aby);
		return (lengthSquared == 0.0) ? 0.0 : math.max(0.0, math.min(1.0, (((p.x - a.x) * abx) + ((p.y - a.y) * aby)) / lengthSquared));
	}

	static PathPoint pointAtParam(PathPoint a, PathPoint b, double t) {
		return PathPoint.ofDoubleDouble(a.x + (t * (b.x - a.x)), a.y + (t * (b.y - a.y)));
	}

	static PathPoint? projectLabelOntoStraightenedRun(PathPoint label, List<FlowchartElkStraightenedRun> runs) {
		PathPoint? best = null;
		double bestDistance = 0.0;
		List<FlowchartElkStraightenedRun> t10068_l = runs;
		int t10069_n = t10068_l.length;
		for (int t10070_i = 0; t10070_i < t10069_n; t10070_i++) {
			FlowchartElkStraightenedRun run = t10068_l[t10070_i];
			{
				double t = FlowchartElk.paramOnSegment(label, run.oldA, run.oldB);
				PathPoint old = FlowchartElk.pointAtParam(run.oldA, run.oldB, t);
				double dx = old.x - label.x;
				double dy = old.y - label.y;
				double distance = (dx * dx) + (dy * dy);
				if ((best == null) || (distance < bestDistance)) {
					bestDistance = distance;
					best = FlowchartElk.pointAtParam(run.newA, run.newB, t);
				}
			}
		}
		return best;
	}

	static bool segmentHitsBox(PathPoint a, PathPoint b, FlowchartElkBox box) {
		double t0 = 0.0;
		double t1 = 1.0;
		double dx = b.x - a.x;
		double dy = b.y - a.y;
		List<(double, double)?> sides_a = <(double, double)?>[(-dx, a.x - box.x1), (dx, box.x2 - a.x), (-dy, a.y - box.y1), (dy, box.y2 - a.y)];
		int sides_o = 0;
		int sides_n = 4;
		List<(double, double)?> t10071_a = sides_a;
		int t10072_o = sides_o;
		int t10073_n = sides_n;
		for (int t10074_i = 0; t10074_i < t10073_n; t10074_i++) {
			(double, double) t10075_e = t10071_a[t10072_o + t10074_i]!;
			double side_1 = t10075_e.$1;
			double side_2 = t10075_e.$2;
			{
				double p = side_1;
				double q = side_2;
				if (p == 0.0) {
					if (q < 0.0) {
						return false;
					}
				} else if (p < 0.0) {
					t0 = FlowchartElk.jsMax(t0, q / p);
				} else {
					t1 = FlowchartElk.jsMin(t1, q / p);
				}
			}
		}
		return t0 < t1;
	}

	static double jsMax(double a, double b) {
		return (a.isNaN || b.isNaN) ? double.nan : math.max(a, b);
	}

	static double jsMin(double a, double b) {
		return (a.isNaN || b.isNaN) ? double.nan : math.min(a, b);
	}

	static FlowchartElkBox labelBox(PathPoint centre, double width, double height) {
		return FlowchartElkBox.ofDoubleDoubleDoubleDouble(centre.x - (width / 2.0), centre.y - (height / 2.0), centre.x + (width / 2.0), centre.y + (height / 2.0));
	}

	static List<(FlowEdge, List<FlowchartElkStraightenedRun>)> straightenEdgeTerminals(List<FlowEdge> edges) {
		bool covers(List<PathPoint> route, FlowchartElkBox? box) {
			if (box == null) {
				return false;
			}
			for (int i = 0; i < (route.length - 1); i++) {
				if (FlowchartElk.segmentHitsBox(route[i], route[i + 1], box!)) {
					return true;
				}
			}
			return false;
		}
		List<List<PathPoint>> routes = <List<PathPoint>>[];
		List<PathPoint?> centres = <PathPoint?>[];
		List<FlowchartElkBox?> labels = <FlowchartElkBox?>[];
		List<FlowEdge> t10076_l = edges;
		int t10077_n = t10076_l.length;
		for (int t10078_i = 0; t10078_i < t10077_n; t10078_i++) {
			FlowEdge edge = t10076_l[t10078_i];
			{
				routes.add(edge.points ?? (<PathPoint>[]));
				PathPoint? centre = ((((!edge.hasPosition) || (edge.label.length == 0)) || (!FlowchartElk.truthy(edge.width))) || (!FlowchartElk.truthy(edge.height))) ? null : (PathPoint.ofDoubleDouble(edge.x, edge.y));
				centres.add(centre);
				labels.add((centre != null) ? FlowchartElk.labelBox(centre!, edge.width, edge.height) : null);
			}
		}
		List<(FlowEdge, List<FlowchartElkStraightenedRun>)> changed = <(FlowEdge, List<FlowchartElkStraightenedRun>)>[];
		for (int index = 0; index < edges.length; index++) {
			List<PathPoint> original = routes[index];
			if (original.length < 5) {
				continue;
			}
			(List<PathPoint>, List<FlowchartElkStraightenedRun>) t10079_t = FlowchartElk.straightenTerminalJogs(original);
			List<PathPoint>? candidate = t10079_t.$1;
			List<FlowchartElkStraightenedRun>? runs = t10079_t.$2;
			if (identical(candidate!, original)) {
				continue;
			}
			FlowchartElkBox? label = labels[index];
			FlowchartElkBox? candidateLabel = label;
			PathPoint? candidateCentre = centres[index];
			PathPoint? t10080_p;
			PathPoint? t10081_p = null;
			if (((t10080_p = centres[index]) != null) && ((t10081_p = FlowchartElk.projectLabelOntoStraightenedRun(t10080_p!, runs!)) != null)) {
				candidateLabel = FlowchartElk.labelBox(t10081_p!, edges[index].width, edges[index].height);
				candidateCentre = t10081_p!;
			}
			int before = 0;
			int after = 0;
			int coveredBefore = 0;
			int coveredAfter = 0;
			for (int other = 0; other < routes.length; other++) {
				List<PathPoint> route = routes[other];
				if ((other == index) || (route.length < 2)) {
					continue;
				}
				before += FlowchartElk.crossingCount(original, route);
				after += FlowchartElk.crossingCount(candidate!, route);
				coveredBefore += (covers(route, label) ? 1 : 0) + (covers(original, labels[other]) ? 1 : 0);
				coveredAfter += (covers(route, candidateLabel) ? 1 : 0) + (covers(candidate!, labels[other]) ? 1 : 0);
			}
			if ((after > before) || (coveredAfter > coveredBefore)) {
				continue;
			}
			edges[index].points = candidate!;
			routes[index] = candidate!;
			labels[index] = candidateLabel;
			centres[index] = candidateCentre;
			changed.add((edges[index], runs!));
		}
		return changed;
	}

	static void separateOppositeEdgeLabels(List<FlowEdge> edges) {
		Map<String, List<FlowEdge>> byPair = <String, List<FlowEdge>>{};
		List<FlowEdge> t10082_l = edges;
		int t10083_n = t10082_l.length;
		for (int t10084_i = 0; t10084_i < t10083_n; t10084_i++) {
			FlowEdge edge = t10082_l[t10084_i];
			{
				if (((!edge.hasPosition) || (edge.label.length == 0)) || (!FlowchartElk.truthy(edge.width))) {
					continue;
				}
				(String, String) t10085_t = (StringCompareOrdinal.compareOrdinalStringString(edge.start, edge.end) <= 0) ? (edge.start, edge.end) : (edge.end, edge.start);
				String ends_1 = t10085_t.$1;
				String ends_2 = t10085_t.$2;
				String key = "${ends_1}\u0000${ends_2}";
				List<List<FlowEdge>?> bucket = List<List<FlowEdge>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<FlowEdge>>(byPair, key, bucket, null))) {
					byPair[key] = bucket[0] = <FlowEdge>[];
				}
				bucket[0]!.add(edge);
			}
		}
		for (final List<FlowEdge> bucket in byPair.values) {
			{
				if (bucket.length != 2) {
					continue;
				}
				FlowEdge? a = bucket[0];
				FlowEdge? b = bucket[1];
				if ((a!.y - b!.y).abs() > math.max(a!.height, b!.height)) {
					continue;
				}
				double required_ = ((a!.width / 2.0) + (b!.width / 2.0)) + 4.0;
				double current = b!.x - a!.x;
				double deficit = required_ - current.abs();
				if (!(deficit > 0.0)) {
					continue;
				}
				double t10086_p;
				double sign = ((((identical(t10086_p = FlowchartElk.jsSign(current), t10086_p)) || true) && (t10086_p != 0.0)) && (!t10086_p.isNaN)) ? t10086_p : 1.0;
				a!.x -= (sign * deficit) / 2.0;
				b!.x += (sign * deficit) / 2.0;
			}
		}
	}

	static List<FlowchartElkPlacedLabel> placedTerminalLabels(List<FlowEdge> edges) {
		List<FlowchartElkPlacedLabel> placed = <FlowchartElkPlacedLabel>[];
		List<FlowEdge> t10087_l = edges;
		int t10088_n = t10087_l.length;
		for (int t10089_i = 0; t10089_i < t10088_n; t10089_i++) {
			FlowEdge edge = t10087_l[t10089_i];
			{
				List<PathPoint>? points = edge.points;
				Map<String, PathPoint>? centers = null;
				if (((points == null) || (points!.length < 2)) || ((centers = edge.terminalLabelCenters) == null)) {
					continue;
				}
				for (final MapEntry(key: key, value: center) in centers!.entries) {
					{
						(double, double)? t10091_p;
						if ((t10091_p = FlowchartElk.terminalSizeFlowEdgeString(edge, key)) == null) {
							continue;
						}
						bool atStart = key.startsWith("start");
						int segment = atStart ? 0 : (points!.length - 2);
						PathPoint from = points![segment];
						PathPoint to = points![segment + 1];
						double length = JsMath.hypot(to.x - from.x, to.y - from.y);
						if (length == 0.0) {
							continue;
						}
						placed.add(FlowchartElkPlacedLabel.ofFlowEdgeStringPathPointDoubleDoubleBoolIntPathPointPathPointDouble(edge, key, center, t10091_p!.$1, t10091_p!.$2, atStart, segment, from, to, length));
					}
				}
			}
		}
		return placed;
	}

	static (double, double)? terminalSizeFlowEdgeString(FlowEdge edge, String key) {
		List<(String, double, double)> t10093_l = edge.terminalLabelSizes;
		int t10094_n = t10093_l.length;
		for (int t10095_i = 0; t10095_i < t10094_n; t10095_i++) {
			(String, double, double) t10096_e = t10093_l[t10095_i];
			String label_1 = t10096_e.$1;
			double label_2 = t10096_e.$2;
			double label_3 = t10096_e.$3;
			{
				if (label_1 == key) {
					return (label_2, label_3);
				}
			}
		}
		return null;
	}

	static void slideTerminalLabelsOffFrames(List<FlowEdge> edges, List<FlowNode> nodes) {
		FlowchartElkObstacles obstacles = FlowchartElkObstacles(edges, nodes);
		List<FlowchartElkPlacedLabel> t10097_l = FlowchartElk.placedTerminalLabels(edges);
		int t10098_n = t10097_l.length;
		for (int t10099_i = 0; t10099_i < t10098_n; t10099_i++) {
			FlowchartElkPlacedLabel label = t10097_l[t10099_i];
			{
				double width = label.width;
				double height = label.height;
				if (!obstacles.hitsFrame(FlowchartElk.labelBox(label.center, width, height), 0.0)) {
					continue;
				}
				(PathPoint, PathPoint) t10100_t = label.atStart ? (label.to, label.from) : (label.from, label.to);
				PathPoint far = t10100_t.$1;
				PathPoint end = t10100_t.$2;
				double dirX = (end.x - far.x) / label.length;
				double dirY = (end.y - far.y) / label.length;
				double along(PathPoint c) => ((c.x - end.x) * dirX) + ((c.y - end.y) * dirY);
				double halfExtent = ((dirX.abs() * width) + (dirY.abs() * height)) / 2.0;
				bool onSegment(PathPoint c) => ((along(c) + halfExtent) <= 0.0) && ((along(c) - halfExtent) >= (-label.length));
				for (int step = 1; (step.toDouble()) <= label.length; step++) {
					PathPoint? found = null;
					Int32List t10101_a = Int32List.fromList([step, -step]);
					int t10102_o = 0;
					int t10103_n = t10101_a.length;
					for (int t10104_i = 0; t10104_i < t10103_n; t10104_i++) {
						int shift = t10101_a[t10102_o + t10104_i];
						{
							PathPoint moved = PathPoint.ofDoubleDouble(label.center.x + ((shift.toDouble()) * dirX), label.center.y + ((shift.toDouble()) * dirY));
							if (onSegment(moved) && (!obstacles.blocked(FlowchartElk.labelBox(moved, width, height), label.edge, label.key, label.segment, 2.0))) {
								found = moved;
								break;
							}
						}
					}
					PathPoint? t10105_p;
					if ((t10105_p = found) != null) {
						label.edge.terminalLabelCenters![label.key] = t10105_p!;
						break;
					}
				}
			}
		}
	}

	static void putTerminalLabelsOnTheirSide(List<FlowEdge> edges, List<FlowNode> nodes) {
		FlowchartElkObstacles obstacles = FlowchartElkObstacles(edges, nodes);
		List<FlowchartElkPlacedLabel> t10106_l = FlowchartElk.placedTerminalLabels(edges);
		int t10107_n = t10106_l.length;
		for (int t10108_i = 0; t10108_i < t10107_n; t10108_i++) {
			FlowchartElkPlacedLabel label = t10106_l[t10108_i];
			{
				double normalX = (-(label.to.y - label.from.y)) / label.length;
				double normalY = (label.to.x - label.from.x) / label.length;
				double offset = ((label.center.x - label.from.x) * normalX) + ((label.center.y - label.from.y) * normalY);
				if ((offset == 0.0) || ((offset > 0.0) == label.key.endsWith("Right"))) {
					continue;
				}
				PathPoint mirrored = PathPoint.ofDoubleDouble(label.center.x - ((2.0 * offset) * normalX), label.center.y - ((2.0 * offset) * normalY));
				if (!obstacles.blocked(FlowchartElk.labelBox(mirrored, label.width, label.height), label.edge, label.key, label.segment, 0.0)) {
					label.edge.terminalLabelCenters![label.key] = mirrored;
				}
			}
		}
	}

	static void followMovedEndpoints(FlowEdge edge, PathPoint start, PathPoint end) {
		List<PathPoint>? points = null;
		Map<String, PathPoint>? centers = null;
		if ((!(((points = edge.points) != null) && (points!.length > 0))) || ((centers = edge.terminalLabelCenters) == null)) {
			return;
		}
		PathPoint movedStart = PathPoint.ofDoubleDouble(points![0].x - start.x, points![0].y - start.y);
		PathPoint movedEnd = PathPoint.ofDoubleDouble(points![points!.length - 1].x - end.x, points![points!.length - 1].y - end.y);
		List<String> t10112_l = List.of(<String>[...(centers!.keys)]);
		int t10113_n = t10112_l.length;
		for (int t10114_i = 0; t10114_i < t10113_n; t10114_i++) {
			String key = t10112_l[t10114_i];
			{
				PathPoint delta = key.startsWith("start") ? movedStart : movedEnd;
				PathPoint center = dictionaryGet<String, PathPoint>(centers!, key);
				centers![key] = PathPoint.ofDoubleDouble(center.x + delta.x, center.y + delta.y);
			}
		}
	}

	static void applyLineJumps(List<FlowEdge> edges, FlowchartDrawing drawing, MermaidValue? lineHops) {
		if (((lineHops != null) && (lineHops!.kind == 1)) && (lineHops!.boolean_ == false)) {
			return;
		}
		bool gap = ((lineHops != null) && (lineHops!.kind == 3)) && (lineHops!.string == "gap");
		Map<String, FlowchartEdgeDrawing> drawn = <String, FlowchartEdgeDrawing>{};
		List<FlowchartEdgeDrawing> t10119_l = drawing.edges;
		int t10120_n = t10119_l.length;
		for (int t10121_i = 0; t10121_i < t10120_n; t10121_i++) {
			FlowchartEdgeDrawing edge = t10119_l[t10121_i];
			{
				dictionaryTryAdd(drawn, edge.id, edge);
			}
		}
		Map<String, List<PathPoint>> firstPoints = <String, List<PathPoint>>{};
		List<FlowEdge> t10122_l = edges;
		int t10123_n = t10122_l.length;
		for (int t10124_i = 0; t10124_i < t10123_n; t10124_i++) {
			FlowEdge edge = t10122_l[t10124_i];
			{
				List<PathPoint>? points = null;
				if (((points = edge.points) != null) && (points!.length >= 2)) {
					dictionaryTryAdd(firstPoints, edge.id, points!);
				}
			}
		}
		List<LineJumpsEdge> geometries = <LineJumpsEdge>[];
		List<FlowEdge> t10127_l = edges;
		int t10128_n = t10127_l.length;
		for (int t10129_i = 0; t10129_i < t10128_n; t10129_i++) {
			FlowEdge edge = t10127_l[t10129_i];
			{
				List<PathPoint>? t10130_p;
				if ((((t10130_p = edge.points) != null) && (t10130_p!.length >= 2)) && drawn.containsKey(edge.id)) {
					geometries.add(LineJumpsEdge(edge.id, dictionaryGet<String, List<PathPoint>>(firstPoints, edge.id), edge.curve, edge.arrowTypeStart, edge.arrowTypeEnd));
				}
			}
		}
		for (final MapEntry(key: id, value: data) in LineJumps.apply(geometries, 6.0, gap).entries) {
			{
				FlowchartEdgeDrawing path = dictionaryGet<String, FlowchartEdgeDrawing>(drawn, id);
				path.pathData = data;
				path.pathBounds = (data.length > 0) ? PathBounds.measureString(data) : ShapeBounds.none;
			}
		}
	}
}
