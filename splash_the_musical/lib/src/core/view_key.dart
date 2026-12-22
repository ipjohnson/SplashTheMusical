// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ViewKey {
	late TimeSpan at;
	double x = 0.0;
	double y = 0.0;
	double scale = 0.0;
	late AnimationEase ease;

	ViewKey.ofTimeSpanDoubleDoubleDoubleAnimationEase(TimeSpan At, double X, double Y, double Scale, AnimationEase Ease) {
		this.at = At;
		this.x = X;
		this.y = Y;
		this.scale = Scale;
		this.ease = Ease;
	}

	ViewKey();

	ViewKey._copy(ViewKey other) {
		this.at = other.at;
		this.x = other.x;
		this.y = other.y;
		this.scale = other.scale;
		this.ease = other.ease;
	}

	ViewKey copy() {
		return ViewKey._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ViewKey && this.at == other.at && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.scale == other.scale || (this.scale.isNaN && other.scale.isNaN)) && this.ease == other.ease;
	}

	@override
	int get hashCode => Object.hash(this.at, this.x, this.y, this.scale, this.ease);

	bool get atRest {
		return ((this.x == 0.0) && (this.y == 0.0)) && (this.scale == 1.0);
	}
}
