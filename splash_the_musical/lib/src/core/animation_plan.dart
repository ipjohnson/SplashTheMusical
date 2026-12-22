// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationPlan {
	double start = 0.0;
	double end = 0.0;
	late Map<String, (double, double)> tasks;
	late double? Function(String) parse;
	late String Function(double) format;

	AnimationPlan(double Start, double End, Map<String, (double, double)> Tasks, double? Function(String) Parse, String Function(double) Format) {
		this.start = Start;
		this.end = End;
		this.tasks = Tasks;
		this.parse = Parse;
		this.format = Format;
	}

	AnimationPlan._copy(AnimationPlan other) {
		this.start = other.start;
		this.end = other.end;
		this.tasks = other.tasks;
		this.parse = other.parse;
		this.format = other.format;
	}

	AnimationPlan copy() {
		return AnimationPlan._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationPlan && (this.start == other.start || (this.start.isNaN && other.start.isNaN)) && (this.end == other.end || (this.end.isNaN && other.end.isNaN)) && this.tasks == other.tasks && this.parse == other.parse && this.format == other.format;
	}

	@override
	int get hashCode => Object.hash(this.start, this.end, this.tasks, this.parse, this.format);
}
