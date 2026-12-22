// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupRoundedBox {
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	late MockupCorners corners;

	MockupRoundedBox.ofDoubleDoubleDoubleDoubleMockupCorners(double X, double Y, double Width, double Height, MockupCorners Corners) {
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.corners = Corners;
	}

	MockupRoundedBox();

	MockupRoundedBox._copy(MockupRoundedBox other) {
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.corners = other.corners;
	}

	MockupRoundedBox copy() {
		return MockupRoundedBox._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupRoundedBox && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.corners == other.corners;
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.width, this.height, this.corners);

	bool get isEmpty {
		return (this.width <= 0.0) || (this.height <= 0.0);
	}

	MockupRoundedBox inset(double top, double right, double bottom, double left) {
		return MockupRoundedBox.ofDoubleDoubleDoubleDoubleMockupCorners(this.x + left, this.y + top, (this.width - left) - right, (this.height - top) - bottom, this.corners.inset(top, right, bottom, left));
	}
}
