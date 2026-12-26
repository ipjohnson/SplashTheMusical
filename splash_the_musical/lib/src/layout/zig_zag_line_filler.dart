// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class ZigZagLineFiller {

	static RoughOpSet fillPolygons(List<List<RoughPoint?>?> polygonList, RoughOptions o) {
		double gap = (o.hachureGap < 0.0) ? (o.strokeWidth * 4.0) : o.hachureGap;
		double zo = (o.zigzagOffset < 0.0) ? gap : o.zigzagOffset;
		RoughOptions t1292_new = o.copy();
		t1292_new.hachureGap = gap + zo;
		o = t1292_new;
		List<RoughLine> lines = RoughFiller.polygonHachureLines(polygonList, o);
		return RoughOpSet(2, ZigZagLineFiller.zigzagLines(lines, zo, o));
	}

	static List<RoughOp> zigzagLines(List<RoughLine> lines, double zo, RoughOptions o) {
		List<RoughOp> ops = <RoughOp>[];
		List<RoughLine> t1293_l = lines;
		int t1294_n = t1293_l.length;
		for (int t1295_i = 0; t1295_i < t1294_n; t1295_i++) {
			RoughLine line = t1293_l[t1295_i];
			{
				double length = line.length;
				double count = JsMath.round(length / (2.0 * zo));
				(RoughPoint, RoughPoint) t1296_t = (line.start.x > line.end.x) ? (line.end, line.start) : (line.start, line.end);
				RoughPoint p1 = t1296_t.$1;
				RoughPoint p2 = t1296_t.$2;
				double alpha = FillMath.atan((p2.y - p1.y) / (p2.x - p1.x));
				double cos = FillMath.cos(alpha, o.nodeMath);
				double sin = FillMath.sin(alpha, o.nodeMath);
				double toothCos = FillMath.cos(alpha + 0.7853981633974483, o.nodeMath);
				double toothSin = FillMath.sin(alpha + 0.7853981633974483, o.nodeMath);
				o.budget.add((2.0 * count) * (RoughFiller.strokesPerLine(o).toDouble()));
				for (int i = 0; (i.toDouble()) < count; i++) {
					o.check.tick();
					double lstart = ((i * 2).toDouble()) * zo;
					double lend = (((i + 1) * 2).toDouble()) * zo;
					double dz = math.sqrt(2.0 * JsMath.pow(zo, 2.0));
					double startX = p1.x + (lstart * cos);
					double startY = p1.y + (lstart * sin);
					double endX = p1.x + (lend * cos);
					double endY = p1.y + (lend * sin);
					double middleX = startX + (dz * toothCos);
					double middleY = startY + (dz * toothSin);
					RoughRenderer.doubleLineFillOps(startX, startY, middleX, middleY, o, ops);
					RoughRenderer.doubleLineFillOps(middleX, middleY, endX, endY, o, ops);
				}
			}
		}
		return ops;
	}
}
