// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowLabelGroup {
	late String class_;
	double x = 0.0;
	double y = 0.0;
	late List<(FlowchartLabelBox, double)> labels;

	FlowLabelGroup.ofStringDoubleDoubleIReadOnlyList(String Class, double X, double Y, List<(FlowchartLabelBox, double)> Labels) {
		this.class_ = Class;
		this.x = X;
		this.y = Y;
		this.labels = Labels;
	}

	FlowLabelGroup();

	FlowLabelGroup._copy(FlowLabelGroup other) {
		this.class_ = other.class_;
		this.x = other.x;
		this.y = other.y;
		this.labels = other.labels;
	}

	FlowLabelGroup copy() {
		return FlowLabelGroup._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowLabelGroup && this.class_ == other.class_ && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && this.labels == other.labels;
	}

	@override
	int get hashCode => Object.hash(this.class_, this.x, this.y, this.labels);
}
