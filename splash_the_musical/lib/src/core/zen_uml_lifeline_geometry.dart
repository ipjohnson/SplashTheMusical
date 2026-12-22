// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlLifelineGeometry {
	late String participant;
	double x = 0.0;
	double topY = 0.0;
	double bottomY = 0.0;

	ZenUmlLifelineGeometry(String Participant, double X, double TopY, double BottomY) {
		this.participant = Participant;
		this.x = X;
		this.topY = TopY;
		this.bottomY = BottomY;
	}

	ZenUmlLifelineGeometry._copy(ZenUmlLifelineGeometry other) {
		this.participant = other.participant;
		this.x = other.x;
		this.topY = other.topY;
		this.bottomY = other.bottomY;
	}

	ZenUmlLifelineGeometry copy() {
		return ZenUmlLifelineGeometry._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ZenUmlLifelineGeometry && this.participant == other.participant && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.topY == other.topY || (this.topY.isNaN && other.topY.isNaN)) && (this.bottomY == other.bottomY || (this.bottomY.isNaN && other.bottomY.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.participant, this.x, this.topY, this.bottomY);
}
