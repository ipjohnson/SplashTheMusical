// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderStepDraft {
	late AnimationReaderNode node;
	TimeSpan? duration = null;
	String? label = null;
	late List<AnimationReaderActionDraft> actions;
	int? state = null;
	int? drill = null;

	AnimationReaderStepDraft(AnimationReaderNode Node, TimeSpan? Duration, String? Label, List<AnimationReaderActionDraft> Actions, int? State, int? Drill) {
		this.node = Node;
		this.duration = Duration;
		this.label = Label;
		this.actions = Actions;
		this.state = State;
		this.drill = Drill;
	}

	AnimationReaderStepDraft._copy(AnimationReaderStepDraft other) {
		this.node = other.node;
		this.duration = other.duration;
		this.label = other.label;
		this.actions = other.actions;
		this.state = other.state;
		this.drill = other.drill;
	}

	AnimationReaderStepDraft copy() {
		return AnimationReaderStepDraft._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationReaderStepDraft && this.node == other.node && this.duration == other.duration && this.label == other.label && this.actions == other.actions && this.state == other.state && this.drill == other.drill;
	}

	@override
	int get hashCode => Object.hash(this.node, this.duration, this.label, this.actions, this.state, this.drill);
}
