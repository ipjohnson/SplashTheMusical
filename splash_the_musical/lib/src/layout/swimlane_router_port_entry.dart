// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneRouterPortEntry {
	int edgeIdx = 0;
	double oppositeCoord = 0.0;

	SwimlaneRouterPortEntry.ofIntDouble(int EdgeIdx, double OppositeCoord) {
		this.edgeIdx = EdgeIdx;
		this.oppositeCoord = OppositeCoord;
	}

	SwimlaneRouterPortEntry();

	SwimlaneRouterPortEntry._copy(SwimlaneRouterPortEntry other) {
		this.edgeIdx = other.edgeIdx;
		this.oppositeCoord = other.oppositeCoord;
	}

	SwimlaneRouterPortEntry copy() {
		return SwimlaneRouterPortEntry._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneRouterPortEntry && this.edgeIdx == other.edgeIdx && (this.oppositeCoord == other.oppositeCoord || (this.oppositeCoord.isNaN && other.oppositeCoord.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.edgeIdx, this.oppositeCoord);
}
