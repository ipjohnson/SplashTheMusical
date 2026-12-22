// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceTextLine {
	late String text;
	double x = 0.0;
	double y = 0.0;
	late SequenceRect box;
	double dy = 0.0;

	SequenceTextLine(String Text, double X, double Y, SequenceRect Box) {
		this.text = Text;
		this.x = X;
		this.y = Y;
		this.box = Box;
	}

	SequenceTextLine._copy(SequenceTextLine other) {
		this.text = other.text;
		this.x = other.x;
		this.y = other.y;
		this.box = other.box;
		this.dy = other.dy;
	}

	SequenceTextLine copy() {
		return SequenceTextLine._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SequenceTextLine && this.text == other.text && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && this.box == other.box && (this.dy == other.dy || (this.dy.isNaN && other.dy.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.text, this.x, this.y, this.box, this.dy);
}
