// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowEdgeStep {
	int step = 0;
	int count = 0;
	double duration = 0.0;
	bool showNumber = false;

	FlowEdgeStep(int Step, int Count, double Duration, bool ShowNumber) {
		this.step = Step;
		this.count = Count;
		this.duration = Duration;
		this.showNumber = ShowNumber;
	}

	FlowEdgeStep._copy(FlowEdgeStep other) {
		this.step = other.step;
		this.count = other.count;
		this.duration = other.duration;
		this.showNumber = other.showNumber;
	}

	FlowEdgeStep copy() {
		return FlowEdgeStep._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowEdgeStep && this.step == other.step && this.count == other.count && (this.duration == other.duration || (this.duration.isNaN && other.duration.isNaN)) && this.showNumber == other.showNumber;
	}

	@override
	int get hashCode => Object.hash(this.step, this.count, this.duration, this.showNumber);
}
