// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlBuilder {
	final ZenUmlDocument _document = ZenUmlDocument();

	ZenUmlBuilder title(String title) {
		this._document.diagramTitle = title;
		return this;
	}

	ZenUmlBuilder participant(String name, String? type, String? label, String? color) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if ((name ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: name");
		}
		ZenUmlParticipant t18078_new = ZenUmlParticipant(name);
		t18078_new.type = type;
		t18078_new.label = label;
		t18078_new.color = color;
		this._document.declarations.add(t18078_new);
		return this;
	}

	ZenUmlBuilder call(String? from, String to, String signature) {
		ZenUmlMessage t18079_new = ZenUmlMessage();
		t18079_new.from = from;
		t18079_new.to = to;
		t18079_new.signature = signature;
		return this.add(t18079_new);
	}

	ZenUmlBuilder message(String from, String to, String text) {
		ZenUmlAsyncMessage t18080_new = ZenUmlAsyncMessage();
		t18080_new.from = from;
		t18080_new.to = to;
		t18080_new.content = " ${text}";
		return this.add(t18080_new);
	}

	ZenUmlBuilder return_(String expression) {
		ZenUmlReturn t18081_new = ZenUmlReturn();
		t18081_new.expression = expression;
		return this.add(t18081_new);
	}

	ZenUmlBuilder divider(String text) {
		return this.add(ZenUmlDivider("== ${text} =="));
	}

	ZenUmlDocument build() {
		return this._document;
	}

	ZenUmlBuilder add(ZenUmlStatement statement) {
		this._document.statements.add(statement);
		return this;
	}
}
