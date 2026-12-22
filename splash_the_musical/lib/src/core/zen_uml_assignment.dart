// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlAssignment {
	late final String assignee;
	String? type = null;

	ZenUmlAssignment(String assignee) {
		if (assignee == null) {
			throw ArgumentError("ArgumentNullException: assignee");
		}
		if ((assignee ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: assignee");
		}
		this.assignee = assignee;
	}
}
