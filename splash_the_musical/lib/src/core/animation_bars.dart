// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AnimationBars {
	static final TimeSpan Step = TimeSpan.fromMillisecondsLong(1);

	static void lower(AnimationTrack track, Map<String, BarGeometry> bars, List<AnimationTrack> tracks, List<MessageOverlay> overlays, String Function(AnimationElement, String) name) {
		List<AnimationKeyframe> keys = <AnimationKeyframe>[];
		List<AnimationKeyframe> t3099_l = track.keyframes;
		int t3100_n = t3099_l.length;
		for (int t3101_i = 0; t3101_i < t3100_n; t3101_i++) {
			AnimationKeyframe key = t3099_l[t3101_i];
			{
				if (key.value is AnimationNumber) {
					keys.add(key);
				}
			}
		}
		if (keys.length == 0) {
			return;
		}
		List<TimeSpan> times = <TimeSpan>[];
		Set<TimeSpan> seen = <TimeSpan>{};
		List<AnimationKeyframe> t3103_l = keys;
		int t3104_n = t3103_l.length;
		for (int t3105_i = 0; t3105_i < t3104_n; t3105_i++) {
			AnimationKeyframe key = t3103_l[t3105_i];
			{
				if (seen.add(key.at)) {
					times.add(key.at);
				}
			}
		}
		List<(TimeSpan, double?)> spans = <(TimeSpan, double?)>[];
		if (TimeSpan.greaterThan(times[0], TimeSpan.zero)) {
			spans.add((TimeSpan.zero, AnimationBars.value(keys[0])));
		}
		for (int i = 0; i < times.length; i++) {
			double last = AnimationBars.value(AnimationBars.lastAt(keys, times[i]));
			bool holds = ((i + 1) == times.length) || (AnimationBars.value(AnimationBars.firstAt(keys, times[i + 1])) == last);
			spans.add((times[i], holds ? last : null));
		}
		List<AnimationElement> t3106_l = track.elements;
		int t3107_n = t3106_l.length;
		for (int t3108_i = 0; t3108_i < t3107_n; t3108_i++) {
			AnimationElement element = t3106_l[t3108_i];
			{
				List<BarGeometry?> bar = List<BarGeometry?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, BarGeometry>(bars, element.id, bar, null))) {
					continue;
				}
				double reach = (bar[0]!.far - bar[0]!.base_).abs();
				double cover = reach.ceilToDouble() + 1.0;
				String path = bar[0]!.horizontal ? "M${DoubleToString.format(AnimationBars.round(bar[0]!.base_))},${DoubleToString.format(AnimationBars.round(bar[0]!.middle))}H${DoubleToString.format(AnimationBars.round(bar[0]!.far))}" : "M${DoubleToString.format(AnimationBars.round(bar[0]!.middle))},${DoubleToString.format(AnimationBars.round(bar[0]!.base_))}V${DoubleToString.format(AnimationBars.round(bar[0]!.far))}";
				MessageOverlay t3109_new = MessageOverlay(name(element, "grow"), element, 3);
				t3109_new.path = path;
				t3109_new.width = bar[0]!.thickness;
				t3109_new.stroke = bar[0]!.fill;
				MessageOverlay growth = AnimationBars.addListMessageOverlay(overlays, t3109_new);
				AnimationBars.addListStringAnimationElementAnimationPropertyList(tracks, element.id, element, 0, AnimationBars.toggles(spans, (double? held) => (held != null) && (held! == bar[0]!.value)));
				AnimationBars.addListStringAnimationElementAnimationPropertyList(tracks, growth.id, AnimationBars.overlay(growth.id), 0, AnimationBars.toggles(spans, (double? held) => (!(held != null)) || (held! != bar[0]!.value)));
				List<AnimationKeyframe> dashes = <AnimationKeyframe>[];
				List<AnimationKeyframe> t3110_l = keys;
				int t3111_n = t3110_l.length;
				for (int t3112_i = 0; t3112_i < t3111_n; t3112_i++) {
					AnimationKeyframe key = t3110_l[t3112_i];
					{
						dashes.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(key.at, AnimationDash(<double>[cover, cover], AnimationBars.round(cover - bar[0]!.length(AnimationBars.value(key)))), key.ease));
					}
				}
				AnimationBars.addListStringAnimationElementAnimationPropertyList(tracks, growth.id, AnimationBars.overlay(growth.id), 6, dashes);
				List<double> values = <double>[];
				List<(TimeSpan, double?)> t3113_l = spans;
				int t3114_n = t3113_l.length;
				for (int t3115_i = 0; t3115_i < t3114_n; t3115_i++) {
					(TimeSpan, double?) t3116_e = t3113_l[t3115_i];
					double? held = t3116_e.$2;
					{
						if (((held != null) && (held! != bar[0]!.value)) && (!(ListMembers.indexOfDouble(values, held!) >= 0))) {
							values.add(held!);
						}
					}
				}
				List<double> t3117_l = values;
				int t3118_n = t3117_l.length;
				for (int t3119_i = 0; t3119_i < t3118_n; t3119_i++) {
					double value = t3117_l[t3119_i];
					{
						double length = bar[0]!.length(value);
						MessageOverlay t3120_new = MessageOverlay(name(element, "value"), element, 7);
						t3120_new.token = AnimationToken(JsNumber.toString_(value), null);
						t3120_new.start = bar[0]!.horizontal ? (AnimationBars.round(bar[0]!.base_ + length), AnimationBars.round(bar[0]!.middle)) : (AnimationBars.round(bar[0]!.middle), AnimationBars.round(bar[0]!.base_ - length));
						t3120_new.beside = bar[0]!.horizontal;
						MessageOverlay pill = AnimationBars.addListMessageOverlay(overlays, t3120_new);
						AnimationBars.addListStringAnimationElementAnimationPropertyList(tracks, pill.id, AnimationBars.overlay(pill.id), 0, AnimationBars.toggles(spans, (double? held) => (held != null) && (held! == value)));
					}
				}
			}
		}
	}

	static double value(AnimationKeyframe key) {
		return (key.value as AnimationNumber).value;
	}

	static AnimationKeyframe firstAt(List<AnimationKeyframe> keys, TimeSpan at) {
		List<AnimationKeyframe> t3121_l = keys;
		int t3122_n = t3121_l.length;
		for (int t3123_i = 0; t3123_i < t3122_n; t3123_i++) {
			AnimationKeyframe key = t3121_l[t3123_i];
			{
				if (key.at == at) {
					return key;
				}
			}
		}
		throw StateError("No key is at the time.");
	}

	static AnimationKeyframe lastAt(List<AnimationKeyframe> keys, TimeSpan at) {
		for (int i = keys.length - 1; i >= 0; i--) {
			if (keys[i].at == at) {
				return keys[i];
			}
		}
		throw StateError("No key is at the time.");
	}

	static List<AnimationKeyframe> toggles(List<(TimeSpan, double?)> spans, bool Function(double?) shown) {
		bool was = shown(spans[0].$2);
		List<AnimationKeyframe> keys = <AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.zero, AnimationBars.number((was ? 1 : 0).toDouble()), AnimationEase.linear)];
		for (int i = 1; i < spans.length; i++) {
			(TimeSpan, double?) t3124_t = spans[i];
			TimeSpan from = t3124_t.$1;
			double? held = t3124_t.$2;
			bool now = shown(held);
			if (now != was) {
				if (TimeSpan.greaterThan(from, keys[keys.length - 1].at)) {
					keys.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(from, AnimationBars.number((was ? 1 : 0).toDouble()), AnimationEase.linear));
				}
				keys.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.addition(from, AnimationBars.Step), AnimationBars.number((now ? 1 : 0).toDouble()), AnimationEase.linear));
				was = now;
			}
		}
		return keys;
	}

	static AnimationElement overlay(String id) {
		return AnimationElement.ofStringAnimationElementKind(id, 5);
	}

	static MessageOverlay addListMessageOverlay(List<MessageOverlay> overlays, MessageOverlay overlay) {
		overlays.add(overlay);
		return overlay;
	}

	static void addListStringAnimationElementAnimationPropertyList(List<AnimationTrack> tracks, String target, AnimationElement element, int property, List<AnimationKeyframe> keys) {
		if ((property == 0) && keys.every((AnimationKeyframe k) {
			AnimationValue t3125_p;
			return ((t3125_p = k.value) is AnimationNumber) && ((t3125_p as AnimationNumber).value == 1.0);
		})) {
			return;
		}
		AnimationTrack t3127_new = AnimationTrack();
		t3127_new.target = target;
		t3127_new.elements = <AnimationElement>[element];
		t3127_new.property = property;
		t3127_new.keyframes = keys;
		t3127_new.begin = keys[0].at;
		t3127_new.end = keys[keys.length - 1].at;
		tracks.add(t3127_new);
	}

	static double round(double value) {
		return MathRound.roundDoubleInt(value, 3);
	}

	static AnimationNumber number(double value) {
		return AnimationNumber(value);
	}
}
