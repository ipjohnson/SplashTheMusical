// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SwimlaneDrawing {
	static const String DefaultLaneId = "__swimlane_default__";

	static FlowchartDrawing draw(List<FlowNode> nodes, List<FlowEdge> edges, List<FlowchartDroppedMember> dropped, String direction, MermaidConfig config, FlowchartMeasure measure, FlowchartDagre painter, Checkpoint checkpoint) {
		SwimlaneDrawing.dropLanesEmptiedBySharedNodes(nodes, edges, dropped);
		Set<String> lanes = <String>{};
		List<FlowNode> t15830_l = nodes;
		int t15831_n = t15830_l.length;
		for (int t15832_i = 0; t15832_i < t15831_n; t15832_i++) {
			FlowNode node = t15830_l[t15832_i];
			{
				if (node.isGroup && ((node.parentId ?? "").isEmpty)) {
					lanes.add(node.id);
				}
			}
		}
		List<FlowNode> loose = <FlowNode>[];
		List<FlowNode> t15833_l = nodes;
		int t15834_n = t15833_l.length;
		for (int t15835_i = 0; t15835_i < t15834_n; t15835_i++) {
			FlowNode node = t15833_l[t15835_i];
			{
				if ((!node.isGroup) && ((node.parentId ?? "").isEmpty)) {
					loose.add(node);
				}
			}
		}
		if (loose.length > 0) {
			if (!nodes.any((FlowNode n) => n.id == "__swimlane_default__")) {
				int colorIndex = -1;
				List<FlowNode> t15836_l = nodes;
				int t15837_n = t15836_l.length;
				for (int t15838_i = 0; t15838_i < t15837_n; t15838_i++) {
					FlowNode node = t15836_l[t15838_i];
					{
						colorIndex = math.max(colorIndex, node.colorIndex ?? (-1));
					}
				}
				FlowNode t15839_new = FlowNode();
				t15839_new.id = "__swimlane_default__";
				t15839_new.domId = "__swimlane_default__";
				t15839_new.isGroup = true;
				t15839_new.shape = "swimlane";
				t15839_new.padding = 20.0;
				t15839_new.colorIndex = colorIndex + 1;
				nodes.add(t15839_new);
				lanes.add("__swimlane_default__");
			}
			List<FlowNode> t15840_l = loose;
			int t15841_n = t15840_l.length;
			for (int t15842_i = 0; t15842_i < t15841_n; t15842_i++) {
				FlowNode node = t15840_l[t15842_i];
				{
					node.parentId = "__swimlane_default__";
				}
			}
		}
		List<FlowNode> t15843_l = nodes;
		int t15844_n = t15843_l.length;
		for (int t15845_i = 0; t15845_i < t15844_n; t15845_i++) {
			FlowNode node = t15843_l[t15845_i];
			{
				checkpoint.check(0, 0);
				if (!node.isGroup) {
					measure.node(node, direction, null, null, null);
				}
			}
		}
		Map<String, FlowNode> byId = <String, FlowNode>{};
		List<FlowNode> t15846_l = nodes;
		int t15847_n = t15846_l.length;
		for (int t15848_i = 0; t15848_i < t15847_n; t15848_i++) {
			FlowNode node = t15846_l[t15848_i];
			{
				byId[node.id] = node;
			}
		}
		SwimlaneGraph graph = SwimlaneGraph();
		List<FlowNode> t15849_l = nodes;
		int t15850_n = t15849_l.length;
		for (int t15851_i = 0; t15851_i < t15850_n; t15851_i++) {
			FlowNode node = t15849_l[t15851_i];
			{
				SwimlaneNode t15852_new = SwimlaneNode();
				t15852_new.id = node.id;
				t15852_new.parentId = ((node.parentId ?? "").isEmpty) ? null : node.parentId!;
				t15852_new.isGroup = node.isGroup;
				t15852_new.shape = node.shape;
				t15852_new.width = node.isGroup ? null : node.width;
				t15852_new.height = node.isGroup ? null : node.height;
				t15852_new.padding = node.padding;
				graph.nodes.add(t15852_new);
			}
		}
		List<(FlowEdge, String)> labelled = <(FlowEdge, String)>[];
		List<SwimlaneEdge> layoutOnly = <SwimlaneEdge>[];
		List<SwimlaneEdge> routedEdges = <SwimlaneEdge>[];
		List<FlowEdge> t15853_l = edges;
		int t15854_n = t15853_l.length;
		for (int t15855_i = 0; t15855_i < t15854_n; t15855_i++) {
			FlowEdge edge = t15853_l[t15855_i];
			{
				checkpoint.check(0, 0);
				measure.edge(edge);
				String? labelId = null;
				List<FlowNode?> source = List<FlowNode?>.filled(1, null);
				List<FlowNode?> target = List<FlowNode?>.filled(1, null);
				if (((edge.label.length > 0) && (dictionaryTryGetValue<String, FlowNode>(byId, edge.start, source, null))) && (dictionaryTryGetValue<String, FlowNode>(byId, edge.end, target, null))) {
					labelId = "edge-label-${edge.start}-${edge.end}-${edge.id}";
					SwimlaneNode t15856_new = SwimlaneNode();
					t15856_new.id = labelId!;
					t15856_new.parentId = (source[0]!.parentId != target[0]!.parentId) ? target[0]!.parentId : source[0]!.parentId;
					t15856_new.isEdgeLabel = true;
					t15856_new.width = edge.width;
					t15856_new.height = edge.height;
					graph.nodes.add(t15856_new);
					labelled.add((edge, labelId!));
					SwimlaneEdge t15857_new = SwimlaneEdge();
					t15857_new.id = "${edge.id}-to-label";
					t15857_new.start = edge.start;
					t15857_new.end = labelId!;
					t15857_new.isLayoutOnly = true;
					layoutOnly.add(t15857_new);
					SwimlaneEdge t15858_new = SwimlaneEdge();
					t15858_new.id = "${edge.id}-from-label";
					t15858_new.start = labelId!;
					t15858_new.end = edge.end;
					t15858_new.isLayoutOnly = true;
					layoutOnly.add(t15858_new);
				}
				SwimlaneEdge layoutEdge = SwimlaneEdge();
				layoutEdge.id = edge.id;
				layoutEdge.start = edge.start;
				layoutEdge.end = edge.end;
				layoutEdge.labelNodeId = labelId;
				graph.edges.add(layoutEdge);
				routedEdges.add(layoutEdge);
			}
		}
		listAddRange(graph.edges, layoutOnly);
		checkpoint.check(0, 0);
		SwimlaneLayout.run(graph, SwimlaneDrawing.options(config, direction));
		checkpoint.check(0, 0);
		Map<String, SwimlaneNode> placed = <String, SwimlaneNode>{};
		List<SwimlaneNode> t15859_l = graph.nodes;
		int t15860_n = t15859_l.length;
		for (int t15861_i = 0; t15861_i < t15860_n; t15861_i++) {
			SwimlaneNode node = t15859_l[t15861_i];
			{
				dictionaryAdd(placed, node.id, node);
			}
		}
		List<FlowNode> t15862_l = nodes;
		int t15863_n = t15862_l.length;
		for (int t15864_i = 0; t15864_i < t15863_n; t15864_i++) {
			FlowNode node = t15862_l[t15864_i];
			{
				SwimlaneNode laid = dictionaryGet<String, SwimlaneNode>(placed, node.id);
				node.x = laid.x ?? 0.0;
				node.y = laid.y ?? 0.0;
				if (node.isGroup) {
					node.width = laid.width ?? 0.0;
					node.height = laid.height ?? 0.0;
				}
			}
		}
		FlowchartDrawing drawing = FlowchartDrawing();
		List<FlowNode> t15865_l = nodes;
		int t15866_n = t15865_l.length;
		for (int t15867_i = 0; t15867_i < t15866_n; t15867_i++) {
			FlowNode node = t15865_l[t15867_i];
			{
				checkpoint.check(0, 0);
				if (node.isGroup) {
					drawing.clusters.add(lanes.contains(node.id) ? painter.roughen(SwimlaneDrawing.lane(node, dictionaryGet<String, SwimlaneNode>(placed, node.id), direction, measure, painter), node) : painter.insertCluster(node));
				} else {
					drawing.nodes.add(painter.nodeDrawing(node));
				}
			}
		}
		Map<FlowEdge, SwimlaneNode> labels = <FlowEdge, SwimlaneNode>{};
		List<(FlowEdge, String)> t15868_l = labelled;
		int t15869_n = t15868_l.length;
		for (int t15870_i = 0; t15870_i < t15869_n; t15870_i++) {
			(FlowEdge, String) t15871_e = t15868_l[t15870_i];
			FlowEdge labelledEdge = t15871_e.$1;
			String labelId = t15871_e.$2;
			{
				dictionaryAdd(labels, labelledEdge!, dictionaryGet<String, SwimlaneNode>(placed, labelId!));
			}
		}
		List<(FlowchartEdgeDrawing, LineJumpsEdge)> jumpEdges = <(FlowchartEdgeDrawing, LineJumpsEdge)>[];
		for (int i = 0; i < edges.length; i++) {
			checkpoint.check(0, 0);
			FlowEdge edge = edges[i];
			SwimlaneEdge routed = routedEdges[i];
			List<PathPoint> pathPoints = <PathPoint>[];
			List<SwimlanePoint>? points = null;
			if ((points = routed.points) != null) {
				List<SwimlanePoint> t15873_l = points!;
				int t15874_n = t15873_l.length;
				for (int t15875_i = 0; t15875_i < t15874_n; t15875_i++) {
					SwimlanePoint point = t15873_l[t15875_i];
					{
						pathPoints.add(PathPoint.ofDoubleDouble(point.x, point.y));
					}
				}
			}
			edge.points = pathPoints;
			String? t15876_p;
			if (((t15876_p = edge.curve) == null) || (t15876_p == "basis")) {
				edge.curve = "rounded";
			}
			List<SwimlaneNode?> label = List<SwimlaneNode?>.filled(1, null);
			if (dictionaryTryGetValue<FlowEdge, SwimlaneNode>(labels, edge, label, null)) {
				edge.x = label[0]!.x ?? 0.0;
				edge.y = label[0]!.y ?? 0.0;
			}
			List<List<PathPoint>?> docked = List<List<PathPoint>?>.filled(1, null);
			FlowchartEdgeDrawing path = painter.swimlaneEdge(edge, byId[edge.start], byId[edge.end], docked);
			drawing.edges.add(path);
			if (edge.points!.length >= 2) {
				jumpEdges.add((path, LineJumpsEdge(edge.id, docked[0]!, edge.curve!, edge.arrowTypeStart, edge.arrowTypeEnd)));
			}
		}
		SwimlaneDrawing.applyLineJumps(jumpEdges, config.swimlane.lineHops);
		return drawing;
	}

	static void applyLineJumps(List<(FlowchartEdgeDrawing, LineJumpsEdge)> edges, MermaidValue? lineHops) {
		if (((lineHops != null) && (lineHops!.kind == 1)) && (lineHops!.boolean_ == false)) {
			return;
		}
		bool gap = ((lineHops != null) && (lineHops!.kind == 3)) && (lineHops!.string == "gap");
		Map<String, FlowchartEdgeDrawing> paths = <String, FlowchartEdgeDrawing>{};
		Map<String, List<PathPoint>> firstPoints = <String, List<PathPoint>>{};
		List<(FlowchartEdgeDrawing, LineJumpsEdge)> t15881_l = edges;
		int t15882_n = t15881_l.length;
		for (int t15883_i = 0; t15883_i < t15882_n; t15883_i++) {
			(FlowchartEdgeDrawing, LineJumpsEdge) t15884_e = t15881_l[t15883_i];
			FlowchartEdgeDrawing path = t15884_e.$1;
			LineJumpsEdge geometry = t15884_e.$2;
			{
				dictionaryTryAdd(paths, path!.id, path!);
				dictionaryTryAdd(firstPoints, geometry!.id, geometry!.points);
			}
		}
		List<LineJumpsEdge> geometries = <LineJumpsEdge>[];
		List<(FlowchartEdgeDrawing, LineJumpsEdge)> t15885_l = edges;
		int t15886_n = t15885_l.length;
		for (int t15887_i = 0; t15887_i < t15886_n; t15887_i++) {
			(FlowchartEdgeDrawing, LineJumpsEdge) t15888_e = t15885_l[t15887_i];
			LineJumpsEdge geometry = t15888_e.$2;
			{
				LineJumpsEdge t15889_new = geometry!.copy();
				t15889_new.points = dictionaryGet<String, List<PathPoint>>(firstPoints, geometry!.id);
				geometries.add(t15889_new);
			}
		}
		for (final MapEntry(key: id, value: data) in LineJumps.apply(geometries, 6.0, gap).entries) {
			{
				FlowchartEdgeDrawing path = dictionaryGet<String, FlowchartEdgeDrawing>(paths, id);
				path.pathData = data;
				path.pathBounds = (data.length > 0) ? PathBounds.measureString(data) : ShapeBounds.none;
			}
		}
	}

	static void dropLanesEmptiedBySharedNodes(List<FlowNode> nodes, List<FlowEdge> edges, List<FlowchartDroppedMember> dropped) {
		if (dropped.length == 0) {
			return;
		}
		Map<String, FlowNode> byId = <String, FlowNode>{};
		Set<String> lanes = <String>{};
		List<FlowNode> t15891_l = nodes;
		int t15892_n = t15891_l.length;
		for (int t15893_i = 0; t15893_i < t15892_n; t15893_i++) {
			FlowNode node = t15891_l[t15893_i];
			{
				byId[node.id] = node;
				if (node.isGroup && ((node.parentId ?? "").isEmpty)) {
					lanes.add(node.id);
				}
			}
		}
		List<String> emptied = <String>[];
		List<FlowchartDroppedMember> t15894_l = dropped;
		int t15895_n = t15894_l.length;
		for (int t15896_i = 0; t15896_i < t15895_n; t15896_i++) {
			FlowchartDroppedMember member = t15894_l[t15896_i];
			{
				String? keptByLane = lanes.contains(member.keptBy) ? member.keptBy : SwimlaneDrawing.laneIdOf(member.keptBy, byId, lanes);
				if ((((!((keptByLane ?? "").isEmpty)) && (keptByLane! != member.droppedFrom)) && lanes.contains(member.droppedFrom)) && (!emptied.contains(member.droppedFrom))) {
					emptied.add(member.droppedFrom);
				}
			}
		}
		List<String> t15897_l = emptied;
		int t15898_n = t15897_l.length;
		for (int t15899_i = 0; t15899_i < t15898_n; t15899_i++) {
			String laneId = t15897_l[t15899_i];
			{
				int index = nodes.indexWhere((FlowNode n) => n.id == laneId);
				if (((index >= 0) && (!nodes.any((FlowNode n) => n.parentId == laneId))) && (!edges.any((FlowEdge e) => (e.start == laneId) || (e.end == laneId)))) {
					nodes.removeAt(index);
				}
			}
		}
	}

	static String? laneIdOf(String id, Map<String, FlowNode> byId, Set<String> lanes) {
		Set<String> seen = <String>{id};
		FlowNode? node = byId[id];
		String? current = (node == null) ? null : node!.parentId;
		while ((!((current ?? "").isEmpty)) && seen.add(current!)) {
			if (lanes.contains(current!)) {
				return current!;
			}
			node = byId[current!];
			current = (node == null) ? null : node!.parentId;
		}
		return null;
	}

	static SwimlaneOptions options(MermaidConfig config, String direction) {
		SwimlaneOptions t15900_new = SwimlaneOptions();
		t15900_new.nodeGap = config.flowchart.nodeSpacing ?? 40.0;
		t15900_new.layerGap = config.flowchart.rankSpacing ?? 100.0;
		t15900_new.ignoreCrossLaneEdges = config.swimlane.ignoreCrossLaneEdges ?? true;
		t15900_new.optimizeRanksByCrossings = config.swimlane.optimizeRanksByCrossings ?? true;
		t15900_new.automaticLaneOrdering = config.swimlane.automaticLaneOrdering ?? false;
		t15900_new.direction = direction;
		return t15900_new;
	}

	static FlowchartClusterDrawing lane(FlowNode node, SwimlaneNode laid, String direction, FlowchartMeasure measure, FlowchartDagre painter) {
		FlowchartLabelBox label = measure.clusterLabel(node);
		double padding = node.padding;
		double width = (node.width <= (label.width + padding)) ? (label.width + padding) : node.width;
		double height = node.height;
		double top = node.y - (height / 2.0);
		double bottom = node.y + (height / 2.0);
		double left = node.x - (width / 2.0);
		(String, String) t15901_t = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.cssStyles);
		String? nodeStyles = t15901_t.$1;
		String? labelStyles = t15901_t.$2;
		SwimlaneBand title = SwimlaneBand();
		SwimlaneBand body = SwimlaneBand();
		double labelX;
		double labelY;
		bool turned = direction == "LR";
		if (turned) {
			double titleWidth = label.height + 8.0;
			title = SwimlaneBand.ofDoubleDoubleDoubleDouble(left, top, titleWidth, height);
			body = SwimlaneBand.ofDoubleDoubleDoubleDouble(left + titleWidth, top, math.max(0.0, width - titleWidth), height);
			labelX = left + (titleWidth / 2.0);
			labelY = node.y;
		} else {
			double contentTop = laid.contentTop ?? (top + (height / 3.0));
			double titleHeight = math.min(label.height, math.max(0.0, contentTop - top));
			title = SwimlaneBand.ofDoubleDoubleDoubleDouble(left, top, width, titleHeight);
			body = SwimlaneBand.ofDoubleDoubleDoubleDouble(left, top + titleHeight, width, math.max(0.0, bottom - (top + titleHeight)));
			labelX = node.x - (label.width / 2.0);
			labelY = top + ((titleHeight - label.height) / 2.0);
		}
		FlowchartClusterDrawing t15902_new = FlowchartClusterDrawing();
		t15902_new.id = node.id;
		t15902_new.domId = (node.domId.length > 0) ? node.domId : node.id;
		t15902_new.shape = "swimlane";
		t15902_new.classes = StringTrim.trimEndString("cluster swimlane ${node.classes}");
		t15902_new.x = left;
		t15902_new.y = top;
		t15902_new.width = width;
		t15902_new.height = height;
		t15902_new.label = label;
		t15902_new.nodeStyles = nodeStyles!;
		t15902_new.labelStyles = labelStyles!;
		t15902_new.colorId = painter.colorId(node);
		t15902_new.laneTitle = title;
		t15902_new.laneBody = body;
		t15902_new.labelTurned = turned;
		t15902_new.labelX = labelX;
		t15902_new.labelY = labelY;
		return t15902_new;
	}
}
