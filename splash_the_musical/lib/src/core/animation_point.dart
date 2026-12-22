// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationPoint extends AnimationValue {
	double x = 0.0;
	double y = 0.0;

	AnimationPoint(double X, double Y) {
		this.x = X;
		this.y = Y;
	}

	AnimationPoint._copy(AnimationPoint other) : super._copy(other) {
		this.x = other.x;
		this.y = other.y;
	}

	AnimationPoint copy() {
		return AnimationPoint._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return super == other && other is AnimationPoint && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN));
	}

	@override
	int get hashCode => Object.hash(super.hashCode, this.x, this.y);
}
