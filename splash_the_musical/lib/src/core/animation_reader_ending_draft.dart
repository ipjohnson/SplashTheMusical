// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderEndingDraft {
	late String name;
	int? role = null;
	AnimationReaderNode? steps = null;
	AnimationReaderNode? tracks = null;
	AnimationReaderNode? marks = null;

	AnimationReaderEndingDraft(String Name, int? Role, AnimationReaderNode? Steps, AnimationReaderNode? Tracks, AnimationReaderNode? Marks) {
		this.name = Name;
		this.role = Role;
		this.steps = Steps;
		this.tracks = Tracks;
		this.marks = Marks;
	}

	AnimationReaderEndingDraft._copy(AnimationReaderEndingDraft other) {
		this.name = other.name;
		this.role = other.role;
		this.steps = other.steps;
		this.tracks = other.tracks;
		this.marks = other.marks;
	}

	AnimationReaderEndingDraft copy() {
		return AnimationReaderEndingDraft._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationReaderEndingDraft && this.name == other.name && this.role == other.role && this.steps == other.steps && this.tracks == other.tracks && this.marks == other.marks;
	}

	@override
	int get hashCode => Object.hash(this.name, this.role, this.steps, this.tracks, this.marks);
}
