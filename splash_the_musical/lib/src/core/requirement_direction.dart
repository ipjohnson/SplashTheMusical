// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RequirementDirection extends RequirementStatement {
	late final String direction;

	RequirementDirection(String direction) {
		if (direction == null) {
			throw ArgumentError("ArgumentNullException: direction");
		}
		if ((direction ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: direction");
		}
		this.direction = direction;
	}
}
