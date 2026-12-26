// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PeleLayoutEngine implements ILayoutEngine {
	static const double SideClear = 12.0;
	static const double Separation = 24.0;
	bool _levels = false;
	static final PeleLayoutEngine instance = PeleLayoutEngine(false);
	static final PeleLayoutEngine levels = PeleLayoutEngine(true);
	static const int CompactionTrunk = 6;

	PeleLayoutEngine(bool levels) {
		this._levels = levels;
	}

	String get name {
		return this._levels ? "dread.levels" : "dread";
	}

	void layout(LayoutGraph graph, CancellationToken cancellationToken) {
		this.layoutWithLayoutGraphDagreScratchDreadConfigBoolCancellationToken(graph, null, null, false, cancellationToken);
	}

	void layoutWithLayoutGraphDreadConfigCancellationToken(LayoutGraph graph, DreadConfig? dread, CancellationToken cancellationToken) {
		this.layoutWithLayoutGraphDagreScratchDreadConfigBoolCancellationToken(graph, null, dread, false, cancellationToken);
	}

	void layoutWithLayoutGraphDagreScratchDreadConfigBoolCancellationToken(LayoutGraph graph, DagreScratch? pool, DreadConfig? dread, bool byLevels, CancellationToken cancellationToken) {
		bool levels = this._levels || byLevels;
		if (graph == null) {
			throw ArgumentError("ArgumentNullException: graph");
		}
		cancellationToken.throwIfCancellationRequested();
		IEngineScratch? t13500_b = (pool == null) ? null : pool!.engine(() => PeleLayoutEnginePeleBuffers());
		PeleLayoutEnginePeleBuffers buffers = (t13500_b is PeleLayoutEnginePeleBuffers ? t13500_b as PeleLayoutEnginePeleBuffers : null) ?? (PeleLayoutEnginePeleBuffers());
		PeleScratch scratch = buffers.scratch;
		PeleArena arena = scratch.arena;
		arena.reset();
		Int32List nodes = PeleLayoutEngine.byDeclared(graph.nodes.length, graph, false, arena);
		Int32List edges = PeleLayoutEngine.byDeclared(graph.edges.length, graph, true, arena);
		Int32List place = arena.ints(graph.nodes.length);
		for (int i = 0; i < nodes.length; i++) {
			place[nodes[i]] = i;
		}
		PeleDiagram d = PeleDiagram.ofIntIntIntPeleArena(graph.nodes.length, graph.groups.length, graph.edges.length, arena);
		d.direction = graph.direction;
		d.nodeSpacing = graph.nodeSpacing;
		d.rankSpacing = graph.rankSpacing;
		d.routing = 1;
		d.headRoom = 7.0;
		d.centre = ((dread == null) ? null : dread!.centre) ?? true;
		d.endsInLine = ((dread == null) ? null : dread!.inLine) ?? true;
		d.narrow = ((dread == null) ? null : dread!.narrow) ?? true;
		d.pack = ((dread == null) ? null : dread!.pack) ?? true;
		d.levels = levels;
		d.square = true;
		d.choosePull = true;
		double? t13501_p = null;
		d.groupMargin = (((levels && ((t13501_p = (dread == null) ? null : dread!.levels.margin) != null)) && t13501_p!.isFinite) && (t13501_p! > 0.0)) ? t13501_p! : 0.0;
		PeleLayoutEngine.separate(d, (dread == null) ? null : dread!.separation);
		for (int i = 0; i < nodes.length; i++) {
			LayoutNode node = graph.nodes[nodes[i]];
			d.nodeWidth[i] = node.width;
			d.nodeHeight[i] = node.height;
			d.nodeParent[i] = node.group;
			d.nodeSpan[i] = PeleLayoutEngine.span(node, true);
			d.nodeSpanSideways[i] = PeleLayoutEngine.span(node, false);
		}
		double? t13502_p = null;
		double strip = (((levels && ((t13502_p = (dread == null) ? null : dread!.levels.strip) != null)) && t13502_p!.isFinite) && (t13502_p! > 0.0)) ? t13502_p! : 0.0;
		for (int j = 0; j < graph.groups.length; j++) {
			LayoutGroup group = graph.groups[j];
			d.groupParent[j] = group.group;
			int? t13503_p;
			d.groupDirection[j] = ((t13503_p = group.direction) != null) ? t13503_p! : (-1);
			d.groupPadTop[j] = group.padding + strip;
			d.groupPadRight[j] = group.padding + strip;
			d.groupPadBottom[j] = group.padding + strip;
			d.groupPadLeft[j] = group.padding + strip;
			d.groupTitleWidth[j] = group.labelWidth;
			d.groupTitleHeight[j] = group.labelHeight;
		}
		for (int e = 0; e < edges.length; e++) {
			LayoutEdge edge = graph.edges[edges[e]];
			d.edgeSource[e] = (edge.source >= 0) ? place[edge.source] : (graph.nodes.length + edge.sourceGroup);
			d.edgeTarget[e] = (edge.target >= 0) ? place[edge.target] : (graph.nodes.length + edge.targetGroup);
			d.edgeMinLen[e] = edge.minLength;
			d.edgeHeads[e] = 1 | ((edge.sourceMarker > 0.0) ? 2 : 0);
			d.edgeStartMarker[e] = edge.sourceMarker;
			d.edgeEndMarker[e] = edge.targetMarker;
			List<LayoutLabel> t13504_l = edge.labels;
			int t13505_n = t13504_l.length;
			for (int t13506_i = 0; t13506_i < t13505_n; t13506_i++) {
				LayoutLabel label = t13504_l[t13506_i];
				{
					if (label.width <= 0.0) {
						continue;
					}
					if (label.placement == 0) {
						d.edgeLabelWidth[e] = label.width + 16.0;
						d.edgeLabelHeight[e] = label.height + 8.0;
					} else if (label.placement == 2) {
						d.edgeStartLabelWidth[e] = label.width;
						d.edgeStartLabelHeight[e] = label.height;
					} else {
						d.edgeEndLabelWidth[e] = label.width;
						d.edgeEndLabelHeight[e] = label.height;
					}
				}
			}
		}
		PeleLayoutEngine.share(graph, edges, d, dread);
		scratch.check = cancellationToken.canBeCanceled ? (PeleCheck(cancellationToken.throwIfCancellationRequested)) : null;
		try {
			PeleDiagramLayout.run(d, scratch);
		} finally {
			buffers.release();
		}
		cancellationToken.throwIfCancellationRequested();
		for (int i = 0; i < nodes.length; i++) {
			graph.nodes[nodes[i]].x = d.nodeX[i];
			graph.nodes[nodes[i]].y = d.nodeY[i];
		}
		for (int j = 0; j < graph.groups.length; j++) {
			LayoutGroup group = graph.groups[j];
			group.x = d.groupX[j];
			group.y = d.groupY[j];
			group.width = d.groupWidth[j];
			group.height = d.groupHeight[j];
		}
		for (int e = 0; e < edges.length; e++) {
			LayoutEdge edge = graph.edges[edges[e]];
			PeleRoute? route = d.edgeRoute[e];
			edge.points.clear();
			for (int k = 0; k < route!.count; k += 3) {
				edge.points.add(LayoutPoint.ofDoubleDouble(route!.values[k], route!.values[k + 1]));
			}
			List<LayoutLabel> t13508_l = edge.labels;
			int t13509_n = t13508_l.length;
			for (int t13510_i = 0; t13510_i < t13509_n; t13510_i++) {
				LayoutLabel label = t13508_l[t13510_i];
				{
					if (label.placement == 0) {
						label.x = d.edgeLabelX[e];
						label.y = d.edgeLabelY[e];
					} else if (label.placement == 2) {
						label.x = d.edgeStartLabelX[e];
						label.y = d.edgeStartLabelY[e];
					} else {
						label.x = d.edgeEndLabelX[e];
						label.y = d.edgeEndLabelY[e];
					}
				}
			}
		}
		graph.width = d.width;
		graph.height = d.height;
	}

	static void separate(PeleDiagram d, double? given) {
		double separation = (((given != null) && given!.isFinite) && (given! >= 0.0)) ? given! : 24.0;
		if (separation == 0.0) {
			return;
		}
		d.edgeSpacing = separation;
		d.metrics.portPitch = separation;
		d.metrics.minPitch = separation;
		d.metrics.trackPitch = separation;
		d.metrics.trackSpread = separation;
	}

	static void share(LayoutGraph graph, Int32List edges, PeleDiagram d, DreadConfig? dread) {
		double? t13511_p;
		int trunk = ((((t13511_p = (dread == null) ? null : dread!.trunk) != null) && t13511_p!.isFinite) && (t13511_p! > 0.0)) ? (t13511_p!.toInt()) : 0;
		double? t13512_p;
		double compaction = (((t13512_p = (dread == null) ? null : dread!.compaction) != null) && t13512_p!.isFinite) ? MathClamp.clampDoubleDoubleDouble(t13512_p!, 0.0, 1.0) : 0.0;
		int from = (trunk > 0) ? trunk : 2147483647;
		if (compaction > 0.0) {
			from = math.max(2, ((((trunk > 0) ? trunk : 6).toDouble()) * (1.0 - compaction)).ceilToDouble().toInt());
		}
		bool joins = ((dread == null) ? null : dread!.joinTargets) ?? false;
		if ((from == 2147483647) && (!joins)) {
			return;
		}
		Map<(int, int), int> leaving = <(int, int), int>{};
		Map<(int, int), int> entering = <(int, int), int>{};
		for (int e = 0; e < edges.length; e++) {
			LayoutEdge edge = graph.edges[edges[e]];
			if (!PeleLayoutEngine.plain(edge)) {
				continue;
			}
			if (edge.source >= 0) {
				leaving[(edge.source, edge.line)] = (dictionaryGetValueOrDefault<(int, int), int>(leaving, (edge.source, edge.line), 0)) + 1;
			}
			if (edge.target >= 0) {
				entering[(edge.target, edge.line)] = (dictionaryGetValueOrDefault<(int, int), int>(entering, (edge.target, edge.line), 0)) + 1;
			}
		}
		for (int e = 0; e < edges.length; e++) {
			LayoutEdge edge = graph.edges[edges[e]];
			if (!PeleLayoutEngine.plain(edge)) {
				continue;
			}
			d.edgeSourceShared[e] = (edge.source >= 0) && ((dictionaryGet<(int, int), int>(leaving, (edge.source, edge.line))) >= from);
			d.edgeTargetShared[e] = (joins && (edge.target >= 0)) && ((dictionaryGet<(int, int), int>(entering, (edge.target, edge.line))) >= 2);
		}
	}

	static bool plain(LayoutEdge edge) {
		if (edge.invisible || ((edge.source >= 0) && (edge.source == edge.target))) {
			return false;
		}
		List<LayoutLabel> t13513_l = edge.labels;
		int t13514_n = t13513_l.length;
		for (int t13515_i = 0; t13515_i < t13514_n; t13515_i++) {
			LayoutLabel label = t13513_l[t13515_i];
			{
				if (label.width > 0.0) {
					return false;
				}
			}
		}
		return true;
	}

	static Int32List byDeclared(int count, LayoutGraph graph, bool edges, PeleArena arena) {
		Float64List keys = arena.doubles(count);
		Int32List order = arena.ints(count);
		int undeclared = 0;
		for (int i = 0; i < count; i++) {
			undeclared = math.max(undeclared, (edges ? graph.edges[i].declared : graph.nodes[i].declared) + 1);
		}
		for (int i = 0; i < count; i++) {
			int declared = edges ? graph.edges[i].declared : graph.nodes[i].declared;
			keys[i] = ((declared >= 0) ? (declared) : (undeclared + (i))).toDouble();
			order[i] = i;
		}
		PeleSort.stableByKey(order, 0, count, keys, arena.ints(count));
		return order;
	}

	static double span(LayoutNode node, bool vertical) {
		double side = vertical ? node.width : node.height;
		List<LayoutPoint>? outline = null;
		if (((outline = node.outline) != null) && (outline!.length > 0)) {
			double first = double.infinity;
			double last = double.negativeInfinity;
			List<LayoutPoint> t13518_l = outline!;
			int t13519_n = t13518_l.length;
			for (int t13520_i = 0; t13520_i < t13519_n; t13520_i++) {
				LayoutPoint point = t13518_l[t13520_i];
				{
					double along = vertical ? point.y : point.x;
					first = math.min(first, along);
					last = math.max(last, along);
				}
			}
			side = math.min(PeleLayoutEngine.flat(outline!, vertical, first), PeleLayoutEngine.flat(outline!, vertical, last));
		}
		return math.max(0.0, side - 24.0);
	}

	static double flat(List<LayoutPoint> outline, bool vertical, double at) {
		double from = double.infinity;
		double to = double.negativeInfinity;
		List<LayoutPoint> t13521_l = outline;
		int t13522_n = t13521_l.length;
		for (int t13523_i = 0; t13523_i < t13522_n; t13523_i++) {
			LayoutPoint point = t13521_l[t13523_i];
			{
				if (((vertical ? point.y : point.x) - at).abs() > 0.5) {
					continue;
				}
				double across = vertical ? point.x : point.y;
				from = math.min(from, across);
				to = math.max(to, across);
			}
		}
		return (to >= from) ? (to - from) : 0.0;
	}
}
