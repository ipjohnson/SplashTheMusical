// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttTimeAxis {
	late GanttTimeScale scale;
	double left = 0.0;
	double top = 0.0;
	double bottom = 0.0;

	GanttTimeAxis(GanttTimeScale Scale, double Left, double Top, double Bottom) {
		this.scale = Scale;
		this.left = Left;
		this.top = Top;
		this.bottom = Bottom;
	}

	GanttTimeAxis._copy(GanttTimeAxis other) {
		this.scale = other.scale;
		this.left = other.left;
		this.top = other.top;
		this.bottom = other.bottom;
	}

	GanttTimeAxis copy() {
		return GanttTimeAxis._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GanttTimeAxis && this.scale == other.scale && (this.left == other.left || (this.left.isNaN && other.left.isNaN)) && (this.top == other.top || (this.top.isNaN && other.top.isNaN)) && (this.bottom == other.bottom || (this.bottom.isNaN && other.bottom.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.scale, this.left, this.top, this.bottom);

	double x(double time) {
		double span = this.scale.domainEnd - this.scale.domainStart;
		double t = (span != 0.0) ? ((time - this.scale.domainStart) / span) : 0.5;
		return (this.left + this.scale.rangeStart) + ((this.scale.rangeEnd - this.scale.rangeStart) * t);
	}
}
