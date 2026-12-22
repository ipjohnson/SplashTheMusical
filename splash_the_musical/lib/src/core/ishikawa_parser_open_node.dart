// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaParserOpenNode {
	late IshikawaNode node;
	int level = 0;

	IshikawaParserOpenNode.ofIshikawaNodeInt(IshikawaNode Node, int Level) {
		this.node = Node;
		this.level = Level;
	}

	IshikawaParserOpenNode();

	IshikawaParserOpenNode._copy(IshikawaParserOpenNode other) {
		this.node = other.node;
		this.level = other.level;
	}

	IshikawaParserOpenNode copy() {
		return IshikawaParserOpenNode._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is IshikawaParserOpenNode && this.node == other.node && this.level == other.level;
	}

	@override
	int get hashCode => Object.hash(this.node, this.level);
}
