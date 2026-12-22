// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateDataEdge {
	late final String id;
	late final String start;
	late final String end;
	late final String arrowTypeEnd;
	String label = "";
	bool isNoteEdge = false;

	StateDataEdge(String id, String start, String end, String arrowTypeEnd) {
		this.id = id;
		this.start = start;
		this.end = end;
		this.arrowTypeEnd = arrowTypeEnd;
	}
}
