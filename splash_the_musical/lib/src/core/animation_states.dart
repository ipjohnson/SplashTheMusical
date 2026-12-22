// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationStates {
	static const int MaxRolls = 10;
	static const int MaxStacked = 3;
	static final TimeSpan Step = TimeSpan.fromMillisecondsLong(1);
	static final TimeSpan ShortestRoll = TimeSpan.fromMillisecondsLong(4);
	static final Int32List StateProperties = Int32List.fromList([8, 9, 10, 11, 13, 16, 17, 18, 23, 24]);
	late final Map<String, List<StateOverlay>> _byOwner;
	late final Map<String, StateOverlay> _byId;
	late final DiagramAnimation lowered;
	late final List<StateOverlay> overlays;
	late final List<FocusChange> focus;

	AnimationStates(DiagramAnimation lowered, List<StateOverlay> overlays, List<FocusChange> focus) {
		this.lowered = lowered;
		this.overlays = overlays;
		this.focus = focus;
		this._byOwner = <String, List<StateOverlay>>{};
		this._byId = <String, StateOverlay>{};
		List<StateOverlay> t5024_l = overlays;
		int t5025_n = t5024_l.length;
		for (int t5026_i = 0; t5026_i < t5025_n; t5026_i++) {
			StateOverlay overlay = t5024_l[t5026_i];
			{
				this._byId[overlay.id] = overlay;
				List<List<StateOverlay>?> list = List<List<StateOverlay>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<StateOverlay>>(this._byOwner, overlay.owner.id, list, null))) {
					this._byOwner[overlay.owner.id] = list[0] = <StateOverlay>[];
				}
				list[0]!.add(overlay);
			}
		}
	}

	bool get movesView {
		for (int i = 0; i < this.focus.length; i++) {
			if (this.focus[i].close) {
				return true;
			}
		}
		return false;
	}

	bool get hasElementOverlays {
		for (int i = 0; i < this.overlays.length; i++) {
			if ((this.overlays[i].onElement && (this.overlays[i].kind != 14)) && (!this.overlays[i].inElement)) {
				return true;
			}
		}
		return false;
	}

	List<StateOverlay> of(String ownerId) {
		List<List<StateOverlay>?> list = List<List<StateOverlay>?>.filled(1, null);
		return (dictionaryTryGetValue<String, List<StateOverlay>>(this._byOwner, ownerId, list, null)) ? list[0]! : (<StateOverlay>[]);
	}

	StateOverlay? find(String id) {
		return this._byId[id];
	}

	static bool hasStates(DiagramAnimation animation) {
		if (animation == null) {
			throw ArgumentError("ArgumentNullException: animation");
		}
		List<AnimationTrack> tracks = animation.tracks;
		for (int i = 0; i < tracks.length; i++) {
			if (AnimationStates.isState(tracks[i].property)) {
				return true;
			}
		}
		return false;
	}

	static bool isState(int property) {
		return (((((((((((((property == 8) || (property == 9)) || (property == 10)) || (property == 11)) || (property == 12)) || (property == 13)) || (property == 14)) || (property == 15)) || (property == 19)) || (property == 16)) || (property == 17)) || (property == 18)) || (property == 23)) || (property == 24);
	}

	static AnimationStates lower(DiagramAnimation animation, AnimationScope? scope) {
		if (animation == null) {
			throw ArgumentError("ArgumentNullException: animation");
		}
		List<AnimationElement> owners = <AnimationElement>[];
		Map<(String, int), List<AnimationTrack>> byElement = <(String, int), List<AnimationTrack>>{};
		List<AnimationTrack> spanning = <AnimationTrack>[];
		List<(AnimationElement, List<AnimationTrack>)> focused = <(AnimationElement, List<AnimationTrack>)>[];
		List<AnimationTrack> t5027_l = animation.tracks;
		int t5028_n = t5027_l.length;
		for (int t5029_i = 0; t5029_i < t5028_n; t5029_i++) {
			AnimationTrack track = t5027_l[t5029_i];
			{
				if (!AnimationStates.isState(track.property)) {
					continue;
				}
				int t5030_p;
				if ((((t5030_p = track.property) == 14) || (t5030_p == 15)) || (t5030_p == 19)) {
					spanning.add(track);
					continue;
				}
				if (track.property == 12) {
					List<AnimationElement> t5031_l = track.elements;
					int t5032_n = t5031_l.length;
					for (int t5033_i = 0; t5033_i < t5032_n; t5033_i++) {
						AnimationElement element = t5031_l[t5033_i];
						{
							int index = focused.indexWhere(((AnimationElement, List<AnimationTrack>) f) => f.$1 == element);
							if (index < 0) {
								focused.add((element, <AnimationTrack>[track]));
							} else {
								focused[index].$2.add(track);
							}
						}
					}
					continue;
				}
				List<AnimationElement> t5034_l = track.elements;
				int t5035_n = t5034_l.length;
				for (int t5036_i = 0; t5036_i < t5035_n; t5036_i++) {
					AnimationElement element = t5034_l[t5036_i];
					{
						if (!(ListMembers.findIndex<AnimationElement>(owners, (AnimationElement t5037_e) => t5037_e == element) >= 0)) {
							owners.add(element);
						}
						List<List<AnimationTrack>?> tracks = List<List<AnimationTrack>?>.filled(1, null);
						if (!(dictionaryTryGetValue<(String, int), List<AnimationTrack>>(byElement, (element.id, track.property), tracks, null))) {
							byElement[(element.id, track.property)] = tracks[0] = <AnimationTrack>[];
						}
						tracks[0]!.add(track);
					}
				}
			}
		}
		List<StateOverlay> overlays = <StateOverlay>[];
		List<AnimationElement> t5038_l = owners;
		int t5039_n = t5038_l.length;
		for (int t5040_i = 0; t5040_i < t5039_n; t5040_i++) {
			AnimationElement owner = t5038_l[t5040_i];
			{
				Int32List t5041_a = AnimationStates.StateProperties;
				int t5042_o = 0;
				int t5043_n = AnimationStates.StateProperties.length;
				for (int t5044_i = 0; t5044_i < t5043_n; t5044_i++) {
					int property = t5041_a[t5042_o + t5044_i];
					{
						List<List<AnimationTrack>?> tracks = List<List<AnimationTrack>?>.filled(1, null);
						if (dictionaryTryGetValue<(String, int), List<AnimationTrack>>(byElement, (owner.id, property), tracks, null)) {
							AnimationStates.addOverlays(overlays, owner, property, AnimationStates.combine(tracks[0]!), animation.duration);
						}
					}
				}
			}
		}
		Map<String, int> numbers = <String, int>{};
		List<AnimationTrack> t5045_l = spanning;
		int t5046_n = t5045_l.length;
		for (int t5047_i = 0; t5047_i < t5046_n; t5047_i++) {
			AnimationTrack track = t5045_l[t5047_i];
			{
				AnimationStates.addSpanning(overlays, track, numbers, animation.duration);
			}
		}
		List<AnimationTrack> lowered = <AnimationTrack>[];
		List<AnimationTrack> t5048_l = animation.tracks;
		int t5049_n = t5048_l.length;
		for (int t5050_i = 0; t5050_i < t5049_n; t5050_i++) {
			AnimationTrack track = t5048_l[t5050_i];
			{
				if (!AnimationStates.isState(track.property)) {
					lowered.add(track);
				}
			}
		}
		List<StateOverlay> t5051_l = overlays;
		int t5052_n = t5051_l.length;
		for (int t5053_i = 0; t5053_i < t5052_n; t5053_i++) {
			StateOverlay overlay = t5051_l[t5053_i];
			{
				AnimationTrack? track = null;
				if ((track = AnimationStates.opacity(overlay, animation.duration)) != null) {
					lowered.add(track!);
				}
			}
		}
		List<(AnimationElement, AnimationStatesTimeline)> lines = <(AnimationElement, AnimationStatesTimeline)>[];
		List<(AnimationElement, List<AnimationTrack>)> t5055_l = focused;
		int t5056_n = t5055_l.length;
		for (int t5057_i = 0; t5057_i < t5056_n; t5057_i++) {
			(AnimationElement, List<AnimationTrack>) t5058_e = t5055_l[t5057_i];
			AnimationElement element = t5058_e.$1;
			List<AnimationTrack> tracks = t5058_e.$2;
			{
				lines.add((element, AnimationStates.combine(tracks!)));
			}
		}
		List<FocusChange> focus = FocusLowering.changes(lines, scope, animation.duration);
		if ((scope != null) && (focus.length > 0)) {
			lowered = FocusLowering.dim(lowered, focus, scope!, overlays, animation.duration);
			lowered = FocusLowering.light(lowered, focus, scope!, overlays, animation.duration);
		}
		DiagramAnimation t5059_new = animation.copy();
		t5059_new.tracks = lowered;
		return AnimationStates(t5059_new, overlays, focus);
	}

	static void addSpanning(List<StateOverlay> overlays, AnimationTrack track, Map<String, int> numbers, TimeSpan duration) {
		if ((track.elements.length == 0) || ((track.property == 15) && (track.elements.length != 2))) {
			return;
		}
		AnimationStatesTimeline line = AnimationStates.before(AnimationStates.line(track), duration);
		List<AnimationValue> values = AnimationStates.values(line);
		AnimationElement owner = track.elements[0];
		int t5060_s;
		(String, int) t5061_t = ((t5060_s = track.property) == 14) ? ("group", 7) : ((t5060_s == 19) ? ("note", 13) : ("because", 8));
		String? what = t5061_t.$1;
		int kind = t5061_t.$2;
		List<AnimationNote> t5062_l = AnimationStates.distinct<AnimationNote>(values, (AnimationValue value) => value is AnimationNote ? value as AnimationNote : null);
		int t5063_n = t5062_l.length;
		for (int t5064_i = 0; t5064_i < t5063_n; t5064_i++) {
			AnimationNote note = t5062_l[t5064_i];
			{
				String key = "${owner.id}~${what!}";
				int number = dictionaryGetValueOrDefault<String, int>(numbers, key, 0);
				numbers[key] = number + 1;
				StateOverlay overlay = StateOverlay("${key}-${number.toString()}", owner, kind);
				overlay.members = track.elements;
				overlay.role = note.role;
				overlay.text = note.text;
				overlay.initial = line.initial == note;
				bool shown = overlay.initial;
				bool ever = shown;
				List<(TimeSpan, AnimationValue)> t5065_l = line.changes;
				int t5066_n = t5065_l.length;
				for (int t5067_i = 0; t5067_i < t5066_n; t5067_i++) {
					(TimeSpan, AnimationValue) t5068_e = t5065_l[t5067_i];
					TimeSpan at = t5068_e.$1;
					AnimationValue value = t5068_e.$2;
					{
						bool now = value! == note;
						if (now != shown) {
							overlay.changes.add((at, now));
							shown = now;
							ever |= now;
						}
					}
				}
				if (ever) {
					overlays.add(overlay);
				}
			}
		}
	}

	static AnimationStatesTimeline before(AnimationStatesTimeline line, TimeSpan duration) {
		List<(TimeSpan, AnimationValue)> changes = <(TimeSpan, AnimationValue)>[];
		List<(TimeSpan, AnimationValue)> t5069_l = line.changes;
		int t5070_n = t5069_l.length;
		for (int t5071_i = 0; t5071_i < t5070_n; t5071_i++) {
			(TimeSpan, AnimationValue) t5072_e = t5069_l[t5071_i];
			TimeSpan change_1 = t5072_e.$1;
			AnimationValue change_2 = t5072_e.$2;
			{
				if (TimeSpan.lessThan(change_1, duration)) {
					changes.add((change_1, change_2));
				}
			}
		}
		AnimationStatesTimeline t5073_new = line.copy();
		t5073_new.changes = changes;
		return t5073_new;
	}

	static List<AnimationValue> values(AnimationStatesTimeline line) {
		List<AnimationValue> values = <AnimationValue>[line.initial];
		List<(TimeSpan, AnimationValue)> t5074_l = line.changes;
		int t5075_n = t5074_l.length;
		for (int t5076_i = 0; t5076_i < t5075_n; t5076_i++) {
			(TimeSpan, AnimationValue) t5077_e = t5074_l[t5076_i];
			AnimationValue value = t5077_e.$2;
			{
				values.add(value!);
			}
		}
		return values;
	}

	static List<T> distinct<T extends AnimationValue>(List<AnimationValue> values, T? Function(AnimationValue) pick) {
		Set<T> seen = <T>{};
		List<T> distinct = <T>[];
		List<AnimationValue> t5078_l = values;
		int t5079_n = t5078_l.length;
		for (int t5080_i = 0; t5080_i < t5079_n; t5080_i++) {
			AnimationValue value = t5078_l[t5080_i];
			{
				T? typed = null;
				if (((typed = pick(value)) != null) && seen.add((typed as T))) {
					distinct.add((typed as T));
				}
			}
		}
		return distinct;
	}

	static AnimationStatesTimeline combine(List<AnimationTrack> tracks) {
		List<(AnimationTrack, AnimationStatesTimeline)> lines = <(AnimationTrack, AnimationStatesTimeline)>[];
		AnimationValue valueAt(TimeSpan time) {
			(AnimationTrack, AnimationStatesTimeline)? spanning = null;
			(AnimationTrack, AnimationStatesTimeline)? ended = null;
			(AnimationTrack, AnimationStatesTimeline)? first = null;
			List<(AnimationTrack, AnimationStatesTimeline)> t5082_l = lines;
			int t5083_n = t5082_l.length;
			for (int t5084_i = 0; t5084_i < t5083_n; t5084_i++) {
				(AnimationTrack, AnimationStatesTimeline) t5085_e = t5082_l[t5084_i];
				AnimationTrack line_1 = t5085_e.$1;
				AnimationStatesTimeline line_2 = t5085_e.$2;
				{
					AnimationTrack? track = line_1;
					if (TimeSpan.lessThanOrEqual(track!.begin, time) && TimeSpan.lessThanOrEqual(time, track!.end)) {
						spanning = (line_1, line_2);
					} else if (TimeSpan.lessThan(track!.end, time) && ((ended == null) || TimeSpan.greaterThanOrEqual(track!.end, ended!.$1.end))) {
						ended = (line_1, line_2);
					}
					if ((first == null) || TimeSpan.lessThan(track!.begin, first!.$1.begin)) {
						first = (line_1, line_2);
					}
				}
			}
			return (spanning ?? (ended ?? first))!.$2.at(time);
		}
		List<AnimationTrack> t5086_l = tracks;
		int t5087_n = t5086_l.length;
		for (int t5088_i = 0; t5088_i < t5087_n; t5088_i++) {
			AnimationTrack track = t5086_l[t5088_i];
			{
				lines.add((track, AnimationStates.line(track)));
			}
		}
		if (lines.length == 1) {
			return lines[0].$2;
		}
		Set<TimeSpan> seen = <TimeSpan>{};
		List<TimeSpan> points = <TimeSpan>[];
		List<(AnimationTrack, AnimationStatesTimeline)> t5089_l = lines;
		int t5090_n = t5089_l.length;
		for (int t5091_i = 0; t5091_i < t5090_n; t5091_i++) {
			(AnimationTrack, AnimationStatesTimeline) t5092_e = t5089_l[t5091_i];
			AnimationStatesTimeline line = t5092_e.$2;
			{
				List<(TimeSpan, AnimationValue)> t5093_l = line!.changes;
				int t5094_n = t5093_l.length;
				for (int t5095_i = 0; t5095_i < t5094_n; t5095_i++) {
					(TimeSpan, AnimationValue) t5096_e = t5093_l[t5095_i];
					TimeSpan at = t5096_e.$1;
					{
						if (seen.add(at)) {
							points.add(at);
						}
					}
				}
			}
		}
		points.sort((TimeSpan t5097_a, TimeSpan t5098_b) => t5097_a.compareTo(t5098_b));
		if (points.length == 0) {
			return lines[0].$2;
		}
		AnimationValue initial = valueAt(points[0]);
		List<(TimeSpan, AnimationValue)> changes = <(TimeSpan, AnimationValue)>[];
		AnimationValue last = initial;
		List<TimeSpan> t5099_l = points;
		int t5100_n = t5099_l.length;
		for (int t5101_i = 0; t5101_i < t5100_n; t5101_i++) {
			TimeSpan point = t5099_l[t5101_i];
			{
				AnimationValue value = valueAt(TimeSpan.addition(point, TimeSpan.fromTicks(1)));
				if (!(value == last)) {
					changes.add((point, value));
					last = value;
				}
			}
		}
		return AnimationStatesTimeline(initial, changes);
	}

	static AnimationStatesTimeline line(AnimationTrack track) {
		List<AnimationKeyframe> keys = track.keyframes;
		if (track.property == 18) {
			List<AnimationKeyframe> replicas = <AnimationKeyframe>[];
			List<AnimationKeyframe> t5102_l = keys;
			int t5103_n = t5102_l.length;
			for (int t5104_i = 0; t5104_i < t5103_n; t5104_i++) {
				AnimationKeyframe k = t5102_l[t5104_i];
				{
					if (k.value is AnimationNone) {
						AnimationKeyframe one = k.copy();
						one.value = AnimationNumber(1.0);
						replicas.add(one);
					} else {
						replicas.add(k);
					}
				}
			}
			keys = replicas;
		}
		List<(TimeSpan, AnimationValue)> changes = <(TimeSpan, AnimationValue)>[];
		for (int i = 0; i < keys.length; i++) {
			AnimationKeyframe key = keys[i];
			AnimationKeyframe? next = ((i + 1) < keys.length) ? keys[i + 1] : null;
			AnimationValue? nextValue = (next == null) ? null : next!.value;
			AnimationNumber? from = null;
			AnimationNumber? to = null;
			AnimationCount? from_2 = null;
			AnimationCount? to_2 = null;
			AnimationMeter? from_3 = null;
			AnimationMeter? to_3 = null;
			AnimationCount? count = null;
			AnimationValue t5106_s = key.value;
			if (((from = t5106_s is AnimationNumber ? t5106_s as AnimationNumber : null) != null) && ((to = nextValue is AnimationNumber ? nextValue as AnimationNumber : null) != null)) {
				TimeSpan stackSpan = TimeSpan.subtraction(next!.at, key.at);
				int stacked = AnimationStates.rolls((to!.value - from!.value).abs(), stackSpan);
				changes.add((key.at, from!));
				for (int j = 1; j < stacked; j++) {
					double progress = LayeredDocument.easeAnimationEaseDouble(next!.ease, (j.toDouble()) / (stacked.toDouble()));
					changes.add((TimeSpan.addition(key.at, TimeSpan.fromTicks((stackSpan.ticks * (j)) ~/ (stacked))), AnimationNumber(MathRound.roundIn(from!.value + ((to!.value - from!.value) * progress), 0, 1))));
				}
			} else if (((from_2 = t5106_s is AnimationCount ? t5106_s as AnimationCount : null) != null) && ((to_2 = nextValue is AnimationCount ? nextValue as AnimationCount : null) != null)) {
				int decimals = math.max(AnimationStates.decimals(from_2!.value), AnimationStates.decimals(to_2!.value));
				TimeSpan span = TimeSpan.subtraction(next!.at, key.at);
				int rolls = AnimationStates.rolls((to_2!.value - from_2!.value).abs() * JsMath.pow(10.0, decimals.toDouble()), span);
				changes.add((key.at, AnimationStates.text(from_2!, from_2!.value, decimals)));
				for (int j = 1; j < rolls; j++) {
					double progress = LayeredDocument.easeAnimationEaseDouble(next!.ease, (j.toDouble()) / (rolls.toDouble()));
					double value = from_2!.value + ((to_2!.value - from_2!.value) * progress);
					changes.add((TimeSpan.addition(key.at, TimeSpan.fromTicks((span.ticks * (j)) ~/ (rolls))), AnimationStates.text(to_2!, value, decimals)));
				}
			} else if (((from_3 = t5106_s is AnimationMeter ? t5106_s as AnimationMeter : null) != null) && (((to_3 = nextValue is AnimationMeter ? nextValue as AnimationMeter : null) != null) && (from_3!.slots == to_3!.slots))) {
				TimeSpan meterSpan = TimeSpan.subtraction(next!.at, key.at);
				int steps = AnimationStates.rolls((to_3!.value - from_3!.value).abs().toDouble(), meterSpan);
				changes.add((key.at, from_3!));
				for (int j = 1; j < steps; j++) {
					double progress = LayeredDocument.easeAnimationEaseDouble(next!.ease, (j.toDouble()) / (steps.toDouble()));
					int filled = MathRound.roundIn((from_3!.value.toDouble()) + (((to_3!.value - from_3!.value).toDouble()) * progress), 0, 1).toInt();
					changes.add((TimeSpan.addition(key.at, TimeSpan.fromTicks((meterSpan.ticks * (j)) ~/ (steps))), AnimationMeter(filled, from_3!.slots)));
				}
			} else if ((count = t5106_s is AnimationCount ? t5106_s as AnimationCount : null) != null) {
				changes.add((key.at, AnimationStates.text(count!, count!.value, AnimationStates.decimals(count!.value))));
			} else {
				changes.add((key.at, key.value));
			}
		}
		AnimationValue initial = changes[0].$2;
		List<(TimeSpan, AnimationValue)> kept = <(TimeSpan, AnimationValue)>[];
		AnimationValue last = initial;
		List<(TimeSpan, AnimationValue)> t5107_l = changes;
		int t5108_n = t5107_l.length;
		for (int t5109_i = 0; t5109_i < t5108_n; t5109_i++) {
			(TimeSpan, AnimationValue) t5110_e = t5107_l[t5109_i];
			TimeSpan at = t5110_e.$1;
			AnimationValue value = t5110_e.$2;
			{
				if (!(value! == last)) {
					kept.add((at, value!));
					last = value!;
				}
			}
		}
		return AnimationStatesTimeline(initial, kept);
	}

	static int rolls(double distance, TimeSpan span) {
		int rolls = math.min(distance.ceilToDouble(), 10.0).toInt();
		int fit = span.ticks ~/ AnimationStates.ShortestRoll.ticks;
		return math.max(1, math.min(rolls, fit)).toSigned(32);
	}

	static AnimationBadge text(AnimationCount count, double value, int decimals) {
		double rounded = MathRound.roundIn(value, decimals, 1);
		String text = DoubleFormat.fixed((rounded == 0.0) ? 0.0 : rounded, decimals);
		String unit = count.unit;
		if (unit.length > 0) {
			text = "${text}${CharCategory.isLetter(unit.codeUnitAt(0)) ? " ${unit}" : unit}";
		}
		return AnimationBadge(text, count.role);
	}

	static int decimals(double value) {
		String text = JsNumber.toString_(value);
		int dot = text.indexOf(String.fromCharCode(46));
		return ((dot < 0) || text.contains(String.fromCharCode(101))) ? 0 : math.min((text.length - dot) - 1, 6);
	}

	static void addOverlays(List<StateOverlay> overlays, AnimationElement owner, int property, AnimationStatesTimeline line, TimeSpan duration) {
		void add(StateOverlay overlay, bool Function(AnimationValue) shows) {
			overlay.initial = shows(line.initial);
			bool shown = overlay.initial;
			bool ever = shown;
			List<(TimeSpan, AnimationValue)> t5112_l = line.changes;
			int t5113_n = t5112_l.length;
			for (int t5114_i = 0; t5114_i < t5113_n; t5114_i++) {
				(TimeSpan, AnimationValue) t5115_e = t5112_l[t5114_i];
				TimeSpan at = t5115_e.$1;
				AnimationValue value = t5115_e.$2;
				{
					bool now = shows(value!);
					if (now != shown) {
						overlay.changes.add((at, now));
						shown = now;
						ever |= now;
					}
				}
			}
			if (ever) {
				overlays.add(overlay);
			}
		}
		line = AnimationStates.before(line, duration);
		List<AnimationValue> values = AnimationStates.values(line);
		int t5116_p;
		bool link = ((t5116_p = owner.kind) == 2) || (t5116_p == 4);
		int counter = 0;
		String name(String what) => "${owner.id}~${what}-${(counter++).toString()}";
		if (property == 8) {
			List<AnimationRoleValue> t5117_l = AnimationStates.distinct<AnimationRoleValue>(values, (AnimationValue value) => value is AnimationRoleValue ? value as AnimationRoleValue : null);
			int t5118_n = t5117_l.length;
			for (int t5119_i = 0; t5119_i < t5118_n; t5119_i++) {
				AnimationRoleValue role = t5117_l[t5119_i];
				{
					StateOverlay t5120_new = StateOverlay(name(link ? "link" : "mark"), owner, link ? 1 : 0);
					t5120_new.role = role.role;
					add(t5120_new, (AnimationValue v) => v == role);
				}
			}
		} else if ((property == 9) || (property == 10)) {
			int kind = (property == 9) ? 4 : 5;
			List<AnimationBadge> t5121_l = AnimationStates.distinct<AnimationBadge>(values, (AnimationValue value) => value is AnimationBadge ? value as AnimationBadge : null);
			int t5122_n = t5121_l.length;
			for (int t5123_i = 0; t5123_i < t5122_n; t5123_i++) {
				AnimationBadge badge = t5121_l[t5123_i];
				{
					StateOverlay t5124_new = StateOverlay(name((property == 9) ? "badge" : "count"), owner, kind);
					t5124_new.role = badge.role;
					t5124_new.text = badge.text;
					add(t5124_new, (AnimationValue v) => v == badge);
				}
			}
		} else if (property == 13) {
			List<AnimationNote> t5125_l = AnimationStates.distinct<AnimationNote>(values, (AnimationValue value) => value is AnimationNote ? value as AnimationNote : null);
			int t5126_n = t5125_l.length;
			for (int t5127_i = 0; t5127_i < t5126_n; t5127_i++) {
				AnimationNote note = t5125_l[t5127_i];
				{
					StateOverlay t5128_new = StateOverlay(name("callout"), owner, 6);
					t5128_new.role = note.role;
					t5128_new.text = note.text;
					add(t5128_new, (AnimationValue v) => v == note);
				}
			}
		} else if (property == 23) {
			List<AnimationText> t5129_l = AnimationStates.distinct<AnimationText>(values, (AnimationValue value) => value is AnimationText ? value as AnimationText : null);
			int t5130_n = t5129_l.length;
			for (int t5131_i = 0; t5131_i < t5130_n; t5131_i++) {
				AnimationText text = t5129_l[t5131_i];
				{
					StateOverlay t5132_new = StateOverlay(name("text"), owner, 15);
					t5132_new.text = text.text;
					add(t5132_new, (AnimationValue v) => v == text);
				}
			}
		} else if (property == 24) {
			List<AnimationNumber> t5133_l = AnimationStates.distinct<AnimationNumber>(values, (AnimationValue value) => value is AnimationNumber ? value as AnimationNumber : null);
			int t5134_n = t5133_l.length;
			for (int t5135_i = 0; t5135_i < t5134_n; t5135_i++) {
				AnimationNumber caret = t5133_l[t5135_i];
				{
					StateOverlay t5136_new = StateOverlay(name("caret"), owner, 16);
					t5136_new.characters = caret.value.toInt();
					add(t5136_new, (AnimationValue v) => v == caret);
				}
			}
		} else if ((property == 16) || (property == 17)) {
			bool cut = property == 16;
			add(StateOverlay(name(cut ? "cut" : "ghost"), owner, cut ? 9 : 10), (AnimationValue v) => v is AnimationOn);
		} else if (property == 18) {
			List<int> numbers = <int>[];
			List<AnimationValue> t5137_l = values;
			int t5138_n = t5137_l.length;
			for (int t5139_i = 0; t5139_i < t5138_n; t5139_i++) {
				AnimationValue value = t5137_l[t5139_i];
				{
					AnimationNumber? n = null;
					if ((n = value is AnimationNumber ? value as AnimationNumber : null) != null) {
						numbers.add(n!.value.toInt());
					}
				}
			}
			int most = numbers[0];
			List<int> t5140_l = numbers;
			int t5141_n = t5140_l.length;
			for (int t5142_i = 0; t5142_i < t5141_n; t5142_i++) {
				int number = t5140_l[t5142_i];
				{
					most = math.max(most, number);
				}
			}
			for (int copy = 1; copy <= math.min(most - 1, 3); copy++) {
				int place = copy;
				StateOverlay t5143_new = StateOverlay(name("replica"), owner, 11);
				t5143_new.slot = place;
				add(t5143_new, (AnimationValue v) {
					AnimationNumber? n = null;
					return ((n = v is AnimationNumber ? v as AnimationNumber : null) != null) && (n!.value > (place.toDouble()));
				});
			}
			Set<int> tags = <int>{};
			List<int> t5144_l = numbers;
			int t5145_n = t5144_l.length;
			for (int t5146_i = 0; t5146_i < t5145_n; t5146_i++) {
				int number = t5144_l[t5146_i];
				{
					if ((number <= 1) || (!tags.add(number))) {
						continue;
					}
					int tag = number;
					StateOverlay t5147_new = StateOverlay(name("replicas"), owner, 12);
					t5147_new.text = "\u00d7${tag.toString()}";
					add(t5147_new, (AnimationValue v) {
						AnimationNumber? n = null;
						return ((n = v is AnimationNumber ? v as AnimationNumber : null) != null) && ((n!.value.toInt()) == tag);
					});
				}
			}
		} else {
			Set<int> sizes = <int>{};
			List<AnimationValue> t5148_l = values;
			int t5149_n = t5148_l.length;
			for (int t5150_i = 0; t5150_i < t5149_n; t5150_i++) {
				AnimationValue value = t5148_l[t5150_i];
				{
					AnimationMeter? meter = null;
					if (((meter = value is AnimationMeter ? value as AnimationMeter : null) == null) || (!sizes.add(meter!.slots))) {
						continue;
					}
					int slots = meter!.slots;
					StateOverlay t5151_new = StateOverlay(name("meter"), owner, 2);
					t5151_new.slots = slots;
					add(t5151_new, (AnimationValue v) {
						AnimationMeter? m = null;
						return ((m = v is AnimationMeter ? v as AnimationMeter : null) != null) && (m!.slots == slots);
					});
					for (int slot = 1; slot <= slots; slot++) {
						int place = slot;
						StateOverlay t5152_new = StateOverlay(name("slot"), owner, 3);
						t5152_new.slots = slots;
						t5152_new.slot = slot;
						t5152_new.role = ((slot * 4) > (slots * 3)) ? 2 : 3;
						add(t5152_new, (AnimationValue v) {
							AnimationMeter? m = null;
							return (((m = v is AnimationMeter ? v as AnimationMeter : null) != null) && (m!.slots == slots)) && (m!.value >= place);
						});
					}
				}
			}
		}
	}

	static AnimationTrack? opacity(StateOverlay overlay, TimeSpan duration) {
		AnimationNumber number(bool shown) => AnimationNumber((shown ? 1 : 0).toDouble());
		if (overlay.changes.length == 0) {
			return null;
		}
		List<AnimationKeyframe> keys = <AnimationKeyframe>[];
		bool shown = overlay.initial;
		List<(TimeSpan, bool)> t5153_l = overlay.changes;
		int t5154_n = t5153_l.length;
		for (int t5155_i = 0; t5155_i < t5154_n; t5155_i++) {
			(TimeSpan, bool) t5156_e = t5153_l[t5155_i];
			TimeSpan at = t5156_e.$1;
			bool now = t5156_e.$2;
			{
				if ((keys.length > 0) && TimeSpan.lessThanOrEqual(at, keys[keys.length - 1].at)) {
					AnimationKeyframe merged = keys[keys.length - 1].copy();
					merged.value = number(now);
					keys[keys.length - 1] = merged;
				} else {
					keys.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(at, number(shown), AnimationEase.linear));
					keys.add(AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.lessThan(TimeSpan.addition(at, AnimationStates.Step), duration) ? TimeSpan.addition(at, AnimationStates.Step) : duration, number(now), AnimationEase.linear));
				}
				shown = now;
			}
		}
		AnimationElement element = AnimationElement.ofStringAnimationElementKind(overlay.id, 5);
		AnimationTrack t5157_new = AnimationTrack();
		t5157_new.target = overlay.id;
		t5157_new.elements = <AnimationElement>[element];
		t5157_new.property = 0;
		t5157_new.keyframes = keys;
		t5157_new.begin = keys[0].at;
		t5157_new.end = keys[keys.length - 1].at;
		return t5157_new;
	}
}
