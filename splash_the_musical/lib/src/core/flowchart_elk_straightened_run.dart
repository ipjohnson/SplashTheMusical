// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartElkStraightenedRun {
	late PathPoint oldA;
	late PathPoint oldB;
	late PathPoint newA;
	late PathPoint newB;

	FlowchartElkStraightenedRun.ofPathPointPathPointPathPointPathPoint(PathPoint OldA, PathPoint OldB, PathPoint NewA, PathPoint NewB) {
		this.oldA = OldA;
		this.oldB = OldB;
		this.newA = NewA;
		this.newB = NewB;
	}

	FlowchartElkStraightenedRun();

	FlowchartElkStraightenedRun._copy(FlowchartElkStraightenedRun other) {
		this.oldA = other.oldA;
		this.oldB = other.oldB;
		this.newA = other.newA;
		this.newB = other.newB;
	}

	FlowchartElkStraightenedRun copy() {
		return FlowchartElkStraightenedRun._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartElkStraightenedRun && this.oldA == other.oldA && this.oldB == other.oldB && this.newA == other.newA && this.newB == other.newB;
	}

	@override
	int get hashCode => Object.hash(this.oldA, this.oldB, this.newA, this.newB);
}
