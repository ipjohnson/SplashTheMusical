// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreeViewParserOpenNode {
	late TreeViewNode node;
	int level = 0;

	TreeViewParserOpenNode.ofTreeViewNodeInt(TreeViewNode Node, int Level) {
		this.node = Node;
		this.level = Level;
	}

	TreeViewParserOpenNode();

	TreeViewParserOpenNode._copy(TreeViewParserOpenNode other) {
		this.node = other.node;
		this.level = other.level;
	}

	TreeViewParserOpenNode copy() {
		return TreeViewParserOpenNode._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is TreeViewParserOpenNode && this.node == other.node && this.level == other.level;
	}

	@override
	int get hashCode => Object.hash(this.node, this.level);
}
