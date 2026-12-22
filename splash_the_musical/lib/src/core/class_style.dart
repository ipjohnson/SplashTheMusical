// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ClassStyle extends ClassStatement {
	late final String id;
	late final List<String> styles;

	ClassStyle(String id, List<String> styles) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		if ((id ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: id");
		}
		if (styles == null) {
			throw ArgumentError("ArgumentNullException: styles");
		}
		this.id = id;
		this.styles = styles;
	}
}
