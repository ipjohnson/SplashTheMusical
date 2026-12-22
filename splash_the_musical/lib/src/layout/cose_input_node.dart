// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CoseInputNode {
	double width = 0.0;
	double height = 0.0;
	double x = 0.0;
	double y = 0.0;
	int parent = 0;
	double padding = 0.0;
	String? id = null;

	CoseInputNode.ofDoubleDoubleDoubleDouble(double Width, double Height, double X, double Y) {
		this.parent = -1;
		this.width = Width;
		this.height = Height;
		this.x = X;
		this.y = Y;
	}

	CoseInputNode();

	CoseInputNode._copy(CoseInputNode other) {
		this.width = other.width;
		this.height = other.height;
		this.x = other.x;
		this.y = other.y;
		this.parent = other.parent;
		this.padding = other.padding;
		this.id = other.id;
	}

	CoseInputNode copy() {
		return CoseInputNode._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CoseInputNode && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && this.parent == other.parent && (this.padding == other.padding || (this.padding.isNaN && other.padding.isNaN)) && this.id == other.id;
	}

	@override
	int get hashCode => Object.hash(this.width, this.height, this.x, this.y, this.parent, this.padding, this.id);
}
