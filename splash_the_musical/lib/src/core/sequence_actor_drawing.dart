// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceActorDrawing {
	late SequenceRect shape;
	late SequenceRect bounds;
	late List<SequenceTextLine> label;

	SequenceActorDrawing(SequenceRect Shape, SequenceRect Bounds, List<SequenceTextLine> Label) {
		this.shape = Shape;
		this.bounds = Bounds;
		this.label = Label;
	}

	SequenceActorDrawing._copy(SequenceActorDrawing other) {
		this.shape = other.shape;
		this.bounds = other.bounds;
		this.label = other.label;
	}

	SequenceActorDrawing copy() {
		return SequenceActorDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SequenceActorDrawing && this.shape == other.shape && this.bounds == other.bounds && this.label == other.label;
	}

	@override
	int get hashCode => Object.hash(this.shape, this.bounds, this.label);
}
