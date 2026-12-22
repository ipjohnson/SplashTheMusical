// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class LineJumpsCorner {
	double startX = 0.0;
	double startY = 0.0;
	double endX = 0.0;
	double endY = 0.0;
	double ctrlX = 0.0;
	double ctrlY = 0.0;
	double cutLength = 0.0;

	LineJumpsCorner.ofDoubleDoubleDoubleDoubleDoubleDoubleDouble(double StartX, double StartY, double EndX, double EndY, double CtrlX, double CtrlY, double CutLength) {
		this.startX = StartX;
		this.startY = StartY;
		this.endX = EndX;
		this.endY = EndY;
		this.ctrlX = CtrlX;
		this.ctrlY = CtrlY;
		this.cutLength = CutLength;
	}

	LineJumpsCorner();

	LineJumpsCorner._copy(LineJumpsCorner other) {
		this.startX = other.startX;
		this.startY = other.startY;
		this.endX = other.endX;
		this.endY = other.endY;
		this.ctrlX = other.ctrlX;
		this.ctrlY = other.ctrlY;
		this.cutLength = other.cutLength;
	}

	LineJumpsCorner copy() {
		return LineJumpsCorner._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LineJumpsCorner && (this.startX == other.startX || (this.startX.isNaN && other.startX.isNaN)) && (this.startY == other.startY || (this.startY.isNaN && other.startY.isNaN)) && (this.endX == other.endX || (this.endX.isNaN && other.endX.isNaN)) && (this.endY == other.endY || (this.endY.isNaN && other.endY.isNaN)) && (this.ctrlX == other.ctrlX || (this.ctrlX.isNaN && other.ctrlX.isNaN)) && (this.ctrlY == other.ctrlY || (this.ctrlY.isNaN && other.ctrlY.isNaN)) && (this.cutLength == other.cutLength || (this.cutLength.isNaN && other.cutLength.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.startX, this.startY, this.endX, this.endY, this.ctrlX, this.ctrlY, this.cutLength);
}
