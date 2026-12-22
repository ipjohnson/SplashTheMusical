// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DreadLayoutEngine implements ILayoutEngine {
	static final DreadLayoutEngine instance = DreadLayoutEngine();

	DreadLayoutEngine() {
	}

	String get name {
		return "dread";
	}

	void layoutLayoutGraphCancellationToken(LayoutGraph graph, CancellationToken cancellationToken) {
		this.layoutLayoutGraphDagreScratchDreadConfigCancellationToken(graph, null, null, cancellationToken);
	}

	void layoutLayoutGraphDagreScratchCancellationToken(LayoutGraph graph, DagreScratch? pool, CancellationToken cancellationToken) {
		this.layoutLayoutGraphDagreScratchDreadConfigCancellationToken(graph, pool, null, cancellationToken);
	}

	void layoutLayoutGraphDagreScratchDreadConfigCancellationToken(LayoutGraph graph, DagreScratch? pool, DreadConfig? dread, CancellationToken cancellationToken) {
		if (graph == null) {
			throw ArgumentError("ArgumentNullException: graph");
		}
		cancellationToken.throwIfCancellationRequested();
		IEngineScratch? t8563_b = (pool == null) ? null : pool!.engine(() => DreadLayoutEngineDreadBuffers());
		DreadLayoutEngineDreadBuffers buffers = (t8563_b is DreadLayoutEngineDreadBuffers ? t8563_b as DreadLayoutEngineDreadBuffers : null) ?? (DreadLayoutEngineDreadBuffers());
		List<Int32List?> slots = List<Int32List?>.filled(1, null);
		DreadInput input = DreadLayoutEngine.input(graph, slots);
		input.compaction = DreadLayoutEngine.compaction(dread);
		DreadCheck? check = cancellationToken.canBeCanceled ? (DreadCheck(cancellationToken.throwIfCancellationRequested)) : null;
		DreadRefinement refinement = DreadRefinement.ofLayoutGraphDreadCheck(graph, check);
		buffers.options.reservePairSpace = refinement.canSpreadPairs;
		DreadResult result = DreadLayout.runDreadInputDreadScratchDreadOptionsDreadCheck(input, buffers.scratch, buffers.options, check);
		cancellationToken.throwIfCancellationRequested();
		DreadLayoutEngine.write(graph, result, slots[0]!);
		refinement.apply();
		if (((dread == null) ? null : dread!.joinTargets) ?? false) {
			DreadJoins.apply(graph, check);
		}
	}

	static MermaidDiagnostic tooLarge(DreadTooLargeException exception) {
		if (exception == null) {
			throw ArgumentError("ArgumentNullException: exception");
		}
		String count = exception.count.toString();
		String bound = exception.bound.toString();
		return MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "The layout dread would make ${count} ${exception.what}, over its bound of ${bound}, so the diagram is laid out with dagre.", 0, 0);
	}

	static double compaction(DreadConfig? dread) {
		double compaction = ((dread == null) ? null : dread!.compaction) ?? 0.0;
		return (compaction >= 0.0) ? math.min(compaction, 1.0) : 0.0;
	}

	static DreadInput input(LayoutGraph graph, List<Int32List?> slots) {
		int outlinePoints = 0;
		List<LayoutNode> t8564_l = graph.nodes;
		int t8565_n = t8564_l.length;
		for (int t8566_i = 0; t8566_i < t8565_n; t8566_i++) {
			LayoutNode node = t8564_l[t8566_i];
			{
				List<LayoutPoint>? t8567_b = DreadLayoutEngine.outline(node);
				outlinePoints += (t8567_b == null) ? 0 : t8567_b!.length;
			}
		}
		DreadInput input = DreadInput(graph.nodes.length, graph.edges.length, graph.groups.length, graph.sameRank.length, outlinePoints);
		input.direction = graph.direction;
		input.nodeGap = graph.nodeSpacing;
		input.rankGap = graph.rankSpacing;
		int undeclared = 0;
		List<LayoutNode> t8568_l = graph.nodes;
		int t8569_n = t8568_l.length;
		for (int t8570_i = 0; t8570_i < t8569_n; t8570_i++) {
			LayoutNode node = t8568_l[t8570_i];
			{
				undeclared = math.max(undeclared, node.declared + 1);
			}
		}
		int point = 0;
		for (int v = 0; v < graph.nodes.length; v++) {
			LayoutNode node = graph.nodes[v];
			input.nodeDeclared[v] = (node.declared >= 0) ? node.declared : (undeclared + v);
			input.nodeWidth[v] = node.width;
			input.nodeHeight[v] = node.height;
			input.nodeGroup[v] = node.group;
			input.nodeOutline[v] = point;
			List<LayoutPoint>? outline = null;
			if ((outline = DreadLayoutEngine.outline(node)) != null) {
				List<LayoutPoint> t8572_l = outline!;
				int t8573_n = t8572_l.length;
				for (int t8574_i = 0; t8574_i < t8573_n; t8574_i++) {
					LayoutPoint p = t8572_l[t8574_i];
					{
						input.outline[2 * point] = p.x;
						input.outline[(2 * point) + 1] = p.y;
						point++;
					}
				}
			}
		}
		input.nodeOutline[graph.nodes.length] = point;
		int labels = 0;
		List<LayoutEdge> t8575_l = graph.edges;
		int t8576_n = t8575_l.length;
		for (int t8577_i = 0; t8577_i < t8576_n; t8577_i++) {
			LayoutEdge edge = t8575_l[t8577_i];
			{
				labels += edge.labels.length;
			}
		}
		slots[0] = Int32List(labels);
		int label = 0;
		int undeclaredEdge = 0;
		List<LayoutEdge> t8578_l = graph.edges;
		int t8579_n = t8578_l.length;
		for (int t8580_i = 0; t8580_i < t8579_n; t8580_i++) {
			LayoutEdge edge = t8578_l[t8580_i];
			{
				undeclaredEdge = math.max(undeclaredEdge, edge.declared + 1);
			}
		}
		for (int e = 0; e < graph.edges.length; e++) {
			LayoutEdge edge = graph.edges[e];
			input.edgeSource[e] = edge.source;
			input.edgeTarget[e] = edge.target;
			input.edgeDeclared[e] = (edge.declared >= 0) ? edge.declared : (undeclaredEdge + e);
			input.edgeSourceGroup[e] = (edge.source >= 0) ? (-1) : edge.sourceGroup;
			input.edgeTargetGroup[e] = (edge.target >= 0) ? (-1) : edge.targetGroup;
			input.edgeMinLength[e] = math.max(0, MathRound.roundDouble(edge.minLength).toInt());
			input.edgeInvisible[e] = edge.invisible;
			input.edgeLine[e] = edge.line;
			input.edgeSourceMarker[e] = edge.sourceMarker;
			input.edgeTargetMarker[e] = edge.targetMarker;
			List<LayoutLabel> t8581_l = edge.labels;
			int t8582_n = t8581_l.length;
			for (int t8583_i = 0; t8583_i < t8582_n; t8583_i++) {
				LayoutLabel l = t8581_l[t8583_i];
				{
					int t8584_s;
					int slot = ((t8584_s = l.placement) == 1) ? 1 : ((t8584_s == 2) ? 2 : 0);
					int at = (e * 3) + slot;
					if (input.labelShown[at]) {
						slots[0]![label++] = -1;
						continue;
					}
					input.labelShown[at] = true;
					input.labelWidth[at] = l.width;
					input.labelHeight[at] = l.height;
					slots[0]![label++] = slot;
				}
			}
		}
		for (int g = 0; g < graph.groups.length; g++) {
			LayoutGroup group = graph.groups[g];
			input.groupParent[g] = group.group;
			input.groupPadding[g] = group.padding;
			input.groupTitleWidth[g] = group.labelWidth;
			input.groupTitleHeight[g] = group.labelHeight;
			int? t8585_p;
			input.groupDirection[g] = ((t8585_p = group.direction) != null) ? t8585_p! : (-1);
		}
		for (int p = 0; p < graph.sameRank.length; p++) {
			input.sameRankFirst[p] = graph.sameRank[p].first;
			input.sameRankSecond[p] = graph.sameRank[p].second;
		}
		return input;
	}

	static List<LayoutPoint>? outline(LayoutNode node) {
		List<LayoutPoint>? outline = null;
		return (((outline = node.outline) != null) && (outline!.length >= 3)) ? outline! : null;
	}

	static void write(LayoutGraph graph, DreadResult result, Int32List slots) {
		double right = result.width;
		double bottom = result.height;
		for (int v = 0; v < graph.nodes.length; v++) {
			graph.nodes[v].x = result.nodeX[v];
			graph.nodes[v].y = result.nodeY[v];
		}
		for (int g = graph.groups.length - 1; g >= 0; g--) {
			LayoutGroup group = graph.groups[g];
			if (result.groupFramed[g]) {
				group.width = result.groupWidth[g];
				group.height = result.groupHeight[g];
				group.x = result.groupLeft[g] + (group.width / 2.0);
				group.y = result.groupTop[g] + (group.height / 2.0);
				DreadLayoutEngine.hold(graph, group);
			} else {
				DreadLayoutEngine.enclose(graph, group);
			}
			right = math.max(right, group.x + (group.width / 2.0));
			bottom = math.max(bottom, group.y + (group.height / 2.0));
		}
		int label = 0;
		for (int e = 0; e < graph.edges.length; e++) {
			LayoutEdge edge = graph.edges[e];
			edge.points.clear();
			for (int i = 0; i < result.routeLength[e]; i++) {
				edge.points.add(LayoutPoint.ofDoubleDouble(result.pointX(e, i), result.pointY(e, i)));
			}
			List<LayoutLabel> t8588_l = edge.labels;
			int t8589_n = t8588_l.length;
			for (int t8590_i = 0; t8590_i < t8589_n; t8590_i++) {
				LayoutLabel l = t8588_l[t8590_i];
				{
					int slot = slots[label++];
					int at = (e * 3) + slot;
					if ((slot >= 0) && result.labelPlaced[at]) {
						l.x = result.labelX[at];
						l.y = result.labelY[at];
					} else {
						(double, double) t8591_t = DreadLayoutEngine.middle(graph, edge);
						l.x = t8591_t.$1;
						l.y = t8591_t.$2;
					}
				}
			}
		}
		DreadLayoutEngine.keepEndsOnBoxes(graph);
		graph.width = right;
		graph.height = bottom;
	}

	static void keepEndsOnBoxes(LayoutGraph graph) {
		int t8592_p;
		int across = (((t8592_p = graph.direction) == 2) || (t8592_p == 3)) ? 1 : 0;
		List<List<DreadLayoutEngineSideEnd>?> turns = List<List<DreadLayoutEngineSideEnd>?>.filled(1, null);
		turns[0] = null;
		for (int e = 0; e < graph.edges.length; e++) {
			LayoutEdge edge = graph.edges[e];
			if (edge.points.length < 2) {
				continue;
			}
			if (edge.source >= 0) {
				DreadLayoutEngine.endOnBox(graph, e, true, edge.source, across, turns);
			}
			if (edge.target >= 0) {
				DreadLayoutEngine.endOnBox(graph, e, false, edge.target, across, turns);
			}
		}
		if (turns[0] == null) {
			return;
		}
		turns[0]!.sort((DreadLayoutEngineSideEnd a, DreadLayoutEngineSideEnd b) => (a.node != b.node) ? a.node.compareTo(b.node) : ((a.side != b.side) ? a.side.compareTo(b.side) : ((a.face != b.face) ? a.face.compareTo(b.face) : ((a.over != b.over) ? NumberCompare.compareToDoubleDouble(a.over, b.over) : ((a.edge != b.edge) ? a.edge.compareTo(b.edge) : ((a.atSource ? 1 : 0) - (b.atSource ? 1 : 0)))))));
		for (int first = 0; first < turns[0]!.length; ) {
			int end = first + 1;
			while ((((end < turns[0]!.length) && (turns[0]![end].node == turns[0]![first].node)) && (turns[0]![end].side == turns[0]![first].side)) && (turns[0]![end].face == turns[0]![first].face)) {
				end++;
			}
			int count = end - first;
			for (int i = first; i < end; i++) {
				DreadLayoutEngineSideEnd turn = turns[0]![i];
				LayoutNode node = graph.nodes[turn.node];
				(double, double) t8593_t = DreadLayoutEngine.split(LayoutPoint.ofDoubleDouble(node.x, node.y), across);
				double centreAcross = t8593_t.$1;
				double centreAlong = t8593_t.$2;
				(double, double) t8594_t = DreadLayoutEngine.split(LayoutPoint.ofDoubleDouble(node.width / 2.0, node.height / 2.0), across);
				double halfAcross = t8594_t.$1;
				double halfAlong = t8594_t.$2;
				double depth = centreAlong + ((((turn.face.toDouble()) * halfAlong) * ((count - (i - first)).toDouble())) / ((count + 1).toDouble()));
				List<LayoutPoint> points = graph.edges[turn.edge].points;
				int at = turn.atSource ? 0 : (points.length - 1);
				(double, double) t8595_t = DreadLayoutEngine.split(points[at], across);
				double portAcross = t8595_t.$1;
				LayoutPoint onSide = DreadLayoutEngine.join(centreAcross + ((turn.side.toDouble()) * halfAcross), depth, across);
				LayoutPoint corner = DreadLayoutEngine.join(portAcross, depth, across);
				points.removeAt(at);
				if (turn.atSource) {
					ListMembers.insertRange<LayoutPoint>(points, 0, <LayoutPoint>[onSide, corner]);
				} else {
					listAddRange(points, <LayoutPoint>[corner, onSide]);
				}
			}
			first = end;
		}
	}

	static void endOnBox(LayoutGraph graph, int e, bool atSource, int v, int across, List<List<DreadLayoutEngineSideEnd>?> turns) {
		List<LayoutPoint> points = graph.edges[e].points;
		int at = atSource ? 0 : (points.length - 1);
		int next = atSource ? 1 : (points.length - 2);
		LayoutNode node = graph.nodes[v];
		(double, double) t8596_t = DreadLayoutEngine.split(points[at], across);
		double portAcross = t8596_t.$1;
		double portAlong = t8596_t.$2;
		(double, double) t8597_t = DreadLayoutEngine.split(points[next], across);
		double nextAcross = t8597_t.$1;
		double nextAlong = t8597_t.$2;
		(double, double) t8598_t = DreadLayoutEngine.split(LayoutPoint.ofDoubleDouble(node.x, node.y), across);
		double centreAcross = t8598_t.$1;
		double centreAlong = t8598_t.$2;
		(double, double) t8599_t = DreadLayoutEngine.split(LayoutPoint.ofDoubleDouble(node.width / 2.0, node.height / 2.0), across);
		double halfAcross = t8599_t.$1;
		double over = (portAcross - centreAcross).abs() - halfAcross;
		if (over <= 0.5) {
			return;
		}
		int side = (portAcross > centreAcross) ? 1 : (-1);
		if ((nextAlong - portAlong).abs() < 0.01) {
			points[at] = DreadLayoutEngine.join(centreAcross + ((side.toDouble()) * halfAcross), portAlong, across);
		} else if ((nextAcross - portAcross).abs() < 0.01) {
			int face = (nextAlong > centreAlong) ? 1 : (-1);
			(turns[0] = turns[0] ?? (<DreadLayoutEngineSideEnd>[])).add(DreadLayoutEngineSideEnd.ofIntBoolIntIntIntDouble(e, atSource, v, side, face, over));
		}
	}

	static (double, double) split(LayoutPoint point, int across) {
		return (across == 0) ? (point.x, point.y) : (point.y, point.x);
	}

	static LayoutPoint join(double across, double along, int axis) {
		return (axis == 0) ? (LayoutPoint.ofDoubleDouble(across, along)) : (LayoutPoint.ofDoubleDouble(along, across));
	}

	static void enclose(LayoutGraph graph, LayoutGroup group) {
		double left = double.infinity;
		double top = double.infinity;
		double right = double.negativeInfinity;
		double bottom = double.negativeInfinity;
		List<int> t8601_l = group.nodes;
		int t8602_n = t8601_l.length;
		for (int t8603_i = 0; t8603_i < t8602_n; t8603_i++) {
			int v = t8601_l[t8603_i];
			{
				LayoutNode node = graph.nodes[v];
				left = math.min(left, node.x - (node.width / 2.0));
				top = math.min(top, node.y - (node.height / 2.0));
				right = math.max(right, node.x + (node.width / 2.0));
				bottom = math.max(bottom, node.y + (node.height / 2.0));
			}
		}
		List<int> t8604_l = group.groups;
		int t8605_n = t8604_l.length;
		for (int t8606_i = 0; t8606_i < t8605_n; t8606_i++) {
			int g = t8604_l[t8606_i];
			{
				LayoutGroup inner = graph.groups[g];
				left = math.min(left, inner.x - (inner.width / 2.0));
				top = math.min(top, inner.y - (inner.height / 2.0));
				right = math.max(right, inner.x + (inner.width / 2.0));
				bottom = math.max(bottom, inner.y + (inner.height / 2.0));
			}
		}
		if (left > right) {
			group.x = 0.0;
			group.y = 0.0;
			group.width = 0.0;
			group.height = 0.0;
			return;
		}
		left -= group.padding;
		right += group.padding;
		top -= group.padding + group.labelHeight;
		bottom += group.padding;
		right = math.max(right, left + group.labelWidth);
		group.width = right - left;
		group.height = bottom - top;
		group.x = left + (group.width / 2.0);
		group.y = top + (group.height / 2.0);
	}

	static void hold(LayoutGraph graph, LayoutGroup group) {
		double left = group.x - (group.width / 2.0);
		double top = group.y - (group.height / 2.0);
		double right = group.x + (group.width / 2.0);
		double bottom = group.y + (group.height / 2.0);
		List<int> t8607_l = group.groups;
		int t8608_n = t8607_l.length;
		for (int t8609_i = 0; t8609_i < t8608_n; t8609_i++) {
			int g = t8607_l[t8609_i];
			{
				LayoutGroup inner = graph.groups[g];
				if ((inner.width <= 0.0) && (inner.height <= 0.0)) {
					continue;
				}
				left = math.min(left, (inner.x - (inner.width / 2.0)) - group.padding);
				top = math.min(top, ((inner.y - (inner.height / 2.0)) - group.padding) - group.labelHeight);
				right = math.max(right, (inner.x + (inner.width / 2.0)) + group.padding);
				bottom = math.max(bottom, (inner.y + (inner.height / 2.0)) + group.padding);
			}
		}
		group.width = right - left;
		group.height = bottom - top;
		group.x = left + (group.width / 2.0);
		group.y = top + (group.height / 2.0);
	}

	static (double, double) middle(LayoutGraph graph, LayoutEdge edge) {
		if (edge.points.length > 0) {
			LayoutPoint a = edge.points[(edge.points.length - 1) ~/ 2];
			LayoutPoint b = edge.points[edge.points.length ~/ 2];
			return ((a.x + b.x) / 2.0, (a.y + b.y) / 2.0);
		}
		(double, double) t8610_t = DreadLayoutEngine.end(graph, edge.source, edge.sourceGroup);
		double sx = t8610_t.$1;
		double sy = t8610_t.$2;
		(double, double) t8611_t = DreadLayoutEngine.end(graph, edge.target, edge.targetGroup);
		double tx = t8611_t.$1;
		double ty = t8611_t.$2;
		return ((sx + tx) / 2.0, (sy + ty) / 2.0);
	}

	static (double, double) end(LayoutGraph graph, int node, int group) {
		return (node >= 0) ? (graph.nodes[node].x, graph.nodes[node].y) : ((group >= 0) ? (graph.groups[group].x, graph.groups[group].y) : (0.0, 0.0));
	}
}
