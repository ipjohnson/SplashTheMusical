// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartElkBox {
	double x1 = 0.0;
	double y1 = 0.0;
	double x2 = 0.0;
	double y2 = 0.0;

	FlowchartElkBox.ofDoubleDoubleDoubleDouble(double X1, double Y1, double X2, double Y2) {
		this.x1 = X1;
		this.y1 = Y1;
		this.x2 = X2;
		this.y2 = Y2;
	}

	FlowchartElkBox();

	FlowchartElkBox._copy(FlowchartElkBox other) {
		this.x1 = other.x1;
		this.y1 = other.y1;
		this.x2 = other.x2;
		this.y2 = other.y2;
	}

	FlowchartElkBox copy() {
		return FlowchartElkBox._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartElkBox && (this.x1 == other.x1 || (this.x1.isNaN && other.x1.isNaN)) && (this.y1 == other.y1 || (this.y1.isNaN && other.y1.isNaN)) && (this.x2 == other.x2 || (this.x2.isNaN && other.x2.isNaN)) && (this.y2 == other.y2 || (this.y2.isNaN && other.y2.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x1, this.y1, this.x2, this.y2);
}
