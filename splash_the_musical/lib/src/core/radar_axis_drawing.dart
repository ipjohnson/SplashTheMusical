// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RadarAxisDrawing {
	late String label;
	late ShapePoint end;
	late ShapePoint labelAt;
	late String anchor;
	late String baseline;

	RadarAxisDrawing.ofStringShapePointShapePointStringString(String Label, ShapePoint End, ShapePoint LabelAt, String Anchor, String Baseline) {
		this.label = Label;
		this.end = End;
		this.labelAt = LabelAt;
		this.anchor = Anchor;
		this.baseline = Baseline;
	}

	RadarAxisDrawing();

	RadarAxisDrawing._copy(RadarAxisDrawing other) {
		this.label = other.label;
		this.end = other.end;
		this.labelAt = other.labelAt;
		this.anchor = other.anchor;
		this.baseline = other.baseline;
	}

	RadarAxisDrawing copy() {
		return RadarAxisDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RadarAxisDrawing && this.label == other.label && this.end == other.end && this.labelAt == other.labelAt && this.anchor == other.anchor && this.baseline == other.baseline;
	}

	@override
	int get hashCode => Object.hash(this.label, this.end, this.labelAt, this.anchor, this.baseline);
}
