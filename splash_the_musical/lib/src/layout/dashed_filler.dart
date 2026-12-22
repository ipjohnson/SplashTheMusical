// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DashedFiller {

	static RoughOpSet fillPolygons(List<List<RoughPoint?>?> polygonList, RoughOptions o) {
		return RoughOpSet(2, DashedFiller.dashedLine(RoughFiller.polygonHachureLines(polygonList, o), o));
	}

	static List<RoughOp> dashedLine(List<RoughLine> lines, RoughOptions o) {
		double offset = (o.dashOffset < 0.0) ? ((o.hachureGap < 0.0) ? (o.strokeWidth * 4.0) : o.hachureGap) : o.dashOffset;
		double gap = (o.dashGap < 0.0) ? ((o.hachureGap < 0.0) ? (o.strokeWidth * 4.0) : o.hachureGap) : o.dashGap;
		List<RoughOp> ops = <RoughOp>[];
		List<RoughLine> t1257_l = lines;
		int t1258_n = t1257_l.length;
		for (int t1259_i = 0; t1259_i < t1258_n; t1259_i++) {
			RoughLine line = t1257_l[t1259_i];
			{
				double length = line.length;
				double count = (length / (offset + gap)).floorToDouble();
				double startOffset = ((length + gap) - (count * (offset + gap))) / 2.0;
				(RoughPoint, RoughPoint) t1260_t = (line.start.x > line.end.x) ? (line.end, line.start) : (line.start, line.end);
				RoughPoint p1 = t1260_t.$1;
				RoughPoint p2 = t1260_t.$2;
				double alpha = FillMath.atan((p2.y - p1.y) / (p2.x - p1.x));
				double cos = FillMath.cos(alpha, o.nodeMath);
				double sin = FillMath.sin(alpha, o.nodeMath);
				o.budget.add(count * (RoughFiller.strokesPerLine(o).toDouble()));
				for (int i = 0; (i.toDouble()) < count; i++) {
					o.check.tick();
					double lstart = (i.toDouble()) * (offset + gap);
					double lend = lstart + offset;
					double startX = (p1.x + (lstart * cos)) + (startOffset * cos);
					double startY = (p1.y + (lstart * sin)) + (startOffset * sin);
					double endX = (p1.x + (lend * cos)) + (startOffset * cos);
					double endY = (p1.y + (lend * sin)) + (startOffset * sin);
					RoughRenderer.doubleLineFillOps(startX, startY, endX, endY, o, ops);
				}
			}
		}
		return ops;
	}
}
