// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneDirectionsBounds {
	double minX = 0.0;
	double maxX = 0.0;
	double minY = 0.0;
	double maxY = 0.0;

	SwimlaneDirectionsBounds.ofDoubleDoubleDoubleDouble(double MinX, double MaxX, double MinY, double MaxY) {
		this.minX = MinX;
		this.maxX = MaxX;
		this.minY = MinY;
		this.maxY = MaxY;
	}

	SwimlaneDirectionsBounds();

	SwimlaneDirectionsBounds._copy(SwimlaneDirectionsBounds other) {
		this.minX = other.minX;
		this.maxX = other.maxX;
		this.minY = other.minY;
		this.maxY = other.maxY;
	}

	SwimlaneDirectionsBounds copy() {
		return SwimlaneDirectionsBounds._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneDirectionsBounds && (this.minX == other.minX || (this.minX.isNaN && other.minX.isNaN)) && (this.maxX == other.maxX || (this.maxX.isNaN && other.maxX.isNaN)) && (this.minY == other.minY || (this.minY.isNaN && other.minY.isNaN)) && (this.maxY == other.maxY || (this.maxY.isNaN && other.maxY.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.minX, this.maxX, this.minY, this.maxY);
}
