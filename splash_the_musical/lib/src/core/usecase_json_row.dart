// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseJsonRow {
	late String key;
	late String value;

	UsecaseJsonRow.ofStringString(String Key, String Value) {
		this.key = Key;
		this.value = Value;
	}

	UsecaseJsonRow();

	UsecaseJsonRow._copy(UsecaseJsonRow other) {
		this.key = other.key;
		this.value = other.value;
	}

	UsecaseJsonRow copy() {
		return UsecaseJsonRow._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseJsonRow && this.key == other.key && this.value == other.value;
	}

	@override
	int get hashCode => Object.hash(this.key, this.value);
}
