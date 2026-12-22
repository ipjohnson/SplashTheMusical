// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseModelBuilderElementDraft {
	late UsecaseModelBuilderName name;
	bool actor = false;
	int shape = 0;
	int parent = 0;

	UsecaseModelBuilderElementDraft.ofUsecaseModelBuilderNameBoolUsecaseModelBuilderShapeInt(UsecaseModelBuilderName Name, bool Actor, int Shape, int Parent) {
		this.name = Name;
		this.actor = Actor;
		this.shape = Shape;
		this.parent = Parent;
	}

	UsecaseModelBuilderElementDraft();

	UsecaseModelBuilderElementDraft._copy(UsecaseModelBuilderElementDraft other) {
		this.name = other.name;
		this.actor = other.actor;
		this.shape = other.shape;
		this.parent = other.parent;
	}

	UsecaseModelBuilderElementDraft copy() {
		return UsecaseModelBuilderElementDraft._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseModelBuilderElementDraft && this.name == other.name && this.actor == other.actor && this.shape == other.shape && this.parent == other.parent;
	}

	@override
	int get hashCode => Object.hash(this.name, this.actor, this.shape, this.parent);
}
