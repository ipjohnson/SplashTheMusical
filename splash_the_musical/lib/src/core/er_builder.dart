// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ErBuilder {
	late final List<ErStatement> _statements;
	ErDocument? _document = null;

	ErBuilder.ofString(String direction) {
		this._document = ErDocument();
		this._statements = this._document!.statements;
		if (direction != "TB") {
			this.direction(direction);
		}
	}

	ErBuilder.ofList(List<ErStatement> statements) {
		this._statements = statements;
	}

	ErBuilder entity(String name, void Function(ErAttributes)? attributes, String? alias) {
		ErEntity entity = ErEntity(name);
		entity.alias = alias;
		if (attributes != null) {
			ErAttributes list = ErAttributes();
			attributes!(list);
			entity.attributes = list.items;
		}
		this._statements.add(entity);
		return this;
	}

	ErBuilder relationship(String entityA, int cardinalityA, String entityB, int cardinalityB, String role, bool identifying) {
		ErRelationship t8824_new = ErRelationship(entityA, entityB, role);
		t8824_new.cardinalityA = cardinalityA;
		t8824_new.cardinalityB = cardinalityB;
		t8824_new.identifying = identifying;
		this._statements.add(t8824_new);
		return this;
	}

	ErBuilder subgraph(String id, String? title, void Function(ErBuilder) body) {
		if (body == null) {
			throw ArgumentError("ArgumentNullException: body");
		}
		ErSubgraph subgraph = ErSubgraph(id);
		subgraph.title = title;
		body(ErBuilder.ofList(subgraph.statements));
		this._statements.add(subgraph);
		return this;
	}

	ErBuilder classDef(String name, List<String?> styles) {
		if (styles == null) {
			throw ArgumentError("ArgumentNullException: styles");
		}
		this._statements.add(ErClassDefinition(<String>[name], <String>[...styles.cast<String>()]));
		return this;
	}

	ErBuilder class_(String className, List<String?> ids) {
		if (ids == null) {
			throw ArgumentError("ArgumentNullException: ids");
		}
		this._statements.add(ErClassAssignment(<String>[...ids.cast<String>()], <String>[className]));
		return this;
	}

	ErBuilder direction(String direction) {
		this._statements.add(ErDirection(direction));
		return this;
	}

	ErDocument build() {
		return this._document ?? (throw StateError("A subgraph's builder has no document of its own."));
	}
}
