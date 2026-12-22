// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttBar {
	late GanttDbTask task;
	late String id;
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	double centerX = 0.0;
	double centerY = 0.0;
	late String class_;
	late GanttBarText text;

	GanttBar(GanttDbTask Task, String Id, double X, double Y, double Width, double Height, double CenterX, double CenterY, String Class, GanttBarText Text) {
		this.task = Task;
		this.id = Id;
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.centerX = CenterX;
		this.centerY = CenterY;
		this.class_ = Class;
		this.text = Text;
	}

	GanttBar._copy(GanttBar other) {
		this.task = other.task;
		this.id = other.id;
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.centerX = other.centerX;
		this.centerY = other.centerY;
		this.class_ = other.class_;
		this.text = other.text;
	}

	GanttBar copy() {
		return GanttBar._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GanttBar && this.task == other.task && this.id == other.id && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && (this.centerX == other.centerX || (this.centerX.isNaN && other.centerX.isNaN)) && (this.centerY == other.centerY || (this.centerY.isNaN && other.centerY.isNaN)) && this.class_ == other.class_ && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.task, this.id, this.x, this.y, this.width, this.height, this.centerX, this.centerY, this.class_, this.text);
}
