// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationDot {
	double radius = 0.0;
	String? fill = null;
	static final AnimationDot default_ = AnimationDot(4.0, null);

	AnimationDot(double Radius, String? Fill) {
		this.radius = Radius;
		this.fill = Fill;
	}

	AnimationDot._copy(AnimationDot other) {
		this.radius = other.radius;
		this.fill = other.fill;
	}

	AnimationDot copy() {
		return AnimationDot._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationDot && (this.radius == other.radius || (this.radius.isNaN && other.radius.isNaN)) && this.fill == other.fill;
	}

	@override
	int get hashCode => Object.hash(this.radius, this.fill);
}
