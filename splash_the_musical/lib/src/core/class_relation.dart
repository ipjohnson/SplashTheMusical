// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassRelation extends ClassStatement {
	late final String from;
	late final String to;
	int fromEnd = 0;
	int toEnd = 0;
	int line = 0;
	String? fromCardinality = null;
	String? toCardinality = null;
	String? label = null;

	ClassRelation(String from, String to) {
		if (from == null) {
			throw ArgumentError("ArgumentNullException: from");
		}
		if ((from ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: from");
		}
		if (to == null) {
			throw ArgumentError("ArgumentNullException: to");
		}
		if ((to ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: to");
		}
		this.from = from;
		this.to = to;
	}
}
