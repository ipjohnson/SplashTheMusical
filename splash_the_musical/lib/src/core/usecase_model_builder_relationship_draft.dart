// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseModelBuilderRelationshipDraft {
	late UsecaseModelBuilderName source;
	bool sourceDeclared = false;
	late UsecaseModelBuilderName target;
	bool targetDeclared = false;
	late UsecaseRelation relation;
	int edge = 0;

	UsecaseModelBuilderRelationshipDraft.ofUsecaseModelBuilderNameBoolUsecaseModelBuilderNameBoolUsecaseRelationInt(UsecaseModelBuilderName Source, bool SourceDeclared, UsecaseModelBuilderName Target, bool TargetDeclared, UsecaseRelation Relation, int Edge) {
		this.source = Source;
		this.sourceDeclared = SourceDeclared;
		this.target = Target;
		this.targetDeclared = TargetDeclared;
		this.relation = Relation;
		this.edge = Edge;
	}

	UsecaseModelBuilderRelationshipDraft();

	UsecaseModelBuilderRelationshipDraft._copy(UsecaseModelBuilderRelationshipDraft other) {
		this.source = other.source;
		this.sourceDeclared = other.sourceDeclared;
		this.target = other.target;
		this.targetDeclared = other.targetDeclared;
		this.relation = other.relation;
		this.edge = other.edge;
	}

	UsecaseModelBuilderRelationshipDraft copy() {
		return UsecaseModelBuilderRelationshipDraft._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseModelBuilderRelationshipDraft && this.source == other.source && this.sourceDeclared == other.sourceDeclared && this.target == other.target && this.targetDeclared == other.targetDeclared && this.relation == other.relation && this.edge == other.edge;
	}

	@override
	int get hashCode => Object.hash(this.source, this.sourceDeclared, this.target, this.targetDeclared, this.relation, this.edge);
}
