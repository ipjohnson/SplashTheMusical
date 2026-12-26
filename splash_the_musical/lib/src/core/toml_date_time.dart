// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TomlDateTime {
	int year = 0;
	int month = 0;
	int day = 0;
	int hour = 0;
	int minute = 0;
	int second = 0;
	int nanosecond = 0;
	int offsetMinutes = 0;

	TomlDateTime.ofIntIntIntIntIntIntIntInt(int Year, int Month, int Day, int Hour, int Minute, int Second, int Nanosecond, int OffsetMinutes) {
		this.year = Year;
		this.month = Month;
		this.day = Day;
		this.hour = Hour;
		this.minute = Minute;
		this.second = Second;
		this.nanosecond = Nanosecond;
		this.offsetMinutes = OffsetMinutes;
	}

	TomlDateTime();

	TomlDateTime._copy(TomlDateTime other) {
		this.year = other.year;
		this.month = other.month;
		this.day = other.day;
		this.hour = other.hour;
		this.minute = other.minute;
		this.second = other.second;
		this.nanosecond = other.nanosecond;
		this.offsetMinutes = other.offsetMinutes;
	}

	TomlDateTime copy() {
		return TomlDateTime._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is TomlDateTime && this.year == other.year && this.month == other.month && this.day == other.day && this.hour == other.hour && this.minute == other.minute && this.second == other.second && this.nanosecond == other.nanosecond && this.offsetMinutes == other.offsetMinutes;
	}

	@override
	int get hashCode => Object.hash(this.year, this.month, this.day, this.hour, this.minute, this.second, this.nanosecond, this.offsetMinutes);
}
