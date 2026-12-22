// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class KanbanSectionDrawing {
	late String id;
	int number = 0;
	double x = 0.0;
	double y = 0.0;
	double width = 0.0;
	double height = 0.0;
	late KanbanLabel label;

	KanbanSectionDrawing(String Id, int Number, double X, double Y, double Width, double Height, KanbanLabel Label) {
		this.id = Id;
		this.number = Number;
		this.x = X;
		this.y = Y;
		this.width = Width;
		this.height = Height;
		this.label = Label;
	}

	KanbanSectionDrawing._copy(KanbanSectionDrawing other) {
		this.id = other.id;
		this.number = other.number;
		this.x = other.x;
		this.y = other.y;
		this.width = other.width;
		this.height = other.height;
		this.label = other.label;
	}

	KanbanSectionDrawing copy() {
		return KanbanSectionDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is KanbanSectionDrawing && this.id == other.id && this.number == other.number && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.label == other.label;
	}

	@override
	int get hashCode => Object.hash(this.id, this.number, this.x, this.y, this.width, this.height, this.label);
}
