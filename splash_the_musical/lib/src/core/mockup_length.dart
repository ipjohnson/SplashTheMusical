// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupLength {
	int unit = 0;
	double value = 0.0;
	static final MockupLength auto = MockupLength.ofPwtUnitDouble(0, 0.0);

	MockupLength.ofPwtUnitDouble(int Unit, double Value) {
		this.unit = Unit;
		this.value = Value;
	}

	MockupLength();

	MockupLength._copy(MockupLength other) {
		this.unit = other.unit;
		this.value = other.value;
	}

	MockupLength copy() {
		return MockupLength._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupLength && this.unit == other.unit && (this.value == other.value || (this.value.isNaN && other.value.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.unit, this.value);
}
