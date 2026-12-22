// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyLabel {
	late String text;
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	late String class_;
	String? fill = null;
	late List<JourneyLabelLine> lines;

	JourneyLabel(String Text, double X, double Y, double Width, double Height, String Class, String? Fill, List<JourneyLabelLine> Lines) {
		this.text = Text;
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.class_ = Class;
		this.fill = Fill;
		this.lines = Lines;
	}

	JourneyLabel._copy(JourneyLabel other) {
		this.text = other.text;
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.class_ = other.class_;
		this.fill = other.fill;
		this.lines = other.lines;
	}

	JourneyLabel copy() {
		return JourneyLabel._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JourneyLabel && this.text == other.text && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.class_ == other.class_ && this.fill == other.fill && this.lines == other.lines;
	}

	@override
	int get hashCode => Object.hash(this.text, this.x, this.y, this.width, this.height, this.class_, this.fill, this.lines);
}
