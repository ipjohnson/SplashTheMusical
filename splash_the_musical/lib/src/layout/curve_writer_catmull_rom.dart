// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CurveWriterCatmullRom implements CurveWriterICurve, StructValue {
	double _x0 = 0.0;
	double _x1 = 0.0;
	double _x2 = 0.0;
	double _y0 = 0.0;
	double _y1 = 0.0;
	double _y2 = 0.0;
	double _l01A = 0.0;
	double _l12A = 0.0;
	double _l23A = 0.0;
	double _l01A2 = 0.0;
	double _l12A2 = 0.0;
	double _l23A2 = 0.0;
	int _point = 0;

	CurveWriterCatmullRom();

	CurveWriterCatmullRom._copy(CurveWriterCatmullRom other) {
		this._x0 = other._x0;
		this._x1 = other._x1;
		this._x2 = other._x2;
		this._y0 = other._y0;
		this._y1 = other._y1;
		this._y2 = other._y2;
		this._l01A = other._l01A;
		this._l12A = other._l12A;
		this._l23A = other._l23A;
		this._l01A2 = other._l01A2;
		this._l12A2 = other._l12A2;
		this._l23A2 = other._l23A2;
		this._point = other._point;
	}

	CurveWriterCatmullRom copy() {
		return CurveWriterCatmullRom._copy(this);
	}

	void lineStart() {
		this._x0 = this._x1 = this._x2 = this._y0 = this._y1 = this._y2 = double.nan;
		this._l01A = this._l12A = this._l23A = this._l01A2 = this._l12A2 = this._l23A2 = 0.0;
		this._point = 0;
	}

	void lineEnd(PathWriter path) {
		int t1194_s = this._point;
		if (t1194_s == 2) {
			path.lineTo(this._x2, this._y2);
		} else if (t1194_s == 3) {
			this.point(path, this._x2, this._y2);
		}
		if (this._point == 1) {
			path.closePath();
		}
	}

	void point(PathWriter path, double x, double y) {
		if (this._point != 0) {
			double x23 = this._x2 - x;
			double y23 = this._y2 - y;
			this._l23A2 = JsMath.pow((x23 * x23) + (y23 * y23), 0.5);
			this._l23A = math.sqrt(this._l23A2);
		}
		int t1195_s = this._point;
		if (t1195_s == 0) {
			this._point = 1;
			path.moveTo(x, y);
		} else if (t1195_s == 1) {
			this._point = 2;
		} else if (t1195_s == 2) {
			this._point = 3;
			this.segment(path, x, y);
		} else {
			this.segment(path, x, y);
		}
		this._l01A = this._l12A;
		this._l12A = this._l23A;
		this._l01A2 = this._l12A2;
		this._l12A2 = this._l23A2;
		this._x0 = this._x1;
		this._x1 = this._x2;
		this._x2 = x;
		this._y0 = this._y1;
		this._y1 = this._y2;
		this._y2 = y;
	}

	void segment(PathWriter path, double x, double y) {
		double x1 = this._x1;
		double y1 = this._y1;
		double x2 = this._x2;
		double y2 = this._y2;
		if (this._l01A > 1E-12) {
			double a = ((2.0 * this._l01A2) + ((3.0 * this._l01A) * this._l12A)) + this._l12A2;
			double n = (3.0 * this._l01A) * (this._l01A + this._l12A);
			x1 = (((x1 * a) - (this._x0 * this._l12A2)) + (this._x2 * this._l01A2)) / n;
			y1 = (((y1 * a) - (this._y0 * this._l12A2)) + (this._y2 * this._l01A2)) / n;
		}
		if (this._l23A > 1E-12) {
			double b = ((2.0 * this._l23A2) + ((3.0 * this._l23A) * this._l12A)) + this._l12A2;
			double m = (3.0 * this._l23A) * (this._l23A + this._l12A);
			x2 = (((x2 * b) + (this._x1 * this._l23A2)) - (x * this._l12A2)) / m;
			y2 = (((y2 * b) + (this._y1 * this._l23A2)) - (y * this._l12A2)) / m;
		}
		path.bezierCurveTo(x1, y1, x2, y2, this._x2, this._y2);
	}
}
