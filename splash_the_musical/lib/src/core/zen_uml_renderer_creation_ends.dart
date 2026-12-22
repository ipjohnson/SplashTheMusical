// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlRendererCreationEnds {
	double fromX = 0.0;
	double toX = 0.0;
	bool isRtl = false;
	double labelX = 0.0;
	double labelY = 0.0;

	ZenUmlRendererCreationEnds.ofDoubleDoubleBoolDoubleDouble(double FromX, double ToX, bool IsRtl, double LabelX, double LabelY) {
		this.fromX = FromX;
		this.toX = ToX;
		this.isRtl = IsRtl;
		this.labelX = LabelX;
		this.labelY = LabelY;
	}

	ZenUmlRendererCreationEnds();

	ZenUmlRendererCreationEnds._copy(ZenUmlRendererCreationEnds other) {
		this.fromX = other.fromX;
		this.toX = other.toX;
		this.isRtl = other.isRtl;
		this.labelX = other.labelX;
		this.labelY = other.labelY;
	}

	ZenUmlRendererCreationEnds copy() {
		return ZenUmlRendererCreationEnds._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlRendererCreationEnds && (this.fromX == other.fromX || (this.fromX.isNaN && other.fromX.isNaN)) && (this.toX == other.toX || (this.toX.isNaN && other.toX.isNaN)) && this.isRtl == other.isRtl && (this.labelX == other.labelX || (this.labelX.isNaN && other.labelX.isNaN)) && (this.labelY == other.labelY || (this.labelY.isNaN && other.labelY.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.fromX, this.toX, this.isRtl, this.labelX, this.labelY);
}
