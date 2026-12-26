// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneLayout {
	static const double TopLaneTitleBandHeight = 21.0;
	static const double MinTopLaneHorizontalPadding = 20.0;
	static const double MinHeaderMargin = 36.0;

	static bool place(SwimlaneGraph layout, SwimlaneOptions options) {
		SwimlaneLayout.placeTopToBottom(layout, options);
		return SwimlaneLayout.transform(layout, options);
	}

	static void run(SwimlaneGraph layout, SwimlaneOptions options) {
		SwimlaneLayout.placeTopToBottom(layout, options);
		List<SwimlaneEdge> t1949_l = layout.edges;
		int t1950_n = t1949_l.length;
		for (int t1951_i = 0; t1951_i < t1950_n; t1951_i++) {
			SwimlaneEdge edge = t1949_l[t1951_i];
			{
				edge.points = null;
			}
		}
		SwimlaneRouter.routeEdgesOrthogonal(layout, options.direction);
		SwimlaneLayout.postProcess(layout, options);
	}

	static void postProcess(SwimlaneGraph layout, SwimlaneOptions options) {
		if (!SwimlaneLayout.transform(layout, options)) {
			return;
		}
		List<SwimlaneNode> nodes = layout.nodes;
		List<SwimlaneEdge> edges = layout.edges;
		List<SwimlaneEdge> t1952_l = edges;
		int t1953_n = t1952_l.length;
		for (int t1954_i = 0; t1954_i < t1953_n; t1954_i++) {
			SwimlaneEdge edge = t1952_l[t1954_i];
			{
				List<SwimlanePoint>? points = null;
				if ((!edge.isLayoutOnly) && (((points = edge.points) != null) && (points!.length >= 2))) {
					edge.points = SwimlaneGeometry.simplifyPolyline(SwimlaneGeometry.orthogonalizePolyline(points!));
				}
			}
		}
		SwimlaneDetourSimplification.simplifyDetouredEdges(edges, nodes);
		SwimlaneSiblingSharedFaceRouting.straightenCollinearSiblingDetours(edges, nodes);
		SwimlanePortSwap.portSwapToLShape(edges, nodes);
		SwimlaneNodeMap nodeByIdMap = SwimlaneNodeMap(nodes);
		SwimlaneLabelAnchoring.anchorLabelsToPolyline(edges, nodeByIdMap);
		SwimlaneEndpointClip.clipEdgeEndpointsToNodeBoundaries(edges, nodeByIdMap);
		SwimlaneTerminalStub.collapseShortTerminalStub(edges, nodeByIdMap);
		SwimlaneSharedTrackNudging.nudgeSharedInteriorSubpaths(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.separateSharedRenderedTerminalLanes(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.collapseRedundantRectangularDoglegs(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.liftObstacleHuggingSameSideRails(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.swapDestinationTerminalTailsToReduceCrossings(edges, nodeByIdMap);
		SwimlaneLayout.finalizeRenderedEdges(edges, nodeByIdMap);
		SwimlaneSharedTrackNudging.nudgeSharedInteriorSubpaths(edges, nodeByIdMap);
		SwimlaneLayout.finalizeRenderedEdges(edges, nodeByIdMap);
		SwimlaneTitleBands.apply(layout, options.direction);
	}

	static void finalizeRenderedEdges(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap) {
		SwimlaneMaterializedGeometry.resolveRenderedOrthogonalCrossings(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.separateSharedRenderedTerminalLanes(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.reassignCrossingExternalRailChannels(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.shortcutRedundantOrthogonalJogs(edges, nodeByIdMap);
		SwimlaneLabelAnchoring.anchorLabelsToPolyline(edges, nodeByIdMap);
		SwimlaneEndpointClip.prepareEdgeEndpointsForRenderer(edges, nodeByIdMap);
		SwimlaneMaterializedGeometry.liftObstacleHuggingSameSideRails(edges, nodeByIdMap);
		SwimlaneLabelAnchoring.anchorLabelsToPolyline(edges, nodeByIdMap);
		SwimlaneEndpointClip.prepareEdgeEndpointsForRenderer(edges, nodeByIdMap);
	}

	static void placeTopToBottom(SwimlaneGraph layout, SwimlaneOptions options) {
		PhaseGraph g = SwimlaneLayout.graphView(layout);
		PhaseGraph g0 = PhaseGraph.normalize(g);
		List<String>? laneOrder = options.automaticLaneOrdering ? SwimlaneOrdering.optimizeTopLaneOrder(g0) : null;
		PhaseGraph acyclic = SwimlaneLayering.removeCycles(g0);
		(List<List<String>>, Map<String, int>) t1957_t = options.ignoreCrossLaneEdges ? SwimlaneLayering.laneAwareCompact(acyclic, options.direction) : SwimlaneLayering.gravity(acyclic, options.optimizeRanksByCrossings);
		List<List<String>>? layering = t1957_t.$1;
		Map<String, int>? rankOf = t1957_t.$2;
		(List<List<String>>, PhaseGraph) t1958_t = SwimlaneLayering.makeProper(layering!, rankOf!, acyclic);
		List<List<String>>? properLayers = t1958_t.$1;
		PhaseGraph? withDummies = t1958_t.$2;
		List<List<String>> ordered = SwimlaneOrdering.orderLayers(properLayers!, withDummies!, laneOrder);
		(Map<String, double>, Map<String, double>) t1959_t = SwimlaneCoordinates.assign(ordered, withDummies!, options, laneOrder);
		Map<String, double>? x = t1959_t.$1;
		Map<String, double>? y = t1959_t.$2;
		SwimlaneLayout.writeBack(g, ordered, x!, y!, options);
	}

	static bool transform(SwimlaneGraph layout, SwimlaneOptions options) {
		bool hasContent = SwimlaneDirections.hasContent(layout.nodes);
		String t1960_s;
		return (((t1960_s = options.direction) == "LR") || (t1960_s == "RL")) ? ((!hasContent) || SwimlaneDirections.applyLeftToRight(layout, options.direction)) : ((t1960_s == "BT") ? ((!hasContent) || SwimlaneDirections.applyBottomToTop(layout)) : true);
	}

	static PhaseGraph graphView(SwimlaneGraph layout) {
		Map<String, SwimlaneNode> nodeById = <String, SwimlaneNode>{};
		List<String> order = <String>[];
		List<SwimlaneNode> t1961_l = layout.nodes;
		int t1962_n = t1961_l.length;
		for (int t1963_i = 0; t1963_i < t1962_n; t1963_i++) {
			SwimlaneNode node = t1961_l[t1963_i];
			{
				if (node.isEdgeLabel) {
					continue;
				}
				if (!nodeById.containsKey(node.id)) {
					order.add(node.id);
				}
				nodeById[node.id] = node;
			}
		}
		List<PhaseEdge> edges = <PhaseEdge>[];
		List<SwimlaneEdge> t1964_l = layout.edges;
		int t1965_n = t1964_l.length;
		for (int t1966_i = 0; t1966_i < t1965_n; t1966_i++) {
			SwimlaneEdge e = t1964_l[t1966_i];
			{
				if (((((e.start ?? "").isEmpty) || ((e.end ?? "").isEmpty)) || e.isLayoutOnly) || (e.start! == e.end!)) {
					continue;
				}
				edges.add(PhaseEdge(e.id, e.start!, e.end!, e));
			}
		}
		List<String> nodes = <String>[];
		for (int i = layout.nodes.length - 1; i >= 0; i--) {
			if ((!layout.nodes[i].isEdgeLabel) && layout.nodes[i].isGroup) {
				nodes.add(layout.nodes[i].id);
			}
		}
		List<SwimlaneNode> t1967_l = layout.nodes;
		int t1968_n = t1967_l.length;
		for (int t1969_i = 0; t1969_i < t1968_n; t1969_i++) {
			SwimlaneNode n = t1967_l[t1969_i];
			{
				if ((!n.isEdgeLabel) && (!n.isGroup)) {
					nodes.add(n.id);
				}
			}
		}
		PhaseGraph t1970_new = PhaseGraph();
		t1970_new.nodes = nodes;
		t1970_new.edges = edges;
		t1970_new.layout = layout;
		t1970_new.nodeById = nodeById;
		t1970_new.nodeOrder = order;
		return t1970_new;
	}

	static double topLaneHorizontalPadding(SwimlaneNode lane) {
		return math.max(lane.padding ?? 20.0, 20.0);
	}

	static void writeBack(PhaseGraph g, List<List<String>> layers, Map<String, double> coordsX, Map<String, double> coordsY, SwimlaneOptions options) {
		SwimlaneGraph layout = g.layout;
		for (int layerIndex = 0; layerIndex < layers.length; layerIndex++) {
			int orderIndex = 0;
			List<String> t1971_l = layers[layerIndex];
			int t1972_n = t1971_l.length;
			for (int t1973_i = 0; t1973_i < t1972_n; t1973_i++) {
				String id = t1971_l[t1973_i];
				{
					List<SwimlaneNode?> node = List<SwimlaneNode?>.filled(1, null);
					if (dictionaryTryGetValue<String, SwimlaneNode>(g.nodeById, id, node, null)) {
						node[0]!.layer = layerIndex;
						node[0]!.order = orderIndex;
						Float64List nx = Float64List(1);
						node[0]!.x = (dictionaryTryGetValue<String, double>(coordsX, id, nx, 0.0)) ? nx[0] : ((orderIndex.toDouble()) * options.nodeGap);
						Float64List ny = Float64List(1);
						node[0]!.y = (dictionaryTryGetValue<String, double>(coordsY, id, ny, 0.0)) ? ny[0] : ((layerIndex.toDouble()) * options.layerGap);
					}
					orderIndex++;
				}
			}
		}
		List<SwimlaneNode> allNodes = layout.nodes;
		List<SwimlaneNode> t1974_l = allNodes;
		int t1975_n = t1974_l.length;
		for (int t1976_i = 0; t1976_i < t1975_n; t1976_i++) {
			SwimlaneNode label = t1974_l[t1976_i];
			{
				Float64List lx = Float64List(1);
				Float64List ly = Float64List(1);
				if ((label.isEdgeLabel && (dictionaryTryGetValue<String, double>(coordsX, label.id, lx, 0.0))) && (dictionaryTryGetValue<String, double>(coordsY, label.id, ly, 0.0))) {
					label.x = lx[0];
					label.y = ly[0];
				}
			}
		}
		Map<String, SwimlaneLayoutBounds> groupBounds = <String, SwimlaneLayoutBounds>{};
		SwimlaneLanes lanes = SwimlaneLanes(allNodes);
		List<SwimlaneNode> topLevelGroups = <SwimlaneNode>[];
		List<SwimlaneNode> t1977_l = SwimlaneLayout.groupsDeepestFirst(allNodes);
		int t1978_n = t1977_l.length;
		for (int t1979_i = 0; t1979_i < t1978_n; t1979_i++) {
			SwimlaneNode group = t1977_l[t1979_i];
			{
				if (lanes.isLane(group.id)) {
					topLevelGroups.add(group);
				}
				double minX = double.infinity;
				double maxX = double.negativeInfinity;
				double minY = double.infinity;
				double maxY = double.negativeInfinity;
				List<SwimlaneNode> t1980_l = allNodes;
				int t1981_n = t1980_l.length;
				for (int t1982_i = 0; t1982_i < t1981_n; t1982_i++) {
					SwimlaneNode child = t1980_l[t1982_i];
					{
						if (child.parentId != group.id) {
							continue;
						}
						Float64List vx = Float64List(1);
						double? cx = child.x ?? ((dictionaryTryGetValue<String, double>(coordsX, child.id, vx, 0.0)) ? vx[0] : null);
						Float64List vy = Float64List(1);
						double? cy = child.y ?? ((dictionaryTryGetValue<String, double>(coordsY, child.id, vy, 0.0)) ? vy[0] : null);
						if ((cx == null) || (cy == null)) {
							continue;
						}
						double cw = child.width ?? 0.0;
						double ch = child.height ?? 0.0;
						if (!child.isEdgeLabel) {
							minX = SwimlaneDirections.jsMin(minX, cx! - (cw / 2.0));
							maxX = SwimlaneDirections.jsMax(maxX, cx! + (cw / 2.0));
						}
						minY = SwimlaneDirections.jsMin(minY, cy! - (ch / 2.0));
						maxY = SwimlaneDirections.jsMax(maxY, cy! + (ch / 2.0));
					}
				}
				if ((minX == double.infinity) || (minY == double.infinity)) {
					group.x = group.x ?? 0.0;
					group.y = group.y ?? 0.0;
					group.width = group.width ?? 0.0;
					group.height = group.height ?? 0.0;
					continue;
				}
				double pad = group.padding ?? 20.0;
				double horizontalPad = ((group.parentId ?? "").isEmpty) ? (2.0 * SwimlaneLayout.topLaneHorizontalPadding(group)) : pad;
				group.x = (minX + maxX) / 2.0;
				group.y = (minY + maxY) / 2.0;
				group.width = math.max(0.0, maxX - minX) + horizontalPad;
				group.height = math.max(0.0, maxY - minY) + pad;
				groupBounds[group.id] = SwimlaneLayoutBounds.ofDoubleDoubleDoubleDouble(minX, maxX, minY, maxY);
			}
		}
		if ((topLevelGroups.length == 0) || (groupBounds.length == 0)) {
			return;
		}
		double globalMinY = double.infinity;
		double globalMaxY = double.negativeInfinity;
		double maxPad = 0.0;
		List<SwimlaneNode> t1983_l = topLevelGroups;
		int t1984_n = t1983_l.length;
		for (int t1985_i = 0; t1985_i < t1984_n; t1985_i++) {
			SwimlaneNode lane = t1983_l[t1985_i];
			{
				double pad = lane.padding ?? 20.0;
				if (pad > maxPad) {
					maxPad = pad;
				}
				List<SwimlaneLayoutBounds?> b = List<SwimlaneLayoutBounds?>.filled(1, null);
				if (dictionaryTryGetValue<String, SwimlaneLayoutBounds>(groupBounds, lane.id, b, SwimlaneLayoutBounds())) {
					globalMinY = SwimlaneDirections.jsMin(globalMinY, b[0]!.minY);
					globalMaxY = SwimlaneDirections.jsMax(globalMaxY, b[0]!.maxY);
				}
			}
		}
		if ((globalMinY == double.infinity) || (globalMaxY == double.negativeInfinity)) {
			return;
		}
		double laneHeight = math.max(0.0, globalMaxY - globalMinY) + (2.0 * math.max(maxPad, 36.0));
		double centerY = (globalMinY + globalMaxY) / 2.0;
		List<SwimlaneNode> t1986_l = topLevelGroups;
		int t1987_n = t1986_l.length;
		for (int t1988_i = 0; t1988_i < t1987_n; t1988_i++) {
			SwimlaneNode lane = t1986_l[t1988_i];
			{
				lane.y = centerY;
				lane.height = laneHeight;
				lane.contentTop = globalMinY;
			}
		}
		List<SwimlaneNode> sortedLanes = List.of(topLevelGroups);
		JsSort.sort<SwimlaneNode>(sortedLanes, (SwimlaneNode a, SwimlaneNode b) => (a.x ?? 0.0) - (b.x ?? 0.0));
		List<String> laneIds = <String>[];
		List<double> centers = <double>[];
		List<double> baseWidths = <double>[];
		List<SwimlaneNode> t1989_l = sortedLanes;
		int t1990_n = t1989_l.length;
		for (int t1991_i = 0; t1991_i < t1990_n; t1991_i++) {
			SwimlaneNode lane = t1989_l[t1991_i];
			{
				List<SwimlaneLayoutBounds?> b = List<SwimlaneLayoutBounds?>.filled(1, null);
				if (dictionaryTryGetValue<String, SwimlaneLayoutBounds>(groupBounds, lane.id, b, SwimlaneLayoutBounds())) {
					laneIds.add(lane.id);
					centers.add((b[0]!.minX + b[0]!.maxX) / 2.0);
					baseWidths.add(math.max(0.0, b[0]!.maxX - b[0]!.minX) + (2.0 * SwimlaneLayout.topLaneHorizontalPadding(lane)));
				}
			}
		}
		int count = laneIds.length;
		if (count == 0) {
			return;
		}
		Map<String, double> laneWidths = <String, double>{};
		if (count == 1) {
			laneWidths[laneIds[0]] = baseWidths[0];
		} else {
			Float64List u = Float64List(count);
			for (int i = 0; i < (count - 1); i++) {
				u[i + 1] = (2.0 * (centers[i + 1] - centers[i])) - u[i];
			}
			double lowerBound = 0.0;
			double upperBound = double.infinity;
			for (int i = 0; i < count; i++) {
				if ((i.remainder(2)) == 0) {
					lowerBound = SwimlaneDirections.jsMax(lowerBound, baseWidths[i] - u[i]);
				} else {
					upperBound = SwimlaneDirections.jsMin(upperBound, u[i] - baseWidths[i]);
				}
			}
			double free = (lowerBound <= upperBound) ? ((lowerBound + upperBound) / 2.0) : lowerBound;
			for (int i = 0; i < count; i++) {
				double w = u[i] + (((i.remainder(2)) == 0) ? free : (-free));
				laneWidths[laneIds[i]] = SwimlaneDirections.jsMax(baseWidths[i], w);
			}
		}
		List<SwimlaneNode> t1992_l = topLevelGroups;
		int t1993_n = t1992_l.length;
		for (int t1994_i = 0; t1994_i < t1993_n; t1994_i++) {
			SwimlaneNode lane = t1992_l[t1994_i];
			{
				Float64List w = Float64List(1);
				if (dictionaryTryGetValue<String, double>(laneWidths, lane.id, w, 0.0)) {
					lane.width = w[0];
				}
				SwimlaneLayout.assignTopLaneTitleRect(lane);
			}
		}
	}

	static List<SwimlaneNode> groupsDeepestFirst(List<SwimlaneNode> allNodes) {
		Map<String, SwimlaneNode> byId = <String, SwimlaneNode>{};
		int depthFn(SwimlaneNode node) {
			int depth = 0;
			String? parentId = node.parentId;
			Set<String> seen = <String>{node.id};
			while ((parentId != null) && (!seen.contains(parentId!))) {
				seen.add(parentId!);
				depth++;
				SwimlaneNode? parent = byId[parentId!];
				parentId = (parent == null) ? null : parent!.parentId;
			}
			return depth;
		}
		List<SwimlaneNode> t1995_l = allNodes;
		int t1996_n = t1995_l.length;
		for (int t1997_i = 0; t1997_i < t1996_n; t1997_i++) {
			SwimlaneNode node = t1995_l[t1997_i];
			{
				byId[node.id] = node;
			}
		}
		List<(SwimlaneNode, int)> groups = <(SwimlaneNode, int)>[];
		List<SwimlaneNode> t1998_l = allNodes;
		int t1999_n = t1998_l.length;
		for (int t2000_i = 0; t2000_i < t1999_n; t2000_i++) {
			SwimlaneNode n = t1998_l[t2000_i];
			{
				if (n.isGroup) {
					groups.add((n, depthFn(n)));
				}
			}
		}
		JsSort.sort<(SwimlaneNode, int)>(groups, ((SwimlaneNode, int) a, (SwimlaneNode, int) b) => (b.$2 - a.$2).toDouble());
		List<SwimlaneNode> deepestFirst = <SwimlaneNode>[];
		List<(SwimlaneNode, int)> t2001_l = groups;
		int t2002_n = t2001_l.length;
		for (int t2003_i = 0; t2003_i < t2002_n; t2003_i++) {
			(SwimlaneNode, int) t2004_e = t2001_l[t2003_i];
			SwimlaneNode entry_1 = t2004_e.$1;
			int entry_2 = t2004_e.$2;
			{
				deepestFirst.add(entry_1);
			}
		}
		return deepestFirst;
	}

	static void assignTopLaneTitleRect(SwimlaneNode lane) {
		double? laneX = lane.x;
		double? laneY = lane.y;
		double? laneWidth = lane.width;
		double? laneHeight = lane.height;
		double? laneContentTop = lane.contentTop;
		if ((((((((((((laneX == null) || (laneY == null)) || (laneWidth == null)) || (laneHeight == null)) || (laneContentTop == null)) || (!laneX!.isFinite)) || (!laneY!.isFinite)) || (!laneWidth!.isFinite)) || (!laneHeight!.isFinite)) || (!laneContentTop!.isFinite)) || (laneWidth! <= 0.0)) || (laneHeight! <= 0.0)) {
			lane.titleRect = null;
			return;
		}
		double top = laneY! - (laneHeight! / 2.0);
		double headerBottom = math.min(laneContentTop!, laneY! + (laneHeight! / 2.0));
		double bottom = top + math.min(21.0, math.max(0.0, headerBottom - top));
		lane.titleRect = (bottom <= top) ? null : (SwimlaneRect.ofDoubleDoubleDoubleDouble(laneX! - (laneWidth! / 2.0), laneX! + (laneWidth! / 2.0), top, bottom));
	}
}
