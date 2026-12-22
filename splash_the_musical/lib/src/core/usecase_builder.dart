// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseBuilder {
	final UsecaseDocument _document = UsecaseDocument();

	UsecaseBuilder(int? direction) {
		if (direction != null) {
			UsecaseDirectionStatement t16534_new = UsecaseDirectionStatement();
			t16534_new.direction = direction!;
			this._document.statements.add(t16534_new);
		}
	}

	UsecaseBuilder actor(String id, String? label) {
		this._document.statements.add(UsecaseBuilder.actors(id, label));
		return this;
	}

	UsecaseBuilder useCase(String id, String label, bool rectangle) {
		this._document.statements.add(UsecaseBuilder.useCases(id, label, rectangle));
		return this;
	}

	UsecaseBuilder boundary(String id, String? title, void Function(UsecaseBuilder) children) {
		if (children == null) {
			throw ArgumentError("ArgumentNullException: children");
		}
		UsecaseBuilder inner = UsecaseBuilder(null);
		children(inner);
		UsecaseBoundaryStatement boundary = UsecaseBoundaryStatement();
		boundary.boundary = UsecaseBuilder.node(id, title);
		listAddRange(boundary.children, inner._document.statements);
		this._document.statements.add(boundary);
		return this;
	}

	UsecaseBuilder association(String source, String target, String? label) {
		UsecaseNode sourceNode = UsecaseBuilder.node(source, null);
		UsecaseRelation relation = UsecaseRelation();
		relation.label = (label == null) ? null : (UsecaseText(label!, false));
		relation.target = UsecaseBuilder.node(target, null);
		UsecaseNodeStatement t16535_new = UsecaseNodeStatement();
		t16535_new.node = sourceNode;
		t16535_new.relation = relation;
		this._document.statements.add(t16535_new);
		return this;
	}

	UsecaseDocument build() {
		return this._document;
	}

	static UsecaseActorStatement actors(String id, String? label) {
		UsecaseActorStatement statement = UsecaseActorStatement();
		statement.actors.add(UsecaseBuilder.node(id, label));
		return statement;
	}

	static UsecaseNodeStatement useCases(String id, String label, bool rectangle) {
		if (label == null) {
			throw ArgumentError("ArgumentNullException: label");
		}
		UsecaseNode node = UsecaseBuilder.node(id, label);
		node.square = rectangle;
		UsecaseNodeStatement t16536_new = UsecaseNodeStatement();
		t16536_new.node = node;
		return t16536_new;
	}

	static UsecaseNode node(String id, String? label) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		UsecaseNode t16537_new = UsecaseNode();
		t16537_new.id = id;
		t16537_new.label = (label == null) ? null : (UsecaseText(label!, false));
		return t16537_new;
	}
}
