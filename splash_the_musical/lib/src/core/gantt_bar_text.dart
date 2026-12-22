// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttBarText {
	late String id;
	late String text;
	double x = 0.0;
	double y = 0.0;
	double fontSize = 0.0;
	late String class_;
	late GanttBox box;

	GanttBarText(String Id, String Text, double X, double Y, double FontSize, String Class, GanttBox Box) {
		this.id = Id;
		this.text = Text;
		this.x = X;
		this.y = Y;
		this.fontSize = FontSize;
		this.class_ = Class;
		this.box = Box;
	}

	GanttBarText._copy(GanttBarText other) {
		this.id = other.id;
		this.text = other.text;
		this.x = other.x;
		this.y = other.y;
		this.fontSize = other.fontSize;
		this.class_ = other.class_;
		this.box = other.box;
	}

	GanttBarText copy() {
		return GanttBarText._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GanttBarText && this.id == other.id && this.text == other.text && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.fontSize == other.fontSize || (this.fontSize.isNaN && other.fontSize.isNaN)) && this.class_ == other.class_ && this.box == other.box;
	}

	@override
	int get hashCode => Object.hash(this.id, this.text, this.x, this.y, this.fontSize, this.class_, this.box);
}
