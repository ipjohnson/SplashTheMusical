// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AttentionDrawingPlacedNoteBelow implements AttentionDrawingIPlaced {
	late ShapeBounds extent;
	double y = 0.0;
	double left = 0.0;
	double right = 0.0;
	late ShapeBounds label;
	late String text;

	AttentionDrawingPlacedNoteBelow(ShapeBounds Extent, double Y, double Left, double Right, ShapeBounds Label, String Text) {
		this.extent = Extent;
		this.y = Y;
		this.left = Left;
		this.right = Right;
		this.label = Label;
		this.text = Text;
	}

	AttentionDrawingPlacedNoteBelow._copy(AttentionDrawingPlacedNoteBelow other) {
		this.extent = other.extent;
		this.y = other.y;
		this.left = other.left;
		this.right = other.right;
		this.label = other.label;
		this.text = other.text;
	}

	AttentionDrawingPlacedNoteBelow copy() {
		return AttentionDrawingPlacedNoteBelow._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AttentionDrawingPlacedNoteBelow && this.extent == other.extent && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.left == other.left || (this.left.isNaN && other.left.isNaN)) && (this.right == other.right || (this.right.isNaN && other.right.isNaN)) && this.label == other.label && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.extent, this.y, this.left, this.right, this.label, this.text);

	ShapeBounds bounds() {
		return this.extent;
	}
}
