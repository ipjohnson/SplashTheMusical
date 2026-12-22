// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SweepBar {
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	double start = 0.0;
	double end = 0.0;
	bool grows = false;
	String? fill = null;

	SweepBar(double X, double Y, double Width, double Height, double Start, double End, bool Grows, String? Fill) {
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.start = Start;
		this.end = End;
		this.grows = Grows;
		this.fill = Fill;
	}

	SweepBar._copy(SweepBar other) {
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.start = other.start;
		this.end = other.end;
		this.grows = other.grows;
		this.fill = other.fill;
	}

	SweepBar copy() {
		return SweepBar._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SweepBar && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && (this.start == other.start || (this.start.isNaN && other.start.isNaN)) && (this.end == other.end || (this.end.isNaN && other.end.isNaN)) && this.grows == other.grows && this.fill == other.fill;
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.width, this.height, this.start, this.end, this.grows, this.fill);
}
