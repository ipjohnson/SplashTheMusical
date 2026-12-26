// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AnimationFollowers {
	static const double Nudge = 4.0;

	static DiagramAnimation lower(DiagramAnimation animation, List<ScopeFollower> followers, (double, double) toward) {
		if (animation == null) {
			throw ArgumentError("ArgumentNullException: animation");
		}
		if (followers == null) {
			throw ArgumentError("ArgumentNullException: followers");
		}
		if (followers.length == 0) {
			return animation;
		}
		List<AnimationTrack> tracks = <AnimationTrack>[];
		bool added = false;
		List<AnimationTrack> t3130_l = animation.tracks;
		int t3131_n = t3130_l.length;
		for (int t3132_i = 0; t3132_i < t3131_n; t3132_i++) {
			AnimationTrack track = t3130_l[t3132_i];
			{
				tracks.add(track);
				int t3133_p;
				if (!(((t3133_p = track.property) == 0) || (t3133_p == 1))) {
					continue;
				}
				List<AnimationElement> elements = <AnimationElement>[];
				List<AnimationElement> t3134_l = track.elements;
				int t3135_n = t3134_l.length;
				for (int t3136_i = 0; t3136_i < t3135_n; t3136_i++) {
					AnimationElement element = t3134_l[t3136_i];
					{
						List<ScopeFollower> t3137_l = followers;
						int t3138_n = t3137_l.length;
						for (int t3139_i = 0; t3139_i < t3138_n; t3139_i++) {
							ScopeFollower follower = t3137_l[t3139_i];
							{
								if (follower.leader.element == element) {
									elements.add(follower.element);
								}
							}
						}
					}
				}
				if (elements.length == 0) {
					continue;
				}
				List<AnimationKeyframe> keyframes = track.keyframes;
				if (track.property == 1) {
					List<AnimationKeyframe?> nudged = List<AnimationKeyframe?>.filled(keyframes.length, null);
					for (int i = 0; i < keyframes.length; i++) {
						AnimationKeyframe t3140_new = keyframes[i].copy();
						t3140_new.value = AnimationFollowers.nudged(keyframes[i].value, toward);
						nudged[i] = t3140_new;
					}
					keyframes = nudged.cast<AnimationKeyframe>();
				}
				AnimationTrack t3141_new = track.copy();
				t3141_new.id = null;
				t3141_new.target = (elements.length == 1) ? elements[0].id : track.target;
				t3141_new.elements = elements;
				t3141_new.reversed = <AnimationElement>[];
				t3141_new.keyframes = keyframes;
				tracks.add(t3141_new);
				added = true;
			}
		}
		DiagramAnimation t3142_c;
		if (added) {
			DiagramAnimation t3143_new = animation.copy();
			t3143_new.tracks = tracks;
			t3142_c = t3143_new;
		} else {
			t3142_c = animation;
		}
		return t3142_c;
	}

	static AnimationValue nudged(AnimationValue value, (double, double) toward) {
		AnimationPoint? point = null;
		if ((point = value is AnimationPoint ? value as AnimationPoint : null) == null) {
			return value;
		}
		double moved = math.sqrt((point!.x * point!.x) + (point!.y * point!.y));
		double nudge = MathRound.roundDoubleInt(4.0 * math.min(moved / 10.0, 1.0), 3);
		return AnimationPoint(MathRound.roundDoubleInt(toward.$1 * nudge, 3) + 0.0, MathRound.roundDoubleInt(toward.$2 * nudge, 3) + 0.0);
	}
}
