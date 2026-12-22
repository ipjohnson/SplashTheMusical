// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneCoordinatesGapLabel {
	late String labelId;
	late String start;
	late String end;
	int gap = 0;
	bool crossesLanes = false;

	SwimlaneCoordinatesGapLabel(String LabelId, String Start, String End, int Gap, bool CrossesLanes) {
		this.labelId = LabelId;
		this.start = Start;
		this.end = End;
		this.gap = Gap;
		this.crossesLanes = CrossesLanes;
	}

	SwimlaneCoordinatesGapLabel._copy(SwimlaneCoordinatesGapLabel other) {
		this.labelId = other.labelId;
		this.start = other.start;
		this.end = other.end;
		this.gap = other.gap;
		this.crossesLanes = other.crossesLanes;
	}

	SwimlaneCoordinatesGapLabel copy() {
		return SwimlaneCoordinatesGapLabel._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneCoordinatesGapLabel && this.labelId == other.labelId && this.start == other.start && this.end == other.end && this.gap == other.gap && this.crossesLanes == other.crossesLanes;
	}

	@override
	int get hashCode => Object.hash(this.labelId, this.start, this.end, this.gap, this.crossesLanes);
}
