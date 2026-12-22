// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartTerminalLabel {
	late FlowchartLabelBox label;
	double x = 0.0;
	double y = 0.0;

	FlowchartTerminalLabel(FlowchartLabelBox Label, double X, double Y) {
		this.label = Label;
		this.x = X;
		this.y = Y;
	}

	FlowchartTerminalLabel._copy(FlowchartTerminalLabel other) {
		this.label = other.label;
		this.x = other.x;
		this.y = other.y;
	}

	FlowchartTerminalLabel copy() {
		return FlowchartTerminalLabel._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartTerminalLabel && this.label == other.label && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.label, this.x, this.y);
}
