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
		List<MessageOverlay> t3198_l = overlays;
		int t3199_n = t3198_l.length;
		for (int t3200_i = 0; t3200_i < t3199_n; t3200_i++) {
			MessageOverlay overlay = t3198_l[t3200_i];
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
		List<AnimationTrack> t3201_l = animation.tracks;
		int t3202_n = t3201_l.length;
		for (int t3203_i = 0; t3203_i < t3202_n; t3203_i++) {
			AnimationTrack track = t3201_l[t3203_i];
			{
				AnimationTravel? travel = null;
				int t3205_p = 0;
				if ((((travel = track.travel) != null) && AnimationMessages.lowers(travel!)) || ((((t3205_p = track.property) == 20) || (t3205_p == 21)) || (t3205_p == 22))) {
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
		List<AnimationTrack> t3206_l = animation.tracks;
		int t3207_n = t3206_l.length;
		for (int t3208_i = 0; t3208_i < t3207_n; t3208_i++) {
			AnimationTrack track = t3206_l[t3208_i];
			{
				if (track.property == 21) {
					moves.add(track);
				}
			}
		}
		List<AnimationTrack> t3209_l = animation.tracks;
		int t3210_n = t3209_l.length;
		for (int t3211_i = 0; t3211_i < t3210_n; t3211_i++) {
			AnimationTrack track = t3209_l[t3211_i];
			{
				if (track.property == 21) {
					continue;
				}
				if (track.property == 20) {
					if (sweep != null) {
						AnimationSweeps.lower(track, sweep!, tracks, overlays, (AnimationElement t3212_v, String t3213_v) => name(t3212_v, t3213_v));
					}
					continue;
				}
				if (track.property == 22) {
					if (bars != null) {
						AnimationBars.lower(track, bars!, tracks, overlays, (AnimationElement t3214_v, String t3215_v) => name(t3214_v, t3215_v));
					}
					continue;
				}
				AnimationTravel? travel = null;
				if (((travel = track.travel) == null) || (!AnimationMessages.lowers(travel!))) {
					tracks.add(track);
					continue;
				}
				List<AnimationElement> t3217_l = track.elements;
				int t3218_n = t3217_l.length;
				for (int t3219_i = 0; t3219_i < t3218_n; t3219_i++) {
					AnimationElement element = t3217_l[t3219_i];
					{
						AnimationTarget target = targets(element);
						String? path = null;
						PathSampler? sampler = null;
						if ((!(((path = target.path) != null) && (path!.length > 0))) || (!(((sampler = PathSampler.read(path!)) != null) && (sampler!.totalLength > 0.0)))) {
							continue;
						}
						(AnimationMessagesTravel(track, travel!, element, target, path!, sampler!, animation.duration, tracks, overlays, (AnimationElement t3224_v, String t3225_v) => name(t3224_v, t3225_v))).lower();
					}
				}
			}
		}
		double below = ((moves.length > 0) && (board != null)) ? AnimationMoves.lower(moves, board!, tracks, overlays, (AnimationElement t3226_v, String t3227_v) => name(t3226_v, t3227_v)) : 0.0;
		DiagramAnimation t3228_new = animation.copy();
		t3228_new.tracks = tracks;
		return AnimationMessages(t3228_new, overlays, below);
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
