// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyLayoutStepDbTask {
	late String section;
	late String name;
	double score = 0.0;
	late List<String> people;

	JourneyLayoutStepDbTask(String Section, String Name, double Score, List<String> People) {
		this.section = Section;
		this.name = Name;
		this.score = Score;
		this.people = People;
	}

	JourneyLayoutStepDbTask._copy(JourneyLayoutStepDbTask other) {
		this.section = other.section;
		this.name = other.name;
		this.score = other.score;
		this.people = other.people;
	}

	JourneyLayoutStepDbTask copy() {
		return JourneyLayoutStepDbTask._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is JourneyLayoutStepDbTask && this.section == other.section && this.name == other.name && (this.score == other.score || (this.score.isNaN && other.score.isNaN)) && this.people == other.people;
	}

	@override
	int get hashCode => Object.hash(this.section, this.name, this.score, this.people);
}
