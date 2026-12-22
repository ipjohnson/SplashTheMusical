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
			List<(AnimationElement, AnimationStatesTimeline)> t5421_l = lines;
			int t5422_n = t5421_l.length;
			for (int t5423_i = 0; t5423_i < t5422_n; t5423_i++) {
				(AnimationElement, AnimationStatesTimeline) t5424_e = t5421_l[t5423_i];
				AnimationElement element = t5424_e.$1;
				AnimationStatesTimeline line = t5424_e.$2;
				{
					AnimationFocus? focus = null;
					AnimationValue t5425_p;
					if ((focus = ((t5425_p = value(line!)) is AnimationFocus) ? (t5425_p as AnimationFocus?) : null) != null) {
						focused.add(element);
						close |= focus!.close;
					}
				}
			}
			List<AnimationElement> lit = List.of(focused);
			if ((scope != null) && (focused.length > 0)) {
				Set<String> ends = <String>{};
				List<ScopeElement> t5426_l = scope!.elements;
				int t5427_n = t5426_l.length;
				for (int t5428_i = 0; t5428_i < t5427_n; t5428_i++) {
					ScopeElement element = t5426_l[t5428_i];
					{
						if ((ListMembers.findIndex<AnimationElement>(focused, (AnimationElement t5429_e) => t5429_e == element.element) >= 0) && (element.sourceId != null)) {
							ends.add(element.sourceId!);
						}
					}
				}
				List<ScopeElement> t5430_l = scope!.elements;
				int t5431_n = t5430_l.length;
				for (int t5432_i = 0; t5432_i < t5431_n; t5432_i++) {
					ScopeElement element = t5430_l[t5432_i];
					{
						if ((element.from == null) || (element.to == null)) {
							continue;
						}
						if (ListMembers.findIndex<AnimationElement>(focused, (AnimationElement t5433_e) => t5433_e == element.element) >= 0) {
							List<String?> t5434_a = <String?>[element.from!, element.to!];
							int t5435_o = 0;
							int t5436_n = t5434_a.length;
							for (int t5437_i = 0; t5437_i < t5436_n; t5437_i++) {
								String end = t5434_a[t5435_o + t5437_i]!;
								{
									ScopeElement? found = null;
									if (((found = scope!.find(end)) != null) && (!(ListMembers.findIndex<AnimationElement>(lit, (AnimationElement t5439_e) => t5439_e == found!.element) >= 0))) {
										lit.add(found!.element);
									}
								}
							}
						} else if ((ends.contains(element.from!) && ends.contains(element.to!)) && (!(ListMembers.findIndex<AnimationElement>(lit, (AnimationElement t5440_e) => t5440_e == element.element) >= 0))) {
							lit.add(element.element);
						}
					}
				}
			}
			return FocusChange(at, lit, close && (lit.length > 0));
		}
		List<TimeSpan> times = <TimeSpan>[];
		Set<TimeSpan> seen = <TimeSpan>{};
		List<(AnimationElement, AnimationStatesTimeline)> t5441_l = lines;
		int t5442_n = t5441_l.length;
		for (int t5443_i = 0; t5443_i < t5442_n; t5443_i++) {
			(AnimationElement, AnimationStatesTimeline) t5444_e = t5441_l[t5443_i];
			AnimationStatesTimeline line = t5444_e.$2;
			{
				List<(TimeSpan, AnimationValue)> t5445_l = line!.changes;
				int t5446_n = t5445_l.length;
				for (int t5447_i = 0; t5447_i < t5446_n; t5447_i++) {
					(TimeSpan, AnimationValue) t5448_e = t5445_l[t5447_i];
					TimeSpan at = t5448_e.$1;
					{
						if (TimeSpan.lessThan(at, duration) && seen.add(at)) {
							times.add(at);
						}
					}
				}
			}
		}
		times.sort((TimeSpan t5449_a, TimeSpan t5450_b) => t5449_a.compareTo(t5450_b));
		List<FocusChange> changes = <FocusChange>[litFn(TimeSpan.zero, (AnimationStatesTimeline l) => l.initial)];
		List<TimeSpan> t5451_l = times;
		int t5452_n = t5451_l.length;
		for (int t5453_i = 0; t5453_i < t5452_n; t5453_i++) {
			TimeSpan time = t5451_l[t5453_i];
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
		List<ScopeElement> t5454_l = scope.elements;
		int t5455_n = t5454_l.length;
		for (int t5456_i = 0; t5456_i < t5455_n; t5456_i++) {
			ScopeElement scoped = t5454_l[t5456_i];
			{
				AnimationElement element = scoped.element;
				int t5457_p;
				if ((((t5457_p = element.kind) == 6) || (t5457_p == 7)) || (scope.stateOfFrame(element) != null)) {
					continue;
				}
				List<(TimeSpan, double)>? dims = FocusLowering.factors(focus, element, duration);
				if (dims == null) {
					continue;
				}
				tracks = FocusLowering.merge(tracks, element, dims!);
				List<StateOverlay> t5458_l = overlays;
				int t5459_n = t5458_l.length;
				for (int t5460_i = 0; t5460_i < t5459_n; t5460_i++) {
					StateOverlay overlay = t5458_l[t5460_i];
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
		List<ScopeElement> t5461_l = scope.regions;
		int t5462_n = t5461_l.length;
		for (int t5463_i = 0; t5463_i < t5462_n; t5463_i++) {
			ScopeElement region = t5461_l[t5463_i];
			{
				AnimationElement element = region.element;
				List<(TimeSpan, double)>? keys = null;
				if ((keys = FocusLowering.keys(focus, (FocusChange c) => (FocusLowering.holds(c.lit, element) ? 1 : 0).toDouble(), duration)) == null) {
					continue;
				}
				StateOverlay overlay = StateOverlay("${element.id}~region", element, 14);
				List<FocusChange> t5465_l = focus;
				int t5466_n = t5465_l.length;
				for (int t5467_i = 0; t5467_i < t5466_n; t5467_i++) {
					FocusChange change = t5465_l[t5467_i];
					{
						overlay.changes.add((change.at, FocusLowering.holds(change.lit, element)));
					}
				}
				overlays.add(overlay);
				List<AnimationKeyframe> frames = <AnimationKeyframe>[];
				List<(TimeSpan, double)> t5468_l = keys!;
				int t5469_n = t5468_l.length;
				for (int t5470_i = 0; t5470_i < t5469_n; t5470_i++) {
					(TimeSpan, double) t5471_e = t5468_l[t5470_i];
					TimeSpan at = t5471_e.$1;
					double factor = t5471_e.$2;
					{
						frames.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(at, AnimationNumber(factor), AnimationEase.linear));
					}
				}
				AnimationTrack t5472_new = AnimationTrack();
				t5472_new.target = overlay.id;
				t5472_new.elements = <AnimationElement>[AnimationElement.ofStringAnimationElementKind(overlay.id, 5)];
				t5472_new.property = 0;
				t5472_new.keyframes = frames;
				t5472_new.begin = frames[0].at;
				t5472_new.end = frames[frames.length - 1].at;
				tracks.add(t5472_new);
			}
		}
		return tracks;
	}

	static List<(TimeSpan, double)>? factors(List<FocusChange> focus, AnimationElement element, TimeSpan duration) {
		List<FocusChange> t5473_l = focus;
		int t5474_n = t5473_l.length;
		for (int t5475_i = 0; t5475_i < t5474_n; t5475_i++) {
			FocusChange change = t5473_l[t5475_i];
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
		List<FocusChange> t5476_l = focus;
		int t5477_n = t5476_l.length;
		for (int t5478_i = 0; t5478_i < t5477_n; t5478_i++) {
			FocusChange change = t5476_l[t5478_i];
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
		List<AnimationTrack> t5479_l = tracks;
		int t5480_n = t5479_l.length;
		for (int t5481_i = 0; t5481_i < t5480_n; t5481_i++) {
			AnimationTrack track = t5479_l[t5481_i];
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
					AnimationTrack t5482_new = track.copy();
					t5482_new.elements = others!;
					merged.add(t5482_new);
				}
			}
		}
		for (int i = 0; i < merges.length; i++) {
			(AnimationElement, List<(TimeSpan, double)>) t5483_t = merges[i];
			AnimationElement element = t5483_t.$1;
			List<(TimeSpan, double)>? dims = t5483_t.$2;
			if ((dictionaryGet<AnimationElement, int>(index, element)) != i) {
				continue;
			}
			List<AnimationKeyframe> keys = FocusLowering.mergedKeys(own[i] ?? (<AnimationTrack>[]), dims!);
			AnimationTrack t5484_new = AnimationTrack();
			t5484_new.target = element.id;
			t5484_new.elements = <AnimationElement>[element];
			t5484_new.property = 0;
			t5484_new.keyframes = keys;
			t5484_new.begin = keys[0].at;
			t5484_new.end = keys[keys.length - 1].at;
			merged.add(t5484_new);
		}
		return merged;
	}

	static List<AnimationKeyframe> mergedKeys(List<AnimationTrack> own, List<(TimeSpan, double)> dims) {
		List<TimeSpan> times = <TimeSpan>[];
		Set<TimeSpan> seen = <TimeSpan>{};
		List<AnimationTrack> t5485_l = own;
		int t5486_n = t5485_l.length;
		for (int t5487_i = 0; t5487_i < t5486_n; t5487_i++) {
			AnimationTrack track = t5485_l[t5487_i];
			{
				List<AnimationKeyframe> t5488_l = track.keyframes;
				int t5489_n = t5488_l.length;
				for (int t5490_i = 0; t5490_i < t5489_n; t5490_i++) {
					AnimationKeyframe key = t5488_l[t5490_i];
					{
						if (seen.add(key.at)) {
							times.add(key.at);
						}
					}
				}
			}
		}
		List<(TimeSpan, double)> t5491_l = dims;
		int t5492_n = t5491_l.length;
		for (int t5493_i = 0; t5493_i < t5492_n; t5493_i++) {
			(TimeSpan, double) t5494_e = t5491_l[t5493_i];
			TimeSpan at = t5494_e.$1;
			{
				if (seen.add(at)) {
					times.add(at);
				}
			}
		}
		times.sort((TimeSpan t5495_a, TimeSpan t5496_b) => t5495_a.compareTo(t5496_b));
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
		List<AnimationTrack> t5497_l = own;
		int t5498_n = t5497_l.length;
		for (int t5499_i = 0; t5499_i < t5498_n; t5499_i++) {
			AnimationTrack track = t5497_l[t5499_i];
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
		List<AnimationTrack> t5500_l = own;
		int t5501_n = t5500_l.length;
		for (int t5502_i = 0; t5502_i < t5501_n; t5502_i++) {
			AnimationTrack track = t5500_l[t5502_i];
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
