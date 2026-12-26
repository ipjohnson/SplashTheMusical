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
		List<SwimlaneEdge> t2586_l = layout.edges;
		int t2587_n = t2586_l.length;
		for (int t2588_i = 0; t2588_i < t2587_n; t2588_i++) {
			SwimlaneEdge oe = t2586_l[t2588_i];
			{
				if (oe.isLayoutOnly) {
					continue;
				}
				SwimlaneRouterRoutingEdge t2589_new = SwimlaneRouterRoutingEdge();
				t2589_new.original = oe;
				t2589_new.points = oe.points;
				this._edges.add(t2589_new);
			}
		}
		this._edgeSegmentIndices = List<List<int>?>.filled(this._edges.length, null);
		this._isLR = direction == "LR";
		List<SwimlaneNode> nodes = layout.nodes;
		List<SwimlaneNode> t2590_l = nodes;
		int t2591_n = t2590_l.length;
		for (int t2592_i = 0; t2592_i < t2591_n; t2592_i++) {
			SwimlaneNode n = t2590_l[t2592_i];
			{
				this._nodeById[n.id] = n;
			}
		}
		SwimlaneLanes laneModel = SwimlaneLanes(nodes);
		List<SwimlaneNode> laneGroups = <SwimlaneNode>[];
		List<SwimlaneNode> t2593_l = nodes;
		int t2594_n = t2593_l.length;
		for (int t2595_i = 0; t2595_i < t2594_n; t2595_i++) {
			SwimlaneNode n = t2593_l[t2595_i];
			{
				if (laneModel.isLane(n.id)) {
					laneGroups.add(n);
				}
			}
		}
		List<SwimlaneNode> t2596_l = laneGroups;
		int t2597_n = t2596_l.length;
		for (int t2598_i = 0; t2598_i < t2597_n; t2598_i++) {
			SwimlaneNode group = t2596_l[t2598_i];
			{
				this.assignLane(group, group.id, <SwimlaneNode>{});
			}
		}
		List<SwimlaneNode> t2599_l = nodes;
		int t2600_n = t2599_l.length;
		for (int t2601_i = 0; t2601_i < t2600_n; t2601_i++) {
			SwimlaneNode n = t2599_l[t2601_i];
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
		List<SwimlaneNode> t2602_l = this._layout.nodes;
		int t2603_n = t2602_l.length;
		for (int t2604_i = 0; t2604_i < t2603_n; t2604_i++) {
			SwimlaneNode c = t2602_l[t2604_i];
			{
				if (c.parentId == n.id) {
					children.add(c);
				}
			}
		}
		List<SwimlaneNode> t2605_l = children;
		int t2606_n = t2605_l.length;
		for (int t2607_i = 0; t2607_i < t2606_n; t2607_i++) {
			SwimlaneNode child = t2605_l[t2607_i];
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
		List<int> t2608_l = routingOrder;
		int t2609_n = t2608_l.length;
		for (int t2610_i = 0; t2610_i < t2609_n; t2610_i++) {
			int i = t2608_l[t2610_i];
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
		List<SwimlaneRouterRoutingEdge> t2611_l = this._edges;
		int t2612_n = t2611_l.length;
		for (int t2613_i = 0; t2613_i < t2612_n; t2613_i++) {
			SwimlaneRouterRoutingEdge re = t2611_l[t2613_i];
			{
				if (re.points != null) {
					re.original.points = re.points!;
				}
			}
		}
		ListMembers.removeAll<SwimlaneEdge>(this._layout.edges, (SwimlaneEdge e) => e.isLayoutOnly);
		List<SwimlaneEdge> t2614_l = this._layout.edges;
		int t2615_n = t2614_l.length;
		for (int t2616_i = 0; t2616_i < t2615_n; t2616_i++) {
			SwimlaneEdge edge = t2614_l[t2616_i];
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
			SwimlaneRouterPipe t2619_new = SwimlaneRouterPipe();
			t2619_new.id = "pipe-${(orientation == 0) ? "horizontal" : "vertical"}-${SwimlaneGeometry.toFixed(coord, 0)}";
			t2619_new.orientation = orientation;
			t2619_new.coord = coord;
			t2619_new.spanMin = spanMin;
			t2619_new.spanMax = spanMax;
			pipe = t2619_new;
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
			List<SwimlaneRouterRoutedSegment> t2620_l = this._allRoutedSegments;
			int t2621_n = t2620_l.length;
			for (int t2622_i = 0; t2622_i < t2621_n; t2622_i++) {
				SwimlaneRouterRoutedSegment seg = t2620_l[t2622_i];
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
			List<SwimlaneRouterRoutedSegment> t2623_l = this._allRoutedSegments;
			int t2624_n = t2623_l.length;
			for (int t2625_i = 0; t2625_i < t2624_n; t2625_i++) {
				SwimlaneRouterRoutedSegment seg = t2623_l[t2625_i];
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
		List<(int, int, double, double)> t2626_l = entries;
		int t2627_n = t2626_l.length;
		for (int t2628_i = 0; t2628_i < t2627_n; t2628_i++) {
			(int, int, double, double) t2629_e = t2626_l[t2628_i];
			int entry_1 = t2629_e.$1;
			int entry_2 = t2629_e.$2;
			double entry_3 = t2629_e.$3;
			double entry_4 = t2629_e.$4;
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
		List<SwimlaneRouterObstacle> t2630_l = this._obstacles;
		int t2631_n = t2630_l.length;
		for (int t2632_i = 0; t2632_i < t2631_n; t2632_i++) {
			SwimlaneRouterObstacle obs = t2630_l[t2632_i];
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
		List<SwimlaneRouterRoutingEdge> t2633_l = this._edges;
		int t2634_n = t2633_l.length;
		for (int t2635_i = 0; t2635_i < t2634_n; t2635_i++) {
			SwimlaneRouterRoutingEdge edge = t2633_l[t2635_i];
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
			List<SwimlanePoint>? t2636_p;
			if (((t2636_p = e.points) != null) && (t2636_p!.length > 0)) {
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
		List<SwimlaneRouterEdgeSideInfo> t2638_l = this._sideInfos;
		int t2639_n = t2638_l.length;
		for (int t2640_i = 0; t2640_i < t2639_n; t2640_i++) {
			SwimlaneRouterEdgeSideInfo info = t2638_l[t2640_i];
			{
				List<List<SwimlaneRouterEdgeSideInfo>?> group = List<List<SwimlaneRouterEdgeSideInfo>?>.filled(1, null);
				if (!(dictionaryTryGetValue<(String, int), List<SwimlaneRouterEdgeSideInfo>>(groupByKey, (info.srcId, info.srcSide), group, null))) {
					groupByKey[(info.srcId, info.srcSide)] = group[0] = <SwimlaneRouterEdgeSideInfo>[];
					sourceSideGroups.add(group[0]!);
				}
				group[0]!.add(info);
			}
		}
		List<SwimlaneRouterEdgeSideInfo> t2641_l = this._sideInfos;
		int t2642_n = t2641_l.length;
		for (int t2643_i = 0; t2643_i < t2642_n; t2643_i++) {
			SwimlaneRouterEdgeSideInfo info = t2641_l[t2643_i];
			{
				this._sideLoad[(info.srcId, info.srcSide)] = this.load(info.srcId, info.srcSide) + 1;
				this._sideLoad[(info.dstId, info.dstSide)] = this.load(info.dstId, info.dstSide) + 1;
			}
		}
		List<List<SwimlaneRouterEdgeSideInfo>> t2644_l = sourceSideGroups;
		int t2645_n = t2644_l.length;
		for (int t2646_i = 0; t2646_i < t2645_n; t2646_i++) {
			List<SwimlaneRouterEdgeSideInfo> group = t2644_l[t2646_i];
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
		List<SwimlaneRouterEdgeSideInfo> t2647_l = this._sideInfos;
		int t2648_n = t2647_l.length;
		for (int t2649_i = 0; t2649_i < t2648_n; t2649_i++) {
			SwimlaneRouterEdgeSideInfo info = t2647_l[t2649_i];
			{
				List<Set<int>?> set = List<Set<int>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, Set<int>>(inSidesByNode, info.dstId, set, null))) {
					inSidesByNode[info.dstId] = set[0] = <int>{};
				}
				set[0]!.add(info.dstSide);
			}
		}
		List<SwimlaneRouterEdgeSideInfo> t2650_l = this._sideInfos;
		int t2651_n = t2650_l.length;
		for (int t2652_i = 0; t2652_i < t2651_n; t2652_i++) {
			SwimlaneRouterEdgeSideInfo info = t2650_l[t2652_i];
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
		List<SwimlaneRouterEdgeSideInfo> t2653_l = this._sideInfos;
		int t2654_n = t2653_l.length;
		for (int t2655_i = 0; t2655_i < t2654_n; t2655_i++) {
			SwimlaneRouterEdgeSideInfo info = t2653_l[t2655_i];
			{
				List<Set<int>?> set = List<Set<int>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, Set<int>>(outSidesByNode, info.srcId, set, null))) {
					outSidesByNode[info.srcId] = set[0] = <int>{};
				}
				set[0]!.add(info.srcSide);
			}
		}
		List<SwimlaneRouterEdgeSideInfo> t2656_l = this._sideInfos;
		int t2657_n = t2656_l.length;
		for (int t2658_i = 0; t2658_i < t2657_n; t2658_i++) {
			SwimlaneRouterEdgeSideInfo info = t2656_l[t2658_i];
			{
				if (!SwimlaneRouterRouter.hasVertexFaces(this._nodeById[info.dstId])) {
					continue;
				}
				List<Set<int>?> outSides = List<Set<int>?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, Set<int>>(outSidesByNode, info.dstId, outSides, null))) || (!outSides[0]!.contains(info.dstSide))) {
					continue;
				}
				int t2659_p;
				int secondary = (((t2659_p = info.dstSide) == 0) || (t2659_p == 1)) ? ((info.dxSign >= 0.0) ? 2 : 3) : ((info.dySign >= 0.0) ? 0 : 1);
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
		int t2660_p;
		return (((t2660_p = info.srcSide) == 0) || (t2660_p == 1)) ? ((info.absDx == 0.0) ? double.infinity : (info.absDy / info.absDx)) : ((info.absDy == 0.0) ? double.infinity : (info.absDx / info.absDy));
	}

	static Int32List secondarySides(SwimlaneRouterEdgeSideInfo info) {
		int t2661_p;
		if (((t2661_p = info.srcSide) == 0) || (t2661_p == 1)) {
			return (info.dxSign == 0.0) ? (Int32List.fromList([3, 2])) : (Int32List.fromList([(info.dxSign > 0.0) ? 3 : 2]));
		}
		return (info.dySign == 0.0) ? (Int32List.fromList([1, 0])) : (Int32List.fromList([(info.dySign > 0.0) ? 1 : 0]));
	}

	static bool isDiamondNode(SwimlaneNode? node) {
		String? t2662_p;
		return ((t2662_p = (node == null) ? null : node!.shape) == "question") || (t2662_p == "diamond");
	}

	static bool hasVertexFaces(SwimlaneNode? node) {
		String? t2663_p;
		return ((t2663_p = (node == null) ? null : node!.shape) == "hexagon") || (t2663_p == "notch-pent");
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
		List<SwimlaneRouterEdgeSideInfo> t2664_l = this._sideInfos;
		int t2665_n = t2664_l.length;
		for (int t2666_i = 0; t2666_i < t2665_n; t2666_i++) {
			SwimlaneRouterEdgeSideInfo info = t2664_l[t2666_i];
			{
				SwimlaneNode src = dictionaryGet<String, SwimlaneNode>(this._nodeById, info.srcId);
				SwimlaneNode dst = dictionaryGet<String, SwimlaneNode>(this._nodeById, info.dstId);
				int t2667_p;
				double dstCoord = (((t2667_p = info.srcSide) == 0) || (t2667_p == 1)) ? (dst.x ?? 0.0) : (dst.y ?? 0.0);
				this.addPortEntry(info.srcId, info.srcSide, true, SwimlaneRouterPortEntry.ofIntDouble(info.edgeIdx, dstCoord));
				int t2668_p;
				double srcCoord = (((t2668_p = info.dstSide) == 0) || (t2668_p == 1)) ? (src.x ?? 0.0) : (src.y ?? 0.0);
				this.addPortEntry(info.dstId, info.dstSide, false, SwimlaneRouterPortEntry.ofIntDouble(info.edgeIdx, srcCoord));
			}
		}
		List<(String, int, bool, List<SwimlaneRouterPortEntry>)> t2669_l = this._portGroupList;
		int t2670_n = t2669_l.length;
		for (int t2671_i = 0; t2671_i < t2670_n; t2671_i++) {
			(String, int, bool, List<SwimlaneRouterPortEntry>) t2672_e = t2669_l[t2671_i];
			String nodeId = t2672_e.$1;
			int side = t2672_e.$2;
			bool role = t2672_e.$3;
			List<SwimlaneRouterPortEntry> group = t2672_e.$4;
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
				(double, double) t2673_t = SwimlaneRouter.drawnSize(node[0]!, 10.0);
				double w = t2673_t.$1;
				double h = t2673_t.$2;
				double sideLength = isVerticalSide ? h : w;
				String? t2674_p;
				double effectiveLength = (((t2674_p = node[0]!.shape) == "question") || (t2674_p == "diamond")) ? (sideLength * 0.3) : sideLength;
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
		List<SwimlaneRouterObstacle> t2675_l = this._obstacles;
		int t2676_n = t2675_l.length;
		for (int t2677_i = 0; t2677_i < t2676_n; t2677_i++) {
			SwimlaneRouterObstacle obs = t2675_l[t2677_i];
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
		List<SwimlanePoint>? t2678_p;
		if (((t2678_p = e.points) != null) && (t2678_p!.length > 0)) {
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
		(SwimlanePoint, SwimlanePoint, int, int) t2680_t = this.portsForEdge(i, src[0]!, dst[0]!);
		SwimlanePoint? pSrcPort = t2680_t.$1;
		SwimlanePoint? pDstPort = t2680_t.$2;
		int srcPortSide = t2680_t.$3;
		int dstPortSide = t2680_t.$4;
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
				(double, double, bool) t2682_t = SwimlaneRouterRouter.obstacleDetour(pSrcPort!, src[0]!, dst[0]!, srcObs!, true);
				double detour_1 = t2682_t.$1;
				double detour_2 = t2682_t.$2;
				bool detour_3 = t2682_t.$3;
				pSrcAnchor.x = detour_1;
				pSrcAnchor.y = detour_2;
				double gapY = detour_3 ? math.min(srcObs!.minY - 2.0, pSrcPort!.y + 20.0) : math.max(srcObs!.maxY + 2.0, pSrcPort!.y - 20.0);
				srcHandleWaypoints = <SwimlanePoint>[SwimlanePoint(pSrcPort!.x, gapY), SwimlanePoint(detour_1, gapY), SwimlanePoint(detour_1, detour_2)];
			} else {
				(double, double, bool) t2683_t = SwimlaneRouterRouter.obstacleDetour(pSrcPort!, src[0]!, dst[0]!, srcObs!, false);
				double detour_1 = t2683_t.$1;
				double detour_2 = t2683_t.$2;
				bool detour_3 = t2683_t.$3;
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
				(double, double, bool) t2685_t = SwimlaneRouterRouter.obstacleDetour(pDstPort!, dst[0]!, src[0]!, dstObs!, true);
				double detour_1 = t2685_t.$1;
				double detour_2 = t2685_t.$2;
				bool detour_3 = t2685_t.$3;
				pDstAnchor.x = detour_1;
				pDstAnchor.y = detour_2;
				dstHandleWaypoints = <SwimlanePoint>[SwimlanePoint(detour_1, detour_2), SwimlanePoint(pDstPort!.x, detour_2)];
			} else {
				(double, double, bool) t2686_t = SwimlaneRouterRouter.obstacleDetour(pDstPort!, dst[0]!, src[0]!, dstObs!, false);
				double detour_1 = t2686_t.$1;
				double detour_2 = t2686_t.$2;
				bool detour_3 = t2686_t.$3;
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
		List<SwimlaneRouterObstacle> t2687_l = this._obstacles;
		int t2688_n = t2687_l.length;
		for (int t2689_i = 0; t2689_i < t2688_n; t2689_i++) {
			SwimlaneRouterObstacle obs = t2687_l[t2689_i];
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
		List<SwimlaneRouterObstacle> t2690_l = this._obstacles;
		int t2691_n = t2690_l.length;
		for (int t2692_i = 0; t2692_i < t2691_n; t2692_i++) {
			SwimlaneRouterObstacle obs = t2690_l[t2692_i];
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
		List<SwimlaneRouterPipe> t2693_l = this._pipes;
		int t2694_n = t2693_l.length;
		for (int t2695_i = 0; t2695_i < t2694_n; t2695_i++) {
			SwimlaneRouterPipe p = t2693_l[t2695_i];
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
			foundPath = this.simplifyDetour(foundPath, (SwimlanePoint t2696_v, SwimlanePoint t2697_v) => checkSegmentBlocked(t2696_v, t2697_v)) ?? foundPath;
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
			SwimlaneRouterRoutedSegment t2698_new = SwimlaneRouterRoutedSegment();
			t2698_new.edgeIndex = i;
			t2698_new.segmentIndex = k;
			t2698_new.orientation = orientation;
			t2698_new.pipe = pipe;
			t2698_new.trackIndex = 0;
			t2698_new.from = from;
			t2698_new.to = to;
			this._allRoutedSegments.add(t2698_new);
			this._edgeSegmentIndices[i]!.add(this._allRoutedSegments.length - 1);
			if (pipe.tracks.length == 0) {
				SwimlaneRouterTrack t2699_new = SwimlaneRouterTrack();
				t2699_new.index = 0;
				t2699_new.coord = pipe.coord;
				pipe.tracks.add(t2699_new);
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
		SwimlaneRouterRoutedSegment t2700_new = SwimlaneRouterRoutedSegment();
		t2700_new.edgeIndex = i;
		t2700_new.segmentIndex = 0;
		t2700_new.orientation = orientation;
		t2700_new.pipe = pipe;
		t2700_new.trackIndex = 0;
		t2700_new.from = from;
		t2700_new.to = to;
		this._allRoutedSegments.add(t2700_new);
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
		SwimlaneRouterOpenEntry t2701_new = SwimlaneRouterOpenEntry();
		t2701_new.key = startKey;
		t2701_new.f = JsMath.hypot(pDstAnchor.x - pSrcAnchor.x, pDstAnchor.y - pSrcAnchor.y);
		t2701_new.pt = pSrcAnchor;
		List<SwimlaneRouterOpenEntry> openList = <SwimlaneRouterOpenEntry>[t2701_new];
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
			List<SwimlanePoint> t2702_l = neighbors;
			int t2703_n = t2702_l.length;
			for (int t2704_i = 0; t2704_i < t2703_n; t2704_i++) {
				SwimlanePoint neighbor = t2702_l[t2704_i];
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
							SwimlaneRouterOpenEntry t2705_new = SwimlaneRouterOpenEntry();
							t2705_new.key = nKey;
							t2705_new.f = tentativeG + h;
							t2705_new.pt = neighbor;
							openList.add(t2705_new);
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
			List<SwimlaneRouterObstacle> t2706_l = this._obstacles;
			int t2707_n = t2706_l.length;
			for (int t2708_i = 0; t2708_i < t2707_n; t2708_i++) {
				SwimlaneRouterObstacle obs = t2706_l[t2708_i];
				{
					if ((((math.min(start.x, end.x) < obs.maxX) && (math.max(start.x, end.x) > obs.minX)) && (math.min(start.y, end.y) < obs.maxY)) && (math.max(start.y, end.y) > obs.minY)) {
						relevantObs.add(obs);
					}
				}
			}
			List<SwimlaneRouterObstacle> filteredObs = relevantObs;
			if (this._isLR && (relevantObs.length > 0)) {
				List<SwimlaneRouterObstacle> obsAtDetourX = <SwimlaneRouterObstacle>[];
				List<SwimlaneRouterObstacle> t2709_l = relevantObs;
				int t2710_n = t2709_l.length;
				for (int t2711_i = 0; t2711_i < t2710_n; t2711_i++) {
					SwimlaneRouterObstacle obs = t2709_l[t2711_i];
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
				List<SwimlaneRouterObstacle> t2712_l = filteredObs;
				int t2713_n = t2712_l.length;
				for (int t2714_i = 0; t2714_i < t2713_n; t2714_i++) {
					SwimlaneRouterObstacle obs = t2712_l[t2714_i];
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
				List<SwimlaneRouterObstacle> t2715_l = filteredObs;
				int t2716_n = t2715_l.length;
				for (int t2717_i = 0; t2717_i < t2716_n; t2717_i++) {
					SwimlaneRouterObstacle obs = t2715_l[t2717_i];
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
		List<SwimlanePoint> t2718_l = foundPath;
		int t2719_n = t2718_l.length;
		for (int t2720_i = 0; t2720_i < t2719_n; t2720_i++) {
			SwimlanePoint pt = t2718_l[t2720_i];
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
				List<SwimlaneRouterObstacle> t2721_l = this._obstacles;
				int t2722_n = t2721_l.length;
				for (int t2723_i = 0; t2723_i < t2722_n; t2723_i++) {
					SwimlaneRouterObstacle obs = t2721_l[t2723_i];
					{
						if ((((obs.minX < pathX) && (obs.maxX > pathX)) && (obs.minY < pathMaxY)) && (obs.maxY > pathMinY)) {
							detourObstacles.add(obs);
						}
					}
				}
				if (detourObstacles.length > 0) {
					double visualMaxX = math.max(start.x, end.x);
					List<SwimlaneRouterObstacle> t2724_l = detourObstacles;
					int t2725_n = t2724_l.length;
					for (int t2726_i = 0; t2726_i < t2725_n; t2726_i++) {
						SwimlaneRouterObstacle obs = t2724_l[t2726_i];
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
				List<SwimlaneRouterObstacle> t2727_l = this._obstacles;
				int t2728_n = t2727_l.length;
				for (int t2729_i = 0; t2729_i < t2728_n; t2729_i++) {
					SwimlaneRouterObstacle obs = t2727_l[t2729_i];
					{
						if (((obs.minX < (math.min(start.x, end.x) + margin)) && (obs.minY < math.max(start.y, end.y))) && (obs.maxY > math.min(start.y, end.y))) {
							detourObstacles.add(obs);
						}
					}
				}
				if (detourObstacles.length > 0) {
					double visualMinX = math.min(start.x, end.x);
					List<SwimlaneRouterObstacle> t2730_l = detourObstacles;
					int t2731_n = t2730_l.length;
					for (int t2732_i = 0; t2732_i < t2731_n; t2732_i++) {
						SwimlaneRouterObstacle obs = t2730_l[t2732_i];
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
		List<SwimlaneRouterSegmentRef> t2733_l = segments;
		int t2734_n = t2733_l.length;
		for (int t2735_i = 0; t2735_i < t2734_n; t2735_i++) {
			SwimlaneRouterSegmentRef r = t2733_l[t2735_i];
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
		SwimlaneRouterTrack t2736_new = SwimlaneRouterTrack();
		t2736_new.index = idx;
		t2736_new.coord = pipe.coord;
		pipe.tracks.add(t2736_new);
		return idx;
	}

	static void moveSegmentToTrack(SwimlaneRouterRoutedSegment seg, int trackIdx) {
		SwimlaneRouterTrack oldTrack = seg.pipe.tracks[seg.trackIndex];
		oldTrack.segments = SwimlaneRouterRouter.without(oldTrack.segments, seg.edgeIndex, seg.segmentIndex);
		seg.trackIndex = trackIdx;
		seg.pipe.tracks[trackIdx].segments.add(SwimlaneRouterSegmentRef.ofIntIntDoubleDouble(seg.edgeIndex, seg.segmentIndex, seg.from, seg.to));
	}

	void moveSegmentChainToTrack(SwimlaneRouterRoutedSegment seg, int trackIdx) {
		List<int> t2737_l = this._edgeSegmentIndices[seg.edgeIndex]!;
		int t2738_n = t2737_l.length;
		for (int t2739_i = 0; t2739_i < t2738_n; t2739_i++) {
			int idx = t2737_l[t2739_i];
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
		List<SwimlaneRouterTrack> t2740_l = pipe.tracks;
		int t2741_n = t2740_l.length;
		for (int t2742_i = 0; t2742_i < t2741_n; t2742_i++) {
			SwimlaneRouterTrack track = t2740_l[t2742_i];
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
		List<List<int>> t2743_l = groups;
		int t2744_n = t2743_l.length;
		for (int t2745_i = 0; t2745_i < t2744_n; t2745_i++) {
			List<int> grp = t2743_l[t2745_i];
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
				List<int> t2746_l = grp;
				int t2747_n = t2746_l.length;
				for (int t2748_i = 0; t2748_i < t2747_n; t2748_i++) {
					int ei = t2746_l[t2748_i];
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
		List<List<int>> t2749_l = groups;
		int t2750_n = t2749_l.length;
		for (int t2751_i = 0; t2751_i < t2750_n; t2751_i++) {
			List<int> grp = t2749_l[t2751_i];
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
				List<int> t2752_l = grp;
				int t2753_n = t2752_l.length;
				for (int t2754_i = 0; t2754_i < t2753_n; t2754_i++) {
					int ei = t2752_l[t2754_i];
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
		List<SwimlaneRouterPipe> t2755_l = this._pipes;
		int t2756_n = t2755_l.length;
		for (int t2757_i = 0; t2757_i < t2756_n; t2757_i++) {
			SwimlaneRouterPipe pipe = t2755_l[t2757_i];
			{
				List<SwimlaneRouterRoutedSegment> pipeSegments = <SwimlaneRouterRoutedSegment>[];
				List<SwimlaneRouterTrack> t2758_l = pipe.tracks;
				int t2759_n = t2758_l.length;
				for (int t2760_i = 0; t2760_i < t2759_n; t2760_i++) {
					SwimlaneRouterTrack t = t2758_l[t2760_i];
					{
						List<SwimlaneRouterSegmentRef> t2761_l = t.segments;
						int t2762_n = t2761_l.length;
						for (int t2763_i = 0; t2763_i < t2762_n; t2763_i++) {
							SwimlaneRouterSegmentRef r = t2761_l[t2763_i];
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
		List<SwimlaneRouterPipe> t2764_l = this._pipes;
		int t2765_n = t2764_l.length;
		for (int t2766_i = 0; t2766_i < t2765_n; t2766_i++) {
			SwimlaneRouterPipe pipe = t2764_l[t2766_i];
			{
				List<SwimlaneRouterRouterSegmentInfo> segments = <SwimlaneRouterRouterSegmentInfo>[];
				List<SwimlaneRouterTrack> t2767_l = pipe.tracks;
				int t2768_n = t2767_l.length;
				for (int t2769_i = 0; t2769_i < t2768_n; t2769_i++) {
					SwimlaneRouterTrack t = t2767_l[t2769_i];
					{
						List<SwimlaneRouterSegmentRef> t2770_l = t.segments;
						int t2771_n = t2770_l.length;
						for (int t2772_i = 0; t2772_i < t2771_n; t2772_i++) {
							SwimlaneRouterSegmentRef s = t2770_l[t2772_i];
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
				List<List<SwimlaneRouterRouterSegmentInfo>> t2773_l = clusters;
				int t2774_n = t2773_l.length;
				for (int t2775_i = 0; t2775_i < t2774_n; t2775_i++) {
					List<SwimlaneRouterRouterSegmentInfo> cluster = t2773_l[t2775_i];
					{
						void assignCoord(int trackIndex, double coord) {
							List<SwimlaneRouterRouterSegmentInfo> t2776_l = cluster;
							int t2777_n = t2776_l.length;
							for (int t2778_i = 0; t2778_i < t2777_n; t2778_i++) {
								SwimlaneRouterRouterSegmentInfo s = t2776_l[t2778_i];
								{
									if (s.trackIndex != trackIndex) {
										continue;
									}
									segmentCoords[(s.edgeIndex, s.segmentIndex)] = this._straightIntraLaneEdges.contains(s.edgeIndex) ? pipe.coord : coord;
								}
							}
						}
						List<int> usedTracks = <int>[];
						List<SwimlaneRouterRouterSegmentInfo> t2779_l = cluster;
						int t2780_n = t2779_l.length;
						for (int t2781_i = 0; t2781_i < t2780_n; t2781_i++) {
							SwimlaneRouterRouterSegmentInfo s = t2779_l[t2781_i];
							{
								if (!usedTracks.contains(s.trackIndex)) {
									usedTracks.add(s.trackIndex);
								}
							}
						}
						Map<int, double> trackScores = <int, double>{};
						double scoreFn(int t) => dictionaryGetValueOrDefault<int, double>(trackScores, t, 0.0);
						List<SwimlaneRouterRouterSegmentInfo> t2782_l = cluster;
						int t2783_n = t2782_l.length;
						for (int t2784_i = 0; t2784_i < t2783_n; t2784_i++) {
							SwimlaneRouterRouterSegmentInfo s = t2782_l[t2784_i];
							{
								trackScores[s.trackIndex] = (dictionaryGetValueOrDefault<int, double>(trackScores, s.trackIndex, 0.0)) + this.getDestInfo(s.edgeIndex).delta;
							}
						}
						List<int> leftTracks = <int>[];
						List<int> rightTracks = <int>[];
						List<int> neutralTracks = <int>[];
						List<int> t2785_l = usedTracks;
						int t2786_n = t2785_l.length;
						for (int t2787_i = 0; t2787_i < t2786_n; t2787_i++) {
							int t = t2785_l[t2787_i];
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
						List<int> t2788_l = leftTracks;
						int t2789_n = t2788_l.length;
						for (int t2790_i = 0; t2790_i < t2789_n; t2790_i++) {
							int trackIndex = t2788_l[t2790_i];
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
						List<int> t2791_l = neutralTracks;
						int t2792_n = t2791_l.length;
						for (int t2793_i = 0; t2793_i < t2792_n; t2793_i++) {
							int trackIndex = t2791_l[t2793_i];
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
						List<int> t2794_l = rightTracks;
						int t2795_n = t2794_l.length;
						for (int t2796_i = 0; t2796_i < t2795_n; t2796_i++) {
							int trackIndex = t2794_l[t2796_i];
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
			(SwimlanePoint, SwimlanePoint, int, int) t2797_t = this.portsForEdge(i, src, dst);
			SwimlanePoint? pSrcPort = t2797_t.$1;
			SwimlanePoint? pDstPort = t2797_t.$2;
			List<SwimlaneRouterRoutedLine> lines = <SwimlaneRouterRoutedLine>[];
			List<int> t2798_l = indices;
			int t2799_n = t2798_l.length;
			for (int t2800_i = 0; t2800_i < t2799_n; t2800_i++) {
				int idx = t2798_l[t2800_i];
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
