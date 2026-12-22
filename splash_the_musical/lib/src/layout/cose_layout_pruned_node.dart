// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CoseLayoutPrunedNode {
	late CoseNode node;
	late CoseEdge edge;
	late CoseGraph owner;

	CoseLayoutPrunedNode.ofCoseNodeCoseEdgeCoseGraph(CoseNode Node, CoseEdge Edge, CoseGraph Owner) {
		this.node = Node;
		this.edge = Edge;
		this.owner = Owner;
	}

	CoseLayoutPrunedNode();

	CoseLayoutPrunedNode._copy(CoseLayoutPrunedNode other) {
		this.node = other.node;
		this.edge = other.edge;
		this.owner = other.owner;
	}

	CoseLayoutPrunedNode copy() {
		return CoseLayoutPrunedNode._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CoseLayoutPrunedNode && this.node == other.node && this.edge == other.edge && this.owner == other.owner;
	}

	@override
	int get hashCode => Object.hash(this.node, this.edge, this.owner);
}
