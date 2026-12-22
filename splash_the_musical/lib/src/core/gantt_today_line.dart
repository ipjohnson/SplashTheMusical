// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttTodayLine {
	double x = 0.0;
	double y1 = 0.0;
	double y2 = 0.0;
	String? styleClass = null;

	GanttTodayLine(double X, double Y1, double Y2, String? StyleClass) {
		this.x = X;
		this.y1 = Y1;
		this.y2 = Y2;
		this.styleClass = StyleClass;
	}

	GanttTodayLine._copy(GanttTodayLine other) {
		this.x = other.x;
		this.y1 = other.y1;
		this.y2 = other.y2;
		this.styleClass = other.styleClass;
	}

	GanttTodayLine copy() {
		return GanttTodayLine._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GanttTodayLine && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y1 == other.y1 || (this.y1.isNaN && other.y1.isNaN)) && (this.y2 == other.y2 || (this.y2.isNaN && other.y2.isNaN)) && this.styleClass == other.styleClass;
	}

	@override
	int get hashCode => Object.hash(this.x, this.y1, this.y2, this.styleClass);
}
