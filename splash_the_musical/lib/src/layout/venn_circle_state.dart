// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class VennCircleState {
	late String SetId;
	double X = 0.0;
	double Y = 0.0;
	double Radius = 0.0;
	double Size = 0.0;

	VennCircleState(String setId, double x, double y, double radius) {
		this.SetId = setId;
		this.X = x;
		this.Y = y;
		this.Radius = radius;
	}

	VennCircleState copy() {
		VennCircleState t2935_new = VennCircleState(this.SetId, this.X, this.Y, this.Radius);
		t2935_new.Size = this.Size;
		return t2935_new;
	}
}
