// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CosePositionedEdge {
	late String id;
	late String source;
	late String target;
	double startX = 0.0;
	double startY = 0.0;
	double midX = 0.0;
	double midY = 0.0;
	double endX = 0.0;
	double endY = 0.0;

	CosePositionedEdge.ofStringStringStringDoubleDoubleDoubleDoubleDoubleDouble(String Id, String Source, String Target, double StartX, double StartY, double MidX, double MidY, double EndX, double EndY) {
		this.id = Id;
		this.source = Source;
		this.target = Target;
		this.startX = StartX;
		this.startY = StartY;
		this.midX = MidX;
		this.midY = MidY;
		this.endX = EndX;
		this.endY = EndY;
	}

	CosePositionedEdge();

	CosePositionedEdge._copy(CosePositionedEdge other) {
		this.id = other.id;
		this.source = other.source;
		this.target = other.target;
		this.startX = other.startX;
		this.startY = other.startY;
		this.midX = other.midX;
		this.midY = other.midY;
		this.endX = other.endX;
		this.endY = other.endY;
	}

	CosePositionedEdge copy() {
		return CosePositionedEdge._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CosePositionedEdge && this.id == other.id && this.source == other.source && this.target == other.target && (this.startX == other.startX || (this.startX.isNaN && other.startX.isNaN)) && (this.startY == other.startY || (this.startY.isNaN && other.startY.isNaN)) && (this.midX == other.midX || (this.midX.isNaN && other.midX.isNaN)) && (this.midY == other.midY || (this.midY.isNaN && other.midY.isNaN)) && (this.endX == other.endX || (this.endX.isNaN && other.endX.isNaN)) && (this.endY == other.endY || (this.endY.isNaN && other.endY.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.id, this.source, this.target, this.startX, this.startY, this.midX, this.midY, this.endX, this.endY);
}
