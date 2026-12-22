// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RequirementRelationship extends RequirementStatement {
	late final String source;
	late final String target;
	int type = 0;

	RequirementRelationship(String source, String target, int type) {
		if (source == null) {
			throw ArgumentError("ArgumentNullException: source");
		}
		if ((source ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: source");
		}
		if (target == null) {
			throw ArgumentError("ArgumentNullException: target");
		}
		if ((target ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: target");
		}
		this.source = source;
		this.target = target;
		this.type = type;
	}
}
