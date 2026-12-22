// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AnimationBars {
	static final TimeSpan Step = TimeSpan.fromMillisecondsLong(1);

	static void lower(AnimationTrack track, Map<String, BarGeometry> bars, List<AnimationTrack> tracks, List<MessageOverlay> overlays, String Function(AnimationElement, String) name) {
		List<AnimationKeyframe> keys = <AnimationKeyframe>[];
		List<AnimationKeyframe> t3098_l = track.keyframes;
		int t3099_n = t3098_l.length;
		for (int t3100_i = 0; t3100_i < t3099_n; t3100_i++) {
			AnimationKeyframe key = t3098_l[t3100_i];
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
		List<AnimationKeyframe> t3102_l = keys;
		int t3103_n = t3102_l.length;
		for (int t3104_i = 0; t3104_i < t3103_n; t3104_i++) {
			AnimationKeyframe key = t3102_l[t3104_i];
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
		List<AnimationElement> t3105_l = track.elements;
		int t3106_n = t3105_l.length;
		for (int t3107_i = 0; t3107_i < t3106_n; t3107_i++) {
			AnimationElement element = t3105_l[t3107_i];
			{
				List<BarGeometry?> bar = List<BarGeometry?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, BarGeometry>(bars, element.id, bar, null))) {
					continue;
				}
				double reach = (bar[0]!.far - bar[0]!.base_).abs();
				double cover = reach.ceilToDouble() + 1.0;
				String path = bar[0]!.horizontal ? "M${DoubleToString.format(AnimationBars.round(bar[0]!.base_))},${DoubleToString.format(AnimationBars.round(bar[0]!.middle))}H${DoubleToString.format(AnimationBars.round(bar[0]!.far))}" : "M${DoubleToString.format(AnimationBars.round(bar[0]!.middle))},${DoubleToString.format(AnimationBars.round(bar[0]!.base_))}V${DoubleToString.format(AnimationBars.round(bar[0]!.far))}";
				MessageOverlay t3108_new = MessageOverlay(name(element, "grow"), element, 3);
				t3108_new.path = path;
				t3108_new.width = bar[0]!.thickness;
				t3108_new.stroke = bar[0]!.fill;
				MessageOverlay growth = AnimationBars.addListMessageOverlay(overlays, t3108_new);
				AnimationBars.addListStringAnimationElementAnimationPropertyList(tracks, element.id, element, 0, AnimationBars.toggles(spans, (double? held) => (held != null) && (held! == bar[0]!.value)));
				AnimationBars.addListStringAnimationElementAnimationPropertyList(tracks, growth.id, AnimationBars.overlay(growth.id), 0, AnimationBars.toggles(spans, (double? held) => (!(held != null)) || (held! != bar[0]!.value)));
				List<AnimationKeyframe> dashes = <AnimationKeyframe>[];
				List<AnimationKeyframe> t3109_l = keys;
				int t3110_n = t3109_l.length;
				for (int t3111_i = 0; t3111_i < t3110_n; t3111_i++) {
					AnimationKeyframe key = t3109_l[t3111_i];
					{
						dashes.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(key.at, AnimationDash(<double>[cover, cover], AnimationBars.round(cover - bar[0]!.length(AnimationBars.value(key)))), key.ease));
					}
				}
				AnimationBars.addListStringAnimationElementAnimationPropertyList(tracks, growth.id, AnimationBars.overlay(growth.id), 6, dashes);
				List<double> values = <double>[];
				List<(TimeSpan, double?)> t3112_l = spans;
				int t3113_n = t3112_l.length;
				for (int t3114_i = 0; t3114_i < t3113_n; t3114_i++) {
					(TimeSpan, double?) t3115_e = t3112_l[t3114_i];
					double? held = t3115_e.$2;
					{
						if (((held != null) && (held! != bar[0]!.value)) && (!(ListMembers.indexOfDouble(values, held!) >= 0))) {
							values.add(held!);
						}
					}
				}
				List<double> t3116_l = values;
				int t3117_n = t3116_l.length;
				for (int t3118_i = 0; t3118_i < t3117_n; t3118_i++) {
					double value = t3116_l[t3118_i];
					{
						double length = bar[0]!.length(value);
						MessageOverlay t3119_new = MessageOverlay(name(element, "value"), element, 7);
						t3119_new.token = AnimationToken(JsNumber.toString_(value), null);
						t3119_new.start = bar[0]!.horizontal ? (AnimationBars.round(bar[0]!.base_ + length), AnimationBars.round(bar[0]!.middle)) : (AnimationBars.round(bar[0]!.middle), AnimationBars.round(bar[0]!.base_ - length));
						t3119_new.beside = bar[0]!.horizontal;
						MessageOverlay pill = AnimationBars.addListMessageOverlay(overlays, t3119_new);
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
		List<AnimationKeyframe> t3120_l = keys;
		int t3121_n = t3120_l.length;
		for (int t3122_i = 0; t3122_i < t3121_n; t3122_i++) {
			AnimationKeyframe key = t3120_l[t3122_i];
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
			(TimeSpan, double?) t3123_t = spans[i];
			TimeSpan from = t3123_t.$1;
			double? held = t3123_t.$2;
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
			AnimationValue t3124_p;
			return ((t3124_p = k.value) is AnimationNumber) && ((t3124_p as AnimationNumber).value == 1.0);
		})) {
			return;
		}
		AnimationTrack t3126_new = AnimationTrack();
		t3126_new.target = target;
		t3126_new.elements = <AnimationElement>[element];
		t3126_new.property = property;
		t3126_new.keyframes = keys;
		t3126_new.begin = keys[0].at;
		t3126_new.end = keys[keys.length - 1].at;
		tracks.add(t3126_new);
	}

	static double round(double value) {
		return MathRound.roundDoubleInt(value, 3);
	}

	static AnimationNumber number(double value) {
		return AnimationNumber(value);
	}
}
