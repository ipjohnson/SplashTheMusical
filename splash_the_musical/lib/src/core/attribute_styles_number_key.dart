// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AttributeStylesNumberKey {
	double value = 0.0;

	AttributeStylesNumberKey.ofDouble(double Value) {
		this.value = Value;
	}

	AttributeStylesNumberKey();

	AttributeStylesNumberKey._copy(AttributeStylesNumberKey other) {
		this.value = other.value;
	}

	AttributeStylesNumberKey copy() {
		return AttributeStylesNumberKey._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AttributeStylesNumberKey && (this.value == other.value || (this.value.isNaN && other.value.isNaN));
	}

	@override
	int get hashCode => this.value.hashCode;
}
