// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseModelBuilderDeclaration {
	int kind = 0;
	int index = 0;

	UsecaseModelBuilderDeclaration.ofUsecaseModelBuilderDeclarationKindInt(int Kind, int Index) {
		this.kind = Kind;
		this.index = Index;
	}

	UsecaseModelBuilderDeclaration();

	UsecaseModelBuilderDeclaration._copy(UsecaseModelBuilderDeclaration other) {
		this.kind = other.kind;
		this.index = other.index;
	}

	UsecaseModelBuilderDeclaration copy() {
		return UsecaseModelBuilderDeclaration._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseModelBuilderDeclaration && this.kind == other.kind && this.index == other.index;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.index);
}
