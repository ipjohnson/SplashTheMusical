// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PieAngles {
	double startAngle = 0.0;
	double endAngle = 0.0;

	PieAngles.ofDoubleDouble(double StartAngle, double EndAngle) {
		this.startAngle = StartAngle;
		this.endAngle = EndAngle;
	}

	PieAngles();

	PieAngles._copy(PieAngles other) {
		this.startAngle = other.startAngle;
		this.endAngle = other.endAngle;
	}

	PieAngles copy() {
		return PieAngles._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is PieAngles && (this.startAngle == other.startAngle || (this.startAngle.isNaN && other.startAngle.isNaN)) && (this.endAngle == other.endAngle || (this.endAngle.isNaN && other.endAngle.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.startAngle, this.endAngle);
}
