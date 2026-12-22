// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceBoxPlace {
	String? name = null;
	late SequenceRect rect;
	late List<SequenceTextLine> label;
	String fill = "transparent";

	SequenceBoxPlace(String? Name, SequenceRect Rect, List<SequenceTextLine> Label) {
		this.name = Name;
		this.rect = Rect;
		this.label = Label;
	}

	SequenceBoxPlace._copy(SequenceBoxPlace other) {
		this.name = other.name;
		this.rect = other.rect;
		this.label = other.label;
		this.fill = other.fill;
	}

	SequenceBoxPlace copy() {
		return SequenceBoxPlace._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SequenceBoxPlace && this.name == other.name && this.rect == other.rect && this.label == other.label && this.fill == other.fill;
	}

	@override
	int get hashCode => Object.hash(this.name, this.rect, this.label, this.fill);
}
