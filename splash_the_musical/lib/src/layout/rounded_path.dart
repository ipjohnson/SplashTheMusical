// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class RoundedPath {
	static const double Radius = 5.0;

	static void write(List<PathPoint?> points_a, int points_o, int points_n, double radius, StringBuffer text) {
		if (points_n < 2) {
			return;
		}
		PathWriter path = PathWriter.ofStringBuilderNullableInt(text, null);
		for (int i = 0; i < points_n; i++) {
			PathPoint current = points_a[points_o + i]!;
			if (i == 0) {
				path.moveTo(current.x, current.y);
				continue;
			}
			if (i == (points_n - 1)) {
				path.lineTo(current.x, current.y);
				continue;
			}
			PathPoint previous = points_a[points_o + (i - 1)]!;
			PathPoint next = points_a[points_o + (i + 1)]!;
			double dx1 = current.x - previous.x;
			double dy1 = current.y - previous.y;
			double dx2 = next.x - current.x;
			double dy2 = next.y - current.y;
			double length1 = JsMath.hypot(dx1, dy1);
			double length2 = JsMath.hypot(dx2, dy2);
			if ((length1 < 1E-05) || (length2 < 1E-05)) {
				path.lineTo(current.x, current.y);
				continue;
			}
			double nx1 = dx1 / length1;
			double ny1 = dy1 / length1;
			double nx2 = dx2 / length2;
			double ny2 = dy2 / length2;
			double dot = (nx1 * nx2) + (ny1 * ny2);
			double angle = JsMath.acos(math.max(-1.0, math.min(1.0, dot)));
			if ((angle < 1E-05) || ((3.141592653589793 - angle).abs() < 1E-05)) {
				path.lineTo(current.x, current.y);
				continue;
			}
			double cut = math.min(math.min(radius / JsMath.sin(angle / 2.0), length1 / 2.0), length2 / 2.0);
			path.lineTo(current.x - (nx1 * cut), current.y - (ny1 * cut));
			(text..writeCharCode(81));
			path.number(current.x);
			(text..writeCharCode(44));
			path.number(current.y);
			(text..writeCharCode(32));
			path.number(current.x + (nx2 * cut));
			(text..writeCharCode(44));
			path.number(current.y + (ny2 * cut));
		}
	}
}
