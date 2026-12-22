// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CoseLayoutNode {
	late String id;
	double width = 0.0;
	double height = 0.0;
	double? x = null;
	double? y = null;

	CoseLayoutNode.ofStringDoubleDoubleNullableDoubleNullableDouble(String Id, double Width, double Height, double? X, double? Y) {
		this.id = Id;
		this.width = Width;
		this.height = Height;
		this.x = X;
		this.y = Y;
	}

	CoseLayoutNode();

	CoseLayoutNode._copy(CoseLayoutNode other) {
		this.id = other.id;
		this.width = other.width;
		this.height = other.height;
		this.x = other.x;
		this.y = other.y;
	}

	CoseLayoutNode copy() {
		return CoseLayoutNode._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CoseLayoutNode && this.id == other.id && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && (this.x == other.x || ((this.x?.isNaN ?? false) && (other.x?.isNaN ?? false))) && (this.y == other.y || ((this.y?.isNaN ?? false) && (other.y?.isNaN ?? false)));
	}

	@override
	int get hashCode => Object.hash(this.id, this.width, this.height, this.x, this.y);
}
