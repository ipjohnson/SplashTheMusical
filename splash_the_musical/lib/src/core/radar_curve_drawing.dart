// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RadarCurveDrawing {
	int index = 0;
	late String label;
	late List<ShapePoint?> points;

	RadarCurveDrawing.ofIntStringShapePointArray(int Index, String Label, List<ShapePoint?> Points) {
		this.index = Index;
		this.label = Label;
		this.points = Points;
	}

	RadarCurveDrawing();

	RadarCurveDrawing._copy(RadarCurveDrawing other) {
		this.index = other.index;
		this.label = other.label;
		this.points = other.points;
	}

	RadarCurveDrawing copy() {
		return RadarCurveDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RadarCurveDrawing && this.index == other.index && this.label == other.label && this.points == other.points;
	}

	@override
	int get hashCode => Object.hash(this.index, this.label, this.points);
}
