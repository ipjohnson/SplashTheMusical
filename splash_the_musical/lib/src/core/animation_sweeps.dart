// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AnimationSweeps {
	static const double PlayheadWidth = 2.0;
	static final TimeSpan Step = TimeSpan.fromMillisecondsLong(1);

	static void lower(AnimationTrack track, SweepGeometry geometry, List<AnimationTrack> tracks, List<MessageOverlay> overlays, String Function(AnimationElement, String) name) {
		List<AnimationKeyframe> keys = <AnimationKeyframe>[];
		List<AnimationKeyframe> t5262_l = track.keyframes;
		int t5263_n = t5262_l.length;
		for (int t5264_i = 0; t5264_i < t5263_n; t5264_i++) {
			AnimationKeyframe key = t5262_l[t5264_i];
			{
				if (key.value is AnimationDate) {
					keys.add(key);
				}
			}
		}
		if ((keys.length == 0) || (track.elements.length == 0)) {
			return;
		}
		List<AnimationElement> bars = <AnimationElement>[];
		List<SweepBar> shapes = <SweepBar>[];
		List<AnimationElement> t5266_l = track.elements;
		int t5267_n = t5266_l.length;
		for (int t5268_i = 0; t5268_i < t5267_n; t5268_i++) {
			AnimationElement element = t5266_l[t5268_i];
			{
				List<SweepBar?> shape = List<SweepBar?>.filled(1, null);
				if (dictionaryTryGetValue<String, SweepBar>(geometry.bars, element.id, shape, null)) {
					bars.add(element);
					shapes.add(shape[0]!);
				}
			}
		}
		List<TimeSpan> samples = AnimationSweeps.samples(keys, shapes);
		AnimationElement owner = track.elements[0];
		double first = AnimationSweeps.date(keys, keys[0].at);
		double x0 = geometry.x(first);
		MessageOverlay t5269_new = MessageOverlay(name(owner, "playhead"), owner, 5);
		t5269_new.path = "M${DoubleToString.format(AnimationSweeps.round(x0))},${DoubleToString.format(AnimationSweeps.round(geometry.top))}V${DoubleToString.format(AnimationSweeps.round(geometry.bottom))}";
		t5269_new.width = 2.0;
		t5269_new.token = AnimationToken("", 3);
		MessageOverlay playhead = AnimationSweeps.addListMessageOverlay(overlays, t5269_new);
		if (TimeSpan.greaterThan(keys[0].at, TimeSpan.zero)) {
			AnimationSweeps.addListStringAnimationPropertyList(tracks, playhead.id, 0, <AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(keys[0].at, AnimationSweeps.number(0.0), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.addition(keys[0].at, AnimationSweeps.Step), AnimationSweeps.number(1.0), AnimationEase.linear)]);
		}
		List<AnimationKeyframe> moves = <AnimationKeyframe>[];
		List<TimeSpan> t5270_l = samples;
		int t5271_n = t5270_l.length;
		for (int t5272_i = 0; t5272_i < t5271_n; t5272_i++) {
			TimeSpan t = t5270_l[t5272_i];
			{
				moves.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(t, AnimationPoint(AnimationSweeps.round(geometry.x(AnimationSweeps.date(keys, t)) - x0), 0.0), AnimationEase.linear));
			}
		}
		AnimationSweeps.addListStringAnimationPropertyList(tracks, playhead.id, 1, moves);
		List<AnimationElement> t5273_l = bars;
		int t5274_n = t5273_l.length;
		for (int t5275_i = 0; t5275_i < t5274_n; t5275_i++) {
			AnimationElement element = t5273_l[t5275_i];
			{
				SweepBar bar = dictionaryGet<String, SweepBar>(geometry.bars, element.id);
				bool reached(double date) => bar.grows ? (date > bar.start) : (date >= bar.start);
				bool whole(double date) => bar.grows ? (date >= bar.end) : reached(date);
				AnimationSweeps.addListStringAnimationElementAnimationPropertyList(tracks, track.target, element, 0, AnimationSweeps.toggles(samples, (TimeSpan t) => whole(AnimationSweeps.date(keys, t))));
				if (bar.grows && (bar.width > 0.0)) {
					double cover = bar.width.ceilToDouble() + 1.0;
					double middle = bar.y + (bar.height / 2.0);
					MessageOverlay t5276_new = MessageOverlay(name(element, "grow"), element, 3);
					t5276_new.path = "M${DoubleToString.format(AnimationSweeps.round(bar.x))},${DoubleToString.format(AnimationSweeps.round(middle))}H${DoubleToString.format(AnimationSweeps.round(bar.x + bar.width))}";
					t5276_new.width = bar.height;
					t5276_new.stroke = bar.fill;
					MessageOverlay growth = AnimationSweeps.addListMessageOverlay(overlays, t5276_new);
					List<AnimationKeyframe> growing = AnimationSweeps.toggles(samples, (TimeSpan t) => reached(AnimationSweeps.date(keys, t)) && (!whole(AnimationSweeps.date(keys, t))));
					AnimationSweeps.addListStringAnimationPropertyList(tracks, growth.id, 0, growing);
					List<AnimationKeyframe> dashes = <AnimationKeyframe>[];
					List<TimeSpan> t5277_l = samples;
					int t5278_n = t5277_l.length;
					for (int t5279_i = 0; t5279_i < t5278_n; t5279_i++) {
						TimeSpan t = t5277_l[t5279_i];
						{
							dashes.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(t, AnimationDash(<double>[cover, cover], AnimationSweeps.round(cover - (AnimationSweeps.grown(bar, AnimationSweeps.date(keys, t)) * bar.width))), AnimationEase.linear));
						}
					}
					AnimationSweeps.addListStringAnimationPropertyList(tracks, growth.id, 6, dashes);
				}
				MessageOverlay named = AnimationSweeps.addListMessageOverlay(overlays, MessageOverlay(name(element, "name"), element, 4));
				AnimationSweeps.addListStringAnimationPropertyList(tracks, named.id, 0, AnimationSweeps.toggles(samples, (TimeSpan t) => reached(AnimationSweeps.date(keys, t)) && (!whole(AnimationSweeps.date(keys, t)))));
			}
		}
	}

	static double grown(SweepBar bar, double date) {
		return (bar.end > bar.start) ? MathClamp.clampDoubleDoubleDouble((date - bar.start) / (bar.end - bar.start), 0.0, 1.0) : (((date >= bar.start) ? 1 : 0).toDouble());
	}

	static List<TimeSpan> samples(List<AnimationKeyframe> keys, List<SweepBar> bars) {
		SortedSet<TimeSpan> times = SortedSet<TimeSpan>((TimeSpan t5280_a, TimeSpan t5281_b) => t5280_a.compareTo(t5281_b));
		List<AnimationKeyframe> t5282_l = keys;
		int t5283_n = t5282_l.length;
		for (int t5284_i = 0; t5284_i < t5283_n; t5284_i++) {
			AnimationKeyframe key = t5282_l[t5284_i];
			{
				times.add(key.at);
			}
		}
		List<double> dates = <double>[];
		Set<SweepDate> seen = <SweepDate>{};
		List<SweepBar> t5285_l = bars;
		int t5286_n = t5285_l.length;
		for (int t5287_i = 0; t5287_i < t5286_n; t5287_i++) {
			SweepBar bar = t5285_l[t5287_i];
			{
				if (seen.add(SweepDate.ofDouble(bar.start))) {
					dates.add(bar.start);
				}
				if (seen.add(SweepDate.ofDouble(bar.end))) {
					dates.add(bar.end);
				}
			}
		}
		for (int i = 1; i < keys.length; i++) {
			AnimationKeyframe from = keys[i - 1];
			AnimationKeyframe to = keys[i];
			double d0 = (from.value as AnimationDate).time;
			double d1 = (to.value as AnimationDate).time;
			TimeSpan span = TimeSpan.subtraction(to.at, from.at);
			if (TimeSpan.lessThanOrEqual(span, TimeSpan.zero) || (d0 == d1)) {
				continue;
			}
			if (!(to.ease == AnimationEase.linear)) {
				for (int k = 1; k < 16; k++) {
					times.add(TimeSpan.addition(from.at, AnimationSweeps.scale(span, (k.toDouble()) / 16.0)));
				}
			}
			List<double> t5288_l = dates;
			int t5289_n = t5288_l.length;
			for (int t5290_i = 0; t5290_i < t5289_n; t5290_i++) {
				double date = t5288_l[t5290_i];
				{
					double share = (date - d0) / (d1 - d0);
					if ((share > 0.0) && (share < 1.0)) {
						times.add(TimeSpan.addition(from.at, AnimationSweeps.scale(span, AnimationSweeps.until(to.ease, share))));
					}
				}
			}
		}
		return <TimeSpan>[...times.items];
	}

	static double date(List<AnimationKeyframe> keys, TimeSpan at) {
		if (TimeSpan.lessThanOrEqual(at, keys[0].at)) {
			return (keys[0].value as AnimationDate).time;
		}
		for (int i = 1; i < keys.length; i++) {
			if (TimeSpan.lessThanOrEqual(at, keys[i].at)) {
				AnimationKeyframe from = keys[i - 1];
				AnimationKeyframe to = keys[i];
				double d0 = (from.value as AnimationDate).time;
				double d1 = (to.value as AnimationDate).time;
				double x = (TimeSpan.subtraction(at, from.at).ticks.toDouble()) / (TimeSpan.subtraction(to.at, from.at).ticks.toDouble());
				return d0 + ((d1 - d0) * LayeredDocument.easeAnimationEaseDouble(to.ease, x));
			}
		}
		return (keys[keys.length - 1].value as AnimationDate).time;
	}

	static double until(AnimationEase ease, double share) {
		double low = 0.0;
		double high = 1.0;
		for (int i = 0; i < 48; i++) {
			double middle = (low + high) / 2.0;
			if (LayeredDocument.easeAnimationEaseDouble(ease, middle) < share) {
				low = middle;
			} else {
				high = middle;
			}
		}
		return high;
	}

	static List<AnimationKeyframe> toggles(List<TimeSpan> samples, bool Function(TimeSpan) shown) {
		List<AnimationKeyframe> keys = <AnimationKeyframe>[];
		bool was = shown(samples[0]);
		void change(TimeSpan at, bool before, TimeSpan from) {
			bool now = shown(at);
			if (now == was) {
				return;
			}
			(TimeSpan, TimeSpan) t5291_t = before ? (TimeSpan.greaterThan(TimeSpan.subtraction(at, AnimationSweeps.Step), keys[keys.length - 1].at) ? TimeSpan.subtraction(at, AnimationSweeps.Step) : keys[keys.length - 1].at, at) : (TimeSpan.greaterThan(from, keys[keys.length - 1].at) ? from : keys[keys.length - 1].at, TimeSpan.addition(TimeSpan.greaterThan(from, keys[keys.length - 1].at) ? from : keys[keys.length - 1].at, AnimationSweeps.Step));
			TimeSpan old = t5291_t.$1;
			TimeSpan step = t5291_t.$2;
			if (TimeSpan.greaterThan(old, keys[keys.length - 1].at)) {
				keys.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(old, AnimationSweeps.number((was ? 1 : 0).toDouble()), AnimationEase.linear));
			}
			keys.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.greaterThan(step, old) ? step : TimeSpan.addition(old, AnimationSweeps.Step), AnimationSweeps.number((now ? 1 : 0).toDouble()), AnimationEase.linear));
			was = now;
		}
		keys.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.zero, AnimationSweeps.number((was ? 1 : 0).toDouble()), AnimationEase.linear));
		for (int i = 0; i < samples.length; i++) {
			change(samples[i], true, TimeSpan());
			if (((i + 1) < samples.length) && TimeSpan.greaterThan(TimeSpan.subtraction(samples[i + 1], samples[i]), TimeSpan.addition(AnimationSweeps.Step, AnimationSweeps.Step))) {
				change(TimeSpan.addition(samples[i], TimeSpan.division(TimeSpan.subtraction(samples[i + 1], samples[i]), 2.0)), false, samples[i]);
			}
		}
		return keys;
	}

	static MessageOverlay addListMessageOverlay(List<MessageOverlay> overlays, MessageOverlay overlay) {
		overlays.add(overlay);
		return overlay;
	}

	static void addListStringAnimationPropertyList(List<AnimationTrack> tracks, String id, int property, List<AnimationKeyframe> keys) {
		AnimationSweeps.addListStringAnimationElementAnimationPropertyList(tracks, id, AnimationElement.ofStringAnimationElementKind(id, 5), property, keys);
	}

	static void addListStringAnimationElementAnimationPropertyList(List<AnimationTrack> tracks, String target, AnimationElement element, int property, List<AnimationKeyframe> keys) {
		List<AnimationKeyframe> kept = <AnimationKeyframe>[];
		List<AnimationKeyframe> t5292_l = keys;
		int t5293_n = t5292_l.length;
		for (int t5294_i = 0; t5294_i < t5293_n; t5294_i++) {
			AnimationKeyframe key = t5292_l[t5294_i];
			{
				if ((kept.length > 0) && TimeSpan.lessThanOrEqual(key.at, kept[kept.length - 1].at)) {
					AnimationKeyframe merged = kept[kept.length - 1].copy();
					merged.value = key.value;
					kept[kept.length - 1] = merged;
					continue;
				}
				if (((kept.length >= 2) && (kept[kept.length - 1].value == key.value)) && (kept[kept.length - 2].value == key.value)) {
					kept[kept.length - 1] = key;
					continue;
				}
				kept.add(key);
			}
		}
		if (kept.length == 0) {
			return;
		}
		AnimationTrack t5295_new = AnimationTrack();
		t5295_new.target = target;
		t5295_new.elements = <AnimationElement>[element];
		t5295_new.property = property;
		t5295_new.keyframes = kept;
		t5295_new.begin = kept[0].at;
		t5295_new.end = kept[kept.length - 1].at;
		tracks.add(t5295_new);
	}

	static TimeSpan scale(TimeSpan time, double factor) {
		return TimeSpan.fromTicks(MathRound.roundDouble((time.ticks.toDouble()) * factor).toInt());
	}

	static double round(double value) {
		return MathRound.roundDoubleInt(value, 3);
	}

	static AnimationNumber number(double value) {
		return AnimationNumber(value);
	}
}
