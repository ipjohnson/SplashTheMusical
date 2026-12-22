// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneTerminalStub {

	static void collapseShortTerminalStub(List<SwimlaneEdge> edges, SwimlaneNodeMap nodeByIdMap) {
		(List<SwimlaneRectEntry>, List<SwimlaneRectEntry>) t2848_t = SwimlaneGeometry.collectNodeRectEntries(nodeByIdMap.values);
		List<SwimlaneRectEntry>? realNodeRects = t2848_t.$1;
		List<SwimlaneRectEntry>? labelRects = t2848_t.$2;
		List<SwimlaneEdge> t2849_l = edges;
		int t2850_n = t2849_l.length;
		for (int t2851_i = 0; t2851_i < t2850_n; t2851_i++) {
			SwimlaneEdge edge = t2849_l[t2851_i];
			{
				String ownSegmentKey(SwimlanePoint a, SwimlanePoint b) => "${SwimlaneGeometry.toFixed(a.x, 3)},${SwimlaneGeometry.toFixed(a.y, 3)}|${SwimlaneGeometry.toFixed(b.x, 3)},${SwimlaneGeometry.toFixed(b.y, 3)}";
				if (edge.isLayoutOnly) {
					continue;
				}
				List<SwimlanePoint>? rawPts = null;
				if (!(((rawPts = edge.points) != null) && (rawPts!.length >= 4))) {
					continue;
				}
				List<SwimlanePoint> pts = SwimlaneGeometry.dedupeConsecutivePoints(rawPts!, 0.001);
				if (pts.length < 4) {
					continue;
				}
				int nLast = pts.length - 1;
				SwimlanePoint endPt = pts[nLast];
				SwimlanePoint penultPt = pts[nLast - 1];
				SwimlanePoint prevPt = pts[nLast - 2];
				double lastLen = JsMath.hypot(endPt.x - penultPt.x, endPt.y - penultPt.y);
				if ((lastLen >= 10.0) || (lastLen < 0.001)) {
					continue;
				}
				double penultDx = penultPt.x - prevPt.x;
				double penultDy = penultPt.y - prevPt.y;
				double penultLen = JsMath.hypot(penultDx, penultDy);
				if (penultLen < 0.001) {
					continue;
				}
				bool lastIsHoriz = SwimlaneGeometry.isHorizontalSegment(penultPt, endPt, 0.001);
				bool lastIsVert = SwimlaneGeometry.isVerticalSegment(penultPt, endPt, 0.001);
				bool penultIsHoriz = SwimlaneGeometry.isHorizontalSegment(prevPt, penultPt, 0.001);
				bool penultIsVert = SwimlaneGeometry.isVerticalSegment(prevPt, penultPt, 0.001);
				if (!((lastIsHoriz && penultIsVert) || (lastIsVert && penultIsHoriz))) {
					continue;
				}
				String? dstId = edge.end;
				String? srcId = edge.start;
				SwimlaneNode? dst = (!((dstId ?? "").isEmpty)) ? nodeByIdMap.get(dstId!) : null;
				if (dst == null) {
					continue;
				}
				double dstCx = dst!.x ?? 0.0;
				double dstCy = dst!.y ?? 0.0;
				SwimlaneRect? t2854_p;
				if ((t2854_p = SwimlaneGeometry.rectOfNodeBounds(dst!)) == null) {
					continue;
				}
				SwimlanePoint newPrev;
				SwimlanePoint newEnd;
				if (penultIsVert) {
					bool approachFromBelow = penultDy < 0.0;
					newPrev = SwimlanePoint(dstCx, prevPt.y);
					newEnd = SwimlanePoint(dstCx, approachFromBelow ? t2854_p!.bottom : t2854_p!.top);
				} else {
					bool approachFromLeft = penultDx > 0.0;
					newPrev = SwimlanePoint(prevPt.x, dstCy);
					newEnd = SwimlanePoint(approachFromLeft ? t2854_p!.right : t2854_p!.left, dstCy);
				}
				if (SwimlaneGeometry.segmentHitsAnyRect(newPrev, newEnd, realNodeRects!, (!((dstId ?? "").isEmpty)) ? (<String>[dstId!]) : (<String>[]), -2.0)) {
					continue;
				}
				if (SwimlaneGeometry.segmentHitsAnyRect(newPrev, newEnd, labelRects!, <String>[], -2.0)) {
					continue;
				}
				if (!((srcId ?? "").isEmpty)) {
					SwimlaneNode? src = nodeByIdMap.get(srcId!);
					SwimlaneRect? srcRect = (src != null) ? SwimlaneGeometry.rectOfNodeBounds(src!) : null;
					if ((srcRect != null) && SwimlaneGeometry.pointInsideRect(newPrev, srcRect!, 2.0)) {
						continue;
					}
				}
				Set<String> selfSegments = <String>{};
				bool segmentCrossesOtherEdge(SwimlanePoint from, SwimlanePoint to) {
					List<SwimlaneEdge> t2855_l = edges;
					int t2856_n = t2855_l.length;
					for (int t2857_i = 0; t2857_i < t2856_n; t2857_i++) {
						SwimlaneEdge other = t2855_l[t2857_i];
						{
							if ((identical(other, edge)) || other.isLayoutOnly) {
								continue;
							}
							List<SwimlanePoint>? oPts = null;
							if (!(((oPts = other.points) != null) && (oPts!.length >= 2))) {
								continue;
							}
							for (int i = 0; i < (oPts!.length - 1); i++) {
								SwimlanePoint a = oPts![i];
								SwimlanePoint b = oPts![i + 1];
								if (selfSegments.contains(ownSegmentKey(a, b))) {
									continue;
								}
								if (SwimlaneGeometry.orthogonalSegmentsStrictlyCross(from, to, a, b, 0.001)) {
									return true;
								}
							}
						}
					}
					return false;
				}
				for (int i = 0; i < (pts.length - 1); i++) {
					selfSegments.add(ownSegmentKey(pts[i], pts[i + 1]));
				}
				if (segmentCrossesOtherEdge(newPrev, newEnd)) {
					continue;
				}
				if ((nLast - 3) >= 0) {
					SwimlanePoint beforePrev = pts[nLast - 3];
					List<String> endpointIds = <String>[];
					List<String?> t2860_a = <String?>[srcId, dstId];
					int t2861_o = 0;
					int t2862_n = t2860_a.length;
					for (int t2863_i = 0; t2863_i < t2862_n; t2863_i++) {
						String? id = t2860_a[t2861_o + t2863_i];
						{
							if (!((id ?? "").isEmpty)) {
								endpointIds.add(id!);
							}
						}
					}
					if (SwimlaneGeometry.segmentHitsAnyRect(beforePrev, newPrev, realNodeRects!, endpointIds, -2.0)) {
						continue;
					}
					if (segmentCrossesOtherEdge(beforePrev, newPrev)) {
						continue;
					}
				}
				List<SwimlanePoint> newPts = ListMembers.getRange<SwimlanePoint>(pts, 0, nLast - 2);
				newPts.add(newPrev);
				newPts.add(newEnd);
				edge.points = newPts;
				SwimlaneNode? labelNode = null;
				if (((edge.labelNodeId ?? "").isEmpty) || ((labelNode = nodeByIdMap.get(edge.labelNodeId!)) == null)) {
					continue;
				}
				double lw = labelNode!.width ?? 0.0;
				double lh = labelNode!.height ?? 0.0;
				if ((lw <= 0.0) || (lh <= 0.0)) {
					continue;
				}
				double? bestMidX = null;
				double? bestMidY = null;
				double bestLen = -1.0;
				for (int i = 0; i < (newPts.length - 1); i++) {
					SwimlanePoint a = newPts[i];
					SwimlanePoint b = newPts[i + 1];
					double segLen = JsMath.hypot(b.x - a.x, b.y - a.y);
					bool isHoriz = SwimlaneGeometry.sameY(a, b, 0.001);
					bool isVert = SwimlaneGeometry.sameX(a, b, 0.001);
					bool fits = (isHoriz && (segLen >= (lw + 2.0))) || (isVert && (segLen >= (lh + 2.0)));
					if (!fits) {
						continue;
					}
					if (segLen > bestLen) {
						bestLen = segLen;
						bestMidX = (a.x + b.x) / 2.0;
						bestMidY = (a.y + b.y) / 2.0;
					}
				}
				double? t2865_p;
				double? t2866_p = null;
				if (((t2865_p = bestMidX) != null) && ((t2866_p = bestMidY) != null)) {
					labelNode!.x = t2865_p!;
					labelNode!.y = t2866_p!;
				}
			}
		}
	}
}
