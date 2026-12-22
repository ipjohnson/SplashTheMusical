// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class TreemapPadding {
	double inner = 0.0;
	double top = 0.0;
	double right = 0.0;
	double bottom = 0.0;
	double left = 0.0;

	TreemapPadding.ofDoubleDoubleDoubleDoubleDouble(double Inner, double Top, double Right, double Bottom, double Left) {
		this.inner = Inner;
		this.top = Top;
		this.right = Right;
		this.bottom = Bottom;
		this.left = Left;
	}

	TreemapPadding();

	TreemapPadding._copy(TreemapPadding other) {
		this.inner = other.inner;
		this.top = other.top;
		this.right = other.right;
		this.bottom = other.bottom;
		this.left = other.left;
	}

	TreemapPadding copy() {
		return TreemapPadding._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is TreemapPadding && (this.inner == other.inner || (this.inner.isNaN && other.inner.isNaN)) && (this.top == other.top || (this.top.isNaN && other.top.isNaN)) && (this.right == other.right || (this.right.isNaN && other.right.isNaN)) && (this.bottom == other.bottom || (this.bottom.isNaN && other.bottom.isNaN)) && (this.left == other.left || (this.left.isNaN && other.left.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.inner, this.top, this.right, this.bottom, this.left);
}
