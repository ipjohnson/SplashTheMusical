// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DreadLayoutEngineSideEnd {
	int edge = 0;
	bool atSource = false;
	int node = 0;
	int side = 0;
	int face = 0;
	double over = 0.0;

	DreadLayoutEngineSideEnd.ofIntBoolIntIntIntDouble(int Edge, bool AtSource, int Node, int Side, int Face, double Over) {
		this.edge = Edge;
		this.atSource = AtSource;
		this.node = Node;
		this.side = Side;
		this.face = Face;
		this.over = Over;
	}

	DreadLayoutEngineSideEnd();

	DreadLayoutEngineSideEnd._copy(DreadLayoutEngineSideEnd other) {
		this.edge = other.edge;
		this.atSource = other.atSource;
		this.node = other.node;
		this.side = other.side;
		this.face = other.face;
		this.over = other.over;
	}

	DreadLayoutEngineSideEnd copy() {
		return DreadLayoutEngineSideEnd._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DreadLayoutEngineSideEnd && this.edge == other.edge && this.atSource == other.atSource && this.node == other.node && this.side == other.side && this.face == other.face && (this.over == other.over || (this.over.isNaN && other.over.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.edge, this.atSource, this.node, this.side, this.face, this.over);
}
