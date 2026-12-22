// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyActivityLine {
	double x1 = 0.0;
	double y = 0.0;
	double x2 = 0.0;

	JourneyActivityLine.ofDoubleDoubleDouble(double X1, double Y, double X2) {
		this.x1 = X1;
		this.y = Y;
		this.x2 = X2;
	}

	JourneyActivityLine();

	JourneyActivityLine._copy(JourneyActivityLine other) {
		this.x1 = other.x1;
		this.y = other.y;
		this.x2 = other.x2;
	}

	JourneyActivityLine copy() {
		return JourneyActivityLine._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JourneyActivityLine && (this.x1 == other.x1 || (this.x1.isNaN && other.x1.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.x2 == other.x2 || (this.x2.isNaN && other.x2.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x1, this.y, this.x2);
}
