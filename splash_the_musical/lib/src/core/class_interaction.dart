// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassInteraction extends ClassStatement {
	int kind = 0;
	late final String className;
	late final String target;
	String? arguments_ = null;
	String? tooltip = null;
	String? linkTarget = null;

	ClassInteraction(int kind, String className, String target) {
		if (className == null) {
			throw ArgumentError("ArgumentNullException: className");
		}
		if ((className ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: className");
		}
		if (target == null) {
			throw ArgumentError("ArgumentNullException: target");
		}
		this.kind = kind;
		this.className = className;
		this.target = target;
	}
}
