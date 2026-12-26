// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RequirementBuilder {
	final RequirementDocument _document = RequirementDocument();

	RequirementBuilder(String direction) {
		if (direction != "TB") {
			this._document.statements.add(RequirementDirection(direction));
		}
	}

	RequirementBuilder requirement(String name, int kind, String? id, String? text, int? risk, int? verifyMethod) {
		RequirementDefinition t14353_new = RequirementDefinition(name, kind);
		t14353_new.id = id;
		t14353_new.text = text;
		t14353_new.risk = risk;
		t14353_new.verifyMethod = verifyMethod;
		this._document.statements.add(t14353_new);
		return this;
	}

	RequirementBuilder element(String name, String? type, String? docRef) {
		RequirementElement t14354_new = RequirementElement(name);
		t14354_new.type = type;
		t14354_new.docRef = docRef;
		this._document.statements.add(t14354_new);
		return this;
	}

	RequirementBuilder relationship(String source, int type, String target) {
		this._document.statements.add(RequirementRelationship(source, target, type));
		return this;
	}

	RequirementDocument build() {
		return this._document;
	}
}
