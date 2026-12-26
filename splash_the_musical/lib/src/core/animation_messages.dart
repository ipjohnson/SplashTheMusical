// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationMessages {
	static const double KeySpacing = 6.0;
	static const int MaxKeys = 64;
	static const double StreamSpeed = 60.0;
	static const double StreamToken = 4.0;
	static const double Fall = 10.0;
	static final TimeSpan Step = TimeSpan.fromMillisecondsLong(1);
	late final Map<String, List<MessageOverlay>> _byOwner;
	late final DiagramAnimation lowered;
	late final List<MessageOverlay> overlays;
	double below = 0.0;

	AnimationMessages(DiagramAnimation lowered, List<MessageOverlay> overlays, double below) {
		this.lowered = lowered;
		this.overlays = overlays;
		this.below = below;
		this._byOwner = <String, List<MessageOverlay>>{};
		List<MessageOverlay> t3199_l = overlays;
		int t3200_n = t3199_l.length;
		for (int t3201_i = 0; t3201_i < t3200_n; t3201_i++) {
			MessageOverlay overlay = t3199_l[t3201_i];
			{
				List<List<MessageOverlay>?> list = List<List<MessageOverlay>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<MessageOverlay>>(this._byOwner, overlay.owner.id, list, null))) {
					this._byOwner[overlay.owner.id] = list[0] = <MessageOverlay>[];
				}
				list[0]!.add(overlay);
			}
		}
	}

	List<MessageOverlay> of(String ownerId) {
		List<List<MessageOverlay>?> list = List<List<MessageOverlay>?>.filled(1, null);
		return (dictionaryTryGetValue<String, List<MessageOverlay>>(this._byOwner, ownerId, list, null)) ? list[0]! : (<MessageOverlay>[]);
	}

	static bool lowers(AnimationTravel travel) {
		return ((((travel.token != null) || (travel.becomes != null)) || (travel.ends != 0)) || (travel.stream != null)) || (travel.link != null);
	}

	static bool hasMessages(DiagramAnimation animation) {
		if (animation == null) {
			throw ArgumentError("ArgumentNullException: animation");
		}
		List<AnimationTrack> t3202_l = animation.tracks;
		int t3203_n = t3202_l.length;
		for (int t3204_i = 0; t3204_i < t3203_n; t3204_i++) {
			AnimationTrack track = t3202_l[t3204_i];
			{
				AnimationTravel? travel = null;
				int t3206_p = 0;
				if ((((travel = track.travel) != null) && AnimationMessages.lowers(travel!)) || ((((t3206_p = track.property) == 20) || (t3206_p == 21)) || (t3206_p == 22))) {
					return true;
				}
			}
		}
		return false;
	}

	static AnimationMessages lower(DiagramAnimation animation, AnimationTarget Function(AnimationElement) targets, SweepGeometry? sweep, BoardGeometry? board, Map<String, BarGeometry>? bars) {
		if (animation == null) {
			throw ArgumentError("ArgumentNullException: animation");
		}
		if (targets == null) {
			throw ArgumentError("ArgumentNullException: targets");
		}
		List<AnimationTrack> tracks = <AnimationTrack>[];
		List<MessageOverlay> overlays = <MessageOverlay>[];
		Map<String, int> counters = <String, int>{};
		String name(AnimationElement owner, String kind) {
			String key = "${owner.id}~${kind}";
			int number = dictionaryGetValueOrDefault<String, int>(counters, key, 0);
			counters[key] = number + 1;
			return "${key}-${number.toString()}";
		}
		List<AnimationTrack> moves = <AnimationTrack>[];
		List<AnimationTrack> t3207_l = animation.tracks;
		int t3208_n = t3207_l.length;
		for (int t3209_i = 0; t3209_i < t3208_n; t3209_i++) {
			AnimationTrack track = t3207_l[t3209_i];
			{
				if (track.property == 21) {
					moves.add(track);
				}
			}
		}
		List<AnimationTrack> t3210_l = animation.tracks;
		int t3211_n = t3210_l.length;
		for (int t3212_i = 0; t3212_i < t3211_n; t3212_i++) {
			AnimationTrack track = t3210_l[t3212_i];
			{
				if (track.property == 21) {
					continue;
				}
				if (track.property == 20) {
					if (sweep != null) {
						AnimationSweeps.lower(track, sweep!, tracks, overlays, (AnimationElement t3213_v, String t3214_v) => name(t3213_v, t3214_v));
					}
					continue;
				}
				if (track.property == 22) {
					if (bars != null) {
						AnimationBars.lower(track, bars!, tracks, overlays, (AnimationElement t3215_v, String t3216_v) => name(t3215_v, t3216_v));
					}
					continue;
				}
				AnimationTravel? travel = null;
				if (((travel = track.travel) == null) || (!AnimationMessages.lowers(travel!))) {
					tracks.add(track);
					continue;
				}
				List<AnimationElement> t3218_l = track.elements;
				int t3219_n = t3218_l.length;
				for (int t3220_i = 0; t3220_i < t3219_n; t3220_i++) {
					AnimationElement element = t3218_l[t3220_i];
					{
						AnimationTarget target = targets(element);
						String? path = null;
						PathSampler? sampler = null;
						if ((!(((path = target.path) != null) && (path!.length > 0))) || (!(((sampler = PathSampler.read(path!)) != null) && (sampler!.totalLength > 0.0)))) {
							continue;
						}
						(AnimationMessagesTravel(track, travel!, element, target, path!, sampler!, animation.duration, tracks, overlays, (AnimationElement t3225_v, String t3226_v) => name(t3225_v, t3226_v))).lower();
					}
				}
			}
		}
		double below = ((moves.length > 0) && (board != null)) ? AnimationMoves.lower(moves, board!, tracks, overlays, (AnimationElement t3227_v, String t3228_v) => name(t3227_v, t3228_v)) : 0.0;
		DiagramAnimation t3229_new = animation.copy();
		t3229_new.tracks = tracks;
		return AnimationMessages(t3229_new, overlays, below);
	}

	static bool holds(List<AnimationElement> elements, AnimationElement element) {
		for (int i = 0; i < elements.length; i++) {
			if (elements[i] == element) {
				return true;
			}
		}
		return false;
	}
}
