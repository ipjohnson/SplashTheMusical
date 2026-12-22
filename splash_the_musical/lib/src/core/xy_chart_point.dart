// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartPoint {
	double value = 0.0;
	String? label = null;

	XyChartPoint.ofDoubleString(double Value, String? Label) {
		this.value = Value;
		this.label = Label;
	}

	XyChartPoint();

	XyChartPoint._copy(XyChartPoint other) {
		this.value = other.value;
		this.label = other.label;
	}

	XyChartPoint copy() {
		return XyChartPoint._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is XyChartPoint && (this.value == other.value || (this.value.isNaN && other.value.isNaN)) && this.label == other.label;
	}

	@override
	int get hashCode => Object.hash(this.value, this.label);
}
