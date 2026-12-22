// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4Argument {
	String? name = null;
	late final String value;

	C4Argument.ofString(String value) {
		if (value == null) {
			throw ArgumentError("ArgumentNullException: value");
		}
		this.value = value;
	}

	C4Argument.ofStringString(String name, String value) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if (value == null) {
			throw ArgumentError("ArgumentNullException: value");
		}
		this.name = name;
		this.value = value;
	}
}
