// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderMarkDraft {
	late TimeSpan at;
	String? label = null;
	String? from = null;
	String? to = null;

	AnimationReaderMarkDraft(TimeSpan At, String? Label, String? From, String? To) {
		this.at = At;
		this.label = Label;
		this.from = From;
		this.to = To;
	}

	AnimationReaderMarkDraft._copy(AnimationReaderMarkDraft other) {
		this.at = other.at;
		this.label = other.label;
		this.from = other.from;
		this.to = other.to;
	}

	AnimationReaderMarkDraft copy() {
		return AnimationReaderMarkDraft._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationReaderMarkDraft && this.at == other.at && this.label == other.label && this.from == other.from && this.to == other.to;
	}

	@override
	int get hashCode => Object.hash(this.at, this.label, this.from, this.to);
}
