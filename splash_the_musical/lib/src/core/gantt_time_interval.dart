// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttTimeInterval {
	late final double Function(double) _floor;
	late final double Function(double, double) _offset;
	double Function(double, double)? _count = null;
	double Function(double)? _field = null;
	GanttTimeInterval? Function(double)? _every = null;
	static final GanttTimeInterval millisecond = GanttTimeInterval((double date) => date, (double date, double step) => date + step, (double start, double end) => end - start, null, (double k) {
		k = k.floorToDouble();
		if ((!k.isFinite) || (!(k > 0.0))) {
			return null;
		}
		return (!(k > 1.0)) ? GanttTimeInterval.millisecond : (GanttTimeInterval((double date) => (date / k).floorToDouble() * k, (double date, double step) => date + (step * k), (double start, double end) => (end - start) / k, null, null));
	});
	static final GanttTimeInterval secondInterval = GanttTimeInterval(GanttTimeInterval.floorToSecond, (double date, double step) => date + (step * 1000.0), (double start, double end) => (end - start) / 1000.0, GanttTimeInterval.secondOf, null);
	static final GanttTimeInterval minuteInterval = GanttTimeInterval(GanttTimeInterval.floorToMinute, (double date, double step) => date + (step * 60000.0), (double start, double end) => (end - start) / 60000.0, GanttTimeInterval.minuteOf, null);
	static final GanttTimeInterval hourInterval = GanttTimeInterval(GanttTimeInterval.floorToHour, (double date, double step) => date + (step * 3600000.0), (double start, double end) => (end - start) / 3600000.0, GanttTimeInterval.hourOf, null);
	static final GanttTimeInterval dayInterval = GanttTimeInterval(GanttTimeInterval.midnight, GanttTimeInterval.offsetDays, (double start, double end) => (end - start) / 86400000.0, GanttTimeInterval.dayField, null);
	static final GanttTimeInterval monthInterval = GanttTimeInterval(GanttTimeInterval.monthStart, GanttTimeInterval.offsetMonths, GanttTimeInterval.countMonths, GanttTimeInterval.monthOf, null);
	static final GanttTimeInterval year = GanttTimeInterval(GanttTimeInterval.yearStart, GanttTimeInterval.offsetYears, GanttTimeInterval.countYears, GanttTimeInterval.yearOf, GanttTimeInterval.everyYears);
	static final GanttTimeInterval sunday = GanttTimeInterval.weekday(0);
	static final GanttTimeInterval monday = GanttTimeInterval.weekday(1);
	static final GanttTimeInterval tuesday = GanttTimeInterval.weekday(2);
	static final GanttTimeInterval wednesday = GanttTimeInterval.weekday(3);
	static final GanttTimeInterval thursday = GanttTimeInterval.weekday(4);
	static final GanttTimeInterval friday = GanttTimeInterval.weekday(5);
	static final GanttTimeInterval saturday = GanttTimeInterval.weekday(6);
	static final List<(GanttTimeInterval, double, double)?> TickIntervals = GanttTimeInterval.buildTickIntervals();

	GanttTimeInterval(double Function(double) floor, double Function(double, double) offset, double Function(double, double)? count, double Function(double)? field, GanttTimeInterval? Function(double)? every) {
		this._floor = floor;
		this._offset = offset;
		this._count = count;
		this._field = field;
		this._every = every;
	}

	static GanttTimeInterval weekStartingOn(int day) {
		return (day == 0) ? GanttTimeInterval.sunday : ((day == 1) ? GanttTimeInterval.monday : ((day == 2) ? GanttTimeInterval.tuesday : ((day == 3) ? GanttTimeInterval.wednesday : ((day == 4) ? GanttTimeInterval.thursday : ((day == 5) ? GanttTimeInterval.friday : ((day == 6) ? GanttTimeInterval.saturday : (throw ArgumentError("ArgumentOutOfRangeException: day"))))))));
	}

	double floor(double date) {
		return this._floor(date);
	}

	double ceil(double date) {
		return this._floor(this._offset(this._floor(date - 1.0), 1.0));
	}

	double offset(double date, double step) {
		return this._offset(date, step.floorToDouble());
	}

	List<double> range(double start, double stop, double step) {
		List<double> range = <double>[];
		start = this.ceil(start);
		step = step.floorToDouble();
		if ((!(start < stop)) || (!(step > 0.0))) {
			return range;
		}
		double previous;
		do {
			range.add(previous = start);
			start = this._floor(this._offset(start, step));
		} while ((previous < start) && (start < stop));
		return range;
	}

	double count(double start, double end) {
		return this._count!(this._floor(start), this._floor(end)).floorToDouble();
	}

	GanttTimeInterval? every(double step) {
		if (this._every != null) {
			return this._every!(step);
		}
		step = step.floorToDouble();
		if ((!step.isFinite) || (!(step > 0.0))) {
			return null;
		}
		if (!(step > 1.0)) {
			return this;
		}
		double Function(double)? field = this._field;
		return this.filter((field != null) ? ((double d) => (field!(d).remainder(step)) == 0.0) : ((double d) => (this.count(0.0, d).remainder(step)) == 0.0));
	}

	GanttTimeInterval filter(bool Function(double) test) {
		return GanttTimeInterval((double date) {
			if (!date.isNaN) {
				while (true) {
					date = this._floor(date);
					if (test(date)) {
						break;
					}
					date -= 1.0;
				}
			}
			return date;
		}, (double date, double step) {
			if (!date.isNaN) {
				if (step < 0.0) {
					while ((++step) <= 0.0) {
						do {
							date = this._offset(date, -1.0);
						} while (!test(date));
					}
				} else {
					while ((--step) >= 0.0) {
						do {
							date = this._offset(date, 1.0);
						} while (!test(date));
					}
				}
			}
			return date;
		}, null, null, null);
	}

	static double midnight(double date) {
		return JsDate.timeClip(JsDate.makeDate(JsDate.day(date), 0.0));
	}

	static double floorToSecond(double date) {
		return date - JsDate.milliseconds(date);
	}

	static double floorToMinute(double date) {
		return (date - JsDate.milliseconds(date)) - (JsDate.seconds(date) * 1000.0);
	}

	static double floorToHour(double date) {
		return ((date - JsDate.milliseconds(date)) - (JsDate.seconds(date) * 1000.0)) - (JsDate.minutes(date) * 60000.0);
	}

	static double secondOf(double date) {
		return JsDate.seconds(date);
	}

	static double minuteOf(double date) {
		return JsDate.minutes(date);
	}

	static double hourOf(double date) {
		return JsDate.hours(date);
	}

	static double offsetDays(double date, double step) {
		return JsDate.setDate(date, JsDate.date(date) + step);
	}

	static double dayField(double date) {
		return JsDate.date(date) - 1.0;
	}

	static double monthStart(double date) {
		return GanttTimeInterval.midnight(JsDate.setDate(date, 1.0));
	}

	static double offsetMonths(double date, double step) {
		return JsDate.setMonth(date, JsDate.month(date) + step);
	}

	static double countMonths(double start, double end) {
		return (JsDate.month(end) - JsDate.month(start)) + ((JsDate.year(end) - JsDate.year(start)) * 12.0);
	}

	static double monthOf(double date) {
		return JsDate.month(date);
	}

	static double offsetYears(double date, double step) {
		return JsDate.setFullYear(date, JsDate.year(date) + step);
	}

	static double countYears(double start, double end) {
		return JsDate.year(end) - JsDate.year(start);
	}

	static double yearOf(double date) {
		return JsDate.year(date);
	}

	static GanttTimeInterval? everyYears(double k) {
		k = k.floorToDouble();
		return ((!k.isFinite) || (!(k > 0.0))) ? null : (GanttTimeInterval((double date) => GanttTimeInterval.yearStart(JsDate.setFullYear(date, (JsDate.year(date) / k).floorToDouble() * k)), (double date, double step) => JsDate.setFullYear(date, JsDate.year(date) + (step * k)), null, null, null));
	}

	static double yearStart(double date) {
		return JsDate.timeClip(JsDate.makeDate(JsDate.makeDay(JsDate.year(date), 0.0, 1.0), 0.0));
	}

	static GanttTimeInterval weekday(int day) {
		return GanttTimeInterval((double date) => GanttTimeInterval.midnight(JsDate.setDate(date, JsDate.date(date) - (((JsDate.weekDay(date) + 7.0) - (day.toDouble())).remainder(7.0)))), (double date, double step) => JsDate.setDate(date, JsDate.date(date) + (step * 7.0)), (double start, double end) => (end - start) / 604800000.0, null, null);
	}

	static List<(GanttTimeInterval, double, double)?> buildTickIntervals() {
		return <(GanttTimeInterval, double, double)?>[(GanttTimeInterval.secondInterval, 1.0, 1000.0), (GanttTimeInterval.secondInterval, 5.0, 5000.0), (GanttTimeInterval.secondInterval, 15.0, 15000.0), (GanttTimeInterval.secondInterval, 30.0, 30000.0), (GanttTimeInterval.minuteInterval, 1.0, 60000.0), (GanttTimeInterval.minuteInterval, 5.0, 300000.0), (GanttTimeInterval.minuteInterval, 15.0, 900000.0), (GanttTimeInterval.minuteInterval, 30.0, 1800000.0), (GanttTimeInterval.hourInterval, 1.0, 3600000.0), (GanttTimeInterval.hourInterval, 3.0, 10800000.0), (GanttTimeInterval.hourInterval, 6.0, 21600000.0), (GanttTimeInterval.hourInterval, 12.0, 43200000.0), (GanttTimeInterval.dayInterval, 1.0, 86400000.0), (GanttTimeInterval.dayInterval, 2.0, 172800000.0), (GanttTimeInterval.sunday, 1.0, 604800000.0), (GanttTimeInterval.monthInterval, 1.0, 2592000000.0), (GanttTimeInterval.monthInterval, 3.0, 7776000000.0), (GanttTimeInterval.year, 1.0, 31536000000.0)];
	}

	static List<double> ticks(double start, double stop, GanttTimeInterval? interval) {
		bool reverse = stop < start;
		if (reverse) {
			double t12044_d = stop;
			double t12045_d = start;
			start = t12044_d;
			stop = t12045_d;
		}
		interval = interval ?? GanttTimeInterval.tickInterval(start, stop, 10.0);
		List<double> ticks = (interval != null) ? interval!.range(start, stop + 1.0, 1.0) : (<double>[]);
		if (reverse) {
			listReverse(ticks);
		}
		return ticks;
	}

	static GanttTimeInterval? tickInterval(double start, double stop, double count) {
		double target = (stop - start).abs() / count;
		int i = GanttTimeInterval.TickIntervals.length;
		if (!target.isNaN) {
			i = 0;
			while (i < GanttTimeInterval.TickIntervals.length) {
				(GanttTimeInterval, double, double) t12046_t = GanttTimeInterval.TickIntervals[i]!;
				GanttTimeInterval tick_1 = t12046_t.$1;
				double tick_2 = t12046_t.$2;
				double tick_3 = t12046_t.$3;
				if (tick_3 > target) {
					break;
				}
				i++;
			}
		}
		if (i == GanttTimeInterval.TickIntervals.length) {
			return GanttTimeInterval.year.every(GanttTimeInterval.tickStep(start / 31536000000.0, stop / 31536000000.0, count));
		}
		if (i == 0) {
			return GanttTimeInterval.millisecond.every(math.max(GanttTimeInterval.tickStep(start, stop, count), 1.0));
		}
		(GanttTimeInterval, double, double) t12047_t = GanttTimeInterval.TickIntervals[i - 1]!;
		GanttTimeInterval below_1 = t12047_t.$1;
		double below_2 = t12047_t.$2;
		double below_3 = t12047_t.$3;
		(GanttTimeInterval, double, double) t12048_t = GanttTimeInterval.TickIntervals[i]!;
		GanttTimeInterval above_1 = t12048_t.$1;
		double above_2 = t12048_t.$2;
		double above_3 = t12048_t.$3;
		(GanttTimeInterval, double, double) t12049_t = ((target / below_3) < (above_3 / target)) ? (below_1, below_2, below_3) : (above_1, above_2, above_3);
		GanttTimeInterval? picked = t12049_t.$1;
		double step = t12049_t.$2;
		return picked!.every(step);
	}

	static double tickStep(double start, double stop, double count) {
		bool reverse = stop < start;
		double inc = reverse ? GanttTimeInterval.tickSpec(stop, start, count) : GanttTimeInterval.tickSpec(start, stop, count);
		return ((reverse ? (-1) : 1).toDouble()) * ((inc < 0.0) ? (1.0 / (-inc)) : inc);
	}

	static double tickSpec(double start, double stop, double count) {
		double e10 = math.sqrt(50.0);
		double e5 = math.sqrt(10.0);
		double e2 = math.sqrt(2.0);
		double step = (stop - start) / math.max(0.0, count);
		double power = JsMath.log10(step).floorToDouble();
		double error = step / JsMath.pow(10.0, power);
		int factor = (error >= e10) ? 10 : ((error >= e5) ? 5 : ((error >= e2) ? 2 : 1));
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
		return ((i2 < i1) && ((count >= 0.5) && (count < 2.0))) ? GanttTimeInterval.tickSpec(start, stop, count * 2.0) : inc;
	}
}
