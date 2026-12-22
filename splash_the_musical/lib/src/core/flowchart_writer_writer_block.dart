// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartWriterWriterBlock {
	late FlowchartSubgraph subgraph;
	bool continuation = false;
	late List<FlowchartWriterWriterBlock> children;

	FlowchartWriterWriterBlock(FlowchartSubgraph Subgraph, bool Continuation, List<FlowchartWriterWriterBlock> Children) {
		this.subgraph = Subgraph;
		this.continuation = Continuation;
		this.children = Children;
	}

	FlowchartWriterWriterBlock._copy(FlowchartWriterWriterBlock other) {
		this.subgraph = other.subgraph;
		this.continuation = other.continuation;
		this.children = other.children;
	}

	FlowchartWriterWriterBlock copy() {
		return FlowchartWriterWriterBlock._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartWriterWriterBlock && this.subgraph == other.subgraph && this.continuation == other.continuation && this.children == other.children;
	}

	@override
	int get hashCode => Object.hash(this.subgraph, this.continuation, this.children);
}
