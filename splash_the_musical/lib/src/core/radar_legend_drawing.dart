// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RadarLegendDrawing {
	int index = 0;
	late String label;
	late ShapePoint at;

	RadarLegendDrawing.ofIntStringShapePoint(int Index, String Label, ShapePoint At) {
		this.index = Index;
		this.label = Label;
		this.at = At;
	}

	RadarLegendDrawing();

	RadarLegendDrawing._copy(RadarLegendDrawing other) {
		this.index = other.index;
		this.label = other.label;
		this.at = other.at;
	}

	RadarLegendDrawing copy() {
		return RadarLegendDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RadarLegendDrawing && this.index == other.index && this.label == other.label && this.at == other.at;
	}

	@override
	int get hashCode => Object.hash(this.index, this.label, this.at);
}
