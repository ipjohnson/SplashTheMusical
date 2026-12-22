// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ArchitectureGroupDrawing {
	late String id;
	late ArchitectureBox box;
	MermaidIcon? icon = null;
	double iconX = 0.0;
	double iconY = 0.0;
	double iconSize = 0.0;
	ArchitectureLabel? title = null;

	ArchitectureGroupDrawing(String Id, ArchitectureBox Box, MermaidIcon? Icon, double IconX, double IconY, double IconSize, ArchitectureLabel? Title) {
		this.id = Id;
		this.box = Box;
		this.icon = Icon;
		this.iconX = IconX;
		this.iconY = IconY;
		this.iconSize = IconSize;
		this.title = Title;
	}

	ArchitectureGroupDrawing._copy(ArchitectureGroupDrawing other) {
		this.id = other.id;
		this.box = other.box;
		this.icon = other.icon;
		this.iconX = other.iconX;
		this.iconY = other.iconY;
		this.iconSize = other.iconSize;
		this.title = other.title;
	}

	ArchitectureGroupDrawing copy() {
		return ArchitectureGroupDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ArchitectureGroupDrawing && this.id == other.id && this.box == other.box && this.icon == other.icon && (this.iconX == other.iconX || (this.iconX.isNaN && other.iconX.isNaN)) && (this.iconY == other.iconY || (this.iconY.isNaN && other.iconY.isNaN)) && (this.iconSize == other.iconSize || (this.iconSize.isNaN && other.iconSize.isNaN)) && this.title == other.title;
	}

	@override
	int get hashCode => Object.hash(this.id, this.box, this.icon, this.iconX, this.iconY, this.iconSize, this.title);
}
