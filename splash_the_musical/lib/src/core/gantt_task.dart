// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttTask extends GanttStatement {
	late final String name;
	late final String data;

	GanttTask(String name, String data) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if ((name ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: name");
		}
		if (data == null) {
			throw ArgumentError("ArgumentNullException: data");
		}
		if ((data ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: data");
		}
		this.name = name;
		this.data = data;
	}
}
