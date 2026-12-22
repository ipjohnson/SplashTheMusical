// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceNotePlace {
	int id = 0;
	late String text;
	late SequenceRect rect;
	late List<SequenceTextLine> lines;
	late SequenceRect bounds;

	SequenceNotePlace(int Id, String Text, SequenceRect Rect, List<SequenceTextLine> Lines, SequenceRect Bounds) {
		this.id = Id;
		this.text = Text;
		this.rect = Rect;
		this.lines = Lines;
		this.bounds = Bounds;
	}

	SequenceNotePlace._copy(SequenceNotePlace other) {
		this.id = other.id;
		this.text = other.text;
		this.rect = other.rect;
		this.lines = other.lines;
		this.bounds = other.bounds;
	}

	SequenceNotePlace copy() {
		return SequenceNotePlace._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SequenceNotePlace && this.id == other.id && this.text == other.text && this.rect == other.rect && this.lines == other.lines && this.bounds == other.bounds;
	}

	@override
	int get hashCode => Object.hash(this.id, this.text, this.rect, this.lines, this.bounds);
}
