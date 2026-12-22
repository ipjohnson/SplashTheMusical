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
		List<AnimationTrack> t3129_l = animation.tracks;
		int t3130_n = t3129_l.length;
		for (int t3131_i = 0; t3131_i < t3130_n; t3131_i++) {
			AnimationTrack track = t3129_l[t3131_i];
			{
				tracks.add(track);
				int t3132_p;
				if (!(((t3132_p = track.property) == 0) || (t3132_p == 1))) {
					continue;
				}
				List<AnimationElement> elements = <AnimationElement>[];
				List<AnimationElement> t3133_l = track.elements;
				int t3134_n = t3133_l.length;
				for (int t3135_i = 0; t3135_i < t3134_n; t3135_i++) {
					AnimationElement element = t3133_l[t3135_i];
					{
						List<ScopeFollower> t3136_l = followers;
						int t3137_n = t3136_l.length;
						for (int t3138_i = 0; t3138_i < t3137_n; t3138_i++) {
							ScopeFollower follower = t3136_l[t3138_i];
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
						AnimationKeyframe t3139_new = keyframes[i].copy();
						t3139_new.value = AnimationFollowers.nudged(keyframes[i].value, toward);
						nudged[i] = t3139_new;
					}
					keyframes = nudged.cast<AnimationKeyframe>();
				}
				AnimationTrack t3140_new = track.copy();
				t3140_new.id = null;
				t3140_new.target = (elements.length == 1) ? elements[0].id : track.target;
				t3140_new.elements = elements;
				t3140_new.reversed = <AnimationElement>[];
				t3140_new.keyframes = keyframes;
				tracks.add(t3140_new);
				added = true;
			}
		}
		DiagramAnimation t3141_c;
		if (added) {
			DiagramAnimation t3142_new = animation.copy();
			t3142_new.tracks = tracks;
			t3141_c = t3142_new;
		} else {
			t3141_c = animation;
		}
		return t3141_c;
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
