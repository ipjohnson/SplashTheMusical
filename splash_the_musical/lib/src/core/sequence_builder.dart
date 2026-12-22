// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceBuilder {
	final SequenceDocument _document = SequenceDocument();

	SequenceBuilder title(String title) {
		this._document.diagramTitle = title;
		return this;
	}

	SequenceBuilder participant(String id, String? description, String? type) {
		SequenceParticipant t14583_new = SequenceParticipant(id, 0);
		t14583_new.description = description;
		t14583_new.metadata = SequenceBuilder.metadata(type);
		return this.add(t14583_new);
	}

	SequenceBuilder actor(String id, String? description) {
		SequenceParticipant t14584_new = SequenceParticipant(id, 1);
		t14584_new.description = description;
		return this.add(t14584_new);
	}

	SequenceBuilder message(String from, String to, String text, int arrow, int modifier) {
		SequenceMessage t14585_new = SequenceMessage(from, to, arrow);
		t14585_new.text = text;
		t14585_new.modifier = modifier;
		return this.add(t14585_new);
	}

	SequenceBuilder note(String actor, String text, int placement, String? secondActor) {
		SequenceNote t14586_new = SequenceNote(placement, actor, secondActor);
		t14586_new.text = text;
		return this.add(t14586_new);
	}

	SequenceBuilder autonumber(double? start, double? step) {
		SequenceAutonumber t14587_new = SequenceAutonumber();
		t14587_new.start = start;
		t14587_new.step = step;
		return this.add(t14587_new);
	}

	SequenceDocument build() {
		return this._document;
	}

	SequenceBuilder add(SequenceStatement statement) {
		this._document.statements.add(statement);
		return this;
	}

	static String? metadata(String? type) {
		if (type == null) {
			return null;
		}
		if (CharSpan.containsAnyCharSpanCharSpan(chars(type!), 0, type!.length, chars("\"\\\n\r}"), 0, 5)) {
			throw ArgumentError("ArgumentException");
		}
		return "\"type\": \"${type!}\"";
	}
}
