// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartDroppedMember {
	late String node;
	late String keptBy;
	late String droppedFrom;

	FlowchartDroppedMember(String Node, String KeptBy, String DroppedFrom) {
		this.node = Node;
		this.keptBy = KeptBy;
		this.droppedFrom = DroppedFrom;
	}

	FlowchartDroppedMember._copy(FlowchartDroppedMember other) {
		this.node = other.node;
		this.keptBy = other.keptBy;
		this.droppedFrom = other.droppedFrom;
	}

	FlowchartDroppedMember copy() {
		return FlowchartDroppedMember._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartDroppedMember && this.node == other.node && this.keptBy == other.keptBy && this.droppedFrom == other.droppedFrom;
	}

	@override
	int get hashCode => Object.hash(this.node, this.keptBy, this.droppedFrom);
}
