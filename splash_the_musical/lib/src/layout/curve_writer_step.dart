// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CurveWriterStep implements CurveWriterICurve, StructValue {
	double t = 0.0;
	double _x = 0.0;
	double _y = 0.0;
	int _point = 0;

	CurveWriterStep.ofDouble(double t) {
		this.t = t;
	}

	CurveWriterStep();

	CurveWriterStep._copy(CurveWriterStep other) {
		this.t = other.t;
		this._x = other._x;
		this._y = other._y;
		this._point = other._point;
	}

	CurveWriterStep copy() {
		return CurveWriterStep._copy(this);
	}

	void lineStart() {
		this._x = this._y = double.nan;
		this._point = 0;
	}

	void lineEnd(PathWriter path) {
		if (((0.0 < this.t) && (this.t < 1.0)) && (this._point == 2)) {
			path.lineTo(this._x, this._y);
		}
		if (this._point == 1) {
			path.closePath();
		}
	}

	void point(PathWriter path, double x, double y) {
		if (this._point == 0) {
			this._point = 1;
			path.moveTo(x, y);
		} else {
			this._point = 2;
			if (this.t <= 0.0) {
				path.lineTo(this._x, y);
				path.lineTo(x, y);
			} else {
				double x1 = (this._x * (1.0 - this.t)) + (x * this.t);
				path.lineTo(x1, this._y);
				path.lineTo(x1, y);
			}
		}
		this._x = x;
		this._y = y;
	}
}
