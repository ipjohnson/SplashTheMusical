// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceBlockPlace {
	int id = 0;
	late String kind;
	int startType = 0;
	late String text;
	late SequenceRect frame;
	late List<double> sections;
	late SequenceRect labelBox;
	late List<SequenceTextLine> label;
	late List<SequenceTextLine> title;
	late List<SequenceTextLine> sectionTitles;
	late SequenceRect bounds;

	SequenceBlockPlace(int Id, String Kind, int StartType, String Text, SequenceRect Frame, List<double> Sections, SequenceRect LabelBox, List<SequenceTextLine> Label, List<SequenceTextLine> Title, List<SequenceTextLine> SectionTitles, SequenceRect Bounds) {
		this.id = Id;
		this.kind = Kind;
		this.startType = StartType;
		this.text = Text;
		this.frame = Frame;
		this.sections = Sections;
		this.labelBox = LabelBox;
		this.label = Label;
		this.title = Title;
		this.sectionTitles = SectionTitles;
		this.bounds = Bounds;
	}

	SequenceBlockPlace._copy(SequenceBlockPlace other) {
		this.id = other.id;
		this.kind = other.kind;
		this.startType = other.startType;
		this.text = other.text;
		this.frame = other.frame;
		this.sections = other.sections;
		this.labelBox = other.labelBox;
		this.label = other.label;
		this.title = other.title;
		this.sectionTitles = other.sectionTitles;
		this.bounds = other.bounds;
	}

	SequenceBlockPlace copy() {
		return SequenceBlockPlace._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SequenceBlockPlace && this.id == other.id && this.kind == other.kind && this.startType == other.startType && this.text == other.text && this.frame == other.frame && this.sections == other.sections && this.labelBox == other.labelBox && this.label == other.label && this.title == other.title && this.sectionTitles == other.sectionTitles && this.bounds == other.bounds;
	}

	@override
	int get hashCode => Object.hash(this.id, this.kind, this.startType, this.text, this.frame, this.sections, this.labelBox, this.label, this.title, this.sectionTitles, this.bounds);
}
