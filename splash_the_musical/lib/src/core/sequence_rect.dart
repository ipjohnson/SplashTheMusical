// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceRect {
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;

	SequenceRect.ofDoubleDoubleDoubleDouble(double X, double Y, double Width, double Height) {
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
	}

	SequenceRect();

	SequenceRect._copy(SequenceRect other) {
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
	}

	SequenceRect copy() {
		return SequenceRect._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SequenceRect && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.width, this.height);

	double get right {
		return this.x + this.width;
	}

	double get bottom {
		return this.y + this.height;
	}

	static SequenceRect fromEdges(double left, double top, double right, double bottom) {
		return SequenceRect.ofDoubleDoubleDoubleDouble(left, top, right - left, bottom - top);
	}

	SequenceRect union(SequenceRect other) {
		return SequenceRect.fromEdges(math.min(this.x, other.x), math.min(this.y, other.y), math.max(this.right, other.right), math.max(this.bottom, other.bottom));
	}
}
