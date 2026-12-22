// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttTick {
	double x = 0.0;
	late String label;

	GanttTick(double X, String Label) {
		this.x = X;
		this.label = Label;
	}

	GanttTick._copy(GanttTick other) {
		this.x = other.x;
		this.label = other.label;
	}

	GanttTick copy() {
		return GanttTick._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GanttTick && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && this.label == other.label;
	}

	@override
	int get hashCode => Object.hash(this.x, this.label);
}
