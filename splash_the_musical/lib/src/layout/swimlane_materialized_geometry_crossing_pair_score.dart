// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneMaterializedGeometryCrossingPairScore {
	late Map<SwimlaneEdge, List<SwimlanePoint>> replacements;
	int crossings = 0;
	int bends = 0;
	double length = 0.0;

	SwimlaneMaterializedGeometryCrossingPairScore(Map<SwimlaneEdge, List<SwimlanePoint>> Replacements, int Crossings, int Bends, double Length) {
		this.replacements = Replacements;
		this.crossings = Crossings;
		this.bends = Bends;
		this.length = Length;
	}

	SwimlaneMaterializedGeometryCrossingPairScore._copy(SwimlaneMaterializedGeometryCrossingPairScore other) {
		this.replacements = other.replacements;
		this.crossings = other.crossings;
		this.bends = other.bends;
		this.length = other.length;
	}

	SwimlaneMaterializedGeometryCrossingPairScore copy() {
		return SwimlaneMaterializedGeometryCrossingPairScore._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneMaterializedGeometryCrossingPairScore && this.replacements == other.replacements && this.crossings == other.crossings && this.bends == other.bends && (this.length == other.length || (this.length.isNaN && other.length.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.replacements, this.crossings, this.bends, this.length);
}
