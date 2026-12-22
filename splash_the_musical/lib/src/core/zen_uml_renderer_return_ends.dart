// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlRendererReturnEnds {
	double lineY = 0.0;
	double labelX = 0.0;
	double labelY = 0.0;
	double arrowX = 0.0;

	ZenUmlRendererReturnEnds.ofDoubleDoubleDoubleDouble(double LineY, double LabelX, double LabelY, double ArrowX) {
		this.lineY = LineY;
		this.labelX = LabelX;
		this.labelY = LabelY;
		this.arrowX = ArrowX;
	}

	ZenUmlRendererReturnEnds();

	ZenUmlRendererReturnEnds._copy(ZenUmlRendererReturnEnds other) {
		this.lineY = other.lineY;
		this.labelX = other.labelX;
		this.labelY = other.labelY;
		this.arrowX = other.arrowX;
	}

	ZenUmlRendererReturnEnds copy() {
		return ZenUmlRendererReturnEnds._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlRendererReturnEnds && (this.lineY == other.lineY || (this.lineY.isNaN && other.lineY.isNaN)) && (this.labelX == other.labelX || (this.labelX.isNaN && other.labelX.isNaN)) && (this.labelY == other.labelY || (this.labelY.isNaN && other.labelY.isNaN)) && (this.arrowX == other.arrowX || (this.arrowX.isNaN && other.arrowX.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.lineY, this.labelX, this.labelY, this.arrowX);
}
