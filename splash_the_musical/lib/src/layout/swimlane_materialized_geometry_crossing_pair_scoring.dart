// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneMaterializedGeometryCrossingPairScoring {
	late SwimlaneMaterializedGeometryCrossingSnapshot current;
	int currentBends = 0;
	double currentLength = 0.0;
	late Map<SwimlaneEdge, int> baseBendsByEdge;
	late Map<SwimlaneEdge, double> baseLengthByEdge;

	SwimlaneMaterializedGeometryCrossingPairScoring(SwimlaneMaterializedGeometryCrossingSnapshot Current, int CurrentBends, double CurrentLength, Map<SwimlaneEdge, int> BaseBendsByEdge, Map<SwimlaneEdge, double> BaseLengthByEdge) {
		this.current = Current;
		this.currentBends = CurrentBends;
		this.currentLength = CurrentLength;
		this.baseBendsByEdge = BaseBendsByEdge;
		this.baseLengthByEdge = BaseLengthByEdge;
	}

	SwimlaneMaterializedGeometryCrossingPairScoring._copy(SwimlaneMaterializedGeometryCrossingPairScoring other) {
		this.current = other.current;
		this.currentBends = other.currentBends;
		this.currentLength = other.currentLength;
		this.baseBendsByEdge = other.baseBendsByEdge;
		this.baseLengthByEdge = other.baseLengthByEdge;
	}

	SwimlaneMaterializedGeometryCrossingPairScoring copy() {
		return SwimlaneMaterializedGeometryCrossingPairScoring._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneMaterializedGeometryCrossingPairScoring && this.current == other.current && this.currentBends == other.currentBends && (this.currentLength == other.currentLength || (this.currentLength.isNaN && other.currentLength.isNaN)) && this.baseBendsByEdge == other.baseBendsByEdge && this.baseLengthByEdge == other.baseLengthByEdge;
	}

	@override
	int get hashCode => Object.hash(this.current, this.currentBends, this.currentLength, this.baseBendsByEdge, this.baseLengthByEdge);
}
