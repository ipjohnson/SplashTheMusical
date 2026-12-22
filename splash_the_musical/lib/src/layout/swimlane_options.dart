// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneOptions {
	double nodeGap = 40.0;
	double layerGap = 100.0;
	bool ignoreCrossLaneEdges = true;
	bool optimizeRanksByCrossings = true;
	bool automaticLaneOrdering = false;
	String direction = "TB";

	SwimlaneOptions();

	SwimlaneOptions._copy(SwimlaneOptions other) {
		this.nodeGap = other.nodeGap;
		this.layerGap = other.layerGap;
		this.ignoreCrossLaneEdges = other.ignoreCrossLaneEdges;
		this.optimizeRanksByCrossings = other.optimizeRanksByCrossings;
		this.automaticLaneOrdering = other.automaticLaneOrdering;
		this.direction = other.direction;
	}

	SwimlaneOptions copy() {
		return SwimlaneOptions._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneOptions && (this.nodeGap == other.nodeGap || (this.nodeGap.isNaN && other.nodeGap.isNaN)) && (this.layerGap == other.layerGap || (this.layerGap.isNaN && other.layerGap.isNaN)) && this.ignoreCrossLaneEdges == other.ignoreCrossLaneEdges && this.optimizeRanksByCrossings == other.optimizeRanksByCrossings && this.automaticLaneOrdering == other.automaticLaneOrdering && this.direction == other.direction;
	}

	@override
	int get hashCode => Object.hash(this.nodeGap, this.layerGap, this.ignoreCrossLaneEdges, this.optimizeRanksByCrossings, this.automaticLaneOrdering, this.direction);
}
