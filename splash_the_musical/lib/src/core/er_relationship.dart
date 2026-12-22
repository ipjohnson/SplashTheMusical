// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ErRelationship extends ErStatement {
	late final String entityA;
	late final String entityB;
	late final String role;
	int cardinalityA = 0;
	int cardinalityB = 0;
	bool identifying = true;
	List<String>? classesA = null;
	List<String>? classesB = null;

	ErRelationship(String entityA, String entityB, String role) {
		if (entityA == null) {
			throw ArgumentError("ArgumentNullException: entityA");
		}
		if ((entityA ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: entityA");
		}
		if (entityB == null) {
			throw ArgumentError("ArgumentNullException: entityB");
		}
		if ((entityB ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: entityB");
		}
		if (role == null) {
			throw ArgumentError("ArgumentNullException: role");
		}
		this.entityA = entityA;
		this.entityB = entityB;
		this.role = role;
	}
}
