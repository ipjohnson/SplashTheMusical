// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationShapePaint {
	String? fill = null;
	double fillOpacity = 0.0;
	String? stroke = null;
	double strokeOpacity = 0.0;
	double strokeWidth = 0.0;
	List<double>? dashes = null;
	double dashOffset = 0.0;

	AnimationShapePaint(String? Fill, double FillOpacity, String? Stroke, double StrokeOpacity, double StrokeWidth, List<double>? Dashes, double DashOffset) {
		this.fill = Fill;
		this.fillOpacity = FillOpacity;
		this.stroke = Stroke;
		this.strokeOpacity = StrokeOpacity;
		this.strokeWidth = StrokeWidth;
		this.dashes = Dashes;
		this.dashOffset = DashOffset;
	}

	AnimationShapePaint._copy(AnimationShapePaint other) {
		this.fill = other.fill;
		this.fillOpacity = other.fillOpacity;
		this.stroke = other.stroke;
		this.strokeOpacity = other.strokeOpacity;
		this.strokeWidth = other.strokeWidth;
		this.dashes = other.dashes;
		this.dashOffset = other.dashOffset;
	}

	AnimationShapePaint copy() {
		return AnimationShapePaint._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationShapePaint && this.fill == other.fill && (this.fillOpacity == other.fillOpacity || (this.fillOpacity.isNaN && other.fillOpacity.isNaN)) && this.stroke == other.stroke && (this.strokeOpacity == other.strokeOpacity || (this.strokeOpacity.isNaN && other.strokeOpacity.isNaN)) && (this.strokeWidth == other.strokeWidth || (this.strokeWidth.isNaN && other.strokeWidth.isNaN)) && this.dashes == other.dashes && (this.dashOffset == other.dashOffset || (this.dashOffset.isNaN && other.dashOffset.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.fill, this.fillOpacity, this.stroke, this.strokeOpacity, this.strokeWidth, this.dashes, this.dashOffset);
}
