// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartEdgeStep {
	int step = 0;
	double begin = 0.0;
	double duration = 0.0;
	double gap = 0.0;
	late String motionPath;
	String? color = null;
	bool showNumber = false;
	late String badgeFill;
	late String badgeText;
	int count = 0;

	FlowchartEdgeStep(int Step, double Begin, double Duration, double Gap, String MotionPath, String? Color, bool ShowNumber) {
		this.step = Step;
		this.begin = Begin;
		this.duration = Duration;
		this.gap = Gap;
		this.motionPath = MotionPath;
		this.color = Color;
		this.showNumber = ShowNumber;
	}

	FlowchartEdgeStep._copy(FlowchartEdgeStep other) {
		this.step = other.step;
		this.begin = other.begin;
		this.duration = other.duration;
		this.gap = other.gap;
		this.motionPath = other.motionPath;
		this.color = other.color;
		this.showNumber = other.showNumber;
		this.badgeFill = other.badgeFill;
		this.badgeText = other.badgeText;
		this.count = other.count;
	}

	FlowchartEdgeStep copy() {
		return FlowchartEdgeStep._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartEdgeStep && this.step == other.step && (this.begin == other.begin || (this.begin.isNaN && other.begin.isNaN)) && (this.duration == other.duration || (this.duration.isNaN && other.duration.isNaN)) && (this.gap == other.gap || (this.gap.isNaN && other.gap.isNaN)) && this.motionPath == other.motionPath && this.color == other.color && this.showNumber == other.showNumber && this.badgeFill == other.badgeFill && this.badgeText == other.badgeText && this.count == other.count;
	}

	@override
	int get hashCode => Object.hash(this.step, this.begin, this.duration, this.gap, this.motionPath, this.color, this.showNumber, this.badgeFill, this.badgeText, this.count);
}
