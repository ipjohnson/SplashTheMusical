// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class LineJumps {
	static const double RoundedCornerRadius = 5.0;
	static const double CornerEpsilon = 1E-05;
	static const double CornerJumpClearance = 2.0;
	static const double MinUsefulRadiusRatio = 0.6;
	static const double EndpointEpsilon = 1E-06;

	static bool curveSupportsLineHops(String? curve) {
		return (((((curve == null) || (curve == "linear")) || (curve == "rounded")) || (curve == "step")) || (curve == "stepBefore")) || (curve == "stepAfter");
	}

	static Map<String, String> apply(List<LineJumpsEdge> edges, double radius, bool gap) {
		Map<String, String> rewritten = <String, String>{};
		List<LineJumpsCrossing> crossings = LineJumps.findEdgeIntersections(edges);
		if (crossings.length == 0) {
			return rewritten;
		}
		Map<String, List<LineJumpsCrossing>> jumpsByEdge = <String, List<LineJumpsCrossing>>{};
		List<LineJumpsCrossing> t1217_l = crossings;
		int t1218_n = t1217_l.length;
		for (int t1219_i = 0; t1219_i < t1218_n; t1219_i++) {
			LineJumpsCrossing crossing = t1217_l[t1219_i];
			{
				List<List<LineJumpsCrossing>?> list = List<List<LineJumpsCrossing>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<LineJumpsCrossing>>(jumpsByEdge, crossing.jumpEdgeId, list, null))) {
					jumpsByEdge[crossing.jumpEdgeId] = list[0] = <LineJumpsCrossing>[];
				}
				list[0]!.add(crossing);
			}
		}
		Map<String, LineJumpsEdge> meta = <String, LineJumpsEdge>{};
		List<LineJumpsEdge> t1220_l = edges;
		int t1221_n = t1220_l.length;
		for (int t1222_i = 0; t1222_i < t1221_n; t1222_i++) {
			LineJumpsEdge edge = t1220_l[t1222_i];
			{
				meta[edge.id] = edge;
			}
		}
		List<LineJumpsEdge> t1223_l = edges;
		int t1224_n = t1223_l.length;
		for (int t1225_i = 0; t1225_i < t1224_n; t1225_i++) {
			LineJumpsEdge edge = t1223_l[t1225_i];
			{
				List<List<LineJumpsCrossing>?> jumps = List<List<LineJumpsCrossing>?>.filled(1, null);
				if ((!(dictionaryTryGetValue<String, List<LineJumpsCrossing>>(jumpsByEdge, edge.id, jumps, null))) || (jumps[0]!.length == 0)) {
					continue;
				}
				String? curve = (dictionaryGet<String, LineJumpsEdge>(meta, edge.id)).curve;
				if ((curve != null) && (!LineJumps.curveSupportsLineHops(curve!))) {
					continue;
				}
				rewritten[edge.id] = LineJumps.rewriteEdgePath(edge, jumps[0]!, radius, gap);
			}
		}
		return rewritten;
	}

	static List<LineJumpsCrossing> findEdgeIntersections(List<LineJumpsEdge> edges) {
		List<LineJumpsCrossing> crossings = <LineJumpsCrossing>[];
		for (int i = 0; i < edges.length; i++) {
			LineJumpsEdge edgeA = edges[i];
			List<PathPoint> pointsA_a = edgeA.points;
			int pointsA_n = pointsA_a.length;
			for (int j = i + 1; j < edges.length; j++) {
				LineJumpsEdge edgeB = edges[j];
				List<PathPoint> pointsB_a = edgeB.points;
				int pointsB_n = pointsB_a.length;
				for (int si = 0; si < (pointsA_n - 1); si++) {
					PathPoint a1 = pointsA_a[si];
					PathPoint a2 = pointsA_a[si + 1];
					for (int sj = 0; sj < (pointsB_n - 1); sj++) {
						PathPoint b1 = pointsB_a[sj];
						PathPoint b2 = pointsB_a[sj + 1];
						(PathPoint, double, double)? t1226_p;
						if ((t1226_p = LineJumps.segmentIntersection(a1, a2, b1, b2)) == null) {
							continue;
						}
						if (LineJumps.sitsInRoundedCorner(edgeA, si, t1226_p!.$2) || LineJumps.sitsInRoundedCorner(edgeB, sj, t1226_p!.$3)) {
							continue;
						}
						bool aHorizontal = LineJumps.isHorizontal(a1, a2);
						bool bHorizontal = LineJumps.isHorizontal(b1, b2);
						bool jumpOnA = (aHorizontal != bHorizontal) && aHorizontal;
						crossings.add(jumpOnA ? (LineJumpsCrossing(edgeA.id, edgeB.id, si, t1226_p!.$2, t1226_p!.$1)) : (LineJumpsCrossing(edgeB.id, edgeA.id, sj, t1226_p!.$3, t1226_p!.$1)));
					}
				}
			}
		}
		return crossings;
	}

	static (PathPoint, double, double)? segmentIntersection(PathPoint a1, PathPoint a2, PathPoint b1, PathPoint b2) {
		double dxA = a2.x - a1.x;
		double dyA = a2.y - a1.y;
		double dxB = b2.x - b1.x;
		double dyB = b2.y - b1.y;
		double denom = (dxA * dyB) - (dyA * dxB);
		if (denom == 0.0) {
			return null;
		}
		double dx = b1.x - a1.x;
		double dy = b1.y - a1.y;
		double tA = ((dx * dyB) - (dy * dxB)) / denom;
		double tB = ((dx * dyA) - (dy * dxA)) / denom;
		if ((((tA <= 1E-06) || (tA >= 0.999999)) || (tB <= 1E-06)) || (tB >= 0.999999)) {
			return null;
		}
		return (PathPoint.ofDoubleDouble(a1.x + (tA * dxA), a1.y + (tA * dyA)), tA, tB);
	}

	static bool isHorizontal(PathPoint a, PathPoint b) {
		return (b.x - a.x).abs() >= (b.y - a.y).abs();
	}

	static bool sitsInRoundedCorner(LineJumpsEdge edge, int segIndex, double t) {
		if (edge.curve != "rounded") {
			return false;
		}
		List<PathPoint> points = edge.points;
		PathPoint a = points[segIndex];
		PathPoint b = points[segIndex + 1];
		double segLength = JsMath.hypot(b.x - a.x, b.y - a.y);
		double d = t * segLength;
		LineJumpsCorner? t1227_p = null;
		if (((segIndex > 0) && ((t1227_p = LineJumps.roundedCorner(points[segIndex - 1], a, b)) != null)) && (d < t1227_p!.cutLength)) {
			return true;
		}
		LineJumpsCorner? t1228_p = null;
		return (((segIndex + 2) < points.length) && ((t1228_p = LineJumps.roundedCorner(a, b, points[segIndex + 2])) != null)) && ((segLength - d) < t1228_p!.cutLength);
	}

	static LineJumpsCorner? roundedCorner(PathPoint previous, PathPoint current, PathPoint next) {
		double dx1 = current.x - previous.x;
		double dy1 = current.y - previous.y;
		double dx2 = next.x - current.x;
		double dy2 = next.y - current.y;
		double length1 = JsMath.hypot(dx1, dy1);
		double length2 = JsMath.hypot(dx2, dy2);
		if ((length1 < 1E-05) || (length2 < 1E-05)) {
			return null;
		}
		double nx1 = dx1 / length1;
		double ny1 = dy1 / length1;
		double nx2 = dx2 / length2;
		double ny2 = dy2 / length2;
		double dot = (nx1 * nx2) + (ny1 * ny2);
		double angle = JsMath.acos(math.max(-1.0, math.min(1.0, dot)));
		if ((angle < 1E-05) || ((3.141592653589793 - angle).abs() < 1E-05)) {
			return null;
		}
		double cut = math.min(math.min(5.0 / JsMath.sin(angle / 2.0), length1 / 2.0), length2 / 2.0);
		return LineJumpsCorner.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(current.x - (nx1 * cut), current.y - (ny1 * cut), current.x + (nx2 * cut), current.y + (ny2 * cut), current.x, current.y, cut);
	}

	static String rewriteEdgePath(LineJumpsEdge edge, List<LineJumpsCrossing> jumps, double radius, bool gap) {
		if (edge.points.length < 2) {
			return "";
		}
		List<PathPoint?> points = LineJumps.applyMarkerOffsets(edge);
		bool rounded = edge.curve == "rounded";
		Map<int, List<LineJumpsJump>> bySegment = <int, List<LineJumpsJump>>{};
		List<LineJumpsCrossing> t1229_l = jumps;
		int t1230_n = t1229_l.length;
		for (int t1231_i = 0; t1231_i < t1230_n; t1231_i++) {
			LineJumpsCrossing jump = t1229_l[t1231_i];
			{
				if ((jump.segIndex < 0) || (jump.segIndex >= (points.length - 1))) {
					continue;
				}
				PathPoint a = points[jump.segIndex]!;
				PathPoint b = points[jump.segIndex + 1]!;
				double segLength = JsMath.hypot(b.x - a.x, b.y - a.y);
				List<List<LineJumpsJump>?> list = List<List<LineJumpsJump>?>.filled(1, null);
				if (!(dictionaryTryGetValue<int, List<LineJumpsJump>>(bySegment, jump.segIndex, list, null))) {
					bySegment[jump.segIndex] = list[0] = <LineJumpsJump>[];
				}
				list[0]!.add(LineJumpsJump(jump.t, jump.point, jump.t * segLength, radius));
			}
		}
		List<String> parts = <String>["M${LineJumps.pointText(points[0]!)}"];
		double minUsefulRadius = radius * 0.6;
		for (int i = 0; i < (points.length - 1); i++) {
			PathPoint a = points[i]!;
			PathPoint b = points[i + 1]!;
			double segLength = JsMath.hypot(b.x - a.x, b.y - a.y);
			double ux = (segLength == 0.0) ? 0.0 : ((b.x - a.x) / segLength);
			double uy = (segLength == 0.0) ? 0.0 : ((b.y - a.y) / segLength);
			bool sweep = LineJumps.arcSweepFlag(a, b);
			double consumed = 0.0;
			LineJumpsCorner? t1232_p = null;
			if ((rounded && (i > 0)) && ((t1232_p = LineJumps.roundedCorner(points[i - 1]!, points[i]!, ((i + 1) < points.length) ? points[i + 1]! : points[i]!)) != null)) {
				consumed = t1232_p!.cutLength;
			}
			double stop = segLength;
			LineJumpsCorner? upcoming = null;
			if (rounded && (i < (points.length - 2))) {
				upcoming = LineJumps.roundedCorner(points[i]!, points[i + 1]!, ((i + 2) < points.length) ? points[i + 2]! : points[i + 1]!);
				LineJumpsCorner? t1233_p;
				if ((t1233_p = upcoming) != null) {
					stop = segLength - t1233_p!.cutLength;
				}
			}
			List<LineJumpsJump> segJumps = <LineJumpsJump>[];
			List<List<LineJumpsJump>?> found = List<List<LineJumpsJump>?>.filled(1, null);
			if (dictionaryTryGetValue<int, List<LineJumpsJump>>(bySegment, i, found, null)) {
				JsSort.sort<LineJumpsJump>(found[0]!, (LineJumpsJump p, LineJumpsJump q) => p.t - q.t);
				List<LineJumpsJump> t1234_l = found[0]!;
				int t1235_n = t1234_l.length;
				for (int t1236_i = 0; t1236_i < t1235_n; t1236_i++) {
					LineJumpsJump j = t1234_l[t1236_i];
					{
						double room = math.min(j.d - consumed, stop - j.d) - 2.0;
						j.r = math.min(j.r, room);
						if (j.r >= minUsefulRadius) {
							segJumps.add(j);
						}
					}
				}
			}
			for (int k = 0; k < (segJumps.length - 1); k++) {
				double space = segJumps[k + 1].d - segJumps[k].d;
				if ((segJumps[k].r + segJumps[k + 1].r) > space) {
					double half = space / 2.0;
					segJumps[k].r = math.min(segJumps[k].r, half);
					segJumps[k + 1].r = math.min(segJumps[k + 1].r, half);
				}
			}
			List<LineJumpsJump> t1237_l = segJumps;
			int t1238_n = t1237_l.length;
			for (int t1239_i = 0; t1239_i < t1238_n; t1239_i++) {
				LineJumpsJump jump = t1237_l[t1239_i];
				{
					if (jump.r < minUsefulRadius) {
						continue;
					}
					PathPoint pre = PathPoint.ofDoubleDouble(jump.point.x - (ux * jump.r), jump.point.y - (uy * jump.r));
					PathPoint post = PathPoint.ofDoubleDouble(jump.point.x + (ux * jump.r), jump.point.y + (uy * jump.r));
					parts.add("L${LineJumps.pointText(pre)}");
					parts.add(gap ? "M${LineJumps.pointText(post)}" : "A${LineJumps.format(jump.r)},${LineJumps.format(jump.r)} 0 0 ${sweep ? "1" : "0"} ${LineJumps.pointText(post)}");
				}
			}
			LineJumpsCorner? t1240_p = null;
			if (rounded && ((t1240_p = upcoming) != null)) {
				parts.add("L${LineJumps.format(t1240_p!.startX)},${LineJumps.format(t1240_p!.startY)}");
				parts.add("Q${LineJumps.format(t1240_p!.ctrlX)},${LineJumps.format(t1240_p!.ctrlY)} ${LineJumps.format(t1240_p!.endX)},${LineJumps.format(t1240_p!.endY)}");
			} else {
				parts.add("L${LineJumps.pointText(b)}");
			}
		}
		return StringJoin.joinCharIEnumerable(32, parts);
	}

	static bool arcSweepFlag(PathPoint a, PathPoint b) {
		double dx = b.x - a.x;
		double dy = b.y - a.y;
		return (dx.abs() >= dy.abs()) ? (dx >= 0.0) : (dy >= 0.0);
	}

	static List<PathPoint?> applyMarkerOffsets(LineJumpsEdge edge) {
		List<PathPoint> points = edge.points;
		List<PathPoint?> result = List<PathPoint?>.of(points, growable: false);
		if (points.length < 2) {
			return result;
		}
		double? t1241_p;
		if (((t1241_p = MarkerOffsets.lineOffset(edge.arrowTypeStart)) != null) && (t1241_p! != 0.0)) {
			PathPoint a = points[0];
			PathPoint b = points[1];
			double angle = JsMath.atan2(b.y - a.y, b.x - a.x);
			result[0] = PathPoint.ofDoubleDouble(a.x + (t1241_p! * JsMath.cos(angle)), a.y + (t1241_p! * JsMath.sin(angle)));
		}
		double? t1242_p;
		if (((t1242_p = MarkerOffsets.lineOffset(edge.arrowTypeEnd)) != null) && (t1242_p! != 0.0)) {
			int n = points.length;
			PathPoint a = points[n - 2];
			PathPoint b = points[n - 1];
			double angle = JsMath.atan2(b.y - a.y, b.x - a.x);
			result[n - 1] = PathPoint.ofDoubleDouble(b.x - (t1242_p! * JsMath.cos(angle)), b.y - (t1242_p! * JsMath.sin(angle)));
		}
		return result;
	}

	static String format(double value) {
		return JsNumber.toString_(JsMath.round(value * 1000.0) / 1000.0);
	}

	static String pointText(PathPoint point) {
		return "${LineJumps.format(point.x)},${LineJumps.format(point.y)}";
	}
}
