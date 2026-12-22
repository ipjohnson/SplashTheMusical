// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneGeometry {
	static const double Epsilon = 0.001;

	static bool isHorizontalSide(int side) {
		return (side == 2) || (side == 3);
	}

	static double sign(double value) {
		return (value > 0.0) ? 1.0 : ((value < 0.0) ? (-1.0) : value);
	}

	static String toFixed(double value, int digits) {
		return JsNumber.toFixed(value, digits);
	}

	static (double, double, SwimlaneRect)? measuredNodeRect(SwimlaneNode node) {
		double cx = node.x ?? 0.0;
		double cy = node.y ?? 0.0;
		double width = node.width ?? 0.0;
		double height = node.height ?? 0.0;
		return ((width > 0.0) && (height > 0.0)) ? (cx, cy, SwimlaneGeometry.rectFromCenterSize(cx, cy, width, height)) : null;
	}

	static SwimlaneNodeBounds? nodeBoundsInfoFor(SwimlaneNode node) {
		(double, double, SwimlaneRect)? t1737_p = null;
		if (node.isGroup || ((t1737_p = SwimlaneGeometry.measuredNodeRect(node)) == null)) {
			return null;
		}
		return SwimlaneNodeBounds(node.id, t1737_p!.$1, t1737_p!.$2, t1737_p!.$3);
	}

	static bool samePoint(SwimlanePoint a, SwimlanePoint b, double epsilon) {
		return ((a.x - b.x).abs() < epsilon) && ((a.y - b.y).abs() < epsilon);
	}

	static bool sameX(SwimlanePoint a, SwimlanePoint b, double epsilon) {
		return (a.x - b.x).abs() < epsilon;
	}

	static bool sameY(SwimlanePoint a, SwimlanePoint b, double epsilon) {
		return (a.y - b.y).abs() < epsilon;
	}

	static bool isHorizontalSegment(SwimlanePoint a, SwimlanePoint b, double epsilon) {
		return SwimlaneGeometry.sameY(a, b, epsilon) && ((a.x - b.x).abs() > epsilon);
	}

	static bool isVerticalSegment(SwimlanePoint a, SwimlanePoint b, double epsilon) {
		return SwimlaneGeometry.sameX(a, b, epsilon) && ((a.y - b.y).abs() > epsilon);
	}

	static double overlapLength(double a1, double a2, double b1, double b2) {
		return math.max(0.0, math.min(math.max(a1, a2), math.max(b1, b2)) - math.max(math.min(a1, a2), math.min(b1, b2)));
	}

	static double sameAxisSegmentOverlapLength(SwimlaneSegment a, SwimlaneSegment b, double epsilon) {
		if ((a.horizontal && b.horizontal) && SwimlaneGeometry.sameY(a.a, b.a, epsilon)) {
			return SwimlaneGeometry.overlapLength(a.a.x, a.b.x, b.a.x, b.b.x);
		}
		if ((a.vertical && b.vertical) && SwimlaneGeometry.sameX(a.a, b.a, epsilon)) {
			return SwimlaneGeometry.overlapLength(a.a.y, a.b.y, b.a.y, b.b.y);
		}
		return 0.0;
	}

	static List<SwimlaneSegment> orthogonalSegmentsForPoints(List<SwimlanePoint> points, double epsilon) {
		int t1738_c = math.max(0, points.length - 1);
		List<SwimlaneSegment> result = <SwimlaneSegment>[];
		for (int i = 0; i < (points.length - 1); i++) {
			SwimlanePoint a = points[i];
			SwimlanePoint b = points[i + 1];
			bool horizontal = SwimlaneGeometry.isHorizontalSegment(a, b, epsilon);
			bool vertical = SwimlaneGeometry.isVerticalSegment(a, b, epsilon);
			if (horizontal || vertical) {
				result.add(SwimlaneSegment.ofIntSwimlanePointSwimlanePointBoolBool(i, a, b, horizontal, vertical));
			}
		}
		return result;
	}

	static int countOrthogonalBends(List<SwimlanePoint> points, double epsilon) {
		int bends = 0;
		bool? previousHorizontal = null;
		for (int i = 0; i < (points.length - 1); i++) {
			bool horizontal = SwimlaneGeometry.isHorizontalSegment(points[i], points[i + 1], epsilon);
			if ((!horizontal) && (!SwimlaneGeometry.isVerticalSegment(points[i], points[i + 1], epsilon))) {
				continue;
			}
			bool? t1739_p;
			if (((t1739_p = previousHorizontal) != null) && (t1739_p! != horizontal)) {
				bends++;
			}
			previousHorizontal = horizontal;
		}
		return bends;
	}

	static SwimlaneRouteShape routeShape(List<SwimlanePoint> points) {
		List<SwimlaneSegment> segments = SwimlaneGeometry.orthogonalSegmentsForPoints(SwimlaneGeometry.dedupeConsecutivePoints(points, 0.001), 0.001);
		return SwimlaneRouteShape(segments, SwimlaneGeometry.bendPoints(segments));
	}

	static List<SwimlanePoint> bendPoints(List<SwimlaneSegment> segments) {
		List<SwimlanePoint> result = <SwimlanePoint>[];
		for (int i = 1; i < segments.length; i++) {
			if (segments[i - 1].horizontal != segments[i].horizontal) {
				result.add(segments[i].a);
			}
		}
		return result;
	}

	static bool distanceToSegmentIsBelow(SwimlanePoint p, SwimlaneSegment segment, double tolerance) {
		double dx = math.max(math.max(math.min(segment.a.x, segment.b.x) - p.x, 0.0), p.x - math.max(segment.a.x, segment.b.x));
		double dy = math.max(math.max(math.min(segment.a.y, segment.b.y) - p.y, 0.0), p.y - math.max(segment.a.y, segment.b.y));
		return ((dx < tolerance) && (dy < tolerance)) && (JsMath.hypot(dx, dy) < tolerance);
	}

	static bool routesTouchAtBendIReadOnlyListIReadOnlyListDouble(List<SwimlanePoint> first, List<SwimlanePoint> second, double tolerance) {
		return SwimlaneGeometry.routesTouchAtBendSwimlaneRouteShapeSwimlaneRouteShapeDouble(SwimlaneGeometry.routeShape(first), SwimlaneGeometry.routeShape(second), tolerance);
	}

	static bool routesTouchAtBendSwimlaneRouteShapeSwimlaneRouteShapeDouble(SwimlaneRouteShape first, SwimlaneRouteShape second, double tolerance) {
		bool touches(SwimlaneRouteShape bendsOf, SwimlaneRouteShape path, double tolerance) {
			List<SwimlanePoint> t1740_l = bendsOf.bends;
			int t1741_n = t1740_l.length;
			for (int t1742_i = 0; t1742_i < t1741_n; t1742_i++) {
				SwimlanePoint bend = t1740_l[t1742_i];
				{
					List<SwimlaneSegment> t1743_l = path.segments;
					int t1744_n = t1743_l.length;
					for (int t1745_i = 0; t1745_i < t1744_n; t1745_i++) {
						SwimlaneSegment segment = t1743_l[t1745_i];
						{
							if (SwimlaneGeometry.distanceToSegmentIsBelow(bend, segment, tolerance)) {
								return true;
							}
						}
					}
				}
			}
			return false;
		}
		return touches(first, second, tolerance) || touches(second, first, tolerance);
	}

	static bool hasNoConsecutiveRepeats(List<SwimlanePoint> points, double epsilon) {
		for (int i = 1; i < points.length; i++) {
			if (SwimlaneGeometry.samePoint(points[i - 1], points[i], epsilon)) {
				return false;
			}
		}
		return true;
	}

	static List<SwimlanePoint> dedupeConsecutivePoints(List<SwimlanePoint> points, double epsilon) {
		List<SwimlanePoint> result = <SwimlanePoint>[];
		List<SwimlanePoint> t1746_l = points;
		int t1747_n = t1746_l.length;
		for (int t1748_i = 0; t1748_i < t1747_n; t1748_i++) {
			SwimlanePoint point = t1746_l[t1748_i];
			{
				if ((result.length == 0) || (!SwimlaneGeometry.samePoint(result[result.length - 1], point, epsilon))) {
					result.add(point.copy());
				}
			}
		}
		return result;
	}

	static SwimlaneThreeSegmentRoute? classifyThreeSegmentRoute(List<SwimlanePoint>? points, double epsilon) {
		if (!((points != null) && (points!.length == 4))) {
			return null;
		}
		SwimlanePoint? p0 = points![0];
		SwimlanePoint? p1 = points![1];
		SwimlanePoint? p2 = points![2];
		SwimlanePoint? p3 = points![3];
		if ((SwimlaneGeometry.isHorizontalSegment(p0!, p1!, epsilon) && SwimlaneGeometry.isVerticalSegment(p1!, p2!, epsilon)) && SwimlaneGeometry.isHorizontalSegment(p2!, p3!, epsilon)) {
			return SwimlaneThreeSegmentRoute(true, p0!, p1!, p2!, p3!);
		}
		return ((SwimlaneGeometry.isVerticalSegment(p0!, p1!, epsilon) && SwimlaneGeometry.isHorizontalSegment(p1!, p2!, epsilon)) && SwimlaneGeometry.isVerticalSegment(p2!, p3!, epsilon)) ? (SwimlaneThreeSegmentRoute(false, p0!, p1!, p2!, p3!)) : null;
	}

	static bool segmentBoundsOverlapRect(SwimlanePoint a, SwimlanePoint b, SwimlaneRect rect, double buffer) {
		double segMinX = math.min(a.x, b.x);
		double segMaxX = math.max(a.x, b.x);
		double segMinY = math.min(a.y, b.y);
		double segMaxY = math.max(a.y, b.y);
		return (((segMaxX > (rect.left - buffer)) && (segMinX < (rect.right + buffer))) && (segMaxY > (rect.top - buffer))) && (segMinY < (rect.bottom + buffer));
	}

	static bool pointInsideRect(SwimlanePoint point, SwimlaneRect rect, double buffer) {
		return (((point.x > (rect.left + buffer)) && (point.x < (rect.right - buffer))) && (point.y > (rect.top + buffer))) && (point.y < (rect.bottom - buffer));
	}

	static bool rectContainsRect(SwimlaneRect outer, SwimlaneRect inner) {
		return (((outer.left <= inner.left) && (outer.right >= inner.right)) && (outer.top <= inner.top)) && (outer.bottom >= inner.bottom);
	}

	static bool rectsOverlap(SwimlaneRect a, SwimlaneRect b) {
		return (((a.left < b.right) && (a.right > b.left)) && (a.top < b.bottom)) && (a.bottom > b.top);
	}

	static SwimlaneRect inflateRect(SwimlaneRect rect, double margin) {
		return SwimlaneRect.ofDoubleDoubleDoubleDouble(rect.left - margin, rect.right + margin, rect.top - margin, rect.bottom + margin);
	}

	static SwimlaneRect rectFromCenterSize(double cx, double cy, double width, double height) {
		return SwimlaneRect.ofDoubleDoubleDoubleDouble(cx - (width / 2.0), cx + (width / 2.0), cy - (height / 2.0), cy + (height / 2.0));
	}

	static SwimlaneRect? rectOfNodeBounds(SwimlaneNode node) {
		(double, double, SwimlaneRect)? measured = SwimlaneGeometry.measuredNodeRect(node);
		return (measured == null) ? null : measured!.$3;
	}

	static SwimlanePoint portForRectSide(SwimlaneNodeBounds node, int side) {
		return (side == 0) ? (SwimlanePoint(node.cx, node.rect.top)) : ((side == 1) ? (SwimlanePoint(node.cx, node.rect.bottom)) : ((side == 2) ? (SwimlanePoint(node.rect.left, node.cy)) : (SwimlanePoint(node.rect.right, node.cy))));
	}

	static List<SwimlanePoint>? buildOrthogonalPortPath(SwimlanePoint src, int srcSide, SwimlanePoint dst, int dstSide, double anchor, double epsilon) {
		bool srcH = SwimlaneGeometry.isHorizontalSide(srcSide);
		bool dstH = SwimlaneGeometry.isHorizontalSide(dstSide);
		if (srcH && dstH) {
			bool opposingDir = (((srcSide == 3) && (dstSide == 2)) && (src.x < dst.x)) || (((srcSide == 2) && (dstSide == 3)) && (src.x > dst.x));
			if (opposingDir) {
				if (SwimlaneGeometry.sameY(src, dst, epsilon)) {
					return <SwimlanePoint>[src, dst];
				}
				double midX = (src.x + dst.x) / 2.0;
				return <SwimlanePoint>[src, SwimlanePoint(midX, src.y), SwimlanePoint(midX, dst.y), dst];
			}
			if (srcSide == dstSide) {
				if (SwimlaneGeometry.sameY(src, dst, epsilon)) {
					return null;
				}
				double intX = (srcSide == 2) ? (math.min(src.x, dst.x) - anchor) : (math.max(src.x, dst.x) + anchor);
				return <SwimlanePoint>[src, SwimlanePoint(intX, src.y), SwimlanePoint(intX, dst.y), dst];
			}
			return null;
		}
		if ((!srcH) && (!dstH)) {
			if (srcSide == dstSide) {
				if (SwimlaneGeometry.sameX(src, dst, epsilon)) {
					return null;
				}
				double intY = (srcSide == 0) ? (math.min(src.y, dst.y) - anchor) : (math.max(src.y, dst.y) + anchor);
				return <SwimlanePoint>[src, SwimlanePoint(src.x, intY), SwimlanePoint(dst.x, intY), dst];
			}
			bool sameDir = (((srcSide == 1) && (dstSide == 0)) && (src.y < dst.y)) || (((srcSide == 0) && (dstSide == 1)) && (src.y > dst.y));
			if (!sameDir) {
				return null;
			}
			if (SwimlaneGeometry.sameX(src, dst, epsilon)) {
				return <SwimlanePoint>[src, dst];
			}
			double midY = (src.y + dst.y) / 2.0;
			return <SwimlanePoint>[src, SwimlanePoint(src.x, midY), SwimlanePoint(dst.x, midY), dst];
		}
		if (srcH && (!dstH)) {
			bool sameDirSrc = ((srcSide == 3) && (dst.x > src.x)) || ((srcSide == 2) && (dst.x < src.x));
			bool sameDirDst = ((dstSide == 0) && (src.y < dst.y)) || ((dstSide == 1) && (src.y > dst.y));
			return (sameDirSrc && sameDirDst) ? (<SwimlanePoint>[src, SwimlanePoint(dst.x, src.y), dst]) : null;
		}
		bool verticalSrc = ((srcSide == 1) && (dst.y > src.y)) || ((srcSide == 0) && (dst.y < src.y));
		bool horizontalDst = ((dstSide == 2) && (src.x < dst.x)) || ((dstSide == 3) && (src.x > dst.x));
		return (verticalSrc && horizontalDst) ? (<SwimlanePoint>[src, SwimlanePoint(src.x, dst.y), dst]) : null;
	}

	static List<SwimlanePoint> buildSameSideTrackPath(SwimlanePoint src, int side, SwimlanePoint dst, double track) {
		return SwimlaneGeometry.isHorizontalSide(side) ? (<SwimlanePoint>[src, SwimlanePoint(track, src.y), SwimlanePoint(track, dst.y), dst]) : (<SwimlanePoint>[src, SwimlanePoint(src.x, track), SwimlanePoint(dst.x, track), dst]);
	}

	static (Map<String, SwimlaneNodeBounds>, List<SwimlaneRectEntry>) collectRealNodeBounds(List<SwimlaneNode> nodes) {
		Map<String, SwimlaneNodeBounds> nodeInfoById = <String, SwimlaneNodeBounds>{};
		List<SwimlaneRectEntry> realNodeRects = <SwimlaneRectEntry>[];
		List<SwimlaneNode> t1750_l = nodes;
		int t1751_n = t1750_l.length;
		for (int t1752_i = 0; t1752_i < t1751_n; t1752_i++) {
			SwimlaneNode node = t1750_l[t1752_i];
			{
				SwimlaneNodeBounds? info = null;
				if (node.isEdgeLabel || ((info = SwimlaneGeometry.nodeBoundsInfoFor(node)) == null)) {
					continue;
				}
				nodeInfoById[info!.id] = info!;
				realNodeRects.add(SwimlaneRectEntry(info!.id, info!.rect));
			}
		}
		return (nodeInfoById, realNodeRects);
	}

	static (List<SwimlaneRectEntry>, List<SwimlaneRectEntry>) collectNodeRectEntries(List<SwimlaneNode> nodes) {
		List<SwimlaneRectEntry> realNodeRects = <SwimlaneRectEntry>[];
		List<SwimlaneRectEntry> labelNodeRects = <SwimlaneRectEntry>[];
		List<SwimlaneNode> t1754_l = nodes;
		int t1755_n = t1754_l.length;
		for (int t1756_i = 0; t1756_i < t1755_n; t1756_i++) {
			SwimlaneNode node = t1754_l[t1756_i];
			{
				SwimlaneNodeBounds? info = null;
				if ((info = SwimlaneGeometry.nodeBoundsInfoFor(node)) == null) {
					continue;
				}
				(node.isEdgeLabel ? labelNodeRects : realNodeRects).add(SwimlaneRectEntry(info!.id, info!.rect));
			}
		}
		return (realNodeRects, labelNodeRects);
	}

	static List<SwimlaneLayoutNodeRect> collectLayoutNodeRects(List<SwimlaneNode> nodes, bool includeEdgeLabels) {
		List<SwimlaneLayoutNodeRect> result = <SwimlaneLayoutNodeRect>[];
		List<SwimlaneNode> t1758_l = nodes;
		int t1759_n = t1758_l.length;
		for (int t1760_i = 0; t1760_i < t1759_n; t1760_i++) {
			SwimlaneNode node = t1758_l[t1760_i];
			{
				if (node.isGroup || ((!includeEdgeLabels) && node.isEdgeLabel)) {
					continue;
				}
				result.add(SwimlaneLayoutNodeRect(node.id, SwimlaneGeometry.rectFromCenterSize(node.x ?? 0.0, node.y ?? 0.0, node.width ?? 0.0, node.height ?? 0.0)));
			}
		}
		return result;
	}

	static SwimlaneNodePair? getNodePairGeometry(SwimlaneEdge edge, Map<String, SwimlaneNodeBounds> nodeInfoById, double epsilon) {
		List<SwimlaneNodeBounds?> srcInfo = List<SwimlaneNodeBounds?>.filled(1, null);
		List<SwimlaneNodeBounds?> dstInfo = List<SwimlaneNodeBounds?>.filled(1, null);
		if (((((edge.start ?? "").isEmpty) || ((edge.end ?? "").isEmpty)) || (!(dictionaryTryGetValue<String, SwimlaneNodeBounds>(nodeInfoById, edge.start!, srcInfo, null)))) || (!(dictionaryTryGetValue<String, SwimlaneNodeBounds>(nodeInfoById, edge.end!, dstInfo, null)))) {
			return null;
		}
		return SwimlaneNodePair(edge.start!, edge.end!, srcInfo[0]!, dstInfo[0]!, (srcInfo[0]!.cx - dstInfo[0]!.cx).abs() < epsilon, (srcInfo[0]!.cy - dstInfo[0]!.cy).abs() < epsilon);
	}

	static bool includes(List<String> ids, String id) {
		for (int i = 0; i < ids.length; i++) {
			if (ids[i] == id) {
				return true;
			}
		}
		return false;
	}

	static bool segmentHitsAnyRect(SwimlanePoint a, SwimlanePoint b, List<SwimlaneRectEntry> rects, List<String>? excludeIds, double shrink) {
		List<SwimlaneRectEntry> t1761_l = rects;
		int t1762_n = t1761_l.length;
		for (int t1763_i = 0; t1763_i < t1762_n; t1763_i++) {
			SwimlaneRectEntry entry = t1761_l[t1763_i];
			{
				if ((excludeIds != null) && SwimlaneGeometry.includes(excludeIds!, entry.id)) {
					continue;
				}
				if (SwimlaneGeometry.segmentBoundsOverlapRect(a, b, entry.rect, -shrink)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool orthogonalSegmentsCross(SwimlanePoint a1, SwimlanePoint b1, SwimlanePoint a2, SwimlanePoint b2, double epsilon, double endpointTolerance) {
		bool s1H = SwimlaneGeometry.sameY(a1, b1, epsilon);
		bool s1V = SwimlaneGeometry.sameX(a1, b1, epsilon);
		bool s2H = SwimlaneGeometry.sameY(a2, b2, epsilon);
		bool s2V = SwimlaneGeometry.sameX(a2, b2, epsilon);
		if ((s1H && s2H) || (s1V && s2V)) {
			return false;
		}
		if ((!(s1H || s1V)) || (!(s2H || s2V))) {
			return false;
		}
		(SwimlanePoint, SwimlanePoint) t1764_t = s1H ? (a1, b1) : (a2, b2);
		SwimlanePoint? ha = t1764_t.$1;
		SwimlanePoint? hb = t1764_t.$2;
		(SwimlanePoint, SwimlanePoint) t1765_t = s1V ? (a1, b1) : (a2, b2);
		SwimlanePoint? va = t1765_t.$1;
		SwimlanePoint? vb = t1765_t.$2;
		double hY = ha!.y;
		double hX1 = math.min(ha!.x, hb!.x);
		double hX2 = math.max(ha!.x, hb!.x);
		double vX = va!.x;
		double vY1 = math.min(va!.y, vb!.y);
		double vY2 = math.max(va!.y, vb!.y);
		if ((((vX < hX1) || (vX > hX2)) || (hY < vY1)) || (hY > vY2)) {
			return false;
		}
		bool matchesHorizEndpoint = (((vX - ha!.x).abs() < endpointTolerance) && ((hY - ha!.y).abs() < endpointTolerance)) || (((vX - hb!.x).abs() < endpointTolerance) && ((hY - hb!.y).abs() < endpointTolerance));
		bool matchesVertEndpoint = (((vX - va!.x).abs() < endpointTolerance) && ((hY - va!.y).abs() < endpointTolerance)) || (((vX - vb!.x).abs() < endpointTolerance) && ((hY - vb!.y).abs() < endpointTolerance));
		return !(matchesHorizEndpoint && matchesVertEndpoint);
	}

	static bool sameAxisSegmentsOverlap(SwimlanePoint a1, SwimlanePoint b1, SwimlanePoint a2, SwimlanePoint b2, double epsilon) {
		bool s1H = SwimlaneGeometry.sameY(a1, b1, epsilon);
		bool s1V = SwimlaneGeometry.sameX(a1, b1, epsilon);
		bool s2H = SwimlaneGeometry.sameY(a2, b2, epsilon);
		bool s2V = SwimlaneGeometry.sameX(a2, b2, epsilon);
		if ((s1V && s2V) && SwimlaneGeometry.sameX(a1, a2, epsilon)) {
			return SwimlaneGeometry.overlapLength(a1.y, b1.y, a2.y, b2.y) > epsilon;
		}
		if ((s1H && s2H) && SwimlaneGeometry.sameY(a1, a2, epsilon)) {
			return SwimlaneGeometry.overlapLength(a1.x, b1.x, a2.x, b2.x) > epsilon;
		}
		return false;
	}

	static bool segmentConflictsWithAnyEdge(SwimlanePoint a, SwimlanePoint b, List<SwimlaneEdge> edges, SwimlaneEdge? excludeEdge, double epsilon, bool skipDegenerateOther) {
		List<SwimlaneEdge> t1766_l = edges;
		int t1767_n = t1766_l.length;
		for (int t1768_i = 0; t1768_i < t1767_n; t1768_i++) {
			SwimlaneEdge other = t1766_l[t1768_i];
			{
				List<SwimlanePoint>? points = null;
				if (((identical(other, excludeEdge)) || other.isLayoutOnly) || (!(((points = other.points) != null) && (points!.length >= 2)))) {
					continue;
				}
				for (int i = 0; i < (points!.length - 1); i++) {
					SwimlanePoint oa = points![i];
					SwimlanePoint ob = points![i + 1];
					if (skipDegenerateOther && SwimlaneGeometry.samePoint(oa, ob, epsilon)) {
						continue;
					}
					if (SwimlaneGeometry.orthogonalSegmentsCross(a, b, oa, ob, epsilon, 1E-06) || SwimlaneGeometry.sameAxisSegmentsOverlap(a, b, oa, ob, epsilon)) {
						return true;
					}
				}
			}
		}
		return false;
	}

	static bool orthogonalSegmentsStrictlyCross(SwimlanePoint a1, SwimlanePoint b1, SwimlanePoint a2, SwimlanePoint b2, double epsilon) {
		bool aHoriz = SwimlaneGeometry.sameY(a1, b1, epsilon);
		bool aVert = SwimlaneGeometry.sameX(a1, b1, epsilon);
		bool bHoriz = SwimlaneGeometry.sameY(a2, b2, epsilon);
		bool bVert = SwimlaneGeometry.sameX(a2, b2, epsilon);
		if (!((aHoriz && bVert) || (aVert && bHoriz))) {
			return false;
		}
		(SwimlanePoint, SwimlanePoint) t1771_t = aHoriz ? (a1, b1) : (a2, b2);
		SwimlanePoint? ha = t1771_t.$1;
		SwimlanePoint? hb = t1771_t.$2;
		(SwimlanePoint, SwimlanePoint) t1772_t = aHoriz ? (a2, b2) : (a1, b1);
		SwimlanePoint? va = t1772_t.$1;
		SwimlanePoint? vb = t1772_t.$2;
		double hY = ha!.y;
		double hXmin = math.min(ha!.x, hb!.x);
		double hXmax = math.max(ha!.x, hb!.x);
		double vX = va!.x;
		double vYmin = math.min(va!.y, vb!.y);
		double vYmax = math.max(va!.y, vb!.y);
		return (((vX > (hXmin + epsilon)) && (vX < (hXmax - epsilon))) && (hY > (vYmin + epsilon))) && (hY < (vYmax - epsilon));
	}

	static bool strictlyBetween(double value, double a, double b) {
		double lo = math.min(a, b);
		double hi = math.max(a, b);
		return (value > (lo + 0.001)) && (value < (hi - 0.001));
	}

	static bool isCollinearIntermediate(SwimlanePoint prev, SwimlanePoint cur, SwimlanePoint next) {
		if (SwimlaneGeometry.sameX(prev, cur, 0.001) && SwimlaneGeometry.sameX(cur, next, 0.001)) {
			return SwimlaneGeometry.strictlyBetween(cur.y, prev.y, next.y);
		}
		if (SwimlaneGeometry.sameY(prev, cur, 0.001) && SwimlaneGeometry.sameY(cur, next, 0.001)) {
			return SwimlaneGeometry.strictlyBetween(cur.x, prev.x, next.x);
		}
		return false;
	}

	static (List<SwimlanePoint>, bool) simplifyPolylineOnce(List<SwimlanePoint> points) {
		bool changed = false;
		List<SwimlanePoint> output = <SwimlanePoint>[];
		for (int i = 0; i < points.length; i++) {
			SwimlanePoint? prev = (output.length > 0) ? output[output.length - 1] : null;
			SwimlanePoint cur = points[i];
			SwimlanePoint? next = ((i + 1) < points.length) ? points[i + 1] : null;
			if ((prev != null) && (next != null)) {
				if (SwimlaneGeometry.samePoint(prev!, next!, 0.001)) {
					i++;
					changed = true;
					continue;
				}
				if (SwimlaneGeometry.isCollinearIntermediate(prev!, cur, next!)) {
					changed = true;
					continue;
				}
			}
			output.add(cur);
		}
		return (output, changed);
	}

	static List<SwimlanePoint> orthogonalizePolyline(List<SwimlanePoint> pts) {
		List<SwimlanePoint> cleaned = <SwimlanePoint>[pts[0]];
		for (int i = 1; i < pts.length; i++) {
			SwimlanePoint prev = cleaned[cleaned.length - 1];
			SwimlanePoint curr = pts[i];
			if ((!SwimlaneGeometry.sameX(prev, curr, 0.001)) && (!SwimlaneGeometry.sameY(prev, curr, 0.001))) {
				bool incomingVertical = (cleaned.length >= 2) && SwimlaneGeometry.sameX(cleaned[cleaned.length - 2], prev, 0.001);
				cleaned.add(incomingVertical ? (SwimlanePoint(prev.x, curr.y)) : (SwimlanePoint(curr.x, prev.y)));
			}
			cleaned.add(curr);
		}
		List<SwimlanePoint> deduped = <SwimlanePoint>[];
		List<SwimlanePoint> t1773_l = cleaned;
		int t1774_n = t1773_l.length;
		for (int t1775_i = 0; t1775_i < t1774_n; t1775_i++) {
			SwimlanePoint p = t1773_l[t1775_i];
			{
				if ((deduped.length == 0) || (!SwimlaneGeometry.samePoint(deduped[deduped.length - 1], p, 0.001))) {
					deduped.add(p);
				}
			}
		}
		return deduped;
	}

	static bool isSimplified(List<SwimlanePoint> pts) {
		for (int i = 1; i < (pts.length - 1); i++) {
			if (SwimlaneGeometry.samePoint(pts[i - 1], pts[i + 1], 0.001) || SwimlaneGeometry.isCollinearIntermediate(pts[i - 1], pts[i], pts[i + 1])) {
				return false;
			}
		}
		return true;
	}

	static List<SwimlanePoint> simplifyPolyline(List<SwimlanePoint> pts) {
		if (pts.length < 3) {
			return pts;
		}
		List<SwimlanePoint> work = List.of(pts);
		for (int guard = 0; guard < 32; guard++) {
			(List<SwimlanePoint>, bool) t1776_t = SwimlaneGeometry.simplifyPolylineOnce(work);
			List<SwimlanePoint>? points = t1776_t.$1;
			bool changed = t1776_t.$2;
			work = points!;
			if (!changed) {
				break;
			}
		}
		return work;
	}
}
