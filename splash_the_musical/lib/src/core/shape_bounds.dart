// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ShapeBounds {
	double minX = 0.0;
	double minY = 0.0;
	double maxX = 0.0;
	double maxY = 0.0;

	ShapeBounds.ofDoubleDoubleDoubleDouble(double MinX, double MinY, double MaxX, double MaxY) {
		this.minX = MinX;
		this.minY = MinY;
		this.maxX = MaxX;
		this.maxY = MaxY;
	}

	ShapeBounds();

	ShapeBounds._copy(ShapeBounds other) {
		this.minX = other.minX;
		this.minY = other.minY;
		this.maxX = other.maxX;
		this.maxY = other.maxY;
	}

	ShapeBounds copy() {
		return ShapeBounds._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ShapeBounds && (this.minX == other.minX || (this.minX.isNaN && other.minX.isNaN)) && (this.minY == other.minY || (this.minY.isNaN && other.minY.isNaN)) && (this.maxX == other.maxX || (this.maxX.isNaN && other.maxX.isNaN)) && (this.maxY == other.maxY || (this.maxY.isNaN && other.maxY.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.minX, this.minY, this.maxX, this.maxY);

	static ShapeBounds get none {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(double.infinity, double.infinity, double.negativeInfinity, double.negativeInfinity);
	}

	double get width {
		return this.maxX - this.minX;
	}

	double get height {
		return this.maxY - this.minY;
	}

	bool get isEmpty {
		return this.minX > this.maxX;
	}

	static ShapeBounds of(List<ShapePoint> points) {
		ShapeBounds bounds = ShapeBounds.none;
		List<ShapePoint> t21258_l = points;
		int t21259_n = t21258_l.length;
		for (int t21260_i = 0; t21260_i < t21259_n; t21260_i++) {
			ShapePoint point = t21258_l[t21260_i];
			{
				bounds = bounds.add(point.x, point.y);
			}
		}
		return bounds;
	}

	ShapeBounds add(double x, double y) {
		return ShapeBounds.ofDoubleDoubleDoubleDouble(math.min(this.minX, x), math.min(this.minY, y), math.max(this.maxX, x), math.max(this.maxY, y));
	}

	ShapeBounds union(ShapeBounds other) {
		return other.isEmpty ? this : (this.isEmpty ? other : (ShapeBounds.ofDoubleDoubleDoubleDouble(math.min(this.minX, other.minX), math.min(this.minY, other.minY), math.max(this.maxX, other.maxX), math.max(this.maxY, other.maxY))));
	}

	ShapeBounds offset(ShapePoint? translate) {
		return ((translate != null) && (!this.isEmpty)) ? (ShapeBounds.ofDoubleDoubleDoubleDouble(this.minX + translate!.x, this.minY + translate!.y, this.maxX + translate!.x, this.maxY + translate!.y)) : this;
	}
}
