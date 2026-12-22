// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DreadRefinementRun {
	int edge = 0;
	double rank = 0.0;
	double low = 0.0;
	double high = 0.0;

	DreadRefinementRun.ofIntDoubleDoubleDouble(int Edge, double Rank, double Low, double High) {
		this.edge = Edge;
		this.rank = Rank;
		this.low = Low;
		this.high = High;
	}

	DreadRefinementRun();

	DreadRefinementRun._copy(DreadRefinementRun other) {
		this.edge = other.edge;
		this.rank = other.rank;
		this.low = other.low;
		this.high = other.high;
	}

	DreadRefinementRun copy() {
		return DreadRefinementRun._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DreadRefinementRun && this.edge == other.edge && (this.rank == other.rank || (this.rank.isNaN && other.rank.isNaN)) && (this.low == other.low || (this.low.isNaN && other.low.isNaN)) && (this.high == other.high || (this.high.isNaN && other.high.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.edge, this.rank, this.low, this.high);
}
