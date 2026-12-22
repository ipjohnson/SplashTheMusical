// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IconAttribute {
	late String name;
	late String value;
	bool isIdReference = false;

	IconAttribute.ofStringStringBool(String Name, String Value, bool IsIdReference) {
		this.name = Name;
		this.value = Value;
		this.isIdReference = IsIdReference;
	}

	IconAttribute();

	IconAttribute._copy(IconAttribute other) {
		this.name = other.name;
		this.value = other.value;
		this.isIdReference = other.isIdReference;
	}

	IconAttribute copy() {
		return IconAttribute._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is IconAttribute && this.name == other.name && this.value == other.value && this.isIdReference == other.isIdReference;
	}

	@override
	int get hashCode => Object.hash(this.name, this.value, this.isIdReference);
}
