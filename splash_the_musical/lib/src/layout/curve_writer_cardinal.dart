// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CurveWriterCardinal implements CurveWriterICurve, StructValue {
	double _x0 = 0.0;
	double _x1 = 0.0;
	double _x2 = 0.0;
	double _y0 = 0.0;
	double _y1 = 0.0;
	double _y2 = 0.0;
	int _point = 0;

	CurveWriterCardinal();

	CurveWriterCardinal._copy(CurveWriterCardinal other) {
		this._x0 = other._x0;
		this._x1 = other._x1;
		this._x2 = other._x2;
		this._y0 = other._y0;
		this._y1 = other._y1;
		this._y2 = other._y2;
		this._point = other._point;
	}

	CurveWriterCardinal copy() {
		return CurveWriterCardinal._copy(this);
	}

	void lineStart() {
		this._x0 = this._x1 = this._x2 = this._y0 = this._y1 = this._y2 = double.nan;
		this._point = 0;
	}

	void lineEnd(PathWriter path) {
		int t1192_s = this._point;
		if (t1192_s == 2) {
			path.lineTo(this._x2, this._y2);
		} else if (t1192_s == 3) {
			this.segment(path, this._x1, this._y1);
		}
		if (this._point == 1) {
			path.closePath();
		}
	}

	void point(PathWriter path, double x, double y) {
		int t1193_s = this._point;
		if (t1193_s == 0) {
			this._point = 1;
			path.moveTo(x, y);
		} else if (t1193_s == 1) {
			this._point = 2;
			this._x1 = x;
			this._y1 = y;
		} else if (t1193_s == 2) {
			this._point = 3;
			this.segment(path, x, y);
		} else {
			this.segment(path, x, y);
		}
		this._x0 = this._x1;
		this._x1 = this._x2;
		this._x2 = x;
		this._y0 = this._y1;
		this._y1 = this._y2;
		this._y2 = y;
	}

	void segment(PathWriter path, double x, double y) {
		path.bezierCurveTo(this._x1 + (0.16666666666666666 * (this._x2 - this._x0)), this._y1 + (0.16666666666666666 * (this._y2 - this._y0)), this._x2 + (0.16666666666666666 * (this._x1 - x)), this._y2 + (0.16666666666666666 * (this._y1 - y)), this._x2, this._y2);
	}
}
