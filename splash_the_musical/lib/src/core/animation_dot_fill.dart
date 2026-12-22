// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationDotFill {
	double x = 0.0;
	double y = 0.0;
	double radius = 0.0;
	late String fill;
	double opacity = 0.0;

	AnimationDotFill(double X, double Y, double Radius, String Fill, double Opacity) {
		this.x = X;
		this.y = Y;
		this.radius = Radius;
		this.fill = Fill;
		this.opacity = Opacity;
	}

	AnimationDotFill._copy(AnimationDotFill other) {
		this.x = other.x;
		this.y = other.y;
		this.radius = other.radius;
		this.fill = other.fill;
		this.opacity = other.opacity;
	}

	AnimationDotFill copy() {
		return AnimationDotFill._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationDotFill && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.radius == other.radius || (this.radius.isNaN && other.radius.isNaN)) && this.fill == other.fill && (this.opacity == other.opacity || (this.opacity.isNaN && other.opacity.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.radius, this.fill, this.opacity);
}
