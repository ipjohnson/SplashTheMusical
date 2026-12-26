// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneLabelAnchoring {
	static const double Eps = 0.001;
	static const double MarkerClearanceLength = 10.0;
	static const double MarkerClearanceHalfWidth = 7.0;
	static const double LabelPlacementBuffer = 3.0;
	static const double LabelLaneMargin = 1.0;
	static const double LabelEndpointClearance = 12.0;
	static final Float64List AlongSegmentTs = Float64List.fromList([0.5, 0.25, 0.75, 0.05, 0.95, 0.15, 0.85, 0.1, 0.9]);

	static SwimlaneRect? markerClearanceRectFor(List<SwimlanePoint> pts, bool atStart) {
		int terminalIndex = atStart ? 0 : (pts.length - 1);
		int step = atStart ? 1 : (-1);
		int innerIndex = terminalIndex + step;
		if ((((terminalIndex < 0) || (terminalIndex >= pts.length)) || (innerIndex < 0)) || (innerIndex >= pts.length)) {
			return null;
		}
		SwimlanePoint tip = pts[terminalIndex];
		SwimlanePoint inner = pts[innerIndex];
		double dx = inner.x - tip.x;
		double dy = inner.y - tip.y;
		double len = dx.abs() + dy.abs();
		if (len < 0.001) {
			return null;
		}
		if (dy.abs() <= 0.001) {
			double x2 = tip.x + (SwimlaneGeometry.sign(dx) * 10.0);
			return SwimlaneRect.ofDoubleDoubleDoubleDouble(math.min(tip.x, x2), math.max(tip.x, x2), tip.y - 7.0, tip.y + 7.0);
		}
		if (dx.abs() <= 0.001) {
			double y2 = tip.y + (SwimlaneGeometry.sign(dy) * 10.0);
			return SwimlaneRect.ofDoubleDoubleDoubleDouble(tip.x - 7.0, tip.x + 7.0, math.min(tip.y, y2), math.max(tip.y, y2));
		}
		return SwimlaneRect.ofDoubleDoubleDoubleDouble(math.min(tip.x, inner.x), math.max(tip.x, inner.x), math.min(tip.y, inner.y), math.max(tip.y, inner.y));
	}

	static SwimlaneRect normalizeRect(SwimlaneRect rect) {
		return SwimlaneRect.ofDoubleDoubleDoubleDouble(math.min(rect.left, rect.right), math.max(rect.left, rect.right), math.min(rect.top, rect.bottom), math.max(rect.top, rect.bottom));
	}

	static bool labelOverlapsOwnMarker(SwimlaneRect rect, List<SwimlanePoint> pts) {
		List<SwimlanePoint> visiblePts = SwimlaneGeometry.dedupeConsecutivePoints(pts, 0.001);
		SwimlaneRect? startMarker = SwimlaneLabelAnchoring.markerClearanceRectFor(visiblePts, true);
		SwimlaneRect? endMarker = SwimlaneLabelAnchoring.markerClearanceRectFor(visiblePts, false);
		return ((startMarker != null) && SwimlaneGeometry.rectsOverlap(rect, SwimlaneLabelAnchoring.normalizeRect(startMarker!))) || ((endMarker != null) && SwimlaneGeometry.rectsOverlap(rect, SwimlaneLabelAnchoring.normalizeRect(endMarker!)));
	}

	static void anchorLabelsToPolyline(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap) {
		List<SwimlaneLabelAnchoringSegmentLite> allEdgeSegments = <SwimlaneLabelAnchoringSegmentLite>[];
		bool labelOverlapsForeignEdge(String edgeId, SwimlaneRect rect) {
			SwimlaneRect buffered = SwimlaneGeometry.inflateRect(rect, 3.0);
			List<SwimlaneLabelAnchoringSegmentLite> t1778_l = allEdgeSegments;
			int t1779_n = t1778_l.length;
			for (int t1780_i = 0; t1780_i < t1779_n; t1780_i++) {
				SwimlaneLabelAnchoringSegmentLite s = t1778_l[t1780_i];
				{
					if (s.edgeId == edgeId) {
						continue;
					}
					if (SwimlaneGeometry.segmentBoundsOverlapRect(s.p1, s.p2, buffered, 0.0)) {
						return true;
					}
				}
			}
			return false;
		}
		List<SwimlaneEdge> t1781_l = edges;
		int t1782_n = t1781_l.length;
		for (int t1783_i = 0; t1783_i < t1782_n; t1783_i++) {
			SwimlaneEdge other = t1781_l[t1783_i];
			{
				List<SwimlanePoint>? otherPts = null;
				if (other.isLayoutOnly || (!(((otherPts = other.points) != null) && (otherPts!.length >= 2)))) {
					continue;
				}
				for (int i = 0; i < (otherPts!.length - 1); i++) {
					allEdgeSegments.add(SwimlaneLabelAnchoringSegmentLite(other.id, otherPts![i], otherPts![i + 1]));
				}
			}
		}
		List<SwimlaneLabelAnchoringNamedRect> foreignNodeRects = <SwimlaneLabelAnchoringNamedRect>[];
		bool labelOverlapsForeignNode(String labelId, SwimlaneRect rect) {
			SwimlaneRect buffered = SwimlaneGeometry.inflateRect(rect, 3.0);
			List<SwimlaneLabelAnchoringNamedRect> t1786_l = foreignNodeRects;
			int t1787_n = t1786_l.length;
			for (int t1788_i = 0; t1788_i < t1787_n; t1788_i++) {
				SwimlaneLabelAnchoringNamedRect t1789_e = t1786_l[t1788_i];
				String? nodeId = t1789_e.id;
				SwimlaneRect nr = t1789_e.rect;
				{
					if (nodeId! == labelId) {
						continue;
					}
					if (SwimlaneGeometry.rectsOverlap(buffered, nr)) {
						return true;
					}
				}
			}
			return false;
		}
		bool labelOverlapsAnything(String labelId, String edgeId, SwimlaneRect rect) => labelOverlapsForeignNode(labelId, rect) || labelOverlapsForeignEdge(edgeId, rect);
		List<SwimlaneLabelAnchoringNamedRect> laneGroups = <SwimlaneLabelAnchoringNamedRect>[];
		String? findContainingLane(SwimlaneRect rect) {
			List<SwimlaneLabelAnchoringNamedRect> t1790_l = laneGroups;
			int t1791_n = t1790_l.length;
			for (int t1792_i = 0; t1792_i < t1791_n; t1792_i++) {
				SwimlaneLabelAnchoringNamedRect t1793_e = t1790_l[t1792_i];
				String? id = t1793_e.id;
				SwimlaneRect laneRect = t1793_e.rect;
				{
					if (SwimlaneGeometry.rectContainsRect(laneRect, rect)) {
						return id!;
					}
				}
			}
			return null;
		}
		SwimlaneLanes laneModel = SwimlaneLanes(nodeByIdMap.values);
		List<SwimlaneNode> t1794_l = nodeByIdMap.values;
		int t1795_n = t1794_l.length;
		for (int t1796_i = 0; t1796_i < t1795_n; t1796_i++) {
			SwimlaneNode n = t1794_l[t1796_i];
			{
				if (laneModel.isLane(n.id)) {
					SwimlaneRect? t1797_p;
					if ((t1797_p = SwimlaneGeometry.rectOfNodeBounds(n)) != null) {
						laneGroups.add(SwimlaneLabelAnchoringNamedRect(n.id, t1797_p!));
					}
					continue;
				}
				SwimlaneRect? t1798_p = null;
				if ((n.isGroup || n.isEdgeLabel) || ((t1798_p = SwimlaneGeometry.rectOfNodeBounds(n)) == null)) {
					continue;
				}
				foreignNodeRects.add(SwimlaneLabelAnchoringNamedRect(n.id, t1798_p!));
			}
		}
		List<SwimlaneLabelAnchoringPlacedLabel> placedLabelRects = <SwimlaneLabelAnchoringPlacedLabel>[];
		bool overlapsPlacedLabel(String labelId, SwimlaneRect rect) => placedLabelRects.any((SwimlaneLabelAnchoringPlacedLabel placed) => (placed.labelId != labelId) && SwimlaneGeometry.rectsOverlap(rect, placed.rect));
		List<SwimlaneEdge> t1799_l = edges;
		int t1800_n = t1799_l.length;
		for (int t1801_i = 0; t1801_i < t1800_n; t1801_i++) {
			SwimlaneEdge edge = t1799_l[t1801_i];
			{
				double clamp(double value, double min, double max) => math.min(max, math.max(min, value));
				bool pointInsideRectInclusive(SwimlaneLabelAnchoringAnchor point, SwimlaneRect rect) => (((point.midX >= (rect.left - 0.001)) && (point.midX <= (rect.right + 0.001))) && (point.midY >= (rect.top - 0.001))) && (point.midY <= (rect.bottom + 0.001));
				double distanceAlongSegment(SwimlaneLabelAnchoringSegmentCandidate seg, SwimlaneLabelAnchoringAnchor anchor, SwimlanePoint endpoint) => seg.horizontal ? (anchor.midX - endpoint.x).abs() : (anchor.midY - endpoint.y).abs();
				if (edge.isLayoutOnly) {
					continue;
				}
				String? labelId = edge.labelNodeId;
				SwimlaneNode? labelNode = null;
				if (((labelId ?? "").isEmpty) || ((labelNode = nodeByIdMap.get(labelId!)) == null)) {
					continue;
				}
				List<SwimlanePoint>? pts = edge.points;
				SwimlaneLabelAnchoringAnchor anchorAtT(SwimlaneLabelAnchoringSegmentCandidate seg, double t) {
					SwimlanePoint a = pts![seg.idx];
					SwimlanePoint b = pts![seg.idx + 1];
					return SwimlaneLabelAnchoringAnchor.ofDoubleDouble(a.x + ((b.x - a.x) * t), a.y + ((b.y - a.y) * t));
				}
				if (!((pts != null) && (pts!.length >= 2))) {
					continue;
				}
				double lw = labelNode!.width ?? 0.0;
				double lh = labelNode!.height ?? 0.0;
				SwimlaneLabelAnchoringPlacement? placementForAnchor(SwimlaneLabelAnchoringAnchor anchor) {
					SwimlaneRect centeredRect = SwimlaneGeometry.rectFromCenterSize(anchor.midX, anchor.midY, lw, lh);
					String? centeredLane = null;
					if (((centeredLane = findContainingLane(centeredRect)) != null) && (centeredLane!.length > 0)) {
						return SwimlaneLabelAnchoringPlacement(centeredLane!, anchor, centeredRect);
					}
					SwimlaneLabelAnchoringNamedRect? containingLane = ListMembers.find<SwimlaneLabelAnchoringNamedRect>(laneGroups, (SwimlaneLabelAnchoringNamedRect lane) => pointInsideRectInclusive(anchor, lane.rect));
					if (containingLane == null) {
						return null;
					}
					double minX = (containingLane!.rect.left + (lw / 2.0)) + 1.0;
					double maxX = (containingLane!.rect.right - (lw / 2.0)) - 1.0;
					double minY = (containingLane!.rect.top + (lh / 2.0)) + 1.0;
					double maxY = (containingLane!.rect.bottom - (lh / 2.0)) - 1.0;
					if ((minX > maxX) || (minY > maxY)) {
						return null;
					}
					SwimlaneLabelAnchoringAnchor clampedAnchor = SwimlaneLabelAnchoringAnchor.ofDoubleDouble(clamp(anchor.midX, minX, maxX), clamp(anchor.midY, minY, maxY));
					SwimlaneRect clampedRect = SwimlaneGeometry.rectFromCenterSize(clampedAnchor.midX, clampedAnchor.midY, lw, lh);
					return pointInsideRectInclusive(anchor, clampedRect) ? (SwimlaneLabelAnchoringPlacement(containingLane!.id, clampedAnchor, clampedRect)) : null;
				}
				if ((lw <= 0.0) || (lh <= 0.0)) {
					continue;
				}
				List<SwimlaneLabelAnchoringSegmentCandidate> segments = <SwimlaneLabelAnchoringSegmentCandidate>[];
				for (int i = 0; i < (pts!.length - 1); i++) {
					SwimlanePoint a = pts![i];
					SwimlanePoint b = pts![i + 1];
					double dx = (a.x - b.x).abs();
					double dy = (a.y - b.y).abs();
					if ((dx < 0.001) && (dy < 0.001)) {
						continue;
					}
					if ((dx >= 0.001) && (dy >= 0.001)) {
						continue;
					}
					segments.add(SwimlaneLabelAnchoringSegmentCandidate(i, dx + dy, dx >= 0.001, (a.x + b.x) / 2.0, (a.y + b.y) / 2.0));
				}
				if (segments.length == 0) {
					continue;
				}
				List<SwimlaneLabelAnchoringSegmentCandidate> middleSegments = (segments.length >= 3) ? segments.where((SwimlaneLabelAnchoringSegmentCandidate s) => (s.idx > 0) && (s.idx < (segments.length - 1))).toList() : segments;
				List<SwimlaneLabelAnchoringSegmentCandidate> poolBase = (middleSegments.length > 0) ? middleSegments : segments;
				bool labelLongAxisHorizontal = lw >= lh;
				List<SwimlaneLabelAnchoringSegmentCandidate> rankSegments(List<SwimlaneLabelAnchoringSegmentCandidate> pool) {
					List<SwimlaneLabelAnchoringSegmentCandidate> ranked = List.of(pool);
					JsSort.sort<SwimlaneLabelAnchoringSegmentCandidate>(ranked, (SwimlaneLabelAnchoringSegmentCandidate a, SwimlaneLabelAnchoringSegmentCandidate b) {
						bool aLongAxis = a.horizontal == labelLongAxisHorizontal;
						bool bLongAxis = b.horizontal == labelLongAxisHorizontal;
						if (aLongAxis != bLongAxis) {
							return (aLongAxis ? (-1) : 1).toDouble();
						}
						bool aFits = a.length >= ((a.horizontal ? lw : lh) + 2.0);
						bool bFits = b.length >= ((b.horizontal ? lw : lh) + 2.0);
						if (aFits != bFits) {
							return (aFits ? (-1) : 1).toDouble();
						}
						return b.length - a.length;
					});
					return ranked;
				}
				SwimlaneLabelAnchoringSegmentCandidate firstVisibleSegment = segments[0];
				SwimlaneLabelAnchoringSegmentCandidate lastVisibleSegment = segments[segments.length - 1];
				bool labelClearsTerminalEndpoints(SwimlaneLabelAnchoringSegmentCandidate seg, SwimlaneLabelAnchoringAnchor anchor) {
					double labelHalfExtent = seg.horizontal ? (lw / 2.0) : (lh / 2.0);
					double requiredDistance = labelHalfExtent + 12.0;
					if ((identical(seg, firstVisibleSegment)) && ((distanceAlongSegment(seg, anchor, pts![seg.idx]) + 0.001) < requiredDistance)) {
						return false;
					}
					if ((identical(seg, lastVisibleSegment)) && ((distanceAlongSegment(seg, anchor, pts![seg.idx + 1]) + 0.001) < requiredDistance)) {
						return false;
					}
					return true;
				}
				(String, SwimlaneLabelAnchoringAnchor)? tryPool(List<SwimlaneLabelAnchoringSegmentCandidate> pool) {
					List<SwimlaneLabelAnchoringSegmentCandidate> t1806_l = rankSegments(pool);
					int t1807_n = t1806_l.length;
					for (int t1808_i = 0; t1808_i < t1807_n; t1808_i++) {
						SwimlaneLabelAnchoringSegmentCandidate seg = t1806_l[t1808_i];
						{
							Float64List t1809_a = SwimlaneLabelAnchoring.AlongSegmentTs;
							int t1810_o = 0;
							int t1811_n = SwimlaneLabelAnchoring.AlongSegmentTs.length;
							for (int t1812_i = 0; t1812_i < t1811_n; t1812_i++) {
								double t = t1809_a[t1810_o + t1812_i];
								{
									SwimlaneLabelAnchoringAnchor anchor = anchorAtT(seg, t);
									if (!labelClearsTerminalEndpoints(seg, anchor)) {
										continue;
									}
									SwimlaneLabelAnchoringPlacement? placement = null;
									if ((placement = placementForAnchor(anchor)) == null) {
										continue;
									}
									if (SwimlaneLabelAnchoring.labelOverlapsOwnMarker(placement!.rect, pts!)) {
										continue;
									}
									if (overlapsPlacedLabel(labelId!, placement!.rect)) {
										continue;
									}
									if (!labelOverlapsAnything(labelId!, edge.id, placement!.rect)) {
										return (placement!.laneId, placement!.anchor);
									}
								}
							}
						}
					}
					return null;
				}
				(String, SwimlaneLabelAnchoringAnchor)? findLaneContainingFallback(List<SwimlaneLabelAnchoringSegmentCandidate> pool, bool requireEndpointClearance, bool allowForeignEdgeOverlap) {
					List<SwimlaneLabelAnchoringSegmentCandidate> t1814_l = rankSegments(pool);
					int t1815_n = t1814_l.length;
					for (int t1816_i = 0; t1816_i < t1815_n; t1816_i++) {
						SwimlaneLabelAnchoringSegmentCandidate seg = t1814_l[t1816_i];
						{
							SwimlaneLabelAnchoringAnchor anchor = SwimlaneLabelAnchoringAnchor.ofDoubleDouble(seg.midX, seg.midY);
							if (requireEndpointClearance && (!labelClearsTerminalEndpoints(seg, anchor))) {
								continue;
							}
							SwimlaneLabelAnchoringPlacement? placement = placementForAnchor(anchor);
							if (((((placement != null) && (!SwimlaneLabelAnchoring.labelOverlapsOwnMarker(placement!.rect, pts!))) && (!overlapsPlacedLabel(labelId!, placement!.rect))) && (!labelOverlapsForeignNode(labelId!, placement!.rect))) && (allowForeignEdgeOverlap || (!labelOverlapsForeignEdge(edge.id, placement!.rect)))) {
								return (placement!.laneId, placement!.anchor);
							}
						}
					}
					return null;
				}
				(String, SwimlaneLabelAnchoringAnchor)? chosen = tryPool(poolBase);
				if ((chosen == null) && (poolBase.length < segments.length)) {
					chosen = tryPool(segments);
				}
				if (chosen == null) {
					chosen = findLaneContainingFallback(segments, true, false);
				}
				if (chosen == null) {
					chosen = findLaneContainingFallback(segments, false, false);
				}
				if (chosen == null) {
					chosen = findLaneContainingFallback(segments, false, true);
				}
				(String, SwimlaneLabelAnchoringAnchor)? t1817_p;
				if ((t1817_p = chosen) == null) {
					continue;
				}
				labelNode!.x = t1817_p!.$2.midX;
				labelNode!.y = t1817_p!.$2.midY;
				labelNode!.parentId = t1817_p!.$1;
				SwimlaneRect chosenRect = SwimlaneGeometry.rectFromCenterSize(t1817_p!.$2.midX, t1817_p!.$2.midY, lw, lh);
				int priorIdx = placedLabelRects.indexWhere((SwimlaneLabelAnchoringPlacedLabel placed) => placed.labelId == labelId!);
				if (priorIdx >= 0) {
					placedLabelRects[priorIdx] = SwimlaneLabelAnchoringPlacedLabel(labelId!, chosenRect);
				} else {
					placedLabelRects.add(SwimlaneLabelAnchoringPlacedLabel(labelId!, chosenRect));
				}
			}
		}
	}
}
