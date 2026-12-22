// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class CameraTransition {
	static const double DefaultDuration = 0.25;
	late final Camera from;
	late final Camera to;
	double start = 0.0;
	double duration = 0.0;
	int easing = 0;

	CameraTransition(Camera from, Camera to, double start, double duration, int easing) {
		this.from = from;
		this.to = to;
		this.start = start;
		this.duration = duration;
		this.easing = easing;
	}

	Camera at(double now) {
		if (this.isDone(now)) {
			return this.to;
		}
		return (now <= this.start) ? this.from : Camera.lerp(this.from, this.to, CameraTransition.ease(this.easing, (now - this.start) / this.duration));
	}

	bool isDone(double now) {
		return (!(this.duration > 0.0)) || (now >= (this.start + this.duration));
	}

	static double ease(int easing, double progress) {
		double p = math.min(math.max(progress, 0.0), 1.0);
		if (easing == 1) {
			{
				double rest = 1.0 - p;
				return 1.0 - ((rest * rest) * rest);
			}
		} else if (easing == 2) {
			{
				if (p < 0.5) {
					return ((4.0 * p) * p) * p;
				}
				double rest = 2.0 - (2.0 * p);
				return 1.0 - (((rest * rest) * rest) / 2.0);
			}
		} else {
			return p;
		}
	}
}
