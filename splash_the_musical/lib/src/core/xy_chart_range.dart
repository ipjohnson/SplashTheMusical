// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartRange {
	double min = 0.0;
	double max = 0.0;

	XyChartRange.ofDoubleDouble(double Min, double Max) {
		this.min = Min;
		this.max = Max;
	}

	XyChartRange();

	XyChartRange._copy(XyChartRange other) {
		this.min = other.min;
		this.max = other.max;
	}

	XyChartRange copy() {
		return XyChartRange._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is XyChartRange && (this.min == other.min || (this.min.isNaN && other.min.isNaN)) && (this.max == other.max || (this.max.isNaN && other.max.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.min, this.max);
}
