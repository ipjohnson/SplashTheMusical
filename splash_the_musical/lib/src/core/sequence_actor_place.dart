// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceActorPlace {
	late String name;
	late String type;
	double x = 0.0;
	double width = 0.0;
	double height = 0.0;
	double startY = 0.0;
	double? stopY = null;
	late SequenceActorDrawing top;
	SequenceActorDrawing? bottom = null;
	double lifelineStartY = 0.0;
	double lifelineEndY = 0.0;
	String? paletteClass = null;

	SequenceActorPlace(String Name, String Type, double X, double Width, double Height, double StartY, double? StopY, SequenceActorDrawing Top, SequenceActorDrawing? Bottom) {
		this.name = Name;
		this.type = Type;
		this.x = X;
		this.width = Width;
		this.height = Height;
		this.startY = StartY;
		this.stopY = StopY;
		this.top = Top;
		this.bottom = Bottom;
	}

	SequenceActorPlace._copy(SequenceActorPlace other) {
		this.name = other.name;
		this.type = other.type;
		this.x = other.x;
		this.width = other.width;
		this.height = other.height;
		this.startY = other.startY;
		this.stopY = other.stopY;
		this.top = other.top;
		this.bottom = other.bottom;
		this.lifelineStartY = other.lifelineStartY;
		this.lifelineEndY = other.lifelineEndY;
		this.paletteClass = other.paletteClass;
	}

	SequenceActorPlace copy() {
		return SequenceActorPlace._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SequenceActorPlace && this.name == other.name && this.type == other.type && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && (this.startY == other.startY || (this.startY.isNaN && other.startY.isNaN)) && (this.stopY == other.stopY || ((this.stopY?.isNaN ?? false) && (other.stopY?.isNaN ?? false))) && this.top == other.top && this.bottom == other.bottom && (this.lifelineStartY == other.lifelineStartY || (this.lifelineStartY.isNaN && other.lifelineStartY.isNaN)) && (this.lifelineEndY == other.lifelineEndY || (this.lifelineEndY.isNaN && other.lifelineEndY.isNaN)) && this.paletteClass == other.paletteClass;
	}

	@override
	int get hashCode => Object.hash(this.name, this.type, this.x, this.width, this.height, this.startY, this.stopY, this.top, this.bottom, this.lifelineStartY, this.lifelineEndY, this.paletteClass);
}
