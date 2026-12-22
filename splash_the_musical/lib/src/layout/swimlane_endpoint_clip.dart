// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneEndpointClip {
	static const double Eps = 0.001;
	static const double InsideEps = 0.5;
	static const double CornerClearance = 4.0;

	static SwimlaneEndpointClipEndpointContext? endpointContextFor(SwimlaneEdge edge, SwimlaneNodeMap nodeByIdMap, int minPoints) {
		List<SwimlanePoint>? points = null;
		if ((edge.isLayoutOnly || ((points = edge.points) == null)) || (points!.length < minPoints)) {
			return null;
		}
		SwimlaneNode? src = (!((edge.start ?? "").isEmpty)) ? nodeByIdMap.get(edge.start!) : null;
		SwimlaneNode? dst = (!((edge.end ?? "").isEmpty)) ? nodeByIdMap.get(edge.end!) : null;
		return SwimlaneEndpointClipEndpointContext(edge, points!, (src != null) ? SwimlaneGeometry.rectOfNodeBounds(src!) : null, (dst != null) ? SwimlaneGeometry.rectOfNodeBounds(dst!) : null);
	}

	static SwimlanePoint segmentEnterPoint(SwimlanePoint outside, SwimlanePoint inside, SwimlaneRect r) {
		if (SwimlaneGeometry.sameY(outside, inside, 0.001)) {
			return SwimlanePoint((outside.x < r.left) ? r.left : r.right, outside.y);
		}
		if (SwimlaneGeometry.sameX(outside, inside, 0.001)) {
			return SwimlanePoint(outside.x, (outside.y < r.top) ? r.top : r.bottom);
		}
		return SwimlanePoint(math.min(r.right, math.max(r.left, outside.x)), math.min(r.bottom, math.max(r.top, outside.y)));
	}

	static List<SwimlanePoint> clipEndpoint(List<SwimlanePoint> points, SwimlaneRect rect, bool atStart) {
		int step = atStart ? 1 : (-1);
		int outsideIndex = atStart ? 0 : (points.length - 1);
		while (((outsideIndex >= 0) && (outsideIndex < points.length)) && SwimlaneGeometry.pointInsideRect(points[outsideIndex], rect, 0.5)) {
			outsideIndex += step;
		}
		if ((outsideIndex < 0) || (outsideIndex >= points.length)) {
			return points;
		}
		int insideIndex = outsideIndex - step;
		if ((insideIndex < 0) || (insideIndex >= points.length)) {
			return points;
		}
		SwimlanePoint entry = SwimlaneEndpointClip.segmentEnterPoint(points[outsideIndex], points[insideIndex], rect);
		if (atStart) {
			return <SwimlanePoint>[entry, ...ListMembers.getRange<SwimlanePoint>(points, outsideIndex, points.length - outsideIndex)];
		}
		return <SwimlanePoint>[...ListMembers.getRange<SwimlanePoint>(points, 0, outsideIndex + 1), entry];
	}

	static void clipEdgeEndpointsToNodeBoundaries(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap) {
		List<SwimlaneEdge> t1716_l = edges;
		int t1717_n = t1716_l.length;
		for (int t1718_i = 0; t1718_i < t1717_n; t1718_i++) {
			SwimlaneEdge edge = t1716_l[t1718_i];
			{
				SwimlaneEndpointClipEndpointContext? context = null;
				if ((context = SwimlaneEndpointClip.endpointContextFor(edge, nodeByIdMap, 2)) == null) {
					continue;
				}
				List<SwimlanePoint> next = List.of(context!.points);
				SwimlaneRect? t1720_p;
				if ((t1720_p = context!.srcRect) != null) {
					next = SwimlaneEndpointClip.clipEndpoint(next, t1720_p!, true);
				}
				SwimlaneRect? t1721_p;
				if ((t1721_p = context!.dstRect) != null) {
					next = SwimlaneEndpointClip.clipEndpoint(next, t1721_p!, false);
				}
				next = SwimlaneGeometry.simplifyPolyline(SwimlaneGeometry.orthogonalizePolyline(next));
				next = SwimlaneEndpointClip.clearStraightEndpointCornerConnections(next, context!.srcRect, context!.dstRect);
				context!.edge.points = SwimlaneGeometry.simplifyPolyline(SwimlaneGeometry.orthogonalizePolyline(next));
			}
		}
	}

	static SwimlanePoint snapEndpointToBoundary(SwimlanePoint inner, SwimlanePoint endpoint, SwimlaneRect r, bool useApproachSide) {
		if (SwimlaneGeometry.sameY(inner, endpoint, 0.001)) {
			if ((endpoint.y < (r.top - 0.001)) || (endpoint.y > (r.bottom + 0.001))) {
				return endpoint;
			}
			if (useApproachSide) {
				if (inner.x < (r.left - 0.001)) {
					return SwimlanePoint(r.left, inner.y);
				}
				if (inner.x > (r.right + 0.001)) {
					return SwimlanePoint(r.right, inner.y);
				}
			}
			bool toLeft = (endpoint.x - r.left).abs() <= (endpoint.x - r.right).abs();
			return SwimlanePoint(toLeft ? r.left : r.right, inner.y);
		}
		if (SwimlaneGeometry.sameX(inner, endpoint, 0.001)) {
			if ((endpoint.x < (r.left - 0.001)) || (endpoint.x > (r.right + 0.001))) {
				return endpoint;
			}
			if (useApproachSide) {
				if (inner.y < (r.top - 0.001)) {
					return SwimlanePoint(inner.x, r.top);
				}
				if (inner.y > (r.bottom + 0.001)) {
					return SwimlanePoint(inner.x, r.bottom);
				}
			}
			bool toTop = (endpoint.y - r.top).abs() <= (endpoint.y - r.bottom).abs();
			return SwimlanePoint(inner.x, toTop ? r.top : r.bottom);
		}
		return endpoint;
	}

	static SwimlanePoint? firstDistinctAdjacent(List<SwimlanePoint> points, int endpointIndex, int step) {
		SwimlanePoint endpoint = points[endpointIndex];
		for (int index = endpointIndex + step; (index >= 0) && (index < points.length); index += step) {
			SwimlanePoint candidate = points[index];
			if (!SwimlaneGeometry.samePoint(candidate, endpoint, 0.001)) {
				return candidate;
			}
		}
		int fallback = endpointIndex + step;
		return ((fallback >= 0) && (fallback < points.length)) ? points[fallback] : null;
	}

	static SwimlaneEndpointClipRange cornerClearanceRange(double min, double max) {
		double lo = min + 4.0;
		double hi = max - 4.0;
		return (lo <= hi) ? (SwimlaneEndpointClipRange.ofDoubleDouble(lo, hi)) : (SwimlaneEndpointClipRange.ofDoubleDouble((min + max) / 2.0, (min + max) / 2.0));
	}

	static double clampToCornerClearance(double value, double min, double max) {
		SwimlaneEndpointClipRange range = SwimlaneEndpointClip.cornerClearanceRange(min, max);
		return math.min(range.hi, math.max(range.lo, value));
	}

	static SwimlaneEndpointClipRange? intersectRanges(List<SwimlaneEndpointClipRange> ranges) {
		double lo = double.negativeInfinity;
		double hi = double.infinity;
		List<SwimlaneEndpointClipRange> t1722_l = ranges;
		int t1723_n = t1722_l.length;
		for (int t1724_i = 0; t1724_i < t1723_n; t1724_i++) {
			SwimlaneEndpointClipRange range = t1722_l[t1724_i];
			{
				lo = math.max(lo, range.lo);
			}
		}
		List<SwimlaneEndpointClipRange> t1725_l = ranges;
		int t1726_n = t1725_l.length;
		for (int t1727_i = 0; t1727_i < t1726_n; t1727_i++) {
			SwimlaneEndpointClipRange range = t1725_l[t1727_i];
			{
				hi = math.min(hi, range.hi);
			}
		}
		if (lo > hi) {
			return null;
		}
		return SwimlaneEndpointClipRange.ofDoubleDouble(lo, hi);
	}

	static SwimlaneEndpointClipRange clearanceRangeForSide(SwimlaneRect r, int side) {
		return SwimlaneGeometry.isHorizontalSide(side) ? SwimlaneEndpointClip.cornerClearanceRange(r.top, r.bottom) : SwimlaneEndpointClip.cornerClearanceRange(r.left, r.right);
	}

	static int? terminalSideForSegment(SwimlanePoint endpoint, SwimlanePoint adjacent, SwimlaneRect r) {
		bool yWithin = (endpoint.y >= (r.top - 0.001)) && (endpoint.y <= (r.bottom + 0.001));
		bool xWithin = (endpoint.x >= (r.left - 0.001)) && (endpoint.x <= (r.right + 0.001));
		if (SwimlaneGeometry.sameY(endpoint, adjacent, 0.001) && yWithin) {
			if ((endpoint.x - r.left).abs() < 0.001) {
				return 2;
			}
			if ((endpoint.x - r.right).abs() < 0.001) {
				return 3;
			}
		}
		if (SwimlaneGeometry.sameX(endpoint, adjacent, 0.001) && xWithin) {
			if ((endpoint.y - r.top).abs() < 0.001) {
				return 0;
			}
			if ((endpoint.y - r.bottom).abs() < 0.001) {
				return 1;
			}
		}
		return null;
	}

	static SwimlaneEndpointClipRange? straightClearanceRange(SwimlanePoint start, SwimlanePoint end, SwimlaneRect? srcRect, SwimlaneRect? dstRect, bool horizontal) {
		List<SwimlaneEndpointClipRange> ranges = <SwimlaneEndpointClipRange>[];
		int? srcSide = (srcRect != null) ? SwimlaneEndpointClip.terminalSideForSegment(start, end, srcRect!) : null;
		int? dstSide = (dstRect != null) ? SwimlaneEndpointClip.terminalSideForSegment(end, start, dstRect!) : null;
		if (((srcRect != null) && (srcSide != null)) && (SwimlaneGeometry.isHorizontalSide(srcSide!) == horizontal)) {
			ranges.add(SwimlaneEndpointClip.clearanceRangeForSide(srcRect!, srcSide!));
		}
		if (((dstRect != null) && (dstSide != null)) && (SwimlaneGeometry.isHorizontalSide(dstSide!) == horizontal)) {
			ranges.add(SwimlaneEndpointClip.clearanceRangeForSide(dstRect!, dstSide!));
		}
		return (ranges.length > 0) ? SwimlaneEndpointClip.intersectRanges(ranges) : null;
	}

	static List<SwimlanePoint>? clearStraightEndpointCornerAxis(SwimlanePoint start, SwimlanePoint end, SwimlaneRect? srcRect, SwimlaneRect? dstRect, bool horizontal) {
		SwimlaneEndpointClipRange? t1728_p;
		if ((t1728_p = SwimlaneEndpointClip.straightClearanceRange(start, end, srcRect, dstRect, horizontal)) == null) {
			return null;
		}
		double current = horizontal ? start.y : start.x;
		double next = math.min(t1728_p!.hi, math.max(t1728_p!.lo, current));
		if ((next - current).abs() < 0.001) {
			return null;
		}
		return horizontal ? (<SwimlanePoint>[SwimlanePoint(start.x, next), SwimlanePoint(end.x, next)]) : (<SwimlanePoint>[SwimlanePoint(next, start.y), SwimlanePoint(next, end.y)]);
	}

	static List<SwimlanePoint> clearStraightEndpointCornerConnections(List<SwimlanePoint> points, SwimlaneRect? srcRect, SwimlaneRect? dstRect) {
		if (points.length != 2) {
			return points;
		}
		SwimlanePoint start = points[0];
		SwimlanePoint end = points[1];
		if (SwimlaneGeometry.sameY(start, end, 0.001)) {
			return SwimlaneEndpointClip.clearStraightEndpointCornerAxis(start, end, srcRect, dstRect, true) ?? points;
		}
		if (SwimlaneGeometry.sameX(start, end, 0.001)) {
			return SwimlaneEndpointClip.clearStraightEndpointCornerAxis(start, end, srcRect, dstRect, false) ?? points;
		}
		return points;
	}

	static SwimlanePoint cornerClearedEndpoint(SwimlanePoint endpoint, SwimlaneRect r, int side) {
		return SwimlaneGeometry.isHorizontalSide(side) ? (SwimlanePoint(endpoint.x, SwimlaneEndpointClip.clampToCornerClearance(endpoint.y, r.top, r.bottom))) : (SwimlanePoint(SwimlaneEndpointClip.clampToCornerClearance(endpoint.x, r.left, r.right), endpoint.y));
	}

	static List<SwimlanePoint> moveCollinearEndpointRun(List<SwimlanePoint> points, int endpointIndex, int step, SwimlanePoint endpoint, SwimlanePoint adjusted, bool horizontalTerminal) {
		List<SwimlanePoint> next = points.map((SwimlanePoint point) => point.copy()).toList();
		for (int index = endpointIndex; (index >= 0) && (index < points.length); index += step) {
			SwimlanePoint point = points[index];
			if (horizontalTerminal && (!SwimlaneGeometry.sameY(point, endpoint, 0.001))) {
				break;
			}
			if ((!horizontalTerminal) && (!SwimlaneGeometry.sameX(point, endpoint, 0.001))) {
				break;
			}
			if (horizontalTerminal) {
				next[index].y = adjusted.y;
			} else {
				next[index].x = adjusted.x;
			}
		}
		return next;
	}

	static List<SwimlanePoint> clearEndpointCornerConnection(List<SwimlanePoint> points, SwimlaneRect r, bool atStart) {
		if (points.length < 2) {
			return points;
		}
		int endpointIndex = atStart ? 0 : (points.length - 1);
		int step = atStart ? 1 : (-1);
		SwimlanePoint endpoint = points[endpointIndex];
		SwimlanePoint? adjacent = null;
		if ((adjacent = SwimlaneEndpointClip.firstDistinctAdjacent(points, endpointIndex, step)) == null) {
			return points;
		}
		int? t1730_p;
		if ((t1730_p = SwimlaneEndpointClip.terminalSideForSegment(endpoint, adjacent!, r)) == null) {
			return points;
		}
		bool horizontalTerminal = SwimlaneGeometry.isHorizontalSide(t1730_p!);
		SwimlanePoint adjusted = SwimlaneEndpointClip.cornerClearedEndpoint(endpoint, r, t1730_p!);
		if (SwimlaneGeometry.samePoint(endpoint, adjusted, 0.001)) {
			return points;
		}
		return SwimlaneEndpointClip.moveCollinearEndpointRun(points, endpointIndex, step, endpoint, adjusted, horizontalTerminal);
	}

	static int? borderSideForSegment(SwimlanePoint a, SwimlanePoint b, SwimlaneRect r) {
		bool xWithin = (math.min(a.x, b.x) >= (r.left - 0.001)) && (math.max(a.x, b.x) <= (r.right + 0.001));
		bool yWithin = (math.min(a.y, b.y) >= (r.top - 0.001)) && (math.max(a.y, b.y) <= (r.bottom + 0.001));
		if ((((a.y - r.top).abs() < 0.001) && ((b.y - r.top).abs() < 0.001)) && xWithin) {
			return 0;
		}
		if ((((a.y - r.bottom).abs() < 0.001) && ((b.y - r.bottom).abs() < 0.001)) && xWithin) {
			return 1;
		}
		if ((((a.x - r.left).abs() < 0.001) && ((b.x - r.left).abs() < 0.001)) && yWithin) {
			return 2;
		}
		if ((((a.x - r.right).abs() < 0.001) && ((b.x - r.right).abs() < 0.001)) && yWithin) {
			return 3;
		}
		return null;
	}

	static bool leavesOutward(int side, SwimlanePoint from, SwimlanePoint to, SwimlaneRect r) {
		return (side == 0) ? (SwimlaneGeometry.sameX(from, to, 0.001) && (to.y < (r.top - 0.001))) : ((side == 1) ? (SwimlaneGeometry.sameX(from, to, 0.001) && (to.y > (r.bottom + 0.001))) : ((side == 2) ? (SwimlaneGeometry.sameY(from, to, 0.001) && (to.x < (r.left - 0.001))) : (SwimlaneGeometry.sameY(from, to, 0.001) && (to.x > (r.right + 0.001)))));
	}

	static List<SwimlanePoint> collapseOwnBorderStub(List<SwimlanePoint> points, SwimlaneRect r, bool atStart) {
		if (points.length < 3) {
			return points;
		}
		if (atStart) {
			int? startSide = SwimlaneEndpointClip.borderSideForSegment(points[0], points[1], r);
			if ((startSide != null) && SwimlaneEndpointClip.leavesOutward(startSide!, points[1], points[2], r)) {
				return ListMembers.getRange<SwimlanePoint>(points, 1, points.length - 1);
			}
			return points;
		}
		int last = points.length - 1;
		int? side = SwimlaneEndpointClip.borderSideForSegment(points[last - 1], points[last], r);
		if ((side != null) && SwimlaneEndpointClip.leavesOutward(side!, points[last - 1], points[last - 2], r)) {
			return ListMembers.getRange<SwimlanePoint>(points, 0, last);
		}
		return points;
	}

	static List<SwimlanePoint> snapAndCollapseEndpoints(List<SwimlanePoint> points, SwimlaneRect? srcRect, SwimlaneRect? dstRect) {
		List<SwimlanePoint> next = points;
		if (srcRect != null) {
			SwimlanePoint? adjacent = null;
			if ((adjacent = SwimlaneEndpointClip.firstDistinctAdjacent(next, 0, 1)) != null) {
				SwimlanePoint snapped = SwimlaneEndpointClip.snapEndpointToBoundary(adjacent!, next[0], srcRect!, false);
				if (!(identical(snapped, next[0]))) {
					next = <SwimlanePoint>[snapped, ...ListMembers.getRange<SwimlanePoint>(next, 1, next.length - 1)];
				}
			}
			next = SwimlaneEndpointClip.collapseOwnBorderStub(next, srcRect!, true);
		}
		if (dstRect != null) {
			int last = next.length - 1;
			SwimlanePoint? adjacent = null;
			if ((adjacent = SwimlaneEndpointClip.firstDistinctAdjacent(next, last, -1)) != null) {
				SwimlanePoint snapped = SwimlaneEndpointClip.snapEndpointToBoundary(adjacent!, next[last], dstRect!, true);
				if (!(identical(snapped, next[last]))) {
					next = <SwimlanePoint>[...ListMembers.getRange<SwimlanePoint>(next, 0, last), snapped];
				}
			}
			next = SwimlaneEndpointClip.collapseOwnBorderStub(next, dstRect!, false);
		}
		List<SwimlanePoint> straightCleared = SwimlaneEndpointClip.clearStraightEndpointCornerConnections(next, srcRect, dstRect);
		if ((!(identical(straightCleared, next))) || (next.length == 2)) {
			return straightCleared;
		}
		if (srcRect != null) {
			next = SwimlaneEndpointClip.clearEndpointCornerConnection(next, srcRect!, true);
		}
		if (dstRect != null) {
			next = SwimlaneEndpointClip.clearEndpointCornerConnection(next, dstRect!, false);
		}
		return next;
	}

	static void prepareEdgeEndpointsForRenderer(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap) {
		List<SwimlaneEdge> t1733_l = edges;
		int t1734_n = t1733_l.length;
		for (int t1735_i = 0; t1735_i < t1734_n; t1735_i++) {
			SwimlaneEdge edge = t1733_l[t1735_i];
			{
				SwimlaneEndpointClipEndpointContext? context = null;
				if ((context = SwimlaneEndpointClip.endpointContextFor(edge, nodeByIdMap, 2)) == null) {
					continue;
				}
				List<SwimlanePoint> input = SwimlaneGeometry.dedupeConsecutivePoints(context!.points, 0.001);
				List<SwimlanePoint> newPts = SwimlaneEndpointClip.snapAndCollapseEndpoints(input, context!.srcRect, context!.dstRect);
				if (newPts.length < 3) {
					context!.edge.points = newPts;
					continue;
				}
				List<SwimlanePoint> duplicated = <SwimlanePoint>[newPts[0], newPts[0].copy()];
				listAddRange(duplicated, ListMembers.getRange<SwimlanePoint>(newPts, 1, newPts.length - 2));
				duplicated.add(newPts[newPts.length - 1]);
				duplicated.add(newPts[newPts.length - 1].copy());
				context!.edge.points = duplicated;
			}
		}
	}
}
