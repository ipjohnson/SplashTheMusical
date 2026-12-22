// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartBounds {
	double X = 0.0;
	double Y = 0.0;
	double Width = 0.0;
	double Height = 0.0;

	XyChartBounds();

	XyChartBounds._copy(XyChartBounds other) {
		this.X = other.X;
		this.Y = other.Y;
		this.Width = other.Width;
		this.Height = other.Height;
	}

	XyChartBounds copy() {
		return XyChartBounds._copy(this);
	}
}
