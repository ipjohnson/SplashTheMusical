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
		ZenUmlParticipant t18245_new = ZenUmlParticipant(name);
		t18245_new.type = type;
		t18245_new.label = label;
		t18245_new.color = color;
		this._document.declarations.add(t18245_new);
		return this;
	}

	ZenUmlBuilder call(String? from, String to, String signature) {
		ZenUmlMessage t18246_new = ZenUmlMessage();
		t18246_new.from = from;
		t18246_new.to = to;
		t18246_new.signature = signature;
		return this.add(t18246_new);
	}

	ZenUmlBuilder message(String from, String to, String text) {
		ZenUmlAsyncMessage t18247_new = ZenUmlAsyncMessage();
		t18247_new.from = from;
		t18247_new.to = to;
		t18247_new.content = " ${text}";
		return this.add(t18247_new);
	}

	ZenUmlBuilder return_(String expression) {
		ZenUmlReturn t18248_new = ZenUmlReturn();
		t18248_new.expression = expression;
		return this.add(t18248_new);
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
