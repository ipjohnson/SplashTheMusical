// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class VennDebugCell {
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	double scale = 0.0;

	VennDebugCell(double X, double Y, double Width, double Height, double Scale) {
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.scale = Scale;
	}

	VennDebugCell._copy(VennDebugCell other) {
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.scale = other.scale;
	}

	VennDebugCell copy() {
		return VennDebugCell._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is VennDebugCell && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && (this.scale == other.scale || (this.scale.isNaN && other.scale.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.width, this.height, this.scale);
}
