// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneMaterializedGeometryCrossingSnapshot {
	int count = 0;
	late List<SwimlaneMaterializedGeometryCrossingEdgePair> pairs;
	late Set<SwimlaneEdge> edgeSet;
	late List<SwimlaneEdge> edges;

	SwimlaneMaterializedGeometryCrossingSnapshot(int Count, List<SwimlaneMaterializedGeometryCrossingEdgePair> Pairs, Set<SwimlaneEdge> EdgeSet, List<SwimlaneEdge> Edges) {
		this.count = Count;
		this.pairs = Pairs;
		this.edgeSet = EdgeSet;
		this.edges = Edges;
	}

	SwimlaneMaterializedGeometryCrossingSnapshot._copy(SwimlaneMaterializedGeometryCrossingSnapshot other) {
		this.count = other.count;
		this.pairs = other.pairs;
		this.edgeSet = other.edgeSet;
		this.edges = other.edges;
	}

	SwimlaneMaterializedGeometryCrossingSnapshot copy() {
		return SwimlaneMaterializedGeometryCrossingSnapshot._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneMaterializedGeometryCrossingSnapshot && this.count == other.count && this.pairs == other.pairs && this.edgeSet == other.edgeSet && this.edges == other.edges;
	}

	@override
	int get hashCode => Object.hash(this.count, this.pairs, this.edgeSet, this.edges);
}
