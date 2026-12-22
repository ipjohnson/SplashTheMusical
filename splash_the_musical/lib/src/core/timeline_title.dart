// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TimelineTitle {
	late String text;
	double x = 0.0;
	double y = 0.0;
	double fontSize = 0.0;
	double left = 0.0;
	double top = 0.0;
	double right = 0.0;
	double bottom = 0.0;

	TimelineTitle(String Text, double X, double Y, double FontSize, double Left, double Top, double Right, double Bottom) {
		this.text = Text;
		this.x = X;
		this.y = Y;
		this.fontSize = FontSize;
		this.left = Left;
		this.top = Top;
		this.right = Right;
		this.bottom = Bottom;
	}

	TimelineTitle._copy(TimelineTitle other) {
		this.text = other.text;
		this.x = other.x;
		this.y = other.y;
		this.fontSize = other.fontSize;
		this.left = other.left;
		this.top = other.top;
		this.right = other.right;
		this.bottom = other.bottom;
	}

	TimelineTitle copy() {
		return TimelineTitle._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is TimelineTitle && this.text == other.text && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.fontSize == other.fontSize || (this.fontSize.isNaN && other.fontSize.isNaN)) && (this.left == other.left || (this.left.isNaN && other.left.isNaN)) && (this.top == other.top || (this.top.isNaN && other.top.isNaN)) && (this.right == other.right || (this.right.isNaN && other.right.isNaN)) && (this.bottom == other.bottom || (this.bottom.isNaN && other.bottom.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.text, this.x, this.y, this.fontSize, this.left, this.top, this.right, this.bottom);
}
