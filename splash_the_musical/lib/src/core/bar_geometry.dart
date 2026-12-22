// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class BarGeometry {
	double middle = 0.0;
	double thickness = 0.0;
	bool horizontal = false;
	double base_ = 0.0;
	double far = 0.0;
	late double Function(double) at;
	String? fill = null;
	double value = 0.0;

	BarGeometry(double Middle, double Thickness, bool Horizontal, double Base, double Far, double Function(double) At, String? Fill, double Value) {
		this.middle = Middle;
		this.thickness = Thickness;
		this.horizontal = Horizontal;
		this.base_ = Base;
		this.far = Far;
		this.at = At;
		this.fill = Fill;
		this.value = Value;
	}

	BarGeometry._copy(BarGeometry other) {
		this.middle = other.middle;
		this.thickness = other.thickness;
		this.horizontal = other.horizontal;
		this.base_ = other.base_;
		this.far = other.far;
		this.at = other.at;
		this.fill = other.fill;
		this.value = other.value;
	}

	BarGeometry copy() {
		return BarGeometry._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is BarGeometry && (this.middle == other.middle || (this.middle.isNaN && other.middle.isNaN)) && (this.thickness == other.thickness || (this.thickness.isNaN && other.thickness.isNaN)) && this.horizontal == other.horizontal && (this.base_ == other.base_ || (this.base_.isNaN && other.base_.isNaN)) && (this.far == other.far || (this.far.isNaN && other.far.isNaN)) && this.at == other.at && this.fill == other.fill && (this.value == other.value || (this.value.isNaN && other.value.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.middle, this.thickness, this.horizontal, this.base_, this.far, this.at, this.fill, this.value);

	double length(double value) {
		double reach = this.horizontal ? (this.at(value) - this.base_) : (this.base_ - this.at(value));
		return reach.isFinite ? MathClamp.clampDoubleDoubleDouble(reach, 0.0, (this.far - this.base_).abs()) : 0.0;
	}
}
