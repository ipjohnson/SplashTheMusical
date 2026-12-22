// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartElkFrameSegment {
	late PathPoint a;
	late PathPoint b;

	FlowchartElkFrameSegment.ofPathPointPathPoint(PathPoint A, PathPoint B) {
		this.a = A;
		this.b = B;
	}

	FlowchartElkFrameSegment();

	FlowchartElkFrameSegment._copy(FlowchartElkFrameSegment other) {
		this.a = other.a;
		this.b = other.b;
	}

	FlowchartElkFrameSegment copy() {
		return FlowchartElkFrameSegment._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartElkFrameSegment && this.a == other.a && this.b == other.b;
	}

	@override
	int get hashCode => Object.hash(this.a, this.b);
}
