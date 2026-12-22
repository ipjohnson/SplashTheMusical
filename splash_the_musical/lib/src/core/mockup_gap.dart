// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupGap {
	double left = 0.0;
	double right = 0.0;
	double bottom = 0.0;

	MockupGap.ofDoubleDoubleDouble(double Left, double Right, double Bottom) {
		this.left = Left;
		this.right = Right;
		this.bottom = Bottom;
	}

	MockupGap();

	MockupGap._copy(MockupGap other) {
		this.left = other.left;
		this.right = other.right;
		this.bottom = other.bottom;
	}

	MockupGap copy() {
		return MockupGap._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupGap && (this.left == other.left || (this.left.isNaN && other.left.isNaN)) && (this.right == other.right || (this.right.isNaN && other.right.isNaN)) && (this.bottom == other.bottom || (this.bottom.isNaN && other.bottom.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.left, this.right, this.bottom);
}
