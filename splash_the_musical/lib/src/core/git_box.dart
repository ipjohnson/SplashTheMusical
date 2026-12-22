// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitBox {
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;

	GitBox.ofDoubleDoubleDoubleDouble(double X, double Y, double Width, double Height) {
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
	}

	GitBox();

	GitBox._copy(GitBox other) {
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
	}

	GitBox copy() {
		return GitBox._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GitBox && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.width, this.height);

	double get right {
		return this.x + this.width;
	}

	double get bottom {
		return this.y + this.height;
	}

	GitBox offset(double dx, double dy) {
		GitBox t12181_new = this.copy();
		t12181_new.x = this.x + dx;
		t12181_new.y = this.y + dy;
		return t12181_new;
	}

	GitBox rotated(double degrees, double cx, double cy, double tx, double ty) {
		double radians = (degrees * 3.141592653589793) / 180.0;
		double sin = JsMath.sin(radians);
		double cos = JsMath.cos(radians);
		double left = double.infinity;
		double top = double.infinity;
		double right = double.negativeInfinity;
		double bottom = double.negativeInfinity;
		List<(double, double)?> t12182_l = <(double, double)?>[(this.x, this.y), (this.right, this.y), (this.x, this.bottom), (this.right, this.bottom)];
		int t12183_n = t12182_l.length;
		for (int t12184_i = 0; t12184_i < t12183_n; t12184_i++) {
			(double, double) t12185_e = t12182_l[t12184_i]!;
			double px = t12185_e.$1;
			double py = t12185_e.$2;
			{
				double dx = px - cx;
				double dy = py - cy;
				double x = ((cx + (dx * cos)) - (dy * sin)) + tx;
				double y = ((cy + (dx * sin)) + (dy * cos)) + ty;
				left = math.min(left, x);
				top = math.min(top, y);
				right = math.max(right, x);
				bottom = math.max(bottom, y);
			}
		}
		return GitBox.ofDoubleDoubleDoubleDouble(left, top, right - left, bottom - top);
	}
}
