// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CynefinArrow {
	int from = 0;
	int to = 0;
	double x1 = 0.0;
	double y1 = 0.0;
	double controlX = 0.0;
	double controlY = 0.0;
	double x2 = 0.0;
	double y2 = 0.0;
	String? label = null;
	String owner = "";

	CynefinArrow(int From, int To, double X1, double Y1, double ControlX, double ControlY, double X2, double Y2, String? Label) {
		this.from = From;
		this.to = To;
		this.x1 = X1;
		this.y1 = Y1;
		this.controlX = ControlX;
		this.controlY = ControlY;
		this.x2 = X2;
		this.y2 = Y2;
		this.label = Label;
	}

	CynefinArrow._copy(CynefinArrow other) {
		this.from = other.from;
		this.to = other.to;
		this.x1 = other.x1;
		this.y1 = other.y1;
		this.controlX = other.controlX;
		this.controlY = other.controlY;
		this.x2 = other.x2;
		this.y2 = other.y2;
		this.label = other.label;
		this.owner = other.owner;
	}

	CynefinArrow copy() {
		return CynefinArrow._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CynefinArrow && this.from == other.from && this.to == other.to && (this.x1 == other.x1 || (this.x1.isNaN && other.x1.isNaN)) && (this.y1 == other.y1 || (this.y1.isNaN && other.y1.isNaN)) && (this.controlX == other.controlX || (this.controlX.isNaN && other.controlX.isNaN)) && (this.controlY == other.controlY || (this.controlY.isNaN && other.controlY.isNaN)) && (this.x2 == other.x2 || (this.x2.isNaN && other.x2.isNaN)) && (this.y2 == other.y2 || (this.y2.isNaN && other.y2.isNaN)) && this.label == other.label && this.owner == other.owner;
	}

	@override
	int get hashCode => Object.hash(this.from, this.to, this.x1, this.y1, this.controlX, this.controlY, this.x2, this.y2, this.label, this.owner);
}
