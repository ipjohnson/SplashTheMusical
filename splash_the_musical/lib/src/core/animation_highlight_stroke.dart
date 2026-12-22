// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationHighlightStroke {
	late String path;
	late String stroke;
	double opacity = 0.0;
	double width = 0.0;
	List<double>? dashes = null;
	double dashOffset = 0.0;

	AnimationHighlightStroke(String Path, String Stroke, double Opacity, double Width, List<double>? Dashes, double DashOffset) {
		this.path = Path;
		this.stroke = Stroke;
		this.opacity = Opacity;
		this.width = Width;
		this.dashes = Dashes;
		this.dashOffset = DashOffset;
	}

	AnimationHighlightStroke._copy(AnimationHighlightStroke other) {
		this.path = other.path;
		this.stroke = other.stroke;
		this.opacity = other.opacity;
		this.width = other.width;
		this.dashes = other.dashes;
		this.dashOffset = other.dashOffset;
	}

	AnimationHighlightStroke copy() {
		return AnimationHighlightStroke._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationHighlightStroke && this.path == other.path && this.stroke == other.stroke && (this.opacity == other.opacity || (this.opacity.isNaN && other.opacity.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && this.dashes == other.dashes && (this.dashOffset == other.dashOffset || (this.dashOffset.isNaN && other.dashOffset.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.path, this.stroke, this.opacity, this.width, this.dashes, this.dashOffset);
}
