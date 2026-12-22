// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class ViewerRect {
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;

	ViewerRect(double X, double Y, double Width, double Height) {
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
	}

	ViewerRect._copy(ViewerRect other) {
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
	}

	ViewerRect copy() {
		return ViewerRect._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ViewerRect && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.width, this.height);

	double get right {
		return this.x + math.max(this.width, 0.0);
	}

	double get bottom {
		return this.y + math.max(this.height, 0.0);
	}

	bool contains(double x, double y) {
		return (((x >= this.x) && (x <= this.right)) && (y >= this.y)) && (y <= this.bottom);
	}

	bool intersects(ViewerRect other) {
		return (((other.x <= this.right) && (other.right >= this.x)) && (other.y <= this.bottom)) && (other.bottom >= this.y);
	}

	ViewerRect union(ViewerRect other) {
		double left = math.min(this.x, other.x);
		double top = math.min(this.y, other.y);
		return ViewerRect(left, top, math.max(this.right, other.right) - left, math.max(this.bottom, other.bottom) - top);
	}
}
