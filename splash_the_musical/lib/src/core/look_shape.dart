// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LookShape {
	double strokeWidth = 0.0;
	double groupStrokeWidth = 0.0;
	String? groupDash = null;
	double cornerRadius = 0.0;
	double roundRadius = 0.0;
	double spacing = 0.0;

	LookShape(double StrokeWidth, double GroupStrokeWidth, String? GroupDash, double CornerRadius, double RoundRadius, double Spacing) {
		this.strokeWidth = StrokeWidth;
		this.groupStrokeWidth = GroupStrokeWidth;
		this.groupDash = GroupDash;
		this.cornerRadius = CornerRadius;
		this.roundRadius = RoundRadius;
		this.spacing = Spacing;
	}

	LookShape._copy(LookShape other) {
		this.strokeWidth = other.strokeWidth;
		this.groupStrokeWidth = other.groupStrokeWidth;
		this.groupDash = other.groupDash;
		this.cornerRadius = other.cornerRadius;
		this.roundRadius = other.roundRadius;
		this.spacing = other.spacing;
	}

	LookShape copy() {
		return LookShape._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LookShape && (this.strokeWidth == other.strokeWidth || (this.strokeWidth.isNaN && other.strokeWidth.isNaN)) && (this.groupStrokeWidth == other.groupStrokeWidth || (this.groupStrokeWidth.isNaN && other.groupStrokeWidth.isNaN)) && this.groupDash == other.groupDash && (this.cornerRadius == other.cornerRadius || (this.cornerRadius.isNaN && other.cornerRadius.isNaN)) && (this.roundRadius == other.roundRadius || (this.roundRadius.isNaN && other.roundRadius.isNaN)) && (this.spacing == other.spacing || (this.spacing.isNaN && other.spacing.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.strokeWidth, this.groupStrokeWidth, this.groupDash, this.cornerRadius, this.roundRadius, this.spacing);
}
