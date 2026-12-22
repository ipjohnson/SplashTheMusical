// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationTravelMark {
	late String path;
	String? dotClass = null;
	double radius = 0.0;
	String? dotFill = null;
	String? highlightClass = null;
	double width = 0.0;
	double opacity = 0.0;
	String? stroke = null;

	AnimationTravelMark(String Path, String? DotClass, double Radius, String? DotFill, String? HighlightClass, double Width, double Opacity, String? Stroke) {
		this.path = Path;
		this.dotClass = DotClass;
		this.radius = Radius;
		this.dotFill = DotFill;
		this.highlightClass = HighlightClass;
		this.width = Width;
		this.opacity = Opacity;
		this.stroke = Stroke;
	}

	AnimationTravelMark._copy(AnimationTravelMark other) {
		this.path = other.path;
		this.dotClass = other.dotClass;
		this.radius = other.radius;
		this.dotFill = other.dotFill;
		this.highlightClass = other.highlightClass;
		this.width = other.width;
		this.opacity = other.opacity;
		this.stroke = other.stroke;
	}

	AnimationTravelMark copy() {
		return AnimationTravelMark._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationTravelMark && this.path == other.path && this.dotClass == other.dotClass && (this.radius == other.radius || (this.radius.isNaN && other.radius.isNaN)) && this.dotFill == other.dotFill && this.highlightClass == other.highlightClass && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.opacity == other.opacity || (this.opacity.isNaN && other.opacity.isNaN)) && this.stroke == other.stroke;
	}

	@override
	int get hashCode => Object.hash(this.path, this.dotClass, this.radius, this.dotFill, this.highlightClass, this.width, this.opacity, this.stroke);
}
