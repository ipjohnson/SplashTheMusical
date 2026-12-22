// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SvgPoints implements ISvgValue {
	late List<ShapePoint> points;

	SvgPoints.ofIReadOnlyList(List<ShapePoint> points) {
		this.points = points;
	}

	SvgPoints();

	SvgPoints._copy(SvgPoints other) {
		this.points = other.points;
	}

	SvgPoints copy() {
		return SvgPoints._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SvgPoints && this.points == other.points;
	}

	@override
	int get hashCode => this.points.hashCode;

	bool tryFormat(Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		SvgText text = SvgText.ofCharSpan(destination_a, destination_o, destination_n);
		for (int i = 0; i < this.points.length; i++) {
			if (i > 0) {
				text.appendCharSpan(chars(" "), 0, 1);
			}
			text.appendDouble(this.points[i].x);
			text.appendCharSpan(chars(","), 0, 1);
			text.appendDouble(this.points[i].y);
		}
		written[0] = text.length;
		return !text.overflowed;
	}
}
