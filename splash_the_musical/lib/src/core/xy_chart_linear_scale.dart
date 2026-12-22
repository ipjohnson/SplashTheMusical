// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartLinearScale {
	double d0 = 0.0;
	double d1 = 0.0;
	double r0 = 0.0;
	double r1 = 0.0;
	static final double E10 = math.sqrt(50.0);
	static final double E5 = math.sqrt(10.0);
	static final double E2 = math.sqrt(2.0);

	XyChartLinearScale.ofDoubleDoubleDoubleDouble(double d0, double d1, double r0, double r1) {
		this.d0 = d0;
		this.d1 = d1;
		this.r0 = r0;
		this.r1 = r1;
	}

	XyChartLinearScale();

	XyChartLinearScale._copy(XyChartLinearScale other) {
		this.d0 = other.d0;
		this.d1 = other.d1;
		this.r0 = other.r0;
		this.r1 = other.r1;
	}

	XyChartLinearScale copy() {
		return XyChartLinearScale._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is XyChartLinearScale && (this.d0 == other.d0 || (this.d0.isNaN && other.d0.isNaN)) && (this.d1 == other.d1 || (this.d1.isNaN && other.d1.isNaN)) && (this.r0 == other.r0 || (this.r0.isNaN && other.r0.isNaN)) && (this.r1 == other.r1 || (this.r1.isNaN && other.r1.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.d0, this.d1, this.r0, this.r1);

	double map(double x) {
		if (x.isNaN) {
			return double.nan;
		}
		return (this.d1 < this.d0) ? XyChartLinearScale.interpolate(this.r1, this.r0, XyChartLinearScale.normalize(this.d1, this.d0, x)) : XyChartLinearScale.interpolate(this.r0, this.r1, XyChartLinearScale.normalize(this.d0, this.d1, x));
	}

	List<double> ticks() {
		return XyChartLinearScale.ticksDoubleDoubleDouble(this.d0, this.d1, 10.0);
	}

	static double normalize(double a, double b, double x) {
		double span = b - a;
		return ((span != 0.0) && (!span.isNaN)) ? ((x - a) / span) : (span.isNaN ? double.nan : 0.5);
	}

	static double interpolate(double a, double b, double t) {
		return (a * (1.0 - t)) + (b * t);
	}

	static List<double> ticksDoubleDoubleDouble(double start, double stop, double count) {
		if (!(count > 0.0)) {
			return <double>[];
		}
		if (start == stop) {
			return <double>[start];
		}
		bool reverse = stop < start;
		(double, double, double) t17991_t = reverse ? XyChartLinearScale.tickSpec(stop, start, count) : XyChartLinearScale.tickSpec(start, stop, count);
		double i1 = t17991_t.$1;
		double i2 = t17991_t.$2;
		double inc = t17991_t.$3;
		if (!(i2 >= i1)) {
			return <double>[];
		}
		int n = ((i2 - i1) + 1.0).toInt();
		List<double> ticks = <double>[];
		for (int i = 0; i < n; i++) {
			double k = reverse ? (i2 - (i.toDouble())) : (i1 + (i.toDouble()));
			ticks.add((inc < 0.0) ? (k / (-inc)) : (k * inc));
		}
		return ticks;
	}

	static (double, double, double) tickSpec(double start, double stop, double count) {
		double step = (stop - start) / math.max(0.0, count);
		double power = JsMath.log10(step).floorToDouble();
		double error = step / JsMath.pow(10.0, power);
		int factor = (error >= XyChartLinearScale.E10) ? 10 : ((error >= XyChartLinearScale.E5) ? 5 : ((error >= XyChartLinearScale.E2) ? 2 : 1));
		double i1;
		double i2;
		double inc;
		if (power < 0.0) {
			inc = JsMath.pow(10.0, -power) / (factor.toDouble());
			i1 = JsMath.round(start * inc);
			i2 = JsMath.round(stop * inc);
			if ((i1 / inc) < start) {
				++i1;
			}
			if ((i2 / inc) > stop) {
				--i2;
			}
			inc = -inc;
		} else {
			inc = JsMath.pow(10.0, power) * (factor.toDouble());
			i1 = JsMath.round(start / inc);
			i2 = JsMath.round(stop / inc);
			if ((i1 * inc) < start) {
				++i1;
			}
			if ((i2 * inc) > stop) {
				--i2;
			}
		}
		if (((i2 < i1) && (count >= 0.5)) && (count < 2.0)) {
			return XyChartLinearScale.tickSpec(start, stop, count * 2.0);
		}
		return (i1, i2, inc);
	}
}
