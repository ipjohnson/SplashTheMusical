// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartStepBadgesObstacle {
	double x = 0.0;
	double y = 0.0;
	double halfWidth = 0.0;
	double halfHeight = 0.0;

	FlowchartStepBadgesObstacle.ofDoubleDoubleDoubleDouble(double X, double Y, double HalfWidth, double HalfHeight) {
		this.x = X;
		this.y = Y;
		this.halfWidth = HalfWidth;
		this.halfHeight = HalfHeight;
	}

	FlowchartStepBadgesObstacle();

	FlowchartStepBadgesObstacle._copy(FlowchartStepBadgesObstacle other) {
		this.x = other.x;
		this.y = other.y;
		this.halfWidth = other.halfWidth;
		this.halfHeight = other.halfHeight;
	}

	FlowchartStepBadgesObstacle copy() {
		return FlowchartStepBadgesObstacle._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartStepBadgesObstacle && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.halfWidth == other.halfWidth || (this.halfWidth.isNaN && other.halfWidth.isNaN)) && (this.halfHeight == other.halfHeight || (this.halfHeight.isNaN && other.halfHeight.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.halfWidth, this.halfHeight);
}
