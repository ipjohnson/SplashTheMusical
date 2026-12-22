// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationCount extends AnimationValue {
	double value = 0.0;
	late String unit;
	int? role = null;

	AnimationCount(double Value, String Unit, int? Role) {
		this.value = Value;
		this.unit = Unit;
		this.role = Role;
	}

	AnimationCount._copy(AnimationCount other) : super._copy(other) {
		this.value = other.value;
		this.unit = other.unit;
		this.role = other.role;
	}

	AnimationCount copy() {
		return AnimationCount._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return super == other && other is AnimationCount && (this.value == other.value || (this.value.isNaN && other.value.isNaN)) && this.unit == other.unit && this.role == other.role;
	}

	@override
	int get hashCode => Object.hash(super.hashCode, this.value, this.unit, this.role);
}
