// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttTimeScale {
	double domainStart = 0.0;
	double domainEnd = 0.0;
	double rangeStart = 0.0;
	double rangeEnd = 0.0;

	GanttTimeScale(double domainStart, double domainEnd, double rangeStart, double rangeEnd) {
		this.domainStart = domainStart;
		this.domainEnd = domainEnd;
		this.rangeStart = rangeStart;
		this.rangeEnd = rangeEnd;
	}

	double getItem(double date) {
		if (date.isNaN) {
			return double.nan;
		}
		(double, double, double, double) t12050_t = (this.domainEnd < this.domainStart) ? (this.domainEnd, this.domainStart, this.rangeEnd, this.rangeStart) : (this.domainStart, this.domainEnd, this.rangeStart, this.rangeEnd);
		double d0 = t12050_t.$1;
		double d1 = t12050_t.$2;
		double r0 = t12050_t.$3;
		double r1 = t12050_t.$4;
		double span = d1 - d0;
		double t = (span != 0.0) ? ((date - d0) / span) : (span.isNaN ? double.nan : 0.5);
		return JsMath.round((r0 * (1.0 - t)) + (r1 * t));
	}

	List<double> ticks(GanttTimeInterval? interval) {
		return GanttTimeInterval.ticks(this.domainStart, this.domainEnd, interval);
	}
}
