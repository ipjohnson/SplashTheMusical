// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlRect {
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;

	ZenUmlRect.ofDoubleDoubleDoubleDouble(double X, double Y, double Width, double Height) {
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
	}

	ZenUmlRect();

	ZenUmlRect._copy(ZenUmlRect other) {
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
	}

	ZenUmlRect copy() {
		return ZenUmlRect._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlRect && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.width, this.height);

	double get right {
		return this.x + this.width;
	}

	double get bottom {
		return this.y + this.height;
	}

	static ZenUmlRect fromEdges(double left, double top, double right, double bottom) {
		return ZenUmlRect.ofDoubleDoubleDoubleDouble(left, top, right - left, bottom - top);
	}

	ZenUmlRect union(ZenUmlRect other) {
		return ZenUmlRect.fromEdges(math.min(this.x, other.x), math.min(this.y, other.y), math.max(this.right, other.right), math.max(this.bottom, other.bottom));
	}

	ZenUmlRect offset(double dx, double dy) {
		ZenUmlRect t18225_new = this.copy();
		t18225_new.x = this.x + dx;
		t18225_new.y = this.y + dy;
		return t18225_new;
	}
}
