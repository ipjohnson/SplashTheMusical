// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyLegendEntry {
	late String person;
	late JourneyActor circle;
	late List<JourneyLegendLine> lines;

	JourneyLegendEntry(String Person, JourneyActor Circle, List<JourneyLegendLine> Lines) {
		this.person = Person;
		this.circle = Circle;
		this.lines = Lines;
	}

	JourneyLegendEntry._copy(JourneyLegendEntry other) {
		this.person = other.person;
		this.circle = other.circle;
		this.lines = other.lines;
	}

	JourneyLegendEntry copy() {
		return JourneyLegendEntry._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JourneyLegendEntry && this.person == other.person && this.circle == other.circle && this.lines == other.lines;
	}

	@override
	int get hashCode => Object.hash(this.person, this.circle, this.lines);
}
