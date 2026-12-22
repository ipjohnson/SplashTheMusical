// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateBuilder {
	late final List<StateStatement> _statements;
	StateDocument? _document = null;

	StateBuilder.ofString(String direction) {
		this._document = StateDocument();
		this._statements = this._document!.statements;
		if (direction != "TB") {
			this.direction(direction);
		}
	}

	StateBuilder.ofList(List<StateStatement> statements) {
		this._statements = statements;
	}

	StateBuilder state(String id, String? description) {
		StateDeclaration t15186_new = StateDeclaration(StateBuilder.ref(id));
		t15186_new.description = description;
		this._statements.add(t15186_new);
		return this;
	}

	StateBuilder transition(String from, String to, String? label) {
		StateTransition t15187_new = StateTransition(StateBuilder.ref(from), StateBuilder.ref(to));
		t15187_new.label = label;
		this._statements.add(t15187_new);
		return this;
	}

	StateBuilder composite(String id, String? title, void Function(StateBuilder) body) {
		if (body == null) {
			throw ArgumentError("ArgumentNullException: body");
		}
		List<StateStatement> statements = <StateStatement>[];
		body(StateBuilder.ofList(statements));
		StateBlock t15188_new = StateBlock(StateBuilder.id(id));
		t15188_new.description = title;
		t15188_new.statements = statements;
		this._statements.add(t15188_new);
		return this;
	}

	StateBuilder divider() {
		this._statements.add(StateDivider());
		return this;
	}

	StateBuilder fork(String id) {
		return this.pseudostate(id, 1);
	}

	StateBuilder join(String id) {
		return this.pseudostate(id, 2);
	}

	StateBuilder choice(String id) {
		return this.pseudostate(id, 3);
	}

	StateBuilder note(String id, String text, int position) {
		this._statements.add(StateNote(position, StateBuilder.id(id), text));
		return this;
	}

	StateBuilder classDef(String name, List<String?> styles) {
		if (styles == null) {
			throw ArgumentError("ArgumentNullException: styles");
		}
		this._statements.add(StateClassDefinition(StateBuilder.id(name), StringJoin.joinCharStringArray(44, styles)));
		return this;
	}

	StateBuilder class_(String className, List<String?> ids) {
		if (ids == null) {
			throw ArgumentError("ArgumentNullException: ids");
		}
		this._statements.add(StateClassAssignment(StringJoin.joinCharStringArray(44, ids), StateBuilder.id(className)));
		return this;
	}

	StateBuilder style(String id, List<String?> styles) {
		if (styles == null) {
			throw ArgumentError("ArgumentNullException: styles");
		}
		this._statements.add(StateStyle(StateBuilder.id(id), StringJoin.joinCharStringArray(44, styles)));
		return this;
	}

	StateBuilder direction(String direction) {
		if (!((((direction == "TB") || (direction == "BT")) || (direction == "LR")) || (direction == "RL"))) {
			throw ArgumentError("ArgumentException");
		}
		this._statements.add(StateDirection(direction));
		return this;
	}

	StateDocument build() {
		return this._document ?? (throw StateError("The builder of a composite state's body has no document of its own."));
	}

	StateBuilder pseudostate(String id, int kind) {
		StateBlock t15189_new = StateBlock(StateBuilder.id(id));
		t15189_new.kind = kind;
		this._statements.add(t15189_new);
		return this;
	}

	static StateRef ref(String id) {
		return StateRef(StateBuilder.id(id));
	}

	static String id(String id) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		if (CharIsWhiteSpace.isNullOrWhiteSpace(id)) {
			throw ArgumentError("ArgumentException: id");
		}
		return id;
	}
}
