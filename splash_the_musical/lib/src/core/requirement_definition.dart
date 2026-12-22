// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RequirementDefinition extends RequirementStatement {
	late final String name;
	int kind = 0;
	String? id = null;
	String? text = null;
	int? risk = null;
	int? verifyMethod = null;
	List<String>? classes = null;

	RequirementDefinition(String name, int kind) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if ((name ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: name");
		}
		this.name = name;
		this.kind = kind;
	}
}
