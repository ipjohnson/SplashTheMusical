// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RadarRingPoints implements ISvgValue {
	late List<ShapePoint?> directions;
	double radius = 0.0;

	RadarRingPoints.ofShapePointArrayDouble(List<ShapePoint?> Directions, double Radius) {
		this.directions = Directions;
		this.radius = Radius;
	}

	RadarRingPoints();

	RadarRingPoints._copy(RadarRingPoints other) {
		this.directions = other.directions;
		this.radius = other.radius;
	}

	RadarRingPoints copy() {
		return RadarRingPoints._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RadarRingPoints && this.directions == other.directions && (this.radius == other.radius || (this.radius.isNaN && other.radius.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.directions, this.radius);

	bool tryFormat(Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		SvgText text = SvgText.ofCharSpan(destination_a, destination_o, destination_n);
		for (int i = 0; i < this.directions.length; i++) {
			if (i > 0) {
				text.appendCharSpan(chars(" "), 0, 1);
			}
			text.appendDouble(this.radius * this.directions[i]!.x);
			text.appendCharSpan(chars(","), 0, 1);
			text.appendDouble(this.radius * this.directions[i]!.y);
		}
		written[0] = text.length;
		return !text.overflowed;
	}
}
