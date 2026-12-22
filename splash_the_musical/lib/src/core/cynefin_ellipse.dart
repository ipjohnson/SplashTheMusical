// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CynefinEllipse {
	double x = 0.0;
	double y = 0.0;
	double radiusX = 0.0;
	double radiusY = 0.0;
	String? fill = null;

	CynefinEllipse.ofDoubleDoubleDoubleDoubleString(double X, double Y, double RadiusX, double RadiusY, String? Fill) {
		this.x = X;
		this.y = Y;
		this.radiusX = RadiusX;
		this.radiusY = RadiusY;
		this.fill = Fill;
	}

	CynefinEllipse();

	CynefinEllipse._copy(CynefinEllipse other) {
		this.x = other.x;
		this.y = other.y;
		this.radiusX = other.radiusX;
		this.radiusY = other.radiusY;
		this.fill = other.fill;
	}

	CynefinEllipse copy() {
		return CynefinEllipse._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CynefinEllipse && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.radiusX == other.radiusX || (this.radiusX.isNaN && other.radiusX.isNaN)) && (this.radiusY == other.radiusY || (this.radiusY.isNaN && other.radiusY.isNaN)) && this.fill == other.fill;
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.radiusX, this.radiusY, this.fill);
}
