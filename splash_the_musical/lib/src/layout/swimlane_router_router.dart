// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneRouterRouter {
	late final SwimlaneGraph _layout;
	final List<SwimlaneRouterRoutingEdge> _edges = <SwimlaneRouterRoutingEdge>[];
	final Map<String, SwimlaneNode> _nodeById = <String, SwimlaneNode>{};
	final Map<String, String> _laneByNodeId = <String, String>{};
	final List<SwimlaneRouterPipe> _pipes = <SwimlaneRouterPipe>[];
	bool _isLR = false;
	final List<SwimlaneRouterObstacle> _obstacles = <SwimlaneRouterObstacle>[];
	final List<SwimlaneRouterRoutedSegment> _allRoutedSegments = <SwimlaneRouterRoutedSegment>[];
	late final List<List<int>?> _edgeSegmentIndices;
	final Set<int> _straightIntraLaneEdges = <int>{};
	final Map<String, int> _incidentEdgeTotals = <String, int>{};
	final List<SwimlaneRouterEdgeSideInfo> _sideInfos = <SwimlaneRouterEdgeSideInfo>[];
	final Map<int, SwimlaneRouterEdgeSideInfo> _sideInfoByIdx = <int, SwimlaneRouterEdgeSideInfo>{};
	final Map<(String, int), int> _sideLoad = <(String, int), int>{};
	final List<(String, int, bool, List<SwimlaneRouterPortEntry>)> _portGroupList = <(String, int, bool, List<SwimlaneRouterPortEntry>)>[];
	final Map<(String, int, bool), List<SwimlaneRouterPortEntry>> _portGroups = <(String, int, bool), List<SwimlaneRouterPortEntry>>{};
	final Map<(int, bool), double> _portOffsets = <(int, bool), double>{};
	final Map<int, SwimlaneRouterDestInfo> _destInfoCache = <int, SwimlaneRouterDestInfo>{};

	SwimlaneRouterRouter(SwimlaneGraph layout, String direction) {
		this._layout = layout;
		List<SwimlaneEdge> t2585_l = layout.edges;
		int t2586_n = t2585_l.length;
		for (int t2587_i = 0; t2587_i < t2586_n; t2587_i++) {
			SwimlaneEdge oe = t2585_l[t2587_i];
			{
				if (oe.isLayoutOnly) {
					continue;
				}
				SwimlaneRouterRoutingEdge t2588_new = SwimlaneRouterRoutingEdge();
				t2588_new.original = oe;
				t2588_new.points = oe.points;
				this._edges.add(t2588_new);
			}
		}
		this._edgeSegmentIndices = List<List<int>?>.filled(this._edges.length, null);
		this._isLR = direction == "LR";
		List<SwimlaneNode> nodes = layout.nodes;
		List<SwimlaneNode> t2589_l = nodes;
		int t2590_n = t2589_l.length;
		for (int t2591_i = 0; t2591_i < t2590_n; t2591_i++) {
			SwimlaneNode n = t2589_l[t2591_i];
			{
				this._nodeById[n.id] = n;
			}
		}
		SwimlaneLanes laneModel = SwimlaneLanes(nodes);
		List<SwimlaneNode> laneGroups = <SwimlaneNode>[];
		List<SwimlaneNode> t2592_l = nodes;
		int t2593_n = t2592_l.length;
		for (int t2594_i = 0; t2594_i < t2593_n; t2594_i++) {
			SwimlaneNode n = t2592_l[t2594_i];
			{
				if (laneModel.isLane(n.id)) {
					laneGroups.add(n);
				}
			}
		}
		List<SwimlaneNode> t2595_l = laneGroups;
		int t2596_n = t2595_l.length;
		for (int t2597_i = 0; t2597_i < t2596_n; t2597_i++) {
			SwimlaneNode group = t2595_l[t2597_i];
			{
				this.assignLane(group, group.id, <SwimlaneNode>{});
			}
		}
		List<SwimlaneNode> t2598_l = nodes;
		int t2599_n = t2598_l.length;
		for (int t2600_i = 0; t2600_i < t2599_n; t2600_i++) {
			SwimlaneNode n = t2598_l[t2600_i];
			{
				if (n.isGroup || n.isEdgeLabel) {
					continue;
				}
				double w = n.width ?? 10.0;
				double h = n.height ?? 10.0;
				double x = n.x ?? 0.0;
				double y = n.y ?? 0.0;
				this._obstacles.add(SwimlaneRouterObstacle(n.id, (x - (w / 2.0)) - 8.0, (y - (h / 2.0)) - 8.0, (x + (w / 2.0)) + 8.0, (y + (h / 2.0)) + 8.0, this._isLR ? ((h / 2.0) + 8.0) : ((w / 2.0) + 8.0)));
			}
		}
	}

	void assignLane(SwimlaneNode n, String lane, Set<SwimlaneNode> path) {
		this._laneByNodeId[n.id] = lane;
		path.add(n);
		List<SwimlaneNode> children = <SwimlaneNode>[];
		List<SwimlaneNode> t2601_l = this._layout.nodes;
		int t2602_n = t2601_l.length;
		for (int t2603_i = 0; t2603_i < t2602_n; t2603_i++) {
			SwimlaneNode c = t2601_l[t2603_i];
			{
				if (c.parentId == n.id) {
					children.add(c);
				}
			}
		}
		List<SwimlaneNode> t2604_l = children;
		int t2605_n = t2604_l.length;
		for (int t2606_i = 0; t2606_i < t2605_n; t2606_i++) {
			SwimlaneNode child = t2604_l[t2606_i];
			{
				if (!path.contains(child)) {
					this.assignLane(child, lane, path);
				}
			}
		}
		path.remove(n);
	}

	void run() {
		List<int> routingOrder = this.routingOrder();
		this.assignSides();
		this.buildPortOffsets();
		List<int> t2607_l = routingOrder;
		int t2608_n = t2607_l.length;
		for (int t2609_i = 0; t2609_i < t2608_n; t2609_i++) {
			int i = t2607_l[t2609_i];
			{
				this.routeEdge(i);
			}
		}
		for (int iterations = 0; iterations < 10; iterations++) {
			int changed = 0;
			changed += this.fixSourceHandleCrossings();
			changed += this.fixTargetHandleCrossings();
			changed += this.fixPipeCrossings();
			if (changed == 0) {
				break;
			}
		}
		this.rebuildGeometry();
		List<SwimlaneRouterRoutingEdge> t2610_l = this._edges;
		int t2611_n = t2610_l.length;
		for (int t2612_i = 0; t2612_i < t2611_n; t2612_i++) {
			SwimlaneRouterRoutingEdge re = t2610_l[t2612_i];
			{
				if (re.points != null) {
					re.original.points = re.points!;
				}
			}
		}
		ListMembers.removeAll<SwimlaneEdge>(this._layout.edges, (SwimlaneEdge e) => e.isLayoutOnly);
		List<SwimlaneEdge> t2613_l = this._layout.edges;
		int t2614_n = t2613_l.length;
		for (int t2615_i = 0; t2615_i < t2614_n; t2615_i++) {
			SwimlaneEdge edge = t2613_l[t2615_i];
			{
				List<SwimlanePoint>? pts = null;
				if (!(((pts = edge.points) != null) && (pts!.length >= 2))) {
					continue;
				}
				List<SwimlaneNode?> src = List<SwimlaneNode?>.filled(1, null);
				if ((!((edge.start ?? "").isEmpty)) && (dictionaryTryGetValue<String, SwimlaneNode>(this._nodeById, edge.start!, src, null))) {
					pts![0] = SwimlaneRouter.nodeBoundaryClamp(pts![0], src[0]!);
				}
				List<SwimlaneNode?> dst = List<SwimlaneNode?>.filled(1, null);
				if ((!((edge.end ?? "").isEmpty)) && (dictionaryTryGetValue<String, SwimlaneNode>(this._nodeById, edge.end!, dst, null))) {
					pts![pts!.length - 1] = SwimlaneRouter.nodeBoundaryClamp(pts![pts!.length - 1], dst[0]!);
				}
			}
		}
	}

	SwimlaneRouterPipe getOrAddPipe(int orientation, double coord, double spanMin, double spanMax) {
		SwimlaneRouterPipe? pipe = ListMembers.find<SwimlaneRouterPipe>(this._pipes, (SwimlaneRouterPipe p) => (p.orientation == orientation) && ((p.coord - coord).abs() < 1.0));
		if (pipe == null) {
			SwimlaneRouterPipe t2618_new = SwimlaneRouterPipe();
			t2618_new.id = "pipe-${(orientation == 0) ? "horizontal" : "vertical"}-${SwimlaneGeometry.toFixed(coord, 0)}";
			t2618_new.orientation = orientation;
			t2618_new.coord = coord;
			t2618_new.spanMin = spanMin;
			t2618_new.spanMax = spanMax;
			pipe = t2618_new;
			this._pipes.add(pipe!);
		}
		pipe!.spanMin = math.min(pipe!.spanMin, spanMin);
		pipe!.spanMax = math.max(pipe!.spanMax, spanMax);
		return pipe!;
	}

	double crossingPenaltyOf(int edgeIdx, SwimlanePoint from, SwimlanePoint to) {
		if (this._allRoutedSegments.length == 0) {
			return 0.0;
		}
		bool isHorizontal = (from.y - to.y).abs() < 1E-06;
		bool isVertical = (from.x - to.x).abs() < 1E-06;
		if ((!isHorizontal) && (!isVertical)) {
			return 0.0;
		}
		double penalties = 0.0;
		if (isHorizontal) {
			double y = from.y;
			double minX = math.min(from.x, to.x) - 1E-06;
			double maxX = math.max(from.x, to.x) + 1E-06;
			if (maxX <= minX) {
				return 0.0;
			}
			List<SwimlaneRouterRoutedSegment> t2619_l = this._allRoutedSegments;
			int t2620_n = t2619_l.length;
			for (int t2621_i = 0; t2621_i < t2620_n; t2621_i++) {
				SwimlaneRouterRoutedSegment seg = t2619_l[t2621_i];
				{
					if ((seg.edgeIndex == edgeIdx) || (seg.orientation != 1)) {
						continue;
					}
					if ((seg.pipe.coord < minX) || (seg.pipe.coord > maxX)) {
						continue;
					}
					if (((seg.from - 1E-06) <= y) && ((seg.to + 1E-06) >= y)) {
						penalties += 1000.0;
					}
				}
			}
		} else {
			double x = from.x;
			double minY = math.min(from.y, to.y) - 1E-06;
			double maxY = math.max(from.y, to.y) + 1E-06;
			if (maxY <= minY) {
				return 0.0;
			}
			List<SwimlaneRouterRoutedSegment> t2622_l = this._allRoutedSegments;
			int t2623_n = t2622_l.length;
			for (int t2624_i = 0; t2624_i < t2623_n; t2624_i++) {
				SwimlaneRouterRoutedSegment seg = t2622_l[t2624_i];
				{
					if ((seg.edgeIndex == edgeIdx) || (seg.orientation != 0)) {
						continue;
					}
					if ((seg.pipe.coord < minY) || (seg.pipe.coord > maxY)) {
						continue;
					}
					if (((seg.from - 1E-06) <= x) && ((seg.to + 1E-06) >= x)) {
						penalties += 1000.0;
					}
				}
			}
		}
		return penalties;
	}

	List<int> routingOrder() {
		List<(int, int, double, double)> entries = <(int, int, double, double)>[];
		for (int idx = 0; idx < this._edges.length; idx++) {
			SwimlaneRouterRoutingEdge edge = this._edges[idx];
			if (((edge.start ?? "").isEmpty) || ((edge.end ?? "").isEmpty)) {
				entries.add((idx, 0, 0.0, 0.0));
				continue;
			}
			SwimlaneNode? srcNode = this._nodeById[edge.start!];
			SwimlaneNode? dstNode = this._nodeById[edge.end!];
			String? srcLane = this._laneByNodeId[edge.start!];
			String? dstLane = this._laneByNodeId[edge.end!];
			int crossLane = (((srcLane != null) && (dstLane != null)) && (srcLane! != dstLane!)) ? 1 : 0;
			double dx = ((srcNode != null) && (dstNode != null)) ? ((dstNode!.x ?? 0.0) - (srcNode!.x ?? 0.0)).abs() : 0.0;
			double dy = ((srcNode != null) && (dstNode != null)) ? ((dstNode!.y ?? 0.0) - (srcNode!.y ?? 0.0)).abs() : 0.0;
			entries.add((idx, crossLane, dx, dy));
		}
		JsSort.sort<(int, int, double, double)>(entries, ((int, int, double, double) a, (int, int, double, double) b) {
			if (a.$2 != b.$2) {
				return (b.$2 - a.$2).toDouble();
			}
			double aDist = a.$3 + a.$4;
			double bDist = b.$3 + b.$4;
			if ((aDist - bDist).abs() > 1.0) {
				return aDist - bDist;
			}
			return (a.$1 - b.$1).toDouble();
		});
		List<int> order = <int>[];
		List<(int, int, double, double)> t2625_l = entries;
		int t2626_n = t2625_l.length;
		for (int t2627_i = 0; t2627_i < t2626_n; t2627_i++) {
			(int, int, double, double) t2628_e = t2625_l[t2627_i];
			int entry_1 = t2628_e.$1;
			int entry_2 = t2628_e.$2;
			double entry_3 = t2628_e.$3;
			double entry_4 = t2628_e.$4;
			{
				order.add(entry_1);
			}
		}
		return order;
	}

	bool isSegmentBlocked(SwimlanePoint p1, SwimlanePoint p2, String? excludeStart, String? excludeEnd) {
		double segMinX = math.min(p1.x, p2.x);
		double segMaxX = math.max(p1.x, p2.x);
		double segMinY = math.min(p1.y, p2.y);
		double segMaxY = math.max(p1.y, p2.y);
		List<SwimlaneRouterObstacle> t2629_l = this._obstacles;
		int t2630_n = t2629_l.length;
		for (int t2631_i = 0; t2631_i < t2630_n; t2631_i++) {
			SwimlaneRouterObstacle obs = t2629_l[t2631_i];
			{
				if ((!((excludeStart ?? "").isEmpty)) && (obs.nodeId == excludeStart!)) {
					continue;
				}
				if ((!((excludeEnd ?? "").isEmpty)) && (obs.nodeId == excludeEnd!)) {
					continue;
				}
				bool blocks = ((p1.x - p2.x).abs() > 1E-06) ? ((((obs.minY < p1.y) && (obs.maxY > p1.y)) && (obs.maxX > segMinX)) && (obs.minX < segMaxX)) : ((((obs.minX < p1.x) && (obs.maxX > p1.x)) && (obs.maxY > segMinY)) && (obs.minY < segMaxY));
				if (blocks) {
					return true;
				}
			}
		}
		return false;
	}

	int load(String nodeId, int side) {
		return dictionaryGetValueOrDefault<(String, int), int>(this._sideLoad, (nodeId, side), 0);
	}

	void assignSides() {
		List<SwimlaneRouterRoutingEdge> t2632_l = this._edges;
		int t2633_n = t2632_l.length;
		for (int t2634_i = 0; t2634_i < t2633_n; t2634_i++) {
			SwimlaneRouterRoutingEdge edge = t2632_l[t2634_i];
			{
				if ((((edge.start ?? "").isEmpty) || ((edge.end ?? "").isEmpty)) || (edge.start! == edge.end!)) {
					continue;
				}
				this._incidentEdgeTotals[edge.start!] = (dictionaryGetValueOrDefault<String, int>(this._incidentEdgeTotals, edge.start!, 0)) + 1;
				this._incidentEdgeTotals[edge.end!] = (dictionaryGetValueOrDefault<String, int>(this._incidentEdgeTotals, edge.end!, 0)) + 1;
			}
		}
		for (int i = 0; i < this._edges.length; i++) {
			SwimlaneRouterRoutingEdge e = this._edges[i];
			if ((((e.start ?? "").isEmpty) || ((e.end ?? "").isEmpty)) || (e.start! == e.end!)) {
				continue;
			}
			List<SwimlanePoint>? t2635_p;
			if (((t2635_p = e.points) != null) && (t2635_p!.length > 0)) {
				continue;
			}
			List<SwimlaneNode?> src = List<SwimlaneNode?>.filled(1, null);
			List<SwimlaneNode?> dst = List<SwimlaneNode?>.filled(1, null);
			if ((!(dictionaryTryGetValue<String, SwimlaneNode>(this._nodeById, e.start!, src, null))) || (!(dictionaryTryGetValue<String, SwimlaneNode>(this._nodeById, e.end!, dst, null)))) {
				continue;
			}
			double dx = (dst[0]!.x ?? 0.0) - (src[0]!.x ?? 0.0);
			double dy = (dst[0]!.y ?? 0.0) - (src[0]!.y ?? 0.0);
			SwimlaneRouterEdgeSideInfo info = SwimlaneRouterEdgeSideInfo();
			info.edgeIdx = i;
			info.srcId = e.start!;
			info.dstId = e.end!;
			info.srcSide = SwimlaneRouter.chooseOrthogonalSide(src[0]!, SwimlanePoint(dst[0]!.x ?? 0.0, dst[0]!.y ?? 0.0), 1);
			info.dstSide = SwimlaneRouter.chooseOrthogonalSide(dst[0]!, SwimlanePoint(src[0]!.x ?? 0.0, src[0]!.y ?? 0.0), 1);
			info.absDx = dx.abs();
			info.absDy = dy.abs();
			info.dxSign = SwimlaneGeometry.sign(dx);
			info.dySign = SwimlaneGeometry.sign(dy);
			this._sideInfos.add(info);
			this._sideInfoByIdx[i] = info;
		}
		List<List<SwimlaneRouterEdgeSideInfo>> sourceSideGroups = <List<SwimlaneRouterEdgeSideInfo>>[];
		Map<(String, int), List<SwimlaneRouterEdgeSideInfo>> groupByKey = <(String, int), List<SwimlaneRouterEdgeSideInfo>>{};
		List<SwimlaneRouterEdgeSideInfo> t2637_l = this._sideInfos;
		int t2638_n = t2637_l.length;
		for (int t2639_i = 0; t2639_i < t2638_n; t2639_i++) {
			SwimlaneRouterEdgeSideInfo info = t2637_l[t2639_i];
			{
				List<List<SwimlaneRouterEdgeSideInfo>?> group = List<List<SwimlaneRouterEdgeSideInfo>?>.filled(1, null);
				if (!(dictionaryTryGetValue<(String, int), List<SwimlaneRouterEdgeSideInfo>>(groupByKey, (info.srcId, info.srcSide), group, null))) {
					groupByKey[(info.srcId, info.srcSide)] = group[0] = <SwimlaneRouterEdgeSideInfo>[];
					sourceSideGroups.add(group[0]!);
				}
				group[0]!.add(info);
			}
		}
		List<SwimlaneRouterEdgeSideInfo> t2640_l = this._sideInfos;
		int t2641_n = t2640_l.length;
		for (int t2642_i = 0; t2642_i < t2641_n; t2642_i++) {
			SwimlaneRouterEdgeSideInfo info = t2640_l[t2642_i];
			{
				this._sideLoad[(info.srcId, info.srcSide)] = this.load(info.srcId, info.srcSide) + 1;
				this._sideLoad[(info.dstId, info.dstSide)] = this.load(info.dstId, info.dstSide) + 1;
			}
		}
		List<List<SwimlaneRouterEdgeSideInfo>> t2643_l = sourceSideGroups;
		int t2644_n = t2643_l.length;
		for (int t2645_i = 0; t2645_i < t2644_n; t2645_i++) {
			List<SwimlaneRouterEdgeSideInfo> group = t2643_l[t2645_i];
			{
				if (group.length < 2) {
					continue;
				}
				JsSort.sort<SwimlaneRouterEdgeSideInfo>(group, (SwimlaneRouterEdgeSideInfo a, SwimlaneRouterEdgeSideInfo b) {
					double sa = SwimlaneRouterRouter.preferenceStrength(a);
					double sb = SwimlaneRouterRouter.preferenceStrength(b);
					if ((sa - sb).abs() > 1E-09) {
						return sb - sa;
					}
					return (a.edgeIdx - b.edgeIdx).toDouble();
				});
				for (int g = 1; g < group.length; g++) {
					SwimlaneRouterEdgeSideInfo info = group[g];
					int primaryLoad = this.load(info.srcId, info.srcSide);
					Int32List secondarySides = SwimlaneRouterRouter.secondarySides(info);
					int secondary = secondarySides[0];
					for (int k = 1; k < secondarySides.length; k++) {
						if (this.load(info.srcId, secondarySides[k]) < this.load(info.srcId, secondary)) {
							secondary = secondarySides[k];
						}
					}
					int secondaryLoad = this.load(info.srcId, secondary);
					if (secondaryLoad >= primaryLoad) {
						continue;
					}
					this._sideLoad[(info.srcId, info.srcSide)] = primaryLoad - 1;
					this._sideLoad[(info.srcId, secondary)] = secondaryLoad + 1;
					info.srcSide = secondary;
				}
			}
		}
		Map<String, Set<int>> inSidesByNode = <String, Set<int>>{};
		List<SwimlaneRouterEdgeSideInfo> t2646_l = this._sideInfos;
		int t2647_n = t2646_l.length;
		for (int t2648_i = 0; t2648_i < t2647_n; t2648_i++) {
			SwimlaneRouterEdgeSideInfo info = t2646_l[t2648_i];
			{
				List<Set<int>?> set = List<Set<int>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, Set<int>>(inSidesByNode, info.dstId, set, null))) {
					inSidesByNode[info.dstId] = set[0] = <int>{};
				}
				set[0]!.add(info.dstSide);
			}
		}
		List<SwimlaneRouterEdgeSideInfo> t2649_l = this._sideInfos;
		int t2650_n = t2649_l.length;
		for (int t2651_i = 0; t2651_i < t2650_n; t2651_i++) {
			SwimlaneRouterEdgeSideInfo info = t2649_l[t2651_i];
			{
				if (!SwimlaneRouterRouter.isDiamondNode(this._nodeById[info.srcId])) {
					continue;
				}
				List<Set<int>?> inSides = List<Set<int>?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, Set<int>>(inSidesByNode, info.srcId, inSides, null))) || (!inSides[0]!.contains(info.srcSide))) {
					continue;
				}
				int secondary = SwimlaneRouterRouter.secondarySides(info)[0];
				if (inSides[0]!.contains(secondary) || (this.load(info.srcId, secondary) > 0)) {
					continue;
				}
				int primaryLoad = this.load(info.srcId, info.srcSide);
				this._sideLoad[(info.srcId, info.srcSide)] = math.max(0, primaryLoad - 1);
				this._sideLoad[(info.srcId, secondary)] = 1;
				info.srcSide = secondary;
			}
		}
		Map<String, Set<int>> outSidesByNode = <String, Set<int>>{};
		List<SwimlaneRouterEdgeSideInfo> t2652_l = this._sideInfos;
		int t2653_n = t2652_l.length;
		for (int t2654_i = 0; t2654_i < t2653_n; t2654_i++) {
			SwimlaneRouterEdgeSideInfo info = t2652_l[t2654_i];
			{
				List<Set<int>?> set = List<Set<int>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, Set<int>>(outSidesByNode, info.srcId, set, null))) {
					outSidesByNode[info.srcId] = set[0] = <int>{};
				}
				set[0]!.add(info.srcSide);
			}
		}
		List<SwimlaneRouterEdgeSideInfo> t2655_l = this._sideInfos;
		int t2656_n = t2655_l.length;
		for (int t2657_i = 0; t2657_i < t2656_n; t2657_i++) {
			SwimlaneRouterEdgeSideInfo info = t2655_l[t2657_i];
			{
				if (!SwimlaneRouterRouter.hasVertexFaces(this._nodeById[info.dstId])) {
					continue;
				}
				List<Set<int>?> outSides = List<Set<int>?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, Set<int>>(outSidesByNode, info.dstId, outSides, null))) || (!outSides[0]!.contains(info.dstSide))) {
					continue;
				}
				int t2658_p;
				int secondary = (((t2658_p = info.dstSide) == 0) || (t2658_p == 1)) ? ((info.dxSign >= 0.0) ? 2 : 3) : ((info.dySign >= 0.0) ? 0 : 1);
				if (outSides[0]!.contains(secondary) || (this.load(info.dstId, secondary) > 0)) {
					continue;
				}
				int primaryLoad = this.load(info.dstId, info.dstSide);
				this._sideLoad[(info.dstId, info.dstSide)] = math.max(0, primaryLoad - 1);
				this._sideLoad[(info.dstId, secondary)] = 1;
				info.dstSide = secondary;
				int facing = (info.dySign >= 0.0) ? 1 : 0;
				Set<int>? srcInSides = inSidesByNode[info.srcId];
				if ((((((secondary == 0) || (secondary == 1)) && (srcInSides != null)) && srcInSides!.contains(info.srcSide)) && (!srcInSides!.contains(facing))) && (this.load(info.srcId, facing) == 0)) {
					int srcLoad = this.load(info.srcId, info.srcSide);
					this._sideLoad[(info.srcId, info.srcSide)] = math.max(0, srcLoad - 1);
					this._sideLoad[(info.srcId, facing)] = 1;
					info.srcSide = facing;
				}
			}
		}
	}

	static double preferenceStrength(SwimlaneRouterEdgeSideInfo info) {
		int t2659_p;
		return (((t2659_p = info.srcSide) == 0) || (t2659_p == 1)) ? ((info.absDx == 0.0) ? double.infinity : (info.absDy / info.absDx)) : ((info.absDy == 0.0) ? double.infinity : (info.absDx / info.absDy));
	}

	static Int32List secondarySides(SwimlaneRouterEdgeSideInfo info) {
		int t2660_p;
		if (((t2660_p = info.srcSide) == 0) || (t2660_p == 1)) {
			return (info.dxSign == 0.0) ? (Int32List.fromList([3, 2])) : (Int32List.fromList([(info.dxSign > 0.0) ? 3 : 2]));
		}
		return (info.dySign == 0.0) ? (Int32List.fromList([1, 0])) : (Int32List.fromList([(info.dySign > 0.0) ? 1 : 0]));
	}

	static bool isDiamondNode(SwimlaneNode? node) {
		String? t2661_p;
		return ((t2661_p = (node == null) ? null : node!.shape) == "question") || (t2661_p == "diamond");
	}

	static bool hasVertexFaces(SwimlaneNode? node) {
		String? t2662_p;
		return ((t2662_p = (node == null) ? null : node!.shape) == "hexagon") || (t2662_p == "notch-pent");
	}

	void addPortEntry(String nodeId, int side, bool src, SwimlaneRouterPortEntry entry) {
		List<List<SwimlaneRouterPortEntry>?> group = List<List<SwimlaneRouterPortEntry>?>.filled(1, null);
		if (!(dictionaryTryGetValue<(String, int, bool), List<SwimlaneRouterPortEntry>>(this._portGroups, (nodeId, side, src), group, null))) {
			this._portGroups[(nodeId, side, src)] = group[0] = <SwimlaneRouterPortEntry>[];
			this._portGroupList.add((nodeId, side, src, group[0]!));
		}
		group[0]!.add(entry);
	}

	void buildPortOffsets() {
		List<SwimlaneRouterEdgeSideInfo> t2663_l = this._sideInfos;
		int t2664_n = t2663_l.length;
		for (int t2665_i = 0; t2665_i < t2664_n; t2665_i++) {
			SwimlaneRouterEdgeSideInfo info = t2663_l[t2665_i];
			{
				SwimlaneNode src = dictionaryGet<String, SwimlaneNode>(this._nodeById, info.srcId);
				SwimlaneNode dst = dictionaryGet<String, SwimlaneNode>(this._nodeById, info.dstId);
				int t2666_p;
				double dstCoord = (((t2666_p = info.srcSide) == 0) || (t2666_p == 1)) ? (dst.x ?? 0.0) : (dst.y ?? 0.0);
				this.addPortEntry(info.srcId, info.srcSide, true, SwimlaneRouterPortEntry.ofIntDouble(info.edgeIdx, dstCoord));
				int t2667_p;
				double srcCoord = (((t2667_p = info.dstSide) == 0) || (t2667_p == 1)) ? (src.x ?? 0.0) : (src.y ?? 0.0);
				this.addPortEntry(info.dstId, info.dstSide, false, SwimlaneRouterPortEntry.ofIntDouble(info.edgeIdx, srcCoord));
			}
		}
		List<(String, int, bool, List<SwimlaneRouterPortEntry>)> t2668_l = this._portGroupList;
		int t2669_n = t2668_l.length;
		for (int t2670_i = 0; t2670_i < t2669_n; t2670_i++) {
			(String, int, bool, List<SwimlaneRouterPortEntry>) t2671_e = t2668_l[t2670_i];
			String nodeId = t2671_e.$1;
			int side = t2671_e.$2;
			bool role = t2671_e.$3;
			List<SwimlaneRouterPortEntry> group = t2671_e.$4;
			{
				if (group!.length < 2) {
					continue;
				}
				JsSort.sort<SwimlaneRouterPortEntry>(group!, (SwimlaneRouterPortEntry a, SwimlaneRouterPortEntry b) => a.oppositeCoord - b.oppositeCoord);
				List<SwimlaneNode?> node = List<SwimlaneNode?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, SwimlaneNode>(this._nodeById, nodeId!, node, null))) {
					continue;
				}
				bool isVerticalSide = (side == 2) || (side == 3);
				(double, double) t2672_t = SwimlaneRouter.drawnSize(node[0]!, 10.0);
				double w = t2672_t.$1;
				double h = t2672_t.$2;
				double sideLength = isVerticalSide ? h : w;
				String? t2673_p;
				double effectiveLength = (((t2673_p = node[0]!.shape) == "question") || (t2673_p == "diamond")) ? (sideLength * 0.3) : sideLength;
				double spacing = math.min(math.min(20.0, effectiveLength / ((group!.length - 1).toDouble())), math.max(8.0, effectiveLength / ((group!.length + 1).toDouble())));
				double totalSpan = spacing * ((group!.length - 1).toDouble());
				double startOffset = (-totalSpan) / 2.0;
				for (int j = 0; j < group!.length; j++) {
					this._portOffsets[(group![j].edgeIdx, role)] = startOffset + ((j.toDouble()) * spacing);
				}
			}
		}
	}

	bool edgeHasLabelNode(int edgeIdx) {
		return ((edgeIdx >= 0) && (edgeIdx < this._edges.length)) && (!((this._edges[edgeIdx].original.labelNodeId ?? "").isEmpty));
	}

	bool faceHasLabelNode(String? nodeId, int side) {
		if ((nodeId ?? "").isEmpty) {
			return false;
		}
		return this.groupHasLabelNode(this._portGroups[(nodeId!, side, true)]) || this.groupHasLabelNode(this._portGroups[(nodeId!, side, false)]);
	}

	bool groupHasLabelNode(List<SwimlaneRouterPortEntry>? group) {
		return (group != null) && group!.any((SwimlaneRouterPortEntry entry) => this.edgeHasLabelNode(entry.edgeIdx));
	}

	int faceTotal(String? nodeId, int side) {
		List<SwimlaneRouterPortEntry>? outgoing = this._portGroups[(nodeId ?? "", side, true)];
		List<SwimlaneRouterPortEntry>? incoming = this._portGroups[(nodeId ?? "", side, false)];
		return ((outgoing == null) ? 0 : outgoing!.length) + ((incoming == null) ? 0 : incoming!.length);
	}

	static SwimlanePoint applyPortOffset(SwimlanePoint basePort, int side, double offset) {
		return ((side == 0) || (side == 1)) ? (SwimlanePoint(basePort.x + offset, basePort.y)) : (SwimlanePoint(basePort.x, basePort.y + offset));
	}

	(SwimlanePoint, SwimlanePoint, int, int) portsForEdge(int edgeIndex, SwimlaneNode src, SwimlaneNode dst) {
		SwimlaneRouterEdgeSideInfo? sideInfo = this._sideInfoByIdx[edgeIndex];
		SwimlanePoint srcTarget = SwimlanePoint(dst.x ?? 0.0, dst.y ?? 0.0);
		SwimlanePoint dstTarget = SwimlanePoint(src.x ?? 0.0, src.y ?? 0.0);
		int srcSide = (sideInfo == null) ? SwimlaneRouter.chooseOrthogonalSide(src, srcTarget, 1) : sideInfo!.srcSide;
		int dstSide = (sideInfo == null) ? SwimlaneRouter.chooseOrthogonalSide(dst, dstTarget, 1) : sideInfo!.dstSide;
		SwimlanePoint pSrcPort = (sideInfo != null) ? SwimlaneRouter.portForSide(src, sideInfo!.srcSide) : SwimlaneRouter.portForSide(src, SwimlaneRouter.chooseOrthogonalSide(src, srcTarget, 1));
		SwimlanePoint pDstPort = (sideInfo != null) ? SwimlaneRouter.portForSide(dst, sideInfo!.dstSide) : SwimlaneRouter.portForSide(dst, SwimlaneRouter.chooseOrthogonalSide(dst, dstTarget, 0));
		Float64List srcOffset = Float64List(1);
		if (dictionaryTryGetValue<(int, bool), double>(this._portOffsets, (edgeIndex, true), srcOffset, 0.0)) {
			pSrcPort = SwimlaneRouterRouter.applyPortOffset(pSrcPort, srcSide, srcOffset[0]);
		}
		Float64List dstOffset = Float64List(1);
		if (dictionaryTryGetValue<(int, bool), double>(this._portOffsets, (edgeIndex, false), dstOffset, 0.0)) {
			pDstPort = SwimlaneRouterRouter.applyPortOffset(pDstPort, dstSide, dstOffset[0]);
		}
		return (pSrcPort, pDstPort, srcSide, dstSide);
	}

	SwimlaneRouterObstacle? obstacleAt(SwimlanePoint pt, List<String?> excludeNodeIds) {
		List<SwimlaneRouterObstacle> t2674_l = this._obstacles;
		int t2675_n = t2674_l.length;
		for (int t2676_i = 0; t2676_i < t2675_n; t2676_i++) {
			SwimlaneRouterObstacle obs = t2674_l[t2676_i];
			{
				if (ArrayIndexOf.indexOfStringArrayString(excludeNodeIds, obs.nodeId) >= 0) {
					continue;
				}
				if ((((pt.x > obs.minX) && (pt.x < obs.maxX)) && (pt.y > obs.minY)) && (pt.y < obs.maxY)) {
					return obs;
				}
			}
		}
		return null;
	}

	static (double, double, bool) obstacleDetour(SwimlanePoint port, SwimlaneNode node, SwimlaneNode opposite, SwimlaneRouterObstacle obs, bool portIsVertical) {
		if (portIsVertical) {
			bool leavesDown = port.y > (node.y ?? 0.0);
			bool goRight = (opposite.x ?? 0.0) >= port.x;
			return (goRight ? (obs.maxX + 15.0) : (obs.minX - 15.0), leavesDown ? (obs.maxY + 15.0) : (obs.minY - 15.0), leavesDown);
		}
		bool leavesRight = port.x > (node.x ?? 0.0);
		bool goDown = (opposite.y ?? 0.0) >= port.y;
		return (leavesRight ? (obs.maxX + 15.0) : (obs.minX - 15.0), goDown ? (obs.maxY + 15.0) : (obs.minY - 15.0), leavesRight);
	}

	static String key(double x, double y) {
		return "${SwimlaneGeometry.toFixed(x, 1)},${SwimlaneGeometry.toFixed(y, 1)}";
	}

	void routeEdge(int i) {
		SwimlaneRouterRoutingEdge e = this._edges[i];
		bool checkSegmentBlocked(SwimlanePoint p1, SwimlanePoint p2) => this.isSegmentBlocked(p1, p2, e.start!, e.end!);
		this._edgeSegmentIndices[i] = <int>[];
		if (((e.start ?? "").isEmpty) || ((e.end ?? "").isEmpty)) {
			return;
		}
		List<SwimlanePoint>? t2677_p;
		if (((t2677_p = e.points) != null) && (t2677_p!.length > 0)) {
			return;
		}
		if (e.start! == e.end!) {
			return;
		}
		List<SwimlaneNode?> src = List<SwimlaneNode?>.filled(1, null);
		List<SwimlaneNode?> dst = List<SwimlaneNode?>.filled(1, null);
		if ((!(dictionaryTryGetValue<String, SwimlaneNode>(this._nodeById, e.start!, src, null))) || (!(dictionaryTryGetValue<String, SwimlaneNode>(this._nodeById, e.end!, dst, null)))) {
			return;
		}
		(SwimlanePoint, SwimlanePoint, int, int) t2679_t = this.portsForEdge(i, src[0]!, dst[0]!);
		SwimlanePoint? pSrcPort = t2679_t.$1;
		SwimlanePoint? pDstPort = t2679_t.$2;
		int srcPortSide = t2679_t.$3;
		int dstPortSide = t2679_t.$4;
		SwimlanePoint pSrcAnchor = pSrcPort!.copy();
		SwimlanePoint pDstAnchor = pDstPort!.copy();
		bool srcPortIsVertical = (srcPortSide == 0) || (srcPortSide == 1);
		bool dstPortIsVertical = (dstPortSide == 0) || (dstPortSide == 1);
		if (srcPortIsVertical) {
			pSrcAnchor.y = (pSrcPort!.y > (src[0]!.y ?? 0.0)) ? (pSrcPort!.y + 20.0) : (pSrcPort!.y - 20.0);
		} else {
			pSrcAnchor.x = (pSrcPort!.x > (src[0]!.x ?? 0.0)) ? (pSrcPort!.x + 20.0) : (pSrcPort!.x - 20.0);
		}
		if (dstPortIsVertical) {
			pDstAnchor.y = (pDstPort!.y > (dst[0]!.y ?? 0.0)) ? (pDstPort!.y + 20.0) : (pDstPort!.y - 20.0);
		} else {
			pDstAnchor.x = (pDstPort!.x > (dst[0]!.x ?? 0.0)) ? (pDstPort!.x + 20.0) : (pDstPort!.x - 20.0);
		}
		List<SwimlanePoint> srcHandleWaypoints = <SwimlanePoint>[];
		List<String?> endpointIds = <String?>[e.start!, e.end!];
		SwimlaneRouterObstacle? srcObs = null;
		if ((srcObs = this.obstacleAt(pSrcAnchor, endpointIds)) != null) {
			if (srcPortIsVertical) {
				(double, double, bool) t2681_t = SwimlaneRouterRouter.obstacleDetour(pSrcPort!, src[0]!, dst[0]!, srcObs!, true);
				double detour_1 = t2681_t.$1;
				double detour_2 = t2681_t.$2;
				bool detour_3 = t2681_t.$3;
				pSrcAnchor.x = detour_1;
				pSrcAnchor.y = detour_2;
				double gapY = detour_3 ? math.min(srcObs!.minY - 2.0, pSrcPort!.y + 20.0) : math.max(srcObs!.maxY + 2.0, pSrcPort!.y - 20.0);
				srcHandleWaypoints = <SwimlanePoint>[SwimlanePoint(pSrcPort!.x, gapY), SwimlanePoint(detour_1, gapY), SwimlanePoint(detour_1, detour_2)];
			} else {
				(double, double, bool) t2682_t = SwimlaneRouterRouter.obstacleDetour(pSrcPort!, src[0]!, dst[0]!, srcObs!, false);
				double detour_1 = t2682_t.$1;
				double detour_2 = t2682_t.$2;
				bool detour_3 = t2682_t.$3;
				double gapX = detour_3 ? math.min(srcObs!.minX - 2.0, pSrcPort!.x + 20.0) : math.max(srcObs!.maxX + 2.0, pSrcPort!.x - 20.0);
				pSrcAnchor.x = detour_1;
				pSrcAnchor.y = detour_2;
				srcHandleWaypoints = <SwimlanePoint>[SwimlanePoint(gapX, pSrcPort!.y), SwimlanePoint(gapX, detour_2), SwimlanePoint(detour_1, detour_2)];
			}
		}
		List<SwimlanePoint> dstHandleWaypoints = <SwimlanePoint>[];
		SwimlaneRouterObstacle? dstObs = null;
		if ((dstObs = this.obstacleAt(pDstAnchor, endpointIds)) != null) {
			if (dstPortIsVertical) {
				(double, double, bool) t2684_t = SwimlaneRouterRouter.obstacleDetour(pDstPort!, dst[0]!, src[0]!, dstObs!, true);
				double detour_1 = t2684_t.$1;
				double detour_2 = t2684_t.$2;
				bool detour_3 = t2684_t.$3;
				pDstAnchor.x = detour_1;
				pDstAnchor.y = detour_2;
				dstHandleWaypoints = <SwimlanePoint>[SwimlanePoint(detour_1, detour_2), SwimlanePoint(pDstPort!.x, detour_2)];
			} else {
				(double, double, bool) t2685_t = SwimlaneRouterRouter.obstacleDetour(pDstPort!, dst[0]!, src[0]!, dstObs!, false);
				double detour_1 = t2685_t.$1;
				double detour_2 = t2685_t.$2;
				bool detour_3 = t2685_t.$3;
				pDstAnchor.x = detour_1;
				pDstAnchor.y = detour_2;
				dstHandleWaypoints = <SwimlanePoint>[SwimlanePoint(detour_1, detour_2), SwimlanePoint(detour_1, pDstPort!.y)];
			}
		}
		if (((srcHandleWaypoints.length == 0) && (dstHandleWaypoints.length == 0)) && this.tryFastPath(i, e, pSrcPort!, pDstPort!, pSrcAnchor, pDstAnchor, srcPortSide, dstPortSide)) {
			return;
		}
		SwimlaneRouterPipe srcPipe = this.getOrAddPipe(1, pSrcAnchor.x, pSrcAnchor.y, pSrcAnchor.y);
		pSrcAnchor.x = srcPipe.coord;
		SwimlaneRouterPipe dstPipe = this.getOrAddPipe(1, pDstAnchor.x, pDstAnchor.y, pDstAnchor.y);
		pDstAnchor.x = dstPipe.coord;
		double bbMinX = math.min(pSrcAnchor.x, pDstAnchor.x) - 50.0;
		double bbMaxX = math.max(pSrcAnchor.x, pDstAnchor.x) + 50.0;
		double bbMinY = math.min(pSrcAnchor.y, pDstAnchor.y) - 50.0;
		double bbMaxY = math.max(pSrcAnchor.y, pDstAnchor.y) + 50.0;
		List<SwimlaneRouterObstacle> t2686_l = this._obstacles;
		int t2687_n = t2686_l.length;
		for (int t2688_i = 0; t2688_i < t2687_n; t2688_i++) {
			SwimlaneRouterObstacle obs = t2686_l[t2688_i];
			{
				double pathMinX = math.min(pSrcAnchor.x, pDstAnchor.x);
				double pathMaxX = math.max(pSrcAnchor.x, pDstAnchor.x);
				double pathMinY = math.min(pSrcAnchor.y, pDstAnchor.y);
				double pathMaxY = math.max(pSrcAnchor.y, pDstAnchor.y);
				if ((((obs.minX < pathMaxX) && (obs.maxX > pathMinX)) && (obs.minY < pathMaxY)) && (obs.maxY > pathMinY)) {
					bbMinX = math.min(bbMinX, obs.minX - 25.0);
					bbMaxX = math.max(bbMaxX, obs.maxX + 25.0);
					bbMinY = math.min(bbMinY, obs.minY - 25.0);
					bbMaxY = math.max(bbMaxY, obs.maxY + 25.0);
				}
			}
		}
		List<SwimlaneRouterObstacle> t2689_l = this._obstacles;
		int t2690_n = t2689_l.length;
		for (int t2691_i = 0; t2691_i < t2690_n; t2691_i++) {
			SwimlaneRouterObstacle obs = t2689_l[t2691_i];
			{
				if ((((obs.maxX < bbMinX) || (obs.minX > bbMaxX)) || (obs.maxY < bbMinY)) || (obs.minY > bbMaxY)) {
					continue;
				}
				this.getOrAddPipe(0, obs.minY - 15.0, bbMinX, bbMaxX);
				this.getOrAddPipe(0, obs.maxY + 15.0, bbMinX, bbMaxX);
				this.getOrAddPipe(1, obs.minX - 15.0, bbMinY, bbMaxY);
				this.getOrAddPipe(1, obs.maxX + 15.0, bbMinY, bbMaxY);
			}
		}
		this.getOrAddPipe(0, pSrcAnchor.y, bbMinX, bbMaxX);
		this.getOrAddPipe(0, pDstAnchor.y, bbMinX, bbMaxX);
		List<SwimlaneRouterPipe> hPipes = <SwimlaneRouterPipe>[];
		List<SwimlaneRouterPipe> vPipes = <SwimlaneRouterPipe>[];
		List<SwimlaneRouterPipe> t2692_l = this._pipes;
		int t2693_n = t2692_l.length;
		for (int t2694_i = 0; t2694_i < t2693_n; t2694_i++) {
			SwimlaneRouterPipe p = t2692_l[t2694_i];
			{
				if (((p.orientation == 0) && (p.coord >= bbMinY)) && (p.coord <= bbMaxY)) {
					hPipes.add(p);
				} else if (((p.orientation == 1) && (p.coord >= bbMinX)) && (p.coord <= bbMaxX)) {
					vPipes.add(p);
				}
			}
		}
		List<SwimlanePoint> foundPath = <SwimlanePoint>[];
		SwimlanePoint cornerHV = SwimlanePoint(pDstAnchor.x, pSrcAnchor.y);
		bool pathHVBlocked = checkSegmentBlocked(pSrcAnchor, cornerHV) | checkSegmentBlocked(cornerHV, pDstAnchor);
		SwimlanePoint cornerVH = SwimlanePoint(pSrcAnchor.x, pDstAnchor.y);
		bool pathVHBlocked = checkSegmentBlocked(pSrcAnchor, cornerVH) | checkSegmentBlocked(cornerVH, pDstAnchor);
		if (!pathHVBlocked) {
			foundPath = (((pSrcAnchor.y - pDstAnchor.y).abs() < 1E-06) || ((pSrcAnchor.x - pDstAnchor.x).abs() < 1E-06)) ? (<SwimlanePoint>[pSrcAnchor, pDstAnchor]) : (<SwimlanePoint>[pSrcAnchor, cornerHV, pDstAnchor]);
		} else if (!pathVHBlocked) {
			foundPath = ((pSrcAnchor.x - pDstAnchor.x).abs() < 1E-06) ? (<SwimlanePoint>[pSrcAnchor, pDstAnchor]) : (<SwimlanePoint>[pSrcAnchor, cornerVH, pDstAnchor]);
		}
		if (foundPath.length == 0) {
			foundPath = this.aStar(i, e, pSrcAnchor, pDstAnchor, hPipes, vPipes);
		}
		if (foundPath.length == 0) {
			foundPath = <SwimlanePoint>[pSrcAnchor, SwimlanePoint(pSrcAnchor.x, pDstAnchor.y), pDstAnchor];
		}
		if (foundPath.length > 4) {
			foundPath = this.simplifyDetour(foundPath, (SwimlanePoint t2695_v, SwimlanePoint t2696_v) => checkSegmentBlocked(t2695_v, t2696_v)) ?? foundPath;
		}
		listReverse(dstHandleWaypoints);
		List<SwimlanePoint> fullPoints = <SwimlanePoint>[pSrcPort!];
		listAddRange(fullPoints, srcHandleWaypoints);
		listAddRange(fullPoints, foundPath);
		listAddRange(fullPoints, dstHandleWaypoints);
		fullPoints.add(pDstPort!);
		if (fullPoints.length >= 3) {
			SwimlanePoint c = fullPoints[fullPoints.length - 1];
			SwimlanePoint b = fullPoints[fullPoints.length - 2];
			SwimlanePoint a = fullPoints[fullPoints.length - 3];
			bool isHoriz = ((a.y - b.y).abs() < 1E-06) && ((b.y - c.y).abs() < 1E-06);
			bool isVert = ((a.x - b.x).abs() < 1E-06) && ((b.x - c.x).abs() < 1E-06);
			if (isHoriz) {
				double signAB = SwimlaneGeometry.sign(b.x - a.x);
				double signAC = SwimlaneGeometry.sign(c.x - a.x);
				if (((signAB != 0.0) && (signAB == signAC)) && ((b.x - a.x).abs() > (c.x - a.x).abs())) {
					fullPoints.removeAt(fullPoints.length - 2);
				}
			} else if (isVert) {
				double signAB = SwimlaneGeometry.sign(b.y - a.y);
				double signAC = SwimlaneGeometry.sign(c.y - a.y);
				if (((signAB != 0.0) && (signAB == signAC)) && ((b.y - a.y).abs() > (c.y - a.y).abs())) {
					fullPoints.removeAt(fullPoints.length - 2);
				}
			}
		}
		List<SwimlanePoint> simplified = <SwimlanePoint>[fullPoints[0]];
		for (int k = 1; k < (fullPoints.length - 1); k++) {
			if (k == 1) {
				simplified.add(fullPoints[k]);
				continue;
			}
			SwimlanePoint prev = simplified[simplified.length - 1];
			SwimlanePoint curr = fullPoints[k];
			SwimlanePoint next = fullPoints[k + 1];
			if (((prev.y - curr.y).abs() < 1E-06) && ((curr.y - next.y).abs() < 1E-06)) {
				if ((curr.x > prev.x) != (next.x > curr.x)) {
					simplified.add(curr);
				}
				continue;
			}
			if (((prev.x - curr.x).abs() < 1E-06) && ((curr.x - next.x).abs() < 1E-06)) {
				if ((curr.y > prev.y) != (next.y > curr.y)) {
					simplified.add(curr);
				}
				continue;
			}
			simplified.add(curr);
		}
		simplified.add(fullPoints[fullPoints.length - 1]);
		for (int k = 0; k < (simplified.length - 1); k++) {
			SwimlanePoint p1 = simplified[k];
			SwimlanePoint p2 = simplified[k + 1];
			int orientation = ((p1.x - p2.x).abs() < 1E-06) ? 1 : 0;
			double coord = (orientation == 1) ? p1.x : p1.y;
			double from = (orientation == 1) ? math.min(p1.y, p2.y) : math.min(p1.x, p2.x);
			double to = (orientation == 1) ? math.max(p1.y, p2.y) : math.max(p1.x, p2.x);
			SwimlaneRouterPipe pipe = this.getOrAddPipe(orientation, coord, from, to);
			SwimlaneRouterRoutedSegment t2697_new = SwimlaneRouterRoutedSegment();
			t2697_new.edgeIndex = i;
			t2697_new.segmentIndex = k;
			t2697_new.orientation = orientation;
			t2697_new.pipe = pipe;
			t2697_new.trackIndex = 0;
			t2697_new.from = from;
			t2697_new.to = to;
			this._allRoutedSegments.add(t2697_new);
			this._edgeSegmentIndices[i]!.add(this._allRoutedSegments.length - 1);
			if (pipe.tracks.length == 0) {
				SwimlaneRouterTrack t2698_new = SwimlaneRouterTrack();
				t2698_new.index = 0;
				t2698_new.coord = pipe.coord;
				pipe.tracks.add(t2698_new);
			}
			pipe.tracks[0].segments.add(SwimlaneRouterSegmentRef.ofIntIntDoubleDouble(i, k, from, to));
		}
	}

	bool tryFastPath(int i, SwimlaneRouterRoutingEdge e, SwimlanePoint pSrcPort, SwimlanePoint pDstPort, SwimlanePoint pSrcAnchor, SwimlanePoint pDstAnchor, int srcPortSide, int dstPortSide) {
		bool anchorsSameX = (pSrcAnchor.x - pDstAnchor.x).abs() < 15.0;
		bool anchorsSameY = (pSrcAnchor.y - pDstAnchor.y).abs() < 15.0;
		bool hasPortOffset = this._portOffsets.containsKey((i, true)) || this._portOffsets.containsKey((i, false));
		int srcFaceTotal = this.faceTotal(e.start, srcPortSide);
		int dstFaceTotal = this.faceTotal(e.end, dstPortSide);
		bool faceContested = (srcFaceTotal > 1) || (dstFaceTotal > 1);
		int srcIncidentTotal = dictionaryGetValueOrDefault<String, int>(this._incidentEdgeTotals, e.start ?? "", 0);
		int dstIncidentTotal = dictionaryGetValueOrDefault<String, int>(this._incidentEdgeTotals, e.end ?? "", 0);
		bool contestedFaceHasLabel = ((srcFaceTotal > 1) && this.faceHasLabelNode(e.start, srcPortSide)) || ((dstFaceTotal > 1) && this.faceHasLabelNode(e.end, dstPortSide));
		bool srcAllows = (srcFaceTotal <= 1) || (srcIncidentTotal <= 2);
		bool dstAllows = (dstFaceTotal <= 1) || (dstIncidentTotal <= 2);
		bool canPreserveSimpleContestedStraight = ((faceContested && (!contestedFaceHasLabel)) && srcAllows) && dstAllows;
		if (!(((anchorsSameX || anchorsSameY) && (!hasPortOffset)) && ((!faceContested) || canPreserveSimpleContestedStraight))) {
			return false;
		}
		if (this.isSegmentBlocked(pSrcPort, pDstPort, e.start, e.end)) {
			return false;
		}
		e.points = <SwimlanePoint>[pSrcPort.copy(), pSrcAnchor.copy(), pDstAnchor.copy(), pDstPort.copy()];
		this._straightIntraLaneEdges.add(i);
		int orientation = anchorsSameY ? 0 : 1;
		double coord = anchorsSameY ? pSrcPort.y : pSrcPort.x;
		double from = anchorsSameY ? math.min(pSrcPort.x, pDstPort.x) : math.min(pSrcPort.y, pDstPort.y);
		double to = anchorsSameY ? math.max(pSrcPort.x, pDstPort.x) : math.max(pSrcPort.y, pDstPort.y);
		SwimlaneRouterPipe pipe = SwimlaneRouterPipe();
		pipe.id = "fast-path-${anchorsSameY ? "horizontal" : "vertical"}-${SwimlaneGeometry.toFixed(coord, 0)}-${i}";
		pipe.orientation = orientation;
		pipe.coord = coord;
		pipe.spanMin = from;
		pipe.spanMax = to;
		SwimlaneRouterRoutedSegment t2699_new = SwimlaneRouterRoutedSegment();
		t2699_new.edgeIndex = i;
		t2699_new.segmentIndex = 0;
		t2699_new.orientation = orientation;
		t2699_new.pipe = pipe;
		t2699_new.trackIndex = 0;
		t2699_new.from = from;
		t2699_new.to = to;
		this._allRoutedSegments.add(t2699_new);
		return true;
	}

	List<SwimlanePoint> aStar(int i, SwimlaneRouterRoutingEdge e, SwimlanePoint pSrcAnchor, SwimlanePoint pDstAnchor, List<SwimlaneRouterPipe> hPipes, List<SwimlaneRouterPipe> vPipes) {
		String startKey = SwimlaneRouterRouter.key(pSrcAnchor.x, pSrcAnchor.y);
		String endKey = SwimlaneRouterRouter.key(pDstAnchor.x, pDstAnchor.y);
		Map<String, double> gScore = <String, double>{};
		gScore[startKey] = 0.0;
		Map<String, SwimlanePoint> cameFrom = <String, SwimlanePoint>{};
		Map<String, int> arrivalDir = <String, int>{};
		arrivalDir[startKey] = 110;
		Set<String> openSet = <String>{startKey};
		SwimlaneRouterOpenEntry t2700_new = SwimlaneRouterOpenEntry();
		t2700_new.key = startKey;
		t2700_new.f = JsMath.hypot(pDstAnchor.x - pSrcAnchor.x, pDstAnchor.y - pSrcAnchor.y);
		t2700_new.pt = pSrcAnchor;
		List<SwimlaneRouterOpenEntry> openList = <SwimlaneRouterOpenEntry>[t2700_new];
		List<SwimlanePoint> foundPath = <SwimlanePoint>[];
		while (openList.length > 0) {
			JsSort.sort<SwimlaneRouterOpenEntry>(openList, (SwimlaneRouterOpenEntry a, SwimlaneRouterOpenEntry b) => a.f - b.f);
			SwimlaneRouterOpenEntry current = openList[0];
			openList.removeAt(0);
			openSet.remove(current.key);
			if (current.key == endKey) {
				String currKey = endKey;
				foundPath = <SwimlanePoint>[pDstAnchor];
				List<SwimlanePoint?> prev = List<SwimlanePoint?>.filled(1, null);
				while (dictionaryTryGetValue<String, SwimlanePoint>(cameFrom, currKey, prev, null)) {
					foundPath.insert(0, prev[0]!);
					currKey = SwimlaneRouterRouter.key(prev[0]!.x, prev[0]!.y);
				}
				break;
			}
			double cx = current.pt.x;
			double cy = current.pt.y;
			JsSort.sort<SwimlaneRouterPipe>(vPipes, (SwimlaneRouterPipe a, SwimlaneRouterPipe b) => a.coord - b.coord);
			int vIdx = vPipes.indexWhere((SwimlaneRouterPipe p) => (p.coord - cx).abs() < 1.0);
			JsSort.sort<SwimlaneRouterPipe>(hPipes, (SwimlaneRouterPipe a, SwimlaneRouterPipe b) => a.coord - b.coord);
			int hIdx = hPipes.indexWhere((SwimlaneRouterPipe p) => (p.coord - cy).abs() < 1.0);
			List<SwimlanePoint> neighbors = <SwimlanePoint>[];
			if (vIdx > 0) {
				neighbors.add(SwimlanePoint(vPipes[vIdx - 1].coord, cy));
			}
			if ((vIdx >= 0) && (vIdx < (vPipes.length - 1))) {
				neighbors.add(SwimlanePoint(vPipes[vIdx + 1].coord, cy));
			}
			if (hIdx > 0) {
				neighbors.add(SwimlanePoint(cx, hPipes[hIdx - 1].coord));
			}
			if ((hIdx >= 0) && (hIdx < (hPipes.length - 1))) {
				neighbors.add(SwimlanePoint(cx, hPipes[hIdx + 1].coord));
			}
			List<SwimlanePoint> t2701_l = neighbors;
			int t2702_n = t2701_l.length;
			for (int t2703_i = 0; t2703_i < t2702_n; t2703_i++) {
				SwimlanePoint neighbor = t2701_l[t2703_i];
				{
					double minX = math.min(cx, neighbor.x);
					double maxX = math.max(cx, neighbor.x);
					double minY = math.min(cy, neighbor.y);
					double maxY = math.max(cy, neighbor.y);
					bool blocked = this._obstacles.any((SwimlaneRouterObstacle obs) {
						if ((obs.nodeId == e.start) || (obs.nodeId == e.end)) {
							return false;
						}
						return (minX != maxX) ? ((((obs.minY < cy) && (obs.maxY > cy)) && (obs.maxX > minX)) && (obs.minX < maxX)) : ((((obs.minX < cx) && (obs.maxX > cx)) && (obs.maxY > minY)) && (obs.minY < maxY));
					});
					if (blocked) {
						continue;
					}
					String nKey = SwimlaneRouterRouter.key(neighbor.x, neighbor.y);
					double dist = (neighbor.x - cx).abs() + (neighbor.y - cy).abs();
					double penalty = this.crossingPenaltyOf(i, current.pt, neighbor);
					double dirPenalty = 0.0;
					double destDx = pDstAnchor.x - pSrcAnchor.x;
					double destDy = pDstAnchor.y - pSrcAnchor.y;
					double moveDx = neighbor.x - cx;
					double moveDy = neighbor.y - cy;
					if (((destDy > 10.0) && (moveDy < (-5.0))) || ((destDy < (-10.0)) && (moveDy > 5.0))) {
						dirPenalty = moveDy.abs() * 100.0;
					}
					if (((destDx > 10.0) && (moveDx < (-5.0))) || ((destDx < (-10.0)) && (moveDx > 5.0))) {
						dirPenalty += moveDx.abs() * 50.0;
					}
					double bendPenalty = 0.0;
					Uint16List dir = Uint16List(1);
					int currentDir = (dictionaryTryGetValue<String, int>(arrivalDir, current.key, dir, 0)) ? dir[0] : 110;
					int moveDir = (moveDx.abs() > 1E-06) ? 104 : 118;
					if ((currentDir != 110) && (currentDir != moveDir)) {
						bendPenalty = 50.0;
					}
					double stepCost = ((dist + penalty) + dirPenalty) + bendPenalty;
					Float64List g = Float64List(1);
					double tentativeG = ((dictionaryTryGetValue<String, double>(gScore, current.key, g, 0.0)) ? g[0] : double.infinity) + stepCost;
					double h = (pDstAnchor.x - neighbor.x).abs() + (pDstAnchor.y - neighbor.y).abs();
					Float64List known = Float64List(1);
					if (tentativeG < ((dictionaryTryGetValue<String, double>(gScore, nKey, known, 0.0)) ? known[0] : double.infinity)) {
						cameFrom[nKey] = current.pt;
						gScore[nKey] = tentativeG;
						arrivalDir[nKey] = moveDir;
						if (!openSet.contains(nKey)) {
							SwimlaneRouterOpenEntry t2704_new = SwimlaneRouterOpenEntry();
							t2704_new.key = nKey;
							t2704_new.f = tentativeG + h;
							t2704_new.pt = neighbor;
							openList.add(t2704_new);
							openSet.add(nKey);
						} else {
							int idx = openList.indexWhere((SwimlaneRouterOpenEntry x) => x.key == nKey);
							if (idx != (-1)) {
								openList[idx].f = tentativeG + h;
							}
						}
					}
				}
			}
		}
		return foundPath;
	}

	List<SwimlanePoint>? simplifyDetour(List<SwimlanePoint> foundPath, bool Function(SwimlanePoint, SwimlanePoint) checkSegmentBlocked) {
		SwimlanePoint start = foundPath[0];
		SwimlanePoint end = foundPath[foundPath.length - 1];
		double findBestReturnY(double detourX) {
			bool goingDown = end.y > start.y;
			List<SwimlaneRouterObstacle> relevantObs = <SwimlaneRouterObstacle>[];
			List<SwimlaneRouterObstacle> t2705_l = this._obstacles;
			int t2706_n = t2705_l.length;
			for (int t2707_i = 0; t2707_i < t2706_n; t2707_i++) {
				SwimlaneRouterObstacle obs = t2705_l[t2707_i];
				{
					if ((((math.min(start.x, end.x) < obs.maxX) && (math.max(start.x, end.x) > obs.minX)) && (math.min(start.y, end.y) < obs.maxY)) && (math.max(start.y, end.y) > obs.minY)) {
						relevantObs.add(obs);
					}
				}
			}
			List<SwimlaneRouterObstacle> filteredObs = relevantObs;
			if (this._isLR && (relevantObs.length > 0)) {
				List<SwimlaneRouterObstacle> obsAtDetourX = <SwimlaneRouterObstacle>[];
				List<SwimlaneRouterObstacle> t2708_l = relevantObs;
				int t2709_n = t2708_l.length;
				for (int t2710_i = 0; t2710_i < t2709_n; t2710_i++) {
					SwimlaneRouterObstacle obs = t2708_l[t2710_i];
					{
						if ((obs.minX < detourX) && (obs.maxX > detourX)) {
							obsAtDetourX.add(obs);
						}
					}
				}
				if (obsAtDetourX.length > 0) {
					filteredObs = obsAtDetourX;
				}
			}
			if (filteredObs.length == 0) {
				return end.y;
			}
			if (goingDown) {
				double lowestObsBottom = double.negativeInfinity;
				List<SwimlaneRouterObstacle> t2711_l = filteredObs;
				int t2712_n = t2711_l.length;
				for (int t2713_i = 0; t2713_i < t2712_n; t2713_i++) {
					SwimlaneRouterObstacle obs = t2711_l[t2713_i];
					{
						lowestObsBottom = math.max(lowestObsBottom, obs.maxY);
					}
				}
				double bestY = lowestObsBottom + 15.0;
				if (bestY < (end.y - 1E-06)) {
					return bestY;
				}
			} else {
				double highestObsTop = double.infinity;
				List<SwimlaneRouterObstacle> t2714_l = filteredObs;
				int t2715_n = t2714_l.length;
				for (int t2716_i = 0; t2716_i < t2715_n; t2716_i++) {
					SwimlaneRouterObstacle obs = t2714_l[t2716_i];
					{
						highestObsTop = math.min(highestObsTop, obs.minY);
					}
				}
				double bestY = highestObsTop - 15.0;
				if (bestY > (end.y + 1E-06)) {
					return bestY;
				}
			}
			return end.y;
		}
		List<SwimlanePoint>? trySimplifyWithDetourX(double detourX) {
			double bestY = findBestReturnY(detourX);
			SwimlanePoint corner1 = SwimlanePoint(detourX, start.y);
			SwimlanePoint corner2 = SwimlanePoint(detourX, bestY);
			SwimlanePoint corner3 = SwimlanePoint(end.x, bestY);
			bool seg1Blocked = checkSegmentBlocked(start, corner1);
			bool seg2Blocked = checkSegmentBlocked(corner1, corner2);
			bool seg3Blocked = checkSegmentBlocked(corner2, corner3);
			bool seg4Blocked = (bestY != end.y) && checkSegmentBlocked(corner3, end);
			if ((((!seg1Blocked) && (!seg2Blocked)) && (!seg3Blocked)) && (!seg4Blocked)) {
				return ((bestY - end.y).abs() < 1E-06) ? (<SwimlanePoint>[start, corner1, corner2, end]) : (<SwimlanePoint>[start, corner1, corner2, corner3, end]);
			}
			return null;
		}
		double minX = math.min(start.x, end.x);
		double maxX = math.max(start.x, end.x);
		double minY = math.min(start.y, end.y);
		double maxY = math.max(start.y, end.y);
		List<SwimlanePoint> t2717_l = foundPath;
		int t2718_n = t2717_l.length;
		for (int t2719_i = 0; t2719_i < t2718_n; t2719_i++) {
			SwimlanePoint pt = t2717_l[t2719_i];
			{
				minX = math.min(minX, pt.x);
				maxX = math.max(maxX, pt.x);
				minY = math.min(minY, pt.y);
				maxY = math.max(maxY, pt.y);
			}
		}
		bool wentRight = maxX > math.max(start.x, end.x);
		bool wentLeft = minX < math.min(start.x, end.x);
		if (this._isLR) {
			double margin = 15.0;
			if (wentRight) {
				double pathX = math.max(start.x, end.x);
				double pathMinY = math.min(start.y, end.y);
				double pathMaxY = math.max(start.y, end.y);
				List<SwimlaneRouterObstacle> detourObstacles = <SwimlaneRouterObstacle>[];
				List<SwimlaneRouterObstacle> t2720_l = this._obstacles;
				int t2721_n = t2720_l.length;
				for (int t2722_i = 0; t2722_i < t2721_n; t2722_i++) {
					SwimlaneRouterObstacle obs = t2720_l[t2722_i];
					{
						if ((((obs.minX < pathX) && (obs.maxX > pathX)) && (obs.minY < pathMaxY)) && (obs.maxY > pathMinY)) {
							detourObstacles.add(obs);
						}
					}
				}
				if (detourObstacles.length > 0) {
					double visualMaxX = math.max(start.x, end.x);
					List<SwimlaneRouterObstacle> t2723_l = detourObstacles;
					int t2724_n = t2723_l.length;
					for (int t2725_i = 0; t2725_i < t2724_n; t2725_i++) {
						SwimlaneRouterObstacle obs = t2723_l[t2725_i];
						{
							double obsCenterX = (obs.minX + obs.maxX) / 2.0;
							if (obs.visualXHalfExtent.isNaN) {
								continue;
							}
							visualMaxX = math.max(visualMaxX, (obsCenterX + obs.visualXHalfExtent) + margin);
						}
					}
					if (!visualMaxX.isNaN) {
						maxX = visualMaxX;
					}
				}
			}
			if (wentLeft) {
				List<SwimlaneRouterObstacle> detourObstacles = <SwimlaneRouterObstacle>[];
				List<SwimlaneRouterObstacle> t2726_l = this._obstacles;
				int t2727_n = t2726_l.length;
				for (int t2728_i = 0; t2728_i < t2727_n; t2728_i++) {
					SwimlaneRouterObstacle obs = t2726_l[t2728_i];
					{
						if (((obs.minX < (math.min(start.x, end.x) + margin)) && (obs.minY < math.max(start.y, end.y))) && (obs.maxY > math.min(start.y, end.y))) {
							detourObstacles.add(obs);
						}
					}
				}
				if (detourObstacles.length > 0) {
					double visualMinX = math.min(start.x, end.x);
					List<SwimlaneRouterObstacle> t2729_l = detourObstacles;
					int t2730_n = t2729_l.length;
					for (int t2731_i = 0; t2731_i < t2730_n; t2731_i++) {
						SwimlaneRouterObstacle obs = t2729_l[t2731_i];
						{
							double obsCenterX = (obs.minX + obs.maxX) / 2.0;
							visualMinX = math.min(visualMinX, (obsCenterX - obs.visualXHalfExtent) - margin);
						}
					}
					minX = visualMinX;
				}
			}
		}
		return (wentRight && (!wentLeft)) ? trySimplifyWithDetourX(maxX) : ((wentLeft && (!wentRight)) ? trySimplifyWithDetourX(minX) : null);
	}

	static bool segmentsOverlap(double from1, double to1, double from2, double to2) {
		return (from1 < to2) && (from2 < to1);
	}

	static bool trySwapSegmentsAcrossTracks(SwimlaneRouterRoutedSegment s1, SwimlaneRouterRoutedSegment s2, SwimlaneRouterTrack t1, SwimlaneRouterTrack t2) {
		bool canS1GoT2 = !t2.segments.any((SwimlaneRouterSegmentRef r) => ((r.edgeIndex != s2.edgeIndex) || (r.segmentIndex != s2.segmentIndex)) && SwimlaneRouterRouter.segmentsOverlap(r.from, r.to, s1.from, s1.to));
		bool canS2GoT1 = !t1.segments.any((SwimlaneRouterSegmentRef r) => ((r.edgeIndex != s1.edgeIndex) || (r.segmentIndex != s1.segmentIndex)) && SwimlaneRouterRouter.segmentsOverlap(r.from, r.to, s2.from, s2.to));
		if (canS1GoT2 && canS2GoT1) {
			s1.trackIndex = t2.index;
			s2.trackIndex = t1.index;
			t1.segments = SwimlaneRouterRouter.without(t1.segments, s1.edgeIndex, s1.segmentIndex);
			t1.segments.add(SwimlaneRouterSegmentRef.ofIntIntDoubleDouble(s2.edgeIndex, s2.segmentIndex, s2.from, s2.to));
			t2.segments = SwimlaneRouterRouter.without(t2.segments, s2.edgeIndex, s2.segmentIndex);
			t2.segments.add(SwimlaneRouterSegmentRef.ofIntIntDoubleDouble(s1.edgeIndex, s1.segmentIndex, s1.from, s1.to));
			return true;
		}
		return false;
	}

	static List<SwimlaneRouterSegmentRef> without(List<SwimlaneRouterSegmentRef> segments, int edgeIndex, int segmentIndex) {
		List<SwimlaneRouterSegmentRef> kept = <SwimlaneRouterSegmentRef>[];
		List<SwimlaneRouterSegmentRef> t2732_l = segments;
		int t2733_n = t2732_l.length;
		for (int t2734_i = 0; t2734_i < t2733_n; t2734_i++) {
			SwimlaneRouterSegmentRef r = t2732_l[t2734_i];
			{
				if ((r.edgeIndex != edgeIndex) || (r.segmentIndex != segmentIndex)) {
					kept.add(r);
				}
			}
		}
		return kept;
	}

	static int createNewTrack(SwimlaneRouterPipe pipe) {
		int idx = pipe.tracks.length;
		SwimlaneRouterTrack t2735_new = SwimlaneRouterTrack();
		t2735_new.index = idx;
		t2735_new.coord = pipe.coord;
		pipe.tracks.add(t2735_new);
		return idx;
	}

	static void moveSegmentToTrack(SwimlaneRouterRoutedSegment seg, int trackIdx) {
		SwimlaneRouterTrack oldTrack = seg.pipe.tracks[seg.trackIndex];
		oldTrack.segments = SwimlaneRouterRouter.without(oldTrack.segments, seg.edgeIndex, seg.segmentIndex);
		seg.trackIndex = trackIdx;
		seg.pipe.tracks[trackIdx].segments.add(SwimlaneRouterSegmentRef.ofIntIntDoubleDouble(seg.edgeIndex, seg.segmentIndex, seg.from, seg.to));
	}

	void moveSegmentChainToTrack(SwimlaneRouterRoutedSegment seg, int trackIdx) {
		List<int> t2736_l = this._edgeSegmentIndices[seg.edgeIndex]!;
		int t2737_n = t2736_l.length;
		for (int t2738_i = 0; t2738_i < t2737_n; t2738_i++) {
			int idx = t2736_l[t2738_i];
			{
				SwimlaneRouterRoutedSegment s = this._allRoutedSegments[idx];
				if (identical(s.pipe, seg.pipe)) {
					SwimlaneRouterRouter.moveSegmentToTrack(s, trackIdx);
				}
			}
		}
	}

	List<SwimlaneRouterRoutedSegment> getAdjacentSegmentsAlongEdge(SwimlaneRouterRoutedSegment seg) {
		List<int> indices = this._edgeSegmentIndices[seg.edgeIndex]!;
		int idxInList = indices.indexOf(this._allRoutedSegments.indexOf(seg));
		List<SwimlaneRouterRoutedSegment> adj = <SwimlaneRouterRoutedSegment>[];
		if (idxInList > 0) {
			adj.add(this._allRoutedSegments[indices[idxInList - 1]]);
		}
		if (idxInList < (indices.length - 1)) {
			adj.add(this._allRoutedSegments[indices[idxInList + 1]]);
		}
		return adj;
	}

	static bool haveAnyCrossing(SwimlaneRouterRoutedSegment segA, SwimlaneRouterRoutedSegment segB) {
		if (segA.orientation == segB.orientation) {
			return false;
		}
		SwimlaneRouterRoutedSegment h = (segA.orientation == 0) ? segA : segB;
		SwimlaneRouterRoutedSegment v = (segA.orientation == 0) ? segB : segA;
		return (((v.pipe.coord > h.from) && (v.pipe.coord < h.to)) && (h.pipe.coord > v.from)) && (h.pipe.coord < v.to);
	}

	static int findAvailableTrack(SwimlaneRouterPipe pipe, SwimlaneRouterRoutedSegment seg) {
		List<SwimlaneRouterTrack> t2739_l = pipe.tracks;
		int t2740_n = t2739_l.length;
		for (int t2741_i = 0; t2741_i < t2740_n; t2741_i++) {
			SwimlaneRouterTrack track = t2739_l[t2741_i];
			{
				bool overlap = track.segments.any((SwimlaneRouterSegmentRef r) => ((r.edgeIndex != seg.edgeIndex) || (r.segmentIndex != seg.segmentIndex)) && SwimlaneRouterRouter.segmentsOverlap(r.from, r.to, seg.from, seg.to));
				if (!overlap) {
					return track.index;
				}
			}
		}
		return -1;
	}

	bool segmentsConflict(SwimlaneRouterRoutedSegment s1, SwimlaneRouterRoutedSegment s2) {
		if (s1.trackIndex == s2.trackIndex) {
			return SwimlaneRouterRouter.segmentsOverlap(s1.from, s1.to, s2.from, s2.to);
		}
		List<SwimlaneRouterRoutedSegment> adj1 = this.getAdjacentSegmentsAlongEdge(s1);
		List<SwimlaneRouterRoutedSegment> adj2 = this.getAdjacentSegmentsAlongEdge(s2);
		return adj1.any((SwimlaneRouterRoutedSegment a1) => adj2.any((SwimlaneRouterRoutedSegment a2) => SwimlaneRouterRouter.haveAnyCrossing(a1, a2)));
	}

	static void resolveTrackConflict(SwimlaneRouterRoutedSegment s1, SwimlaneRouterRoutedSegment s2, void Function(SwimlaneRouterRoutedSegment, int) move) {
		if (SwimlaneRouterRouter.trySwapSegmentsAcrossTracks(s1, s2, s1.pipe.tracks[s1.trackIndex], s2.pipe.tracks[s2.trackIndex])) {
			return;
		}
		int avail = SwimlaneRouterRouter.findAvailableTrack(s1.pipe, s2);
		move(s2, (avail != (-1)) ? avail : SwimlaneRouterRouter.createNewTrack(s1.pipe));
	}

	int resolveHandleConflicts(List<SwimlaneRouterRoutedSegment> handles) {
		int crossings = 0;
		for (int i = 0; i < handles.length; i++) {
			for (int j = i + 1; j < handles.length; j++) {
				SwimlaneRouterRoutedSegment h1 = handles[i];
				SwimlaneRouterRoutedSegment h2 = handles[j];
				if (!(identical(h1.pipe, h2.pipe))) {
					continue;
				}
				if (this.segmentsConflict(h1, h2)) {
					crossings++;
					SwimlaneRouterRouter.resolveTrackConflict(h1, h2, this.moveSegmentChainToTrack);
				}
			}
		}
		return crossings;
	}

	SwimlaneRouterDestInfo getDestInfo(int edgeIdx) {
		List<SwimlaneRouterDestInfo?> cached = List<SwimlaneRouterDestInfo?>.filled(1, null);
		if (dictionaryTryGetValue<int, SwimlaneRouterDestInfo>(this._destInfoCache, edgeIdx, cached, SwimlaneRouterDestInfo())) {
			return cached[0]!;
		}
		List<int> indices = this._edgeSegmentIndices[edgeIdx]!;
		if (indices.length == 0) {
			SwimlaneRouterDestInfo empty = SwimlaneRouterDestInfo.ofDoubleDoubleDoubleDouble(0.0, 0.0, 0.0, 0.0);
			this._destInfoCache[edgeIdx] = empty;
			return empty;
		}
		double baseCoord = this._allRoutedSegments[indices[0]].pipe.coord;
		double dest = baseCoord;
		for (int idx = 1; idx < indices.length; idx++) {
			SwimlaneRouterRoutedSegment seg = this._allRoutedSegments[indices[idx]];
			if (seg.orientation == 0) {
				dest = ((seg.from - baseCoord).abs() > (seg.to - baseCoord).abs()) ? seg.from : seg.to;
				break;
			}
		}
		SwimlaneRouterDestInfo info = SwimlaneRouterDestInfo.ofDoubleDoubleDoubleDouble(dest, (dest - baseCoord).abs(), baseCoord, dest - baseCoord);
		this._destInfoCache[edgeIdx] = info;
		return info;
	}

	double getEdgeDistance(int edgeIdx) {
		SwimlaneRouterRoutingEdge edge = this._edges[edgeIdx];
		List<SwimlaneNode?> srcNode = List<SwimlaneNode?>.filled(1, null);
		List<SwimlaneNode?> dstNode = List<SwimlaneNode?>.filled(1, null);
		if (((((edge.start ?? "").isEmpty) || ((edge.end ?? "").isEmpty)) || (!(dictionaryTryGetValue<String, SwimlaneNode>(this._nodeById, edge.start!, srcNode, null)))) || (!(dictionaryTryGetValue<String, SwimlaneNode>(this._nodeById, edge.end!, dstNode, null)))) {
			return 0.0;
		}
		return ((dstNode[0]!.x ?? 0.0) - (srcNode[0]!.x ?? 0.0)).abs() + ((dstNode[0]!.y ?? 0.0) - (srcNode[0]!.y ?? 0.0)).abs();
	}

	int fixSourceHandleCrossings() {
		int crossings = 0;
		List<List<int>> groups = <List<int>>[];
		Map<String, List<int>> bySource = <String, List<int>>{};
		for (int i = 0; i < this._edges.length; i++) {
			SwimlaneRouterRoutingEdge e = this._edges[i];
			if ((this._edgeSegmentIndices[i]!.length == 0) || ((e.start ?? "").isEmpty)) {
				continue;
			}
			List<List<int>?> group = List<List<int>?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, List<int>>(bySource, e.start!, group, null))) {
				bySource[e.start!] = group[0] = <int>[];
				groups.add(group[0]!);
			}
			group[0]!.add(i);
		}
		List<List<int>> t2742_l = groups;
		int t2743_n = t2742_l.length;
		for (int t2744_i = 0; t2744_i < t2743_n; t2744_i++) {
			List<int> grp = t2742_l[t2744_i];
			{
				JsSort.sort<int>(grp, (int a, int b) {
					SwimlaneRouterDestInfo infoA = this.getDestInfo(a);
					SwimlaneRouterDestInfo infoB = this.getDestInfo(b);
					if ((infoA.deviation - infoB.deviation).abs() > 1.0) {
						return infoA.deviation - infoB.deviation;
					}
					if ((infoA.dest - infoB.dest).abs() > 1.0) {
						return infoA.dest - infoB.dest;
					}
					double distA = this.getEdgeDistance(a);
					double distB = this.getEdgeDistance(b);
					if ((distA - distB).abs() > 1.0) {
						return distB - distA;
					}
					int lenA = this._edgeSegmentIndices[a]!.length;
					int lenB = this._edgeSegmentIndices[b]!.length;
					if (lenA != lenB) {
						return (lenA - lenB).toDouble();
					}
					if (lenA == 1) {
						SwimlaneRouterRoutedSegment segA = this._allRoutedSegments[this._edgeSegmentIndices[a]![0]];
						SwimlaneRouterRoutedSegment segB = this._allRoutedSegments[this._edgeSegmentIndices[b]![0]];
						double spanA = (segA.to - segA.from).abs();
						double spanB = (segB.to - segB.from).abs();
						if ((spanA - spanB).abs() > 1.0) {
							return spanA - spanB;
						}
					}
					return 0.0;
				});
				List<SwimlaneRouterRoutedSegment> handles = <SwimlaneRouterRoutedSegment>[];
				List<int> t2745_l = grp;
				int t2746_n = t2745_l.length;
				for (int t2747_i = 0; t2747_i < t2746_n; t2747_i++) {
					int ei = t2745_l[t2747_i];
					{
						handles.add(this._allRoutedSegments[this._edgeSegmentIndices[ei]![0]]);
					}
				}
				crossings += this.resolveHandleConflicts(handles);
			}
		}
		return crossings;
	}

	int fixTargetHandleCrossings() {
		double getDist(int edgeIdx) {
			List<int> indices = this._edgeSegmentIndices[edgeIdx]!;
			if (indices.length < 2) {
				return 0.0;
			}
			SwimlaneRouterRoutedSegment prev = this._allRoutedSegments[indices[indices.length - 2]];
			return (prev.to - prev.from).abs();
		}
		int crossings = 0;
		List<List<int>> groups = <List<int>>[];
		Map<String, List<int>> byTarget = <String, List<int>>{};
		for (int i = 0; i < this._edges.length; i++) {
			SwimlaneRouterRoutingEdge e = this._edges[i];
			if ((this._edgeSegmentIndices[i]!.length == 0) || ((e.end ?? "").isEmpty)) {
				continue;
			}
			List<List<int>?> group = List<List<int>?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, List<int>>(byTarget, e.end!, group, null))) {
				byTarget[e.end!] = group[0] = <int>[];
				groups.add(group[0]!);
			}
			group[0]!.add(i);
		}
		List<List<int>> t2748_l = groups;
		int t2749_n = t2748_l.length;
		for (int t2750_i = 0; t2750_i < t2749_n; t2750_i++) {
			List<int> grp = t2748_l[t2750_i];
			{
				JsSort.sort<int>(grp, (int a, int b) {
					double scoreA = getDist(a);
					double scoreB = getDist(b);
					if ((scoreA - scoreB).abs() > 0.1) {
						return scoreA - scoreB;
					}
					return (a - b).toDouble();
				});
				List<SwimlaneRouterRoutedSegment> handles = <SwimlaneRouterRoutedSegment>[];
				List<int> t2751_l = grp;
				int t2752_n = t2751_l.length;
				for (int t2753_i = 0; t2753_i < t2752_n; t2753_i++) {
					int ei = t2751_l[t2753_i];
					{
						handles.add(this._allRoutedSegments[this._edgeSegmentIndices[ei]![this._edgeSegmentIndices[ei]!.length - 1]]);
					}
				}
				crossings += this.resolveHandleConflicts(handles);
			}
		}
		return crossings;
	}

	int fixPipeCrossings() {
		int crossings = 0;
		List<SwimlaneRouterPipe> t2754_l = this._pipes;
		int t2755_n = t2754_l.length;
		for (int t2756_i = 0; t2756_i < t2755_n; t2756_i++) {
			SwimlaneRouterPipe pipe = t2754_l[t2756_i];
			{
				List<SwimlaneRouterRoutedSegment> pipeSegments = <SwimlaneRouterRoutedSegment>[];
				List<SwimlaneRouterTrack> t2757_l = pipe.tracks;
				int t2758_n = t2757_l.length;
				for (int t2759_i = 0; t2759_i < t2758_n; t2759_i++) {
					SwimlaneRouterTrack t = t2757_l[t2759_i];
					{
						List<SwimlaneRouterSegmentRef> t2760_l = t.segments;
						int t2761_n = t2760_l.length;
						for (int t2762_i = 0; t2762_i < t2761_n; t2762_i++) {
							SwimlaneRouterSegmentRef r = t2760_l[t2762_i];
							{
								List<int> indices = this._edgeSegmentIndices[r.edgeIndex]!;
								int found = indices.indexWhere((int ix) => this._allRoutedSegments[ix].segmentIndex == r.segmentIndex);
								if (found >= 0) {
									pipeSegments.add(this._allRoutedSegments[indices[found]]);
								}
							}
						}
					}
				}
				JsSort.sort<SwimlaneRouterRoutedSegment>(pipeSegments, (SwimlaneRouterRoutedSegment a, SwimlaneRouterRoutedSegment b) => ((a.edgeIndex != b.edgeIndex) ? (a.edgeIndex - b.edgeIndex) : (a.segmentIndex - b.segmentIndex)).toDouble());
				for (int i = 0; i < pipeSegments.length; i++) {
					for (int j = i + 1; j < pipeSegments.length; j++) {
						SwimlaneRouterRoutedSegment s1 = pipeSegments[i];
						SwimlaneRouterRoutedSegment s2 = pipeSegments[j];
						if (this.segmentsConflict(s1, s2)) {
							crossings++;
							SwimlaneRouterRouter.resolveTrackConflict(s1, s2, SwimlaneRouterRouter.moveSegmentToTrack);
						}
					}
				}
			}
		}
		return crossings;
	}

	void rebuildGeometry() {
		Map<(int, int), double> segmentCoords = <(int, int), double>{};
		List<SwimlaneRouterPipe> t2763_l = this._pipes;
		int t2764_n = t2763_l.length;
		for (int t2765_i = 0; t2765_i < t2764_n; t2765_i++) {
			SwimlaneRouterPipe pipe = t2763_l[t2765_i];
			{
				List<SwimlaneRouterRouterSegmentInfo> segments = <SwimlaneRouterRouterSegmentInfo>[];
				List<SwimlaneRouterTrack> t2766_l = pipe.tracks;
				int t2767_n = t2766_l.length;
				for (int t2768_i = 0; t2768_i < t2767_n; t2768_i++) {
					SwimlaneRouterTrack t = t2766_l[t2768_i];
					{
						List<SwimlaneRouterSegmentRef> t2769_l = t.segments;
						int t2770_n = t2769_l.length;
						for (int t2771_i = 0; t2771_i < t2770_n; t2771_i++) {
							SwimlaneRouterSegmentRef s = t2769_l[t2771_i];
							{
								segments.add(SwimlaneRouterRouterSegmentInfo.ofIntIntIntDoubleDouble(s.edgeIndex, s.segmentIndex, t.index, s.from, s.to));
							}
						}
					}
				}
				JsSort.sort<SwimlaneRouterRouterSegmentInfo>(segments, (SwimlaneRouterRouterSegmentInfo a, SwimlaneRouterRouterSegmentInfo b) => a.from - b.from);
				List<List<SwimlaneRouterRouterSegmentInfo>> clusters = <List<SwimlaneRouterRouterSegmentInfo>>[];
				if (segments.length > 0) {
					List<SwimlaneRouterRouterSegmentInfo> currentCluster = <SwimlaneRouterRouterSegmentInfo>[segments[0]];
					double clusterEnd = segments[0].to;
					for (int k = 1; k < segments.length; k++) {
						SwimlaneRouterRouterSegmentInfo s = segments[k];
						if (s.from < clusterEnd) {
							currentCluster.add(s);
							clusterEnd = math.max(clusterEnd, s.to);
						} else {
							clusters.add(currentCluster);
							currentCluster = <SwimlaneRouterRouterSegmentInfo>[s];
							clusterEnd = s.to;
						}
					}
					clusters.add(currentCluster);
				}
				List<List<SwimlaneRouterRouterSegmentInfo>> t2772_l = clusters;
				int t2773_n = t2772_l.length;
				for (int t2774_i = 0; t2774_i < t2773_n; t2774_i++) {
					List<SwimlaneRouterRouterSegmentInfo> cluster = t2772_l[t2774_i];
					{
						void assignCoord(int trackIndex, double coord) {
							List<SwimlaneRouterRouterSegmentInfo> t2775_l = cluster;
							int t2776_n = t2775_l.length;
							for (int t2777_i = 0; t2777_i < t2776_n; t2777_i++) {
								SwimlaneRouterRouterSegmentInfo s = t2775_l[t2777_i];
								{
									if (s.trackIndex != trackIndex) {
										continue;
									}
									segmentCoords[(s.edgeIndex, s.segmentIndex)] = this._straightIntraLaneEdges.contains(s.edgeIndex) ? pipe.coord : coord;
								}
							}
						}
						List<int> usedTracks = <int>[];
						List<SwimlaneRouterRouterSegmentInfo> t2778_l = cluster;
						int t2779_n = t2778_l.length;
						for (int t2780_i = 0; t2780_i < t2779_n; t2780_i++) {
							SwimlaneRouterRouterSegmentInfo s = t2778_l[t2780_i];
							{
								if (!usedTracks.contains(s.trackIndex)) {
									usedTracks.add(s.trackIndex);
								}
							}
						}
						Map<int, double> trackScores = <int, double>{};
						double scoreFn(int t) => dictionaryGetValueOrDefault<int, double>(trackScores, t, 0.0);
						List<SwimlaneRouterRouterSegmentInfo> t2781_l = cluster;
						int t2782_n = t2781_l.length;
						for (int t2783_i = 0; t2783_i < t2782_n; t2783_i++) {
							SwimlaneRouterRouterSegmentInfo s = t2781_l[t2783_i];
							{
								trackScores[s.trackIndex] = (dictionaryGetValueOrDefault<int, double>(trackScores, s.trackIndex, 0.0)) + this.getDestInfo(s.edgeIndex).delta;
							}
						}
						List<int> leftTracks = <int>[];
						List<int> rightTracks = <int>[];
						List<int> neutralTracks = <int>[];
						List<int> t2784_l = usedTracks;
						int t2785_n = t2784_l.length;
						for (int t2786_i = 0; t2786_i < t2785_n; t2786_i++) {
							int t = t2784_l[t2786_i];
							{
								double score = scoreFn(t);
								if (score < (-1.0)) {
									leftTracks.add(t);
								} else if (score > 1.0) {
									rightTracks.add(t);
								} else if (score.abs() <= 1.0) {
									neutralTracks.add(t);
								}
							}
						}
						JsSort.sort<int>(leftTracks, (int a, int b) => scoreFn(b) - scoreFn(a));
						JsSort.sort<int>(rightTracks, (int a, int b) => scoreFn(a) - scoreFn(b));
						int leftCount = 0;
						List<int> t2787_l = leftTracks;
						int t2788_n = t2787_l.length;
						for (int t2789_i = 0; t2789_i < t2788_n; t2789_i++) {
							int trackIndex = t2787_l[t2789_i];
							{
								leftCount++;
								assignCoord(trackIndex, pipe.coord - ((leftCount.toDouble()) * 10.0));
							}
						}
						if ((neutralTracks.length == 0) && (usedTracks.length > 0)) {
							List<int> byCentre = List.of(usedTracks);
							JsSort.sort<int>(byCentre, (int a, int b) => scoreFn(a).abs() - scoreFn(b).abs());
							int bestTrack = byCentre[0];
							leftTracks.remove(bestTrack);
							rightTracks.remove(bestTrack);
							neutralTracks.add(bestTrack);
						}
						int neutralAssigned = 0;
						List<int> t2790_l = neutralTracks;
						int t2791_n = t2790_l.length;
						for (int t2792_i = 0; t2792_i < t2791_n; t2792_i++) {
							int trackIndex = t2790_l[t2792_i];
							{
								if (neutralAssigned == 0) {
									assignCoord(trackIndex, pipe.coord);
								} else {
									int dir = ((neutralAssigned.remainder(2)) == 1) ? 1 : (-1);
									double magnitude = ((neutralAssigned.toDouble()) / 2.0).ceilToDouble();
									assignCoord(trackIndex, pipe.coord + ((((dir.toDouble()) * magnitude) * 10.0) * 0.5));
								}
								neutralAssigned++;
							}
						}
						int rightCount = 0;
						List<int> t2793_l = rightTracks;
						int t2794_n = t2793_l.length;
						for (int t2795_i = 0; t2795_i < t2794_n; t2795_i++) {
							int trackIndex = t2793_l[t2795_i];
							{
								rightCount++;
								assignCoord(trackIndex, pipe.coord + ((rightCount.toDouble()) * 10.0));
							}
						}
					}
				}
			}
		}
		for (int i = 0; i < this._edges.length; i++) {
			SwimlaneRouterRoutingEdge e = this._edges[i];
			List<int> indices = this._edgeSegmentIndices[i] ?? (<int>[]);
			if (indices.length == 0) {
				continue;
			}
			SwimlaneNode src = dictionaryGet<String, SwimlaneNode>(this._nodeById, e.start!);
			SwimlaneNode dst = dictionaryGet<String, SwimlaneNode>(this._nodeById, e.end!);
			(SwimlanePoint, SwimlanePoint, int, int) t2796_t = this.portsForEdge(i, src, dst);
			SwimlanePoint? pSrcPort = t2796_t.$1;
			SwimlanePoint? pDstPort = t2796_t.$2;
			List<SwimlaneRouterRoutedLine> lines = <SwimlaneRouterRoutedLine>[];
			List<int> t2797_l = indices;
			int t2798_n = t2797_l.length;
			for (int t2799_i = 0; t2799_i < t2798_n; t2799_i++) {
				int idx = t2797_l[t2799_i];
				{
					SwimlaneRouterRoutedSegment s = this._allRoutedSegments[idx];
					Float64List c = Float64List(1);
					double coord = (dictionaryTryGetValue<(int, int), double>(segmentCoords, (s.edgeIndex, s.segmentIndex), c, 0.0)) ? c[0] : s.pipe.coord;
					lines.add(SwimlaneRouterRoutedLine.ofSwimlaneRouterOrientationDoubleDoubleDouble(s.orientation, coord, s.from, s.to));
				}
			}
			List<SwimlanePoint> newPoints = <SwimlanePoint>[pSrcPort!];
			for (int k = 0; k < lines.length; k++) {
				SwimlaneRouterRoutedLine line = lines[k];
				SwimlanePoint prevPt = newPoints[newPoints.length - 1];
				double prevAlong = (line.orient == 1) ? prevPt.y : prevPt.x;
				double prevTrackCoord = (line.orient == 1) ? prevPt.x : prevPt.y;
				bool hasNextLine = k < (lines.length - 1);
				if ((prevTrackCoord - line.coord).abs() > 1E-06) {
					newPoints.add(SwimlaneRouter.pointOnLine(line, prevAlong));
				}
				if (hasNextLine && (lines[k + 1].orient == line.orient)) {
					SwimlaneRouterRoutedLine nextLine = lines[k + 1];
					if ((line.coord - nextLine.coord).abs() > 1E-06) {
						double junction = (line.orient == 1) ? ((prevAlong + nextLine.from) / 2.0) : SwimlaneRouter.sharedLineEndpointCoord(line, nextLine);
						newPoints.add(SwimlaneRouter.pointOnLine(line, junction));
						newPoints.add(SwimlaneRouter.pointOnLine(nextLine, junction));
					} else if ((k == 0) || (k == (lines.length - 2))) {
						newPoints.add(SwimlaneRouter.pointOnLine(line, SwimlaneRouter.sharedLineEndpointCoord(line, nextLine)));
					}
				} else if (hasNextLine) {
					newPoints.add(SwimlaneRouter.pointOnLine(line, lines[k + 1].coord));
				} else {
					double endAlong = ((line.from - prevAlong).abs() < (line.to - prevAlong).abs()) ? line.to : line.from;
					newPoints.add(SwimlaneRouter.pointOnLine(line, endAlong));
				}
			}
			SwimlanePoint last = newPoints[newPoints.length - 1];
			if (((last.x - pDstPort!.x).abs() > 1E-06) || ((last.y - pDstPort!.y).abs() > 1E-06)) {
				newPoints.add(pDstPort!);
			}
			SwimlanePoint first = newPoints[0];
			if (((first.x - pSrcPort!.x).abs() > 1E-06) || ((first.y - pSrcPort!.y).abs() > 1E-06)) {
				newPoints.insert(0, pSrcPort!);
			}
			List<SwimlanePoint> filtered = <SwimlanePoint>[newPoints[0]];
			for (int k = 1; k < newPoints.length; k++) {
				SwimlanePoint p = newPoints[k];
				SwimlanePoint prev = filtered[filtered.length - 1];
				if (((p.x - prev.x).abs() > 1E-06) || ((p.y - prev.y).abs() > 1E-06)) {
					filtered.add(p);
				}
			}
			e.points = filtered;
		}
	}
}
