// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ErAttribute {
	late final String type;
	late final String name;
	List<String> keys = <String>[];
	String? comment = null;

	ErAttribute(String type, String name) {
		if (type == null) {
			throw ArgumentError("ArgumentNullException: type");
		}
		if ((type ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: type");
		}
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if ((name ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: name");
		}
		this.type = type;
		this.name = name;
	}
}
