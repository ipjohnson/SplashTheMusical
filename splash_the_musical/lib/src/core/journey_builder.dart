// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyBuilder {
	final JourneyDocument _document = JourneyDocument();

	JourneyBuilder(String? title) {
		this._document.diagramTitle = title;
	}

	JourneyBuilder section(String name) {
		this._document.statements.add(JourneySection(name));
		return this;
	}

	JourneyBuilder task(String name, int score, List<String?> people) {
		if (people == null) {
			throw ArgumentError("ArgumentNullException: people");
		}
		JourneyTask task = JourneyTask(name, score.toString());
		listAddRange(task.people, people.cast<String>());
		this._document.statements.add(task);
		return this;
	}

	JourneyDocument build() {
		return this._document;
	}
}
