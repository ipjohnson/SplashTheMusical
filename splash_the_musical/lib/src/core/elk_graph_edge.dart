// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ElkGraphEdge {
	late FlowEdge edge;
	late String source;
	late String target;
	final List<ElkGraphLabel> labels = <ElkGraphLabel>[];
	bool layoutReversed = false;
	int declared = 0;

	String get id {
		return this.edge.id;
	}
}
