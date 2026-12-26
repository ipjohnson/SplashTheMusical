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
		List<StateOverlay> t5043_l = overlays;
		int t5044_n = t5043_l.length;
		for (int t5045_i = 0; t5045_i < t5044_n; t5045_i++) {
			StateOverlay overlay = t5043_l[t5045_i];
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
		List<AnimationTrack> t5046_l = animation.tracks;
		int t5047_n = t5046_l.length;
		for (int t5048_i = 0; t5048_i < t5047_n; t5048_i++) {
			AnimationTrack track = t5046_l[t5048_i];
			{
				if (!AnimationStates.isState(track.property)) {
					continue;
				}
				int t5049_p;
				if ((((t5049_p = track.property) == 14) || (t5049_p == 15)) || (t5049_p == 19)) {
					spanning.add(track);
					continue;
				}
				if (track.property == 12) {
					List<AnimationElement> t5050_l = track.elements;
					int t5051_n = t5050_l.length;
					for (int t5052_i = 0; t5052_i < t5051_n; t5052_i++) {
						AnimationElement element = t5050_l[t5052_i];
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
				List<AnimationElement> t5053_l = track.elements;
				int t5054_n = t5053_l.length;
				for (int t5055_i = 0; t5055_i < t5054_n; t5055_i++) {
					AnimationElement element = t5053_l[t5055_i];
					{
						if (!(ListMembers.findIndex<AnimationElement>(owners, (AnimationElement t5056_e) => t5056_e == element) >= 0)) {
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
		List<AnimationElement> t5057_l = owners;
		int t5058_n = t5057_l.length;
		for (int t5059_i = 0; t5059_i < t5058_n; t5059_i++) {
			AnimationElement owner = t5057_l[t5059_i];
			{
				Int32List t5060_a = AnimationStates.StateProperties;
				int t5061_o = 0;
				int t5062_n = AnimationStates.StateProperties.length;
				for (int t5063_i = 0; t5063_i < t5062_n; t5063_i++) {
					int property = t5060_a[t5061_o + t5063_i];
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
		List<AnimationTrack> t5064_l = spanning;
		int t5065_n = t5064_l.length;
		for (int t5066_i = 0; t5066_i < t5065_n; t5066_i++) {
			AnimationTrack track = t5064_l[t5066_i];
			{
				AnimationStates.addSpanning(overlays, track, numbers, animation.duration);
			}
		}
		List<AnimationTrack> lowered = <AnimationTrack>[];
		List<AnimationTrack> t5067_l = animation.tracks;
		int t5068_n = t5067_l.length;
		for (int t5069_i = 0; t5069_i < t5068_n; t5069_i++) {
			AnimationTrack track = t5067_l[t5069_i];
			{
				if (!AnimationStates.isState(track.property)) {
					lowered.add(track);
				}
			}
		}
		List<StateOverlay> t5070_l = overlays;
		int t5071_n = t5070_l.length;
		for (int t5072_i = 0; t5072_i < t5071_n; t5072_i++) {
			StateOverlay overlay = t5070_l[t5072_i];
			{
				AnimationTrack? track = null;
				if ((track = AnimationStates.opacity(overlay, animation.duration)) != null) {
					lowered.add(track!);
				}
			}
		}
		List<(AnimationElement, AnimationStatesTimeline)> lines = <(AnimationElement, AnimationStatesTimeline)>[];
		List<(AnimationElement, List<AnimationTrack>)> t5074_l = focused;
		int t5075_n = t5074_l.length;
		for (int t5076_i = 0; t5076_i < t5075_n; t5076_i++) {
			(AnimationElement, List<AnimationTrack>) t5077_e = t5074_l[t5076_i];
			AnimationElement element = t5077_e.$1;
			List<AnimationTrack> tracks = t5077_e.$2;
			{
				lines.add((element, AnimationStates.combine(tracks!)));
			}
		}
		List<FocusChange> focus = FocusLowering.changes(lines, scope, animation.duration);
		if ((scope != null) && (focus.length > 0)) {
			lowered = FocusLowering.dim(lowered, focus, scope!, overlays, animation.duration);
			lowered = FocusLowering.light(lowered, focus, scope!, overlays, animation.duration);
		}
		DiagramAnimation t5078_new = animation.copy();
		t5078_new.tracks = lowered;
		return AnimationStates(t5078_new, overlays, focus);
	}

	static void addSpanning(List<StateOverlay> overlays, AnimationTrack track, Map<String, int> numbers, TimeSpan duration) {
		if ((track.elements.length == 0) || ((track.property == 15) && (track.elements.length != 2))) {
			return;
		}
		AnimationStatesTimeline line = AnimationStates.before(AnimationStates.line(track), duration);
		List<AnimationValue> values = AnimationStates.values(line);
		AnimationElement owner = track.elements[0];
		int t5079_s;
		(String, int) t5080_t = ((t5079_s = track.property) == 14) ? ("group", 7) : ((t5079_s == 19) ? ("note", 13) : ("because", 8));
		String? what = t5080_t.$1;
		int kind = t5080_t.$2;
		List<AnimationNote> t5081_l = AnimationStates.distinct<AnimationNote>(values, (AnimationValue value) => value is AnimationNote ? value as AnimationNote : null);
		int t5082_n = t5081_l.length;
		for (int t5083_i = 0; t5083_i < t5082_n; t5083_i++) {
			AnimationNote note = t5081_l[t5083_i];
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
				List<(TimeSpan, AnimationValue)> t5084_l = line.changes;
				int t5085_n = t5084_l.length;
				for (int t5086_i = 0; t5086_i < t5085_n; t5086_i++) {
					(TimeSpan, AnimationValue) t5087_e = t5084_l[t5086_i];
					TimeSpan at = t5087_e.$1;
					AnimationValue value = t5087_e.$2;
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
		List<(TimeSpan, AnimationValue)> t5088_l = line.changes;
		int t5089_n = t5088_l.length;
		for (int t5090_i = 0; t5090_i < t5089_n; t5090_i++) {
			(TimeSpan, AnimationValue) t5091_e = t5088_l[t5090_i];
			TimeSpan change_1 = t5091_e.$1;
			AnimationValue change_2 = t5091_e.$2;
			{
				if (TimeSpan.lessThan(change_1, duration)) {
					changes.add((change_1, change_2));
				}
			}
		}
		AnimationStatesTimeline t5092_new = line.copy();
		t5092_new.changes = changes;
		return t5092_new;
	}

	static List<AnimationValue> values(AnimationStatesTimeline line) {
		List<AnimationValue> values = <AnimationValue>[line.initial];
		List<(TimeSpan, AnimationValue)> t5093_l = line.changes;
		int t5094_n = t5093_l.length;
		for (int t5095_i = 0; t5095_i < t5094_n; t5095_i++) {
			(TimeSpan, AnimationValue) t5096_e = t5093_l[t5095_i];
			AnimationValue value = t5096_e.$2;
			{
				values.add(value!);
			}
		}
		return values;
	}

	static List<T> distinct<T extends AnimationValue>(List<AnimationValue> values, T? Function(AnimationValue) pick) {
		Set<T> seen = <T>{};
		List<T> distinct = <T>[];
		List<AnimationValue> t5097_l = values;
		int t5098_n = t5097_l.length;
		for (int t5099_i = 0; t5099_i < t5098_n; t5099_i++) {
			AnimationValue value = t5097_l[t5099_i];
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
			List<(AnimationTrack, AnimationStatesTimeline)> t5101_l = lines;
			int t5102_n = t5101_l.length;
			for (int t5103_i = 0; t5103_i < t5102_n; t5103_i++) {
				(AnimationTrack, AnimationStatesTimeline) t5104_e = t5101_l[t5103_i];
				AnimationTrack line_1 = t5104_e.$1;
				AnimationStatesTimeline line_2 = t5104_e.$2;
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
		List<AnimationTrack> t5105_l = tracks;
		int t5106_n = t5105_l.length;
		for (int t5107_i = 0; t5107_i < t5106_n; t5107_i++) {
			AnimationTrack track = t5105_l[t5107_i];
			{
				lines.add((track, AnimationStates.line(track)));
			}
		}
		if (lines.length == 1) {
			return lines[0].$2;
		}
		Set<TimeSpan> seen = <TimeSpan>{};
		List<TimeSpan> points = <TimeSpan>[];
		List<(AnimationTrack, AnimationStatesTimeline)> t5108_l = lines;
		int t5109_n = t5108_l.length;
		for (int t5110_i = 0; t5110_i < t5109_n; t5110_i++) {
			(AnimationTrack, AnimationStatesTimeline) t5111_e = t5108_l[t5110_i];
			AnimationStatesTimeline line = t5111_e.$2;
			{
				List<(TimeSpan, AnimationValue)> t5112_l = line!.changes;
				int t5113_n = t5112_l.length;
				for (int t5114_i = 0; t5114_i < t5113_n; t5114_i++) {
					(TimeSpan, AnimationValue) t5115_e = t5112_l[t5114_i];
					TimeSpan at = t5115_e.$1;
					{
						if (seen.add(at)) {
							points.add(at);
						}
					}
				}
			}
		}
		points.sort((TimeSpan t5116_a, TimeSpan t5117_b) => t5116_a.compareTo(t5117_b));
		if (points.length == 0) {
			return lines[0].$2;
		}
		AnimationValue initial = valueAt(points[0]);
		List<(TimeSpan, AnimationValue)> changes = <(TimeSpan, AnimationValue)>[];
		AnimationValue last = initial;
		List<TimeSpan> t5118_l = points;
		int t5119_n = t5118_l.length;
		for (int t5120_i = 0; t5120_i < t5119_n; t5120_i++) {
			TimeSpan point = t5118_l[t5120_i];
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
			List<AnimationKeyframe> t5121_l = keys;
			int t5122_n = t5121_l.length;
			for (int t5123_i = 0; t5123_i < t5122_n; t5123_i++) {
				AnimationKeyframe k = t5121_l[t5123_i];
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
			AnimationValue t5125_s = key.value;
			if (((from = t5125_s is AnimationNumber ? t5125_s as AnimationNumber : null) != null) && ((to = nextValue is AnimationNumber ? nextValue as AnimationNumber : null) != null)) {
				TimeSpan stackSpan = TimeSpan.subtraction(next!.at, key.at);
				int stacked = AnimationStates.rolls((to!.value - from!.value).abs(), stackSpan);
				changes.add((key.at, from!));
				for (int j = 1; j < stacked; j++) {
					double progress = LayeredDocument.easeAnimationEaseDouble(next!.ease, (j.toDouble()) / (stacked.toDouble()));
					changes.add((TimeSpan.addition(key.at, TimeSpan.fromTicks((stackSpan.ticks * (j)) ~/ (stacked))), AnimationNumber(MathRound.roundIn(from!.value + ((to!.value - from!.value) * progress), 0, 1))));
				}
			} else if (((from_2 = t5125_s is AnimationCount ? t5125_s as AnimationCount : null) != null) && ((to_2 = nextValue is AnimationCount ? nextValue as AnimationCount : null) != null)) {
				int decimals = math.max(AnimationStates.decimals(from_2!.value), AnimationStates.decimals(to_2!.value));
				TimeSpan span = TimeSpan.subtraction(next!.at, key.at);
				int rolls = AnimationStates.rolls((to_2!.value - from_2!.value).abs() * JsMath.pow(10.0, decimals.toDouble()), span);
				changes.add((key.at, AnimationStates.text(from_2!, from_2!.value, decimals)));
				for (int j = 1; j < rolls; j++) {
					double progress = LayeredDocument.easeAnimationEaseDouble(next!.ease, (j.toDouble()) / (rolls.toDouble()));
					double value = from_2!.value + ((to_2!.value - from_2!.value) * progress);
					changes.add((TimeSpan.addition(key.at, TimeSpan.fromTicks((span.ticks * (j)) ~/ (rolls))), AnimationStates.text(to_2!, value, decimals)));
				}
			} else if (((from_3 = t5125_s is AnimationMeter ? t5125_s as AnimationMeter : null) != null) && (((to_3 = nextValue is AnimationMeter ? nextValue as AnimationMeter : null) != null) && (from_3!.slots == to_3!.slots))) {
				TimeSpan meterSpan = TimeSpan.subtraction(next!.at, key.at);
				int steps = AnimationStates.rolls((to_3!.value - from_3!.value).abs().toDouble(), meterSpan);
				changes.add((key.at, from_3!));
				for (int j = 1; j < steps; j++) {
					double progress = LayeredDocument.easeAnimationEaseDouble(next!.ease, (j.toDouble()) / (steps.toDouble()));
					int filled = MathRound.roundIn((from_3!.value.toDouble()) + (((to_3!.value - from_3!.value).toDouble()) * progress), 0, 1).toInt();
					changes.add((TimeSpan.addition(key.at, TimeSpan.fromTicks((meterSpan.ticks * (j)) ~/ (steps))), AnimationMeter(filled, from_3!.slots)));
				}
			} else if ((count = t5125_s is AnimationCount ? t5125_s as AnimationCount : null) != null) {
				changes.add((key.at, AnimationStates.text(count!, count!.value, AnimationStates.decimals(count!.value))));
			} else {
				changes.add((key.at, key.value));
			}
		}
		AnimationValue initial = changes[0].$2;
		List<(TimeSpan, AnimationValue)> kept = <(TimeSpan, AnimationValue)>[];
		AnimationValue last = initial;
		List<(TimeSpan, AnimationValue)> t5126_l = changes;
		int t5127_n = t5126_l.length;
		for (int t5128_i = 0; t5128_i < t5127_n; t5128_i++) {
			(TimeSpan, AnimationValue) t5129_e = t5126_l[t5128_i];
			TimeSpan at = t5129_e.$1;
			AnimationValue value = t5129_e.$2;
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
			List<(TimeSpan, AnimationValue)> t5131_l = line.changes;
			int t5132_n = t5131_l.length;
			for (int t5133_i = 0; t5133_i < t5132_n; t5133_i++) {
				(TimeSpan, AnimationValue) t5134_e = t5131_l[t5133_i];
				TimeSpan at = t5134_e.$1;
				AnimationValue value = t5134_e.$2;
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
		int t5135_p;
		bool link = ((t5135_p = owner.kind) == 2) || (t5135_p == 4);
		int counter = 0;
		String name(String what) => "${owner.id}~${what}-${(counter++).toString()}";
		if (property == 8) {
			List<AnimationRoleValue> t5136_l = AnimationStates.distinct<AnimationRoleValue>(values, (AnimationValue value) => value is AnimationRoleValue ? value as AnimationRoleValue : null);
			int t5137_n = t5136_l.length;
			for (int t5138_i = 0; t5138_i < t5137_n; t5138_i++) {
				AnimationRoleValue role = t5136_l[t5138_i];
				{
					StateOverlay t5139_new = StateOverlay(name(link ? "link" : "mark"), owner, link ? 1 : 0);
					t5139_new.role = role.role;
					add(t5139_new, (AnimationValue v) => v == role);
				}
			}
		} else if ((property == 9) || (property == 10)) {
			int kind = (property == 9) ? 4 : 5;
			List<AnimationBadge> t5140_l = AnimationStates.distinct<AnimationBadge>(values, (AnimationValue value) => value is AnimationBadge ? value as AnimationBadge : null);
			int t5141_n = t5140_l.length;
			for (int t5142_i = 0; t5142_i < t5141_n; t5142_i++) {
				AnimationBadge badge = t5140_l[t5142_i];
				{
					StateOverlay t5143_new = StateOverlay(name((property == 9) ? "badge" : "count"), owner, kind);
					t5143_new.role = badge.role;
					t5143_new.text = badge.text;
					add(t5143_new, (AnimationValue v) => v == badge);
				}
			}
		} else if (property == 13) {
			List<AnimationNote> t5144_l = AnimationStates.distinct<AnimationNote>(values, (AnimationValue value) => value is AnimationNote ? value as AnimationNote : null);
			int t5145_n = t5144_l.length;
			for (int t5146_i = 0; t5146_i < t5145_n; t5146_i++) {
				AnimationNote note = t5144_l[t5146_i];
				{
					StateOverlay t5147_new = StateOverlay(name("callout"), owner, 6);
					t5147_new.role = note.role;
					t5147_new.text = note.text;
					add(t5147_new, (AnimationValue v) => v == note);
				}
			}
		} else if (property == 23) {
			List<AnimationText> t5148_l = AnimationStates.distinct<AnimationText>(values, (AnimationValue value) => value is AnimationText ? value as AnimationText : null);
			int t5149_n = t5148_l.length;
			for (int t5150_i = 0; t5150_i < t5149_n; t5150_i++) {
				AnimationText text = t5148_l[t5150_i];
				{
					StateOverlay t5151_new = StateOverlay(name("text"), owner, 15);
					t5151_new.text = text.text;
					add(t5151_new, (AnimationValue v) => v == text);
				}
			}
		} else if (property == 24) {
			List<AnimationNumber> t5152_l = AnimationStates.distinct<AnimationNumber>(values, (AnimationValue value) => value is AnimationNumber ? value as AnimationNumber : null);
			int t5153_n = t5152_l.length;
			for (int t5154_i = 0; t5154_i < t5153_n; t5154_i++) {
				AnimationNumber caret = t5152_l[t5154_i];
				{
					StateOverlay t5155_new = StateOverlay(name("caret"), owner, 16);
					t5155_new.characters = caret.value.toInt();
					add(t5155_new, (AnimationValue v) => v == caret);
				}
			}
		} else if ((property == 16) || (property == 17)) {
			bool cut = property == 16;
			add(StateOverlay(name(cut ? "cut" : "ghost"), owner, cut ? 9 : 10), (AnimationValue v) => v is AnimationOn);
		} else if (property == 18) {
			List<int> numbers = <int>[];
			List<AnimationValue> t5156_l = values;
			int t5157_n = t5156_l.length;
			for (int t5158_i = 0; t5158_i < t5157_n; t5158_i++) {
				AnimationValue value = t5156_l[t5158_i];
				{
					AnimationNumber? n = null;
					if ((n = value is AnimationNumber ? value as AnimationNumber : null) != null) {
						numbers.add(n!.value.toInt());
					}
				}
			}
			int most = numbers[0];
			List<int> t5159_l = numbers;
			int t5160_n = t5159_l.length;
			for (int t5161_i = 0; t5161_i < t5160_n; t5161_i++) {
				int number = t5159_l[t5161_i];
				{
					most = math.max(most, number);
				}
			}
			for (int copy = 1; copy <= math.min(most - 1, 3); copy++) {
				int place = copy;
				StateOverlay t5162_new = StateOverlay(name("replica"), owner, 11);
				t5162_new.slot = place;
				add(t5162_new, (AnimationValue v) {
					AnimationNumber? n = null;
					return ((n = v is AnimationNumber ? v as AnimationNumber : null) != null) && (n!.value > (place.toDouble()));
				});
			}
			Set<int> tags = <int>{};
			List<int> t5163_l = numbers;
			int t5164_n = t5163_l.length;
			for (int t5165_i = 0; t5165_i < t5164_n; t5165_i++) {
				int number = t5163_l[t5165_i];
				{
					if ((number <= 1) || (!tags.add(number))) {
						continue;
					}
					int tag = number;
					StateOverlay t5166_new = StateOverlay(name("replicas"), owner, 12);
					t5166_new.text = "\u00d7${tag.toString()}";
					add(t5166_new, (AnimationValue v) {
						AnimationNumber? n = null;
						return ((n = v is AnimationNumber ? v as AnimationNumber : null) != null) && ((n!.value.toInt()) == tag);
					});
				}
			}
		} else {
			Set<int> sizes = <int>{};
			List<AnimationValue> t5167_l = values;
			int t5168_n = t5167_l.length;
			for (int t5169_i = 0; t5169_i < t5168_n; t5169_i++) {
				AnimationValue value = t5167_l[t5169_i];
				{
					AnimationMeter? meter = null;
					if (((meter = value is AnimationMeter ? value as AnimationMeter : null) == null) || (!sizes.add(meter!.slots))) {
						continue;
					}
					int slots = meter!.slots;
					StateOverlay t5170_new = StateOverlay(name("meter"), owner, 2);
					t5170_new.slots = slots;
					add(t5170_new, (AnimationValue v) {
						AnimationMeter? m = null;
						return ((m = v is AnimationMeter ? v as AnimationMeter : null) != null) && (m!.slots == slots);
					});
					for (int slot = 1; slot <= slots; slot++) {
						int place = slot;
						StateOverlay t5171_new = StateOverlay(name("slot"), owner, 3);
						t5171_new.slots = slots;
						t5171_new.slot = slot;
						t5171_new.role = ((slot * 4) > (slots * 3)) ? 2 : 3;
						add(t5171_new, (AnimationValue v) {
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
		List<(TimeSpan, bool)> t5172_l = overlay.changes;
		int t5173_n = t5172_l.length;
		for (int t5174_i = 0; t5174_i < t5173_n; t5174_i++) {
			(TimeSpan, bool) t5175_e = t5172_l[t5174_i];
			TimeSpan at = t5175_e.$1;
			bool now = t5175_e.$2;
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
		AnimationTrack t5176_new = AnimationTrack();
		t5176_new.target = overlay.id;
		t5176_new.elements = <AnimationElement>[element];
		t5176_new.property = 0;
		t5176_new.keyframes = keys;
		t5176_new.begin = keys[0].at;
		t5176_new.end = keys[keys.length - 1].at;
		return t5176_new;
	}
}
