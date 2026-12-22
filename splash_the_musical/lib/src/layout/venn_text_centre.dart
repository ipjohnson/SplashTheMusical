// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class VennTextCentre {
	double x = 0.0;
	double y = 0.0;
	bool disjoint = false;

	VennTextCentre.ofDoubleDoubleBool(double X, double Y, bool Disjoint) {
		this.x = X;
		this.y = Y;
		this.disjoint = Disjoint;
	}

	VennTextCentre();

	VennTextCentre._copy(VennTextCentre other) {
		this.x = other.x;
		this.y = other.y;
		this.disjoint = other.disjoint;
	}

	VennTextCentre copy() {
		return VennTextCentre._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is VennTextCentre && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && this.disjoint == other.disjoint;
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.disjoint);
}
