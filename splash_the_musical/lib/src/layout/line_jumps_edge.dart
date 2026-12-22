// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class LineJumpsEdge {
	late String id;
	late List<PathPoint> points;
	String? curve = null;
	String? arrowTypeStart = null;
	String? arrowTypeEnd = null;

	LineJumpsEdge(String Id, List<PathPoint> Points, String? Curve, String? ArrowTypeStart, String? ArrowTypeEnd) {
		this.id = Id;
		this.points = Points;
		this.curve = Curve;
		this.arrowTypeStart = ArrowTypeStart;
		this.arrowTypeEnd = ArrowTypeEnd;
	}

	LineJumpsEdge._copy(LineJumpsEdge other) {
		this.id = other.id;
		this.points = other.points;
		this.curve = other.curve;
		this.arrowTypeStart = other.arrowTypeStart;
		this.arrowTypeEnd = other.arrowTypeEnd;
	}

	LineJumpsEdge copy() {
		return LineJumpsEdge._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LineJumpsEdge && this.id == other.id && this.points == other.points && this.curve == other.curve && this.arrowTypeStart == other.arrowTypeStart && this.arrowTypeEnd == other.arrowTypeEnd;
	}

	@override
	int get hashCode => Object.hash(this.id, this.points, this.curve, this.arrowTypeStart, this.arrowTypeEnd);
}
