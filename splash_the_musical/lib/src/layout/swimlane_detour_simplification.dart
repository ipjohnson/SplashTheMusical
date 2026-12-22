// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneDetourSimplification {
	static const double Eps = 0.001;
	static const double MinShared = 8.0;
	static const double Anchor = 20.0;
	static const int BendThreshold = 4;
	static final Int32List Sides = Int32List.fromList([0, 1, 2, 3]);

	static void simplifyDetouredEdges(List<SwimlaneEdge> edges, List<SwimlaneNode> nodes) {
		int pathConflictCount(List<SwimlanePoint> path, SwimlaneEdge currentEdge, bool includeIncidentEdges) {
			int conflicts = 0;
			List<SwimlaneSegment> pathSegments = SwimlaneGeometry.orthogonalSegmentsForPoints(path, 0.001);
			String? currentStart = currentEdge.start;
			String? currentEnd = currentEdge.end;
			List<SwimlaneEdge> t1606_l = edges;
			int t1607_n = t1606_l.length;
			for (int t1608_i = 0; t1608_i < t1607_n; t1608_i++) {
				SwimlaneEdge other = t1606_l[t1608_i];
				{
					if ((identical(other, currentEdge)) || other.isLayoutOnly) {
						continue;
					}
					String? otherStart = other.start;
					String? otherEnd = other.end;
					if ((((!includeIncidentEdges) && (!((currentStart ?? "").isEmpty))) && (!((currentEnd ?? "").isEmpty))) && ((((otherStart == currentStart!) || (otherStart == currentEnd!)) || (otherEnd == currentStart!)) || (otherEnd == currentEnd!))) {
						continue;
					}
					List<SwimlanePoint>? otherPts = null;
					if (!(((otherPts = other.points) != null) && (otherPts!.length >= 2))) {
						continue;
					}
					List<SwimlaneSegment> t1611_l = pathSegments;
					int t1612_n = t1611_l.length;
					for (int t1613_i = 0; t1613_i < t1612_n; t1613_i++) {
						SwimlaneSegment pathSegment = t1611_l[t1613_i];
						{
							List<SwimlaneSegment> t1614_l = SwimlaneGeometry.orthogonalSegmentsForPoints(otherPts!, 0.001);
							int t1615_n = t1614_l.length;
							for (int t1616_i = 0; t1616_i < t1615_n; t1616_i++) {
								SwimlaneSegment otherSegment = t1614_l[t1616_i];
								{
									if (SwimlaneGeometry.orthogonalSegmentsCross(pathSegment.a, pathSegment.b, otherSegment.a, otherSegment.b, 0.001, 0.001)) {
										conflicts++;
										continue;
									}
									if (SwimlaneGeometry.sameAxisSegmentOverlapLength(pathSegment, otherSegment, 0.001) >= 8.0) {
										conflicts++;
									}
								}
							}
						}
					}
				}
			}
			return conflicts;
		}
		int nearestSideOfRect(SwimlanePoint pt, SwimlaneNodeBounds info) {
			double dTop = (pt.y - info.rect.top).abs();
			double dBottom = (pt.y - info.rect.bottom).abs();
			double dLeft = (pt.x - info.rect.left).abs();
			double dRight = (pt.x - info.rect.right).abs();
			int best = 0;
			double bestDist = dTop;
			if (dBottom < bestDist) {
				best = 1;
				bestDist = dBottom;
			}
			if (dLeft < bestDist) {
				best = 2;
				bestDist = dLeft;
			}
			if (dRight < bestDist) {
				best = 3;
			}
			return best;
		}
		(Map<String, SwimlaneNodeBounds>, List<SwimlaneRectEntry>) t1617_t = SwimlaneGeometry.collectRealNodeBounds(nodes);
		Map<String, SwimlaneNodeBounds>? nodeInfoById = t1617_t.$1;
		List<SwimlaneRectEntry>? realNodeRects = t1617_t.$2;
		bool pathHitsNode(List<SwimlanePoint> pts, List<String?> excludeIds) {
			for (int i = 0; i < (pts.length - 1); i++) {
				if (SwimlaneGeometry.segmentHitsAnyRect(pts[i], pts[i + 1], realNodeRects!, excludeIds.cast<String>(), 1.0)) {
					return true;
				}
			}
			return false;
		}
		double outsideTop = double.infinity;
		double outsideBottom = double.negativeInfinity;
		double outsideLeft = double.infinity;
		double outsideRight = double.negativeInfinity;
		double outsideTrack(int side) => (side == 0) ? outsideTop : ((side == 1) ? outsideBottom : ((side == 2) ? outsideLeft : outsideRight));
		List<List<SwimlanePoint>> buildOrthogonalPathCandidates(SwimlanePoint src, int srcSide, SwimlanePoint dst, int dstSide) {
			List<List<SwimlanePoint>> paths = <List<SwimlanePoint>>[];
			List<SwimlanePoint>? basePath = null;
			if ((basePath = SwimlaneGeometry.buildOrthogonalPortPath(src, srcSide, dst, dstSide, 20.0, 0.001)) != null) {
				paths.add(basePath!);
			}
			if (srcSide == dstSide) {
				paths.add(SwimlaneGeometry.buildSameSideTrackPath(src, srcSide, dst, outsideTrack(srcSide)));
			}
			return paths;
		}
		List<SwimlaneRectEntry> t1619_l = realNodeRects!;
		int t1620_n = t1619_l.length;
		for (int t1621_i = 0; t1621_i < t1620_n; t1621_i++) {
			SwimlaneRectEntry node = t1619_l[t1621_i];
			{
				outsideTop = math.min(outsideTop, node.rect.top);
				outsideBottom = math.max(outsideBottom, node.rect.bottom);
				outsideLeft = math.min(outsideLeft, node.rect.left);
				outsideRight = math.max(outsideRight, node.rect.right);
			}
		}
		outsideTop -= 20.0;
		outsideBottom += 20.0;
		outsideLeft -= 20.0;
		outsideRight += 20.0;
		Map<String, List<SwimlaneDetourSimplificationFaceClaim>> faceClaims = <String, List<SwimlaneDetourSimplificationFaceClaim>>{};
		void addFaceClaim(String nodeId, int side, String edgeId) {
			List<List<SwimlaneDetourSimplificationFaceClaim>?> claims = List<List<SwimlaneDetourSimplificationFaceClaim>?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, List<SwimlaneDetourSimplificationFaceClaim>>(faceClaims, nodeId, claims, null))) {
				claims[0] = <SwimlaneDetourSimplificationFaceClaim>[];
			}
			claims[0]!.add(SwimlaneDetourSimplificationFaceClaim.ofSwimlaneSideString(side, edgeId));
			faceClaims[nodeId] = claims[0]!;
		}
		bool faceIsClaimed(String nodeId, int side, String ignoreEdgeId) {
			List<List<SwimlaneDetourSimplificationFaceClaim>?> claims = List<List<SwimlaneDetourSimplificationFaceClaim>?>.filled(1, null);
			return (dictionaryTryGetValue<String, List<SwimlaneDetourSimplificationFaceClaim>>(faceClaims, nodeId, claims, null)) && claims[0]!.any((SwimlaneDetourSimplificationFaceClaim c) => (c.edgeId != ignoreEdgeId) && (c.side == side));
		}
		List<SwimlaneEdge> t1622_l = edges;
		int t1623_n = t1622_l.length;
		for (int t1624_i = 0; t1624_i < t1623_n; t1624_i++) {
			SwimlaneEdge e = t1622_l[t1624_i];
			{
				if (e.isLayoutOnly) {
					continue;
				}
				List<SwimlanePoint> pts = e.points ?? (<SwimlanePoint>[]);
				if (pts.length < 1) {
					continue;
				}
				String eId = e.id;
				List<SwimlaneNodeBounds?> startInfo = List<SwimlaneNodeBounds?>.filled(1, null);
				if ((!((e.start ?? "").isEmpty)) && (dictionaryTryGetValue<String, SwimlaneNodeBounds>(nodeInfoById!, e.start!, startInfo, null))) {
					addFaceClaim(e.start!, nearestSideOfRect(pts[0], startInfo[0]!), eId);
				}
				List<SwimlaneNodeBounds?> endInfo = List<SwimlaneNodeBounds?>.filled(1, null);
				if ((!((e.end ?? "").isEmpty)) && (dictionaryTryGetValue<String, SwimlaneNodeBounds>(nodeInfoById!, e.end!, endInfo, null))) {
					addFaceClaim(e.end!, nearestSideOfRect(pts[pts.length - 1], endInfo[0]!), eId);
				}
			}
		}
		List<SwimlaneEdge> t1625_l = edges;
		int t1626_n = t1625_l.length;
		for (int t1627_i = 0; t1627_i < t1626_n; t1627_i++) {
			SwimlaneEdge edge = t1625_l[t1627_i];
			{
				List<SwimlanePoint>? pts = null;
				if (edge.isLayoutOnly || (!(((pts = edge.points) != null) && (pts!.length >= 2)))) {
					continue;
				}
				int currentBends = SwimlaneGeometry.countOrthogonalBends(pts!, 0.001);
				if (currentBends < 4) {
					continue;
				}
				String? srcId = edge.start;
				String? dstId = edge.end;
				List<SwimlaneNodeBounds?> srcInfo = List<SwimlaneNodeBounds?>.filled(1, null);
				List<SwimlaneNodeBounds?> dstInfo = List<SwimlaneNodeBounds?>.filled(1, null);
				if (((((srcId ?? "").isEmpty) || ((dstId ?? "").isEmpty)) || (!(dictionaryTryGetValue<String, SwimlaneNodeBounds>(nodeInfoById!, srcId!, srcInfo, null)))) || (!(dictionaryTryGetValue<String, SwimlaneNodeBounds>(nodeInfoById!, dstId!, dstInfo, null)))) {
					continue;
				}
				String edgeId = edge.id;
				int currentCrossingConflicts = pathConflictCount(pts!, edge, true);
				int currentNonIncidentConflicts = pathConflictCount(pts!, edge, false);
				List<SwimlanePoint>? bestPath = null;
				int bestCrossingConflicts = currentCrossingConflicts;
				int bestBends = currentBends;
				Int32List t1630_a = SwimlaneDetourSimplification.Sides;
				int t1631_o = 0;
				int t1632_n = SwimlaneDetourSimplification.Sides.length;
				for (int t1633_i = 0; t1633_i < t1632_n; t1633_i++) {
					int srcSide = t1630_a[t1631_o + t1633_i];
					{
						if (faceIsClaimed(srcId!, srcSide, edgeId)) {
							continue;
						}
						SwimlanePoint srcPort = SwimlaneGeometry.portForRectSide(srcInfo[0]!, srcSide);
						Int32List t1634_a = SwimlaneDetourSimplification.Sides;
						int t1635_o = 0;
						int t1636_n = SwimlaneDetourSimplification.Sides.length;
						for (int t1637_i = 0; t1637_i < t1636_n; t1637_i++) {
							int dstSide = t1634_a[t1635_o + t1637_i];
							{
								if (faceIsClaimed(dstId!, dstSide, edgeId)) {
									continue;
								}
								SwimlanePoint dstPort = SwimlaneGeometry.portForRectSide(dstInfo[0]!, dstSide);
								List<List<SwimlanePoint>> t1638_l = buildOrthogonalPathCandidates(srcPort, srcSide, dstPort, dstSide);
								int t1639_n = t1638_l.length;
								for (int t1640_i = 0; t1640_i < t1639_n; t1640_i++) {
									List<SwimlanePoint> path = t1638_l[t1640_i];
									{
										if (pathHitsNode(path, <String?>[srcId!, dstId!])) {
											continue;
										}
										int pathBends = SwimlaneGeometry.countOrthogonalBends(path, 0.001);
										if (currentCrossingConflicts > 0) {
											int pathCrossingConflicts = pathConflictCount(path, edge, true);
											if ((pathCrossingConflicts > bestCrossingConflicts) || ((pathCrossingConflicts == bestCrossingConflicts) && (pathBends >= bestBends))) {
												continue;
											}
											bestCrossingConflicts = pathCrossingConflicts;
											bestBends = pathBends;
											bestPath = path;
											continue;
										}
										if (pathConflictCount(path, edge, false) > currentNonIncidentConflicts) {
											continue;
										}
										if (pathBends < bestBends) {
											bestBends = pathBends;
											bestPath = path;
										}
									}
								}
							}
						}
					}
				}
				if (bestPath != null) {
					edge.points = bestPath!;
					List<List<SwimlaneDetourSimplificationFaceClaim>?> refreshSrc = List<List<SwimlaneDetourSimplificationFaceClaim>?>.filled(1, null);
					if (dictionaryTryGetValue<String, List<SwimlaneDetourSimplificationFaceClaim>>(faceClaims, srcId!, refreshSrc, null)) {
						faceClaims[srcId!] = refreshSrc[0]!.where((SwimlaneDetourSimplificationFaceClaim c) => c.edgeId != edgeId).toList();
					}
					List<List<SwimlaneDetourSimplificationFaceClaim>?> refreshDst = List<List<SwimlaneDetourSimplificationFaceClaim>?>.filled(1, null);
					if (dictionaryTryGetValue<String, List<SwimlaneDetourSimplificationFaceClaim>>(faceClaims, dstId!, refreshDst, null)) {
						faceClaims[dstId!] = refreshDst[0]!.where((SwimlaneDetourSimplificationFaceClaim c) => c.edgeId != edgeId).toList();
					}
					addFaceClaim(srcId!, nearestSideOfRect(bestPath![0], srcInfo[0]!), edgeId);
					addFaceClaim(dstId!, nearestSideOfRect(bestPath![bestPath!.length - 1], dstInfo[0]!), edgeId);
				}
			}
		}
	}
}
