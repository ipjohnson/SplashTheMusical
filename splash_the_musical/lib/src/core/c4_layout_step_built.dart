// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4LayoutStepBuilt {
	late String classes;
	late ShapeGeometry geometry;
	late C4ShapeLabel label;
	double width = 0.0;
	double height = 0.0;
	String? fill = null;
	String? stroke = null;
	late String fontColor;

	C4LayoutStepBuilt(String Classes, ShapeGeometry Geometry, C4ShapeLabel Label, double Width, double Height, String? Fill, String? Stroke, String FontColor) {
		this.classes = Classes;
		this.geometry = Geometry;
		this.label = Label;
		this.width = Width;
		this.height = Height;
		this.fill = Fill;
		this.stroke = Stroke;
		this.fontColor = FontColor;
	}

	C4LayoutStepBuilt._copy(C4LayoutStepBuilt other) {
		this.classes = other.classes;
		this.geometry = other.geometry;
		this.label = other.label;
		this.width = other.width;
		this.height = other.height;
		this.fill = other.fill;
		this.stroke = other.stroke;
		this.fontColor = other.fontColor;
	}

	C4LayoutStepBuilt copy() {
		return C4LayoutStepBuilt._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is C4LayoutStepBuilt && this.classes == other.classes && this.geometry == other.geometry && this.label == other.label && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && this.fill == other.fill && this.stroke == other.stroke && this.fontColor == other.fontColor;
	}

	@override
	int get hashCode => Object.hash(this.classes, this.geometry, this.label, this.width, this.height, this.fill, this.stroke, this.fontColor);
}
