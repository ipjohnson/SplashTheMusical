// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseProperty {
	late final String key;
	String? value = null;
	bool? flag = null;

	UsecaseProperty.ofStringString(String key, String value) {
		this.key = key;
		this.value = value;
	}

	UsecaseProperty.ofStringBool(String key, bool flag) {
		this.key = key;
		this.flag = flag;
	}
}
