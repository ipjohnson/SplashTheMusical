// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class CameraLimits {
	double minScale = 0.0;
	double maxScale = 0.0;
	double margin = 0.0;

	CameraLimits(double MinScale, double MaxScale, double Margin) {
		this.minScale = MinScale;
		this.maxScale = MaxScale;
		this.margin = Margin;
	}

	CameraLimits._copy(CameraLimits other) {
		this.minScale = other.minScale;
		this.maxScale = other.maxScale;
		this.margin = other.margin;
	}

	CameraLimits copy() {
		return CameraLimits._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CameraLimits && (this.minScale == other.minScale || (this.minScale.isNaN && other.minScale.isNaN)) && (this.maxScale == other.maxScale || (this.maxScale.isNaN && other.maxScale.isNaN)) && (this.margin == other.margin || (this.margin.isNaN && other.margin.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.minScale, this.maxScale, this.margin);

	static CameraLimits get default_ {
		return CameraLimits(0.1, 8.0, 40.0);
	}
}
