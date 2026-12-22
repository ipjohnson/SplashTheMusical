// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PieArcD3Path {
	late StringBuffer _text;
	PathWriter _numbers = PathWriter();
	double _x0 = 0.0;
	double _y0 = 0.0;
	double? _x1 = null;
	double _y1 = 0.0;

	PieArcD3Path.ofStringBuilder(StringBuffer text) {
		this._numbers = PathWriter.ofStringBuilderNullableInt(text, 3);
		this._text = text;
	}

	PieArcD3Path();

	PieArcD3Path._copy(PieArcD3Path other) {
		this._text = other._text;
		this._numbers = other._numbers.copy();
		this._x0 = other._x0;
		this._y0 = other._y0;
		this._x1 = other._x1;
		this._y1 = other._y1;
	}

	PieArcD3Path copy() {
		return PieArcD3Path._copy(this);
	}

	StringBuffer get text {
		return this._text;
	}

	void moveTo(double x, double y) {
		this._x0 = x;
		this._y0 = y;
		this._x1 = x;
		this._y1 = y;
		this.command(77, x, y);
	}

	void lineTo(double x, double y) {
		this._x1 = x;
		this._y1 = y;
		this.command(76, x, y);
	}

	void closePath() {
		if (this._x1 != null) {
			this._x1 = this._x0;
			this._y1 = this._y0;
			(this._text..writeCharCode(90));
		}
	}

	void arc(double r, double a0, double a1, bool ccw) {
		double dx = r * JsMath.cos(a0);
		double dy = r * JsMath.sin(a0);
		int cw = ccw ? 0 : 1;
		double da = ccw ? (a0 - a1) : (a1 - a0);
		double? t13369_p;
		if ((t13369_p = this._x1) == null) {
			this.command(77, dx, dy);
		} else if (((t13369_p! - dx).abs() > 1E-06) || ((this._y1 - dy).abs() > 1E-06)) {
			this.command(76, dx, dy);
		}
		if (r == 0.0) {
			return;
		}
		if (da < 0.0) {
			da = (da.remainder(6.283185307179586)) + 6.283185307179586;
		}
		if (da > 6.283184307179586) {
			this.arcCommand(r, 1, cw, -dx, -dy);
			this.arcCommand(r, 1, cw, dx, dy);
			this._x1 = dx;
			this._y1 = dy;
		} else if (da > 1E-06) {
			double x = r * JsMath.cos(a1);
			double y = r * JsMath.sin(a1);
			this.arcCommand(r, (da >= 3.141592653589793) ? 1 : 0, cw, x, y);
			this._x1 = x;
			this._y1 = y;
		}
	}

	void arcCommand(double r, int large, int sweep, double x, double y) {
		(this._text..writeCharCode(65));
		this._numbers.number(r);
		(this._text..writeCharCode(44));
		this._numbers.number(r);
		(this._text..write(",0," ?? ""));
		this._numbers.number(large.toDouble());
		(this._text..writeCharCode(44));
		this._numbers.number(sweep.toDouble());
		(this._text..writeCharCode(44));
		this._numbers.number(x);
		(this._text..writeCharCode(44));
		this._numbers.number(y);
	}

	void command(int command, double x, double y) {
		(this._text..writeCharCode(command));
		this._numbers.number(x);
		(this._text..writeCharCode(44));
		this._numbers.number(y);
	}
}
