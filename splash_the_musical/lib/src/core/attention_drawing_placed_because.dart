// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AttentionDrawingPlacedBecause implements AttentionDrawingIPlaced {
	late ShapeBounds extent;
	late ShapePoint from;
	late ShapePoint control;
	late ShapePoint to;
	late ShapePoint wing1;
	late ShapePoint wing2;
	ShapeBounds? label = null;
	late String text;

	AttentionDrawingPlacedBecause(ShapeBounds Extent, ShapePoint From, ShapePoint Control, ShapePoint To, ShapePoint Wing1, ShapePoint Wing2, ShapeBounds? Label, String Text) {
		this.extent = Extent;
		this.from = From;
		this.control = Control;
		this.to = To;
		this.wing1 = Wing1;
		this.wing2 = Wing2;
		this.label = Label;
		this.text = Text;
	}

	AttentionDrawingPlacedBecause._copy(AttentionDrawingPlacedBecause other) {
		this.extent = other.extent;
		this.from = other.from;
		this.control = other.control;
		this.to = other.to;
		this.wing1 = other.wing1;
		this.wing2 = other.wing2;
		this.label = other.label;
		this.text = other.text;
	}

	AttentionDrawingPlacedBecause copy() {
		return AttentionDrawingPlacedBecause._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AttentionDrawingPlacedBecause && this.extent == other.extent && this.from == other.from && this.control == other.control && this.to == other.to && this.wing1 == other.wing1 && this.wing2 == other.wing2 && this.label == other.label && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.extent, this.from, this.control, this.to, this.wing1, this.wing2, this.label, this.text);

	ShapeBounds bounds() {
		return this.extent;
	}
}
