// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationTarget {
	String? fill = null;
	String? stroke = null;
	String? path = null;
	double strokeWidth = 0.0;

	AnimationTarget.ofStringStringStringDouble(String? Fill, String? Stroke, String? Path, double StrokeWidth) {
		this.fill = Fill;
		this.stroke = Stroke;
		this.path = Path;
		this.strokeWidth = StrokeWidth;
	}

	AnimationTarget();

	AnimationTarget._copy(AnimationTarget other) {
		this.fill = other.fill;
		this.stroke = other.stroke;
		this.path = other.path;
		this.strokeWidth = other.strokeWidth;
	}

	AnimationTarget copy() {
		return AnimationTarget._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationTarget && this.fill == other.fill && this.stroke == other.stroke && this.path == other.path && (this.strokeWidth == other.strokeWidth || (this.strokeWidth.isNaN && other.strokeWidth.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.fill, this.stroke, this.path, this.strokeWidth);
}
