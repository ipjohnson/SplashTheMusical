// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'math_round.dart';

final class TimeSpan {
	int _ticks = 0;

	TimeSpan.ofLong(int ticks) {
		this._ticks = ticks;
	}

	TimeSpan();

	TimeSpan._copy(TimeSpan other) {
		this._ticks = other._ticks;
	}

	TimeSpan copy() {
		return TimeSpan._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is TimeSpan && this._ticks == other._ticks;
	}

	@override
	int get hashCode => this._ticks.hashCode;

	static TimeSpan get zero {
		return TimeSpan.ofLong(0);
	}

	static TimeSpan get maxValue {
		return TimeSpan.ofLong(9223372036854775807);
	}

	static TimeSpan get minValue {
		return TimeSpan.ofLong((-9223372036854775807 - 1));
	}

	int get ticks {
		return this._ticks;
	}

	double get totalSeconds {
		return (this._ticks.toDouble()) / (10000000.toDouble());
	}

	double get totalMilliseconds {
		double milliseconds = (this._ticks.toDouble()) / (10000.toDouble());
		if (milliseconds > (922337203685477.toDouble())) {
			return 922337203685477.toDouble();
		}
		if (milliseconds < ((-922337203685477).toDouble())) {
			return (-922337203685477).toDouble();
		}
		return milliseconds;
	}

	static TimeSpan fromTicks(int value) {
		return TimeSpan.ofLong(value);
	}

	static TimeSpan fromMillisecondsLong(int milliseconds) {
		return TimeSpan.fromUnits(milliseconds, 10000, -922337203685477, 922337203685477);
	}

	static TimeSpan fromMillisecondsDouble(double value) {
		return TimeSpan.interval(value, 10000.toDouble());
	}

	static TimeSpan fromSecondsLong(int seconds) {
		return TimeSpan.fromUnits(seconds, 10000000, -922337203685, 922337203685);
	}

	static TimeSpan fromSecondsDouble(double value) {
		return TimeSpan.interval(value, 10000000.toDouble());
	}

	static TimeSpan fromHoursInt(int hours) {
		return TimeSpan.fromUnits(hours, 36000000000, -256204778, 256204778);
	}

	static TimeSpan fromHoursDouble(double value) {
		return TimeSpan.interval(value, 36000000000.toDouble());
	}

	int compareTo(TimeSpan value) {
		return (this._ticks > value._ticks) ? 1 : ((this._ticks < value._ticks) ? (-1) : 0);
	}

	TimeSpan duration() {
		if (this._ticks == (-9223372036854775807 - 1)) {
			throw Exception("OverflowException: The duration cannot be returned for TimeSpan.MinValue because the absolute value of TimeSpan.MinValue exceeds the value of TimeSpan.MaxValue.");
		}
		return TimeSpan.ofLong((this._ticks >= 0) ? this._ticks : (-this._ticks));
	}

	static TimeSpan addition(TimeSpan t1, TimeSpan t2) {
		if ((t2._ticks > 0) ? (t1._ticks > (9223372036854775807 - t2._ticks)) : (t1._ticks < ((-9223372036854775807 - 1) - t2._ticks))) {
			throw Exception("OverflowException: TimeSpan overflowed because the duration is too long.");
		}
		return TimeSpan.ofLong(t1._ticks + t2._ticks);
	}

	static TimeSpan subtraction(TimeSpan t1, TimeSpan t2) {
		if ((t2._ticks < 0) ? (t1._ticks > (9223372036854775807 + t2._ticks)) : (t1._ticks < ((-9223372036854775807 - 1) + t2._ticks))) {
			throw Exception("OverflowException: TimeSpan overflowed because the duration is too long.");
		}
		return TimeSpan.ofLong(t1._ticks - t2._ticks);
	}

	static TimeSpan unaryNegation(TimeSpan t) {
		if (t._ticks == (-9223372036854775807 - 1)) {
			throw Exception("OverflowException: Negating the minimum value of a twos complement number is invalid.");
		}
		return TimeSpan.ofLong(-t._ticks);
	}

	static TimeSpan division(TimeSpan timeSpan, double divisor) {
		if (divisor.isNaN) {
			throw ArgumentError("TimeSpan does not accept floating point Not-a-Number values.");
		}
		return TimeSpan.intervalFromDoubleTicks(MathRound.roundDouble((timeSpan._ticks.toDouble()) / divisor));
	}

	static bool lessThan(TimeSpan t1, TimeSpan t2) {
		return t1._ticks < t2._ticks;
	}

	static bool lessThanOrEqual(TimeSpan t1, TimeSpan t2) {
		return t1._ticks <= t2._ticks;
	}

	static bool greaterThan(TimeSpan t1, TimeSpan t2) {
		return t1._ticks > t2._ticks;
	}

	static bool greaterThanOrEqual(TimeSpan t1, TimeSpan t2) {
		return t1._ticks >= t2._ticks;
	}

	static List<TimeSpan?> newArray(int count) {
		List<TimeSpan?> made = List<TimeSpan?>.filled(count, null);
		TimeSpan zero = TimeSpan.ofLong(0);
		for (int i = 0; i < count; i++) {
			made[i] = zero;
		}
		return made;
	}

	static TimeSpan fromUnits(int units, int ticksPerUnit, int minUnits, int maxUnits) {
		if ((units > maxUnits) || (units < minUnits)) {
			throw ArgumentError("ArgumentOutOfRangeException");
		}
		return TimeSpan.ofLong(units * ticksPerUnit);
	}

	static TimeSpan interval(double value, double scale) {
		if (value.isNaN) {
			throw ArgumentError("TimeSpan does not accept floating point Not-a-Number values.");
		}
		return TimeSpan.intervalFromDoubleTicks(value * scale);
	}

	static TimeSpan intervalFromDoubleTicks(double ticks) {
		if (((ticks > (9223372036854775807.toDouble())) || (ticks < ((-9223372036854775807 - 1).toDouble()))) || ticks.isNaN) {
			throw Exception("OverflowException: TimeSpan overflowed because the duration is too long.");
		}
		if (ticks == (9223372036854775807.toDouble())) {
			return TimeSpan.maxValue;
		}
		return TimeSpan.ofLong(ticks.toInt());
	}
}
