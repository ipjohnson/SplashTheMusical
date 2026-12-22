// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttSectionTitle {
	late String name;
	late List<String> rows;
	double y = 0.0;
	double dy = 0.0;
	late String fontSize;
	late String class_;
	late GanttBox box;

	GanttSectionTitle(String Name, List<String> Rows, double Y, double Dy, String FontSize, String Class, GanttBox Box) {
		this.name = Name;
		this.rows = Rows;
		this.y = Y;
		this.dy = Dy;
		this.fontSize = FontSize;
		this.class_ = Class;
		this.box = Box;
	}

	GanttSectionTitle._copy(GanttSectionTitle other) {
		this.name = other.name;
		this.rows = other.rows;
		this.y = other.y;
		this.dy = other.dy;
		this.fontSize = other.fontSize;
		this.class_ = other.class_;
		this.box = other.box;
	}

	GanttSectionTitle copy() {
		return GanttSectionTitle._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GanttSectionTitle && this.name == other.name && this.rows == other.rows && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.dy == other.dy || (this.dy.isNaN && other.dy.isNaN)) && this.fontSize == other.fontSize && this.class_ == other.class_ && this.box == other.box;
	}

	@override
	int get hashCode => Object.hash(this.name, this.rows, this.y, this.dy, this.fontSize, this.class_, this.box);
}
