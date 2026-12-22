// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyDataAnnotation {
	double number = 0.0;
	double x = 0.0;
	double y = 0.0;
	late String text;

	WardleyDataAnnotation(double Number, double X, double Y, String Text) {
		this.number = Number;
		this.x = X;
		this.y = Y;
		this.text = Text;
	}

	WardleyDataAnnotation._copy(WardleyDataAnnotation other) {
		this.number = other.number;
		this.x = other.x;
		this.y = other.y;
		this.text = other.text;
	}

	WardleyDataAnnotation copy() {
		return WardleyDataAnnotation._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is WardleyDataAnnotation && (this.number == other.number || (this.number.isNaN && other.number.isNaN)) && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.number, this.x, this.y, this.text);
}
