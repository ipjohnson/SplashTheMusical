// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set

import 'clock.dart';

import 'date_time_offset.dart';
import 'time_span.dart';

base class TimeProvider {
	static final TimeProvider system = TimeProvider();

	int get timestampFrequency {
		return 1000000;
	}

	int getTimestamp() {
		return clockTimestamp();
	}

	DateTimeOffset getUtcNow() {
		return DateTimeOffset.fromUnixTimeMilliseconds(DateTime.now().millisecondsSinceEpoch);
	}

	TimeSpan getElapsedTimeLong(int startingTimestamp) {
		return this.getElapsedTimeLongLong(startingTimestamp, this.getTimestamp());
	}

	TimeSpan getElapsedTimeLongLong(int startingTimestamp, int endingTimestamp) {
		return TimeSpan.fromTicks((((endingTimestamp - startingTimestamp).toDouble()) * (10000000.0 / (this.timestampFrequency.toDouble()))).toInt());
	}
}
