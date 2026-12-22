// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CurveWriterBump implements CurveWriterICurve, StructValue {
	bool horizontal = false;
	double _x0 = 0.0;
	double _y0 = 0.0;
	int _point = 0;

	CurveWriterBump.ofBool(bool horizontal) {
		this.horizontal = horizontal;
	}

	CurveWriterBump();

	CurveWriterBump._copy(CurveWriterBump other) {
		this.horizontal = other.horizontal;
		this._x0 = other._x0;
		this._y0 = other._y0;
		this._point = other._point;
	}

	CurveWriterBump copy() {
		return CurveWriterBump._copy(this);
	}

	void lineStart() {
		this._point = 0;
	}

	void lineEnd(PathWriter path) {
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
			if (this.horizontal) {
				this._x0 = (this._x0 + x) / 2.0;
				path.bezierCurveTo(this._x0, this._y0, this._x0, y, x, y);
			} else {
				this._y0 = (this._y0 + y) / 2.0;
				path.bezierCurveTo(this._x0, this._y0, x, this._y0, x, y);
			}
		}
		this._x0 = x;
		this._y0 = y;
	}
}
