// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneDetourSimplificationFaceClaim {
	int side = 0;
	late String edgeId;

	SwimlaneDetourSimplificationFaceClaim.ofSwimlaneSideString(int Side, String EdgeId) {
		this.side = Side;
		this.edgeId = EdgeId;
	}

	SwimlaneDetourSimplificationFaceClaim();

	SwimlaneDetourSimplificationFaceClaim._copy(SwimlaneDetourSimplificationFaceClaim other) {
		this.side = other.side;
		this.edgeId = other.edgeId;
	}

	SwimlaneDetourSimplificationFaceClaim copy() {
		return SwimlaneDetourSimplificationFaceClaim._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneDetourSimplificationFaceClaim && this.side == other.side && this.edgeId == other.edgeId;
	}

	@override
	int get hashCode => Object.hash(this.side, this.edgeId);
}
