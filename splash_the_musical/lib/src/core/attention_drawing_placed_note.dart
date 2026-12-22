// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AttentionDrawingPlacedNote implements AttentionDrawingIPlaced {
	late ShapeBounds extent;
	double x = 0.0;
	double top = 0.0;
	double bottom = 0.0;
	late ShapeBounds label;
	late String text;

	AttentionDrawingPlacedNote(ShapeBounds Extent, double X, double Top, double Bottom, ShapeBounds Label, String Text) {
		this.extent = Extent;
		this.x = X;
		this.top = Top;
		this.bottom = Bottom;
		this.label = Label;
		this.text = Text;
	}

	AttentionDrawingPlacedNote._copy(AttentionDrawingPlacedNote other) {
		this.extent = other.extent;
		this.x = other.x;
		this.top = other.top;
		this.bottom = other.bottom;
		this.label = other.label;
		this.text = other.text;
	}

	AttentionDrawingPlacedNote copy() {
		return AttentionDrawingPlacedNote._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AttentionDrawingPlacedNote && this.extent == other.extent && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.top == other.top || (this.top.isNaN && other.top.isNaN)) && (this.bottom == other.bottom || (this.bottom.isNaN && other.bottom.isNaN)) && this.label == other.label && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.extent, this.x, this.top, this.bottom, this.label, this.text);

	ShapeBounds bounds() {
		return this.extent;
	}
}
