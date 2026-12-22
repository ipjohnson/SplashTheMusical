// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyLabelLine {
	late String text;
	double y = 0.0;
	double dy = 0.0;

	JourneyLabelLine.ofStringDoubleDouble(String Text, double Y, double Dy) {
		this.text = Text;
		this.y = Y;
		this.dy = Dy;
	}

	JourneyLabelLine();

	JourneyLabelLine._copy(JourneyLabelLine other) {
		this.text = other.text;
		this.y = other.y;
		this.dy = other.dy;
	}

	JourneyLabelLine copy() {
		return JourneyLabelLine._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JourneyLabelLine && this.text == other.text && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.dy == other.dy || (this.dy.isNaN && other.dy.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.text, this.y, this.dy);
}
