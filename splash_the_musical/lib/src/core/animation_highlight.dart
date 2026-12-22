// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationHighlight {
	double width = 0.0;
	double opacity = 0.0;
	late TimeSpan until;

	AnimationHighlight(double Width, double Opacity, TimeSpan Until) {
		this.width = Width;
		this.opacity = Opacity;
		this.until = Until;
	}

	AnimationHighlight._copy(AnimationHighlight other) {
		this.width = other.width;
		this.opacity = other.opacity;
		this.until = other.until;
	}

	AnimationHighlight copy() {
		return AnimationHighlight._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationHighlight && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.opacity == other.opacity || (this.opacity.isNaN && other.opacity.isNaN)) && this.until == other.until;
	}

	@override
	int get hashCode => Object.hash(this.width, this.opacity, this.until);
}
