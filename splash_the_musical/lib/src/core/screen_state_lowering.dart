// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ScreenStateLowering {

	static DiagramAnimation lower(DiagramAnimation animation, AnimationScope scope, List<StateOverlay>? overlays) {
		if (animation == null) {
			throw ArgumentError("ArgumentNullException: animation");
		}
		if (scope == null) {
			throw ArgumentError("ArgumentNullException: scope");
		}
		if (scope.states.length == 0) {
			return animation;
		}
		List<(AnimationElement, List<(TimeSpan, double)>)> merges = <(AnimationElement, List<(TimeSpan, double)>)>[];
		List<AnimationTrack> t5801_l = animation.tracks;
		int t5802_n = t5801_l.length;
		for (int t5803_i = 0; t5803_i < t5802_n; t5803_i++) {
			AnimationTrack track = t5801_l[t5803_i];
			{
				ScreenState? state = null;
				if (((track.property != 0) || (track.elements.length != 1)) || ((state = scope.stateOfFrame(track.elements[0])) == null)) {
					continue;
				}
				List<(TimeSpan, double)> factor = <(TimeSpan, double)>[];
				List<AnimationKeyframe> t5805_l = track.keyframes;
				int t5806_n = t5805_l.length;
				for (int t5807_i = 0; t5807_i < t5806_n; t5807_i++) {
					AnimationKeyframe key = t5805_l[t5807_i];
					{
						AnimationNumber? number = null;
						AnimationValue t5808_p;
						factor.add((key.at, ((number = ((t5808_p = key.value) is AnimationNumber) ? (t5808_p as AnimationNumber?) : null) != null) ? number!.value : 1.0));
					}
				}
				if (factor.length == 0) {
					continue;
				}
				Set<AnimationElement> boxes = <AnimationElement>{};
				List<ScopeElement> t5809_l = state!.scope.elements;
				int t5810_n = t5809_l.length;
				for (int t5811_i = 0; t5811_i < t5810_n; t5811_i++) {
					ScopeElement element = t5809_l[t5811_i];
					{
						boxes.add(element.element);
						merges.add((element.element, factor));
					}
				}
				List<StateOverlay> t5812_l = overlays ?? (<StateOverlay>[]);
				int t5813_n = t5812_l.length;
				for (int t5814_i = 0; t5814_i < t5813_n; t5814_i++) {
					StateOverlay overlay = t5812_l[t5814_i];
					{
						if (boxes.contains(overlay.owner)) {
							merges.add((AnimationElement.ofStringAnimationElementKind(overlay.id, 5), factor));
						}
					}
				}
			}
		}
		DiagramAnimation t5815_c;
		if (merges.length == 0) {
			t5815_c = animation;
		} else {
			DiagramAnimation t5816_new = animation.copy();
			t5816_new.tracks = FocusLowering.mergeAll(<AnimationTrack>[...animation.tracks], merges);
			t5815_c = t5816_new;
		}
		return t5815_c;
	}

	static (List<ScreenState>, ScreenState?) shown(DiagramAnimation animation, AnimationScope scope) {
		if (animation == null) {
			throw ArgumentError("ArgumentNullException: animation");
		}
		if (scope == null) {
			throw ArgumentError("ArgumentNullException: scope");
		}
		List<ScreenState> shown = <ScreenState>[];
		if (scope.states.length == 0) {
			return (shown, null);
		}
		ScreenState final_ = scope.states[0];
		TimeSpan? latest = null;
		Set<ScreenState> faded = <ScreenState>{};
		List<AnimationTrack> t5817_l = animation.tracks;
		int t5818_n = t5817_l.length;
		for (int t5819_i = 0; t5819_i < t5818_n; t5819_i++) {
			AnimationTrack track = t5817_l[t5819_i];
			{
				ScreenState? state = null;
				if ((((track.property != 0) || (track.elements.length != 1)) || ((state = scope.stateOfFrame(track.elements[0])) == null)) || (track.keyframes.length == 0)) {
					continue;
				}
				faded.add(state!);
				AnimationKeyframe last = track.keyframes[track.keyframes.length - 1];
				AnimationValue t5821_p;
				if (((latest == null) || TimeSpan.greaterThanOrEqual(last.at, latest!)) && (((t5821_p = last.value) is AnimationNumber) && ((t5821_p as AnimationNumber).value > 0.5))) {
					ScreenState t5823_d = state!;
					TimeSpan t5824_d = last.at;
					final_ = t5823_d;
					latest = t5824_d;
				}
			}
		}
		List<ScreenState> t5825_l = scope.states;
		int t5826_n = t5825_l.length;
		for (int t5827_i = 0; t5827_i < t5826_n; t5827_i++) {
			ScreenState state = t5825_l[t5827_i];
			{
				if ((state == scope.states[0]) || faded.contains(state)) {
					shown.add(state);
				}
			}
		}
		return (shown, final_);
	}
}
