// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyTitle {
	late String text;
	double x = 0.0;
	double y = 0.0;
	double fontSize = 0.0;
	String? fill = null;
	String? fontFamily = null;
	late JourneyBox box;

	JourneyTitle(String Text, double X, double Y, double FontSize, String? Fill, String? FontFamily, JourneyBox Box) {
		this.text = Text;
		this.x = X;
		this.y = Y;
		this.fontSize = FontSize;
		this.fill = Fill;
		this.fontFamily = FontFamily;
		this.box = Box;
	}

	JourneyTitle._copy(JourneyTitle other) {
		this.text = other.text;
		this.x = other.x;
		this.y = other.y;
		this.fontSize = other.fontSize;
		this.fill = other.fill;
		this.fontFamily = other.fontFamily;
		this.box = other.box;
	}

	JourneyTitle copy() {
		return JourneyTitle._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JourneyTitle && this.text == other.text && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.fontSize == other.fontSize || (this.fontSize.isNaN && other.fontSize.isNaN)) && this.fill == other.fill && this.fontFamily == other.fontFamily && this.box == other.box;
	}

	@override
	int get hashCode => Object.hash(this.text, this.x, this.y, this.fontSize, this.fill, this.fontFamily, this.box);
}
