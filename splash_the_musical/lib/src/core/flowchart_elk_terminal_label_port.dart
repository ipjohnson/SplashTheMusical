// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartElkTerminalLabelPort {
	late FlowEdge edge;
	late PathPoint start;
	late PathPoint end;

	FlowchartElkTerminalLabelPort.ofFlowEdgePathPointPathPoint(FlowEdge Edge, PathPoint Start, PathPoint End) {
		this.edge = Edge;
		this.start = Start;
		this.end = End;
	}

	FlowchartElkTerminalLabelPort();

	FlowchartElkTerminalLabelPort._copy(FlowchartElkTerminalLabelPort other) {
		this.edge = other.edge;
		this.start = other.start;
		this.end = other.end;
	}

	FlowchartElkTerminalLabelPort copy() {
		return FlowchartElkTerminalLabelPort._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartElkTerminalLabelPort && this.edge == other.edge && this.start == other.start && this.end == other.end;
	}

	@override
	int get hashCode => Object.hash(this.edge, this.start, this.end);
}
