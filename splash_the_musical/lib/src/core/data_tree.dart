// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DataTree {
	late final DataNode root;
	late final List<DataNode> definitions;

	DataTree(DataNode root, List<DataNode> definitions) {
		this.root = root;
		this.definitions = definitions;
	}
}
