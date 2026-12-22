// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CosePositionedNode {
	late String id;
	double x = 0.0;
	double y = 0.0;

	CosePositionedNode.ofStringDoubleDouble(String Id, double X, double Y) {
		this.id = Id;
		this.x = X;
		this.y = Y;
	}

	CosePositionedNode();

	CosePositionedNode._copy(CosePositionedNode other) {
		this.id = other.id;
		this.x = other.x;
		this.y = other.y;
	}

	CosePositionedNode copy() {
		return CosePositionedNode._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CosePositionedNode && this.id == other.id && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.id, this.x, this.y);
}
