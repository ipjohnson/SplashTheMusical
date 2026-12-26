// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlanePortSwap {
	static final Float64List TryDeltas = Float64List.fromList([0.0, 8.0, -8.0, 16.0, -16.0]);

	static void portSwapToLShape(List<SwimlaneEdge> edges, List<SwimlaneNode> nodes) {
		(Map<String, SwimlaneNodeBounds>, List<SwimlaneRectEntry>) t2572_t = SwimlaneGeometry.collectRealNodeBounds(nodes);
		Map<String, SwimlaneNodeBounds>? nodeInfoById = t2572_t.$1;
		List<SwimlaneRectEntry>? realNodeRects = t2572_t.$2;
		List<SwimlaneEdge> t2573_l = edges;
		int t2574_n = t2573_l.length;
		for (int t2575_i = 0; t2575_i < t2574_n; t2575_i++) {
			SwimlaneEdge edge = t2573_l[t2575_i];
			{
				List<SwimlanePoint>? pts = null;
				if (edge.isLayoutOnly || (!(((pts = edge.points) != null) && (pts!.length >= 4)))) {
					continue;
				}
				SwimlaneThreeSegmentRoute? route = null;
				if ((route = SwimlaneGeometry.classifyThreeSegmentRoute(SwimlaneGeometry.dedupeConsecutivePoints(pts!, 1E-06), 1E-06)) == null) {
					continue;
				}
				SwimlanePoint p3 = route!.p3;
				bool isHvh = route!.hvh;
				SwimlaneNodePair? nodePair = null;
				if ((nodePair = SwimlaneGeometry.getNodePairGeometry(edge, nodeInfoById!, 1E-06)) == null) {
					continue;
				}
				String srcId = nodePair!.srcId;
				String dstId = nodePair!.dstId;
				SwimlaneNodeBounds srcInfo = nodePair!.srcInfo;
				SwimlaneNodeBounds dstInfo = nodePair!.dstInfo;
				bool collinearX = nodePair!.collinearX;
				bool collinearY = nodePair!.collinearY;
				if (collinearX || collinearY) {
					continue;
				}
				List<SwimlanePoint>? newPts = null;
				SwimlaneRect srcRect = srcInfo.rect;
				Float64List t2580_a = SwimlanePortSwap.TryDeltas;
				int t2581_o = 0;
				int t2582_n = SwimlanePortSwap.TryDeltas.length;
				for (int t2583_i = 0; t2583_i < t2582_n; t2583_i++) {
					double delta = t2580_a[t2581_o + t2583_i];
					{
						SwimlanePoint np0;
						SwimlanePoint np1;
						SwimlanePoint np2;
						if (isHvh) {
							bool dstBelow = dstInfo.cy > srcInfo.cy;
							double newSrcY = dstBelow ? srcRect.bottom : srcRect.top;
							double newSrcX = srcInfo.cx + delta;
							if ((newSrcX <= (srcRect.left + 1E-06)) || (newSrcX >= (srcRect.right - 1E-06))) {
								continue;
							}
							np0 = SwimlanePoint(newSrcX, newSrcY);
							np1 = SwimlanePoint(newSrcX, p3.y);
							np2 = SwimlanePoint(p3.x, p3.y);
						} else {
							bool dstEast = dstInfo.cx > srcInfo.cx;
							double newSrcX = dstEast ? srcRect.right : srcRect.left;
							double newSrcY = srcInfo.cy + delta;
							if ((newSrcY <= (srcRect.top + 1E-06)) || (newSrcY >= (srcRect.bottom - 1E-06))) {
								continue;
							}
							np0 = SwimlanePoint(newSrcX, newSrcY);
							np1 = SwimlanePoint(p3.x, newSrcY);
							np2 = SwimlanePoint(p3.x, p3.y);
						}
						bool firstSegDegenerate = SwimlaneGeometry.samePoint(np0, np1, 1E-06);
						bool secondSegDegenerate = SwimlaneGeometry.samePoint(np1, np2, 1E-06);
						if (firstSegDegenerate && secondSegDegenerate) {
							continue;
						}
						if ((!firstSegDegenerate) && SwimlaneGeometry.segmentHitsAnyRect(np0, np1, realNodeRects!, <String>[srcId], 1.0)) {
							continue;
						}
						if ((!secondSegDegenerate) && SwimlaneGeometry.segmentHitsAnyRect(np1, np2, realNodeRects!, <String>[dstId], 1.0)) {
							continue;
						}
						bool firstSegConflicts = (!firstSegDegenerate) && SwimlaneGeometry.segmentConflictsWithAnyEdge(np0, np1, edges, edge, 1E-06, true);
						bool secondSegConflicts = (!secondSegDegenerate) && SwimlaneGeometry.segmentConflictsWithAnyEdge(np1, np2, edges, edge, 1E-06, true);
						if (firstSegConflicts || secondSegConflicts) {
							continue;
						}
						newPts = firstSegDegenerate ? (<SwimlanePoint>[np1, np2]) : (secondSegDegenerate ? (<SwimlanePoint>[np0, np1]) : (<SwimlanePoint>[np0, np1, np2]));
						break;
					}
				}
				if (newPts != null) {
					edge.points = newPts!;
				}
			}
		}
	}
}
