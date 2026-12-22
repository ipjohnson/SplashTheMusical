// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class IntersectionPoint {
	double X = 0.0;
	double Y = 0.0;
	int Parent0 = 0;
	int Parent1 = 0;
	double Angle = 0.0;

	IntersectionPoint(double x, double y) {
		this.X = x;
		this.Y = y;
	}

	bool hasParent(int index) {
		return (this.Parent0 == index) || (this.Parent1 == index);
	}
}
