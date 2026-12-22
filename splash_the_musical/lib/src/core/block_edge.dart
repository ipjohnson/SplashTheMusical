// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class BlockEdge extends BlockStatement {
	late final List<BlockNode> nodes;
	late final List<BlockLink> links;

	BlockEdge.ofBlockNodeBlockLinkBlockNode(BlockNode start, BlockLink link, BlockNode end) {
		this.initOfListList(<BlockNode>[start, end], <BlockLink>[link]);
	}

	BlockEdge.ofListList(List<BlockNode> nodes, List<BlockLink> links) {
		this.initOfListList(nodes, links);
	}

	void initOfListList(List<BlockNode> nodes, List<BlockLink> links) {
		if (nodes == null) {
			throw ArgumentError("ArgumentNullException: nodes");
		}
		if (links == null) {
			throw ArgumentError("ArgumentNullException: links");
		}
		this.nodes = nodes;
		this.links = links;
	}
}
