// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class PlayerStep {
	double begin = 0.0;
	double end = 0.0;

	PlayerStep(double Begin, double End) {
		this.begin = Begin;
		this.end = End;
	}

	PlayerStep._copy(PlayerStep other) {
		this.begin = other.begin;
		this.end = other.end;
	}

	PlayerStep copy() {
		return PlayerStep._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is PlayerStep && (this.begin == other.begin || (this.begin.isNaN && other.begin.isNaN)) && (this.end == other.end || (this.end.isNaN && other.end.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.begin, this.end);
}
