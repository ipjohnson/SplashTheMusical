// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class EventModelingLayoutStepBounds {
	double _minX = double.infinity;
	double _minY = double.infinity;
	double _maxX = double.negativeInfinity;
	double _maxY = double.negativeInfinity;

	void add(double x, double y, double width, double height) {
		this._minX = math.min(this._minX, x);
		this._minY = math.min(this._minY, y);
		this._maxX = math.max(this._maxX, x + width);
		this._maxY = math.max(this._maxY, y + height);
	}

	(double, double, double, double) box() {
		return this._minX.isInfinite ? (0.0, 0.0, 0.0, 0.0) : (this._minX, this._minY, this._maxX - this._minX, this._maxY - this._minY);
	}
}
