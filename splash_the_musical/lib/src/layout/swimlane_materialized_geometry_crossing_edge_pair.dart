// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneMaterializedGeometryCrossingEdgePair {
	late SwimlaneEdge first;
	late SwimlaneEdge second;
	int count = 0;

	SwimlaneMaterializedGeometryCrossingEdgePair(SwimlaneEdge First, SwimlaneEdge Second, int Count) {
		this.first = First;
		this.second = Second;
		this.count = Count;
	}

	SwimlaneMaterializedGeometryCrossingEdgePair._copy(SwimlaneMaterializedGeometryCrossingEdgePair other) {
		this.first = other.first;
		this.second = other.second;
		this.count = other.count;
	}

	SwimlaneMaterializedGeometryCrossingEdgePair copy() {
		return SwimlaneMaterializedGeometryCrossingEdgePair._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneMaterializedGeometryCrossingEdgePair && this.first == other.first && this.second == other.second && this.count == other.count;
	}

	@override
	int get hashCode => Object.hash(this.first, this.second, this.count);
}
