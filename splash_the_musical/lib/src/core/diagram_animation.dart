// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DiagramAnimation {
	TimeSpan duration = TimeSpan();
	bool loop = false;
	TimeSpan hold = TimeSpan();
	TimeSpan intro = TimeSpan();
	List<AnimationTrack> tracks = <AnimationTrack>[];
	List<AnimationStep> steps = <AnimationStep>[];
	List<AnimationProblem> problems = <AnimationProblem>[];
	List<AnimationEnding> endings = <AnimationEnding>[];
	int playing = 0;

	DiagramAnimation() {
	}

	DiagramAnimation._copy(DiagramAnimation other) {
		this.duration = other.duration;
		this.loop = other.loop;
		this.hold = other.hold;
		this.intro = other.intro;
		this.tracks = other.tracks;
		this.steps = other.steps;
		this.problems = other.problems;
		this.endings = other.endings;
		this.playing = other.playing;
	}

	DiagramAnimation copy() {
		return DiagramAnimation._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DiagramAnimation && this.duration == other.duration && this.loop == other.loop && this.hold == other.hold && this.intro == other.intro && this.tracks == other.tracks && this.steps == other.steps && this.problems == other.problems && this.endings == other.endings && this.playing == other.playing;
	}

	@override
	int get hashCode => Object.hash(this.duration, this.loop, this.hold, this.intro, this.tracks, this.steps, this.problems, this.endings, this.playing);
}
