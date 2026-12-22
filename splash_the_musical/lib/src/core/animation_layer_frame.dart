// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationLayerFrame {
	double opacity = 0.0;
	AnimationMatrix? transform = null;
	AnimationShapePaint? paint = null;
	late List<AnimationMark> marks;

	AnimationLayerFrame(double Opacity, AnimationMatrix? Transform, AnimationShapePaint? Paint, List<AnimationMark> Marks) {
		this.opacity = Opacity;
		this.transform = Transform;
		this.paint = Paint;
		this.marks = Marks;
	}

	AnimationLayerFrame._copy(AnimationLayerFrame other) {
		this.opacity = other.opacity;
		this.transform = other.transform;
		this.paint = other.paint;
		this.marks = other.marks;
	}

	AnimationLayerFrame copy() {
		return AnimationLayerFrame._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationLayerFrame && (this.opacity == other.opacity || (this.opacity.isNaN && other.opacity.isNaN)) && this.transform == other.transform && this.paint == other.paint && this.marks == other.marks;
	}

	@override
	int get hashCode => Object.hash(this.opacity, this.transform, this.paint, this.marks);
}
