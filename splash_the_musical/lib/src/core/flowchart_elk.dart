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
		List<FlowNode> t9673_l = layoutNodes;
		int t9674_n = t9673_l.length;
		for (int t9675_i = 0; t9675_i < t9674_n; t9675_i++) {
			FlowNode node = t9673_l[t9675_i];
			{
				nodes.add(node.clone());
			}
		}
		List<FlowEdge> edges = <FlowEdge>[];
		List<FlowEdge> t9676_l = layoutEdges;
		int t9677_n = t9676_l.length;
		for (int t9678_i = 0; t9678_i < t9677_n; t9678_i++) {
			FlowEdge edge = t9676_l[t9678_i];
			{
				edges.add(edge.clone());
			}
		}
		Map<FlowEdge, String> texts = <FlowEdge, String>{};
		List<FlowEdge> t9679_l = edges;
		int t9680_n = t9679_l.length;
		for (int t9681_i = 0; t9681_i < t9680_n; t9681_i++) {
			FlowEdge edge = t9679_l[t9681_i];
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
		List<FlowNode> t9682_l = nodes;
		int t9683_n = t9682_l.length;
		for (int t9684_i = 0; t9684_i < t9683_n; t9684_i++) {
			FlowNode node = t9682_l[t9684_i];
			{
				dictionaryTryAdd(byId, node.id, node);
			}
		}
		if (this._measure.handDrawn != null) {
			this._measure.handDrawn!.beginQueue();
		}
		List<FlowNode> t9685_l = nodes;
		int t9686_n = t9685_l.length;
		for (int t9687_i = 0; t9687_i < t9686_n; t9687_i++) {
			FlowNode node = t9685_l[t9687_i];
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
		List<FlowEdge> t9688_l = edges;
		int t9689_n = t9688_l.length;
		for (int t9690_i = 0; t9690_i < t9689_n; t9690_i++) {
			FlowEdge edge = t9688_l[t9690_i];
			{
				if (!FlowchartElk.hasEdgeLabel(edge)) {
					continue;
				}
				this._measure.edge(edge);
				List<(String, double, double)> sizes = <(String, double, double)>[];
				List<(String, String)> t9691_l = FlowchartElk.terminalLabels(edge);
				int t9692_n = t9691_l.length;
				for (int t9693_i = 0; t9693_i < t9692_n; t9693_i++) {
					(String, String) t9694_e = t9691_l[t9693_i];
					String key = t9694_e.$1;
					String text = t9694_e.$2;
					{
						(double, double) t9695_t = this.terminalSizeString(text!);
						double size_1 = t9695_t.$1;
						double size_2 = t9695_t.$2;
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
		int t9696_b = text.length + 8;
		StringBuffer output = StringBuffer();
		int i = 0;
		while (i < text.length) {
			int c = text.codeUnitAt(i);
			int? t9697_p = null;
			if ((c == 35) && ((t9697_p = FlowchartElk.entity(text, i)) != null)) {
				Uint16List inner_a = chars(text);
				int inner_o = i + 1;
				int inner_n = (t9697_p! - i) - 1;
				(((((output..write((CharSpan.containsAnyExceptCharSpanCharSpan(inner_a, inner_o, inner_n, chars("0123456789"), 0, 10) ? "\ufb02\u00b0" : "\ufb02\u00b0\u00b0") ?? "")))..write((String.fromCharCodes(inner_a, inner_o, inner_o + inner_n)) ?? "")))..write("\u00b6\u00df" ?? ""));
				i = t9697_p! + 1;
			} else {
				int? t9698_p = null;
				if ((c == 60) && ((t9698_p = FlowchartElk.lineBreak(text, i)) != null)) {
					(output..write("<br>" ?? ""));
					i = t9698_p!;
				} else {
					int t9699_p = 0;
					int t9700_p = 0;
					if ((((c == 60) && ((i + 1) < text.length)) && (CharIsAscii.isAsciiLetter(text.codeUnitAt(i + 1)) || ((((t9699_p = text.codeUnitAt(i + 1)) == 47) || (t9699_p == 33)) || (t9699_p == 63)))) && ((t9700_p = text.indexOf(String.fromCharCode(62), i + 1)) > 0)) {
						StringBuilderMembers.append(output, text, i, (t9700_p + 1) - i);
						i = t9700_p + 1;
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
		int t9701_b = text.length;
		StringBuffer output = StringBuffer();
		int i = 0;
		while (i < text.length) {
			int? t9702_p = null;
			if ((text.codeUnitAt(i) == 60) && ((t9702_p = FlowchartElk.lineBreak(text, i)) != null)) {
				(output..writeCharCode(10));
				i = t9702_p!;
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
		double? t9703_p;
		options["elk.layered.layering.coffmanGraham.layerBound"] = ((t9703_p = elk.layeringLayerBound) != null) ? JsNumber.toString_(t9703_p!) : null;
		options["elk.layered.wrapping.multiEdge.improveCuts"] = "true";
		options["elk.layered.wrapping.multiEdge.improveWrappedEdges"] = "true";
		options["elk.layered.edgeRouting.selfLoopDistribution"] = "EQUALLY";
		options["elk.layered.mergeHierarchyEdges"] = "true";
		options["elk.spacing.portsSurrounding"] = "[top=12,left=12,bottom=12,right=12]";
		ElkGraphNode t9704_new = ElkGraphNode();
		t9704_new.id = "root";
		t9704_new.layoutOptions = options;
		t9704_new.children = <ElkGraphNode>[];
		return t9704_new;
	}

	static String? bool_(bool? value) {
		return (value != null) ? (value! ? "true" : "false") : null;
	}

	static String? parentOf(FlowNode node) {
		return ((node.parentId ?? "").isEmpty) ? null : node.parentId!;
	}

	static void addSubGraphs(List<FlowNode> nodes, ElkGraph graph) {
		List<FlowNode> t9705_l = nodes;
		int t9706_n = t9705_l.length;
		for (int t9707_i = 0; t9707_i < t9706_n; t9707_i++) {
			FlowNode subgraph = t9705_l[t9707_i];
			{
				if (!subgraph.isGroup) {
					continue;
				}
				List<FlowNode> t9708_l = nodes;
				int t9709_n = t9708_l.length;
				for (int t9710_i = 0; t9710_i < t9709_n; t9710_i++) {
					FlowNode node = t9708_l[t9710_i];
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
		List<FlowNode> t9711_l = nodes;
		int t9712_n = t9711_l.length;
		for (int t9713_i = 0; t9713_i < t9712_n; t9713_i++) {
			FlowNode node = t9711_l[t9713_i];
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
				Map<String, String?>? t9714_c;
				if ((!node.isGroup) && node.spreadPorts) {
					Map<String, String?> t9715_new = <String, String?>{};
					t9715_new["elk.portAlignment.default"] = "CENTER";
					t9714_c = t9715_new;
				} else {
					t9714_c = null;
				}
				child.layoutOptions = t9714_c;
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
		List<FlowEdge> t9716_l = edges;
		int t9717_n = t9716_l.length;
		for (int t9718_i = 0; t9718_i < t9717_n; t9718_i++) {
			FlowEdge edge = t9716_l[t9718_i];
			{
				ElkGraphEdge elkEdge = ElkGraphEdge();
				elkEdge.edge = edge;
				elkEdge.source = edge.start;
				elkEdge.target = edge.end;
				elkEdge.declared = graph.edges.length;
				elkEdge.labels.add(ElkGraphLabel(dictionaryGet<FlowEdge, String>(texts, edge), edge.width, edge.height, FlowchartElk.centerLabelOptions.cast<(String, String)>(), null));
				if (algorithm == "elk.layered") {
					List<(String, double, double)> t9719_l = edge.terminalLabelSizes;
					int t9720_n = t9719_l.length;
					for (int t9721_i = 0; t9721_i < t9720_n; t9721_i++) {
						(String, double, double) t9722_e = t9719_l[t9721_i];
						String label_1 = t9722_e.$1;
						double label_2 = t9722_e.$2;
						double label_3 = t9722_e.$3;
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
		List<FlowNode> t9723_l = nodes;
		int t9724_n = t9723_l.length;
		for (int t9725_i = 0; t9725_i < t9724_n; t9725_i++) {
			FlowNode n = t9723_l[t9725_i];
			{
				List<ElkGraphNode?> node = List<ElkGraphNode?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, ElkGraphNode>(graph.nodes, n.id, node, null))) || (!parents.contains(node[0]!.id))) {
					continue;
				}
				FlowNode source = node[0]!.node!;
				(double, double) t9726_t = source.isGroup ? FlowchartElk.labelData(source) : (50.0, 50.0);
				double labelWidth = t9726_t.$1;
				double labelHeight = t9726_t.$2;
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
			(double, double) t9730_t = FlowchartElk.labelData(node);
			double labelW = t9730_t.$1;
			double labelH = t9730_t.$2;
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
				List<(String, String)?> t9731_a = FlowchartElk.RectpackingOptions;
				int t9732_o = 0;
				int t9733_n = FlowchartElk.RectpackingOptions.length;
				for (int t9734_i = 0; t9734_i < t9733_n; t9734_i++) {
					(String, String) option = t9731_a[t9732_o + t9734_i]!;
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
		List<ElkGraphEdge> t9735_l = graph.edges;
		int t9736_n = t9735_l.length;
		for (int t9737_i = 0; t9737_i < t9736_n; t9737_i++) {
			ElkGraphEdge edge = t9735_l[t9737_i];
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
		List<String?> t9739_a = FlowchartElk.ContainerAlgorithmOverrides;
		int t9740_o = 0;
		int t9741_n = FlowchartElk.ContainerAlgorithmOverrides.length;
		for (int t9742_i = 0; t9742_i < t9741_n; t9742_i++) {
			String key = t9739_a[t9740_o + t9742_i]!;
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
		List<String> t9745_l = levelOrder;
		int t9746_n = t9745_l.length;
		for (int t9747_i = 0; t9747_i < t9746_n; t9747_i++) {
			String name = t9745_l[t9747_i];
			{
				List<(int, String, String, bool)> level = dictionaryGet<String, List<(int, String, String, bool)>>(levels, name);
				Map<String, List<(int, String, String, bool)>> successors = <String, List<(int, String, String, bool)>>{};
				List<String> order = <String>[];
				Map<String, int> inDegree = <String, int>{};
				List<(int, String, String, bool)> t9748_l = level;
				int t9749_n = t9748_l.length;
				for (int t9750_i = 0; t9750_i < t9749_n; t9750_i++) {
					(int, String, String, bool) t9751_e = t9748_l[t9750_i];
					int edge_1 = t9751_e.$1;
					String edge_2 = t9751_e.$2;
					String edge_3 = t9751_e.$3;
					bool edge_4 = t9751_e.$4;
					{
						List<String?> t9752_a = <String?>[edge_2, edge_3];
						int t9753_o = 0;
						int t9754_n = t9752_a.length;
						for (int t9755_i = 0; t9755_i < t9754_n; t9755_i++) {
							String node = t9752_a[t9753_o + t9755_i]!;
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
				List<String> t9756_l = order;
				int t9757_n = t9756_l.length;
				for (int t9758_i = 0; t9758_i < t9757_n; t9758_i++) {
					String node = t9756_l[t9758_i];
					{
						if ((dictionaryGet<String, int>(inDegree, node)) == 0) {
							roots.add(node);
						}
					}
				}
				listAddRange(roots, order);
				List<String> t9759_l = roots;
				int t9760_n = t9759_l.length;
				for (int t9761_i = 0; t9761_i < t9760_n; t9761_i++) {
					String root = t9759_l[t9761_i];
					{
						if (state.containsKey(root)) {
							continue;
						}
						state[root] = 1;
						List<(String, int)> stack_ = <(String, int)>[(root, 0)];
						while (stack_.length > 0) {
							(String, int) t9762_t = stack_[stack_.length - 1];
							String? node = t9762_t.$1;
							int next = t9762_t.$2;
							List<(int, String, String, bool)> outgoing = dictionaryGet<String, List<(int, String, String, bool)>>(successors, node!);
							if (next >= outgoing.length) {
								state[node!] = 2;
								stack_.removeAt(stack_.length - 1);
								continue;
							}
							stack_[stack_.length - 1] = (node!, next + 1);
							(int, String, String, bool) t9763_t = outgoing[next];
							int edge_1 = t9763_t.$1;
							String edge_2 = t9763_t.$2;
							String edge_3 = t9763_t.$3;
							bool edge_4 = t9763_t.$4;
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
				String t9764_d = edge.target;
				String t9765_d = edge.source;
				edge.source = t9764_d;
				edge.target = t9765_d;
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
		List<int> t9766_l = order;
		int t9767_n = t9766_l.length;
		for (int t9768_i = 0; t9768_i < t9767_n; t9768_i++) {
			int index = t9766_l[t9768_i];
			{
				ordered.add(edges[index]);
			}
		}
		graph.edges = ordered;
	}

	static void applyCyclicEntryConstraint(List<FlowNode> nodes, List<FlowEdge> edges, ElkGraph graph) {
		List<String> t9769_l = FlowchartElk.cyclicEntryNodes(nodes, edges);
		int t9770_n = t9769_l.length;
		for (int t9771_i = 0; t9771_i < t9770_n; t9771_i++) {
			String id = t9769_l[t9771_i];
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
		List<FlowNode> t9772_l = nodes;
		int t9773_n = t9772_l.length;
		for (int t9774_i = 0; t9774_i < t9773_n; t9774_i++) {
			FlowNode node = t9772_l[t9774_i];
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
		List<List<String>> t9775_l = groups;
		int t9776_n = t9775_l.length;
		for (int t9777_i = 0; t9777_i < t9776_n; t9777_i++) {
			List<String> ids = t9775_l[t9777_i];
			{
				Set<String> idSet = Set.of(ids);
				Map<String, int> inDegree = <String, int>{};
				List<String> t9778_l = ids;
				int t9779_n = t9778_l.length;
				for (int t9780_i = 0; t9780_i < t9779_n; t9780_i++) {
					String id = t9778_l[t9780_i];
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
				List<FlowEdge> t9781_l = edges;
				int t9782_n = t9781_l.length;
				for (int t9783_i = 0; t9783_i < t9782_n; t9783_i++) {
					FlowEdge edge = t9781_l[t9783_i];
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
				List<String> t9784_l = ids;
				int t9785_n = t9784_l.length;
				for (int t9786_i = 0; t9786_i < t9785_n; t9786_i++) {
					String id = t9784_l[t9786_i];
					{
						if (component.containsKey(id)) {
							continue;
						}
						Stack<String> stack_ = Stack<String>();
						stack_.push(id);
						component[id] = componentCount;
						while (stack_.count > 0) {
							List<String> t9787_l = dictionaryGet<String, List<String>>(neighbors, stack_.pop());
							int t9788_n = t9787_l.length;
							for (int t9789_i = 0; t9789_i < t9788_n; t9789_i++) {
								String next = t9787_l[t9789_i];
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
				List<String> t9790_l = ids;
				int t9791_n = t9790_l.length;
				for (int t9792_i = 0; t9792_i < t9791_n; t9792_i++) {
					String id = t9790_l[t9792_i];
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
				List<(String, String)> t9793_l = internalEdges;
				int t9794_n = t9793_l.length;
				for (int t9795_i = 0; t9795_i < t9794_n; t9795_i++) {
					(String, String) t9796_e = t9793_l[t9795_i];
					String source = t9796_e.$1;
					String target = t9796_e.$2;
					{
						if (FlowchartElk.reaches(forward, target!, source!)) {
							continue;
						}
						(dictionaryGet<String, List<String>>(forward, source!)).add(target!);
						residual[target!] = (dictionaryGet<String, int>(residual, target!)) + 1;
					}
				}
				List<bool> nominated = List<bool>.filled(componentCount, false);
				List<String> t9797_l = ids;
				int t9798_n = t9797_l.length;
				for (int t9799_i = 0; t9799_i < t9798_n; t9799_i++) {
					String id = t9797_l[t9799_i];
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
		List<String> t9800_l = entries;
		int t9801_n = t9800_l.length;
		for (int t9802_i = 0; t9802_i < t9801_n; t9802_i++) {
			String entry = t9800_l[t9802_i];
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
			List<String> t9803_l = dictionaryGet<String, List<String>>(forward, current);
			int t9804_n = t9803_l.length;
			for (int t9805_i = 0; t9805_i < t9804_n; t9805_i++) {
				String next = t9803_l[t9805_i];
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
		} catch (t9806_e) {
			if (t9806_e is ElkLayoutException) {
				ElkLayoutException e = t9806_e;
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
		List<String?> t9812_a = FlowchartElk.SpacingKeys;
		int t9813_o = 0;
		int t9814_n = FlowchartElk.SpacingKeys.length;
		for (int t9815_i = 0; t9815_i < t9814_n; t9815_i++) {
			String key = t9812_a[t9813_o + t9815_i]!;
			{
				double? t9816_p;
				if ((t9816_p = FlowchartElk.number(engine[key])) != null) {
					engine[key] = FlowchartElk.format(t9816_p! * spacing);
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
		bool t9821_b = value != null;
		if (t9821_b) {
			Uint16List t9817_a = chars(value!);
			int t9818_p = CharSpan.trimCharSpan(t9817_a, 0, value!.length);
			int t9819_o = t9818_p ~/ 67108864;
			int t9820_n = t9818_p % 67108864;
			t9821_b = doubleTryParseSpan(t9817_a, t9819_o, t9820_n, 167, number);
		}
		return t9821_b ? number[0] : null;
	}

	FlowchartDrawing layOutWith(ILayoutEngine engine, List<FlowNode> nodes, List<FlowEdge> edges, String direction, double nodeSpacing, double rankSpacing, FlowchartDagre painter, DiagramRenderContext context) {
		if (GraphDrawing.edgeClimbsParentCycle(nodes, edges)) {
			throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "A group holds itself, so the layout ${engine.name} cannot lay out the diagram.", 0, 0));
		}
		ElkGraph graph = this.input(nodes, edges, direction, context.config, "elk.layered");
		List<int>? closed = (engine is PeleLayoutEngine) ? (<int>[]) : null;
		(LayoutGraph, Map<String, int>) t9822_t = FlowchartElk.hostGraph(graph, direction, nodeSpacing, rankSpacing, closed);
		LayoutGraph? host = t9822_t.$1;
		Map<String, int>? groups = t9822_t.$2;
		int nodeCount = host!.nodes.length;
		int groupCount = host!.groups.length;
		ResourceGuard.nodesAfterLayout((nodeCount + groupCount) + 1, context.limits);
		FlowchartElk.call(engine, host!, context, closed);
		FlowchartDrawing drawing = FlowchartElk.drawPlaced(graph, FlowchartElk.hostResult(engine.name, graph, host!, groups!, nodeCount, groupCount), painter);
		FlowchartTitleClearing.apply(drawing);
		drawing.labelTags = engine is PeleLayoutEngine;
		return drawing;
	}

	static void call(ILayoutEngine engine, LayoutGraph graph, DiagramRenderContext context, List<int>? closed) {
		Checkpoint checkpoint = context.checkpoint;
		checkpoint.check(0, 0);
		if (engine is PeleLayoutEngine) {
			FlowchartElk.callPele(engine as PeleLayoutEngine, graph, context, closed, checkpoint);
		} else {
			FlowchartElk.callWithDeadline(checkpoint, (CancellationToken token) => engine.layout(graph, token));
		}
		checkpoint.check(0, 0);
	}

	static void callPele(PeleLayoutEngine engine, LayoutGraph graph, DiagramRenderContext context, List<int>? closed, Checkpoint checkpoint) {
		DreadConfig dread = context.config.dread;
		DagreScratch? pool = (context.scratch == null) ? null : context.scratch!.dagre;
		bool byLevels = (context.collapsedGroups != null) || ((closed != null) && (closed!.length > 0));
		FlowchartElk.callWithDeadline(checkpoint, (CancellationToken token) => engine.layoutWithLayoutGraphDagreScratchDreadConfigBoolCancellationToken(graph, pool, dread, byLevels, token));
	}

	static void callWithDeadline(Checkpoint checkpoint, void Function(CancellationToken) call) {
		CancellationTokenSource? deadline = checkpoint.deadlineSource();
		try {
			try {
				call((deadline == null) ? checkpoint.cancellationToken : deadline!.token);
			} catch (t9824_e) {
				if (t9824_e is OperationCanceledException) {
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
		List<ElkGraphEdge> t9827_l = graph.edges;
		int t9828_n = t9827_l.length;
		for (int t9829_i = 0; t9829_i < t9828_n; t9829_i++) {
			ElkGraphEdge edge = t9827_l[t9829_i];
			{
				(String, String) t9830_t = edge.layoutReversed ? (edge.target, edge.source) : (edge.source, edge.target);
				String? start = t9830_t.$1;
				String? end = t9830_t.$2;
				List<LayoutLabel> labels = <LayoutLabel>[];
				List<ElkGraphLabel> t9831_l = edge.labels;
				int t9832_n = t9831_l.length;
				for (int t9833_i = 0; t9833_i < t9832_n; t9833_i++) {
					ElkGraphLabel label = t9831_l[t9833_i];
					{
						LayoutLabel t9834_new = LayoutLabel();
						t9834_new.placement = FlowchartElk.hostPlacement(label);
						t9834_new.width = label.width;
						t9834_new.height = label.height;
						labels.add(t9834_new);
					}
				}
				LayoutEdge t9835_new = LayoutEdge();
				t9835_new.id = edge.id;
				t9835_new.source = dictionaryGetValueOrDefault<String, int>(nodes, start!, -1);
				t9835_new.target = dictionaryGetValueOrDefault<String, int>(nodes, end!, -1);
				t9835_new.sourceGroup = dictionaryGetValueOrDefault<String, int>(groups, start!, -1);
				t9835_new.targetGroup = dictionaryGetValueOrDefault<String, int>(groups, end!, -1);
				t9835_new.minLength = edge.edge.minLen;
				t9835_new.invisible = edge.edge.stroke == 3;
				t9835_new.line = FlowchartElk.hostLine(edge.edge);
				t9835_new.sourceMarker = MarkerLengths.of(edge.edge.arrowTypeStart);
				t9835_new.targetMarker = MarkerLengths.of(edge.edge.arrowTypeEnd);
				t9835_new.labels = labels;
				t9835_new.declared = edge.declared;
				host.edges.add(t9835_new);
			}
		}
		return (host, groups);
	}

	static int hostLine(FlowEdge edge) {
		int t9836_s;
		return ((t9836_s = edge.stroke) == 3) ? 4 : ((edge.pattern == "dashed") ? 3 : (((edge.pattern == "dotted") || (edge.stroke == 2)) ? 2 : ((t9836_s == 1) ? 1 : 0)));
	}

	static void addHostChildren(ElkGraph graph, ElkGraphNode parent, int group, LayoutGraph host, Map<String, int> nodes, Map<String, int> groups, List<int>? closed) {
		int firstRank = -1;
		List<ElkGraphNode> t9837_l = parent.children ?? (<ElkGraphNode>[]);
		int t9838_n = t9837_l.length;
		for (int t9839_i = 0; t9839_i < t9838_n; t9839_i++) {
			ElkGraphNode child = t9837_l[t9839_i];
			{
				FlowNode node = child.node!;
				if (node.isGroup) {
					(double, double) t9840_t = FlowchartElk.paintsTitle(node.shape) ? FlowchartElk.labelData(node) : (0.0, 0.0);
					double labelWidth = t9840_t.$1;
					double labelHeight = t9840_t.$2;
					int index = host.groups.length;
					LayoutGroup t9841_new = LayoutGroup();
					t9841_new.id = graph.engineId(child);
					t9841_new.group = group;
					t9841_new.labelWidth = labelWidth;
					t9841_new.labelHeight = labelHeight;
					t9841_new.padding = 24.0;
					t9841_new.direction = ((node.dir ?? "").isEmpty) ? null : FlowchartElk.hostDirection(node.dir!);
					host.groups.add(t9841_new);
					if (!nodes.containsKey(child.id)) {
						dictionaryTryAdd(groups, child.id, index);
					}
					if (group >= 0) {
						host.groups[group].groups.add(index);
					}
					FlowchartElk.addHostChildren(graph, child, index, host, nodes, groups, closed);
				} else {
					int index = host.nodes.length;
					LayoutNode t9842_new = LayoutNode();
					t9842_new.id = graph.engineId(child);
					t9842_new.width = child.width ?? 0.0;
					t9842_new.height = child.height ?? 0.0;
					t9842_new.group = group;
					t9842_new.outline = FlowchartElk.outline(node)?.cast<LayoutPoint>();
					host.nodes.add(t9842_new);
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
		List<(String, String)> t9844_l = label.layoutOptions;
		int t9845_n = t9844_l.length;
		for (int t9846_i = 0; t9846_i < t9845_n; t9846_i++) {
			(String, String) option = t9844_l[t9846_i];
			{
				if (option.$1 == "edgeLabels.placement") {
					String t9847_s;
					return ((t9847_s = option.$2) == "HEAD") ? 1 : ((t9847_s == "TAIL") ? 2 : 0);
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
		List<LayoutNode> t9848_l = host.nodes;
		int t9849_n = t9848_l.length;
		for (int t9850_i = 0; t9850_i < t9849_n; t9850_i++) {
			LayoutNode node = t9848_l[t9850_i];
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
			List<LayoutPoint> t9851_l = edge.points;
			int t9852_n = t9851_l.length;
			for (int t9853_i = 0; t9853_i < t9852_n; t9853_i++) {
				LayoutPoint point = t9851_l[t9853_i];
				{
					FlowchartElk.finite(name, point.x, point.y, "the edge ${edge.id}");
				}
			}
			int first = 0;
			int last = edge.points.length - 1;
			(double, double, double, double) t9854_t = FlowchartElk.endBox(host, edge.source, edge.sourceGroup);
			double source_1 = t9854_t.$1;
			double source_2 = t9854_t.$2;
			double source_3 = t9854_t.$3;
			double source_4 = t9854_t.$4;
			(double, double, double, double) t9855_t = FlowchartElk.endBox(host, edge.target, edge.targetGroup);
			double target_1 = t9855_t.$1;
			double target_2 = t9855_t.$2;
			double target_3 = t9855_t.$3;
			double target_4 = t9855_t.$4;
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
		for (final MapEntry(value: t9856_v) in output.vertices.entries) {
			{
				t9856_v.placed = true;
			}
		}
		FlowchartElk.markUnplaced(graph);
		FlowchartElk.applyNodePositions(graph.root.children ?? (<ElkGraphNode>[]), output, 0.0, 0.0);
		FlowchartElk.applyEdgeLayout(output, false, true);
		return FlowchartElk.paint(graph, painter);
	}

	static FlowchartDrawing paint(ElkGraph graph, FlowchartDagre painter) {
		FlowchartDrawing drawing = FlowchartDrawing();
		List<FlowNode> t9858_l = FlowchartElk.orderNodesForPaint(graph.layoutNodes);
		int t9859_n = t9858_l.length;
		for (int t9860_i = 0; t9860_i < t9859_n; t9860_i++) {
			FlowNode node = t9858_l[t9860_i];
			{
				if (node.isGroup) {
					drawing.clusters.add(painter.insertCluster(node));
				}
			}
		}
		List<FlowNode> t9861_l = graph.layoutNodes;
		int t9862_n = t9861_l.length;
		for (int t9863_i = 0; t9863_i < t9862_n; t9863_i++) {
			FlowNode node = t9861_l[t9863_i];
			{
				if (!node.isGroup) {
					painter.addNode(drawing, node);
				}
			}
		}
		List<FlowEdge> t9864_l = graph.layoutEdges;
		int t9865_n = t9864_l.length;
		for (int t9866_i = 0; t9866_i < t9865_n; t9866_i++) {
			FlowEdge edge = t9864_l[t9866_i];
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
		List<FlowNode> t9867_l = nodes;
		int t9868_n = t9867_l.length;
		for (int t9869_i = 0; t9869_i < t9868_n; t9869_i++) {
			FlowNode node = t9867_l[t9869_i];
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
		List<(int, int, int)> t9870_l = keyed;
		int t9871_n = t9870_l.length;
		for (int t9872_i = 0; t9872_i < t9871_n; t9872_i++) {
			(int, int, int) t9873_e = t9870_l[t9872_i];
			int index = t9873_e.$3;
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
		List<ElkGraphNode> t9874_l = nodes;
		int t9875_n = t9874_l.length;
		for (int t9876_i = 0; t9876_i < t9875_n; t9876_i++) {
			ElkGraphNode elk = t9874_l[t9876_i];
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
		List<ElkGraphNode> t9877_l = node.children ?? (<ElkGraphNode>[]);
		int t9878_n = t9877_l.length;
		for (int t9879_i = 0; t9879_i < t9878_n; t9879_i++) {
			ElkGraphNode child = t9877_l[t9879_i];
			{
				into.add(child.id);
				FlowchartElk.collectDescendantIds(child, into);
			}
		}
	}

	static List<PathPoint> internalEdgePoints(FlowchartElkOutput output, Set<String> descendants, String groupId) {
		List<PathPoint> points = <PathPoint>[];
		List<ElkGraphEdge> t9880_l = output.graph.edges;
		int t9881_n = t9880_l.length;
		for (int t9882_i = 0; t9882_i < t9881_n; t9882_i++) {
			ElkGraphEdge edge = t9880_l[t9882_i];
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
		List<ElkGraphNode> t9883_l = nodes;
		int t9884_n = t9883_l.length;
		for (int t9885_i = 0; t9885_i < t9884_n; t9885_i++) {
			ElkGraphNode elk = t9883_l[t9885_i];
			{
				FlowNode? t9886_p;
				if (!(((t9886_p = elk.node) != null) && (t9886_p!.isGroup == true))) {
					continue;
				}
				List<ElkGraphNode> children = elk.children ?? (<ElkGraphNode>[]);
				FlowchartElk.evenGroupFrames(children, output);
				FlowchartElkVertex? group = output.vertices[elk.id];
				List<FlowchartElkVertex> boxes = <FlowchartElkVertex>[];
				List<ElkGraphNode> t9888_l = children;
				int t9889_n = t9888_l.length;
				for (int t9890_i = 0; t9890_i < t9889_n; t9890_i++) {
					ElkGraphNode child = t9888_l[t9890_i];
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
				List<FlowchartElkVertex> t9894_l = boxes;
				int t9895_n = t9894_l.length;
				for (int t9896_i = 0; t9896_i < t9895_n; t9896_i++) {
					FlowchartElkVertex box = t9894_l[t9896_i];
					{
						minX = math.min(minX, math.min(box.posX, box.posX + box.width));
						maxX = math.max(maxX, math.max(box.posX, box.posX + box.width));
						maxY = math.max(maxY, math.max(box.posY, box.posY + box.height));
					}
				}
				List<PathPoint> t9897_l = lane;
				int t9898_n = t9897_l.length;
				for (int t9899_i = 0; t9899_i < t9898_n; t9899_i++) {
					PathPoint point = t9897_l[t9899_i];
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
		(double, double)? t9900_p;
		if ((t9900_p = node[0]!.elkOrigin) != null) {
			return PathPoint.ofDoubleDouble(t9900_p!.$1, t9900_p!.$2);
		}
		return node[0]!.hasOffset ? (PathPoint.ofDoubleDouble(node[0]!.posX, node[0]!.posY)) : (PathPoint.ofDoubleDouble(0.0, 0.0));
	}

	static void applyEdgeLayout(FlowchartElkOutput output, bool straightenEdges, bool placed) {
		List<FlowEdge> edges = output.graph.layoutEdges;
		List<FlowchartElkTerminalLabelPort> terminalLabelPorts = <FlowchartElkTerminalLabelPort>[];
		List<FlowEdge> t9901_l = edges;
		int t9902_n = t9901_l.length;
		for (int t9903_i = 0; t9903_i < t9902_n; t9903_i++) {
			FlowEdge edge = t9901_l[t9903_i];
			{
				edge.terminalLabelCenters = null;
			}
		}
		Set<String> aligned = <String>{};
		List<ElkGraphEdge> aligning = placed ? (<ElkGraphEdge>[]) : output.graph.edges;
		List<ElkGraphEdge> t9904_l = aligning;
		int t9905_n = t9904_l.length;
		for (int t9906_i = 0; t9906_i < t9905_n; t9906_i++) {
			ElkGraphEdge elkEdge = t9904_l[t9906_i];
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
		List<ElkGraphEdge> t9907_l = output.graph.edges;
		int t9908_n = t9907_l.length;
		for (int t9909_i = 0; t9909_i < t9908_n; t9909_i++) {
			ElkGraphEdge elkEdge = t9907_l[t9909_i];
			{
				List<FlowEdge?> layoutEdge = List<FlowEdge?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, FlowEdge>(output.edgeById, elkEdge.id, layoutEdge, null))) {
					continue;
				}
				bool reversed = elkEdge.layoutReversed;
				(String, String) t9910_t = reversed ? (elkEdge.target, elkEdge.source) : (elkEdge.source, elkEdge.target);
				String? startId = t9910_t.$1;
				String? endId = t9910_t.$2;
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
					ElkResultBox t9913_p = ElkResultBox();
					List<ElkResultBox> t9912_p;
					ElkResultRoute? t9911_p = null;
					if (placed && (((t9911_p = route[0]) != null) && (((t9912_p = t9911_p!.labels) != null) && ((t9912_p.length >= 1) && ((identical(t9913_p = t9912_p[0], t9913_p)) || true))))) {
						PathPoint at = FlowchartElk.calcOffset(elkEdge.edge.start, elkEdge.edge.end, output);
						layoutEdge[0]!.x = (t9913_p.x + at.x) + (t9913_p.width / 2.0);
						layoutEdge[0]!.y = (t9913_p.y + at.y) + (t9913_p.height / 2.0);
					}
					layoutEdge[0]!.hasPosition = true;
					continue;
				}
				PathPoint offset = FlowchartElk.calcOffset(elkEdge.edge.start, elkEdge.edge.end, output);
				List<PathPoint> points = <PathPoint>[];
				List<ElkPoint> t9914_l = route[0]!.points;
				int t9915_n = t9914_l.length;
				for (int t9916_i = 0; t9916_i < t9915_n; t9916_i++) {
					ElkPoint point = t9914_l[t9916_i];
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
			List<(FlowEdge, List<FlowchartElkStraightenedRun>)> t9918_l = FlowchartElk.straightenEdgeTerminals(edges);
			int t9919_n = t9918_l.length;
			for (int t9920_i = 0; t9920_i < t9919_n; t9920_i++) {
				(FlowEdge, List<FlowchartElkStraightenedRun>) t9921_e = t9918_l[t9920_i];
				FlowEdge edge = t9921_e.$1;
				List<FlowchartElkStraightenedRun> runs = t9921_e.$2;
				{
					if (!edge!.hasPosition) {
						continue;
					}
					PathPoint? t9922_p;
					if ((t9922_p = FlowchartElk.projectLabelOntoStraightenedRun(PathPoint.ofDoubleDouble(edge!.x, edge!.y), runs!)) != null) {
						edge!.x = t9922_p!.x;
						edge!.y = t9922_p!.y;
					}
				}
			}
		}
		List<FlowchartElkTerminalLabelPort> t9923_l = terminalLabelPorts;
		int t9924_n = t9923_l.length;
		for (int t9925_i = 0; t9925_i < t9924_n; t9925_i++) {
			FlowchartElkTerminalLabelPort t9926_e = t9923_l[t9925_i];
			FlowEdge? edge = t9926_e.edge;
			PathPoint start = t9926_e.start;
			PathPoint end = t9926_e.end;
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
		ShapePoint center = ShapePoint.ofDoubleDouble(node.node.x, node.node.y);
		ShapePoint found = geometry!.intersectFrom(center, ShapePoint.ofDoubleDouble(point.x, point.y));
		if (node.placed && FlowchartElk.offLine(center, point, found)) {
			found = ShapeIntersect.rectPoint(center, geometry!.width, geometry!.height, ShapePoint.ofDoubleDouble(point.x, point.y));
		}
		return PathPoint.ofDoubleDouble(found.x, found.y);
	}

	static bool offLine(ShapePoint center, PathPoint point, ShapePoint found) {
		double dx = point.x - center.x;
		double dy = point.y - center.y;
		double length = math.sqrt((dx * dx) + (dy * dy));
		return (length > 0.0) && ((((dx * (found.y - center.y)) - (dy * (found.x - center.x))).abs() / length) > 1.0);
	}

	static PathPoint? tryNodeIntersect(FlowchartElkVertex node, FlowchartElkBounds bounds, PathPoint outside) {
		PathPoint? t9928_p;
		if ((t9928_p = FlowchartElk.intersect(node, outside)) == null) {
			return null;
		}
		if (((outside.x < bounds.x) && (t9928_p!.x > bounds.x)) || ((outside.x > bounds.x) && (t9928_p!.x < bounds.x))) {
			return null;
		}
		return (JsMath.hypot(outside.x - t9928_p!.x, outside.y - t9928_p!.y) <= 1.0) ? null : t9928_p!;
	}

	static PathPoint computeNodeIntersection(FlowchartElkVertex node, FlowchartElkBounds bounds, PathPoint outside, PathPoint center) {
		PathPoint outside2 = FlowchartElk.ensureTrulyOutside(bounds, outside);
		return FlowchartElk.tryNodeIntersect(node, bounds, outside2) ?? FlowchartElk.intersection(bounds, outside2, FlowchartElk.makeInsidePoint(bounds, outside2, center));
	}

	static bool insideOutline(FlowchartElkVertex node, PathPoint centre, PathPoint probe) {
		PathPoint? t9929_p;
		if ((t9929_p = FlowchartElk.intersect(node, probe)) == null) {
			return false;
		}
		double probeDistance = JsMath.hypot(probe.x - centre.x, probe.y - centre.y);
		double outlineDistance = JsMath.hypot(t9929_p!.x - centre.x, t9929_p!.y - centre.y);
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
		(PathPoint, bool) t9930_t = FlowchartElk.candidateBorderPoint(previous, startNode, true);
		PathPoint startCandidate = t9930_t.$1;
		bool startCenter = t9930_t.$2;
		(PathPoint, bool) t9931_t = FlowchartElk.candidateBorderPoint(previous, endNode, false);
		PathPoint endCandidate = t9931_t.$1;
		bool endCenter = t9931_t.$2;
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
			List<PathPoint> t9932_l = previous;
			int t9933_n = t9932_l.length;
			for (int t9934_i = 0; t9934_i < t9933_n; t9934_i++) {
				PathPoint p = t9932_l[t9934_i];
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
		(List<PathPoint>, FlowchartElkStraightenedRun)? t9935_p;
		if ((t9935_p = FlowchartElk.straightenFront(current)) != null) {
			current = t9935_p!.$1;
			runs.add(t9935_p!.$2);
		}
		List<PathPoint> reversed = List.of(current);
		listReverse(reversed);
		(List<PathPoint>, FlowchartElkStraightenedRun)? t9936_p;
		if ((t9936_p = FlowchartElk.straightenFront(reversed)) != null) {
			listReverse(t9936_p!.$1);
			current = t9936_p!.$1;
			runs.add(t9936_p!.$2);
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
		List<FlowchartElkStraightenedRun> t9937_l = runs;
		int t9938_n = t9937_l.length;
		for (int t9939_i = 0; t9939_i < t9938_n; t9939_i++) {
			FlowchartElkStraightenedRun run = t9937_l[t9939_i];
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
		List<(double, double)?> t9940_a = sides_a;
		int t9941_o = sides_o;
		int t9942_n = sides_n;
		for (int t9943_i = 0; t9943_i < t9942_n; t9943_i++) {
			(double, double) t9944_e = t9940_a[t9941_o + t9943_i]!;
			double side_1 = t9944_e.$1;
			double side_2 = t9944_e.$2;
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
		List<FlowEdge> t9945_l = edges;
		int t9946_n = t9945_l.length;
		for (int t9947_i = 0; t9947_i < t9946_n; t9947_i++) {
			FlowEdge edge = t9945_l[t9947_i];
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
			(List<PathPoint>, List<FlowchartElkStraightenedRun>) t9948_t = FlowchartElk.straightenTerminalJogs(original);
			List<PathPoint>? candidate = t9948_t.$1;
			List<FlowchartElkStraightenedRun>? runs = t9948_t.$2;
			if (identical(candidate!, original)) {
				continue;
			}
			FlowchartElkBox? label = labels[index];
			FlowchartElkBox? candidateLabel = label;
			PathPoint? candidateCentre = centres[index];
			PathPoint? t9949_p;
			PathPoint? t9950_p = null;
			if (((t9949_p = centres[index]) != null) && ((t9950_p = FlowchartElk.projectLabelOntoStraightenedRun(t9949_p!, runs!)) != null)) {
				candidateLabel = FlowchartElk.labelBox(t9950_p!, edges[index].width, edges[index].height);
				candidateCentre = t9950_p!;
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
		List<FlowEdge> t9951_l = edges;
		int t9952_n = t9951_l.length;
		for (int t9953_i = 0; t9953_i < t9952_n; t9953_i++) {
			FlowEdge edge = t9951_l[t9953_i];
			{
				if (((!edge.hasPosition) || (edge.label.length == 0)) || (!FlowchartElk.truthy(edge.width))) {
					continue;
				}
				(String, String) t9954_t = (StringCompareOrdinal.compareOrdinalStringString(edge.start, edge.end) <= 0) ? (edge.start, edge.end) : (edge.end, edge.start);
				String ends_1 = t9954_t.$1;
				String ends_2 = t9954_t.$2;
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
				double t9955_p;
				double sign = ((((identical(t9955_p = FlowchartElk.jsSign(current), t9955_p)) || true) && (t9955_p != 0.0)) && (!t9955_p.isNaN)) ? t9955_p : 1.0;
				a!.x -= (sign * deficit) / 2.0;
				b!.x += (sign * deficit) / 2.0;
			}
		}
	}

	static List<FlowchartElkPlacedLabel> placedTerminalLabels(List<FlowEdge> edges) {
		List<FlowchartElkPlacedLabel> placed = <FlowchartElkPlacedLabel>[];
		List<FlowEdge> t9956_l = edges;
		int t9957_n = t9956_l.length;
		for (int t9958_i = 0; t9958_i < t9957_n; t9958_i++) {
			FlowEdge edge = t9956_l[t9958_i];
			{
				List<PathPoint>? points = edge.points;
				Map<String, PathPoint>? centers = null;
				if (((points == null) || (points!.length < 2)) || ((centers = edge.terminalLabelCenters) == null)) {
					continue;
				}
				for (final MapEntry(key: key, value: center) in centers!.entries) {
					{
						(double, double)? t9960_p;
						if ((t9960_p = FlowchartElk.terminalSizeFlowEdgeString(edge, key)) == null) {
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
						placed.add(FlowchartElkPlacedLabel.ofFlowEdgeStringPathPointDoubleDoubleBoolIntPathPointPathPointDouble(edge, key, center, t9960_p!.$1, t9960_p!.$2, atStart, segment, from, to, length));
					}
				}
			}
		}
		return placed;
	}

	static (double, double)? terminalSizeFlowEdgeString(FlowEdge edge, String key) {
		List<(String, double, double)> t9962_l = edge.terminalLabelSizes;
		int t9963_n = t9962_l.length;
		for (int t9964_i = 0; t9964_i < t9963_n; t9964_i++) {
			(String, double, double) t9965_e = t9962_l[t9964_i];
			String label_1 = t9965_e.$1;
			double label_2 = t9965_e.$2;
			double label_3 = t9965_e.$3;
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
		List<FlowchartElkPlacedLabel> t9966_l = FlowchartElk.placedTerminalLabels(edges);
		int t9967_n = t9966_l.length;
		for (int t9968_i = 0; t9968_i < t9967_n; t9968_i++) {
			FlowchartElkPlacedLabel label = t9966_l[t9968_i];
			{
				double width = label.width;
				double height = label.height;
				if (!obstacles.hitsFrame(FlowchartElk.labelBox(label.center, width, height), 0.0)) {
					continue;
				}
				(PathPoint, PathPoint) t9969_t = label.atStart ? (label.to, label.from) : (label.from, label.to);
				PathPoint far = t9969_t.$1;
				PathPoint end = t9969_t.$2;
				double dirX = (end.x - far.x) / label.length;
				double dirY = (end.y - far.y) / label.length;
				double along(PathPoint c) => ((c.x - end.x) * dirX) + ((c.y - end.y) * dirY);
				double halfExtent = ((dirX.abs() * width) + (dirY.abs() * height)) / 2.0;
				bool onSegment(PathPoint c) => ((along(c) + halfExtent) <= 0.0) && ((along(c) - halfExtent) >= (-label.length));
				for (int step = 1; (step.toDouble()) <= label.length; step++) {
					PathPoint? found = null;
					Int32List t9970_a = Int32List.fromList([step, -step]);
					int t9971_o = 0;
					int t9972_n = t9970_a.length;
					for (int t9973_i = 0; t9973_i < t9972_n; t9973_i++) {
						int shift = t9970_a[t9971_o + t9973_i];
						{
							PathPoint moved = PathPoint.ofDoubleDouble(label.center.x + ((shift.toDouble()) * dirX), label.center.y + ((shift.toDouble()) * dirY));
							if (onSegment(moved) && (!obstacles.blocked(FlowchartElk.labelBox(moved, width, height), label.edge, label.key, label.segment, 2.0))) {
								found = moved;
								break;
							}
						}
					}
					PathPoint? t9974_p;
					if ((t9974_p = found) != null) {
						label.edge.terminalLabelCenters![label.key] = t9974_p!;
						break;
					}
				}
			}
		}
	}

	static void putTerminalLabelsOnTheirSide(List<FlowEdge> edges, List<FlowNode> nodes) {
		FlowchartElkObstacles obstacles = FlowchartElkObstacles(edges, nodes);
		List<FlowchartElkPlacedLabel> t9975_l = FlowchartElk.placedTerminalLabels(edges);
		int t9976_n = t9975_l.length;
		for (int t9977_i = 0; t9977_i < t9976_n; t9977_i++) {
			FlowchartElkPlacedLabel label = t9975_l[t9977_i];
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
		List<String> t9981_l = List.of(<String>[...(centers!.keys)]);
		int t9982_n = t9981_l.length;
		for (int t9983_i = 0; t9983_i < t9982_n; t9983_i++) {
			String key = t9981_l[t9983_i];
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
		List<FlowchartEdgeDrawing> t9988_l = drawing.edges;
		int t9989_n = t9988_l.length;
		for (int t9990_i = 0; t9990_i < t9989_n; t9990_i++) {
			FlowchartEdgeDrawing edge = t9988_l[t9990_i];
			{
				dictionaryTryAdd(drawn, edge.id, edge);
			}
		}
		Map<String, List<PathPoint>> firstPoints = <String, List<PathPoint>>{};
		List<FlowEdge> t9991_l = edges;
		int t9992_n = t9991_l.length;
		for (int t9993_i = 0; t9993_i < t9992_n; t9993_i++) {
			FlowEdge edge = t9991_l[t9993_i];
			{
				List<PathPoint>? points = null;
				if (((points = edge.points) != null) && (points!.length >= 2)) {
					dictionaryTryAdd(firstPoints, edge.id, points!);
				}
			}
		}
		List<LineJumpsEdge> geometries = <LineJumpsEdge>[];
		List<FlowEdge> t9996_l = edges;
		int t9997_n = t9996_l.length;
		for (int t9998_i = 0; t9998_i < t9997_n; t9998_i++) {
			FlowEdge edge = t9996_l[t9998_i];
			{
				List<PathPoint>? t9999_p;
				if ((((t9999_p = edge.points) != null) && (t9999_p!.length >= 2)) && drawn.containsKey(edge.id)) {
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
