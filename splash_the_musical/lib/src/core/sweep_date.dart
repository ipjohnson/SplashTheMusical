// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SweepDate {
	double value = 0.0;

	SweepDate.ofDouble(double Value) {
		this.value = Value;
	}

	SweepDate();

	SweepDate._copy(SweepDate other) {
		this.value = other.value;
	}

	SweepDate copy() {
		return SweepDate._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SweepDate && (this.value == other.value || (this.value.isNaN && other.value.isNaN));
	}

	@override
	int get hashCode => this.value.hashCode;
}
