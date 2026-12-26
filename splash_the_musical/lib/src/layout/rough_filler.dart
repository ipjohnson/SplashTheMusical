// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class RoughFiller {

	static RoughOpSet fillPolygons(List<List<RoughPoint?>?> polygonList, RoughOptions o) {
		String t1282_s;
		return ((t1282_s = o.fillStyle) == "zigzag") ? ZigZagFiller.fillPolygons(polygonList, o) : ((t1282_s == "cross-hatch") ? RoughFiller.hatchFillPolygons(polygonList, o) : ((t1282_s == "dots") ? DotFiller.fillPolygons(polygonList, o) : ((t1282_s == "dashed") ? DashedFiller.fillPolygons(polygonList, o) : ((t1282_s == "zigzag-line") ? ZigZagLineFiller.fillPolygons(polygonList, o) : RoughFiller.hachureFillPolygons(polygonList, o)))));
	}

	static List<RoughLine> polygonHachureLines(List<List<RoughPoint?>?> polygonList, RoughOptions o) {
		double angle = o.hachureAngle + 90.0;
		double gap = o.hachureGap;
		if (gap < 0.0) {
			gap = o.strokeWidth * 4.0;
		}
		gap = JsMath.round(math.max(gap, 0.1));
		double skipOffset = 1.0;
		if (o.roughness >= 1.0) {
			double draw = (o.randomizer == null) ? 0.0 : o.randomizer!.next();
			if ((draw == 0.0) || draw.isNaN) {
				draw = o.mathRandom();
			}
			if (draw > 0.7) {
				skipOffset = gap;
			}
		}
		return HachureFill.lines(polygonList, gap, angle, ((skipOffset == 0.0) || skipOffset.isNaN) ? 1.0 : skipOffset, o.nodeMath, o.check);
	}

	static List<RoughOp> renderLines(List<RoughLine> lines, RoughOptions o) {
		o.budget.add((lines.length * RoughFiller.strokesPerLine(o)).toDouble());
		int t1283_c = (lines.length * RoughFiller.strokesPerLine(o)) * 2;
		List<RoughOp> ops = <RoughOp>[];
		List<RoughLine> t1284_l = lines;
		int t1285_n = t1284_l.length;
		for (int t1286_i = 0; t1286_i < t1285_n; t1286_i++) {
			RoughLine line = t1284_l[t1286_i];
			{
				o.check.tick();
				RoughRenderer.doubleLineFillOps(line.start.x, line.start.y, line.end.x, line.end.y, o, ops);
			}
		}
		return ops;
	}

	static int strokesPerLine(RoughOptions o) {
		return o.disableMultiStrokeFill ? 1 : 2;
	}

	static RoughOpSet hachureFillPolygons(List<List<RoughPoint?>?> polygonList, RoughOptions o) {
		return RoughOpSet(2, RoughFiller.renderLines(RoughFiller.polygonHachureLines(polygonList, o), o));
	}

	static RoughOpSet hatchFillPolygons(List<List<RoughPoint?>?> polygonList, RoughOptions o) {
		RoughOpSet set = RoughFiller.hachureFillPolygons(polygonList, o);
		RoughOptions t1287_new = o.copy();
		t1287_new.hachureAngle = o.hachureAngle + 90.0;
		RoughOpSet set2 = RoughFiller.hachureFillPolygons(polygonList, t1287_new);
		listAddRange(set.ops, set2.ops);
		return set;
	}
}
