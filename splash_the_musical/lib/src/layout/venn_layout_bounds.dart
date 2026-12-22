// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class VennLayoutBounds {
	double xMin = 0.0;
	double xMax = 0.0;
	double yMin = 0.0;
	double yMax = 0.0;

	VennLayoutBounds.ofDoubleDoubleDoubleDouble(double XMin, double XMax, double YMin, double YMax) {
		this.xMin = XMin;
		this.xMax = XMax;
		this.yMin = YMin;
		this.yMax = YMax;
	}

	VennLayoutBounds();

	VennLayoutBounds._copy(VennLayoutBounds other) {
		this.xMin = other.xMin;
		this.xMax = other.xMax;
		this.yMin = other.yMin;
		this.yMax = other.yMax;
	}

	VennLayoutBounds copy() {
		return VennLayoutBounds._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is VennLayoutBounds && (this.xMin == other.xMin || (this.xMin.isNaN && other.xMin.isNaN)) && (this.xMax == other.xMax || (this.xMax.isNaN && other.xMax.isNaN)) && (this.yMin == other.yMin || (this.yMin.isNaN && other.yMin.isNaN)) && (this.yMax == other.yMax || (this.yMax.isNaN && other.yMax.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.xMin, this.xMax, this.yMin, this.yMax);
}
