// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CurveWriterLinear implements CurveWriterICurve, StructValue {
	int _point = 0;

	CurveWriterLinear();

	CurveWriterLinear._copy(CurveWriterLinear other) {
		this._point = other._point;
	}

	CurveWriterLinear copy() {
		return CurveWriterLinear._copy(this);
	}

	void lineStart() {
		this._point = 0;
	}

	void point(PathWriter path, double x, double y) {
		if (this._point == 0) {
			this._point = 1;
			path.moveTo(x, y);
		} else {
			this._point = 2;
			path.lineTo(x, y);
		}
	}

	void lineEnd(PathWriter path) {
		if (this._point == 1) {
			path.closePath();
		}
	}
}
