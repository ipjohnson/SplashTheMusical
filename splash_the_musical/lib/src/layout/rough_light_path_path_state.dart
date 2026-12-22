// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class RoughLightPathPathState {
	int Length = 0;
	bool Known = false;
	int X = 0;
	int Y = 0;

	RoughLightPathPathState();

	RoughLightPathPathState._copy(RoughLightPathPathState other) {
		this.Length = other.Length;
		this.Known = other.Known;
		this.X = other.X;
		this.Y = other.Y;
	}

	RoughLightPathPathState copy() {
		return RoughLightPathPathState._copy(this);
	}
}
