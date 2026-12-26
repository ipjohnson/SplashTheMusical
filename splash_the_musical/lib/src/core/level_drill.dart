// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelDrill {
	static const String Prefix = "level:";
	late final LevelTree tree;

	LevelDrill(LevelTree tree) {
		if (tree == null) {
			throw ArgumentError("ArgumentNullException: tree");
		}
		this.tree = tree;
	}

	static String idOf(LevelTrail trail) {
		if (trail == null) {
			throw ArgumentError("ArgumentNullException: trail");
		}
		return "level:${trail.focus()}";
	}

	LevelTrail? resolve(String focus, List<String?> why) {
		return LevelTrail.tryResolve(this.tree, focus, why);
	}

	LevelTrail? trailOf(String id) {
		return id.startsWith("level:") ? LevelTrail.tryResolve(this.tree, id.substring("level:".length), List<String?>.filled(1, null)) : null;
	}

	static ScopeElement elementOf(LevelTrail trail) {
		String id = LevelDrill.idOf(trail);
		return ScopeElement(AnimationElement.ofStringAnimationElementKind(id, 1), id, trail.level.title, null, null, <String>[]);
	}

	List<ScopeElement> elements(DiagramAnimation animation) {
		if (animation == null) {
			throw ArgumentError("ArgumentNullException: animation");
		}
		List<ScopeElement> elements = <ScopeElement>[];
		Set<String> seen = <String>{};
		List<AnimationTrack> t19085_l = animation.tracks;
		int t19086_n = t19085_l.length;
		for (int t19087_i = 0; t19087_i < t19086_n; t19087_i++) {
			AnimationTrack track = t19085_l[t19087_i];
			{
				List<AnimationElement> t19088_l = track.elements;
				int t19089_n = t19088_l.length;
				for (int t19090_i = 0; t19090_i < t19089_n; t19090_i++) {
					AnimationElement element = t19088_l[t19090_i];
					{
						LevelTrail? trail = null;
						if (seen.add(element.id) && ((trail = this.trailOf(element.id)) != null)) {
							elements.add(LevelDrill.elementOf(trail!));
						}
					}
				}
			}
		}
		return elements;
	}

	(List<LevelTrail>, int) shown(DiagramAnimation animation) {
		if (animation == null) {
			throw ArgumentError("ArgumentNullException: animation");
		}
		List<LevelTrail> shown = <LevelTrail>[LevelTrail.top(this.tree)];
		List<String> ids = <String>[LevelDrill.idOf(shown[0])];
		int final_ = 0;
		TimeSpan? latest = null;
		List<AnimationTrack> t19092_l = animation.tracks;
		int t19093_n = t19092_l.length;
		for (int t19094_i = 0; t19094_i < t19093_n; t19094_i++) {
			AnimationTrack track = t19092_l[t19094_i];
			{
				if (((track.property != 0) || (track.elements.length != 1)) || (track.keyframes.length == 0)) {
					continue;
				}
				String id = track.elements[0].id;
				int index = ids.indexOf(id);
				if (index < 0) {
					LevelTrail? trail = null;
					if ((trail = this.trailOf(id)) == null) {
						continue;
					}
					index = shown.length;
					shown.add(trail!);
					ids.add(id);
				}
				AnimationKeyframe last = track.keyframes[track.keyframes.length - 1];
				AnimationValue t19096_p;
				if (((latest == null) || TimeSpan.greaterThanOrEqual(last.at, latest!)) && (((t19096_p = last.value) is AnimationNumber) && ((t19096_p as AnimationNumber).value > 0.5))) {
					int t19098_d = index;
					TimeSpan t19099_d = last.at;
					final_ = t19098_d;
					latest = t19099_d;
				}
			}
		}
		return (shown, final_);
	}
}
