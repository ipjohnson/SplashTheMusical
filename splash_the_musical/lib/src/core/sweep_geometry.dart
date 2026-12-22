// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SweepGeometry {
	late double Function(double) x;
	double top = 0.0;
	double bottom = 0.0;
	late Map<String, SweepBar> bars;

	SweepGeometry(double Function(double) X, double Top, double Bottom, Map<String, SweepBar> Bars) {
		this.x = X;
		this.top = Top;
		this.bottom = Bottom;
		this.bars = Bars;
	}

	SweepGeometry._copy(SweepGeometry other) {
		this.x = other.x;
		this.top = other.top;
		this.bottom = other.bottom;
		this.bars = other.bars;
	}

	SweepGeometry copy() {
		return SweepGeometry._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SweepGeometry && this.x == other.x && (this.top == other.top || (this.top.isNaN && other.top.isNaN)) && (this.bottom == other.bottom || (this.bottom.isNaN && other.bottom.isNaN)) && this.bars == other.bars;
	}

	@override
	int get hashCode => Object.hash(this.x, this.top, this.bottom, this.bars);
}
