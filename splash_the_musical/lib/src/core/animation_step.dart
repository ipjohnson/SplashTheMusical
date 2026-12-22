// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationStep {
	late TimeSpan begin;
	late TimeSpan end;
	late String label;
	String? from = null;
	String? to = null;

	AnimationStep(TimeSpan Begin, TimeSpan End, String Label, String? From, String? To) {
		this.begin = Begin;
		this.end = End;
		this.label = Label;
		this.from = From;
		this.to = To;
	}

	AnimationStep._copy(AnimationStep other) {
		this.begin = other.begin;
		this.end = other.end;
		this.label = other.label;
		this.from = other.from;
		this.to = other.to;
	}

	AnimationStep copy() {
		return AnimationStep._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is AnimationStep && this.begin == other.begin && this.end == other.end && this.label == other.label && this.from == other.from && this.to == other.to;
	}

	@override
	int get hashCode => Object.hash(this.begin, this.end, this.label, this.from, this.to);
}
