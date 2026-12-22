// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class PlayerTimeline {
	double duration = 0.0;
	bool autoplay = false;
	bool loop = false;
	double hold = 0.0;
	double intro = 0.0;
	late final List<PlayerStep> steps;
	late final List<PlayerEnding> endings;
	int ending = 0;

	PlayerTimeline(double duration, bool autoplay, bool loop, double hold, double intro, List<PlayerStep> steps, List<PlayerEnding> endings, int ending) {
		if ((!(duration > 0.0)) || duration.isInfinite) {
			throw ArgumentError("ArgumentException");
		}
		if (steps.length == 0) {
			throw ArgumentError("ArgumentException: A timeline has at least one step.");
		}
		List<PlayerStep?> copy = List<PlayerStep?>.filled(steps.length, null);
		for (int i = 0; i < copy.length; i++) {
			PlayerStep step = steps[i];
			if (((!(step.end >= step.begin)) || (step.end > (duration + 0.0001))) || ((i > 0) && (step.begin < (copy[i - 1]!.end - 0.0001)))) {
				throw ArgumentError("ArgumentException");
			}
			copy[i] = step;
		}
		List<PlayerEnding?> endingCopy = List<PlayerEnding?>.filled(endings.length, null);
		for (int i = 0; i < endingCopy.length; i++) {
			endingCopy[i] = endings[i];
		}
		this.duration = duration;
		this.autoplay = autoplay;
		this.loop = loop;
		this.hold = ((hold > 0.0) && (!hold.isInfinite)) ? hold : 0.0;
		this.intro = ((intro > 0.0) && (intro < duration)) ? intro : 0.0;
		this.steps = copy.cast<PlayerStep>();
		this.endings = endingCopy.cast<PlayerEnding>();
		this.ending = ((ending >= 0) && (ending < endingCopy.length)) ? ending : (-1);
	}

	static PlayerTimeline fromAnimation(AnimatedSvg animated, bool autoplay) {
		DiagramAnimation model = animated.animation;
		List<PlayerStep?> steps = List<PlayerStep?>.filled(model.steps.length, null);
		for (int i = 0; i < steps.length; i++) {
			steps[i] = PlayerStep(model.steps[i].begin.totalSeconds, model.steps[i].end.totalSeconds);
		}
		List<PlayerEnding?> endings = List<PlayerEnding?>.filled(animated.endings.length, null);
		int ending = -1;
		for (int i = 0; i < endings.length; i++) {
			AnimatedEnding each = animated.endings[i];
			endings[i] = PlayerEnding(each.name, each.begin.totalSeconds);
			if (identical(each.svg, animated)) {
				ending = i;
			}
		}
		return PlayerTimeline(model.duration.totalSeconds, autoplay, model.loop, model.hold.totalSeconds, model.intro.totalSeconds, steps.cast<PlayerStep>(), endings.cast<PlayerEnding>(), ending);
	}

	int stepAt(double time) {
		for (int i = 0; i < this.steps.length; i++) {
			if (time <= (this.steps[i].end + 0.0001)) {
				return i;
			}
		}
		return this.steps.length - 1;
	}
}
