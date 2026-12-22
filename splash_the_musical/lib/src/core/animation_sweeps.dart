// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AnimationSweeps {
	static const double PlayheadWidth = 2.0;
	static final TimeSpan Step = TimeSpan.fromMillisecondsLong(1);

	static void lower(AnimationTrack track, SweepGeometry geometry, List<AnimationTrack> tracks, List<MessageOverlay> overlays, String Function(AnimationElement, String) name) {
		List<AnimationKeyframe> keys = <AnimationKeyframe>[];
		List<AnimationKeyframe> t5237_l = track.keyframes;
		int t5238_n = t5237_l.length;
		for (int t5239_i = 0; t5239_i < t5238_n; t5239_i++) {
			AnimationKeyframe key = t5237_l[t5239_i];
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
		List<AnimationElement> t5241_l = track.elements;
		int t5242_n = t5241_l.length;
		for (int t5243_i = 0; t5243_i < t5242_n; t5243_i++) {
			AnimationElement element = t5241_l[t5243_i];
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
		MessageOverlay t5244_new = MessageOverlay(name(owner, "playhead"), owner, 5);
		t5244_new.path = "M${DoubleToString.format(AnimationSweeps.round(x0))},${DoubleToString.format(AnimationSweeps.round(geometry.top))}V${DoubleToString.format(AnimationSweeps.round(geometry.bottom))}";
		t5244_new.width = 2.0;
		t5244_new.token = AnimationToken("", 3);
		MessageOverlay playhead = AnimationSweeps.addListMessageOverlay(overlays, t5244_new);
		if (TimeSpan.greaterThan(keys[0].at, TimeSpan.zero)) {
			AnimationSweeps.addListStringAnimationPropertyList(tracks, playhead.id, 0, <AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(keys[0].at, AnimationSweeps.number(0.0), AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.addition(keys[0].at, AnimationSweeps.Step), AnimationSweeps.number(1.0), AnimationEase.linear)]);
		}
		List<AnimationKeyframe> moves = <AnimationKeyframe>[];
		List<TimeSpan> t5245_l = samples;
		int t5246_n = t5245_l.length;
		for (int t5247_i = 0; t5247_i < t5246_n; t5247_i++) {
			TimeSpan t = t5245_l[t5247_i];
			{
				moves.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(t, AnimationPoint(AnimationSweeps.round(geometry.x(AnimationSweeps.date(keys, t)) - x0), 0.0), AnimationEase.linear));
			}
		}
		AnimationSweeps.addListStringAnimationPropertyList(tracks, playhead.id, 1, moves);
		List<AnimationElement> t5248_l = bars;
		int t5249_n = t5248_l.length;
		for (int t5250_i = 0; t5250_i < t5249_n; t5250_i++) {
			AnimationElement element = t5248_l[t5250_i];
			{
				SweepBar bar = dictionaryGet<String, SweepBar>(geometry.bars, element.id);
				bool reached(double date) => bar.grows ? (date > bar.start) : (date >= bar.start);
				bool whole(double date) => bar.grows ? (date >= bar.end) : reached(date);
				AnimationSweeps.addListStringAnimationElementAnimationPropertyList(tracks, track.target, element, 0, AnimationSweeps.toggles(samples, (TimeSpan t) => whole(AnimationSweeps.date(keys, t))));
				if (bar.grows && (bar.width > 0.0)) {
					double cover = bar.width.ceilToDouble() + 1.0;
					double middle = bar.y + (bar.height / 2.0);
					MessageOverlay t5251_new = MessageOverlay(name(element, "grow"), element, 3);
					t5251_new.path = "M${DoubleToString.format(AnimationSweeps.round(bar.x))},${DoubleToString.format(AnimationSweeps.round(middle))}H${DoubleToString.format(AnimationSweeps.round(bar.x + bar.width))}";
					t5251_new.width = bar.height;
					t5251_new.stroke = bar.fill;
					MessageOverlay growth = AnimationSweeps.addListMessageOverlay(overlays, t5251_new);
					List<AnimationKeyframe> growing = AnimationSweeps.toggles(samples, (TimeSpan t) => reached(AnimationSweeps.date(keys, t)) && (!whole(AnimationSweeps.date(keys, t))));
					AnimationSweeps.addListStringAnimationPropertyList(tracks, growth.id, 0, growing);
					List<AnimationKeyframe> dashes = <AnimationKeyframe>[];
					List<TimeSpan> t5252_l = samples;
					int t5253_n = t5252_l.length;
					for (int t5254_i = 0; t5254_i < t5253_n; t5254_i++) {
						TimeSpan t = t5252_l[t5254_i];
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
		SortedSet<TimeSpan> times = SortedSet<TimeSpan>((TimeSpan t5255_a, TimeSpan t5256_b) => t5255_a.compareTo(t5256_b));
		List<AnimationKeyframe> t5257_l = keys;
		int t5258_n = t5257_l.length;
		for (int t5259_i = 0; t5259_i < t5258_n; t5259_i++) {
			AnimationKeyframe key = t5257_l[t5259_i];
			{
				times.add(key.at);
			}
		}
		List<double> dates = <double>[];
		Set<SweepDate> seen = <SweepDate>{};
		List<SweepBar> t5260_l = bars;
		int t5261_n = t5260_l.length;
		for (int t5262_i = 0; t5262_i < t5261_n; t5262_i++) {
			SweepBar bar = t5260_l[t5262_i];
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
			List<double> t5263_l = dates;
			int t5264_n = t5263_l.length;
			for (int t5265_i = 0; t5265_i < t5264_n; t5265_i++) {
				double date = t5263_l[t5265_i];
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
			(TimeSpan, TimeSpan) t5266_t = before ? (TimeSpan.greaterThan(TimeSpan.subtraction(at, AnimationSweeps.Step), keys[keys.length - 1].at) ? TimeSpan.subtraction(at, AnimationSweeps.Step) : keys[keys.length - 1].at, at) : (TimeSpan.greaterThan(from, keys[keys.length - 1].at) ? from : keys[keys.length - 1].at, TimeSpan.addition(TimeSpan.greaterThan(from, keys[keys.length - 1].at) ? from : keys[keys.length - 1].at, AnimationSweeps.Step));
			TimeSpan old = t5266_t.$1;
			TimeSpan step = t5266_t.$2;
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
		List<AnimationKeyframe> t5267_l = keys;
		int t5268_n = t5267_l.length;
		for (int t5269_i = 0; t5269_i < t5268_n; t5269_i++) {
			AnimationKeyframe key = t5267_l[t5269_i];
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
		AnimationTrack t5270_new = AnimationTrack();
		t5270_new.target = target;
		t5270_new.elements = <AnimationElement>[element];
		t5270_new.property = property;
		t5270_new.keyframes = kept;
		t5270_new.begin = kept[0].at;
		t5270_new.end = kept[kept.length - 1].at;
		tracks.add(t5270_new);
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
