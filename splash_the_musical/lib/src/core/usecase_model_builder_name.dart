// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseModelBuilderName {
	late UsecaseNode node;
	int id = 0;
	int position = 0;
	bool generated = false;
	late String labelText;
	bool labelMarkdown = false;

	UsecaseModelBuilderName.ofUsecaseNodeIntIntBoolStringBool(UsecaseNode Node, int Id, int Position, bool Generated, String LabelText, bool LabelMarkdown) {
		this.node = Node;
		this.id = Id;
		this.position = Position;
		this.generated = Generated;
		this.labelText = LabelText;
		this.labelMarkdown = LabelMarkdown;
	}

	UsecaseModelBuilderName();

	UsecaseModelBuilderName._copy(UsecaseModelBuilderName other) {
		this.node = other.node;
		this.id = other.id;
		this.position = other.position;
		this.generated = other.generated;
		this.labelText = other.labelText;
		this.labelMarkdown = other.labelMarkdown;
	}

	UsecaseModelBuilderName copy() {
		return UsecaseModelBuilderName._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is UsecaseModelBuilderName && this.node == other.node && this.id == other.id && this.position == other.position && this.generated == other.generated && this.labelText == other.labelText && this.labelMarkdown == other.labelMarkdown;
	}

	@override
	int get hashCode => Object.hash(this.node, this.id, this.position, this.generated, this.labelText, this.labelMarkdown);
}
