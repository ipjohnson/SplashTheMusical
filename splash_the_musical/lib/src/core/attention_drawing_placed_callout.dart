// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AttentionDrawingPlacedCallout implements AttentionDrawingIPlaced {
	late ShapeBounds extent;
	late ShapeBounds box;
	late List<String> lines;
	late ShapePoint start;
	late ShapePoint end;

	AttentionDrawingPlacedCallout(ShapeBounds Extent, ShapeBounds Box, List<String> Lines, ShapePoint Start, ShapePoint End) {
		this.extent = Extent;
		this.box = Box;
		this.lines = Lines;
		this.start = Start;
		this.end = End;
	}

	AttentionDrawingPlacedCallout._copy(AttentionDrawingPlacedCallout other) {
		this.extent = other.extent;
		this.box = other.box;
		this.lines = other.lines;
		this.start = other.start;
		this.end = other.end;
	}

	AttentionDrawingPlacedCallout copy() {
		return AttentionDrawingPlacedCallout._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AttentionDrawingPlacedCallout && this.extent == other.extent && this.box == other.box && this.lines == other.lines && this.start == other.start && this.end == other.end;
	}

	@override
	int get hashCode => Object.hash(this.extent, this.box, this.lines, this.start, this.end);

	ShapeBounds bounds() {
		return this.extent;
	}
}
