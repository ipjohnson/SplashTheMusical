// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RadarCurvePath implements ISvgValue {
	late List<ShapePoint?> points;
	double tension = 0.0;

	RadarCurvePath.ofShapePointArrayDouble(List<ShapePoint?> Points, double Tension) {
		this.points = Points;
		this.tension = Tension;
	}

	RadarCurvePath();

	RadarCurvePath._copy(RadarCurvePath other) {
		this.points = other.points;
		this.tension = other.tension;
	}

	RadarCurvePath copy() {
		return RadarCurvePath._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RadarCurvePath && this.points == other.points && (this.tension == other.tension || (this.tension.isNaN && other.tension.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.points, this.tension);

	bool tryFormat(Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		SvgText text = SvgText.ofCharSpan(destination_a, destination_o, destination_n);
		int n = this.points.length;
		text.appendCharSpan(chars("M"), 0, 1);
		text.appendDouble(this.points[0]!.x);
		text.appendCharSpan(chars(","), 0, 1);
		text.appendDouble(this.points[0]!.y);
		for (int i = 0; i < n; i++) {
			(ShapePoint, ShapePoint, ShapePoint) t13759_t = this.segment(i);
			ShapePoint c1 = t13759_t.$1;
			ShapePoint c2 = t13759_t.$2;
			ShapePoint end = t13759_t.$3;
			text.appendCharSpan(chars(" C"), 0, 2);
			text.appendDouble(c1.x);
			text.appendCharSpan(chars(","), 0, 1);
			text.appendDouble(c1.y);
			text.appendCharSpan(chars(" "), 0, 1);
			text.appendDouble(c2.x);
			text.appendCharSpan(chars(","), 0, 1);
			text.appendDouble(c2.y);
			text.appendCharSpan(chars(" "), 0, 1);
			text.appendDouble(end.x);
			text.appendCharSpan(chars(","), 0, 1);
			text.appendDouble(end.y);
		}
		text.appendCharSpan(chars(" Z"), 0, 2);
		written[0] = text.length;
		return !text.overflowed;
	}

	(ShapePoint, ShapePoint, ShapePoint) segment(int i) {
		int n = this.points.length;
		ShapePoint p0 = this.points[((i - 1) + n).remainder(n)]!;
		ShapePoint p1 = this.points[i]!;
		ShapePoint p2 = this.points[(i + 1).remainder(n)]!;
		ShapePoint p3 = this.points[(i + 2).remainder(n)]!;
		ShapePoint c1 = ShapePoint.ofDoubleDouble(p1.x + ((p2.x - p0.x) * this.tension), p1.y + ((p2.y - p0.y) * this.tension));
		ShapePoint c2 = ShapePoint.ofDoubleDouble(p2.x - ((p3.x - p1.x) * this.tension), p2.y - ((p3.y - p1.y) * this.tension));
		return (c1, c2, p2);
	}
}
