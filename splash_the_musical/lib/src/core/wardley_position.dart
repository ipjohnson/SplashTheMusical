// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyPosition {
	double visibility = 0.0;
	double evolution = 0.0;

	WardleyPosition.ofDoubleDouble(double Visibility, double Evolution) {
		this.visibility = Visibility;
		this.evolution = Evolution;
	}

	WardleyPosition();

	WardleyPosition._copy(WardleyPosition other) {
		this.visibility = other.visibility;
		this.evolution = other.evolution;
	}

	WardleyPosition copy() {
		return WardleyPosition._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is WardleyPosition && (this.visibility == other.visibility || (this.visibility.isNaN && other.visibility.isNaN)) && (this.evolution == other.evolution || (this.evolution.isNaN && other.evolution.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.visibility, this.evolution);
}
