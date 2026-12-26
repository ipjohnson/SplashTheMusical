// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class FocusLowering {
	static const double Dimmed = 0.25;
	static final TimeSpan Fade = TimeSpan.fromMillisecondsLong(250);

	static List<FocusChange> changes(List<(AnimationElement, AnimationStatesTimeline)> lines, AnimationScope? scope, TimeSpan duration) {
		FocusChange litFn(TimeSpan at, AnimationValue Function(AnimationStatesTimeline) value) {
			List<AnimationElement> focused = <AnimationElement>[];
			bool close = false;
			List<(AnimationElement, AnimationStatesTimeline)> t5446_l = lines;
			int t5447_n = t5446_l.length;
			for (int t5448_i = 0; t5448_i < t5447_n; t5448_i++) {
				(AnimationElement, AnimationStatesTimeline) t5449_e = t5446_l[t5448_i];
				AnimationElement element = t5449_e.$1;
				AnimationStatesTimeline line = t5449_e.$2;
				{
					AnimationFocus? focus = null;
					AnimationValue t5450_p;
					if ((focus = ((t5450_p = value(line!)) is AnimationFocus) ? (t5450_p as AnimationFocus?) : null) != null) {
						focused.add(element);
						close |= focus!.close;
					}
				}
			}
			List<AnimationElement> lit = List.of(focused);
			if ((scope != null) && (focused.length > 0)) {
				Set<String> ends = <String>{};
				List<ScopeElement> t5451_l = scope!.elements;
				int t5452_n = t5451_l.length;
				for (int t5453_i = 0; t5453_i < t5452_n; t5453_i++) {
					ScopeElement element = t5451_l[t5453_i];
					{
						if ((ListMembers.findIndex<AnimationElement>(focused, (AnimationElement t5454_e) => t5454_e == element.element) >= 0) && (element.sourceId != null)) {
							ends.add(element.sourceId!);
						}
					}
				}
				List<ScopeElement> t5455_l = scope!.elements;
				int t5456_n = t5455_l.length;
				for (int t5457_i = 0; t5457_i < t5456_n; t5457_i++) {
					ScopeElement element = t5455_l[t5457_i];
					{
						if ((element.from == null) || (element.to == null)) {
							continue;
						}
						if (ListMembers.findIndex<AnimationElement>(focused, (AnimationElement t5458_e) => t5458_e == element.element) >= 0) {
							List<String?> t5459_a = <String?>[element.from!, element.to!];
							int t5460_o = 0;
							int t5461_n = t5459_a.length;
							for (int t5462_i = 0; t5462_i < t5461_n; t5462_i++) {
								String end = t5459_a[t5460_o + t5462_i]!;
								{
									ScopeElement? found = null;
									if (((found = scope!.find(end)) != null) && (!(ListMembers.findIndex<AnimationElement>(lit, (AnimationElement t5464_e) => t5464_e == found!.element) >= 0))) {
										lit.add(found!.element);
									}
								}
							}
						} else if ((ends.contains(element.from!) && ends.contains(element.to!)) && (!(ListMembers.findIndex<AnimationElement>(lit, (AnimationElement t5465_e) => t5465_e == element.element) >= 0))) {
							lit.add(element.element);
						}
					}
				}
			}
			return FocusChange(at, lit, close && (lit.length > 0));
		}
		List<TimeSpan> times = <TimeSpan>[];
		Set<TimeSpan> seen = <TimeSpan>{};
		List<(AnimationElement, AnimationStatesTimeline)> t5466_l = lines;
		int t5467_n = t5466_l.length;
		for (int t5468_i = 0; t5468_i < t5467_n; t5468_i++) {
			(AnimationElement, AnimationStatesTimeline) t5469_e = t5466_l[t5468_i];
			AnimationStatesTimeline line = t5469_e.$2;
			{
				List<(TimeSpan, AnimationValue)> t5470_l = line!.changes;
				int t5471_n = t5470_l.length;
				for (int t5472_i = 0; t5472_i < t5471_n; t5472_i++) {
					(TimeSpan, AnimationValue) t5473_e = t5470_l[t5472_i];
					TimeSpan at = t5473_e.$1;
					{
						if (TimeSpan.lessThan(at, duration) && seen.add(at)) {
							times.add(at);
						}
					}
				}
			}
		}
		times.sort((TimeSpan t5474_a, TimeSpan t5475_b) => t5474_a.compareTo(t5475_b));
		List<FocusChange> changes = <FocusChange>[litFn(TimeSpan.zero, (AnimationStatesTimeline l) => l.initial)];
		List<TimeSpan> t5476_l = times;
		int t5477_n = t5476_l.length;
		for (int t5478_i = 0; t5478_i < t5477_n; t5478_i++) {
			TimeSpan time = t5476_l[t5478_i];
			{
				FocusChange change = litFn(time, (AnimationStatesTimeline l) => l.at(TimeSpan.addition(time, TimeSpan.fromTicks(1))));
				FocusChange last = changes[changes.length - 1];
				if ((change.close != last.close) || (!SetMembers.setEquals<AnimationElement>(Set.of(change.lit), Set.of(last.lit)))) {
					changes.add(change);
				}
			}
		}
		return changes.any((FocusChange c) => c.lit.length > 0) ? changes : (<FocusChange>[]);
	}

	static List<AnimationTrack> dim(List<AnimationTrack> tracks, List<FocusChange> focus, AnimationScope scope, List<StateOverlay> overlays, TimeSpan duration) {
		List<ScopeElement> t5479_l = scope.elements;
		int t5480_n = t5479_l.length;
		for (int t5481_i = 0; t5481_i < t5480_n; t5481_i++) {
			ScopeElement scoped = t5479_l[t5481_i];
			{
				AnimationElement element = scoped.element;
				int t5482_p;
				if ((((t5482_p = element.kind) == 6) || (t5482_p == 7)) || (scope.stateOfFrame(element) != null)) {
					continue;
				}
				List<(TimeSpan, double)>? dims = FocusLowering.factors(focus, element, duration);
				if (dims == null) {
					continue;
				}
				tracks = FocusLowering.merge(tracks, element, dims!);
				List<StateOverlay> t5483_l = overlays;
				int t5484_n = t5483_l.length;
				for (int t5485_i = 0; t5485_i < t5484_n; t5485_i++) {
					StateOverlay overlay = t5483_l[t5485_i];
					{
						if (overlay.onElement && (overlay.owner == element)) {
							tracks = FocusLowering.merge(tracks, AnimationElement.ofStringAnimationElementKind(overlay.id, 5), dims!);
						}
					}
				}
			}
		}
		return tracks;
	}

	static List<AnimationTrack> light(List<AnimationTrack> tracks, List<FocusChange> focus, AnimationScope scope, List<StateOverlay> overlays, TimeSpan duration) {
		List<ScopeElement> t5486_l = scope.regions;
		int t5487_n = t5486_l.length;
		for (int t5488_i = 0; t5488_i < t5487_n; t5488_i++) {
			ScopeElement region = t5486_l[t5488_i];
			{
				AnimationElement element = region.element;
				List<(TimeSpan, double)>? keys = null;
				if ((keys = FocusLowering.keys(focus, (FocusChange c) => (FocusLowering.holds(c.lit, element) ? 1 : 0).toDouble(), duration)) == null) {
					continue;
				}
				StateOverlay overlay = StateOverlay("${element.id}~region", element, 14);
				List<FocusChange> t5490_l = focus;
				int t5491_n = t5490_l.length;
				for (int t5492_i = 0; t5492_i < t5491_n; t5492_i++) {
					FocusChange change = t5490_l[t5492_i];
					{
						overlay.changes.add((change.at, FocusLowering.holds(change.lit, element)));
					}
				}
				overlays.add(overlay);
				List<AnimationKeyframe> frames = <AnimationKeyframe>[];
				List<(TimeSpan, double)> t5493_l = keys!;
				int t5494_n = t5493_l.length;
				for (int t5495_i = 0; t5495_i < t5494_n; t5495_i++) {
					(TimeSpan, double) t5496_e = t5493_l[t5495_i];
					TimeSpan at = t5496_e.$1;
					double factor = t5496_e.$2;
					{
						frames.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(at, AnimationNumber(factor), AnimationEase.linear));
					}
				}
				AnimationTrack t5497_new = AnimationTrack();
				t5497_new.target = overlay.id;
				t5497_new.elements = <AnimationElement>[AnimationElement.ofStringAnimationElementKind(overlay.id, 5)];
				t5497_new.property = 0;
				t5497_new.keyframes = frames;
				t5497_new.begin = frames[0].at;
				t5497_new.end = frames[frames.length - 1].at;
				tracks.add(t5497_new);
			}
		}
		return tracks;
	}

	static List<(TimeSpan, double)>? factors(List<FocusChange> focus, AnimationElement element, TimeSpan duration) {
		List<FocusChange> t5498_l = focus;
		int t5499_n = t5498_l.length;
		for (int t5500_i = 0; t5500_i < t5499_n; t5500_i++) {
			FocusChange change = t5498_l[t5500_i];
			{
				if (FocusLowering.dims(change, element) < 1.0) {
					return FocusLowering.keys(focus, (FocusChange c) => FocusLowering.dims(c, element), duration);
				}
			}
		}
		return null;
	}

	static double dims(FocusChange change, AnimationElement element) {
		return ((change.lit.length > 0) && (!FocusLowering.holds(change.lit, element))) ? 0.25 : 1.0;
	}

	static bool holds(List<AnimationElement> elements, AnimationElement element) {
		for (int i = 0; i < elements.length; i++) {
			if (elements[i] == element) {
				return true;
			}
		}
		return false;
	}

	static List<(TimeSpan, double)>? keys(List<FocusChange> focus, double Function(FocusChange) of, TimeSpan duration) {
		bool never = true;
		List<FocusChange> t5501_l = focus;
		int t5502_n = t5501_l.length;
		for (int t5503_i = 0; t5503_i < t5502_n; t5503_i++) {
			FocusChange change = t5501_l[t5503_i];
			{
				if (of(change) != 0.0) {
					never = false;
					break;
				}
			}
		}
		if (never) {
			return null;
		}
		List<(TimeSpan, double)> keys = <(TimeSpan, double)>[(TimeSpan.zero, of(focus[0]))];
		for (int i = 1; i < focus.length; i++) {
			double before = of(focus[i - 1]);
			double after = of(focus[i]);
			if (before == after) {
				continue;
			}
			TimeSpan at = focus[i].at;
			TimeSpan limit = ((i + 1) < focus.length) ? focus[i + 1].at : duration;
			TimeSpan end = TimeSpan.lessThan(TimeSpan.addition(at, FocusLowering.Fade), limit) ? TimeSpan.addition(at, FocusLowering.Fade) : limit;
			if (TimeSpan.lessThanOrEqual(end, at)) {
				continue;
			}
			if (TimeSpan.lessThan(keys[keys.length - 1].$1, at)) {
				keys.add((at, before));
			}
			keys.add((end, after));
		}
		return keys;
	}

	static List<AnimationTrack> merge(List<AnimationTrack> tracks, AnimationElement element, List<(TimeSpan, double)> dims) {
		return FocusLowering.mergeAll(tracks, <(AnimationElement, List<(TimeSpan, double)>)>[(element, dims)]);
	}

	static List<AnimationTrack> mergeAll(List<AnimationTrack> tracks, List<(AnimationElement, List<(TimeSpan, double)>)> merges) {
		Map<AnimationElement, int> index = <AnimationElement, int>{};
		for (int i = 0; i < merges.length; i++) {
			dictionaryTryAdd(index, merges[i].$1, i);
		}
		List<List<AnimationTrack>?> own = List<List<AnimationTrack>?>.filled(merges.length, null);
		List<AnimationTrack> merged = <AnimationTrack>[];
		List<AnimationTrack> t5504_l = tracks;
		int t5505_n = t5504_l.length;
		for (int t5506_i = 0; t5506_i < t5505_n; t5506_i++) {
			AnimationTrack track = t5504_l[t5506_i];
			{
				if ((track.property != 0) || (track.keyframes.length == 0)) {
					merged.add(track);
					continue;
				}
				List<AnimationElement>? others = null;
				for (int e = 0; e < track.elements.length; e++) {
					AnimationElement element = track.elements[e];
					Int32List slot = Int32List(1);
					if (dictionaryTryGetValue<AnimationElement, int>(index, element, slot, 0)) {
						(own[slot[0]] = own[slot[0]] ?? (<AnimationTrack>[])).add(track);
						if (others == null) {
							others = <AnimationElement>[];
							for (int before = 0; before < e; before++) {
								others!.add(track.elements[before]);
							}
						}
					} else {
						if (others != null) {
							others!.add(element);
						}
					}
				}
				if (others == null) {
					merged.add(track);
				} else if (others!.length > 0) {
					AnimationTrack t5507_new = track.copy();
					t5507_new.elements = others!;
					merged.add(t5507_new);
				}
			}
		}
		for (int i = 0; i < merges.length; i++) {
			(AnimationElement, List<(TimeSpan, double)>) t5508_t = merges[i];
			AnimationElement element = t5508_t.$1;
			List<(TimeSpan, double)>? dims = t5508_t.$2;
			if ((dictionaryGet<AnimationElement, int>(index, element)) != i) {
				continue;
			}
			List<AnimationKeyframe> keys = FocusLowering.mergedKeys(own[i] ?? (<AnimationTrack>[]), dims!);
			AnimationTrack t5509_new = AnimationTrack();
			t5509_new.target = element.id;
			t5509_new.elements = <AnimationElement>[element];
			t5509_new.property = 0;
			t5509_new.keyframes = keys;
			t5509_new.begin = keys[0].at;
			t5509_new.end = keys[keys.length - 1].at;
			merged.add(t5509_new);
		}
		return merged;
	}

	static List<AnimationKeyframe> mergedKeys(List<AnimationTrack> own, List<(TimeSpan, double)> dims) {
		List<TimeSpan> times = <TimeSpan>[];
		Set<TimeSpan> seen = <TimeSpan>{};
		List<AnimationTrack> t5510_l = own;
		int t5511_n = t5510_l.length;
		for (int t5512_i = 0; t5512_i < t5511_n; t5512_i++) {
			AnimationTrack track = t5510_l[t5512_i];
			{
				List<AnimationKeyframe> t5513_l = track.keyframes;
				int t5514_n = t5513_l.length;
				for (int t5515_i = 0; t5515_i < t5514_n; t5515_i++) {
					AnimationKeyframe key = t5513_l[t5515_i];
					{
						if (seen.add(key.at)) {
							times.add(key.at);
						}
					}
				}
			}
		}
		List<(TimeSpan, double)> t5516_l = dims;
		int t5517_n = t5516_l.length;
		for (int t5518_i = 0; t5518_i < t5517_n; t5518_i++) {
			(TimeSpan, double) t5519_e = t5516_l[t5518_i];
			TimeSpan at = t5519_e.$1;
			{
				if (seen.add(at)) {
					times.add(at);
				}
			}
		}
		times.sort((TimeSpan t5520_a, TimeSpan t5521_b) => t5520_a.compareTo(t5521_b));
		List<AnimationKeyframe> keys = <AnimationKeyframe>[];
		for (int i = 0; i < times.length; i++) {
			TimeSpan time = times[i];
			double value = MathClamp.clampDoubleDoubleDouble(FocusLowering.opacity(own, time) * FocusLowering.factor(dims, time), 0.0, 1.0);
			AnimationEase ease = (i == 0) ? AnimationEase.linear : FocusLowering.ease(own, dims, times[i - 1], time);
			keys.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(time, AnimationNumber(value), ease));
		}
		return keys;
	}

	static AnimationEase ease(List<AnimationTrack> own, List<(TimeSpan, double)> dims, TimeSpan from, TimeSpan to) {
		if (FocusLowering.factor(dims, from) != FocusLowering.factor(dims, to)) {
			return AnimationEase.linear;
		}
		List<AnimationTrack> t5522_l = own;
		int t5523_n = t5522_l.length;
		for (int t5524_i = 0; t5524_i < t5523_n; t5524_i++) {
			AnimationTrack track = t5522_l[t5524_i];
			{
				for (int i = 1; i < track.keyframes.length; i++) {
					if ((track.keyframes[i - 1].at == from) && (track.keyframes[i].at == to)) {
						return track.keyframes[i].ease;
					}
				}
			}
		}
		return AnimationEase.linear;
	}

	static double opacity(List<AnimationTrack> own, TimeSpan time) {
		double numberFn(AnimationValue value) {
			AnimationNumber? number = null;
			return ((number = value is AnimationNumber ? value as AnimationNumber : null) != null) ? number!.value : 1.0;
		}
		AnimationTrack? spanning = null;
		AnimationTrack? ended = null;
		AnimationTrack? first = null;
		List<AnimationTrack> t5525_l = own;
		int t5526_n = t5525_l.length;
		for (int t5527_i = 0; t5527_i < t5526_n; t5527_i++) {
			AnimationTrack track = t5525_l[t5527_i];
			{
				if (TimeSpan.lessThanOrEqual(track.begin, time) && TimeSpan.lessThanOrEqual(time, track.end)) {
					spanning = track;
				} else if (TimeSpan.lessThan(track.end, time) && ((ended == null) || TimeSpan.greaterThanOrEqual(track.end, ended!.end))) {
					ended = track;
				}
				if ((first == null) || TimeSpan.lessThan(track.begin, first!.begin)) {
					first = track;
				}
			}
		}
		AnimationTrack? chosen = null;
		if ((chosen = spanning ?? (ended ?? first)) == null) {
			return 1.0;
		}
		List<AnimationKeyframe> keys = chosen!.keyframes;
		if (TimeSpan.lessThanOrEqual(time, keys[0].at)) {
			return numberFn(keys[0].value);
		}
		for (int i = 1; i < keys.length; i++) {
			if (TimeSpan.lessThan(time, keys[i].at)) {
				int length = TimeSpan.subtraction(keys[i].at, keys[i - 1].at).ticks;
				double progress = LayeredDocument.easeAnimationEaseDouble(keys[i].ease, (length == 0) ? 1.0 : ((TimeSpan.subtraction(time, keys[i - 1].at).ticks.toDouble()) / (length.toDouble())));
				return numberFn(keys[i - 1].value) + ((numberFn(keys[i].value) - numberFn(keys[i - 1].value)) * progress);
			}
		}
		return numberFn(keys[keys.length - 1].value);
	}

	static double factor(List<(TimeSpan, double)> dims, TimeSpan time) {
		if (TimeSpan.lessThanOrEqual(time, dims[0].$1)) {
			return dims[0].$2;
		}
		for (int i = 1; i < dims.length; i++) {
			if (TimeSpan.lessThan(time, dims[i].$1)) {
				int length = TimeSpan.subtraction(dims[i].$1, dims[i - 1].$1).ticks;
				return dims[i - 1].$2 + (((dims[i].$2 - dims[i - 1].$2) * (TimeSpan.subtraction(time, dims[i - 1].$1).ticks.toDouble())) / (length.toDouble()));
			}
		}
		return dims[dims.length - 1].$2;
	}
}
