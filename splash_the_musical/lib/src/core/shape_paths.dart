// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ShapePaths {

	static String fromPoints(List<ShapePoint> points, bool close) {
		StringBuffer text = StringBuffer();
		for (int i = 0; i < points.length; i++) {
			((((((text..write(((i == 0) ? "M" : " L") ?? "")))..write(ShapePaths.n(points[i].x) ?? "")))..writeCharCode(44))..write(ShapePaths.n(points[i].y) ?? ""));
		}
		if (close) {
			(text..write(((points.length == 0) ? "Z" : " Z") ?? ""));
		}
		return text.toString();
	}

	static List<ShapePoint> sineWave(double x1, double y1, double x2, double y2, double amplitude, double cycles) {
		int steps = 50;
		List<ShapePoint> points = <ShapePoint>[];
		double deltaX = x2 - x1;
		double deltaY = y2 - y1;
		double cycleLength = deltaX / cycles;
		double frequency = 6.283185307179586 / cycleLength;
		double midY = y1 + (deltaY / 2.0);
		for (int i = 0; i <= 50; i++) {
			double t = (i.toDouble()) / 50.0;
			double x = x1 + (t * deltaX);
			points.add(ShapePoint.ofDoubleDouble(x, midY + (amplitude * JsMath.sin(frequency * (x - x1)))));
		}
		return points;
	}

	static List<ShapePoint> circlePoints(double centerX, double centerY, double radius, int count, double startAngle, double endAngle, bool negate) {
		List<ShapePoint> points = <ShapePoint>[];
		double start = (startAngle * 3.141592653589793) / 180.0;
		double end = (endAngle * 3.141592653589793) / 180.0;
		double step = (end - start) / ((count - 1).toDouble());
		for (int i = 0; i < count; i++) {
			double angle = start + ((i.toDouble()) * step);
			double x = centerX + (radius * JsMath.cos(angle));
			double y = centerY + (radius * JsMath.sin(angle));
			points.add(negate ? (ShapePoint.ofDoubleDouble(-x, -y)) : (ShapePoint.ofDoubleDouble(x, y)));
		}
		return points;
	}

	static String roundedRect(double x, double y, double width, double height, double radius) {
		return ShapePaths.join(<Object?>["M", x + radius, y, "H", (x + width) - radius, "A", radius, radius, 0.0, 0.0, 1.0, x + width, y + radius, "V", (y + height) - radius, "A", radius, radius, 0.0, 0.0, 1.0, (x + width) - radius, y + height, "H", x + radius, "A", radius, radius, 0.0, 0.0, 1.0, x, (y + height) - radius, "V", y + radius, "A", radius, radius, 0.0, 0.0, 1.0, x + radius, y, "Z"], 0, 44);
	}

	static String join(List<Object?> parts_a, int parts_o, int parts_n) {
		StringBuffer text = StringBuffer();
		List<Object?> t21266_a = parts_a;
		int t21267_o = parts_o;
		int t21268_n = parts_n;
		for (int t21269_i = 0; t21269_i < t21268_n; t21269_i++) {
			Object part_ = t21266_a[t21267_o + t21269_i]!;
			{
				if (text.length > 0) {
					(text..writeCharCode(32));
				}
				(text..write(((part_ is double) ? ShapePaths.n(part_ as double) : (part_ as String)) ?? ""));
			}
		}
		return text.toString();
	}

	static String n(double value) {
		return JsNumber.toString_(value);
	}
}
