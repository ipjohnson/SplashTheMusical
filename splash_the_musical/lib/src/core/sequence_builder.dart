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
		SequenceParticipant t14752_new = SequenceParticipant(id, 0);
		t14752_new.description = description;
		t14752_new.metadata = SequenceBuilder.metadata(type);
		return this.add(t14752_new);
	}

	SequenceBuilder actor(String id, String? description) {
		SequenceParticipant t14753_new = SequenceParticipant(id, 1);
		t14753_new.description = description;
		return this.add(t14753_new);
	}

	SequenceBuilder message(String from, String to, String text, int arrow, int modifier) {
		SequenceMessage t14754_new = SequenceMessage(from, to, arrow);
		t14754_new.text = text;
		t14754_new.modifier = modifier;
		return this.add(t14754_new);
	}

	SequenceBuilder note(String actor, String text, int placement, String? secondActor) {
		SequenceNote t14755_new = SequenceNote(placement, actor, secondActor);
		t14755_new.text = text;
		return this.add(t14755_new);
	}

	SequenceBuilder autonumber(double? start, double? step) {
		SequenceAutonumber t14756_new = SequenceAutonumber();
		t14756_new.start = start;
		t14756_new.step = step;
		return this.add(t14756_new);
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
