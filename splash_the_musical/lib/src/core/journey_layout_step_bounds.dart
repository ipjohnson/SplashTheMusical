// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyLayoutStepBounds {
	double startX = double.nan;
	double startY = double.nan;
	double stopX = double.nan;
	double stopY = double.nan;

	void insert(double startX, double startY, double stopX, double stopY) {
		this.startX = JourneyLayoutStepBounds.update(this.startX, math.min(startX, stopX), (double t12653_v, double t12654_v) => math.min(t12653_v, t12654_v));
		this.startY = JourneyLayoutStepBounds.update(this.startY, math.min(startY, stopY), (double t12655_v, double t12656_v) => math.min(t12655_v, t12656_v));
		this.stopX = JourneyLayoutStepBounds.update(this.stopX, math.max(startX, stopX), (double t12657_v, double t12658_v) => math.max(t12657_v, t12658_v));
		this.stopY = JourneyLayoutStepBounds.update(this.stopY, math.max(startY, stopY), (double t12659_v, double t12660_v) => math.max(t12659_v, t12660_v));
	}

	static double update(double current, double value, double Function(double, double) pick) {
		return current.isNaN ? value : pick(value, current);
	}
}
