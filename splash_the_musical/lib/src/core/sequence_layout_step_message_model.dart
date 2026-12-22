// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceLayoutStepMessageModel {
	late final SequenceDbMessage source;
	late String text;
	bool built = false;
	double startX = 0.0;
	double stopX = 0.0;
	double startY = 0.0;
	double height = 0.0;
	double fromBounds = 0.0;
	double toBounds = 0.0;
	double sequenceIndex = 0.0;
	bool sequenceVisible = false;
	double? lineY = null;
	double width = 0.0;
	double stopY = 0.0;
	SequenceLayoutStepNoteModel? note = null;

	SequenceLayoutStepMessageModel(SequenceDbMessage source) {
		this.source = source;
		this.text = SequenceWriter.encode(source.text);
	}
}
