// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TimelineLayoutStepTask {
	late String section;
	late TimelinePeriod period;

	TimelineLayoutStepTask.ofStringTimelinePeriod(String Section, TimelinePeriod Period) {
		this.section = Section;
		this.period = Period;
	}

	TimelineLayoutStepTask();

	TimelineLayoutStepTask._copy(TimelineLayoutStepTask other) {
		this.section = other.section;
		this.period = other.period;
	}

	TimelineLayoutStepTask copy() {
		return TimelineLayoutStepTask._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is TimelineLayoutStepTask && this.section == other.section && this.period == other.period;
	}

	@override
	int get hashCode => Object.hash(this.section, this.period);
}
