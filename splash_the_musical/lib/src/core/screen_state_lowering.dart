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
		List<AnimationTrack> t5773_l = animation.tracks;
		int t5774_n = t5773_l.length;
		for (int t5775_i = 0; t5775_i < t5774_n; t5775_i++) {
			AnimationTrack track = t5773_l[t5775_i];
			{
				ScreenState? state = null;
				if (((track.property != 0) || (track.elements.length != 1)) || ((state = scope.stateOfFrame(track.elements[0])) == null)) {
					continue;
				}
				List<(TimeSpan, double)> factor = <(TimeSpan, double)>[];
				List<AnimationKeyframe> t5777_l = track.keyframes;
				int t5778_n = t5777_l.length;
				for (int t5779_i = 0; t5779_i < t5778_n; t5779_i++) {
					AnimationKeyframe key = t5777_l[t5779_i];
					{
						AnimationNumber? number = null;
						AnimationValue t5780_p;
						factor.add((key.at, ((number = ((t5780_p = key.value) is AnimationNumber) ? (t5780_p as AnimationNumber?) : null) != null) ? number!.value : 1.0));
					}
				}
				if (factor.length == 0) {
					continue;
				}
				Set<AnimationElement> boxes = <AnimationElement>{};
				List<ScopeElement> t5781_l = state!.scope.elements;
				int t5782_n = t5781_l.length;
				for (int t5783_i = 0; t5783_i < t5782_n; t5783_i++) {
					ScopeElement element = t5781_l[t5783_i];
					{
						boxes.add(element.element);
						merges.add((element.element, factor));
					}
				}
				List<StateOverlay> t5784_l = overlays ?? (<StateOverlay>[]);
				int t5785_n = t5784_l.length;
				for (int t5786_i = 0; t5786_i < t5785_n; t5786_i++) {
					StateOverlay overlay = t5784_l[t5786_i];
					{
						if (boxes.contains(overlay.owner)) {
							merges.add((AnimationElement.ofStringAnimationElementKind(overlay.id, 5), factor));
						}
					}
				}
			}
		}
		DiagramAnimation t5787_c;
		if (merges.length == 0) {
			t5787_c = animation;
		} else {
			DiagramAnimation t5788_new = animation.copy();
			t5788_new.tracks = FocusLowering.mergeAll(<AnimationTrack>[...animation.tracks], merges);
			t5787_c = t5788_new;
		}
		return t5787_c;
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
		List<AnimationTrack> t5789_l = animation.tracks;
		int t5790_n = t5789_l.length;
		for (int t5791_i = 0; t5791_i < t5790_n; t5791_i++) {
			AnimationTrack track = t5789_l[t5791_i];
			{
				ScreenState? state = null;
				if ((((track.property != 0) || (track.elements.length != 1)) || ((state = scope.stateOfFrame(track.elements[0])) == null)) || (track.keyframes.length == 0)) {
					continue;
				}
				faded.add(state!);
				AnimationKeyframe last = track.keyframes[track.keyframes.length - 1];
				AnimationValue t5793_p;
				if (((latest == null) || TimeSpan.greaterThanOrEqual(last.at, latest!)) && (((t5793_p = last.value) is AnimationNumber) && ((t5793_p as AnimationNumber).value > 0.5))) {
					ScreenState t5795_d = state!;
					TimeSpan t5796_d = last.at;
					final_ = t5795_d;
					latest = t5796_d;
				}
			}
		}
		List<ScreenState> t5797_l = scope.states;
		int t5798_n = t5797_l.length;
		for (int t5799_i = 0; t5799_i < t5798_n; t5799_i++) {
			ScreenState state = t5797_l[t5799_i];
			{
				if ((state == scope.states[0]) || faded.contains(state)) {
					shown.add(state);
				}
			}
		}
		return (shown, final_);
	}
}
