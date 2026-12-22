// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlRendererLabelPlace {
	double x = 0.0;
	double y = 0.0;
	double anchor = 0.0;
	double stereotypeX = 0.0;
	double stereotypeY = 0.0;

	ZenUmlRendererLabelPlace.ofDoubleDoubleDoubleDoubleDouble(double X, double Y, double Anchor, double StereotypeX, double StereotypeY) {
		this.x = X;
		this.y = Y;
		this.anchor = Anchor;
		this.stereotypeX = StereotypeX;
		this.stereotypeY = StereotypeY;
	}

	ZenUmlRendererLabelPlace();

	ZenUmlRendererLabelPlace._copy(ZenUmlRendererLabelPlace other) {
		this.x = other.x;
		this.y = other.y;
		this.anchor = other.anchor;
		this.stereotypeX = other.stereotypeX;
		this.stereotypeY = other.stereotypeY;
	}

	ZenUmlRendererLabelPlace copy() {
		return ZenUmlRendererLabelPlace._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlRendererLabelPlace && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.anchor == other.anchor || (this.anchor.isNaN && other.anchor.isNaN)) && (this.stereotypeX == other.stereotypeX || (this.stereotypeX.isNaN && other.stereotypeX.isNaN)) && (this.stereotypeY == other.stereotypeY || (this.stereotypeY.isNaN && other.stereotypeY.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.anchor, this.stereotypeX, this.stereotypeY);
}
