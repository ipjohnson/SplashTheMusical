// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlRendererMessageEnds {
	double x1 = 0.0;
	double x2 = 0.0;
	double lineY = 0.0;
	double labelX = 0.0;
	double labelY = 0.0;

	ZenUmlRendererMessageEnds.ofDoubleDoubleDoubleDoubleDouble(double X1, double X2, double LineY, double LabelX, double LabelY) {
		this.x1 = X1;
		this.x2 = X2;
		this.lineY = LineY;
		this.labelX = LabelX;
		this.labelY = LabelY;
	}

	ZenUmlRendererMessageEnds();

	ZenUmlRendererMessageEnds._copy(ZenUmlRendererMessageEnds other) {
		this.x1 = other.x1;
		this.x2 = other.x2;
		this.lineY = other.lineY;
		this.labelX = other.labelX;
		this.labelY = other.labelY;
	}

	ZenUmlRendererMessageEnds copy() {
		return ZenUmlRendererMessageEnds._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlRendererMessageEnds && (this.x1 == other.x1 || (this.x1.isNaN && other.x1.isNaN)) && (this.x2 == other.x2 || (this.x2.isNaN && other.x2.isNaN)) && (this.lineY == other.lineY || (this.lineY.isNaN && other.lineY.isNaN)) && (this.labelX == other.labelX || (this.labelX.isNaN && other.labelX.isNaN)) && (this.labelY == other.labelY || (this.labelY.isNaN && other.labelY.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x1, this.x2, this.lineY, this.labelX, this.labelY);
}
