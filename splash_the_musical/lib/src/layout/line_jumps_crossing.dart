// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class LineJumpsCrossing {
	late String jumpEdgeId;
	late String otherEdgeId;
	int segIndex = 0;
	double t = 0.0;
	late PathPoint point;

	LineJumpsCrossing(String JumpEdgeId, String OtherEdgeId, int SegIndex, double T, PathPoint Point) {
		this.jumpEdgeId = JumpEdgeId;
		this.otherEdgeId = OtherEdgeId;
		this.segIndex = SegIndex;
		this.t = T;
		this.point = Point;
	}

	LineJumpsCrossing._copy(LineJumpsCrossing other) {
		this.jumpEdgeId = other.jumpEdgeId;
		this.otherEdgeId = other.otherEdgeId;
		this.segIndex = other.segIndex;
		this.t = other.t;
		this.point = other.point;
	}

	LineJumpsCrossing copy() {
		return LineJumpsCrossing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LineJumpsCrossing && this.jumpEdgeId == other.jumpEdgeId && this.otherEdgeId == other.otherEdgeId && this.segIndex == other.segIndex && (this.t == other.t || (this.t.isNaN && other.t.isNaN)) && this.point == other.point;
	}

	@override
	int get hashCode => Object.hash(this.jumpEdgeId, this.otherEdgeId, this.segIndex, this.t, this.point);
}
