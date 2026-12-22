// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneSiblingSharedFaceRouting {

	static bool crowdsFaceNeighbour(List<SwimlaneEdge> edges, SwimlaneEdge edge, String nodeId, SwimlaneNodeBounds info, SwimlanePoint end, bool alongX) {
		double along(SwimlanePoint p) => alongX ? p.x : p.y;
		double across(SwimlanePoint p) => alongX ? p.y : p.x;
		double centreAcross = alongX ? info.cy : info.cx;
		double faceSide = SwimlaneGeometry.sign(across(end) - centreAcross);
		List<SwimlaneEdge> t2828_l = edges;
		int t2829_n = t2828_l.length;
		for (int t2830_i = 0; t2830_i < t2829_n; t2830_i++) {
			SwimlaneEdge other = t2828_l[t2830_i];
			{
				List<SwimlanePoint>? points = null;
				if (((identical(other, edge)) || other.isLayoutOnly) || (!(((points = other.points) != null) && (points!.length > 0)))) {
					continue;
				}
				List<SwimlanePoint> attached = <SwimlanePoint>[];
				if (other.end == nodeId) {
					attached.add(points![points!.length - 1]);
				}
				if (other.start == nodeId) {
					attached.add(points![0]);
				}
				if (attached.any((SwimlanePoint p) => (SwimlaneGeometry.sign(across(p) - centreAcross) == faceSide) && ((along(p) - along(end)).abs() < 12.0))) {
					return true;
				}
			}
		}
		return false;
	}

	static String pairKey(String a, String b) {
		return (StringCompareOrdinal.compareOrdinalStringString(a, b) < 0) ? "${a}::${b}" : "${b}::${a}";
	}

	static void straightenCollinearSiblingDetours(List<SwimlaneEdge> edges, List<SwimlaneNode> nodes) {
		(Map<String, SwimlaneNodeBounds>, List<SwimlaneRectEntry>) t2833_t = SwimlaneGeometry.collectRealNodeBounds(nodes);
		Map<String, SwimlaneNodeBounds>? nodeInfoById = t2833_t.$1;
		List<SwimlaneRectEntry>? realNodeRects = t2833_t.$2;
		Map<String, (double, double)> labelDimById = <String, (double, double)>{};
		double labelClearanceFor(SwimlaneEdge thisEdge, String thisSrcId, String thisDstId, bool axisX) {
			String targetPair = SwimlaneSiblingSharedFaceRouting.pairKey(thisSrcId, thisDstId);
			double maxHalf = 0.0;
			void consider(String? labelId) {
				List<(double, double)?> dim = List<(double, double)?>.filled(1, null);
				if (((labelId ?? "").isEmpty) || (!(dictionaryTryGetValue<String, (double, double)>(labelDimById, labelId!, dim, (0.0, 0.0))))) {
					return;
				}
				double half = axisX ? (dim[0]!.$1 / 2.0) : (dim[0]!.$2 / 2.0);
				if (half > maxHalf) {
					maxHalf = half;
				}
			}
			consider(thisEdge.labelNodeId);
			List<SwimlaneEdge> t2834_l = edges;
			int t2835_n = t2834_l.length;
			for (int t2836_i = 0; t2836_i < t2835_n; t2836_i++) {
				SwimlaneEdge other = t2834_l[t2836_i];
				{
					if ((identical(other, thisEdge)) || other.isLayoutOnly) {
						continue;
					}
					if (((other.start ?? "").isEmpty) || ((other.end ?? "").isEmpty)) {
						continue;
					}
					if (SwimlaneSiblingSharedFaceRouting.pairKey(other.start!, other.end!) != targetPair) {
						continue;
					}
					consider(other.labelNodeId);
				}
			}
			return (maxHalf > 0.0) ? (maxHalf + 3.0) : 0.0;
		}
		List<SwimlaneNode> t2837_l = nodes;
		int t2838_n = t2837_l.length;
		for (int t2839_i = 0; t2839_i < t2838_n; t2839_i++) {
			SwimlaneNode n = t2837_l[t2839_i];
			{
				if (n.isGroup) {
					continue;
				}
				if (n.isEdgeLabel) {
					labelDimById[n.id] = (n.width ?? 0.0, n.height ?? 0.0);
				}
			}
		}
		List<SwimlaneEdge> t2840_l = edges;
		int t2841_n = t2840_l.length;
		for (int t2842_i = 0; t2842_i < t2841_n; t2842_i++) {
			SwimlaneEdge edge = t2840_l[t2842_i];
			{
				if (edge.isLayoutOnly) {
					continue;
				}
				if (SwimlaneGeometry.classifyThreeSegmentRoute(edge.points, 1E-06) == null) {
					continue;
				}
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
				if (collinearX == collinearY) {
					continue;
				}
				SwimlanePoint targetSrc;
				SwimlanePoint targetDst;
				if (collinearX) {
					bool dstBelow = dstInfo.cy > srcInfo.cy;
					targetSrc = SwimlanePoint(srcInfo.cx, dstBelow ? srcInfo.rect.bottom : srcInfo.rect.top);
					targetDst = SwimlanePoint(dstInfo.cx, dstBelow ? dstInfo.rect.top : dstInfo.rect.bottom);
				} else {
					bool dstEast = dstInfo.cx > srcInfo.cx;
					targetSrc = SwimlanePoint(dstEast ? srcInfo.rect.right : srcInfo.rect.left, srcInfo.cy);
					targetDst = SwimlanePoint(dstEast ? dstInfo.rect.left : dstInfo.rect.right, dstInfo.cy);
				}
				List<String?> excluded = <String?>[srcId, dstId];
				if (SwimlaneGeometry.segmentHitsAnyRect(targetSrc, targetDst, realNodeRects!, excluded.cast<String>(), 1.0)) {
					continue;
				}
				bool shiftAxisX = collinearX;
				double labelShift = labelClearanceFor(edge, srcId, dstId, shiftAxisX);
				double effectiveShift = (labelShift > 4.0) ? labelShift : 4.0;
				Float64List deltas = Float64List.fromList([0.0, effectiveShift, -effectiveShift]);
				List<SwimlanePoint>? crowded = null;
				Float64List t2844_a = deltas;
				int t2845_o = 0;
				int t2846_n = deltas.length;
				for (int t2847_i = 0; t2847_i < t2846_n; t2847_i++) {
					double delta = t2844_a[t2845_o + t2847_i];
					{
						SwimlanePoint shiftedSrc = targetSrc.copy();
						SwimlanePoint shiftedDst = targetDst.copy();
						if (collinearX) {
							shiftedSrc.x += delta;
							shiftedDst.x += delta;
							if ((shiftedSrc.x <= srcInfo.rect.left) || (shiftedSrc.x >= srcInfo.rect.right)) {
								continue;
							}
							if ((shiftedDst.x <= dstInfo.rect.left) || (shiftedDst.x >= dstInfo.rect.right)) {
								continue;
							}
						} else {
							shiftedSrc.y += delta;
							shiftedDst.y += delta;
							if ((shiftedSrc.y <= srcInfo.rect.top) || (shiftedSrc.y >= srcInfo.rect.bottom)) {
								continue;
							}
							if ((shiftedDst.y <= dstInfo.rect.top) || (shiftedDst.y >= dstInfo.rect.bottom)) {
								continue;
							}
						}
						if (SwimlaneGeometry.segmentHitsAnyRect(shiftedSrc, shiftedDst, realNodeRects!, excluded.cast<String>(), 1.0)) {
							continue;
						}
						if (SwimlaneGeometry.segmentConflictsWithAnyEdge(shiftedSrc, shiftedDst, edges, edge, 1E-06, false)) {
							continue;
						}
						List<SwimlanePoint> rescued = <SwimlanePoint>[shiftedSrc, shiftedDst];
						if (SwimlaneSiblingSharedFaceRouting.crowdsFaceNeighbour(edges, edge, srcId, srcInfo, shiftedSrc, shiftAxisX) || SwimlaneSiblingSharedFaceRouting.crowdsFaceNeighbour(edges, edge, dstId, dstInfo, shiftedDst, shiftAxisX)) {
							crowded = crowded ?? rescued;
							continue;
						}
						edge.points = rescued;
						crowded = null;
						break;
					}
				}
				if (crowded != null) {
					edge.points = crowded!;
				}
			}
		}
	}
}
