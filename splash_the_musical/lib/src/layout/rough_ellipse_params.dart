// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class RoughEllipseParams {
	double increment = 0.0;
	double rx = 0.0;
	double ry = 0.0;

	RoughEllipseParams.ofDoubleDoubleDouble(double Increment, double Rx, double Ry) {
		this.increment = Increment;
		this.rx = Rx;
		this.ry = Ry;
	}

	RoughEllipseParams();

	RoughEllipseParams._copy(RoughEllipseParams other) {
		this.increment = other.increment;
		this.rx = other.rx;
		this.ry = other.ry;
	}

	RoughEllipseParams copy() {
		return RoughEllipseParams._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RoughEllipseParams && (this.increment == other.increment || (this.increment.isNaN && other.increment.isNaN)) && (this.rx == other.rx || (this.rx.isNaN && other.rx.isNaN)) && (this.ry == other.ry || (this.ry.isNaN && other.ry.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.increment, this.rx, this.ry);
}
