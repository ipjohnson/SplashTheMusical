// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MarkerEndsBuilder {
	bool _started = false;
	double _startX = 0.0;
	double _startY = 0.0;
	double _startDx = 0.0;
	double _startDy = 0.0;
	double _endDx = 0.0;
	double _endDy = 0.0;
	bool _directed = false;
	double _subpathDx = 0.0;
	double _subpathDy = 0.0;
	bool _subpathDirected = false;

	MarkerEndsBuilder();

	MarkerEndsBuilder._copy(MarkerEndsBuilder other) {
		this._started = other._started;
		this._startX = other._startX;
		this._startY = other._startY;
		this._startDx = other._startDx;
		this._startDy = other._startDy;
		this._endDx = other._endDx;
		this._endDy = other._endDy;
		this._directed = other._directed;
		this._subpathDx = other._subpathDx;
		this._subpathDy = other._subpathDy;
		this._subpathDirected = other._subpathDirected;
	}

	MarkerEndsBuilder copy() {
		return MarkerEndsBuilder._copy(this);
	}

	void move(double x, double y) {
		if (!this._started) {
			double t21984_d = x;
			double t21985_d = y;
			this._started = true;
			this._startX = t21984_d;
			this._startY = t21985_d;
		}
		this._subpathDirected = false;
		this._subpathDx = 0.0;
		this._subpathDy = 0.0;
	}

	void segment(double sx, double sy, double ex, double ey) {
		if ((!this._started) || ((ex == 0.0) && (ey == 0.0))) {
			return;
		}
		if (!this._directed) {
			double t21986_d = sx;
			double t21987_d = sy;
			this._directed = true;
			this._startDx = t21986_d;
			this._startDy = t21987_d;
		}
		if (!this._subpathDirected) {
			double t21988_d = sx;
			double t21989_d = sy;
			this._subpathDirected = true;
			this._subpathDx = t21988_d;
			this._subpathDy = t21989_d;
		}
		double t21990_d = ex;
		double t21991_d = ey;
		this._endDx = t21990_d;
		this._endDy = t21991_d;
	}

	MarkerEnds? result(double x, double y, bool closed) {
		if (!this._started) {
			return null;
		}
		double end = MarkerEnds.degrees(this._endDx, this._endDy);
		if (closed && this._subpathDirected) {
			double first = MarkerEnds.degrees(this._subpathDx, this._subpathDy);
			if ((end - first).abs() > 180.0) {
				end += ((end < first) ? 360 : (-360)).toDouble();
			}
			end = (end + first) / 2.0;
		}
		return MarkerEnds.ofDoubleDoubleDoubleDoubleDoubleDouble(this._startX, this._startY, MarkerEnds.degrees(this._startDx, this._startDy), x, y, end);
	}
}
