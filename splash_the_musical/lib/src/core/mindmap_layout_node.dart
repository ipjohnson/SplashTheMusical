// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MindmapLayoutNode {
	late FlowNode node;
	double? width = null;
	double? height = null;

	MindmapLayoutNode.ofFlowNodeNullableDoubleNullableDouble(FlowNode Node, double? Width, double? Height) {
		this.node = Node;
		this.width = Width;
		this.height = Height;
	}

	MindmapLayoutNode();

	MindmapLayoutNode._copy(MindmapLayoutNode other) {
		this.node = other.node;
		this.width = other.width;
		this.height = other.height;
	}

	MindmapLayoutNode copy() {
		return MindmapLayoutNode._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MindmapLayoutNode && this.node == other.node && (this.width == other.width || ((this.width?.isNaN ?? false) && (other.width?.isNaN ?? false))) && (this.height == other.height || ((this.height?.isNaN ?? false) && (other.height?.isNaN ?? false)));
	}

	@override
	int get hashCode => Object.hash(this.node, this.width, this.height);
}
