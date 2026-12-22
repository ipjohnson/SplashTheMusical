// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class HachureFill {

	static List<RoughLine> lines(List<List<RoughPoint?>?> polygons, double hachureGap, double hachureAngle, double hachureStepOffset, bool nodeMath, LayoutCheck? check) {
		double angle = hachureAngle;
		double gap = math.max(hachureGap, 0.1);
		bool rotated = (angle != 0.0) && (!angle.isNaN);
		if (rotated) {
			List<List<RoughPoint?>?> t1265_a = polygons;
			int t1266_o = 0;
			int t1267_n = polygons.length;
			for (int t1268_i = 0; t1268_i < t1267_n; t1268_i++) {
				List<RoughPoint?> polygon = t1265_a[t1266_o + t1268_i]!;
				{
					HachureFill.rotatePoints(polygon, angle, nodeMath);
				}
			}
		}
		List<RoughLine> lines = HachureFill.straightHachureLines(polygons, gap, hachureStepOffset, check ?? LayoutCheck.none);
		if (rotated) {
			List<List<RoughPoint?>?> t1269_a = polygons;
			int t1270_o = 0;
			int t1271_n = polygons.length;
			for (int t1272_i = 0; t1272_i < t1271_n; t1272_i++) {
				List<RoughPoint?> polygon = t1269_a[t1270_o + t1272_i]!;
				{
					HachureFill.rotatePoints(polygon, -angle, nodeMath);
				}
			}
			HachureFill.rotateLines(lines, -angle, nodeMath);
		}
		return lines;
	}

	static void rotatePoints(List<RoughPoint?> points, double degrees, bool nodeMath) {
		double angle = 0.017453292519943295 * degrees;
		double cos = FillMath.cos(angle, nodeMath);
		double sin = FillMath.sin(angle, nodeMath);
		for (int i = 0; i < points.length; i++) {
			points[i] = HachureFill.rotate(points[i]!, cos, sin);
		}
	}

	static void rotateLines(List<RoughLine> lines, double degrees, bool nodeMath) {
		double angle = 0.017453292519943295 * degrees;
		double cos = FillMath.cos(angle, nodeMath);
		double sin = FillMath.sin(angle, nodeMath);
		for (int i = 0; i < lines.length; i++) {
			lines[i] = RoughLine.ofRoughPointRoughPoint(HachureFill.rotate(lines[i].start, cos, sin), HachureFill.rotate(lines[i].end, cos, sin));
		}
	}

	static RoughPoint rotate(RoughPoint p, double cos, double sin) {
		return RoughPoint.ofDoubleDouble((p.x * cos) - (p.y * sin), (p.x * sin) + (p.y * cos));
	}

	static List<RoughLine> straightHachureLines(List<List<RoughPoint?>?> polygons, double gap, double hachureStepOffset, LayoutCheck check) {
		List<HachureFillEdge> edges = <HachureFillEdge>[];
		List<List<RoughPoint?>?> t1273_a = polygons;
		int t1274_o = 0;
		int t1275_n = polygons.length;
		for (int t1276_i = 0; t1276_i < t1275_n; t1276_i++) {
			List<RoughPoint?> polygon = t1273_a[t1274_o + t1276_i]!;
			{
				if (polygon.length == 0) {
					throw ArgumentError("ArgumentException: hachure-fill reads the first point of each polygon, and one is empty.");
				}
				int vertexCount = polygon.length;
				if (!((polygon[0]!.x == polygon[polygon.length - 1]!.x) && (polygon[0]!.y == polygon[polygon.length - 1]!.y))) {
					vertexCount++;
				}
				if (vertexCount <= 2) {
					continue;
				}
				for (int i = 0; i < (vertexCount - 1); i++) {
					RoughPoint p1 = polygon[i]!;
					RoughPoint p2 = ((i + 1) < polygon.length) ? polygon[i + 1]! : polygon[0]!;
					if (p1.y != p2.y) {
						double ymin = math.min(p1.y, p2.y);
						HachureFillEdge t1277_new = HachureFillEdge();
						t1277_new.yMin = ymin;
						t1277_new.yMax = math.max(p1.y, p2.y);
						t1277_new.x = (ymin == p1.y) ? p1.x : p2.x;
						t1277_new.iSlope = (p2.x - p1.x) / (p2.y - p1.y);
						edges.add(t1277_new);
					}
				}
			}
		}
		List<RoughLine> lines = <RoughLine>[];
		JsSort.sort<HachureFillEdge>(edges, (HachureFillEdge e1, HachureFillEdge e2) {
			if (e1.yMin < e2.yMin) {
				return -1.0;
			}
			if (e1.yMin > e2.yMin) {
				return 1.0;
			}
			if (e1.x < e2.x) {
				return -1.0;
			}
			if (e1.x > e2.x) {
				return 1.0;
			}
			return (e1.yMax == e2.yMax) ? 0.0 : ((e1.yMax - e2.yMax) / (e1.yMax - e2.yMax).abs());
		});
		if (edges.length == 0) {
			return lines;
		}
		List<HachureFillEdge> activeEdges = <HachureFillEdge>[];
		int next = 0;
		double y = edges[0].yMin;
		int iteration = 0;
		while ((activeEdges.length > 0) || (next < edges.length)) {
			check.tick();
			if (next < edges.length) {
				int ix = next - 1;
				for (int i = next; i < edges.length; i++) {
					if (edges[i].yMin > y) {
						break;
					}
					ix = i;
				}
				for (int i = next; i <= ix; i++) {
					activeEdges.add(edges[i]);
				}
				next = ix + 1;
			}
			int kept = 0;
			for (int i = 0; i < activeEdges.length; i++) {
				if (activeEdges[i].yMax > y) {
					activeEdges[kept++] = activeEdges[i];
				}
			}
			ListMembers.removeRange<HachureFillEdge>(activeEdges, kept, activeEdges.length - kept);
			JsSort.sort<HachureFillEdge>(activeEdges, (HachureFillEdge ae1, HachureFillEdge ae2) => (ae1.x == ae2.x) ? 0.0 : ((ae1.x - ae2.x) / (ae1.x - ae2.x).abs()));
			if ((hachureStepOffset != 1.0) || (((iteration.toDouble()).remainder(gap)) == 0.0)) {
				for (int i = 0; (i + 1) < activeEdges.length; i += 2) {
					lines.add(RoughLine.ofRoughPointRoughPoint(RoughPoint.ofDoubleDouble(JsMath.round(activeEdges[i].x), y), RoughPoint.ofDoubleDouble(JsMath.round(activeEdges[i + 1].x), y)));
				}
			}
			y += hachureStepOffset;
			List<HachureFillEdge> t1278_l = activeEdges;
			int t1279_n = t1278_l.length;
			for (int t1280_i = 0; t1280_i < t1279_n; t1280_i++) {
				HachureFillEdge edge = t1278_l[t1280_i];
				{
					edge.x += hachureStepOffset * edge.iSlope;
				}
			}
			iteration++;
		}
		return lines;
	}
}
