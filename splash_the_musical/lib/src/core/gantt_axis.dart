// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttAxis {
	bool top = false;
	double translateX = 0.0;
	double translateY = 0.0;
	double tickSize = 0.0;
	late String domain;
	late List<GanttTick> ticks;

	GanttAxis(bool Top, double TranslateX, double TranslateY, double TickSize, String Domain, List<GanttTick> Ticks) {
		this.top = Top;
		this.translateX = TranslateX;
		this.translateY = TranslateY;
		this.tickSize = TickSize;
		this.domain = Domain;
		this.ticks = Ticks;
	}

	GanttAxis._copy(GanttAxis other) {
		this.top = other.top;
		this.translateX = other.translateX;
		this.translateY = other.translateY;
		this.tickSize = other.tickSize;
		this.domain = other.domain;
		this.ticks = other.ticks;
	}

	GanttAxis copy() {
		return GanttAxis._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GanttAxis && this.top == other.top && (this.translateX == other.translateX || (this.translateX.isNaN && other.translateX.isNaN)) && (this.translateY == other.translateY || (this.translateY.isNaN && other.translateY.isNaN)) && (this.tickSize == other.tickSize || (this.tickSize.isNaN && other.tickSize.isNaN)) && this.domain == other.domain && this.ticks == other.ticks;
	}

	@override
	int get hashCode => Object.hash(this.top, this.translateX, this.translateY, this.tickSize, this.domain, this.ticks);
}
