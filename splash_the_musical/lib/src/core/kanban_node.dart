// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class KanbanNode {
	int indent = 0;
	String? id = null;
	String? description = null;
	int shape = 0;
	KanbanMetadata? metadata = null;
	String? icon = null;
	String? cssClasses = null;

	KanbanNode(int indent, String? id, String? description) {
		if (indent < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: indent");
		}
		if ((id == null) && (description == null)) {
			throw ArgumentError("ArgumentException: A kanban node has an id, a description or both.");
		}
		this.indent = indent;
		this.id = id;
		this.description = description;
	}
}
