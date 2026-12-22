// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MarkupDocument {
	bool hasDeclaration = false;
	late final List<MarkupNode> nodes;
	late final MarkupNode root;

	MarkupDocument(bool hasDeclaration, List<MarkupNode> nodes, MarkupNode root) {
		this.hasDeclaration = hasDeclaration;
		this.nodes = nodes;
		this.root = root;
	}
}
