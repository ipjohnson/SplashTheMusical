// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceLayoutParts {
	late List<SequenceNotePlace> notes;
	late List<SequenceBlockPlace> blocks;
	late List<SequenceBackgroundPlace> backgrounds;
	late List<SequenceActivationPlace> activations;
	SequenceTitlePlace? title = null;

	SequenceLayoutParts(List<SequenceNotePlace> Notes, List<SequenceBlockPlace> Blocks, List<SequenceBackgroundPlace> Backgrounds, List<SequenceActivationPlace> Activations, SequenceTitlePlace? Title) {
		this.notes = Notes;
		this.blocks = Blocks;
		this.backgrounds = Backgrounds;
		this.activations = Activations;
		this.title = Title;
	}

	SequenceLayoutParts._copy(SequenceLayoutParts other) {
		this.notes = other.notes;
		this.blocks = other.blocks;
		this.backgrounds = other.backgrounds;
		this.activations = other.activations;
		this.title = other.title;
	}

	SequenceLayoutParts copy() {
		return SequenceLayoutParts._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SequenceLayoutParts && this.notes == other.notes && this.blocks == other.blocks && this.backgrounds == other.backgrounds && this.activations == other.activations && this.title == other.title;
	}

	@override
	int get hashCode => Object.hash(this.notes, this.blocks, this.backgrounds, this.activations, this.title);
}
