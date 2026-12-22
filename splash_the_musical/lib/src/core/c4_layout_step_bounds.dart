// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4LayoutStepBounds {
	double startX = 0.0;
	double stopX = 0.0;
	double startY = 0.0;
	double stopY = 0.0;
	double widthLimit = 0.0;
	double _nextStartX = 0.0;
	double _nextStopX = 0.0;
	double _nextStartY = 0.0;
	double _nextStopY = 0.0;
	int _count = 0;

	void setData(double startX, double stopX, double startY, double stopY) {
		this._nextStartX = this.startX = startX;
		this._nextStopX = this.stopX = stopX;
		this._nextStartY = this.startY = startY;
		this._nextStopY = this.stopY = stopY;
	}

	(double, double) insert(double width, double height, double margin, double shapeInRow, double nextLinePaddingX) {
		this._count++;
		double startX = (this._nextStartX == this._nextStopX) ? (this._nextStopX + margin) : (this._nextStopX + (margin * 2.0));
		double stopX = startX + width;
		double startY = this._nextStartY + (margin * 2.0);
		double stopY = startY + height;
		if (((startX >= this.widthLimit) || (stopX >= this.widthLimit)) || ((this._count.toDouble()) > shapeInRow)) {
			startX = (this._nextStartX + margin) + nextLinePaddingX;
			startY = this._nextStopY + (margin * 2.0);
			this._nextStopX = stopX = startX + width;
			this._nextStartY = this._nextStopY;
			this._nextStopY = stopY = startY + height;
			this._count = 1;
		}
		this.startX = math.min(startX, this.startX);
		this.startY = math.min(startY, this.startY);
		this.stopX = math.max(stopX, this.stopX);
		this.stopY = math.max(stopY, this.stopY);
		this._nextStartX = math.min(startX, this._nextStartX);
		this._nextStartY = math.min(startY, this._nextStartY);
		this._nextStopX = math.max(stopX, this._nextStopX);
		this._nextStopY = math.max(stopY, this._nextStopY);
		return (startX, startY);
	}

	void bumpLastMargin(double margin) {
		this.stopX += margin;
		this.stopY += margin;
	}
}
