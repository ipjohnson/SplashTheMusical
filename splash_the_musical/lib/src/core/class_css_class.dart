// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassCssClass extends ClassStatement {
	late final String ids;
	late final String className;

	ClassCssClass(String ids, String className) {
		if (ids == null) {
			throw ArgumentError("ArgumentNullException: ids");
		}
		if (className == null) {
			throw ArgumentError("ArgumentNullException: className");
		}
		if ((className ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: className");
		}
		this.ids = ids;
		this.className = className;
	}
}
