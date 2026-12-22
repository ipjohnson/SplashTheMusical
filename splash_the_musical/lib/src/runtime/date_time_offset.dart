// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'time_span.dart';

final class DateTimeOffset {
	int _utcTicks = 0;

	DateTimeOffset.ofLong(int utcTicks) {
		this._utcTicks = utcTicks;
	}

	DateTimeOffset();

	DateTimeOffset._copy(DateTimeOffset other) {
		this._utcTicks = other._utcTicks;
	}

	DateTimeOffset copy() {
		return DateTimeOffset._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DateTimeOffset && this._utcTicks == other._utcTicks;
	}

	@override
	int get hashCode => this._utcTicks.hashCode;

	static DateTimeOffset get unixEpoch {
		return DateTimeOffset.ofLong(621355968000000000);
	}

	int get utcTicks {
		return this._utcTicks;
	}

	int get ticks {
		return this._utcTicks;
	}

	TimeSpan get offset {
		return TimeSpan.zero;
	}

	static DateTimeOffset fromUnixTimeMilliseconds(int milliseconds) {
		if ((milliseconds < (-62135596800000)) || (milliseconds > 253402300799999)) {
			throw ArgumentError("ArgumentOutOfRangeException: milliseconds");
		}
		return DateTimeOffset.ofLong((milliseconds * 10000) + 621355968000000000);
	}

	int toUnixTimeMilliseconds() {
		return (this._utcTicks ~/ 10000) - 62135596800000;
	}

	int toUnixTimeSeconds() {
		return (this._utcTicks ~/ 10000000) - 62135596800;
	}
}
