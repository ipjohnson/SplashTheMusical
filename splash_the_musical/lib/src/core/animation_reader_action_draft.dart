// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderActionDraft {
	int kind = 0;
	late AnimationReaderNode node;
	late List<AnimationReaderTargetDraft> targets;
	AnimationReaderStateDraft? state = null;
	AnimationReaderMessageDraft? message = null;

	AnimationReaderActionDraft(int Kind, AnimationReaderNode Node, List<AnimationReaderTargetDraft> Targets, AnimationReaderStateDraft? State, AnimationReaderMessageDraft? Message) {
		this.kind = Kind;
		this.node = Node;
		this.targets = Targets;
		this.state = State;
		this.message = Message;
	}

	AnimationReaderActionDraft._copy(AnimationReaderActionDraft other) {
		this.kind = other.kind;
		this.node = other.node;
		this.targets = other.targets;
		this.state = other.state;
		this.message = other.message;
	}

	AnimationReaderActionDraft copy() {
		return AnimationReaderActionDraft._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationReaderActionDraft && this.kind == other.kind && this.node == other.node && this.targets == other.targets && this.state == other.state && this.message == other.message;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.node, this.targets, this.state, this.message);
}
