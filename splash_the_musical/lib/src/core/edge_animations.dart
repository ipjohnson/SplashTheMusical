// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class EdgeAnimations {
	late List<EdgeFlow> flows;
	late List<EdgeStep> steps;
	late TimeSpan stepDuration;
	int stepCount = 0;

	EdgeAnimations(List<EdgeFlow> Flows, List<EdgeStep> Steps, TimeSpan StepDuration, int StepCount) {
		this.flows = Flows;
		this.steps = Steps;
		this.stepDuration = StepDuration;
		this.stepCount = StepCount;
	}

	EdgeAnimations._copy(EdgeAnimations other) {
		this.flows = other.flows;
		this.steps = other.steps;
		this.stepDuration = other.stepDuration;
		this.stepCount = other.stepCount;
	}

	EdgeAnimations copy() {
		return EdgeAnimations._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is EdgeAnimations && this.flows == other.flows && this.steps == other.steps && this.stepDuration == other.stepDuration && this.stepCount == other.stepCount;
	}

	@override
	int get hashCode => Object.hash(this.flows, this.steps, this.stepDuration, this.stepCount);

	DiagramAnimation? with_(DiagramAnimation? block, AnimationScope scope, ResourceLimits limits, List<String?> dropped) {
		if (scope == null) {
			throw ArgumentError("ArgumentNullException: scope");
		}
		if (limits == null) {
			throw ArgumentError("ArgumentNullException: limits");
		}
		dropped[0] = null;
		Map<String, ScopeElement> edges = <String, ScopeElement>{};
		List<ScopeElement> t5408_l = scope.elements;
		int t5409_n = t5408_l.length;
		for (int t5410_i = 0; t5410_i < t5409_n; t5410_i++) {
			ScopeElement element = t5408_l[t5410_i];
			{
				if (element.element.kind == 2) {
					dictionaryTryAdd(edges, element.element.id, element);
				}
			}
		}
		List<EdgeFlow> flows = <EdgeFlow>[];
		List<EdgeFlow> t5411_l = this.flows;
		int t5412_n = t5411_l.length;
		for (int t5413_i = 0; t5413_i < t5412_n; t5413_i++) {
			EdgeFlow flow = t5411_l[t5413_i];
			{
				if (edges.containsKey(flow.edge)) {
					flows.add(flow);
				}
			}
		}
		List<(EdgeStep, int)> ordered = <(EdgeStep, int)>[];
		List<EdgeStep> t5414_l = this.steps;
		int t5415_n = t5414_l.length;
		for (int t5416_i = 0; t5416_i < t5415_n; t5416_i++) {
			EdgeStep step = t5414_l[t5416_i];
			{
				if (edges.containsKey(step.edge)) {
					ordered.add((step, ordered.length));
				}
			}
		}
		ordered.sort(((EdgeStep, int) a, (EdgeStep, int) b) => (a.$1.step != b.$1.step) ? a.$1.step.compareTo(b.$1.step) : a.$2.compareTo(b.$2));
		List<EdgeStep> steps = <EdgeStep>[];
		List<(EdgeStep, int)> t5417_l = ordered;
		int t5418_n = t5417_l.length;
		for (int t5419_i = 0; t5419_i < t5418_n; t5419_i++) {
			(EdgeStep, int) t5420_e = t5417_l[t5419_i];
			EdgeStep step = t5420_e.$1;
			{
				steps.add(step!);
			}
		}
		if ((flows.length == 0) && (steps.length == 0)) {
			return block;
		}
		DiagramAnimation? own = ((block != null) && (block!.duration.ticks > 0)) ? block! : null;
		double stepCycle = (steps.length == 0) ? 0.0 : (this.stepDuration.totalSeconds * (this.stepCount.toDouble()));
		double seconds = (own != null) ? math.max(own!.duration.totalSeconds, stepCycle) : ((steps.length > 0) ? stepCycle : EdgeAnimations.longestPeriod(flows));
		int trackCount = (flows.length + steps.length) + ((own == null) ? 0 : own!.tracks.length);
		int keyframes = (2 * flows.length) + ((own == null) ? math.max(this.stepCount, 1) : 1);
		if (trackCount > limits.maxAnimationTracks) {
			dropped[0] = "The edge animations make ${trackCount} tracks, more than ResourceLimits.MaxAnimationTracks, ${limits.maxAnimationTracks}, so the animated render leaves them out.";
			return block;
		}
		if (keyframes > (limits.maxAnimationKeyframes)) {
			dropped[0] = "The edge animations make ${keyframes} keyframes and steps, more than ResourceLimits.MaxAnimationKeyframes, ${limits.maxAnimationKeyframes}, so the animated render leaves them out.";
			return block;
		}
		if (((!seconds.isFinite) || (seconds > limits.maxAnimationDuration.totalSeconds)) || (seconds >= TimeSpan.maxValue.totalSeconds)) {
			dropped[0] = "The edge animations last ${DoubleFormat.places(seconds, 3)}s, longer than ResourceLimits.MaxAnimationDuration, ${AnimationGrammar.seconds(limits.maxAnimationDuration)}, so the animated render leaves them out.";
			return block;
		}
		TimeSpan cycle = TimeSpan.fromSecondsDouble(seconds);
		List<AnimationTrack> tracks = <AnimationTrack>[];
		List<EdgeFlow> t5421_l = flows;
		int t5422_n = t5421_l.length;
		for (int t5423_i = 0; t5423_i < t5422_n; t5423_i++) {
			EdgeFlow flow = t5421_l[t5423_i];
			{
				tracks.add(EdgeAnimations.flowTrack(flow, dictionaryGet<String, ScopeElement>(edges, flow.edge), scope, cycle));
			}
		}
		List<EdgeStep> t5424_l = steps;
		int t5425_n = t5424_l.length;
		for (int t5426_i = 0; t5426_i < t5425_n; t5426_i++) {
			EdgeStep step = t5424_l[t5426_i];
			{
				(TimeSpan, TimeSpan) t5427_t = this.stepSpan(step.step);
				TimeSpan begin = t5427_t.$1;
				TimeSpan end = t5427_t.$2;
				ScopeElement element = dictionaryGet<String, ScopeElement>(edges, step.edge);
				AnimationTrack t5428_new = AnimationTrack();
				t5428_new.target = scope.nameOf(element);
				t5428_new.elements = <AnimationElement>[element.element];
				t5428_new.property = 7;
				t5428_new.travel = AnimationTravel(begin, TimeSpan.subtraction(end, begin), AnimationEase.linear, AnimationDot.default_, AnimationHighlight(4.0, 0.6, end));
				t5428_new.begin = begin;
				t5428_new.end = end;
				tracks.add(t5428_new);
			}
		}
		if (own != null) {
			List<AnimationTrack> kept = <AnimationTrack>[];
			List<AnimationTrack> t5429_l = tracks;
			int t5430_n = t5429_l.length;
			for (int t5431_i = 0; t5431_i < t5430_n; t5431_i++) {
				AnimationTrack track = t5429_l[t5431_i];
				{
					if (!EdgeAnimations.overridden(own!, track)) {
						kept.add(track);
					}
				}
			}
			List<AnimationStep> ownSteps = own!.steps;
			if (TimeSpan.greaterThan(cycle, own!.duration)) {
				ownSteps = <AnimationStep>[...ownSteps, AnimationStep(own!.duration, cycle, EdgeAnimations.stepLabel(ownSteps.length + 1), null, null)];
			}
			DiagramAnimation t5432_new = own!.copy();
			t5432_new.duration = cycle;
			t5432_new.tracks = <AnimationTrack>[...own!.tracks, ...kept];
			t5432_new.steps = ownSteps;
			return t5432_new;
		}
		List<AnimationStep> played = <AnimationStep>[];
		if (steps.length == 0) {
			played.add(AnimationStep(TimeSpan.zero, cycle, EdgeAnimations.stepLabel(1), null, null));
		} else {
			int next = 0;
			for (int number = 1; number <= this.stepCount; number++) {
				(TimeSpan, TimeSpan) t5433_t = this.stepSpan(number);
				TimeSpan begin = t5433_t.$1;
				TimeSpan end = t5433_t.$2;
				while ((next < steps.length) && ((steps[next].step) < number)) {
					next++;
				}
				ScopeElement t5434_p;
				played.add((((next < steps.length) && ((steps[next].step) == number)) && ((identical(t5434_p = dictionaryGet<String, ScopeElement>(edges, steps[next].edge), t5434_p)) || true)) ? (AnimationStep(begin, end, EdgeAnimations.travelLabel(t5434_p, scope), t5434_p.from, t5434_p.to)) : (AnimationStep(begin, end, EdgeAnimations.stepLabel(number), null, null)));
			}
		}
		DiagramAnimation t5435_new = DiagramAnimation();
		t5435_new.duration = cycle;
		t5435_new.loop = true;
		t5435_new.hold = TimeSpan.zero;
		t5435_new.intro = TimeSpan.zero;
		t5435_new.tracks = tracks;
		t5435_new.steps = played;
		t5435_new.problems = (block == null) ? (<AnimationProblem>[]) : block!.problems;
		return t5435_new;
	}

	(TimeSpan, TimeSpan) stepSpan(int number) {
		return (TimeSpan.fromSecondsDouble(this.stepDuration.totalSeconds * ((number - 1).toDouble())), TimeSpan.fromSecondsDouble(this.stepDuration.totalSeconds * (number.toDouble())));
	}

	static double longestPeriod(List<EdgeFlow> flows) {
		double longest = flows[0].period.totalSeconds;
		for (int i = 1; i < flows.length; i++) {
			if (flows[i].period.totalSeconds > longest) {
				longest = flows[i].period.totalSeconds;
			}
		}
		return longest;
	}

	static bool overridden(DiagramAnimation own, AnimationTrack track) {
		List<AnimationTrack> t5436_l = own.tracks;
		int t5437_n = t5436_l.length;
		for (int t5438_i = 0; t5438_i < t5437_n; t5438_i++) {
			AnimationTrack ownTrack = t5436_l[t5438_i];
			{
				if (ownTrack.property != track.property) {
					continue;
				}
				List<AnimationElement> t5439_l = ownTrack.elements;
				int t5440_n = t5439_l.length;
				for (int t5441_i = 0; t5441_i < t5440_n; t5441_i++) {
					AnimationElement element = t5439_l[t5441_i];
					{
						if (element == track.elements[0]) {
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	static AnimationTrack flowTrack(EdgeFlow flow, ScopeElement element, AnimationScope scope, TimeSpan cycle) {
		List<double> pattern = ((flow.pattern.length.remainder(2)) == 1) ? (<double>[...flow.pattern, ...flow.pattern]) : flow.pattern;
		double period = 0.0;
		List<double> t5442_l = pattern;
		int t5443_n = t5442_l.length;
		for (int t5444_i = 0; t5444_i < t5443_n; t5444_i++) {
			double length = t5442_l[t5444_i];
			{
				period += length;
			}
		}
		double patterns = math.max(1.0, MathRound.roundDouble((flow.speed.abs() * cycle.totalSeconds) / period));
		double end = flow.offset - (((flow.speed.sign.toInt().toDouble()) * patterns) * period);
		AnimationTrack t5445_new = AnimationTrack();
		t5445_new.target = scope.nameOf(element);
		t5445_new.elements = <AnimationElement>[element.element];
		t5445_new.property = 6;
		t5445_new.keyframes = <AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.zero, AnimationDash(pattern, flow.offset), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(cycle, AnimationDash(pattern, end), AnimationEase.linear)];
		t5445_new.begin = TimeSpan.zero;
		t5445_new.end = cycle;
		return t5445_new;
	}

	static String travelLabel(ScopeElement edge, AnimationScope scope) {
		String node(String? id) => (id == null) ? "" : scope.labelOf(id!);
		if (!CharIsWhiteSpace.isNullOrWhiteSpace(edge.label)) {
			return edge.label;
		}
		return "${node(edge.from)} \u2192 ${node(edge.to)}";
	}

	static String stepLabel(int number) {
		return "Step ${number.toString()}";
	}
}
