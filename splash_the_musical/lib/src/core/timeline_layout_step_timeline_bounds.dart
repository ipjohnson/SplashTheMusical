// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TimelineLayoutStepTimelineBounds {
	bool any = false;
	double left = 0.0;
	double top = 0.0;
	double right = 0.0;
	double bottom = 0.0;

	TimelineLayoutStepTimelineBounds.ofBoolDoubleDoubleDoubleDouble(bool Any, double Left, double Top, double Right, double Bottom) {
		this.any = Any;
		this.left = Left;
		this.top = Top;
		this.right = Right;
		this.bottom = Bottom;
	}

	TimelineLayoutStepTimelineBounds();

	TimelineLayoutStepTimelineBounds._copy(TimelineLayoutStepTimelineBounds other) {
		this.any = other.any;
		this.left = other.left;
		this.top = other.top;
		this.right = other.right;
		this.bottom = other.bottom;
	}

	TimelineLayoutStepTimelineBounds copy() {
		return TimelineLayoutStepTimelineBounds._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is TimelineLayoutStepTimelineBounds && this.any == other.any && (this.left == other.left || (this.left.isNaN && other.left.isNaN)) && (this.top == other.top || (this.top.isNaN && other.top.isNaN)) && (this.right == other.right || (this.right.isNaN && other.right.isNaN)) && (this.bottom == other.bottom || (this.bottom.isNaN && other.bottom.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.any, this.left, this.top, this.right, this.bottom);

	(double, double, double, double) get box {
		return this.any ? (this.left, this.top, this.right - this.left, this.bottom - this.top) : (0.0, 0.0, 0.0, 0.0);
	}

	TimelineLayoutStepTimelineBounds union(double left, double top, double right, double bottom) {
		return this.any ? (TimelineLayoutStepTimelineBounds.ofBoolDoubleDoubleDoubleDouble(true, math.min(this.left, left), math.min(this.top, top), math.max(this.right, right), math.max(this.bottom, bottom))) : (TimelineLayoutStepTimelineBounds.ofBoolDoubleDoubleDoubleDouble(true, left, top, right, bottom));
	}
}
