// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class DotFiller {

	static RoughOpSet fillPolygons(List<List<RoughPoint?>?> polygonList, RoughOptions o) {
		RoughOptions t1261_new = o.copy();
		t1261_new.hachureAngle = 0.0;
		o = t1261_new;
		List<RoughLine> lines = RoughFiller.polygonHachureLines(polygonList, o);
		return DotFiller.dotsOnLines(lines, o);
	}

	static RoughOpSet dotsOnLines(List<RoughLine> lines, RoughOptions o) {
		List<RoughOp> ops = <RoughOp>[];
		double gap = o.hachureGap;
		if (gap < 0.0) {
			gap = o.strokeWidth * 4.0;
		}
		gap = math.max(gap, 0.1);
		double fweight = o.fillWeight;
		if (fweight < 0.0) {
			fweight = o.strokeWidth / 2.0;
		}
		double ro = gap / 4.0;
		List<RoughLine> t1262_l = lines;
		int t1263_n = t1262_l.length;
		for (int t1264_i = 0; t1264_i < t1263_n; t1264_i++) {
			RoughLine line = t1262_l[t1264_i];
			{
				double length = line.length;
				double dl = length / gap;
				double count = dl.ceilToDouble() - 1.0;
				double offset = length - (count * gap);
				double x = ((line.start.x + line.end.x) / 2.0) - (gap / 4.0);
				double minY = math.min(line.start.y, line.end.y);
				o.budget.add(count);
				for (int i = 0; (i.toDouble()) < count; i++) {
					o.check.tick();
					double y = (minY + offset) + ((i.toDouble()) * gap);
					double cx = (x - ro) + ((o.mathRandom() * 2.0) * ro);
					double cy = (y - ro) + ((o.mathRandom() * 2.0) * ro);
					listAddRange(ops, RoughRenderer.ellipse(cx, cy, fweight, fweight, o).ops);
				}
			}
		}
		return RoughOpSet(2, ops);
	}
}
