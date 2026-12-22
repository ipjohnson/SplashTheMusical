// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneMaterializedGeometryCrossingPairOption {
	late SwimlaneEdge edge;
	late List<SwimlaneMaterializedGeometryCrossingPairCandidate> candidates;

	SwimlaneMaterializedGeometryCrossingPairOption(SwimlaneEdge Edge, List<SwimlaneMaterializedGeometryCrossingPairCandidate> Candidates) {
		this.edge = Edge;
		this.candidates = Candidates;
	}

	SwimlaneMaterializedGeometryCrossingPairOption._copy(SwimlaneMaterializedGeometryCrossingPairOption other) {
		this.edge = other.edge;
		this.candidates = other.candidates;
	}

	SwimlaneMaterializedGeometryCrossingPairOption copy() {
		return SwimlaneMaterializedGeometryCrossingPairOption._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneMaterializedGeometryCrossingPairOption && this.edge == other.edge && this.candidates == other.candidates;
	}

	@override
	int get hashCode => Object.hash(this.edge, this.candidates);
}
