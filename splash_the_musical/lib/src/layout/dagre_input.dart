// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class DagreInput {
	late DagreOptions options;
	late List<DagreNodeInput> nodes;
	late List<DagreEdgeInput> edges;

	DagreInput(DagreOptions Options, List<DagreNodeInput> Nodes, List<DagreEdgeInput> Edges) {
		this.options = Options;
		this.nodes = Nodes;
		this.edges = Edges;
	}

	DagreInput._copy(DagreInput other) {
		this.options = other.options;
		this.nodes = other.nodes;
		this.edges = other.edges;
	}

	DagreInput copy() {
		return DagreInput._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DagreInput && this.options == other.options && this.nodes == other.nodes && this.edges == other.edges;
	}

	@override
	int get hashCode => Object.hash(this.options, this.nodes, this.edges);
}
