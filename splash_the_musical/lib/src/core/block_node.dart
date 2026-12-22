// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class BlockNode extends BlockStatement {
	late final String id;
	String? label = null;
	int shape = 0;
	List<String>? directions = null;
	int width = 1;

	BlockNode(String id) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		if ((id ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: id");
		}
		this.id = id;
	}
}
