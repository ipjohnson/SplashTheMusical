// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupCorners {
	double topLeftX = 0.0;
	double topLeftY = 0.0;
	double topRightX = 0.0;
	double topRightY = 0.0;
	double bottomRightX = 0.0;
	double bottomRightY = 0.0;
	double bottomLeftX = 0.0;
	double bottomLeftY = 0.0;

	MockupCorners.ofDoubleDoubleDoubleDoubleDoubleDoubleDoubleDouble(double TopLeftX, double TopLeftY, double TopRightX, double TopRightY, double BottomRightX, double BottomRightY, double BottomLeftX, double BottomLeftY) {
		this.topLeftX = TopLeftX;
		this.topLeftY = TopLeftY;
		this.topRightX = TopRightX;
		this.topRightY = TopRightY;
		this.bottomRightX = BottomRightX;
		this.bottomRightY = BottomRightY;
		this.bottomLeftX = BottomLeftX;
		this.bottomLeftY = BottomLeftY;
	}

	MockupCorners();

	MockupCorners._copy(MockupCorners other) {
		this.topLeftX = other.topLeftX;
		this.topLeftY = other.topLeftY;
		this.topRightX = other.topRightX;
		this.topRightY = other.topRightY;
		this.bottomRightX = other.bottomRightX;
		this.bottomRightY = other.bottomRightY;
		this.bottomLeftX = other.bottomLeftX;
		this.bottomLeftY = other.bottomLeftY;
	}

	MockupCorners copy() {
		return MockupCorners._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupCorners && (this.topLeftX == other.topLeftX || (this.topLeftX.isNaN && other.topLeftX.isNaN)) && (this.topLeftY == other.topLeftY || (this.topLeftY.isNaN && other.topLeftY.isNaN)) && (this.topRightX == other.topRightX || (this.topRightX.isNaN && other.topRightX.isNaN)) && (this.topRightY == other.topRightY || (this.topRightY.isNaN && other.topRightY.isNaN)) && (this.bottomRightX == other.bottomRightX || (this.bottomRightX.isNaN && other.bottomRightX.isNaN)) && (this.bottomRightY == other.bottomRightY || (this.bottomRightY.isNaN && other.bottomRightY.isNaN)) && (this.bottomLeftX == other.bottomLeftX || (this.bottomLeftX.isNaN && other.bottomLeftX.isNaN)) && (this.bottomLeftY == other.bottomLeftY || (this.bottomLeftY.isNaN && other.bottomLeftY.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.topLeftX, this.topLeftY, this.topRightX, this.topRightY, this.bottomRightX, this.bottomRightY, this.bottomLeftX, this.bottomLeftY);

	bool get square {
		return (((this.radius(0).$1 == 0.0) && (this.radius(1).$1 == 0.0)) && (this.radius(2).$1 == 0.0)) && (this.radius(3).$1 == 0.0);
	}

	bool get uniform {
		return (((((this.topRightX == this.topLeftX) && (this.bottomRightX == this.topLeftX)) && (this.bottomLeftX == this.topLeftX)) && (this.topRightY == this.topLeftY)) && (this.bottomRightY == this.topLeftY)) && (this.bottomLeftY == this.topLeftY);
	}

	static MockupCorners of(MockupStyle style, double width, double height) {
		int radii_n = 8;
		int radii_o = stack.allocF64(radii_n);
		Float64List radii_a = stack.f64;
		final radii_ma = radii_a;
		final radii_mo = radii_o;
		try {
			for (int corner = 0; corner < 4; corner++) {
				MockupLength length = style.radii[corner]!;
				double x = (length.unit == 2) ? ((length.value * width) / 100.0) : length.value;
				double y = (length.unit == 2) ? ((length.value * height) / 100.0) : length.value;
				(double, double) t20040_t = ((x > 0.0) && (y > 0.0)) ? (x, y) : (0.0, 0.0);
				radii_a[radii_o + (2 * corner)] = t20040_t.$1;
				radii_a[radii_o + ((2 * corner) + 1)] = t20040_t.$2;
			}
			double scale = 1.0;
			scale = MockupCorners.fit(scale, width, radii_a[radii_o] + radii_a[radii_o + 2]);
			scale = MockupCorners.fit(scale, height, radii_a[radii_o + 3] + radii_a[radii_o + 5]);
			scale = MockupCorners.fit(scale, width, radii_a[radii_o + 4] + radii_a[radii_o + 6]);
			scale = MockupCorners.fit(scale, height, radii_a[radii_o + 7] + radii_a[radii_o + 1]);
			return MockupCorners.ofDoubleDoubleDoubleDoubleDoubleDoubleDoubleDouble(radii_a[radii_o] * scale, radii_a[radii_o + 1] * scale, radii_a[radii_o + 2] * scale, radii_a[radii_o + 3] * scale, radii_a[radii_o + 4] * scale, radii_a[radii_o + 5] * scale, radii_a[radii_o + 6] * scale, radii_a[radii_o + 7] * scale);
		} finally {
			stack.freeF64(radii_ma, radii_mo);
		}
	}

	MockupCorners inset(double top, double right, double bottom, double left) {
		return MockupCorners.ofDoubleDoubleDoubleDoubleDoubleDoubleDoubleDouble(math.max(0.0, this.topLeftX - left), math.max(0.0, this.topLeftY - top), math.max(0.0, this.topRightX - right), math.max(0.0, this.topRightY - top), math.max(0.0, this.bottomRightX - right), math.max(0.0, this.bottomRightY - bottom), math.max(0.0, this.bottomLeftX - left), math.max(0.0, this.bottomLeftY - bottom));
	}

	MockupCorners spread(double spread) {
		return MockupCorners.ofDoubleDoubleDoubleDoubleDoubleDoubleDoubleDouble(MockupCorners.grow(this.topLeftX, this.topLeftY, spread), MockupCorners.grow(this.topLeftY, this.topLeftX, spread), MockupCorners.grow(this.topRightX, this.topRightY, spread), MockupCorners.grow(this.topRightY, this.topRightX, spread), MockupCorners.grow(this.bottomRightX, this.bottomRightY, spread), MockupCorners.grow(this.bottomRightY, this.bottomRightX, spread), MockupCorners.grow(this.bottomLeftX, this.bottomLeftY, spread), MockupCorners.grow(this.bottomLeftY, this.bottomLeftX, spread));
	}

	static double grow(double radius, double other, double spread) {
		return ((radius > 0.0) && (other > 0.0)) ? math.max(0.0, radius + spread) : 0.0;
	}

	(double, double) radius(int corner) {
		(double, double) t20041_t = (corner == 0) ? (this.topLeftX, this.topLeftY) : ((corner == 1) ? (this.topRightX, this.topRightY) : ((corner == 2) ? (this.bottomRightX, this.bottomRightY) : (this.bottomLeftX, this.bottomLeftY)));
		double x = t20041_t.$1;
		double y = t20041_t.$2;
		return ((x > 0.0) && (y > 0.0)) ? (x, y) : (0.0, 0.0);
	}

	static double fit(double scale, double side, double sum) {
		return (sum > side) ? math.min(scale, side / sum) : scale;
	}
}
