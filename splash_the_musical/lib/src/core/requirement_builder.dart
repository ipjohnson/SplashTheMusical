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
		RequirementDefinition t14184_new = RequirementDefinition(name, kind);
		t14184_new.id = id;
		t14184_new.text = text;
		t14184_new.risk = risk;
		t14184_new.verifyMethod = verifyMethod;
		this._document.statements.add(t14184_new);
		return this;
	}

	RequirementBuilder element(String name, String? type, String? docRef) {
		RequirementElement t14185_new = RequirementElement(name);
		t14185_new.type = type;
		t14185_new.docRef = docRef;
		this._document.statements.add(t14185_new);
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
