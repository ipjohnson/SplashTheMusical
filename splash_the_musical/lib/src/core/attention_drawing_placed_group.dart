// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AttentionDrawingPlacedGroup implements AttentionDrawingIPlaced {
	late ShapeBounds extent;
	late ShapeBounds outline;
	ShapeBounds? label = null;
	late String text;

	AttentionDrawingPlacedGroup(ShapeBounds Extent, ShapeBounds Outline, ShapeBounds? Label, String Text) {
		this.extent = Extent;
		this.outline = Outline;
		this.label = Label;
		this.text = Text;
	}

	AttentionDrawingPlacedGroup._copy(AttentionDrawingPlacedGroup other) {
		this.extent = other.extent;
		this.outline = other.outline;
		this.label = other.label;
		this.text = other.text;
	}

	AttentionDrawingPlacedGroup copy() {
		return AttentionDrawingPlacedGroup._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AttentionDrawingPlacedGroup && this.extent == other.extent && this.outline == other.outline && this.label == other.label && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.extent, this.outline, this.label, this.text);

	ShapeBounds bounds() {
		return this.extent;
	}
}
