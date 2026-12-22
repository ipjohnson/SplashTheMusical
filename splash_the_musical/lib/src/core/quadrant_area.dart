// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantArea {
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	String? fill = null;
	late QuadrantText text;

	QuadrantArea(double X, double Y, double Width, double Height, String? Fill, QuadrantText Text) {
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.fill = Fill;
		this.text = Text;
	}

	QuadrantArea._copy(QuadrantArea other) {
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.fill = other.fill;
		this.text = other.text;
	}

	QuadrantArea copy() {
		return QuadrantArea._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is QuadrantArea && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.fill == other.fill && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.x, this.y, this.width, this.height, this.fill, this.text);
}
