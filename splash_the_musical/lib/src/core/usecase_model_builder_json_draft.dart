// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseModelBuilderJsonDraft {
	late UsecaseJsonStatement statement;
	int id = 0;

	UsecaseModelBuilderJsonDraft.ofUsecaseJsonStatementInt(UsecaseJsonStatement Statement, int Id) {
		this.statement = Statement;
		this.id = Id;
	}

	UsecaseModelBuilderJsonDraft();

	UsecaseModelBuilderJsonDraft._copy(UsecaseModelBuilderJsonDraft other) {
		this.statement = other.statement;
		this.id = other.id;
	}

	UsecaseModelBuilderJsonDraft copy() {
		return UsecaseModelBuilderJsonDraft._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseModelBuilderJsonDraft && this.statement == other.statement && this.id == other.id;
	}

	@override
	int get hashCode => Object.hash(this.statement, this.id);
}
