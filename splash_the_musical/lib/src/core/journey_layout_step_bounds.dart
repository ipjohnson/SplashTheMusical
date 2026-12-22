// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyLayoutStepBounds {
	double startX = double.nan;
	double startY = double.nan;
	double stopX = double.nan;
	double stopY = double.nan;

	void insert(double startX, double startY, double stopX, double stopY) {
		this.startX = JourneyLayoutStepBounds.update(this.startX, math.min(startX, stopX), (double t12761_v, double t12762_v) => math.min(t12761_v, t12762_v));
		this.startY = JourneyLayoutStepBounds.update(this.startY, math.min(startY, stopY), (double t12763_v, double t12764_v) => math.min(t12763_v, t12764_v));
		this.stopX = JourneyLayoutStepBounds.update(this.stopX, math.max(startX, stopX), (double t12765_v, double t12766_v) => math.max(t12765_v, t12766_v));
		this.stopY = JourneyLayoutStepBounds.update(this.stopY, math.max(startY, stopY), (double t12767_v, double t12768_v) => math.max(t12767_v, t12768_v));
	}

	static double update(double current, double value, double Function(double, double) pick) {
		return current.isNaN ? value : pick(value, current);
	}
}
