// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneLabelAnchoringAnchor {
	double midX = 0.0;
	double midY = 0.0;

	SwimlaneLabelAnchoringAnchor.ofDoubleDouble(double MidX, double MidY) {
		this.midX = MidX;
		this.midY = MidY;
	}

	SwimlaneLabelAnchoringAnchor();

	SwimlaneLabelAnchoringAnchor._copy(SwimlaneLabelAnchoringAnchor other) {
		this.midX = other.midX;
		this.midY = other.midY;
	}

	SwimlaneLabelAnchoringAnchor copy() {
		return SwimlaneLabelAnchoringAnchor._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneLabelAnchoringAnchor && (this.midX == other.midX || (this.midX.isNaN && other.midX.isNaN)) && (this.midY == other.midY || (this.midY.isNaN && other.midY.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.midX, this.midY);
}
