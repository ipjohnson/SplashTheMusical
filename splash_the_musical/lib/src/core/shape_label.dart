// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ShapeLabel {
	double width = 0.0;
	double height = 0.0;
	bool html = false;
	double x = 0.0;
	double y = 0.0;

	ShapeLabel.ofDoubleDoubleBoolDoubleDouble(double Width, double Height, bool Html, double X, double Y) {
		this.width = Width;
		this.height = Height;
		this.html = Html;
		this.x = X;
		this.y = Y;
	}

	ShapeLabel();

	ShapeLabel._copy(ShapeLabel other) {
		this.width = other.width;
		this.height = other.height;
		this.html = other.html;
		this.x = other.x;
		this.y = other.y;
	}

	ShapeLabel copy() {
		return ShapeLabel._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ShapeLabel && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.html == other.html && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.width, this.height, this.html, this.x, this.y);

	static ShapeLabel empty(bool html) {
		return ShapeLabel.ofDoubleDoubleBoolDoubleDouble(0.0, 0.0, html, 0.0, 0.0);
	}

	double get offsetX {
		return this.html ? 0.0 : this.x;
	}

	double get offsetY {
		return this.html ? 0.0 : this.y;
	}
}
