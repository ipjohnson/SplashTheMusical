// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneLabelAnchoringSegmentLite {
	late String edgeId;
	late SwimlanePoint p1;
	late SwimlanePoint p2;

	SwimlaneLabelAnchoringSegmentLite(String EdgeId, SwimlanePoint P1, SwimlanePoint P2) {
		this.edgeId = EdgeId;
		this.p1 = P1;
		this.p2 = P2;
	}

	SwimlaneLabelAnchoringSegmentLite._copy(SwimlaneLabelAnchoringSegmentLite other) {
		this.edgeId = other.edgeId;
		this.p1 = other.p1;
		this.p2 = other.p2;
	}

	SwimlaneLabelAnchoringSegmentLite copy() {
		return SwimlaneLabelAnchoringSegmentLite._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneLabelAnchoringSegmentLite && this.edgeId == other.edgeId && this.p1 == other.p1 && this.p2 == other.p2;
	}

	@override
	int get hashCode => Object.hash(this.edgeId, this.p1, this.p2);
}
