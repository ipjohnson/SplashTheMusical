// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PathWriter {
	late StringBuffer _text;
	static const int LineDigits = 3;
	double _scale = 0.0;
	bool _hasSubpath = false;

	PathWriter.ofStringBuilderNullableInt(StringBuffer text, int? digits) {
		this._scale = (digits != null) ? JsMath.pow(10.0, digits!.toDouble()) : double.nan;
		this._text = text;
	}

	PathWriter();

	PathWriter._copy(PathWriter other) {
		this._text = other._text;
		this._scale = other._scale;
		this._hasSubpath = other._hasSubpath;
	}

	PathWriter copy() {
		return PathWriter._copy(this);
	}

	StringBuffer get text {
		return this._text;
	}

	void moveTo(double x, double y) {
		this._hasSubpath = true;
		this.command(77, x, y);
	}

	void lineTo(double x, double y) {
		this.command(76, x, y);
	}

	void bezierCurveTo(double x1, double y1, double x2, double y2, double x, double y) {
		this.command(67, x1, y1);
		(this._text..writeCharCode(44));
		this.number(x2);
		(this._text..writeCharCode(44));
		this.number(y2);
		(this._text..writeCharCode(44));
		this.number(x);
		(this._text..writeCharCode(44));
		this.number(y);
	}

	void closePath() {
		if (this._hasSubpath) {
			(this._text..writeCharCode(90));
		}
	}

	void number(double value) {
		if (!this._scale.isNaN) {
			value = JsMath.round(value * this._scale) / this._scale;
		}
		int buffer_n = 32;
		int buffer_o = stack.allocU16(buffer_n);
		Uint16List buffer_a = stack.u16;
		final buffer_ma = buffer_a;
		final buffer_mo = buffer_o;
		try {
			int length = JsNumber.format(value, buffer_a, buffer_o, buffer_n);
			for (int i = 0; i < length; i++) {
				(this._text..writeCharCode(buffer_a[buffer_o + i]));
			}
		} finally {
			stack.freeU16(buffer_ma, buffer_mo);
		}
	}

	void command(int command, double x, double y) {
		(this._text..writeCharCode(command));
		this.number(x);
		(this._text..writeCharCode(44));
		this.number(y);
	}
}
