// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CurveWriterMonotone implements CurveWriterICurve, StructValue {
	bool reflect = false;
	double _x0 = 0.0;
	double _x1 = 0.0;
	double _y0 = 0.0;
	double _y1 = 0.0;
	double _t0 = 0.0;
	int _point = 0;

	CurveWriterMonotone.ofBool(bool reflect) {
		this.reflect = reflect;
	}

	CurveWriterMonotone();

	CurveWriterMonotone._copy(CurveWriterMonotone other) {
		this.reflect = other.reflect;
		this._x0 = other._x0;
		this._x1 = other._x1;
		this._y0 = other._y0;
		this._y1 = other._y1;
		this._t0 = other._t0;
		this._point = other._point;
	}

	CurveWriterMonotone copy() {
		return CurveWriterMonotone._copy(this);
	}

	void lineStart() {
		this._x0 = this._x1 = this._y0 = this._y1 = this._t0 = double.nan;
		this._point = 0;
	}

	void lineEnd(PathWriter path) {
		int t1196_s = this._point;
		if (t1196_s == 2) {
			this.lineTo(path, this._x1, this._y1);
		} else if (t1196_s == 3) {
			this.hermite(path, this._t0, this.slope2(this._t0));
		}
		if (this._point == 1) {
			path.closePath();
		}
	}

	void point(PathWriter path, double x, double y) {
		if (this.reflect) {
			double t1197_d = y;
			double t1198_d = x;
			x = t1197_d;
			y = t1198_d;
		}
		double t1 = double.nan;
		if ((x == this._x1) && (y == this._y1)) {
			return;
		}
		int t1199_s = this._point;
		if (t1199_s == 0) {
			this._point = 1;
			if (this.reflect) {
				path.moveTo(y, x);
			} else {
				path.moveTo(x, y);
			}
		} else if (t1199_s == 1) {
			this._point = 2;
		} else if (t1199_s == 2) {
			this._point = 3;
			t1 = this.slope3(x, y);
			this.hermite(path, this.slope2(t1), t1);
		} else {
			t1 = this.slope3(x, y);
			this.hermite(path, this._t0, t1);
		}
		this._x0 = this._x1;
		this._x1 = x;
		this._y0 = this._y1;
		this._y1 = y;
		this._t0 = t1;
	}

	double slope3(double x2, double y2) {
		double h0 = this._x1 - this._x0;
		double h1 = x2 - this._x1;
		double s0 = (this._y1 - this._y0) / (CurveWriter.truthy(h0) ? h0 : ((h1 < 0.0) ? (-0.0) : 0.0));
		double s1 = (y2 - this._y1) / (CurveWriter.truthy(h1) ? h1 : ((h0 < 0.0) ? (-0.0) : 0.0));
		double p = ((s0 * h1) + (s1 * h0)) / (h0 + h1);
		double slope = (CurveWriterMonotone.sign(s0) + CurveWriterMonotone.sign(s1)) * math.min(math.min(s0.abs(), s1.abs()), 0.5 * p.abs());
		return CurveWriter.truthy(slope) ? slope : 0.0;
	}

	double slope2(double t) {
		double h = this._x1 - this._x0;
		return CurveWriter.truthy(h) ? ((((3.0 * (this._y1 - this._y0)) / h) - t) / 2.0) : t;
	}

	static double sign(double x) {
		return ((x < 0.0) ? (-1) : 1).toDouble();
	}

	void hermite(PathWriter path, double t0, double t1) {
		double dx = (this._x1 - this._x0) / 3.0;
		if (this.reflect) {
			path.bezierCurveTo(this._y0 + (dx * t0), this._x0 + dx, this._y1 - (dx * t1), this._x1 - dx, this._y1, this._x1);
		} else {
			path.bezierCurveTo(this._x0 + dx, this._y0 + (dx * t0), this._x1 - dx, this._y1 - (dx * t1), this._x1, this._y1);
		}
	}

	void lineTo(PathWriter path, double x, double y) {
		if (this.reflect) {
			path.lineTo(y, x);
		} else {
			path.lineTo(x, y);
		}
	}
}
