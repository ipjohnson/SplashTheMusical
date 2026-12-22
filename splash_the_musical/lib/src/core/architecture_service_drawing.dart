// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ArchitectureServiceDrawing {
	late String id;
	double x = 0.0;
	double y = 0.0;
	double iconSize = 0.0;
	MermaidIcon? icon = null;
	ArchitectureIconText? iconText = null;
	ArchitectureLabel? title = null;
	late ArchitectureBox box;

	ArchitectureServiceDrawing(String Id, double X, double Y, double IconSize, MermaidIcon? Icon, ArchitectureIconText? IconText, ArchitectureLabel? Title, ArchitectureBox Box) {
		this.id = Id;
		this.x = X;
		this.y = Y;
		this.iconSize = IconSize;
		this.icon = Icon;
		this.iconText = IconText;
		this.title = Title;
		this.box = Box;
	}

	ArchitectureServiceDrawing._copy(ArchitectureServiceDrawing other) {
		this.id = other.id;
		this.x = other.x;
		this.y = other.y;
		this.iconSize = other.iconSize;
		this.icon = other.icon;
		this.iconText = other.iconText;
		this.title = other.title;
		this.box = other.box;
	}

	ArchitectureServiceDrawing copy() {
		return ArchitectureServiceDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ArchitectureServiceDrawing && this.id == other.id && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.iconSize == other.iconSize || (this.iconSize.isNaN && other.iconSize.isNaN)) && this.icon == other.icon && this.iconText == other.iconText && this.title == other.title && this.box == other.box;
	}

	@override
	int get hashCode => Object.hash(this.id, this.x, this.y, this.iconSize, this.icon, this.iconText, this.title, this.box);
}
