// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneCoordinatesRowLabel {
	late String labelId;
	int rank = 0;
	String? lane = null;
	bool before = false;

	SwimlaneCoordinatesRowLabel(String LabelId, int Rank, String? Lane, bool Before) {
		this.labelId = LabelId;
		this.rank = Rank;
		this.lane = Lane;
		this.before = Before;
	}

	SwimlaneCoordinatesRowLabel._copy(SwimlaneCoordinatesRowLabel other) {
		this.labelId = other.labelId;
		this.rank = other.rank;
		this.lane = other.lane;
		this.before = other.before;
	}

	SwimlaneCoordinatesRowLabel copy() {
		return SwimlaneCoordinatesRowLabel._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneCoordinatesRowLabel && this.labelId == other.labelId && this.rank == other.rank && this.lane == other.lane && this.before == other.before;
	}

	@override
	int get hashCode => Object.hash(this.labelId, this.rank, this.lane, this.before);
}
