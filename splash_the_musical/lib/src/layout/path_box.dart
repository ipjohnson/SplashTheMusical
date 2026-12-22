// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PathBox {
	double minX = 0.0;
	double minY = 0.0;
	double maxX = 0.0;
	double maxY = 0.0;

	PathBox.ofDoubleDoubleDoubleDouble(double MinX, double MinY, double MaxX, double MaxY) {
		this.minX = MinX;
		this.minY = MinY;
		this.maxX = MaxX;
		this.maxY = MaxY;
	}

	PathBox();

	PathBox._copy(PathBox other) {
		this.minX = other.minX;
		this.minY = other.minY;
		this.maxX = other.maxX;
		this.maxY = other.maxY;
	}

	PathBox copy() {
		return PathBox._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is PathBox && (this.minX == other.minX || (this.minX.isNaN && other.minX.isNaN)) && (this.minY == other.minY || (this.minY.isNaN && other.minY.isNaN)) && (this.maxX == other.maxX || (this.maxX.isNaN && other.maxX.isNaN)) && (this.maxY == other.maxY || (this.maxY.isNaN && other.maxY.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.minX, this.minY, this.maxX, this.maxY);
}
