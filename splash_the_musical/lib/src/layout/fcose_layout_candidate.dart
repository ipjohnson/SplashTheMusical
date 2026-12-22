// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class FcoseLayoutCandidate {
	double column = 0.0;
	double row = 0.0;
	int order = 0;
	late CoseNode node;

	FcoseLayoutCandidate.ofDoubleDoubleIntCoseNode(double Column, double Row, int Order, CoseNode Node) {
		this.column = Column;
		this.row = Row;
		this.order = Order;
		this.node = Node;
	}

	FcoseLayoutCandidate();

	FcoseLayoutCandidate._copy(FcoseLayoutCandidate other) {
		this.column = other.column;
		this.row = other.row;
		this.order = other.order;
		this.node = other.node;
	}

	FcoseLayoutCandidate copy() {
		return FcoseLayoutCandidate._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FcoseLayoutCandidate && (this.column == other.column || (this.column.isNaN && other.column.isNaN)) && (this.row == other.row || (this.row.isNaN && other.row.isNaN)) && this.order == other.order && this.node == other.node;
	}

	@override
	int get hashCode => Object.hash(this.column, this.row, this.order, this.node);
}
