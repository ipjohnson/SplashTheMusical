// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SankeyLayoutStepBounds {
	double MinX = 0.0;
	double MinY = 0.0;
	double MaxX = 0.0;
	double MaxY = 0.0;

	SankeyLayoutStepBounds() {
		this.MinX = double.infinity;
		this.MinY = double.infinity;
		this.MaxX = double.negativeInfinity;
		this.MaxY = double.negativeInfinity;
	}

	SankeyLayoutStepBounds._copy(SankeyLayoutStepBounds other) {
		this.MinX = other.MinX;
		this.MinY = other.MinY;
		this.MaxX = other.MaxX;
		this.MaxY = other.MaxY;
	}

	SankeyLayoutStepBounds copy() {
		return SankeyLayoutStepBounds._copy(this);
	}

	bool get empty {
		return this.MinX.isInfinite;
	}

	void add(double x0, double y0, double x1, double y1) {
		if (((x0.isNaN || y0.isNaN) || x1.isNaN) || y1.isNaN) {
			return;
		}
		this.MinX = math.min(this.MinX, x0);
		this.MinY = math.min(this.MinY, y0);
		this.MaxX = math.max(this.MaxX, x1);
		this.MaxY = math.max(this.MaxY, y1);
	}
}
