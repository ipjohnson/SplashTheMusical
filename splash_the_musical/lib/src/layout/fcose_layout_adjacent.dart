// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class FcoseLayoutAdjacent {
	late String id;
	double gap = 0.0;
	bool horizontal = false;

	FcoseLayoutAdjacent.ofStringDoubleBool(String Id, double Gap, bool Horizontal) {
		this.id = Id;
		this.gap = Gap;
		this.horizontal = Horizontal;
	}

	FcoseLayoutAdjacent();

	FcoseLayoutAdjacent._copy(FcoseLayoutAdjacent other) {
		this.id = other.id;
		this.gap = other.gap;
		this.horizontal = other.horizontal;
	}

	FcoseLayoutAdjacent copy() {
		return FcoseLayoutAdjacent._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FcoseLayoutAdjacent && this.id == other.id && (this.gap == other.gap || (this.gap.isNaN && other.gap.isNaN)) && this.horizontal == other.horizontal;
	}

	@override
	int get hashCode => Object.hash(this.id, this.gap, this.horizontal);
}
