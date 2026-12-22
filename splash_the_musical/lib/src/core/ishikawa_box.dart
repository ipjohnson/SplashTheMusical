// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaBox {
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;

	IshikawaBox.ofDoubleDoubleDoubleDouble(double X, double Y, double Width, double Height) {
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
	}

	IshikawaBox();

	IshikawaBox._copy(IshikawaBox other) {
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
	}

	IshikawaBox copy() {
		return IshikawaBox._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is IshikawaBox && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.width, this.height);

	double get right {
		return this.x + this.width;
	}

	double get bottom {
		return this.y + this.height;
	}

	IshikawaBox union(IshikawaBox other) {
		double x = math.min(this.x, other.x);
		double y = math.min(this.y, other.y);
		return IshikawaBox.ofDoubleDoubleDoubleDouble(x, y, math.max(this.right, other.right) - x, math.max(this.bottom, other.bottom) - y);
	}

	static IshikawaBox of(IshikawaLine line) {
		double x = math.min(line.x1, line.x2);
		double y = math.min(line.y1, line.y2);
		return IshikawaBox.ofDoubleDoubleDoubleDouble(x, y, (line.x2 - line.x1).abs(), (line.y2 - line.y1).abs());
	}
}
