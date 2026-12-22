// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class SwimlaneRect {
	double left = 0.0;
	double right = 0.0;
	double top = 0.0;
	double bottom = 0.0;

	SwimlaneRect.ofDoubleDoubleDoubleDouble(double Left, double Right, double Top, double Bottom) {
		this.left = Left;
		this.right = Right;
		this.top = Top;
		this.bottom = Bottom;
	}

	SwimlaneRect();

	SwimlaneRect._copy(SwimlaneRect other) {
		this.left = other.left;
		this.right = other.right;
		this.top = other.top;
		this.bottom = other.bottom;
	}

	SwimlaneRect copy() {
		return SwimlaneRect._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SwimlaneRect && (this.left == other.left || (this.left.isNaN && other.left.isNaN)) && (this.right == other.right || (this.right.isNaN && other.right.isNaN)) && (this.top == other.top || (this.top.isNaN && other.top.isNaN)) && (this.bottom == other.bottom || (this.bottom.isNaN && other.bottom.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.left, this.right, this.top, this.bottom);
}
