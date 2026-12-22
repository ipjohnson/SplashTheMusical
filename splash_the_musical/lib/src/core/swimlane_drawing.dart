// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class SwimlaneDrawing {
	static const String DefaultLaneId = "__swimlane_default__";

	static FlowchartDrawing draw(List<FlowNode> nodes, List<FlowEdge> edges, List<FlowchartDroppedMember> dropped, String direction, MermaidConfig config, FlowchartMeasure measure, FlowchartDagre painter, Checkpoint checkpoint) {
		SwimlaneDrawing.dropLanesEmptiedBySharedNodes(nodes, edges, dropped);
		Set<String> lanes = <String>{};
		List<FlowNode> t15661_l = nodes;
		int t15662_n = t15661_l.length;
		for (int t15663_i = 0; t15663_i < t15662_n; t15663_i++) {
			FlowNode node = t15661_l[t15663_i];
			{
				if (node.isGroup && ((node.parentId ?? "").isEmpty)) {
					lanes.add(node.id);
				}
			}
		}
		List<FlowNode> loose = <FlowNode>[];
		List<FlowNode> t15664_l = nodes;
		int t15665_n = t15664_l.length;
		for (int t15666_i = 0; t15666_i < t15665_n; t15666_i++) {
			FlowNode node = t15664_l[t15666_i];
			{
				if ((!node.isGroup) && ((node.parentId ?? "").isEmpty)) {
					loose.add(node);
				}
			}
		}
		if (loose.length > 0) {
			if (!nodes.any((FlowNode n) => n.id == "__swimlane_default__")) {
				int colorIndex = -1;
				List<FlowNode> t15667_l = nodes;
				int t15668_n = t15667_l.length;
				for (int t15669_i = 0; t15669_i < t15668_n; t15669_i++) {
					FlowNode node = t15667_l[t15669_i];
					{
						colorIndex = math.max(colorIndex, node.colorIndex ?? (-1));
					}
				}
				FlowNode t15670_new = FlowNode();
				t15670_new.id = "__swimlane_default__";
				t15670_new.domId = "__swimlane_default__";
				t15670_new.isGroup = true;
				t15670_new.shape = "swimlane";
				t15670_new.padding = 20.0;
				t15670_new.colorIndex = colorIndex + 1;
				nodes.add(t15670_new);
				lanes.add("__swimlane_default__");
			}
			List<FlowNode> t15671_l = loose;
			int t15672_n = t15671_l.length;
			for (int t15673_i = 0; t15673_i < t15672_n; t15673_i++) {
				FlowNode node = t15671_l[t15673_i];
				{
					node.parentId = "__swimlane_default__";
				}
			}
		}
		List<FlowNode> t15674_l = nodes;
		int t15675_n = t15674_l.length;
		for (int t15676_i = 0; t15676_i < t15675_n; t15676_i++) {
			FlowNode node = t15674_l[t15676_i];
			{
				checkpoint.check(0, 0);
				if (!node.isGroup) {
					measure.node(node, direction, null, null, null);
				}
			}
		}
		Map<String, FlowNode> byId = <String, FlowNode>{};
		List<FlowNode> t15677_l = nodes;
		int t15678_n = t15677_l.length;
		for (int t15679_i = 0; t15679_i < t15678_n; t15679_i++) {
			FlowNode node = t15677_l[t15679_i];
			{
				byId[node.id] = node;
			}
		}
		SwimlaneGraph graph = SwimlaneGraph();
		List<FlowNode> t15680_l = nodes;
		int t15681_n = t15680_l.length;
		for (int t15682_i = 0; t15682_i < t15681_n; t15682_i++) {
			FlowNode node = t15680_l[t15682_i];
			{
				SwimlaneNode t15683_new = SwimlaneNode();
				t15683_new.id = node.id;
				t15683_new.parentId = ((node.parentId ?? "").isEmpty) ? null : node.parentId!;
				t15683_new.isGroup = node.isGroup;
				t15683_new.shape = node.shape;
				t15683_new.width = node.isGroup ? null : node.width;
				t15683_new.height = node.isGroup ? null : node.height;
				t15683_new.padding = node.padding;
				graph.nodes.add(t15683_new);
			}
		}
		List<(FlowEdge, String)> labelled = <(FlowEdge, String)>[];
		List<SwimlaneEdge> layoutOnly = <SwimlaneEdge>[];
		List<SwimlaneEdge> routedEdges = <SwimlaneEdge>[];
		List<FlowEdge> t15684_l = edges;
		int t15685_n = t15684_l.length;
		for (int t15686_i = 0; t15686_i < t15685_n; t15686_i++) {
			FlowEdge edge = t15684_l[t15686_i];
			{
				checkpoint.check(0, 0);
				measure.edge(edge);
				String? labelId = null;
				List<FlowNode?> source = List<FlowNode?>.filled(1, null);
				List<FlowNode?> target = List<FlowNode?>.filled(1, null);
				if (((edge.label.length > 0) && (dictionaryTryGetValue<String, FlowNode>(byId, edge.start, source, null))) && (dictionaryTryGetValue<String, FlowNode>(byId, edge.end, target, null))) {
					labelId = "edge-label-${edge.start}-${edge.end}-${edge.id}";
					SwimlaneNode t15687_new = SwimlaneNode();
					t15687_new.id = labelId!;
					t15687_new.parentId = (source[0]!.parentId != target[0]!.parentId) ? target[0]!.parentId : source[0]!.parentId;
					t15687_new.isEdgeLabel = true;
					t15687_new.width = edge.width;
					t15687_new.height = edge.height;
					graph.nodes.add(t15687_new);
					labelled.add((edge, labelId!));
					SwimlaneEdge t15688_new = SwimlaneEdge();
					t15688_new.id = "${edge.id}-to-label";
					t15688_new.start = edge.start;
					t15688_new.end = labelId!;
					t15688_new.isLayoutOnly = true;
					layoutOnly.add(t15688_new);
					SwimlaneEdge t15689_new = SwimlaneEdge();
					t15689_new.id = "${edge.id}-from-label";
					t15689_new.start = labelId!;
					t15689_new.end = edge.end;
					t15689_new.isLayoutOnly = true;
					layoutOnly.add(t15689_new);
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
		List<SwimlaneNode> t15690_l = graph.nodes;
		int t15691_n = t15690_l.length;
		for (int t15692_i = 0; t15692_i < t15691_n; t15692_i++) {
			SwimlaneNode node = t15690_l[t15692_i];
			{
				dictionaryAdd(placed, node.id, node);
			}
		}
		List<FlowNode> t15693_l = nodes;
		int t15694_n = t15693_l.length;
		for (int t15695_i = 0; t15695_i < t15694_n; t15695_i++) {
			FlowNode node = t15693_l[t15695_i];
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
		List<FlowNode> t15696_l = nodes;
		int t15697_n = t15696_l.length;
		for (int t15698_i = 0; t15698_i < t15697_n; t15698_i++) {
			FlowNode node = t15696_l[t15698_i];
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
		List<(FlowEdge, String)> t15699_l = labelled;
		int t15700_n = t15699_l.length;
		for (int t15701_i = 0; t15701_i < t15700_n; t15701_i++) {
			(FlowEdge, String) t15702_e = t15699_l[t15701_i];
			FlowEdge labelledEdge = t15702_e.$1;
			String labelId = t15702_e.$2;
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
				List<SwimlanePoint> t15704_l = points!;
				int t15705_n = t15704_l.length;
				for (int t15706_i = 0; t15706_i < t15705_n; t15706_i++) {
					SwimlanePoint point = t15704_l[t15706_i];
					{
						pathPoints.add(PathPoint.ofDoubleDouble(point.x, point.y));
					}
				}
			}
			edge.points = pathPoints;
			String? t15707_p;
			if (((t15707_p = edge.curve) == null) || (t15707_p == "basis")) {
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
		List<(FlowchartEdgeDrawing, LineJumpsEdge)> t15712_l = edges;
		int t15713_n = t15712_l.length;
		for (int t15714_i = 0; t15714_i < t15713_n; t15714_i++) {
			(FlowchartEdgeDrawing, LineJumpsEdge) t15715_e = t15712_l[t15714_i];
			FlowchartEdgeDrawing path = t15715_e.$1;
			LineJumpsEdge geometry = t15715_e.$2;
			{
				dictionaryTryAdd(paths, path!.id, path!);
				dictionaryTryAdd(firstPoints, geometry!.id, geometry!.points);
			}
		}
		List<LineJumpsEdge> geometries = <LineJumpsEdge>[];
		List<(FlowchartEdgeDrawing, LineJumpsEdge)> t15716_l = edges;
		int t15717_n = t15716_l.length;
		for (int t15718_i = 0; t15718_i < t15717_n; t15718_i++) {
			(FlowchartEdgeDrawing, LineJumpsEdge) t15719_e = t15716_l[t15718_i];
			LineJumpsEdge geometry = t15719_e.$2;
			{
				LineJumpsEdge t15720_new = geometry!.copy();
				t15720_new.points = dictionaryGet<String, List<PathPoint>>(firstPoints, geometry!.id);
				geometries.add(t15720_new);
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
		List<FlowNode> t15722_l = nodes;
		int t15723_n = t15722_l.length;
		for (int t15724_i = 0; t15724_i < t15723_n; t15724_i++) {
			FlowNode node = t15722_l[t15724_i];
			{
				byId[node.id] = node;
				if (node.isGroup && ((node.parentId ?? "").isEmpty)) {
					lanes.add(node.id);
				}
			}
		}
		List<String> emptied = <String>[];
		List<FlowchartDroppedMember> t15725_l = dropped;
		int t15726_n = t15725_l.length;
		for (int t15727_i = 0; t15727_i < t15726_n; t15727_i++) {
			FlowchartDroppedMember member = t15725_l[t15727_i];
			{
				String? keptByLane = lanes.contains(member.keptBy) ? member.keptBy : SwimlaneDrawing.laneIdOf(member.keptBy, byId, lanes);
				if ((((!((keptByLane ?? "").isEmpty)) && (keptByLane! != member.droppedFrom)) && lanes.contains(member.droppedFrom)) && (!emptied.contains(member.droppedFrom))) {
					emptied.add(member.droppedFrom);
				}
			}
		}
		List<String> t15728_l = emptied;
		int t15729_n = t15728_l.length;
		for (int t15730_i = 0; t15730_i < t15729_n; t15730_i++) {
			String laneId = t15728_l[t15730_i];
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
		SwimlaneOptions t15731_new = SwimlaneOptions();
		t15731_new.nodeGap = config.flowchart.nodeSpacing ?? 40.0;
		t15731_new.layerGap = config.flowchart.rankSpacing ?? 100.0;
		t15731_new.ignoreCrossLaneEdges = config.swimlane.ignoreCrossLaneEdges ?? true;
		t15731_new.optimizeRanksByCrossings = config.swimlane.optimizeRanksByCrossings ?? true;
		t15731_new.automaticLaneOrdering = config.swimlane.automaticLaneOrdering ?? false;
		t15731_new.direction = direction;
		return t15731_new;
	}

	static FlowchartClusterDrawing lane(FlowNode node, SwimlaneNode laid, String direction, FlowchartMeasure measure, FlowchartDagre painter) {
		FlowchartLabelBox label = measure.clusterLabel(node);
		double padding = node.padding;
		double width = (node.width <= (label.width + padding)) ? (label.width + padding) : node.width;
		double height = node.height;
		double top = node.y - (height / 2.0);
		double bottom = node.y + (height / 2.0);
		double left = node.x - (width / 2.0);
		(String, String) t15732_t = FlowchartStyles.nodeStyles(node.cssCompiledStyles, node.cssStyles);
		String? nodeStyles = t15732_t.$1;
		String? labelStyles = t15732_t.$2;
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
		FlowchartClusterDrawing t15733_new = FlowchartClusterDrawing();
		t15733_new.id = node.id;
		t15733_new.domId = (node.domId.length > 0) ? node.domId : node.id;
		t15733_new.shape = "swimlane";
		t15733_new.classes = StringTrim.trimEndString("cluster swimlane ${node.classes}");
		t15733_new.x = left;
		t15733_new.y = top;
		t15733_new.width = width;
		t15733_new.height = height;
		t15733_new.label = label;
		t15733_new.nodeStyles = nodeStyles!;
		t15733_new.labelStyles = labelStyles!;
		t15733_new.colorId = painter.colorId(node);
		t15733_new.laneTitle = title;
		t15733_new.laneBody = body;
		t15733_new.labelTurned = turned;
		t15733_new.labelX = labelX;
		t15733_new.labelY = labelY;
		return t15733_new;
	}
}
