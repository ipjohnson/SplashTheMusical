// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantText {
	late String text;
	String? fill = null;
	double x = 0.0;
	double y = 0.0;
	double fontSize = 0.0;
	bool start = false;
	bool hanging = false;
	double rotation = 0.0;

	QuadrantText(String Text, String? Fill, double X, double Y, double FontSize, bool Start, bool Hanging, double Rotation) {
		this.text = Text;
		this.fill = Fill;
		this.x = X;
		this.y = Y;
		this.fontSize = FontSize;
		this.start = Start;
		this.hanging = Hanging;
		this.rotation = Rotation;
	}

	QuadrantText._copy(QuadrantText other) {
		this.text = other.text;
		this.fill = other.fill;
		this.x = other.x;
		this.y = other.y;
		this.fontSize = other.fontSize;
		this.start = other.start;
		this.hanging = other.hanging;
		this.rotation = other.rotation;
	}

	QuadrantText copy() {
		return QuadrantText._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is QuadrantText && this.text == other.text && this.fill == other.fill && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.fontSize == other.fontSize || (this.fontSize.isNaN && other.fontSize.isNaN)) && this.start == other.start && this.hanging == other.hanging && (this.rotation == other.rotation || (this.rotation.isNaN && other.rotation.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.text, this.fill, this.x, this.y, this.fontSize, this.start, this.hanging, this.rotation);
}
