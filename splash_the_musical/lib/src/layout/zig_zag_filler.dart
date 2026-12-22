// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class ZigZagFiller {

	static RoughOpSet fillPolygons(List<List<RoughPoint?>?> polygonList, RoughOptions o) {
		double gap = o.hachureGap;
		if (gap < 0.0) {
			gap = o.strokeWidth * 4.0;
		}
		gap = math.max(gap, 0.1);
		RoughOptions t1287_new = o.copy();
		t1287_new.hachureGap = gap;
		List<RoughLine> lines = RoughFiller.polygonHachureLines(polygonList, t1287_new);
		double zigZagAngle = 0.017453292519943295 * o.hachureAngle;
		List<RoughLine> zigzagLines = <RoughLine>[];
		double dgx = (gap * 0.5) * FillMath.cos(zigZagAngle, o.nodeMath);
		double dgy = (gap * 0.5) * FillMath.sin(zigZagAngle, o.nodeMath);
		List<RoughLine> t1288_l = lines;
		int t1289_n = t1288_l.length;
		for (int t1290_i = 0; t1290_i < t1289_n; t1290_i++) {
			RoughLine line = t1288_l[t1290_i];
			{
				double length = line.length;
				if ((length != 0.0) && (!length.isNaN)) {
					RoughPoint p1 = line.start;
					RoughPoint p2 = line.end;
					zigzagLines.add(RoughLine.ofRoughPointRoughPoint(RoughPoint.ofDoubleDouble(p1.x - dgx, p1.y + dgy), p2));
					zigzagLines.add(RoughLine.ofRoughPointRoughPoint(RoughPoint.ofDoubleDouble(p1.x + dgx, p1.y - dgy), p2));
				}
			}
		}
		return RoughOpSet(2, RoughFiller.renderLines(zigzagLines, o));
	}
}
