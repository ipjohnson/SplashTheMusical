// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneMaterializedGeometryCrossingPairCandidate {
	late SwimlaneMaterializedGeometryCrossingPairFacts facts;
	late List<SwimlaneMaterializedGeometryCrossingSegment?> horizontal;
	late List<SwimlaneMaterializedGeometryCrossingSegment?> vertical;
	int totalBends = 0;
	double length = 0.0;
	late Int32List crossingsWith;
	int otherCrossings = 0;
	int sharedTrackConflictCount = -1;
	SwimlaneEdge? sharedTrackConflict = null;

	SwimlaneMaterializedGeometryCrossingPairCandidate(SwimlaneMaterializedGeometryCrossingPairFacts Facts, List<SwimlaneMaterializedGeometryCrossingSegment?> Horizontal, List<SwimlaneMaterializedGeometryCrossingSegment?> Vertical, int TotalBends, double Length, Int32List CrossingsWith, int OtherCrossings) {
		this.facts = Facts;
		this.horizontal = Horizontal;
		this.vertical = Vertical;
		this.totalBends = TotalBends;
		this.length = Length;
		this.crossingsWith = CrossingsWith;
		this.otherCrossings = OtherCrossings;
	}

	SwimlaneMaterializedGeometryCrossingPairCandidate._copy(SwimlaneMaterializedGeometryCrossingPairCandidate other) {
		this.facts = other.facts;
		this.horizontal = other.horizontal;
		this.vertical = other.vertical;
		this.totalBends = other.totalBends;
		this.length = other.length;
		this.crossingsWith = other.crossingsWith;
		this.otherCrossings = other.otherCrossings;
		this.sharedTrackConflictCount = other.sharedTrackConflictCount;
		this.sharedTrackConflict = other.sharedTrackConflict;
	}

	SwimlaneMaterializedGeometryCrossingPairCandidate copy() {
		return SwimlaneMaterializedGeometryCrossingPairCandidate._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneMaterializedGeometryCrossingPairCandidate && this.facts == other.facts && this.horizontal == other.horizontal && this.vertical == other.vertical && this.totalBends == other.totalBends && (this.length == other.length || (this.length.isNaN && other.length.isNaN)) && this.crossingsWith == other.crossingsWith && this.otherCrossings == other.otherCrossings && this.sharedTrackConflictCount == other.sharedTrackConflictCount && this.sharedTrackConflict == other.sharedTrackConflict;
	}

	@override
	int get hashCode => Object.hash(this.facts, this.horizontal, this.vertical, this.totalBends, this.length, this.crossingsWith, this.otherCrossings, this.sharedTrackConflictCount, this.sharedTrackConflict);

	List<SwimlanePoint> get path {
		return this.facts.path;
	}
}
