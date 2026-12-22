// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReader {
	static final List<String?> ActionNames = AnimationReader.buildActionNames();
	static final List<String?> StepKeys = List<String?>.of(<String?>[...AnimationReader.ActionNames, "label", "duration", "state"], growable: false);
	static final List<String?> NoteActionKeys = AnimationReader.buildNoteActionKeys();
	static final List<String?> BadgeActionKeys = AnimationReader.buildBadgeActionKeys();
	static final List<String?> CountActionKeys = AnimationReader.buildCountActionKeys();
	static final List<String?> FillActionKeys = AnimationReader.buildFillActionKeys();
	static final List<String?> FocusActionKeys = AnimationReader.buildFocusActionKeys();
	static final List<String?> GroupActionKeys = AnimationReader.buildGroupActionKeys();
	static final List<String?> BecauseActionKeys = AnimationReader.buildBecauseActionKeys();
	static final List<String?> CascadeKeys = AnimationReader.buildCascadeKeys();
	static final List<String?> RetryKeys = AnimationReader.buildRetryKeys();
	static final List<String?> TravelActionKeys = AnimationReader.buildTravelActionKeys();
	static final List<String?> PingActionKeys = AnimationReader.buildPingActionKeys();
	static final List<String?> StreamActionKeys = AnimationReader.buildStreamActionKeys();
	static final List<String?> TryKeys = AnimationReader.buildTryKeys();
	static final List<String?> MoveKeys = AnimationReader.buildMoveKeys();
	static final List<String?> SetActionKeys = AnimationReader.buildSetActionKeys();
	static final TimeSpan StateFade = TimeSpan.fromSecondsDouble(0.3);
	static final TimeSpan ReadingPerWord = TimeSpan.fromSecondsDouble(0.25);
	static final TimeSpan ReadingLeast = TimeSpan.fromSecondsDouble(1.2);
	static final TimeSpan ReadingMost = TimeSpan.fromSecondsLong(5);
	static final Int32List ScreenActions = AnimationReader.buildScreenActions();
	static const String ScreenActionList = "show, hide, highlight, focus, callout, badge, mark, clear, type or press";
	static const String ActionList = "show, hide, highlight, travel, flow, mark, badge, count, fill, clear, focus, callout, group, because, hang, fail, cut, restore, cascade, retry, scale, recover, ghost, ping, stream, draw, erase, run, try, play, note, sweep, move, expand, set or trace";
	static const double SlowSpeed = 2.0;
	static const double FastSpeed = 0.5;
	static const double CutOpacity = 0.35;
	static const double GhostOpacity = 0.4;
	static const int MaxRetries = 10;
	static const int DefaultRetries = 3;
	static const double HangShare = 0.75;
	static const int DefaultSlots = 8;
	static const double FlowSpeed = 45.0;
	static const double FlowDash = 9.0;
	static const double FlowGap = 5.0;
	static const double RunRest = 0.5;
	static const double PulsePeak = 1.12;
	static const double PulseHeld = 1.06;
	static const double PulsePull = 15.0;
	static const double ShowSlide = 40.0;
	static final List<String?> LimitingOptions = AnimationReader.buildLimitingOptions();
	static const String WalkRun = "run";
	static const String WalkSweep = "sweep";
	static const String WalkTravel = "travel";
	static const String WalkPlay = "play";
	static final List<String?> HighlightKinds = AnimationReader.buildHighlightKinds();
	static final List<String?> StandingKeys = List<String?>.of(<String?>[...AnimationReader.HighlightKinds, "as"], growable: false);
	static final TimeSpan HighlightLoop = TimeSpan.fromSecondsLong(4);
	static final TimeSpan HighlightCycle = TimeSpan.fromSecondsLong(2);
	static const double HighlightBreath = 1.05;
	static const double HighlightPull = 10.0;
	static const String PullOnlyRole = "a pie's slice is pulled out rather than ringed, so 'as' shows nothing on it: remove as";
	static const int HighlightAccent = 3;
	static const double WalkReadingPerWord = 0.25;
	static const double WalkReadingLeast = 0.8;
	static const double WalkReadingMost = 4.0;
	static const double FittsStart = 0.25;
	static const double FittsSlope = 0.15;
	static const double MoveLeast = 0.3;
	static const double MoveMost = 1.2;
	static const double Settle = 0.15;
	static const double Click = 0.12;
	static const double BeforeTyping = 0.3;
	static const double AfterTyping = 0.3;
	static const double TypingMean = 0.18;
	static const double TypingSpread = 0.08;
	static const double TypingPause = 0.12;
	static const double SelectOpens = 0.4;
	static const double TabStep = 0.35;
	static const double AfterPress = 0.3;
	static const double PointerFade = 0.3;
	static const double PressedScale = 0.96;
	static const double CaretBlink = 0.5;
	static const int WalkSeed = 1;
	static final List<String?> TypeKeys = AnimationReader.buildTypeKeys();
	double _pace = 1.0;
	bool _pointer = true;
	static const String PointerLayer = "pointer";
	static const String PropertyList = "opacity, translate, scale, fill, stroke, stroke-width, dash, travel, role, badge, count, meter, focus, callout, group, because, cut, ghost, replicas, note, sweep, move or value";
	static const String RoleForms = "write ok, fail, warn or info";
	static const String TimeForms = "write a time such as 0.5s or 500ms, or a track's begin or end such as intro.end + 0.2s";
	static const String EaseForms = "write linear, ease, ease-in, ease-out, ease-in-out or cubic-bezier(x1, y1, x2, y2) with x1 and x2 from 0 to 1";
	static final List<String?> BlockKeys = AnimationReader.buildBlockKeys();
	static final List<String?> PropertyNames = AnimationReader.buildPropertyNames();
	static final List<String?> RoleNames = AnimationReader.buildRoleNames();
	static final List<String?> BadgeKeys = AnimationReader.buildBadgeKeys();
	static final List<String?> GroupKeys = AnimationReader.buildGroupKeys();
	static final List<String?> FocusValues = AnimationReader.buildFocusValues();
	static final List<String?> CountKeys = AnimationReader.buildCountKeys();
	static final List<String?> TrackKeys = List<String?>.of(<String?>["id", "target", ...AnimationReader.PropertyNames], growable: false);
	static final List<String?> KeyframeKeys = AnimationReader.buildKeyframeKeys();
	static final List<String?> TravelKeys = AnimationReader.buildTravelKeys();
	static final List<String?> EndNames = AnimationReader.buildEndNames();
	static final List<String?> RateNames = AnimationReader.buildRateNames();
	static final List<String?> DotKeys = AnimationReader.buildDotKeys();
	static final List<String?> HighlightKeys = AnimationReader.buildHighlightKeys();
	static final List<String?> DashKeys = AnimationReader.buildDashKeys();
	static final List<String?> MarkKeys = AnimationReader.buildMarkKeys();
	static final List<String?> EndingKeys = AnimationReader.buildEndingKeys();
	static final List<String?> Presets = AnimationReader.buildPresets();
	static const String PresetList = "walk, build, tour, point, flow or auto";
	static final List<String?> EaseNames = AnimationReader.buildEaseNames();
	YamlSpans? _spans = null;
	late AnimationScope _scope;
	late final List<ScreenState> _screenStates;
	DiagramOrder? _order = null;
	late final ResourceLimits _limits;
	Checkpoint _checkpoint = Checkpoint();
	final List<AnimationProblem> _problems = <AnimationProblem>[];
	final List<AnimationReaderTrackDraft> _tracks = <AnimationReaderTrackDraft>[];
	final List<AnimationReaderMarkDraft> _marks = <AnimationReaderMarkDraft>[];
	final Map<String, AnimationReaderTrackDraft> _ids = <String, AnimationReaderTrackDraft>{};
	final Map<String, List<AnimationReaderTrackDraft>> _byTarget = <String, List<AnimationReaderTrackDraft>>{};
	final Map<String, AnimationToken> _tokens = <String, AnimationToken>{};
	bool _loop = true;
	TimeSpan? _duration = null;
	TimeSpan? _stepDuration = null;
	TimeSpan? _hold = null;
	TimeSpan? _intro = null;
	AnimationReaderNode? _introNode = null;
	TimeSpan _expandedIntro = TimeSpan();
	TimeSpan _sharedEnd = TimeSpan();
	(int, int) _used = (0, 0);
	(int, int) _counted = (0, 0);
	bool _exceeded = false;
	static const int MaxReplicas = 99;
	static const int MaxMeterSlots = 64;
	static const double MaxCount = 1000000000000000.0;

	AnimationReader(YamlSpans? spans, AnimationScope scope, DiagramOrder? order, ResourceLimits limits, Checkpoint checkpoint) {
		this._spans = spans;
		this._screenStates = scope.states;
		this._scope = (this._screenStates.length > 0) ? this._screenStates[0].scope : scope;
		this._order = order;
		this._limits = limits;
		this._checkpoint = checkpoint;
	}

	static List<String?> buildActionNames() {
		return <String?>["show", "hide", "highlight", "travel", "flow", "mark", "badge", "count", "fill", "clear", "focus", "callout", "group", "because", "hang", "fail", "cut", "restore", "cascade", "retry", "scale", "recover", "ghost", "ping", "stream", "draw", "erase", "run", "try", "play", "note", "sweep", "move", "expand", "set", "trace", "type", "press"];
	}

	static List<String?> buildNoteActionKeys() {
		return <String?>["span", "text", "as"];
	}

	static List<String?> buildBadgeActionKeys() {
		return <String?>["at", "text", "as"];
	}

	static List<String?> buildCountActionKeys() {
		return <String?>["at", "from", "to", "unit", "as"];
	}

	static List<String?> buildFillActionKeys() {
		return <String?>["at", "value"];
	}

	static List<String?> buildFocusActionKeys() {
		return <String?>["at", "close"];
	}

	static List<String?> buildGroupActionKeys() {
		return <String?>["nodes", "label", "as"];
	}

	static List<String?> buildBecauseActionKeys() {
		return <String?>["route", "text", "as"];
	}

	static List<String?> buildCascadeKeys() {
		return <String?>["route", "reason"];
	}

	static List<String?> buildRetryKeys() {
		return <String?>["route", "times", "backoff", "succeeds"];
	}

	static List<String?> buildTravelActionKeys() {
		return <String?>["route", "from", "to", "token", "becomes", "as", "each", "ends", "speed"];
	}

	static List<String?> buildPingActionKeys() {
		return <String?>["route", "from", "to", "request", "reply", "as", "speed"];
	}

	static List<String?> buildStreamActionKeys() {
		return <String?>["route", "from", "to", "rate", "always"];
	}

	static List<String?> buildTryKeys() {
		return <String?>["route", "reason"];
	}

	static List<String?> buildMoveKeys() {
		return <String?>["cards", "to"];
	}

	static List<String?> buildSetActionKeys() {
		return <String?>["bar", "value"];
	}

	static Int32List buildScreenActions() {
		return Int32List.fromList([0, 1, 2, 10, 11, 6, 5, 9, 36, 37]);
	}

	MermaidValue? expandBlock(AnimationReaderNode root) {
		if ((!this._scope.animated) || (this._order == null)) {
			return null;
		}
		AnimationReaderExpansion? expansion;
		AnimationReaderBlockParts? parts = null;
		List<AnimationReaderEndingDraft> endings = <AnimationReaderEndingDraft>[];
		String t3403_p;
		MermaidValue t3401_p;
		AnimationReaderNode? t3404_p = null;
		if (((((t3401_p = root.value) != null) && (t3401_p.kind == 3)) && (((t3403_p = t3401_p.string) == "auto") || (t3403_p == "point"))) && ((t3404_p = this.pointHighlights(root, null)) != null)) {
			this._hold = this._hold ?? TimeSpan.zero;
			expansion = this.highlight(null, t3404_p!, AnimationReaderBlockParts());
		} else if ((root.value.kind == 3) && (SpanIndexOf.indexOfStringSpanString(AnimationReader.Presets, 0, AnimationReader.Presets.length, root.value.string) >= 0)) {
			expansion = this.expandPreset(root, root.value.string, null);
		} else if (root.value.kind == 5) {
			parts = this.readOptions(root);
			AnimationReaderNode? t3405_p;
			endings = ((t3405_p = parts!.endings) != null) ? this.readEndingList(t3405_p!, parts!.marks != null) : (<AnimationReaderEndingDraft>[]);
			expansion = this.expandBasic(parts!, (endings.length > 0) ? endings[0] : null);
			if ((expansion == null) && endings.any((AnimationReaderEndingDraft e) => e.steps != null)) {
				expansion = AnimationReaderExpansion(<AnimationReaderGeneratedTrack>[], <AnimationReaderNode>[], TimeSpan.zero, 0, TimeSpan());
			}
		} else {
			return null;
		}
		if (expansion == null) {
			return null;
		}
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		TimeSpan? t3406_p;
		if ((t3406_p = this._duration) != null) {
			entries["duration"] = AnimationReader.time(t3406_p!);
		}
		if (!this._loop) {
			entries["loop"] = MermaidValue.false_;
		}
		if ((this._hold != null) || (this._stepDuration != null)) {
			entries["hold"] = AnimationReader.time(this.hold);
		}
		TimeSpan t3407_p;
		if ((t3407_p = this._intro ?? (((parts == null) || (parts!.marks == null)) ? expansion!.intro : TimeSpan.zero)).ticks > 0) {
			entries["intro"] = AnimationReader.time(t3407_p);
		}
		if (endings.length > 0) {
			this.expandEndings(entries, parts!, endings, expansion!);
			return MermaidValue.fromEntries(entries);
		}
		List<MermaidValue> tracks = AnimationReader.valuesList(this.kept(expansion!.tracks, <AnimationReaderNode?>[(parts == null) ? null : parts!.tracks]));
		AnimationReaderNode? t3409_p = null;
		if ((parts != null) && ((t3409_p = parts!.tracks) != null)) {
			listAddRange(tracks, t3409_p!.value.items);
		}
		if (tracks.length > 0) {
			entries["tracks"] = MermaidValue.fromItems(tracks);
		}
		AnimationReaderNode? t3410_p = null;
		List<MermaidValue> marks = ((parts != null) && ((t3410_p = parts!.marks) != null)) ? (<MermaidValue>[...t3410_p!.value.items]) : AnimationReader.valuesListIntInt(expansion!.marks, 0, expansion!.marks.length);
		if (marks.length > 0) {
			entries["marks"] = MermaidValue.fromItems(marks);
		}
		return MermaidValue.fromEntries(entries);
	}

	void expandEndings(Map<String, MermaidValue> entries, AnimationReaderBlockParts parts, List<AnimationReaderEndingDraft> endings, AnimationReaderExpansion first) {
		AnimationReaderNode? t3411_p;
		List<MermaidValue> shared = ((t3411_p = parts.marks) != null) ? (<MermaidValue>[...t3411_p!.value.items]) : AnimationReader.valuesListIntInt(first.marks, 0, first.shared);
		if (shared.length > 0) {
			entries["marks"] = MermaidValue.fromItems(shared);
		}
		List<MermaidValue> written = <MermaidValue>[];
		for (int i = 0; i < endings.length; i++) {
			this._checkpoint.check(0, 0);
			AnimationReaderEndingDraft ending = endings[i];
			AnimationReaderExpansion? expansion = (i == 0) ? first : this.expandBasic(parts, ending);
			Map<String, MermaidValue> item = <String, MermaidValue>{};
			item["name"] = MermaidValue.fromString(ending.name);
			int? t3412_p;
			if ((t3412_p = ending.role) != null) {
				item["as"] = MermaidValue.fromString(AnimationReader.RoleNames[t3412_p!]!);
			}
			List<MermaidValue> tracks = (expansion == null) ? (<MermaidValue>[]) : AnimationReader.valuesList(this.kept(expansion!.tracks, <AnimationReaderNode?>[parts.tracks, ending.tracks]));
			listAddRange(tracks, (parts.tracks == null) ? (<MermaidValue>[]) : parts.tracks!.value.items);
			listAddRange(tracks, (ending.tracks == null) ? (<MermaidValue>[]) : ending.tracks!.value.items);
			if (tracks.length > 0) {
				item["tracks"] = MermaidValue.fromItems(tracks);
			}
			AnimationReaderNode? t3413_p;
			List<MermaidValue> marks = ((t3413_p = ending.marks) != null) ? (<MermaidValue>[...t3413_p!.value.items]) : ((expansion == null) ? (<MermaidValue>[]) : AnimationReader.valuesListIntInt(expansion!.marks, expansion!.shared, expansion!.marks.length));
			if ((marks.length > 0) || (tracks.length == 0)) {
				item["marks"] = MermaidValue.fromItems(marks);
			}
			written.add(MermaidValue.fromEntries(item));
		}
		entries["endings"] = MermaidValue.fromItems(written);
	}

	AnimationReaderExpansion? expandBasic(AnimationReaderBlockParts parts, AnimationReaderEndingDraft? ending) {
		AnimationReaderExpansion? expansion = this.expandSteps(parts, ending);
		AnimationReaderNode? t3414_p;
		return ((t3414_p = parts.highlights) != null) ? this.highlight(expansion, t3414_p!, parts) : expansion;
	}

	AnimationReaderExpansion? expandSteps(AnimationReaderBlockParts parts, AnimationReaderEndingDraft? ending) {
		AnimationReaderNode? t3415_p;
		if ((t3415_p = parts.preset) != null) {
			if ((t3415_p!.value.kind == 3) && (SpanIndexOf.indexOfStringSpanString(AnimationReader.Presets, 0, AnimationReader.Presets.length, t3415_p!.value.string) >= 0)) {
				return this.expandPreset(t3415_p!, t3415_p!.value.string, parts.options);
			}
			String? text = null;
			this.report(5, t3415_p!, "${AnimationReader.describe(t3415_p!.value)} is not a preset: write walk, build, tour, point, flow or auto", ((text = AnimationReader.scalar(t3415_p!.value)) != null) ? Suggestions.closest(text!, AnimationReader.Presets.cast<String>()) : null, false);
			return null;
		}
		if (ending == null) {
			AnimationReaderNode? t3417_p;
			return ((t3417_p = parts.steps) != null) ? this.generate(this.readSteps(t3417_p!, 0), null) : null;
		}
		if ((parts.steps == null) && (ending!.steps == null)) {
			return null;
		}
		AnimationReaderNode? t3418_p;
		List<AnimationReaderStepDraft> all = ((t3418_p = parts.steps) != null) ? this.readSteps(t3418_p!, 0) : (<AnimationReaderStepDraft>[]);
		int shared = all.length;
		AnimationReaderNode? t3419_p;
		if ((t3419_p = ending!.steps) != null) {
			listAddRange(all, this.readSteps(t3419_p!, AnimationReader.stateAfter(all)));
		}
		return this.generate(all, shared);
	}

	AnimationReaderExpansion expandPreset(AnimationReaderNode node, String name, Map<String, AnimationReaderNode>? options) {
		if ((!this._scope.animated) || (this._order == null)) {
			this.report(6, node, "the ${this._scope.typeName} diagram has no natural order yet, so the preset '${name}' animates nothing: remove it, or write tracks", null, false);
			return AnimationReaderExpansion(<AnimationReaderGeneratedTrack>[], <AnimationReaderNode>[], TimeSpan.zero, 0, TimeSpan());
		}
		options = options ?? (<String, AnimationReaderNode>{});
		if (this._scope.screen && (name == "flow")) {
			this.report(6, node, "flow runs along links, and a ${this._scope.typeName} has none: write walk, tour, build or point", null, false);
			return AnimationReaderExpansion(<AnimationReaderGeneratedTrack>[], <AnimationReaderNode>[], TimeSpan.zero, 0, TimeSpan());
		}
		if (name == "auto") {
			String picked = this._order!.auto();
			if (!((picked == "build") || (picked == "point"))) {
				int reported = this._problems.length;
				List<AnimationReaderStepDraft> steps = this.presetSteps(node, picked, options!);
				if (steps.length > 0) {
					return this.generate(steps, null);
				}
				ListMembers.removeRange<AnimationProblem>(this._problems, reported, this._problems.length - reported);
			}
			return this.generate(this.presetSteps(node, "build", options!), null);
		}
		if (name == "point") {
			this.report(6, node, this._scope.screen ? "the ${this._scope.typeName} has nothing for the preset 'point' to pick, so it animates nothing: name the boxes to light with only, such as only: [Save changes]" : "the ${this._scope.typeName} has nothing for the preset 'point' to pick, so it animates nothing: name a target with only, such as only: [API], or a route with path, such as path: Client -> API", null, false);
			return AnimationReaderExpansion(<AnimationReaderGeneratedTrack>[], <AnimationReaderNode>[], TimeSpan.zero, 0, TimeSpan());
		}
		int before = this._problems.length;
		List<AnimationReaderStepDraft> played = this.presetSteps(node, name, options!);
		if (played.length > 0) {
			return this.generate(played, null);
		}
		String? nothing = null;
		if ((nothing = this.nothingToPlay(name, options!, before)) != null) {
			this.report(6, node, nothing!, null, false);
		}
		return AnimationReaderExpansion(<AnimationReaderGeneratedTrack>[], <AnimationReaderNode>[], TimeSpan.zero, 0, TimeSpan());
	}

	static List<String?> buildLimitingOptions() {
		return <String?>["path", "only", "from"];
	}

	String? nothingToPlay(String name, Map<String, AnimationReaderNode> options, int before) {
		List<String> limits = <String>[];
		List<String?> t3421_a = AnimationReader.LimitingOptions;
		int t3422_o = 0;
		int t3423_n = AnimationReader.LimitingOptions.length;
		for (int t3424_i = 0; t3424_i < t3423_n; t3424_i++) {
			String option = t3421_a[t3422_o + t3424_i]!;
			{
				if (options.containsKey(option)) {
					limits.add(option);
				}
			}
		}
		if ((limits.length > 0) && this.plays(name)) {
			for (int i = math.max(0, before); i < this._problems.length; i++) {
				if (this._problems[i].severity == 0) {
					return null;
				}
			}
			List<String> quoted = <String>[];
			List<String> t3425_l = limits;
			int t3426_n = t3425_l.length;
			for (int t3427_i = 0; t3427_i < t3426_n; t3427_i++) {
				String limit = t3425_l[t3427_i];
				{
					quoted.add("'${limit}'");
				}
			}
			String named = (limits.length == 1) ? "'${limits[0]}' leaves" : "${AnimationReader.joined(quoted, "and")} leave";
			String them = (limits.length == 1) ? "it" : "them";
			return "${named} ${name} nothing to play on this ${this._scope.typeName}: change ${them}, or remove ${them}";
		}
		String kind = (name == "walk") ? (this._scope.screen ? "walk" : this.walkKind()) : name;
		String reason = (kind == "walk") ? "which has no control with a value to type or press" : ((kind == "run") ? "which has no transitions" : ((kind == "sweep") ? "which has no tasks" : (((kind == "play") && this._scope.sequence) ? "which has no messages" : (((kind == "play") && this._scope.lands) ? "which has no commits" : ((((kind == "travel") || (kind == "play")) || (kind == "flow")) ? "which has no links" : ((kind == "tour") ? "which has no parts to light" : "which has nothing to show"))))));
		List<String> playing = <String>[];
		List<String?> t3428_a = AnimationReader.Presets;
		int t3429_o = 0;
		int t3430_n = AnimationReader.Presets.length;
		for (int t3431_i = 0; t3431_i < t3430_n; t3431_i++) {
			String preset = t3428_a[t3429_o + t3431_i]!;
			{
				if (((preset != name) && (preset != "auto")) && this.plays(preset)) {
					playing.add(preset);
				}
			}
		}
		String write = (playing.length > 0) ? "write ${AnimationReader.joined(playing, "or")}" : "write steps or tracks, or remove it";
		return "${name} has nothing to play on this ${this._scope.typeName}, ${reason}: ${write}";
	}

	static String joined(List<String> words, String last) {
		return (words.length == 1) ? words[0] : "${StringJoin.joinStringIEnumerable(", ", ListMembers.getRange<String>(words, 0, words.length - 1))} ${last} ${words[words.length - 1]}";
	}

	bool plays(String name) {
		if (name == "point") {
			return this._order!.point() != null;
		}
		int reported = this._problems.length;
		bool plays = this.presetSteps(AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(MermaidValue.fromString(name), YamlSpan(), "", YamlSpan()), name, <String, AnimationReaderNode>{}).length > 0;
		ListMembers.removeRange<AnimationProblem>(this._problems, reported, this._problems.length - reported);
		return plays;
	}

	List<AnimationReaderStepDraft> presetSteps(AnimationReaderNode node, String name, Map<String, AnimationReaderNode> options) {
		if ((name == "walk") && this._scope.screen) {
			return this.walkSteps(node, options);
		}
		String kind = (name == "walk") ? this.walkKind() : name;
		List<AnimationReaderNode?> onlyNode = List<AnimationReaderNode?>.filled(1, null);
		Set<AnimationElement>? only = (dictionaryTryGetValue<String, AnimationReaderNode>(options, "only", onlyNode, AnimationReaderNode())) ? this.readOnly(onlyNode[0]!) : null;
		bool keep(ScopeElement element) => (only == null) || only!.contains(element.element);
		List<ScopeElement> keeping(List<ScopeElement> elements, bool Function(ScopeElement)? where) {
			List<ScopeElement> kept = <ScopeElement>[];
			List<ScopeElement> t3432_l = elements;
			int t3433_n = t3432_l.length;
			for (int t3434_i = 0; t3434_i < t3433_n; t3434_i++) {
				ScopeElement element = t3432_l[t3434_i];
				{
					if (((where == null) || where!(element)) && keep(element)) {
						kept.add(element);
					}
				}
			}
			return kept;
		}
		bool keepsAll(List<ScopeElement> elements) {
			List<ScopeElement> t3435_l = elements;
			int t3436_n = t3435_l.length;
			for (int t3437_i = 0; t3437_i < t3436_n; t3437_i++) {
				ScopeElement element = t3435_l[t3437_i];
				{
					if (!keep(element)) {
						return false;
					}
				}
			}
			return true;
		}
		List<AnimationReaderTargetDraft> hopFn(ScopeHop hop) => keepsAll(hop.links) ? (<AnimationReaderTargetDraft>[AnimationReaderTargetDraft(hop.target, <ScopeElement>[...hop.links], null, 0, hop.reply)]) : this.targets(keeping(hop.links, null));
		List<AnimationReaderNode?> pathNode = List<AnimationReaderNode?>.filled(1, null);
		AnimationReaderPathDraft? path = (dictionaryTryGetValue<String, AnimationReaderNode>(options, "path", pathNode, AnimationReaderNode())) ? this.readPath(pathNode[0]!) : null;
		List<AnimationReaderNode?> fromNode = List<AnimationReaderNode?>.filled(1, null);
		String? from = (dictionaryTryGetValue<String, AnimationReaderNode>(options, "from", fromNode, AnimationReaderNode())) ? this.readFrom(fromNode[0]!, name, kind, path != null) : null;
		List<String>? route = null;
		if (((kind == "flow") && (path == null)) && ((route = this._order!.flowPath()) != null)) {
			path = this.pathOf(route!);
		}
		bool reveal = this.readReveal(options, name, kind);
		AnimationOrder order = this._order!.natural(from);
		List<AnimationReaderStepDraft> steps = <AnimationReaderStepDraft>[];
		void stepOf(int kind, List<AnimationReaderTargetDraft> targets) {
			if (targets.length > 0) {
				steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[AnimationReaderActionDraft(kind, node, targets, null, null)], null));
			}
		}
		void step(int kind, List<ScopeElement> elements, bool Function(ScopeElement)? where) => stepOf(kind, this.targets(keeping(elements, where)));
		void caption(String? label) {
			if ((steps.length > 0) && (!CharIsWhiteSpace.isNullOrWhiteSpace(label))) {
				AnimationReaderStepDraft captioned = steps[steps.length - 1].copy();
				captioned.label = label!;
				steps[steps.length - 1] = captioned;
			}
		}
		void tourStep(List<AnimationReaderTargetDraft> part_) {
			if (part_.length > 0) {
				AnimationReaderActionDraft focus = AnimationReaderActionDraft(10, node, part_, AnimationReaderStateDraft(), null);
				steps.add(AnimationReaderStepDraft(node, null, null, this._scope.screen ? (<AnimationReaderActionDraft>[focus]) : (<AnimationReaderActionDraft>[focus, AnimationReaderActionDraft(2, node, part_, null, null)]), null));
			}
		}
		void runStep(AnimationReaderTargetDraft transition) {
			AnimationReaderMessageDraft message = AnimationReaderMessageDraft();
			message.speed = 1.5;
			steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[AnimationReaderActionDraft(27, node, <AnimationReaderTargetDraft>[transition], null, message)], null));
		}
		bool nodesOfPath = (path != null) && (path!.nodes[0].element.kind != 3);
		AnimationPlan? plan = null;
		String t3439_s = kind;
		if ((t3439_s == "build") && (path != null)) {
			Set<String> shown = <String>{};
			if (nodesOfPath) {
				shown.add(path!.nodes[0].element.id);
				step(0, <ScopeElement>[path!.nodes[0]], null);
			}
			List<ScopeHop> t3440_l = path!.hops;
			int t3441_n = t3440_l.length;
			for (int t3442_i = 0; t3442_i < t3441_n; t3442_i++) {
				ScopeHop hop = t3440_l[t3442_i];
				{
					stepOf(0, (nodesOfPath && shown.add(hop.to.element.id)) ? (<AnimationReaderTargetDraft>[...this.targets(keeping(<ScopeElement>[hop.to], null)), ...hopFn(hop)]) : hopFn(hop));
				}
			}
		} else if ((t3439_s == "build") && (this._scope.values.length > 0)) {
			List<List<ScopeElement>> t3443_l = order.positions;
			int t3444_n = t3443_l.length;
			for (int t3445_i = 0; t3445_i < t3444_n; t3445_i++) {
				List<ScopeElement> position = t3443_l[t3445_i];
				{
					this._checkpoint.check(0, 0);
					List<AnimationReaderActionDraft> actions = <AnimationReaderActionDraft>[];
					List<AnimationReaderTargetDraft> t3446_l = this.targets(keeping(position, (ScopeElement e) => this._scope.values.containsKey(e.element.id)));
					int t3447_n = t3446_l.length;
					for (int t3448_i = 0; t3448_i < t3447_n; t3448_i++) {
						AnimationReaderTargetDraft t = t3446_l[t3448_i];
						{
							AnimationReaderStateDraft state = AnimationReaderStateDraft();
							state.from = 0.0;
							state.to = dictionaryGet<String, double>(this._scope.values, t.elements[0].element.id);
							actions.add(AnimationReaderActionDraft(34, node, <AnimationReaderTargetDraft>[t], state, null));
						}
					}
					List<AnimationReaderTargetDraft>? shownTargets = null;
					if (((shownTargets = this.targets(keeping(position, (ScopeElement e) => !this._scope.values.containsKey(e.element.id)))) != null) && (shownTargets!.length > 0)) {
						actions.add(AnimationReaderActionDraft(0, node, shownTargets!, null, null));
					}
					if (actions.length > 0) {
						steps.add(AnimationReaderStepDraft(node, null, null, actions, null));
					}
				}
			}
		} else if ((t3439_s == "build") && (this._scope.branches.length > 0)) {
			List<List<ScopeElement>> t3451_l = order.positions;
			int t3452_n = t3451_l.length;
			for (int t3453_i = 0; t3453_i < t3452_n; t3453_i++) {
				List<ScopeElement> position = t3451_l[t3453_i];
				{
					this._checkpoint.check(0, 0);
					List<AnimationReaderActionDraft> actions = <AnimationReaderActionDraft>[];
					List<AnimationReaderTargetDraft>? nodes = null;
					if (((nodes = this.targets(keeping(position, (ScopeElement e) => e.element.kind != 2))) != null) && (nodes!.length > 0)) {
						actions.add(AnimationReaderActionDraft(0, node, nodes!, null, null));
					}
					List<AnimationReaderTargetDraft>? links = null;
					if (((links = this.targets(keeping(position, (ScopeElement e) => e.element.kind == 2))) != null) && (links!.length > 0)) {
						actions.add(AnimationReaderActionDraft(25, node, links!, null, null));
					}
					if (actions.length > 0) {
						steps.add(AnimationReaderStepDraft(node, null, null, actions, null));
					}
				}
			}
		} else if (t3439_s == "build") {
			List<List<ScopeElement>> t3458_l = order.positions;
			int t3459_n = t3458_l.length;
			for (int t3460_i = 0; t3460_i < t3459_n; t3460_i++) {
				List<ScopeElement> position = t3458_l[t3460_i];
				{
					this._checkpoint.check(0, 0);
					step(0, position, null);
				}
			}
		} else if ((t3439_s == "travel") && reveal) {
			listAddRange(steps, this.revealSteps(node, order, path, (ScopeElement t3461_v) => keep(t3461_v), (ScopeHop t3462_v) => hopFn(t3462_v)));
		} else if ((t3439_s == "travel") && (path != null)) {
			List<ScopeHop> t3463_l = path!.hops;
			int t3464_n = t3463_l.length;
			for (int t3465_i = 0; t3465_i < t3464_n; t3465_i++) {
				ScopeHop hop = t3463_l[t3465_i];
				{
					stepOf(3, hopFn(hop));
				}
			}
		} else if (t3439_s == "travel") {
			Set<String> traced = <String>{};
			List<ScopeElement> t3467_l = this.connected(order, (ScopeElement t3466_v) => keep(t3466_v));
			int t3468_n = t3467_l.length;
			for (int t3469_i = 0; t3469_i < t3468_n; t3469_i++) {
				ScopeElement edge = t3467_l[t3469_i];
				{
					this._checkpoint.check(0, 0);
					if (traced.add(AnimationReader.targetOf(edge))) {
						step(3, <ScopeElement>[edge], null);
					}
				}
			}
		} else if ((t3439_s == "play") && (path != null)) {
			List<ScopeHop> t3470_l = path!.hops;
			int t3471_n = t3470_l.length;
			for (int t3472_i = 0; t3472_i < t3471_n; t3472_i++) {
				ScopeHop hop = t3470_l[t3472_i];
				{
					stepOf(reveal ? 29 : 3, hopFn(hop));
				}
			}
		} else if ((t3439_s == "play") && (this._scope.sequence && (!reveal))) {
			List<List<ScopeElement>> t3473_l = order.positions;
			int t3474_n = t3473_l.length;
			for (int t3475_i = 0; t3475_i < t3474_n; t3475_i++) {
				List<ScopeElement> position = t3473_l[t3475_i];
				{
					this._checkpoint.check(0, 0);
					step(3, position, (ScopeElement e) => e.element.kind == 4);
				}
			}
		} else if ((t3439_s == "play") && this._scope.sequence) {
			List<List<ScopeElement>> t3476_l = order.positions;
			int t3477_n = t3476_l.length;
			for (int t3478_i = 0; t3478_i < t3477_n; t3478_i++) {
				List<ScopeElement> position = t3476_l[t3478_i];
				{
					this._checkpoint.check(0, 0);
					List<AnimationReaderTargetDraft> links = this.targets(keeping(position, (ScopeElement e) => e.element.kind == 4));
					List<AnimationReaderTargetDraft> shownWith = this.targets(keeping(position, (ScopeElement e) => e.element.kind != 4));
					if (links.length == 0) {
						stepOf(0, shownWith);
						continue;
					}
					List<AnimationReaderActionDraft> actions = <AnimationReaderActionDraft>[AnimationReaderActionDraft(29, node, links, null, null)];
					if (shownWith.length > 0) {
						actions.add(AnimationReaderActionDraft(0, node, shownWith, null, null));
					}
					steps.add(AnimationReaderStepDraft(node, null, null, actions, null));
				}
			}
		} else if ((t3439_s == "play") && this._scope.lands) {
			List<List<ScopeElement>> t3479_l = order.positions;
			int t3480_n = t3479_l.length;
			for (int t3481_i = 0; t3481_i < t3480_n; t3481_i++) {
				List<ScopeElement> position = t3479_l[t3481_i];
				{
					this._checkpoint.check(0, 0);
					step(29, position, (ScopeElement e) => e.element.kind == 0);
				}
			}
		} else if (t3439_s == "play") {
			Set<String> drawn = <String>{};
			List<ScopeElement> t3482_l = order.edges;
			int t3483_n = t3482_l.length;
			for (int t3484_i = 0; t3484_i < t3483_n; t3484_i++) {
				ScopeElement edge = t3482_l[t3484_i];
				{
					this._checkpoint.check(0, 0);
					if (drawn.add(AnimationReader.targetOf(edge))) {
						step(29, <ScopeElement>[edge], null);
					}
				}
			}
		} else if ((t3439_s == "flow") && (path != null)) {
			Set<AnimationElement> flowing = <AnimationElement>{};
			List<AnimationReaderTargetDraft> flows = <AnimationReaderTargetDraft>[];
			List<ScopeHop> t3485_l = path!.hops;
			int t3486_n = t3485_l.length;
			for (int t3487_i = 0; t3487_i < t3486_n; t3487_i++) {
				ScopeHop hop = t3485_l[t3487_i];
				{
					List<AnimationReaderTargetDraft> t3488_l = hopFn(hop);
					int t3489_n = t3488_l.length;
					for (int t3490_i = 0; t3490_i < t3489_n; t3490_i++) {
						AnimationReaderTargetDraft t = t3488_l[t3490_i];
						{
							int added = 0;
							List<ScopeElement> t3491_l = t.elements;
							int t3492_n = t3491_l.length;
							for (int t3493_i = 0; t3493_i < t3492_n; t3493_i++) {
								ScopeElement e = t3491_l[t3493_i];
								{
									if (flowing.add(e.element)) {
										added++;
									}
								}
							}
							if (added > 0) {
								flows.add(t);
							}
						}
					}
				}
			}
			stepOf(4, flows);
			caption("${path!.nodes[0].label} \u2192 ${path!.nodes[path!.nodes.length - 1].label}");
		} else if (t3439_s == "flow") {
			step(4, order.edges, null);
			caption(this._scope.title);
		} else if ((t3439_s == "tour") && ((path != null) && nodesOfPath)) {
			List<ScopeElement> t3494_l = path!.nodes;
			int t3495_n = t3494_l.length;
			for (int t3496_i = 0; t3496_i < t3495_n; t3496_i++) {
				ScopeElement element = t3494_l[t3496_i];
				{
					tourStep(this.targets(keeping(<ScopeElement>[element], null)));
				}
			}
		} else if ((t3439_s == "tour") && (path != null)) {
			List<ScopeHop> t3497_l = path!.hops;
			int t3498_n = t3497_l.length;
			for (int t3499_i = 0; t3499_i < t3498_n; t3499_i++) {
				ScopeHop hop = t3497_l[t3499_i];
				{
					tourStep(hopFn(hop));
				}
			}
		} else if ((t3439_s == "tour") && ((this._screenStates.length > 1) && (only == null))) {
			for (int state = 0; state < this._screenStates.length; state++) {
				steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[], state));
			}
		} else if ((t3439_s == "tour") && (this._scope.screen && (only != null))) {
			List<ScopeElement> t3500_l = keeping(this._scope.elements, null);
			int t3501_n = t3500_l.length;
			for (int t3502_i = 0; t3502_i < t3501_n; t3502_i++) {
				ScopeElement element = t3500_l[t3502_i];
				{
					tourStep(this.targets(<ScopeElement>[element]));
				}
			}
		} else if (t3439_s == "tour") {
			List<List<ScopeElement>> t3503_l = this.tourParts(order);
			int t3504_n = t3503_l.length;
			for (int t3505_i = 0; t3505_i < t3504_n; t3505_i++) {
				List<ScopeElement> part_ = t3503_l[t3505_i];
				{
					this._checkpoint.check(0, 0);
					tourStep(this.targets(keeping(part_, null)));
				}
			}
		} else if ((t3439_s == "run") && (path != null)) {
			List<ScopeHop> t3506_l = path!.hops;
			int t3507_n = t3506_l.length;
			for (int t3508_i = 0; t3508_i < t3507_n; t3508_i++) {
				ScopeHop hop = t3506_l[t3508_i];
				{
					if (hop.reply || (!keepsAll(hop.links))) {
						continue;
					}
					runStep(AnimationReaderTargetDraft(hop.target, <ScopeElement>[...hop.links], ScopeRoute(<ScopeHop>[hop], null), 0, false));
				}
			}
		} else if (t3439_s == "run") {
			List<ScopeElement> t3509_l = order.edges;
			int t3510_n = t3509_l.length;
			for (int t3511_i = 0; t3511_i < t3510_n; t3511_i++) {
				ScopeElement transition = t3509_l[t3511_i];
				{
					if (!keep(transition)) {
						continue;
					}
					this._checkpoint.check(0, 0);
					String? source = null;
					ScopeElement? first = null;
					String? reached = null;
					ScopeElement? next = null;
					if (((((source = transition.from) != null) && ((first = this._scope.find(source!)) != null)) && ((reached = transition.to) != null)) && ((next = this._scope.find(reached!)) != null)) {
						ScopeHop hop = ScopeHop(first!, next!, <ScopeElement>[transition], false, null);
						runStep(AnimationReaderTargetDraft(this._scope.nameOf(transition), <ScopeElement>[transition], ScopeRoute(<ScopeHop>[hop], null), 0, false));
					}
				}
			}
		} else if ((t3439_s == "sweep") && ((plan = this._scope.plan) != null)) {
			List<double> starts = <double>[];
			List<List<ScopeElement>> t3517_l = order.positions;
			int t3518_n = t3517_l.length;
			for (int t3519_i = 0; t3519_i < t3518_n; t3519_i++) {
				List<ScopeElement> position = t3517_l[t3519_i];
				{
					double start = AnimationReader.earliestStart(plan!, position);
					if (start.isFinite) {
						starts.add(start);
					}
				}
			}
			for (int k = 0; k < starts.length; k++) {
				double to = ((k + 1) < starts.length) ? starts[k + 1] : plan!.end;
				AnimationReaderStateDraft state = AnimationReaderStateDraft();
				state.date = to;
				steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[AnimationReaderActionDraft(31, node, <AnimationReaderTargetDraft>[this.sweptTasks()], state, null)], null));
			}
		}
		if (((kind == "tour") && (steps.length > 0)) && (steps[steps.length - 1].actions.length > 0)) {
			steps[steps.length - 1].actions[0].state!.endsWithStep = true;
		}
		return steps;
	}

	bool readReveal(Map<String, AnimationReaderNode> options, String preset, String kind) {
		List<AnimationReaderNode?> node = List<AnimationReaderNode?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, AnimationReaderNode>(options, "reveal", node, AnimationReaderNode()))) {
			return true;
		}
		if ((kind == "travel") || ((kind == "play") && this._scope.sequence)) {
			return node[0]!.value.boolean_;
		}
		String message = (preset == "walk") ? "walk on a ${this._scope.typeName} travels no links, so 'reveal' does not apply: remove it" : "'reveal' applies only to walk: remove it, or write preset: walk";
		this.report(6, node[0]!, message, null, true);
		return true;
	}

	List<ScopeElement> connected(AnimationOrder order, bool Function(ScopeElement) keep) {
		List<ScopeElement> edges = <ScopeElement>[];
		List<ScopeElement> t3520_l = order.edges;
		int t3521_n = t3520_l.length;
		for (int t3522_i = 0; t3522_i < t3521_n; t3522_i++) {
			ScopeElement edge = t3520_l[t3522_i];
			{
				if (keep(edge)) {
					edges.add(edge);
				}
			}
		}
		Map<String, List<int>> outgoing = <String, List<int>>{};
		Set<String> entered = <String>{};
		for (int i = 0; i < edges.length; i++) {
			String? from = null;
			if ((from = edges[i].from) != null) {
				List<List<int>?> leaving = List<List<int>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<int>>(outgoing, from!, leaving, null))) {
					leaving[0] = <int>[];
					outgoing[from!] = leaving[0]!;
				}
				leaving[0]!.add(i);
			}
			String? to = null;
			if ((to = edges[i].to) != null) {
				entered.add(to!);
			}
		}
		List<int> roots = <int>[];
		for (int i = 0; i < edges.length; i++) {
			String? from = null;
			if (((from = edges[i].from) == null) || (!entered.contains(from!))) {
				roots.add(i);
			}
		}
		List<int> ready = <int>[];
		void swap(int a, int b) {
			int held = ready[a];
			ready[a] = ready[b];
			ready[b] = held;
		}
		void push(int index) {
			ready.add(index);
			for (int child = ready.length - 1; child > 0; ) {
				int parent = (child - 1) ~/ 2;
				if (ready[parent] <= ready[child]) {
					break;
				}
				swap(parent, child);
				child = parent;
			}
		}
		int pop() {
			int least = ready[0];
			ready[0] = ready[ready.length - 1];
			ready.removeAt(ready.length - 1);
			for (int parent = 0; ; ) {
				int left = (2 * parent) + 1;
				int right = (2 * parent) + 2;
				int smallest = parent;
				if ((left < ready.length) && (ready[left] < ready[smallest])) {
					smallest = left;
				}
				if ((right < ready.length) && (ready[right] < ready[smallest])) {
					smallest = right;
				}
				if (smallest == parent) {
					return least;
				}
				swap(parent, smallest);
				parent = smallest;
			}
		}
		Set<String> onScreen = <String>{};
		List<bool> travelled = List<bool>.filled(edges.length, false);
		void reach(String? id) {
			for (int depth = 0; ((id != null) && (depth < 64)) && onScreen.add(id!); depth++) {
				List<List<int>?> leaving = List<List<int>?>.filled(1, null);
				if (dictionaryTryGetValue<String, List<int>>(outgoing, id!, leaving, null)) {
					List<int> t3526_l = leaving[0]!;
					int t3527_n = t3526_l.length;
					for (int t3528_i = 0; t3528_i < t3527_n; t3528_i++) {
						int i = t3526_l[t3528_i];
						{
							if (!travelled[i]) {
								push(i);
							}
						}
					}
				}
				id = order.groups[id!];
			}
		}
		List<ScopeElement> ordered = <ScopeElement>[];
		int nextRoot = 0;
		int nextLeft = 0;
		while (ordered.length < edges.length) {
			this._checkpoint.check(0, 0);
			int at;
			if (ready.length > 0) {
				at = pop();
			} else {
				while ((nextRoot < roots.length) && travelled[roots[nextRoot]]) {
					nextRoot++;
				}
				while (travelled[nextLeft]) {
					nextLeft++;
				}
				at = (nextRoot < roots.length) ? roots[nextRoot] : nextLeft;
			}
			travelled[at] = true;
			ordered.add(edges[at]);
			reach(edges[at].from);
			reach(edges[at].to);
		}
		return ordered;
	}

	List<AnimationReaderStepDraft> revealSteps(AnimationReaderNode node, AnimationOrder order, AnimationReaderPathDraft? path, bool Function(ScopeElement) keep, List<AnimationReaderTargetDraft> Function(ScopeHop) hopTargets) {
		ScopeElement? find(String? id) => (id == null) ? null : this._scope.find(id!);
		List<(List<AnimationReaderTargetDraft>, ScopeElement?, ScopeElement?)> hops = <(List<AnimationReaderTargetDraft>, ScopeElement?, ScopeElement?)>[];
		if (path != null) {
			List<ScopeHop> t3529_l = path!.hops;
			int t3530_n = t3529_l.length;
			for (int t3531_i = 0; t3531_i < t3530_n; t3531_i++) {
				ScopeHop h = t3529_l[t3531_i];
				{
					hops.add((hopTargets(h), h.from, h.to));
				}
			}
		} else {
			Set<String> traced = <String>{};
			List<ScopeElement> t3532_l = this.connected(order, keep);
			int t3533_n = t3532_l.length;
			for (int t3534_i = 0; t3534_i < t3533_n; t3534_i++) {
				ScopeElement edge = t3532_l[t3534_i];
				{
					this._checkpoint.check(0, 0);
					if (traced.add(AnimationReader.targetOf(edge))) {
						hops.add((this.targets(<ScopeElement>[edge]), find(edge.from), find(edge.to)));
					}
				}
			}
		}
		ListMembers.removeAll<(List<AnimationReaderTargetDraft>, ScopeElement?, ScopeElement?)>(hops, ((List<AnimationReaderTargetDraft>, ScopeElement?, ScopeElement?) h) => h.$1.length == 0);
		List<AnimationReaderStepDraft> steps = <AnimationReaderStepDraft>[];
		if (hops.length == 0) {
			return steps;
		}
		Set<AnimationElement> ends = <AnimationElement>{};
		List<(List<AnimationReaderTargetDraft>, ScopeElement?, ScopeElement?)> t3535_l = hops;
		int t3536_n = t3535_l.length;
		for (int t3537_i = 0; t3537_i < t3536_n; t3537_i++) {
			(List<AnimationReaderTargetDraft>, ScopeElement?, ScopeElement?) t3538_e = t3535_l[t3537_i];
			ScopeElement? from = t3538_e.$2;
			ScopeElement? to = t3538_e.$3;
			{
				List<ScopeElement?> t3539_a = <ScopeElement?>[from, to];
				int t3540_o = 0;
				int t3541_n = t3539_a.length;
				for (int t3542_i = 0; t3542_i < t3541_n; t3542_i++) {
					ScopeElement? end = t3539_a[t3540_o + t3542_i];
					{
						if ((end != null) && keep(end!)) {
							ends.add(end!.element);
						}
					}
				}
			}
		}
		Map<String, List<String>> members = <String, List<String>>{};
		for (final MapEntry(key: member, value: group) in order.groups.entries) {
			{
				List<List<String>?> inGroup = List<List<String>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<String>>(members, group, inGroup, null))) {
					inGroup[0] = <String>[];
					members[group] = inGroup[0]!;
				}
				inGroup[0]!.add(member);
			}
		}
		Map<String, bool> hiddenGroups = <String, bool>{};
		bool hiddenFn(ScopeElement element, int depth) {
			if (element.element.kind != 1) {
				return ends.contains(element.element);
			}
			String key = AnimationOrder.key(element);
			List<bool> known = List<bool>.filled(1, false);
			if (dictionaryTryGetValue<String, bool>(hiddenGroups, key, known, false)) {
				return known[0];
			}
			bool hidden = keep(element) && (depth < 64);
			bool any = ends.contains(element.element);
			List<String> t3544_l = (members[key]) ?? (<String>[]);
			int t3545_n = t3544_l.length;
			for (int t3546_i = 0; t3546_i < t3545_n; t3546_i++) {
				String member = t3544_l[t3546_i];
				{
					ScopeElement? child = null;
					if (hidden && ((child = find(member)) != null)) {
						hidden = hiddenFn(child!, depth + 1);
						any = true;
					}
				}
			}
			hiddenGroups[key] = hidden && any;
			return hidden && any;
		}
		Set<AnimationElement> onScreen = <AnimationElement>{};
		List<ScopeElement> reachedFn(ScopeElement? first, ScopeElement? second) {
			List<ScopeElement> reached = <ScopeElement>[];
			List<ScopeElement?> t3548_a = <ScopeElement?>[first, second];
			int t3549_o = 0;
			int t3550_n = t3548_a.length;
			for (int t3551_i = 0; t3551_i < t3550_n; t3551_i++) {
				ScopeElement? end = t3548_a[t3549_o + t3551_i];
				{
					ScopeElement? element = end;
					for (int depth = 0; (element != null) && (depth < 64); depth++) {
						if (hiddenFn(element!, 0) && onScreen.add(element!.element)) {
							reached.add(element!);
						}
						element = find(order.groups[AnimationOrder.key(element!)]);
					}
				}
			}
			return reached;
		}
		List<AnimationReaderTargetDraft> intro = this.targets(reachedFn(hops[0].$2, null));
		if (intro.length > 0) {
			steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[AnimationReaderActionDraft(0, node, intro, null, null)], null));
		}
		List<(List<AnimationReaderTargetDraft>, ScopeElement?, ScopeElement?)> t3552_l = hops;
		int t3553_n = t3552_l.length;
		for (int t3554_i = 0; t3554_i < t3553_n; t3554_i++) {
			(List<AnimationReaderTargetDraft>, ScopeElement?, ScopeElement?) t3555_e = t3552_l[t3554_i];
			List<AnimationReaderTargetDraft> links = t3555_e.$1;
			ScopeElement? from = t3555_e.$2;
			ScopeElement? to = t3555_e.$3;
			{
				this._checkpoint.check(0, 0);
				List<AnimationReaderActionDraft> actions = <AnimationReaderActionDraft>[AnimationReaderActionDraft(3, node, links!, null, null)];
				List<ScopeElement> reached = reachedFn(from, to);
				List<AnimationReaderTargetDraft> t3556_l = links!;
				int t3557_n = t3556_l.length;
				for (int t3558_i = 0; t3558_i < t3557_n; t3558_i++) {
					AnimationReaderTargetDraft link = t3556_l[t3558_i];
					{
						listAddRange(reached, link.elements);
					}
				}
				List<AnimationReaderTargetDraft>? shown = null;
				if (((shown = this.targets(reached)) != null) && (shown!.length > 0)) {
					actions.add(AnimationReaderActionDraft(0, node, shown!, null, null));
				}
				steps.add(AnimationReaderStepDraft(node, null, null, actions, null));
			}
		}
		return steps;
	}

	List<List<ScopeElement>> tourParts(AnimationOrder order) {
		List<List<ScopeElement>> parts = <List<ScopeElement>>[];
		if (this._scope.screen) {
			Set<String> inside = <String>{};
			for (final List<ScopeBranch> branches in this._scope.branches.values) {
				{
					List<ScopeBranch> t3561_l = branches;
					int t3562_n = t3561_l.length;
					for (int t3563_i = 0; t3563_i < t3562_n; t3563_i++) {
						ScopeBranch branch = t3561_l[t3563_i];
						{
							inside.add(branch.child.element.id);
						}
					}
				}
			}
			List<ScopeElement> t3564_l = this._scope.elements;
			int t3565_n = t3564_l.length;
			for (int t3566_i = 0; t3566_i < t3565_n; t3566_i++) {
				ScopeElement element = t3564_l[t3566_i];
				{
					if (!inside.contains(element.element.id)) {
						parts.add(<ScopeElement>[element]);
					}
				}
			}
			return parts;
		}
		AnimationBoard? board = null;
		if ((board = this._scope.board) != null) {
			List<ScopeElement> t3568_l = board!.columns;
			int t3569_n = t3568_l.length;
			for (int t3570_i = 0; t3570_i < t3569_n; t3570_i++) {
				ScopeElement column = t3568_l[t3570_i];
				{
					parts.add(<ScopeElement>[column, ...(dictionaryGet<String, List<ScopeElement>>(board!.cards, column.element.id))]);
				}
			}
			return parts;
		}
		Set<String> placed = <String>{};
		List<List<ScopeElement>> t3571_l = order.positions;
		int t3572_n = t3571_l.length;
		for (int t3573_i = 0; t3573_i < t3572_n; t3573_i++) {
			List<ScopeElement> position = t3571_l[t3573_i];
			{
				List<ScopeElement> t3574_l = position;
				int t3575_n = t3574_l.length;
				for (int t3576_i = 0; t3576_i < t3575_n; t3576_i++) {
					ScopeElement e = t3574_l[t3576_i];
					{
						if ((e.element.kind == 0) && (e.sourceId != null)) {
							placed.add(e.sourceId!);
						}
					}
				}
			}
		}
		List<List<ScopeElement>> t3577_l = order.positions;
		int t3578_n = t3577_l.length;
		for (int t3579_i = 0; t3579_i < t3578_n; t3579_i++) {
			List<ScopeElement> position = t3577_l[t3579_i];
			{
				if (this._scope.sequence) {
					List<ScopeElement> t3580_l = position;
					int t3581_n = t3580_l.length;
					for (int t3582_i = 0; t3582_i < t3581_n; t3582_i++) {
						ScopeElement message = t3580_l[t3582_i];
						{
							if (message.element.kind == 4) {
								parts.add(<ScopeElement>[message]);
							}
						}
					}
					continue;
				}
				List<ScopeElement> nodes = AnimationReader.nodesOf(position);
				if (this._scope.plan != null) {
					List<ScopeElement> t3583_l = nodes;
					int t3584_n = t3583_l.length;
					for (int t3585_i = 0; t3585_i < t3584_n; t3585_i++) {
						ScopeElement task = t3583_l[t3585_i];
						{
							parts.add(<ScopeElement>[task]);
						}
					}
				} else if (nodes.length > 0) {
					parts.add(nodes);
				} else if (!AnimationReader.between(position, placed)) {
					List<ScopeElement> part_ = <ScopeElement>[];
					List<ScopeElement> t3586_l = position;
					int t3587_n = t3586_l.length;
					for (int t3588_i = 0; t3588_i < t3587_n; t3588_i++) {
						ScopeElement e = t3586_l[t3588_i];
						{
							int t3589_p;
							if (!(((t3589_p = e.element.kind) == 6) || (t3589_p == 7))) {
								part_.add(e);
							}
						}
					}
					parts.add(part_);
				}
			}
		}
		return parts;
	}

	static bool between(List<ScopeElement> position, Set<String> placed) {
		List<ScopeElement> t3590_l = position;
		int t3591_n = t3590_l.length;
		for (int t3592_i = 0; t3592_i < t3591_n; t3592_i++) {
			ScopeElement e = t3590_l[t3592_i];
			{
				String? from = null;
				String? to = null;
				if (((((from = e.from) == null) || ((to = e.to) == null)) || (!placed.contains(from!))) || (!placed.contains(to!))) {
					return false;
				}
			}
		}
		return true;
	}

	String walkKind() {
		return ((this._scope.sequence || this._scope.lands) || this._scope.numbersLinks) ? "play" : (this._scope.stateMachine ? "run" : ((this._scope.plan != null) ? "sweep" : (this._scope.arrives ? "build" : "travel")));
	}

	AnimationReaderNode? pointHighlights(AnimationReaderNode node, AnimationReaderBlockParts? parts) {
		if ((this._order == null) || ((node.value.string == "auto") && (this._order!.auto() != "point"))) {
			return null;
		}
		int? role = (parts == null) ? null : parts!.role;
		if ((parts != null) && (parts!.options.containsKey("only") || parts!.options.containsKey("path"))) {
			return this.namedPoint(node, parts!.options, role);
		}
		Map<String, MermaidValue> highlight;
		PointPick? t3595_s = this._order!.point();
		List<ScopeElement> t3597_p;
		if (((t3595_s != null) && (t3595_s!.kind == 2)) && ((identical(t3597_p = t3595_s!.lit, t3597_p)) || true)) {
			List<MermaidValue> items = <MermaidValue>[];
			List<ScopeElement> t3598_l = t3597_p;
			int t3599_n = t3598_l.length;
			for (int t3600_i = 0; t3600_i < t3599_n; t3600_i++) {
				ScopeElement element = t3598_l[t3600_i];
				{
					items.add(AnimationReader.pointItem(AnimationReader.isLink(element) ? "path" : "node", MermaidValue.fromString(AnimationReader.targetOf(element)), role));
				}
			}
			return AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(MermaidValue.fromItems(items), node.span, node.path, YamlSpan());
		} else if ((t3595_s != null) && (t3595_s!.kind == 0)) {
			Map<String, MermaidValue> t3602_new = <String, MermaidValue>{};
			t3602_new["lowest"] = MermaidValue.fromString("true");
			t3602_new["as"] = MermaidValue.fromString(AnimationReader.RoleNames[role ?? 1]!);
			highlight = t3602_new;
		} else if ((t3595_s != null) && (t3595_s!.kind == 1)) {
			return AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(MermaidValue.fromItems(<MermaidValue>[AnimationReader.pointItem("biggest", MermaidValue.fromString("true"), role)]), node.span, node.path, YamlSpan());
		} else {
			return null;
		}
		return AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(MermaidValue.fromItems(<MermaidValue>[MermaidValue.fromEntries(highlight)]), node.span, node.path, YamlSpan());
	}

	AnimationReaderNode namedPoint(AnimationReaderNode node, Map<String, AnimationReaderNode> options, int? role) {
		List<MermaidValue> items = <MermaidValue>[];
		List<AnimationReaderNode?> only = List<AnimationReaderNode?>.filled(1, null);
		if (dictionaryTryGetValue<String, AnimationReaderNode>(options, "only", only, AnimationReaderNode())) {
			List<AnimationReaderNode> named = <AnimationReaderNode>[];
			if (AnimationReader.scalar(only[0]!.value) != null) {
				named.add(only[0]!);
			} else if ((only[0]!.value.kind == 4) && (only[0]!.value.items.length > 0)) {
				for (int i = 0; i < only[0]!.value.items.length; i++) {
					named.add(this.item(only[0]!, i));
				}
			} else {
				this.report(5, only[0]!, "write only: and a target or a list of targets, such as [A, e1]", null, false);
			}
			Set<String> seen = <String>{};
			List<AnimationReaderNode> t3604_l = named;
			int t3605_n = t3604_l.length;
			for (int t3606_i = 0; t3606_i < t3605_n; t3606_i++) {
				AnimationReaderNode item = t3604_l[t3606_i];
				{
					String? text = null;
					if (!(((text = AnimationReader.scalar(item.value)) != null) && (text!.length > 0))) {
						this.report(5, item, "${AnimationReader.describe(item.value)} is not a target: write an id or a label, class:<name>, nodes, edges, msg:<n> or a route such as A -> B", null, false);
						continue;
					}
					if (!seen.add(text!)) {
						continue;
					}
					if (AnimationScope.isRoute(text!)) {
						List<String?> routeSuggestion = List<String?>.filled(1, null);
						String? routeMessage = null;
						if ((routeMessage = this._scope.route(text!, List<ScopeRoute?>.filled(1, null), routeSuggestion, false)) != null) {
							this.report(1, item, routeMessage!, routeSuggestion[0], false);
							continue;
						}
						items.add(AnimationReader.pointItem("path", MermaidValue.fromString(text!), role));
						continue;
					}
					List<ScopeElement> found = <ScopeElement>[];
					List<String?> suggestion = List<String?>.filled(1, null);
					String? message = null;
					if ((message = this._scope.resolve(text!, found, suggestion, null)) != null) {
						this.report(1, item, message!, suggestion[0], false);
						continue;
					}
					bool nodes = found.any((ScopeElement e) {
						int t3611_p;
						return (((t3611_p = e.element.kind) == 0) || (t3611_p == 1)) || (t3611_p == 3);
					});
					bool links = found.any(AnimationReader.isLink);
					if ((!nodes) && (!links)) {
						this.report(4, item, "'${text!}' names no node, subgraph, participant or link: point rings a node or lights a link, so name one", null, false);
						continue;
					}
					if (nodes) {
						items.add(AnimationReader.pointItem("node", MermaidValue.fromString(text!), role));
					}
					if (links) {
						items.add(AnimationReader.pointItem("path", MermaidValue.fromString(text!), role));
					}
				}
			}
		}
		List<AnimationReaderNode?> pathNode = List<AnimationReaderNode?>.filled(1, null);
		AnimationReaderPathDraft? path = null;
		List<ScopeHop> t3613_p;
		if (((dictionaryTryGetValue<String, AnimationReaderNode>(options, "path", pathNode, AnimationReaderNode())) && ((path = this.readPath(pathNode[0]!)) != null)) && (((t3613_p = path!.hops) != null) && (t3613_p.length > 0))) {
			String? route = null;
			items.add(AnimationReader.pointItem("path", ((route = AnimationReader.scalar(pathNode[0]!.value)) != null) ? MermaidValue.fromString(route!) : MermaidValue.fromItems(AnimationReader.hopNames(path!.hops)), role));
		}
		return AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(MermaidValue.fromItems(items), node.span, node.path, YamlSpan());
	}

	static MermaidValue pointItem(String kind, MermaidValue target, int? role) {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		entries[kind] = target;
		if (role != null) {
			entries["as"] = MermaidValue.fromString(AnimationReader.RoleNames[role!]!);
		}
		return MermaidValue.fromEntries(entries);
	}

	AnimationReaderTargetDraft sweptTasks() {
		return AnimationReaderTargetDraft("nodes", AnimationReader.nodesOf(this._scope.elements), null, 0, false);
	}

	List<ScopeElement> linksAt(String? id, bool into) {
		List<ScopeElement> links = <ScopeElement>[];
		List<ScopeElement> t3616_l = this._scope.elements;
		int t3617_n = t3616_l.length;
		for (int t3618_i = 0; t3618_i < t3617_n; t3618_i++) {
			ScopeElement e = t3616_l[t3618_i];
			{
				int t3619_p;
				if ((((t3619_p = e.element.kind) == 2) || (t3619_p == 4)) && (into ? (e.to == id) : (e.from == id))) {
					links.add(e);
				}
			}
		}
		return links;
	}

	static List<ScopeElement> elementsOf(List<AnimationReaderTargetDraft> targets) {
		List<ScopeElement> elements = <ScopeElement>[];
		Set<ScopeElement> seen = <ScopeElement>{};
		List<AnimationReaderTargetDraft> t3620_l = targets;
		int t3621_n = t3620_l.length;
		for (int t3622_i = 0; t3622_i < t3621_n; t3622_i++) {
			AnimationReaderTargetDraft target = t3620_l[t3622_i];
			{
				List<ScopeElement> t3623_l = target.elements;
				int t3624_n = t3623_l.length;
				for (int t3625_i = 0; t3625_i < t3624_n; t3625_i++) {
					ScopeElement e = t3623_l[t3625_i];
					{
						if (seen.add(e)) {
							elements.add(e);
						}
					}
				}
			}
		}
		return elements;
	}

	static double slowest(List<AnimationReaderActionDraft> actions) {
		if (actions.length == 0) {
			return 1.0;
		}
		double slowest = double.nan;
		List<AnimationReaderActionDraft> t3626_l = actions;
		int t3627_n = t3626_l.length;
		for (int t3628_i = 0; t3628_i < t3627_n; t3628_i++) {
			AnimationReaderActionDraft action = t3626_l[t3628_i];
			{
				double speed = (action.message == null) ? 1.0 : action.message!.speed;
				if (slowest.isNaN || (speed > slowest)) {
					slowest = speed;
				}
			}
		}
		return slowest;
	}

	static ScopeHop? firstReply(List<ScopeHop> hops) {
		List<ScopeHop> t3629_l = hops;
		int t3630_n = t3629_l.length;
		for (int t3631_i = 0; t3631_i < t3630_n; t3631_i++) {
			ScopeHop hop = t3629_l[t3631_i];
			{
				if (hop.reply) {
					return hop;
				}
			}
		}
		return null;
	}

	static List<MermaidValue> hopNames(List<ScopeHop> hops) {
		List<MermaidValue> names = <MermaidValue>[];
		List<ScopeHop> t3632_l = hops;
		int t3633_n = t3632_l.length;
		for (int t3634_i = 0; t3634_i < t3633_n; t3634_i++) {
			ScopeHop h = t3632_l[t3634_i];
			{
				names.add(MermaidValue.fromString("${AnimationReader.targetOf(h.from)} -> ${AnimationReader.targetOf(h.to)}"));
			}
		}
		return names;
	}

	static List<ScopeElement> nodesOf(List<ScopeElement> elements) {
		List<ScopeElement> nodes = <ScopeElement>[];
		List<ScopeElement> t3635_l = elements;
		int t3636_n = t3635_l.length;
		for (int t3637_i = 0; t3637_i < t3636_n; t3637_i++) {
			ScopeElement e = t3635_l[t3637_i];
			{
				if (e.element.kind == 0) {
					nodes.add(e);
				}
			}
		}
		return nodes;
	}

	static double earliestStart(AnimationPlan plan, List<ScopeElement> position) {
		double earliest = double.nan;
		bool any = false;
		List<ScopeElement> t3638_l = position;
		int t3639_n = t3638_l.length;
		for (int t3640_i = 0; t3640_i < t3639_n; t3640_i++) {
			ScopeElement e = t3638_l[t3640_i];
			{
				List<(double, double)?> task = List<(double, double)?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, (double, double)>(plan.tasks, e.element.id, task, (0.0, 0.0)))) {
					continue;
				}
				if (task[0]!.$1.isNaN) {
					return double.nan;
				}
				if ((!any) || (task[0]!.$1 < earliest)) {
					earliest = task[0]!.$1;
					any = true;
				}
			}
		}
		return earliest;
	}

	List<AnimationReaderTargetDraft> targets(List<ScopeElement> elements) {
		List<AnimationReaderTargetDraft> targets = <AnimationReaderTargetDraft>[];
		Set<String> seen = <String>{};
		List<ScopeElement> t3641_l = elements;
		int t3642_n = t3641_l.length;
		for (int t3643_i = 0; t3643_i < t3642_n; t3643_i++) {
			ScopeElement element = t3641_l[t3643_i];
			{
				String target = AnimationReader.targetOf(element);
				List<ScopeElement> found = <ScopeElement>[];
				if (seen.add(target) && (this._scope.resolve(target, found, List<String?>.filled(1, null), null) == null)) {
					targets.add(AnimationReaderTargetDraft(target, found, null, 0, false));
				}
			}
		}
		return targets;
	}

	static String targetOf(ScopeElement element) {
		int t3644_p;
		return element.sourceId ?? ((((((t3644_p = element.element.kind) == 4) || (t3644_p == 6)) || (t3644_p == 7)) || (element.from == null)) ? element.element.id : "${element.from!}-->${element.to ?? ""}");
	}

	Set<AnimationElement>? readOnly(AnimationReaderNode node) {
		Set<AnimationElement> elements = <AnimationElement>{};
		List<AnimationReaderTargetDraft> t3645_l = this.readTargets(node, "only", null);
		int t3646_n = t3645_l.length;
		for (int t3647_i = 0; t3647_i < t3646_n; t3647_i++) {
			AnimationReaderTargetDraft target = t3645_l[t3647_i];
			{
				List<ScopeElement> t3648_l = target.elements;
				int t3649_n = t3648_l.length;
				for (int t3650_i = 0; t3650_i < t3649_n; t3650_i++) {
					ScopeElement e = t3648_l[t3650_i];
					{
						elements.add(e.element);
					}
				}
			}
		}
		return (elements.length > 0) ? elements : null;
	}

	AnimationReaderPathDraft? readPath(AnimationReaderNode node) {
		String? text = null;
		if (((text = AnimationReader.scalar(node.value)) != null) && AnimationScope.isRoute(text!)) {
			List<ScopeRoute?> route = List<ScopeRoute?>.filled(1, null);
			List<String?> suggestion = List<String?>.filled(1, null);
			String? message = null;
			if ((message = this._scope.route(text!, route, suggestion, false)) != null) {
				this.report(1, node, message!, suggestion[0], false);
				return null;
			}
			List<ScopeElement> routeNodes = <ScopeElement>[route[0]!.first];
			List<ScopeHop> t3653_l = route[0]!.hops;
			int t3654_n = t3653_l.length;
			for (int t3655_i = 0; t3655_i < t3654_n; t3655_i++) {
				ScopeHop hop = t3653_l[t3655_i];
				{
					routeNodes.add(hop.to);
				}
			}
			return AnimationReaderPathDraft(routeNodes, <ScopeHop>[...route[0]!.hops]);
		}
		if ((node.value.kind != 4) || (node.value.items.length < 2)) {
			this.report(5, node, "${AnimationReader.describe(node.value)} is not a route: write path: and a route such as Client -> API, or a list of two nodes or more, such as [Client, API]", null, false);
			return null;
		}
		List<ScopeElement> nodes = <ScopeElement>[];
		bool valid = true;
		for (int i = 0; i < node.value.items.length; i++) {
			AnimationReaderNode item = this.item(node, i);
			ScopeElement? element = null;
			if ((element = this.nodeOf(item)) != null) {
				nodes.add(element!);
			} else {
				valid = false;
			}
		}
		if (!valid) {
			return null;
		}
		List<ScopeHop> hops = <ScopeHop>[];
		for (int i = 0; (i + 1) < nodes.length; i++) {
			String fromName = StringTrim.trimString(AnimationReader.scalar(this.item(node, i).value)!);
			String toName = StringTrim.trimString(AnimationReader.scalar(this.item(node, i + 1).value)!);
			List<String?> message = List<String?>.filled(1, null);
			ScopeHop? hop = null;
			if ((hop = this._scope.hop(nodes[i], nodes[i + 1], null, fromName, toName, message)) != null) {
				hops.add(hop!);
			} else {
				this.report(1, this.item(node, i + 1), message[0]!, null, false);
			}
		}
		return AnimationReaderPathDraft(nodes, hops);
	}

	AnimationReaderPathDraft? pathOf(List<String> ids) {
		List<ScopeElement> nodes = <ScopeElement>[];
		List<String> t3658_l = ids;
		int t3659_n = t3658_l.length;
		for (int t3660_i = 0; t3660_i < t3659_n; t3660_i++) {
			String id = t3658_l[t3660_i];
			{
				ScopeElement? element = null;
				if ((element = this._scope.find(id)) == null) {
					return null;
				}
				nodes.add(element!);
			}
		}
		List<ScopeHop> hops = <ScopeHop>[];
		for (int i = 0; (i + 1) < nodes.length; i++) {
			ScopeHop? hop = null;
			if ((hop = this._scope.hop(nodes[i], nodes[i + 1], null, ids[i], ids[i + 1], List<String?>.filled(1, null))) == null) {
				return null;
			}
			hops.add(hop!);
		}
		return (hops.length > 0) ? (AnimationReaderPathDraft(nodes, hops)) : null;
	}

	String? readFrom(AnimationReaderNode node, String preset, String kind, bool hasPath) {
		String? message = (((kind == "travel") || (kind == "play")) && ((kind == "travel") || (!this._scope.lands))) ? "${preset} takes the edges in the order the source declares them, so 'from' does not apply: remove it, or use path or only" : ((kind == "flow") ? "flow runs every edge in one step, so 'from' does not apply: remove it, or use path or only" : (hasPath ? "path gives the order, so 'from' does not apply: remove it, or start the path at that node" : null));
		if (message != null) {
			this.report(6, node, message!, null, true);
			return null;
		}
		ScopeElement? element = null;
		return (((element = this.nodeOf(node)) != null) && (element!.element.kind == 0)) ? element!.sourceId : null;
	}

	ScopeElement? nodeOf(AnimationReaderNode node) {
		String? name = null;
		if (!(((name = AnimationReader.scalar(node.value)) != null) && (name!.length > 0))) {
			this.report(1, node, "${AnimationReader.describe(node.value)} names no node of the ${this._scope.typeName}: write the id or the label of a node or participant", null, false);
			return null;
		}
		List<String?> message = List<String?>.filled(1, null);
		List<String?> suggestion = List<String?>.filled(1, null);
		ScopeElement? element = null;
		if ((element = this._scope.end(name!, message, suggestion)) != null) {
			return element!;
		}
		this.report(1, node, message[0]!, suggestion[0], false);
		return null;
	}

	List<AnimationReaderStepDraft> readSteps(AnimationReaderNode list, int screen) {
		List<AnimationReaderStepDraft> steps = <AnimationReaderStepDraft>[];
		if (list.value.kind != 4) {
			this.report(5, list, "write steps: and a list of steps, each with show, hide, highlight, travel, flow, mark, badge, count, fill, clear, focus, callout, group, because, hang, fail, cut, restore, cascade, retry, scale, recover, ghost, ping, stream, draw, erase, run, try, play, note, sweep, move, expand, set or trace", null, false);
			return steps;
		}
		for (int i = 0; i < list.value.items.length; i++) {
			this._checkpoint.check(0, 0);
			AnimationReaderNode item = this.item(list, i);
			if (item.value.kind != 5) {
				this.report(5, item, "a step is a map of actions, such as - show: [A], not a ${AnimationReader.kind(item.value)}", null, false);
				continue;
			}
			TimeSpan? duration = null;
			String? label = null;
			List<AnimationReaderActionDraft> actions = <AnimationReaderActionDraft>[];
			bool acts = false;
			int? named = null;
			List<(String, AnimationReaderNode)> t3669_l = this.entries(item);
			int t3670_n = t3669_l.length;
			for (int t3671_i = 0; t3671_i < t3670_n; t3671_i++) {
				(String, AnimationReaderNode) t3672_e = t3669_l[t3671_i];
				String key = t3672_e.$1;
				AnimationReaderNode node = t3672_e.$2;
				{
					if (key! == "state") {
						named = this.readScreenState(node);
						acts |= named != null;
					}
				}
			}
			screen = named ?? screen;
			if (this._screenStates.length > 0) {
				this._scope = this._screenStates[screen].scope;
			}
			List<(String, AnimationReaderNode)> t3673_l = this.entries(item);
			int t3674_n = t3673_l.length;
			for (int t3675_i = 0; t3675_i < t3674_n; t3675_i++) {
				(String, AnimationReaderNode) t3676_e = t3673_l[t3675_i];
				String key = t3676_e.$1;
				AnimationReaderNode node = t3676_e.$2;
				{
					if (key! == "state") {
						continue;
					}
					int action = ArrayIndexOf.indexOfStringArrayString(AnimationReader.ActionNames, key!);
					if (action >= 0) {
						acts = true;
						int kind = action;
						if (this._scope.screen && (ArrayIndexOf.indexOfIntArrayInt(AnimationReader.ScreenActions, kind) < 0)) {
							String why = (((((((((((kind == 3) || (kind == 4)) || (kind == 23)) || (kind == 24)) || (kind == 25)) || (kind == 26)) || (kind == 29)) || (kind == 16)) || (kind == 18)) || (kind == 19)) || (kind == 35)) ? "${key!} runs along links, and a ${this._scope.typeName} has none" : "a ${this._scope.typeName} does not take ${key!}";
							this.report(4, node, "${why}: write show, hide, highlight, focus, callout, badge, mark, clear, type or press", null, true);
							continue;
						}
						if ((kind == 36) || (kind == 37)) {
							if (!this._scope.screen) {
								this.report(4, node, "${key!} fills a mockup's form in, and a ${this._scope.typeName} has none: write show, hide, highlight, travel, flow, mark, badge, count, fill, clear, focus, callout, group, because, hang, fail, cut, restore, cascade, retry, scale, recover, ghost, ping, stream, draw, erase, run, try, play, note, sweep, move, expand, set or trace", null, true);
							} else if (kind == 36) {
								this.readType(node, actions);
							} else {
								this.readPress(node, actions);
							}
							continue;
						}
						if ((((kind == 5) || (kind == 6)) || (kind == 7)) || (kind == 8)) {
							this.readState(kind, key!, node, actions);
							continue;
						}
						if (((((kind == 10) || (kind == 11)) || (kind == 12)) || (kind == 13)) || (kind == 30)) {
							this.readAttention(kind, key!, node, actions);
							continue;
						}
						if (((kind == 15) || (kind == 20)) || (kind == 22)) {
							this.readMapped(kind, key!, node, actions);
							continue;
						}
						if ((kind == 18) || (kind == 19)) {
							this.readRouted(kind, key!, node, actions);
							continue;
						}
						if ((kind == 27) || (kind == 28)) {
							this.readMachine(kind, key!, node, actions);
							continue;
						}
						if (kind == 35) {
							this.readTrace(node, actions);
							continue;
						}
						if (kind == 31) {
							double? t3677_p;
							if ((t3677_p = this.readSweepDate(node)) != null) {
								AnimationReaderStateDraft state = AnimationReaderStateDraft();
								state.date = t3677_p!;
								actions.add(AnimationReaderActionDraft(31, node, <AnimationReaderTargetDraft>[this.sweptTasks()], state, null));
							}
							continue;
						}
						if (kind == 32) {
							this.readMove(key!, node, actions);
							continue;
						}
						if ((kind == 33) && (this._scope.branches.length == 0)) {
							this.report(4, node, "expand grows the subtree of a mindmap's or a tree view's node, and the ${this._scope.typeName} has none: write show", null, false);
							continue;
						}
						if (kind == 34) {
							this.readSet(key!, node, actions);
							continue;
						}
						if ((kind == 23) || (((kind == 3) || (kind == 24)) && (node.value.kind == 5))) {
							this.readMessage(kind, key!, node, actions);
							continue;
						}
						List<AnimationReaderTargetDraft> targets = this.readTargets(node, key!, kind);
						if (targets.length > 0) {
							AnimationReaderMessageDraft? message = null;
							if (kind == 24) {
								AnimationReaderMessageDraft t3678_new = AnimationReaderMessageDraft();
								t3678_new.rate = 1;
								message = t3678_new;
							}
							actions.add(AnimationReaderActionDraft(kind, node, targets, null, message));
						}
					} else if (key! == "duration") {
						duration = this.readDuration(node);
					} else if (key! == "label") {
						String? text = null;
						if ((text = AnimationReader.scalar(node.value)) != null) {
							label = text!;
						} else {
							this.report(5, node, "${AnimationReader.describe(node.value)} is not a label: write the step's caption as text", null, false);
						}
					} else {
						this.report(5, node, "'${key!}' is not a key of a step: write ${StringReplace.replaceStringStringString("show, hide, highlight, travel, flow, mark, badge, count, fill, clear, focus, callout, group, because, hang, fail, cut, restore, cascade, retry, scale, recover, ghost, ping, stream, draw, erase, run, try, play, note, sweep, move, expand, set or trace", " or ", ", ")}, label and duration", Suggestions.closest(key!, AnimationReader.StepKeys.cast<String>()), true);
					}
				}
			}
			if (this._screenStates.length > 0) {
				if (screen > 0) {
					AnimationReader.nameExactly(actions);
				}
				this._scope = this._screenStates[0].scope;
			}
			if (!acts) {
				this.report(5, item, "the step does nothing: write show, hide, highlight, travel, flow, mark, badge, count, fill, clear, focus, callout, group, because, hang, fail, cut, restore, cascade, retry, scale, recover, ghost, ping, stream, draw, erase, run, try, play, note, sweep, move, expand, set or trace and its targets", null, false);
				continue;
			}
			steps.add(AnimationReaderStepDraft(item, duration, label, actions, named));
		}
		return steps;
	}

	int? readScreenState(AnimationReaderNode node) {
		if (!this._scope.screen) {
			this.report(4, node, "state names one of a mockup's states, and a ${this._scope.typeName} has none: write show, hide, highlight, travel, flow, mark, badge, count, fill, clear, focus, callout, group, because, hang, fail, cut, restore, cascade, retry, scale, recover, ghost, ping, stream, draw, erase, run, try, play, note, sweep, move, expand, set or trace", null, true);
			return null;
		}
		List<String> names = <String>[];
		List<ScreenState> t3680_l = this._screenStates;
		int t3681_n = t3680_l.length;
		for (int t3682_i = 0; t3682_i < t3681_n; t3682_i++) {
			ScreenState screen = t3680_l[t3682_i];
			{
				names.add(screen.name);
			}
		}
		String? name = null;
		if ((name = AnimationReader.scalar(node.value)) == null) {
			this.report(5, node, "${AnimationReader.describe(node.value)} is not a state: write the name of one of the ${this._scope.typeName}'s states, as state: ${(names.length > 0) ? names[0] : "Dialog"}", null, false);
			return null;
		}
		int index = names.indexOf(StringTrim.trimString(name!));
		if (index >= 0) {
			return index;
		}
		this.report(1, node, (names.length == 0) ? "'${name!}' is not a state: the ${this._scope.typeName} has none. List its states in the key states, as states: [List, Dialog]" : "'${name!}' is not a state of the ${this._scope.typeName}: write ${AnimationReader.joined(names, "or")}", Suggestions.closest(name!, names), false);
		return null;
	}

	static void nameExactly(List<AnimationReaderActionDraft> actions) {
		List<AnimationReaderActionDraft> t3684_l = actions;
		int t3685_n = t3684_l.length;
		for (int t3686_i = 0; t3686_i < t3685_n; t3686_i++) {
			AnimationReaderActionDraft action = t3684_l[t3686_i];
			{
				List<AnimationReaderTargetDraft> exact = <AnimationReaderTargetDraft>[];
				List<AnimationReaderTargetDraft> t3687_l = action.targets;
				int t3688_n = t3687_l.length;
				for (int t3689_i = 0; t3689_i < t3688_n; t3689_i++) {
					AnimationReaderTargetDraft target = t3687_l[t3689_i];
					{
						List<ScopeElement> t3690_l = target.elements;
						int t3691_n = t3690_l.length;
						for (int t3692_i = 0; t3692_i < t3691_n; t3692_i++) {
							ScopeElement element = t3690_l[t3692_i];
							{
								String id = element.element.id;
								if (!exact.any((AnimationReaderTargetDraft t) => t.target == id)) {
									ScopeElement t3693_new = element.copy();
									t3693_new.sourceId = id;
									exact.add(AnimationReaderTargetDraft(id, <ScopeElement>[t3693_new], null, 0, false));
								}
							}
						}
					}
				}
				action.targets.clear();
				listAddRange(action.targets, exact);
			}
		}
	}

	static int stateAfter(List<AnimationReaderStepDraft> steps) {
		int state = 0;
		List<AnimationReaderStepDraft> t3694_l = steps;
		int t3695_n = t3694_l.length;
		for (int t3696_i = 0; t3696_i < t3695_n; t3696_i++) {
			AnimationReaderStepDraft step = t3694_l[t3696_i];
			{
				state = step.state ?? state;
			}
		}
		return state;
	}

	void readMove(String name, AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		String Form = "{ cards: [Fix login], to: Review }";
		List<AnimationReaderNode> maps = <AnimationReaderNode>[];
		if (node.value.kind == 5) {
			maps.add(node);
		} else if (node.value.kind == 4) {
			for (int i = 0; i < node.value.items.length; i++) {
				maps.add(this.item(node, i));
			}
		}
		if (maps.length == 0) {
			this.report(5, node, "write ${name}: and a map such as { cards: [Fix login], to: Review }, or a list of them", null, false);
			return;
		}
		List<AnimationReaderNode> t3697_l = maps;
		int t3698_n = t3697_l.length;
		for (int t3699_i = 0; t3699_i < t3698_n; t3699_i++) {
			AnimationReaderNode map = t3697_l[t3699_i];
			{
				if (map.value.kind != 5) {
					this.report(5, map, "${AnimationReader.describe(map.value)} is not a ${name}: write a map such as { cards: [Fix login], to: Review }", null, false);
					continue;
				}
				AnimationReaderNode? cards = null;
				AnimationReaderNode? to = null;
				List<(String, AnimationReaderNode)> t3700_l = this.entries(map);
				int t3701_n = t3700_l.length;
				for (int t3702_i = 0; t3702_i < t3701_n; t3702_i++) {
					(String, AnimationReaderNode) t3703_e = t3700_l[t3702_i];
					String key = t3703_e.$1;
					AnimationReaderNode child = t3703_e.$2;
					{
						String t3704_s = key!;
						if (t3704_s == "cards") {
							cards = child;
						} else if (t3704_s == "to") {
							to = child;
						} else {
							this.report(5, child, "'${key!}' is not a key of ${name}: write cards and to", Suggestions.closest(key!, AnimationReader.MoveKeys.cast<String>()), true);
						}
					}
				}
				if ((cards == null) || (to == null)) {
					this.report(5, map, "${name} needs cards and to, such as { cards: [Fix login], to: Review }", null, false);
					continue;
				}
				ScopeElement? column = this.readColumn(to!);
				List<AnimationReaderTargetDraft> targets = (column == null) ? (<AnimationReaderTargetDraft>[]) : this.readTargets(cards!, name, 32);
				if ((column == null) || (targets.length == 0)) {
					continue;
				}
				List<String> labels = <String>[];
				List<ScopeElement> t3705_l = AnimationReader.elementsOf(targets);
				int t3706_n = t3705_l.length;
				for (int t3707_i = 0; t3707_i < t3706_n; t3707_i++) {
					ScopeElement e = t3705_l[t3707_i];
					{
						labels.add(e.label);
					}
				}
				String moved = StringJoin.joinStringIEnumerable(", ", labels);
				AnimationReaderStateDraft t3708_new = AnimationReaderStateDraft();
				t3708_new.column = column!;
				t3708_new.text = "${moved} \u2192 ${column!.label}";
				actions.add(AnimationReaderActionDraft(32, map, targets, t3708_new, null));
			}
		}
	}

	void readState(int kind, String name, AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		if (kind == 5) {
			if ((node.value.kind != 5) || (node.value.entries.length == 0)) {
				this.report(5, node, "write mark: and a map of targets to roles, such as { API: fail }, with ok, fail, warn, info or clear", null, false);
				return;
			}
			List<(String, AnimationReaderNode)> t3709_l = this.entries(node);
			int t3710_n = t3709_l.length;
			for (int t3711_i = 0; t3711_i < t3710_n; t3711_i++) {
				(String, AnimationReaderNode) t3712_e = t3709_l[t3711_i];
				String key = t3712_e.$1;
				AnimationReaderNode value = t3712_e.$2;
				{
					String? t3713_p;
					bool clear = ((t3713_p = AnimationReader.scalar(value.value)) == "clear") || (t3713_p == "none");
					int? role = clear ? null : this.readRole(value, "mark");
					if ((!clear) && (role == null)) {
						continue;
					}
					List<AnimationReaderTargetDraft> targets = this.readTargets(AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(MermaidValue.fromString(key!), value.keySpan, value.path, value.keySpan), name, kind);
					if (targets.length > 0) {
						AnimationReaderStateDraft t3714_new = AnimationReaderStateDraft();
						t3714_new.role = role;
						t3714_new.clear = clear;
						actions.add(AnimationReaderActionDraft(kind, value, targets, t3714_new, null));
					}
				}
			}
			return;
		}
		List<AnimationReaderNode> maps = <AnimationReaderNode>[];
		if (node.value.kind == 5) {
			maps.add(node);
		} else if ((node.value.kind == 4) && (node.value.items.length > 0)) {
			for (int i = 0; i < node.value.items.length; i++) {
				maps.add(this.item(node, i));
			}
		}
		(String, List<String?>) t3715_t = (kind == 6) ? ("{ at: API, text: timeout, as: fail }", AnimationReader.BadgeActionKeys) : ((kind == 7) ? ("{ at: API, from: 38, to: 1200, unit: ms, as: warn }", AnimationReader.CountActionKeys) : ("{ at: Queue, value: 6/8 }", AnimationReader.FillActionKeys));
		String? form = t3715_t.$1;
		List<String?>? keys = t3715_t.$2;
		if (maps.length == 0) {
			this.report(5, node, "write ${name}: and a map such as ${form!}, or a list of them", null, false);
			return;
		}
		List<AnimationReaderNode> t3716_l = maps;
		int t3717_n = t3716_l.length;
		for (int t3718_i = 0; t3718_i < t3717_n; t3718_i++) {
			AnimationReaderNode map = t3716_l[t3718_i];
			{
				if (map.value.kind != 5) {
					this.report(5, map, "${AnimationReader.describe(map.value)} is not a ${name}: write a map such as ${form!}", null, false);
					continue;
				}
				AnimationReaderActionDraft? action = null;
				if ((action = this.readStateMap(kind, name, map, form!, keys!)) != null) {
					actions.add(action!);
				}
			}
		}
	}

	AnimationReaderActionDraft? readStateMap(int kind, String name, AnimationReaderNode map, String form, List<String?> keys) {
		AnimationReaderNode? at = null;
		AnimationReaderStateDraft state = AnimationReaderStateDraft();
		bool valid = true;
		List<(String, AnimationReaderNode)> t3720_l = this.entries(map);
		int t3721_n = t3720_l.length;
		for (int t3722_i = 0; t3722_i < t3721_n; t3722_i++) {
			(String, AnimationReaderNode) t3723_e = t3720_l[t3722_i];
			String key = t3723_e.$1;
			AnimationReaderNode child = t3723_e.$2;
			{
				String t3724_s = key!;
				if (t3724_s == "at") {
					at = child;
				} else if ((t3724_s == "as") && ((kind == 6) || (kind == 7))) {
					state.role = this.readRole(child, "the ${name}");
					valid &= state.role != null;
				} else if ((t3724_s == "text") && (kind == 6)) {
					String? text = null;
					state.text = (((text = AnimationReader.scalar(child.value)) != null) && (text!.length > 0)) ? text! : null;
					if (state.text == null) {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a badge's text: write a short text, such as timeout", null, false);
						valid = false;
					}
				} else if ((t3724_s == "from") && (kind == 7)) {
					state.from = this.countNumber(child);
					valid &= state.from != null;
				} else if ((t3724_s == "to") && (kind == 7)) {
					state.to = this.countNumber(child);
					valid &= state.to != null;
				} else if ((t3724_s == "unit") && (kind == 7)) {
					state.unit = AnimationReader.scalar(child.value);
					if (state.unit == null) {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a unit: write the text after the number, such as ms", null, false);
						valid = false;
					}
				} else if ((t3724_s == "value") && (kind == 8)) {
					valid &= this.readFillValue(child, state);
				} else {
					this.report(5, child, "'${key!}' is not a key of ${name}: write a map such as ${form}", Suggestions.closest(key!, keys.cast<String>()), true);
					valid = false;
				}
			}
		}
		String? missing = ((kind == 6) && ((state.text == null) && valid)) ? "text" : (((kind == 7) && ((state.to == null) && valid)) ? "to" : (((kind == 8) && ((state.filled == null) && valid)) ? "value" : null));
		if (missing != null) {
			this.report(5, map, "the ${name} has no ${missing!}: write a map such as ${form}", null, false);
			return null;
		}
		AnimationReaderNode? t3727_p;
		if ((t3727_p = at) == null) {
			this.report(5, map, "the ${name} has no at: write at: and the node it is on, such as ${form}", null, false);
			return null;
		}
		if (!valid) {
			return null;
		}
		List<AnimationReaderTargetDraft> targets = this.readTargets(t3727_p!, name, kind);
		return (targets.length > 0) ? (AnimationReaderActionDraft(kind, map, targets, state, null)) : null;
	}

	void readSet(String name, AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		String Form = "{ bar: Q3, value: 75 }";
		List<AnimationReaderNode> maps = <AnimationReaderNode>[];
		if (node.value.kind == 5) {
			maps.add(node);
		} else if (node.value.kind == 4) {
			for (int i = 0; i < node.value.items.length; i++) {
				maps.add(this.item(node, i));
			}
		}
		if (maps.length == 0) {
			this.report(5, node, "write ${name}: and a map such as { bar: Q3, value: 75 }, or a list of them", null, false);
			return;
		}
		List<AnimationReaderNode> t3728_l = maps;
		int t3729_n = t3728_l.length;
		for (int t3730_i = 0; t3730_i < t3729_n; t3730_i++) {
			AnimationReaderNode map = t3728_l[t3730_i];
			{
				if (map.value.kind != 5) {
					this.report(5, map, "${AnimationReader.describe(map.value)} is not a ${name}: write a map such as { bar: Q3, value: 75 }", null, false);
					continue;
				}
				AnimationReaderNode? bar = null;
				double? value = null;
				bool valid = true;
				List<(String, AnimationReaderNode)> t3731_l = this.entries(map);
				int t3732_n = t3731_l.length;
				for (int t3733_i = 0; t3733_i < t3732_n; t3733_i++) {
					(String, AnimationReaderNode) t3734_e = t3731_l[t3733_i];
					String key = t3734_e.$1;
					AnimationReaderNode child = t3734_e.$2;
					{
						String t3735_s = key!;
						if (t3735_s == "bar") {
							bar = child;
						} else if (t3735_s == "value") {
							value = this.readBarValue(child);
							valid &= value != null;
						} else {
							this.report(5, child, "'${key!}' is not a key of ${name}: write a map such as { bar: Q3, value: 75 }", Suggestions.closest(key!, AnimationReader.SetActionKeys.cast<String>()), true);
							valid = false;
						}
					}
				}
				if (!valid) {
					continue;
				}
				AnimationReaderNode? t3736_p;
				if (((t3736_p = bar) == null) || (value == null)) {
					this.report(5, map, "the ${name} has no ${(bar == null) ? "bar" : "value"}: write a map such as { bar: Q3, value: 75 }", null, false);
					continue;
				}
				List<AnimationReaderTargetDraft> targets = <AnimationReaderTargetDraft>[];
				List<AnimationReaderTargetDraft> t3737_l = this.readTargets(t3736_p!, name, 34);
				int t3738_n = t3737_l.length;
				for (int t3739_i = 0; t3739_i < t3738_n; t3739_i++) {
					AnimationReaderTargetDraft target = t3737_l[t3739_i];
					{
						List<ScopeElement> bars = <ScopeElement>[];
						List<ScopeElement> t3740_l = target.elements;
						int t3741_n = t3740_l.length;
						for (int t3742_i = 0; t3742_i < t3741_n; t3742_i++) {
							ScopeElement e = t3740_l[t3742_i];
							{
								if (this._scope.values.containsKey(e.element.id)) {
									bars.add(e);
								}
							}
						}
						if (bars.length == 0) {
							this.report(4, t3736_p!, "'${target.target}' names no bar: ${name} grows an XY chart's bars, so name a bar by its category or as bar:<n>", null, false);
							continue;
						}
						AnimationReaderTargetDraft t3743_new = target.copy();
						t3743_new.elements = bars;
						targets.add(t3743_new);
					}
				}
				if (targets.length > 0) {
					AnimationReaderStateDraft t3744_new = AnimationReaderStateDraft();
					t3744_new.to = value;
					actions.add(AnimationReaderActionDraft(34, map, targets, t3744_new, null));
				}
			}
		}
	}

	void readAttention(int kind, String name, AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		if (kind == 10) {
			this.readFocusAction(name, node, actions);
			return;
		}
		(String, List<String?>) t3745_t = (kind == 11) ? ("{ at: Orders DB, text: pool exhausted, as: fail }", AnimationReader.BadgeActionKeys) : ((kind == 12) ? ("{ nodes: [Billing, Ledger], label: Payments }", AnimationReader.GroupActionKeys) : ((kind == 30) ? ("{ span: msg:4..msg:5, text: 38 ms, as: warn }", AnimationReader.NoteActionKeys) : ("{ route: Cron -> Orders DB, text: table locks }", AnimationReader.BecauseActionKeys)));
		String? form = t3745_t.$1;
		List<String?>? keys = t3745_t.$2;
		List<AnimationReaderNode> maps = <AnimationReaderNode>[];
		if (node.value.kind == 5) {
			maps.add(node);
		} else if ((node.value.kind == 4) && (node.value.items.length > 0)) {
			for (int i = 0; i < node.value.items.length; i++) {
				maps.add(this.item(node, i));
			}
		} else {
			this.report(5, node, "write ${name}: and a map such as ${form!}, or a list of them", null, false);
			return;
		}
		List<AnimationReaderNode> t3746_l = maps;
		int t3747_n = t3746_l.length;
		for (int t3748_i = 0; t3748_i < t3747_n; t3748_i++) {
			AnimationReaderNode map = t3746_l[t3748_i];
			{
				if (map.value.kind != 5) {
					this.report(5, map, "${AnimationReader.describe(map.value)} is not a ${name}: write a map such as ${form!}", null, false);
					continue;
				}
				AnimationReaderActionDraft? action = null;
				if ((action = this.readAttentionMap(kind, name, map, form!, keys!)) != null) {
					actions.add(action!);
				}
			}
		}
	}

	void readTrace(AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		String Form = "trace: Source -> Target";
		List<ScopeElement> links = <ScopeElement>[];
		Set<String> reach(String start, String Function(ScopeElement) from, String Function(ScopeElement) to) {
			Set<String> seen = <String>{start};
			Queue<String> queue = Queue<String>();
			queue.enqueue(start);
			List<String?> id = List<String?>.filled(1, null);
			while (queue.tryDequeue(id, null)) {
				List<ScopeElement> t3750_l = links;
				int t3751_n = t3750_l.length;
				for (int t3752_i = 0; t3752_i < t3751_n; t3752_i++) {
					ScopeElement link = t3750_l[t3752_i];
					{
						if ((from(link) == id[0]!) && seen.add(to(link))) {
							queue.enqueue(to(link));
						}
					}
				}
			}
			return seen;
		}
		List<ScopeElement> t3753_l = this._scope.elements;
		int t3754_n = t3753_l.length;
		for (int t3755_i = 0; t3755_i < t3754_n; t3755_i++) {
			ScopeElement e = t3753_l[t3755_i];
			{
				if (((e.element.kind == 2) && (e.from != null)) && (e.to != null)) {
					links.add(e);
				}
			}
		}
		if (links.length == 0) {
			this.report(4, node, "the ${this._scope.typeName} has no links for trace to follow: write focus or highlight", null, true);
			return;
		}
		List<ScopeElement> ends = <ScopeElement>[];
		String? route = null;
		if (((route = AnimationReader.scalar(node.value)) == null) || (!AnimationScope.isRoute(route!))) {
			this.report(5, node, "${AnimationReader.describe(node.value)} is not a route of two nodes: write trace: Source -> Target", null, false);
			return;
		}
		List<String?> suggestion = List<String?>.filled(1, null);
		String? message = null;
		if ((message = this._scope.pair(route!, ends, suggestion)) != null) {
			this.report(1, node, message!, suggestion[0], false);
			return;
		}
		ScopeElement? source = ends[0];
		ScopeElement? target = ends[1];
		Set<String> reached = reach(source!.sourceId!, (ScopeElement l) => l.from!, (ScopeElement l) => l.to!);
		Set<String> reaching = reach(target!.sourceId!, (ScopeElement l) => l.to!, (ScopeElement l) => l.from!);
		List<AnimationReaderTargetDraft> targets = <AnimationReaderTargetDraft>[];
		List<ScopeElement> t3758_l = links;
		int t3759_n = t3758_l.length;
		for (int t3760_i = 0; t3760_i < t3759_n; t3760_i++) {
			ScopeElement l = t3758_l[t3760_i];
			{
				if (reached.contains(l.from!) && reaching.contains(l.to!)) {
					targets.add(AnimationReaderTargetDraft(AnimationReader.targetOf(l), <ScopeElement>[l], null, 0, false));
				}
			}
		}
		if (targets.length == 0) {
			this.report(1, node, "${this._scope.nameOf(source!)} has no way to ${this._scope.nameOf(target!)}: trace follows links in their direction, so name a node the first one reaches", null, false);
			return;
		}
		AnimationReaderStateDraft t3761_new = AnimationReaderStateDraft();
		t3761_new.text = "${source!.label} \u2192 ${target!.label}";
		actions.add(AnimationReaderActionDraft(2, node, targets, t3761_new, null));
		actions.add(AnimationReaderActionDraft(10, node, targets, AnimationReaderStateDraft(), null));
	}

	void readFocusAction(String name, AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		String Form = "focus: [API, Orders DB], focus: { at: [API, Orders DB], close: true } or focus: all";
		if (AnimationReader.scalar(node.value) == "all") {
			AnimationReaderStateDraft all = AnimationReaderStateDraft();
			all.all = true;
			actions.add(AnimationReaderActionDraft(10, node, <AnimationReaderTargetDraft>[], all, null));
			return;
		}
		AnimationReaderNode at = node;
		bool close = false;
		if (node.value.kind == 5) {
			AnimationReaderNode? targets = null;
			List<(String, AnimationReaderNode)> t3762_l = this.entries(node);
			int t3763_n = t3762_l.length;
			for (int t3764_i = 0; t3764_i < t3763_n; t3764_i++) {
				(String, AnimationReaderNode) t3765_e = t3762_l[t3764_i];
				String key = t3765_e.$1;
				AnimationReaderNode child = t3765_e.$2;
				{
					String t3766_s = key!;
					if (t3766_s == "at") {
						targets = child;
					} else if ((t3766_s == "close") && (child.value.kind == 1)) {
						close = child.value.boolean_;
					} else if (t3766_s == "close") {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not whether the view moves in: write close: true or close: false", null, false);
					} else {
						this.report(5, child, "'${key!}' is not a key of focus: write focus: [API, Orders DB], focus: { at: [API, Orders DB], close: true } or focus: all", Suggestions.closest(key!, AnimationReader.FocusActionKeys.cast<String>()), true);
					}
				}
			}
			AnimationReaderNode? t3767_p;
			if ((t3767_p = targets) == null) {
				this.report(5, node, "the focus has no at: write focus: [API, Orders DB], focus: { at: [API, Orders DB], close: true } or focus: all", null, false);
				return;
			}
			at = t3767_p!;
		}
		List<AnimationReaderTargetDraft> found = this.readTargets(at, name, 10);
		if (found.length > 0) {
			AnimationReaderStateDraft t3768_new = AnimationReaderStateDraft();
			t3768_new.close = close;
			actions.add(AnimationReaderActionDraft(10, node, found, t3768_new, null));
		}
	}

	AnimationReaderActionDraft? readAttentionMap(int kind, String name, AnimationReaderNode map, String form, List<String?> keys) {
		AnimationReaderNode? at = null;
		AnimationReaderStateDraft state = AnimationReaderStateDraft();
		bool valid = true;
		String textKey = (kind == 12) ? "label" : "text";
		String atKey = (kind == 11) ? "at" : ((kind == 12) ? "nodes" : ((kind == 30) ? "span" : "route"));
		List<(String, AnimationReaderNode)> t3769_l = this.entries(map);
		int t3770_n = t3769_l.length;
		for (int t3771_i = 0; t3771_i < t3770_n; t3771_i++) {
			(String, AnimationReaderNode) t3772_e = t3769_l[t3771_i];
			String key = t3772_e.$1;
			AnimationReaderNode child = t3772_e.$2;
			{
				if (key! == atKey) {
					at = child;
				} else if (key! == "as") {
					state.role = this.readRole(child, "the ${name}");
					valid &= state.role != null;
				} else if (key! == textKey) {
					state.text = AnimationReader.scalar(child.value);
					if ((state.text == null) || (((kind == 11) || (kind == 30)) && CharIsWhiteSpace.isNullOrWhiteSpace(state.text!))) {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not the ${textKey} of a ${name}: write a short text, such as ${form}", null, false);
						valid = false;
					}
				} else {
					this.report(5, child, "'${key!}' is not a key of ${name}: write a map such as ${form}", Suggestions.closest(key!, keys.cast<String>()), true);
					valid = false;
				}
			}
		}
		if ((((kind == 11) || (kind == 30)) && (state.text == null)) && valid) {
			this.report(5, map, "the ${name} has no text: write a map such as ${form}", null, false);
			return null;
		}
		AnimationReaderNode? t3773_p;
		if ((t3773_p = at) == null) {
			this.report(5, map, "the ${name} has no ${atKey}: write a map such as ${form}", null, false);
			return null;
		}
		if (!valid) {
			return null;
		}
		if (kind == 13) {
			List<ScopeElement> pair = <ScopeElement>[];
			String? route = null;
			if (!(((route = AnimationReader.scalar(t3773_p!.value)) != null) && (route!.length > 0))) {
				this.report(5, t3773_p!, "${AnimationReader.describe(t3773_p!.value)} is not a route: write the cause and its effect, such as ${form}", null, false);
				return null;
			}
			List<String?> suggestion = List<String?>.filled(1, null);
			String? message = null;
			if ((message = this._scope.pair(route!, pair, suggestion)) != null) {
				this.report(1, t3773_p!, message!, suggestion[0], false);
				return null;
			}
			return AnimationReaderActionDraft(kind, map, <AnimationReaderTargetDraft>[AnimationReaderTargetDraft("${this._scope.nameOf(pair[0])} -> ${this._scope.nameOf(pair[1])}", pair, null, 0, false)], state, null);
		}
		List<AnimationReaderTargetDraft> targets = this.readTargets(t3773_p!, name, kind);
		return (targets.length > 0) ? (AnimationReaderActionDraft(kind, map, targets, state, null)) : null;
	}

	bool readFillValue(AnimationReaderNode node, AnimationReaderStateDraft state) {
		String? text = null;
		if ((text = AnimationReader.scalar(node.value)) != null) {
			Int32List filled = Int32List(1);
			Int32List slots = Int32List(1);
			int t3778_p = 0;
			if ((AnimationGrammar.tryMeter(text!, filled, slots) && (((t3778_p = slots[0]) >= 1) && (t3778_p <= 64))) && (filled[0] <= slots[0])) {
				state.filled = filled[0];
				state.slots = slots[0];
				return true;
			}
			double? t3779_p;
			if (((((t3779_p = AnimationReader.number(node.value)) != null) && (t3779_p! >= 0.0)) && (t3779_p! <= 64.0)) && (t3779_p! == t3779_p!.floorToDouble())) {
				state.filled = t3779_p!.toInt();
				return true;
			}
		}
		this.report(5, node, "${AnimationReader.describe(node.value)} is not a fill: write the filled slots and the slots, such as 6/8, with 1 to 64 slots, or the filled slots alone, such as 6", null, false);
		return false;
	}

	void readMessage(int kind, String name, AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		List<String?> keys = (kind == 23) ? AnimationReader.PingActionKeys : ((kind == 24) ? AnimationReader.StreamActionKeys : AnimationReader.TravelActionKeys);
		String form = (kind == 23) ? "{ route: Client -> API, request: GET, reply: \"200\" }" : ((kind == 24) ? "{ route: Producers -> Topic, rate: steady }" : "{ from: Topic, to: [Billing, Shipping], token: order }");
		AnimationReaderMessageDraft message = AnimationReaderMessageDraft();
		message.rate = (kind == 24) ? 1 : null;
		AnimationReaderNode? route = null;
		AnimationReaderNode? from = null;
		AnimationReaderNode? to = null;
		String? request = null;
		String? reply = null;
		int? role = null;
		bool valid = true;
		if (node.value.kind != 5) {
			route = node;
		} else {
			List<(String, AnimationReaderNode)> t3780_l = this.entries(node);
			int t3781_n = t3780_l.length;
			for (int t3782_i = 0; t3782_i < t3781_n; t3782_i++) {
				(String, AnimationReaderNode) t3783_e = t3780_l[t3782_i];
				String key = t3783_e.$1;
				AnimationReaderNode child = t3783_e.$2;
				{
					if (ArrayIndexOf.indexOfStringArrayString(keys, key!) < 0) {
						this.report(5, child, "'${key!}' is not a key of ${name}: write ${StringJoin.joinStringStringArray(", ", keys.sublist(0, keys.length - 1))} or ${keys[keys.length - 1]!}", Suggestions.closest(key!, keys.cast<String>()), true);
						continue;
					}
					String t3784_s = key!;
					if (t3784_s == "route") {
						route = child;
					} else if (t3784_s == "from") {
						from = child;
					} else if (t3784_s == "to") {
						to = child;
					} else if (t3784_s == "token") {
						String? token = null;
						if (((token = AnimationReader.scalar(child.value)) != null) && (token!.length > 0)) {
							if (this._tokens.containsKey(token!)) {
								message.tokenName = token!;
							} else {
								message.token = AnimationToken(token!, null);
							}
						} else {
							this.report(5, child, "${AnimationReader.describe(child.value)} is not a token: write the name of a token under tokens:, or its text, such as \"GET /orders\"", null, false);
							valid = false;
						}
					} else if (((t3784_s == "becomes") || (t3784_s == "request")) || (t3784_s == "reply")) {
						String? text = null;
						if (!(((text = AnimationReader.scalar(child.value)) != null) && (text!.length > 0))) {
							this.report(5, child, "${AnimationReader.describe(child.value)} is not a token's text: write a short text, such as rejected", null, false);
							valid = false;
						} else if (key! == "becomes") {
							message.becomes = text!;
						} else if (key! == "request") {
							request = text!;
						} else {
							reply = text!;
						}
					} else if (t3784_s == "as") {
						role = this.readRole(child, name);
						valid &= role != null;
					} else if ((t3784_s == "each") || (t3784_s == "always")) {
						if (child.value.kind != 1) {
							this.report(5, child, "write ${key!}: true or ${key!}: false", null, false);
							valid = false;
						} else if (key! == "each") {
							message.each = child.value.boolean_;
						} else {
							message.always = child.value.boolean_;
						}
					} else if (t3784_s == "ends") {
						message.ends = this.readEnds(child);
					} else if (t3784_s == "speed") {
						String? t3789_s = AnimationReader.scalar(child.value);
						if (t3789_s == "slow") {
							message.speed = 2.0;
						} else if (t3789_s == "fast") {
							message.speed = 0.5;
						} else if (t3789_s == "normal") {
						} else if (true) {
							this.report(5, child, "${AnimationReader.describe(child.value)} is not a speed: write slow, normal or fast", (t3789_s == null) ? null : Suggestions.closest(t3789_s!, <String>["slow", "normal", "fast"]), false);
							valid = false;
						}
					} else {
						message.rate = this.readRate(child);
						valid &= message.rate != null;
					}
				}
			}
		}
		if (!valid) {
			return;
		}
		List<AnimationReaderTargetDraft> targets;
		AnimationReaderNode? t3790_p;
		if ((t3790_p = route) != null) {
			if ((from != null) || (to != null)) {
				this.report(5, node, "the ${name} has a route and from and to: write one of them, such as ${form}", null, false);
				return;
			}
			targets = this.readTargets(t3790_p!, name, kind);
		} else {
			AnimationReaderNode? t3791_p;
			AnimationReaderNode? t3792_p = null;
			if (((t3791_p = from) != null) && ((t3792_p = to) != null)) {
				targets = this.fanOut(t3791_p!, t3792_p!);
			} else {
				this.report(5, node, "the ${name} has no links: write route: and a route, or from: and to:, such as ${form}", null, false);
				return;
			}
		}
		if (targets.length == 0) {
			return;
		}
		message.role = role;
		if (message.each) {
			AnimationReader.share(targets);
		}
		if (kind != 23) {
			actions.add(AnimationReaderActionDraft(kind, node, targets, null, message));
			return;
		}
		List<AnimationReaderTargetDraft> replies = this.replies(targets, node);
		message.token = (request == null) ? null : (AnimationToken(request!, null));
		message.window = (0.0, 0.5);
		actions.add(AnimationReaderActionDraft(3, node, targets, null, message));
		if (replies.length > 0) {
			AnimationReaderMessageDraft back = message.with_((reply == null) ? null : (AnimationToken(reply!, null)), (0.5, 0.5));
			actions.add(AnimationReaderActionDraft(3, node, replies, null, back));
		}
	}

	List<AnimationReaderTargetDraft> fanOut(AnimationReaderNode fromNode, AnimationReaderNode toNode) {
		List<(AnimationReaderNode, ScopeElement)> namesFn(AnimationReaderNode node) {
			List<(AnimationReaderNode, ScopeElement)> names = <(AnimationReaderNode, ScopeElement)>[];
			bool sequence = node.value.kind == 4;
			int count = sequence ? node.value.items.length : 1;
			for (int i = 0; i < count; i++) {
				AnimationReaderNode item = sequence ? this.item(node, i) : node;
				ScopeElement? element = null;
				if ((element = this.nodeOf(item)) != null) {
					names.add((item, element!));
				}
			}
			return names;
		}
		List<(AnimationReaderNode, ScopeElement)> froms = namesFn(fromNode);
		List<(AnimationReaderNode, ScopeElement)> tos = namesFn(toNode);
		List<AnimationReaderTargetDraft> targets = <AnimationReaderTargetDraft>[];
		List<(AnimationReaderNode, ScopeElement)> t3794_l = froms;
		int t3795_n = t3794_l.length;
		for (int t3796_i = 0; t3796_i < t3795_n; t3796_i++) {
			(AnimationReaderNode, ScopeElement) t3797_e = t3794_l[t3796_i];
			AnimationReaderNode fromItem = t3797_e.$1;
			ScopeElement fromElement = t3797_e.$2;
			{
				List<(AnimationReaderNode, ScopeElement)> t3798_l = tos;
				int t3799_n = t3798_l.length;
				for (int t3800_i = 0; t3800_i < t3799_n; t3800_i++) {
					(AnimationReaderNode, ScopeElement) t3801_e = t3798_l[t3800_i];
					AnimationReaderNode toItem = t3801_e.$1;
					ScopeElement toElement = t3801_e.$2;
					{
						List<String?> problem = List<String?>.filled(1, null);
						ScopeHop? hop = null;
						if ((hop = this._scope.hop(fromElement!, toElement!, null, StringTrim.trimString(AnimationReader.scalar(fromItem.value)!), StringTrim.trimString(AnimationReader.scalar(toItem.value)!), problem)) != null) {
							targets.add(AnimationReaderTargetDraft(hop!.target, <ScopeElement>[...hop!.links], null, 0, hop!.reply));
						} else {
							this.report(1, toItem, problem[0]!, null, false);
						}
					}
				}
			}
		}
		return targets;
	}

	List<AnimationReaderTargetDraft> replies(List<AnimationReaderTargetDraft> targets, AnimationReaderNode node) {
		List<ScopeHop> hops = <ScopeHop>[];
		for (int i = targets.length - 1; i >= 0; i--) {
			AnimationReaderTargetDraft target = targets[i];
			ScopeElement? from;
			ScopeElement? to;
			ScopeRoute? route = null;
			if ((route = target.route) != null) {
				ScopeElement t3804_d = route!.hops[target.hop].from;
				ScopeElement t3805_d = route!.hops[target.hop].to;
				from = t3804_d;
				to = t3805_d;
			} else {
				ScopeElement link = target.elements[0];
				String? f = null;
				from = ((f = link.from) != null) ? this._scope.find(f!) : null;
				String? t = null;
				to = ((t = link.to) != null) ? this._scope.find(t!) : null;
				if (target.reply) {
					ScopeElement? t3808_d = to;
					ScopeElement? t3809_d = from;
					from = t3808_d;
					to = t3809_d;
				}
			}
			if ((from == null) || (to == null)) {
				continue;
			}
			List<String?> problem = List<String?>.filled(1, null);
			ScopeHop? hop = null;
			if ((hop = this._scope.hop(to!, from!, null, this._scope.nameOf(to!), this._scope.nameOf(from!), problem)) != null) {
				hops.add(hop!);
			} else {
				this.report(1, node, problem[0]!, null, false);
			}
		}
		if (hops.length == 0) {
			return <AnimationReaderTargetDraft>[];
		}
		ScopeRoute back = ScopeRoute(hops, null);
		List<AnimationReaderTargetDraft> replies = <AnimationReaderTargetDraft>[];
		for (int i = 0; i < hops.length; i++) {
			replies.add(AnimationReaderTargetDraft(hops[i].target, <ScopeElement>[...hops[i].links], back, i, hops[i].reply));
		}
		return replies;
	}

	static void share(List<AnimationReaderTargetDraft> targets) {
		Int32List groups = Int32List(targets.length);
		int count = 0;
		for (int i = 0; i < targets.length; i++) {
			ScopeRoute? route = null;
			if (((i > 0) && ((route = targets[i].route) != null)) && (identical(route!, targets[i - 1].route))) {
				groups[i] = groups[i - 1];
				continue;
			}
			groups[i] = count++;
		}
		for (int i = 0; i < targets.length; i++) {
			AnimationReaderTargetDraft shared = targets[i].copy();
			shared.share = AnimationReaderTargetShare.ofIntInt(groups[i], count);
			targets[i] = shared;
		}
	}

	void readMapped(int kind, String name, AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		if (node.value.kind != 5) {
			if (kind == 20) {
				this.report(5, node, "write scale: and a map of nodes to replicas, such as { API: 3 }, with 1 to 99", null, false);
				return;
			}
			List<AnimationReaderTargetDraft> targets = this.readTargets(node, name, kind);
			if (targets.length > 0) {
				actions.add(AnimationReaderActionDraft(kind, node, targets, AnimationReaderStateDraft(), null));
			}
			return;
		}
		List<(String, AnimationReaderNode)> t3812_l = this.entries(node);
		int t3813_n = t3812_l.length;
		for (int t3814_i = 0; t3814_i < t3813_n; t3814_i++) {
			(String, AnimationReaderNode) t3815_e = t3812_l[t3814_i];
			String key = t3815_e.$1;
			AnimationReaderNode value = t3815_e.$2;
			{
				AnimationReaderStateDraft state = AnimationReaderStateDraft();
				if ((kind == 15) && (value.value.kind == 0)) {
				} else if (kind == 15) {
					String? reason = null;
					state.text = (((reason = AnimationReader.scalar(value.value)) != null) && (reason!.length > 0)) ? reason! : null;
					if (state.text == null) {
						this.report(5, value, "${AnimationReader.describe(value.value)} is not a reason: write fail: and a map of nodes to short reasons, such as { API: timeout }", null, false);
						continue;
					}
				} else if (kind == 20) {
					double? t3818_p;
					if (((((t3818_p = AnimationReader.number(value.value)) == null) || (t3818_p! < 1.0)) || (t3818_p! > 99.0)) || (t3818_p! != t3818_p!.floorToDouble())) {
						this.report(5, value, "${AnimationReader.describe(value.value)} is not a number of replicas: write a whole number from 1 to 99, such as { API: 3 }", null, false);
						continue;
					}
					state.replicas = t3818_p!.toInt();
				} else {
					String? t3819_p;
					if ((((t3819_p = AnimationReader.scalar(value.value)) == "clear") || (t3819_p == "none")) || (t3819_p == "false")) {
						state.clear = true;
					} else if (!(AnimationReader.scalar(value.value) == "true")) {
						this.report(5, value, "${AnimationReader.describe(value.value)} is not a value of ghost: write true, or clear to bring the target back", null, false);
						continue;
					}
				}
				List<AnimationReaderTargetDraft> targets = this.readTargets(AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(MermaidValue.fromString(key!), value.keySpan, value.path, value.keySpan), name, kind);
				if (targets.length > 0) {
					actions.add(AnimationReaderActionDraft(kind, value, targets, state, null));
				}
			}
		}
	}

	void readRouted(int kind, String name, AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		(String, List<String?>) t3821_t = (kind == 18) ? ("{ route: DB -> API -> Balancer, reason: disk full }", AnimationReader.CascadeKeys) : ("{ route: Balancer -> API, times: 3, backoff: true, succeeds: true }", AnimationReader.RetryKeys);
		String? form = t3821_t.$1;
		List<String?>? keys = t3821_t.$2;
		List<AnimationReaderNode> items = <AnimationReaderNode>[];
		if ((node.value.kind == 4) && (node.value.items.length > 0)) {
			for (int i = 0; i < node.value.items.length; i++) {
				items.add(this.item(node, i));
			}
		} else {
			items.add(node);
		}
		List<AnimationReaderNode> t3822_l = items;
		int t3823_n = t3822_l.length;
		for (int t3824_i = 0; t3824_i < t3823_n; t3824_i++) {
			AnimationReaderNode item = t3822_l[t3824_i];
			{
				AnimationReaderNode? route = null;
				AnimationReaderStateDraft state = AnimationReaderStateDraft();
				state.times = 3;
				bool valid = true;
				if (AnimationReader.scalar(item.value) != null) {
					route = item;
				} else if (item.value.kind == 5) {
					List<(String, AnimationReaderNode)> t3825_l = this.entries(item);
					int t3826_n = t3825_l.length;
					for (int t3827_i = 0; t3827_i < t3826_n; t3827_i++) {
						(String, AnimationReaderNode) t3828_e = t3825_l[t3827_i];
						String key = t3828_e.$1;
						AnimationReaderNode child = t3828_e.$2;
						{
							String t3829_s = key!;
							if (t3829_s == "route") {
								route = child;
							} else if ((t3829_s == "reason") && (kind == 18)) {
								String? reason = null;
								state.text = (((reason = AnimationReader.scalar(child.value)) != null) && (reason!.length > 0)) ? reason! : null;
								if (state.text == null) {
									this.report(5, child, "${AnimationReader.describe(child.value)} is not a reason: write a short text, such as disk full", null, false);
									valid = false;
								}
							} else if ((t3829_s == "times") && (kind == 19)) {
								double? t3832_p;
								if (((((t3832_p = AnimationReader.number(child.value)) != null) && (t3832_p! >= 1.0)) && (t3832_p! <= 10.0)) && (t3832_p! == t3832_p!.floorToDouble())) {
									state.times = t3832_p!.toInt();
								} else {
									this.report(5, child, "${AnimationReader.describe(child.value)} is not a number of attempts: write a whole number from 1 to 10", null, false);
									valid = false;
								}
							} else if (((t3829_s == "backoff") || (t3829_s == "succeeds")) && (kind == 19)) {
								if (child.value.kind != 1) {
									this.report(5, child, "${AnimationReader.describe(child.value)} is not true or false: write ${key!}: true or ${key!}: false", null, false);
									valid = false;
								} else if (key! == "backoff") {
									state.backoff = child.value.boolean_;
								} else {
									state.succeeds = child.value.boolean_;
								}
							} else {
								this.report(5, child, "'${key!}' is not a key of ${name}: write a map such as ${form!}", Suggestions.closest(key!, keys!.cast<String>()), true);
								valid = false;
							}
						}
					}
				} else {
					this.report(5, item, "${AnimationReader.describe(item.value)} is not a ${name}: write a route, or a map such as ${form!}", null, false);
					continue;
				}
				AnimationReaderNode? t3833_p;
				if ((t3833_p = route) == null) {
					this.report(5, item, "the ${name} has no route: write a map such as ${form!}", null, false);
					continue;
				}
				String? text = null;
				if (((text = AnimationReader.scalar(t3833_p!.value)) == null) || (!AnimationScope.isRoute(text!))) {
					this.report(5, t3833_p!, "${AnimationReader.describe(t3833_p!.value)} is not a route: write the nodes it runs through, such as ${(kind == 18) ? "DB -> API" : "Balancer -> API"}", null, false);
					continue;
				}
				if (!valid) {
					continue;
				}
				List<AnimationReaderTargetDraft> targets = this.readTargets(t3833_p!, name, kind);
				ScopeRoute? read = null;
				if (((targets.length > 0) && ((read = targets[0].route) != null)) && (targets.length == read!.hops.length)) {
					actions.add(AnimationReaderActionDraft(kind, item, targets, state, null));
				}
			}
		}
	}

	void readMachine(int kind, String name, AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		String example = (kind == 27) ? "\"[*] -> Idle -> Loading\"" : "{ route: Ready -> Error, reason: no transition }";
		if (!this._scope.stateMachine) {
			this.report(4, node, "${name} follows the transitions of a state diagram: on a ${this._scope.typeName} write travel and a route, such as A -> B", null, false);
			return;
		}
		List<AnimationReaderNode> items = <AnimationReaderNode>[];
		if (((kind == 28) && (node.value.kind == 4)) && (node.value.items.length > 0)) {
			for (int i = 0; i < node.value.items.length; i++) {
				items.add(this.item(node, i));
			}
		} else {
			items.add(node);
		}
		List<AnimationReaderNode> t3836_l = items;
		int t3837_n = t3836_l.length;
		for (int t3838_i = 0; t3838_i < t3837_n; t3838_i++) {
			AnimationReaderNode item = t3836_l[t3838_i];
			{
				AnimationReaderNode routeNode = item;
				String? reason = null;
				if ((kind == 28) && (item.value.kind == 5)) {
					AnimationReaderNode? found = null;
					bool valid = true;
					List<(String, AnimationReaderNode)> t3839_l = this.entries(item);
					int t3840_n = t3839_l.length;
					for (int t3841_i = 0; t3841_i < t3840_n; t3841_i++) {
						(String, AnimationReaderNode) t3842_e = t3839_l[t3841_i];
						String key = t3842_e.$1;
						AnimationReaderNode child = t3842_e.$2;
						{
							if (key! == "route") {
								found = child;
							} else {
								String? text = null;
								if ((key! == "reason") && (((text = AnimationReader.scalar(child.value)) != null) && (text!.length > 0))) {
									reason = text!;
								} else if (key! == "reason") {
									this.report(5, child, "${AnimationReader.describe(child.value)} is not a reason: write a short text, such as no transition", null, false);
									valid = false;
								} else {
									this.report(5, child, "'${key!}' is not a key of try: write a map such as ${example}", Suggestions.closest(key!, AnimationReader.TryKeys.cast<String>()), true);
									valid = false;
								}
							}
						}
					}
					AnimationReaderNode? t3845_p;
					if ((t3845_p = found) == null) {
						this.report(5, item, "the try has no route: write a map such as ${example}", null, false);
						continue;
					}
					if (!valid) {
						continue;
					}
					routeNode = t3845_p!;
				}
				String? route = null;
				if (((route = AnimationReader.scalar(routeNode.value)) == null) || (!AnimationScope.isRoute(route!))) {
					this.report(5, routeNode, "${AnimationReader.describe(routeNode.value)} is not a route: write the states it runs through, such as ${example}, and quote a route that starts with [*]", null, false);
					continue;
				}
				List<ScopeRoute?> read = List<ScopeRoute?>.filled(1, null);
				List<String?> suggestion = List<String?>.filled(1, null);
				String? message = null;
				if ((message = this._scope.route(route!, read, suggestion, kind == 28)) != null) {
					this.report(1, routeNode, message!, suggestion[0], false);
					continue;
				}
				if (kind == 28) {
					if (read[0]!.hops.length != 1) {
						this.report(5, routeNode, "a try refuses one transition, so '${route!}' has one hop too many: write two states, such as Ready -> Error", null, false);
						continue;
					}
					ScopeHop hop = read[0]!.hops[0];
					if ((hop.from == hop.to) && ((hop.links.length == 0) || hop.reply)) {
						this.report(1, routeNode, "'${route!}' runs from ${this._scope.display(hop.from.element.id)} to itself, which has no transition: name a state it has a transition to, or none", null, false);
						continue;
					}
					AnimationReaderTargetDraft target = ((hop.links.length > 0) && (!hop.reply)) ? (AnimationReaderTargetDraft(hop.target, <ScopeElement>[...hop.links], read[0]!, 0, false)) : (AnimationReaderTargetDraft("${hop.from.sourceId ?? ""} -> ${hop.to.sourceId ?? ""}", <ScopeElement>[hop.from, hop.to], read[0]!, 0, false));
					AnimationReaderStateDraft state = AnimationReaderStateDraft();
					state.text = reason;
					actions.add(AnimationReaderActionDraft(kind, item, <AnimationReaderTargetDraft>[target], state, null));
					continue;
				}
				ScopeHop? back = null;
				if ((back = AnimationReader.firstReply(read[0]!.hops)) != null) {
					this.report(1, routeNode, this._scope.noLink(back!.from, this._scope.display(back!.from.element.id), this._scope.display(back!.to.element.id)), null, false);
					continue;
				}
				List<AnimationReaderTargetDraft> transitions = <AnimationReaderTargetDraft>[];
				for (int k = 0; k < read[0]!.hops.length; k++) {
					transitions.add(AnimationReaderTargetDraft(read[0]!.hops[k].target, <ScopeElement>[...read[0]!.hops[k].links], read[0]!, k, false));
				}
				AnimationReaderMessageDraft t3849_new = AnimationReaderMessageDraft();
				t3849_new.speed = (read[0]!.hops.length.toDouble()) + 0.5;
				actions.add(AnimationReaderActionDraft(kind, item, transitions, null, t3849_new));
			}
		}
	}

	List<AnimationReaderTargetDraft> readTargets(AnimationReaderNode node, String name, int? action) {
		List<AnimationReaderNode> items = <AnimationReaderNode>[];
		if (AnimationReader.scalar(node.value) != null) {
			items.add(node);
		} else if ((node.value.kind == 4) && (node.value.items.length > 0)) {
			for (int i = 0; i < node.value.items.length; i++) {
				items.add(this.item(node, i));
			}
		} else {
			this.report(5, node, "write ${name}: and a target or a list of targets, such as [A, e1]", null, false);
			return <AnimationReaderTargetDraft>[];
		}
		int? property = (((((((action != null) && (action! == 3)) || ((action != null) && (action! == 23))) || ((action != null) && (action! == 24))) || ((action != null) && (action! == 25))) || ((action != null) && (action! == 26))) || ((action != null) && (action! == 29))) ? 7 : (((action != null) && (action! == 30)) ? 19 : (((action != null) && (action! == 4)) ? 6 : (((action != null) && (action! == 5)) ? 8 : (((action != null) && (action! == 6)) ? 9 : (((action != null) && (action! == 7)) ? 10 : (((action != null) && (action! == 34)) ? 22 : (((action != null) && (action! == 8)) ? 11 : (((action != null) && (action! == 10)) ? 12 : (((action != null) && (action! == 11)) ? 13 : (((action != null) && (action! == 12)) ? 14 : (((((action != null) && (action! == 14)) || ((action != null) && (action! == 15))) || ((action != null) && (action! == 21))) ? 9 : ((((action != null) && (action! == 16)) || ((action != null) && (action! == 17))) ? 16 : (((action != null) && (action! == 22)) ? 17 : (((action != null) && (action! == 20)) ? 18 : ((((action != null) && (action! == 18)) || ((action != null) && (action! == 19))) ? 7 : (((action != null) && (action! == 32)) ? 21 : null))))))))))))))));
		List<AnimationReaderTargetDraft> targets = <AnimationReaderTargetDraft>[];
		Set<String> seen = <String>{};
		List<AnimationReaderNode> t3850_l = items;
		int t3851_n = t3850_l.length;
		for (int t3852_i = 0; t3852_i < t3851_n; t3852_i++) {
			AnimationReaderNode item = t3850_l[t3852_i];
			{
				String? text = null;
				if (!(((text = AnimationReader.scalar(item.value)) != null) && (text!.length > 0))) {
					this.report(5, item, "${AnimationReader.describe(item.value)} is not a target: write an id or a label, class:<name>, nodes, edges, msg:<n>, msg:<first>..msg:<last> or a route such as A -> B", null, false);
					continue;
				}
				if (!seen.add(text!)) {
					continue;
				}
				if (AnimationScope.isRoute(text!)) {
					List<ScopeRoute?> route = List<ScopeRoute?>.filled(1, null);
					List<String?> routeSuggestion = List<String?>.filled(1, null);
					String? routeMessage = null;
					if ((routeMessage = this._scope.route(text!, route, routeSuggestion, false)) != null) {
						this.report(1, item, routeMessage!, routeSuggestion[0], false);
						continue;
					}
					for (int hop = 0; hop < route[0]!.hops.length; hop++) {
						List<ScopeElement> links = <ScopeElement>[...route[0]!.hops[hop].links];
						if ((property != null) && (!links.any((ScopeElement e) => this.takesHere(e.element.kind, property!, action)))) {
							this.report(4, item, this.notApplicable(property!, name, links[0]), null, false);
							break;
						}
						targets.add(AnimationReaderTargetDraft(route[0]!.hops[hop].target, links, route[0]!, hop, route[0]!.hops[hop].reply));
					}
					continue;
				}
				List<ScopeElement> found = <ScopeElement>[];
				List<String?> suggestion = List<String?>.filled(1, null);
				String? message = null;
				if ((message = this._scope.resolve(text!, found, suggestion, null)) != null) {
					this.report(1, item, message!, suggestion[0], false);
					continue;
				}
				if (property != null) {
					List<ScopeElement> taking = <ScopeElement>[];
					List<ScopeElement> t3857_l = found;
					int t3858_n = t3857_l.length;
					for (int t3859_i = 0; t3859_i < t3858_n; t3859_i++) {
						ScopeElement e = t3857_l[t3859_i];
						{
							if (this.takesHere(e.element.kind, property!, action)) {
								taking.add(e);
							}
						}
					}
					if (taking.length == 0) {
						this.report(4, item, this.notApplicable(property!, name, found[0]), null, false);
						continue;
					}
					found = taking;
				}
				targets.add(AnimationReaderTargetDraft(this._scope.namesByLabel(text!) ? this._scope.nameOf(found[0]) : text!, found, null, 0, false));
			}
		}
		return targets;
	}

	TimeSpan reading(AnimationReaderStepDraft step) {
		int wordsFn(String text) {
			int count = 0;
			bool inWord = false;
			String t3860_l = text;
			int t3861_n = t3860_l.length;
			for (int t3862_i = 0; t3862_i < t3861_n; t3862_i++) {
				int c = t3860_l.codeUnitAt(t3862_i);
				{
					bool letter = !CharIsWhiteSpace.isWhiteSpace(c);
					count += (letter && (!inWord)) ? 1 : 0;
					inWord = letter;
				}
			}
			return count;
		}
		Set<String> seen = <String>{};
		int words = 0;
		void read(ScopeElement element) {
			if (seen.add(element.element.id)) {
				words += wordsFn(element.label);
			}
		}
		List<AnimationReaderActionDraft> t3863_l = step.actions;
		int t3864_n = t3863_l.length;
		for (int t3865_i = 0; t3865_i < t3864_n; t3865_i++) {
			AnimationReaderActionDraft action = t3863_l[t3865_i];
			{
				List<AnimationReaderTargetDraft> t3866_l = action.targets;
				int t3867_n = t3866_l.length;
				for (int t3868_i = 0; t3868_i < t3867_n; t3868_i++) {
					AnimationReaderTargetDraft target = t3866_l[t3868_i];
					{
						List<ScopeElement> t3869_l = target.elements;
						int t3870_n = t3869_l.length;
						for (int t3871_i = 0; t3871_i < t3870_n; t3871_i++) {
							ScopeElement element = t3869_l[t3871_i];
							{
								read(element);
								if (action.kind == 10) {
									List<List<ScopeElement>> t3872_l = this._scope.levels(element, null);
									int t3873_n = t3872_l.length;
									for (int t3874_i = 0; t3874_i < t3873_n; t3874_i++) {
										List<ScopeElement> level = t3872_l[t3874_i];
										{
											ListMembers.forEach<ScopeElement>(level, (ScopeElement t3875_v) => read(t3875_v));
										}
									}
								}
							}
						}
					}
				}
			}
		}
		int? t3876_p;
		if (((t3876_p = step.state) != null) && (this._screenStates.length > 0)) {
			List<ScopeElement> t3877_l = this._screenStates[t3876_p!].scope.elements;
			int t3878_n = t3877_l.length;
			for (int t3879_i = 0; t3879_i < t3878_n; t3879_i++) {
				ScopeElement element = t3877_l[t3879_i];
				{
					read(element);
				}
			}
		}
		TimeSpan time = TimeSpan.fromTicks(AnimationReader.ReadingPerWord.ticks * (words));
		return TimeSpan.lessThan(time, AnimationReader.ReadingLeast) ? AnimationReader.ReadingLeast : (TimeSpan.greaterThan(time, AnimationReader.ReadingMost) ? AnimationReader.ReadingMost : time);
	}

	void crossfade(List<AnimationReaderStepDraft> steps, List<TimeSpan?> begins, List<TimeSpan?> durations, List<AnimationReaderTrackBuilder> builders) {
		List<AnimationReaderTrackBuilder?> frames = List<AnimationReaderTrackBuilder?>.filled(this._screenStates.length, null);
		int state = 0;
		for (int i = 0; i < steps.length; i++) {
			int? t3880_p;
			if (((t3880_p = steps[i].state) == null) || (t3880_p! == state)) {
				continue;
			}
			TimeSpan begin = begins[i]!;
			TimeSpan end = AnimationReader.add(begin, AnimationReader.min(AnimationReader.scale(AnimationReader.StateFade, this._pace), durations[i]!));
			for (int pass = 0; pass < 2; pass++) {
				int fading = (pass == 0) ? state : t3880_p!;
				double from = (pass == 0) ? 1.0 : 0.0;
				AnimationElement frame = this._screenStates[fading].frame.element;
				AnimationReaderTrackBuilder builder = frames[fading] = frames[fading] ?? (AnimationReaderTrackBuilder(frame.id, 0, steps[i].node, <AnimationElement>[frame]));
				builder.key(begin, MermaidValue.fromNumber(from), null);
				builder.key(end, MermaidValue.fromNumber(1.0 - from), "linear");
			}
			state = t3880_p!;
		}
		List<AnimationReaderTrackBuilder?> t3881_a = frames;
		int t3882_o = 0;
		int t3883_n = frames.length;
		for (int t3884_i = 0; t3884_i < t3883_n; t3884_i++) {
			AnimationReaderTrackBuilder? frame = t3881_a[t3882_o + t3884_i];
			{
				if (frame != null) {
					builders.add(frame!);
				}
			}
		}
	}

	void showInside(List<AnimationReaderStepDraft> steps) {
		Set<String> named = <String>{};
		List<AnimationReaderStepDraft> t3885_l = steps;
		int t3886_n = t3885_l.length;
		for (int t3887_i = 0; t3887_i < t3886_n; t3887_i++) {
			AnimationReaderStepDraft step = t3885_l[t3887_i];
			{
				List<AnimationReaderActionDraft> t3888_l = step.actions;
				int t3889_n = t3888_l.length;
				for (int t3890_i = 0; t3890_i < t3889_n; t3890_i++) {
					AnimationReaderActionDraft action = t3888_l[t3890_i];
					{
						int t3891_p;
						if (((t3891_p = action.kind) == 0) || (t3891_p == 1)) {
							List<AnimationReaderTargetDraft> t3892_l = action.targets;
							int t3893_n = t3892_l.length;
							for (int t3894_i = 0; t3894_i < t3893_n; t3894_i++) {
								AnimationReaderTargetDraft target = t3892_l[t3894_i];
								{
									List<ScopeElement> t3895_l = target.elements;
									int t3896_n = t3895_l.length;
									for (int t3897_i = 0; t3897_i < t3896_n; t3897_i++) {
										ScopeElement element = t3895_l[t3897_i];
										{
											named.add(element.element.id);
										}
									}
								}
							}
						}
					}
				}
			}
		}
		List<AnimationReaderStepDraft> t3898_l = steps;
		int t3899_n = t3898_l.length;
		for (int t3900_i = 0; t3900_i < t3899_n; t3900_i++) {
			AnimationReaderStepDraft step = t3898_l[t3900_i];
			{
				List<AnimationReaderActionDraft> t3901_l = step.actions;
				int t3902_n = t3901_l.length;
				for (int t3903_i = 0; t3903_i < t3902_n; t3903_i++) {
					AnimationReaderActionDraft action = t3901_l[t3903_i];
					{
						int t3904_p;
						if (!(((t3904_p = action.kind) == 0) || (t3904_p == 1))) {
							continue;
						}
						List<ScopeElement> inside = <ScopeElement>[];
						Set<String> taken = <String>{};
						List<AnimationReaderTargetDraft> t3905_l = action.targets;
						int t3906_n = t3905_l.length;
						for (int t3907_i = 0; t3907_i < t3906_n; t3907_i++) {
							AnimationReaderTargetDraft target = t3905_l[t3907_i];
							{
								List<ScopeElement> t3908_l = target.elements;
								int t3909_n = t3908_l.length;
								for (int t3910_i = 0; t3910_i < t3909_n; t3910_i++) {
									ScopeElement element = t3908_l[t3910_i];
									{
										taken.add(element.element.id);
									}
								}
							}
						}
						List<AnimationReaderTargetDraft> t3911_l = action.targets;
						int t3912_n = t3911_l.length;
						for (int t3913_i = 0; t3913_i < t3912_n; t3913_i++) {
							AnimationReaderTargetDraft target = t3911_l[t3913_i];
							{
								List<ScopeElement> t3914_l = target.elements;
								int t3915_n = t3914_l.length;
								for (int t3916_i = 0; t3916_i < t3915_n; t3916_i++) {
									ScopeElement element = t3914_l[t3916_i];
									{
										List<List<ScopeElement>> t3917_l = this._scope.levels(element, named);
										int t3918_n = t3917_l.length;
										for (int t3919_i = 0; t3919_i < t3918_n; t3919_i++) {
											List<ScopeElement> level = t3917_l[t3919_i];
											{
												List<ScopeElement> t3920_l = level;
												int t3921_n = t3920_l.length;
												for (int t3922_i = 0; t3922_i < t3921_n; t3922_i++) {
													ScopeElement held = t3920_l[t3922_i];
													{
														if ((!named.contains(held.element.id)) && taken.add(held.element.id)) {
															inside.add(held);
														}
													}
												}
											}
										}
									}
								}
							}
						}
						listAddRange(action.targets, this.targets(inside));
					}
				}
			}
		}
	}

	AnimationReaderExpansion generate(List<AnimationReaderStepDraft> steps, int? shared) {
		TimeSpan stepDuration = this._stepDuration ?? TimeSpan.fromSecondsLong(1);
		if (this._scope.screen) {
			this.showInside(steps);
		}
		List<TimeSpan?> begins = TimeSpan.newArray(steps.length);
		List<TimeSpan?> durations = TimeSpan.newArray(steps.length);
		List<TimeSpan?> bases = TimeSpan.newArray(steps.length);
		TimeSpan total = TimeSpan.zero;
		AnimationReaderWalkPlan? walk = (this._scope.screen && steps.any(AnimationReader.walks)) ? this.planWalk(steps) : null;
		for (int i = 0; i < steps.length; i++) {
			TimeSpan own = steps[i].duration ?? ((((walk == null) ? null : walk!.steps[i]) != null) ? walk!.natural[i]! : ((this._scope.screen && (this._stepDuration == null)) ? this.reading(steps[i]) : stepDuration));
			bases[i] = own;
			durations[i] = steps[i].duration ?? AnimationReader.scale(own, AnimationReader.slowest(steps[i].actions));
			begins[i] = total;
			total = AnimationReader.add(total, durations[i]!);
		}
		Map<String, AnimationToken> declared = Map<String, AnimationToken>.of(this._tokens);
		(AnimationToken?, AnimationToken?) tokens(AnimationReaderMessageDraft? message) {
			if (message == null) {
				return (null, null);
			}
			String? name = null;
			AnimationToken? carried = ((name = message!.tokenName) != null) ? (dictionaryGet<String, AnimationToken>(declared, name!)) : message!.token;
			String? text = null;
			if ((text = message!.becomes) != null) {
				return (carried, AnimationToken(text!, message!.role ?? ((carried == null) ? null : carried!.role)));
			}
			int? t3925_p;
			if ((t3925_p = message!.role) != null) {
				AnimationToken recoloured = (carried ?? (AnimationToken("", null))).copy();
				recoloured.role = t3925_p!;
				return (recoloured, null);
			}
			return (carried, null);
		}
		Map<String, bool> visible = <String, bool>{};
		List<Set<String>?> highlighted = List<Set<String>?>.filled(steps.length, null);
		List<Set<String>?> pulsed = List<Set<String>?>.filled(steps.length, null);
		List<Set<String>?> pulled = List<Set<String>?>.filled(steps.length, null);
		for (int i = 0; i < steps.length; i++) {
			highlighted[i] = <String>{};
			pulsed[i] = <String>{};
			pulled[i] = <String>{};
			List<AnimationReaderActionDraft> t3926_l = steps[i].actions;
			int t3927_n = t3926_l.length;
			for (int t3928_i = 0; t3928_i < t3927_n; t3928_i++) {
				AnimationReaderActionDraft action = t3926_l[t3928_i];
				{
					int t3929_p;
					if (((((t3929_p = action.kind) == 2) || (t3929_p == 14)) || (t3929_p == 15)) || ((action.kind == 5) && (!action.state!.clear))) {
						List<AnimationReaderTargetDraft> t3930_l = action.targets;
						int t3931_n = t3930_l.length;
						for (int t3932_i = 0; t3932_i < t3931_n; t3932_i++) {
							AnimationReaderTargetDraft target = t3930_l[t3932_i];
							{
								List<ScopeElement> t3933_l = target.elements;
								int t3934_n = t3933_l.length;
								for (int t3935_i = 0; t3935_i < t3934_n; t3935_i++) {
									ScopeElement element = t3933_l[t3935_i];
									{
										if (element.pullOnly) {
											pulled[i]!.add(AnimationReader.targetOf(element));
										}
									}
								}
							}
						}
					}
					if ((action.kind == 29) && this._scope.lands) {
						List<AnimationReaderTargetDraft> t3936_l = action.targets;
						int t3937_n = t3936_l.length;
						for (int t3938_i = 0; t3938_i < t3937_n; t3938_i++) {
							AnimationReaderTargetDraft target = t3936_l[t3938_i];
							{
								List<ScopeElement> t3939_l = target.elements;
								int t3940_n = t3939_l.length;
								for (int t3941_i = 0; t3941_i < t3940_n; t3941_i++) {
									ScopeElement element = t3939_l[t3941_i];
									{
										if (element.element.kind == 0) {
											dictionaryTryAdd(visible, AnimationReader.targetOf(element), false);
										}
									}
								}
							}
						}
					}
					List<AnimationReaderTargetDraft> t3942_l = action.targets;
					int t3943_n = t3942_l.length;
					for (int t3944_i = 0; t3944_i < t3943_n; t3944_i++) {
						AnimationReaderTargetDraft target = t3942_l[t3944_i];
						{
							int t3945_p;
							if (((t3945_p = action.kind) == 0) || (t3945_p == 1)) {
								dictionaryTryAdd(visible, target.target, action.kind == 1);
							} else if (action.kind == 2) {
								highlighted[i]!.add(target.target);
								pulsed[i]!.add(target.target);
							} else if (action.kind == 21) {
								List<AnimationReaderTargetDraft> t3946_l = this.each(target);
								int t3947_n = t3946_l.length;
								for (int t3948_i = 0; t3948_i < t3947_n; t3948_i++) {
									AnimationReaderTargetDraft each = t3946_l[t3948_i];
									{
										highlighted[i]!.add(each.target);
									}
								}
							}
						}
					}
				}
			}
		}
		List<AnimationReaderTrackBuilder> builders = <AnimationReaderTrackBuilder>[];
		Map<(String, int), AnimationReaderTrackBuilder> merged = <(String, int), AnimationReaderTrackBuilder>{};
		AnimationReaderTrackBuilder mergedFn(AnimationReaderTargetDraft target, int property, AnimationReaderNode origin) {
			List<AnimationReaderTrackBuilder?> builder = List<AnimationReaderTrackBuilder?>.filled(1, null);
			if (!(dictionaryTryGetValue<(String, int), AnimationReaderTrackBuilder>(merged, (target.target, property), builder, null))) {
				builder[0] = AnimationReaderTrackBuilder(target.target, property, origin, AnimationReader.takingAnimationReaderTargetDraftAnimationProperty(target, property));
				merged[(target.target, property)] = builder[0]!;
				builders.add(builder[0]!);
			}
			return builder[0]!;
		}
		AnimationReaderTrackBuilder stateFn(AnimationReaderTargetDraft target, int property, AnimationReaderNode origin, TimeSpan begin) {
			AnimationReaderTrackBuilder builder = mergedFn(target, property, origin);
			if ((builder.keys.length == 0) && TimeSpan.greaterThan(begin, TimeSpan.zero)) {
				builder.key(TimeSpan.zero, AnimationReader.none, null);
			}
			return builder;
		}
		void land(AnimationReaderTargetDraft node, AnimationReaderNode origin, TimeSpan start, TimeSpan length) {
			if (dictionaryGetValueOrDefault<String, bool>(visible, node.target, true)) {
				return;
			}
			visible[node.target] = true;
			String? id = node.elements[0].sourceId;
			List<ScopeElement> into = <ScopeElement>[];
			List<ScopeElement> t3949_l = this._scope.elements;
			int t3950_n = t3949_l.length;
			for (int t3951_i = 0; t3951_i < t3950_n; t3951_i++) {
				ScopeElement e = t3949_l[t3951_i];
				{
					if ((e.element.kind == 2) && (e.to == id)) {
						into.add(e);
					}
				}
			}
			List<AnimationReaderTargetDraft> links = this.targets(into);
			TimeSpan landing = start;
			if (links.length > 0) {
				List<AnimationReaderTargetDraft> t3952_l = links;
				int t3953_n = t3952_l.length;
				for (int t3954_i = 0; t3954_i < t3953_n; t3954_i++) {
					AnimationReaderTargetDraft link = t3952_l[t3954_i];
					{
						builders.add(AnimationReader.travelBuilder(link, origin, start, AnimationReader.half(length), false, null, false, null, null, 0, null, 0));
					}
				}
				landing = AnimationReader.add(start, AnimationReader.half(length));
			}
			AnimationReaderTrackBuilder fade = mergedFn(node, 0, origin);
			fade.key(landing, MermaidValue.fromNumber(0.0), null);
			fade.key(AnimationReader.add(landing, AnimationReader.half(length)), MermaidValue.fromNumber(1.0), "ease-out");
		}
		void slideFn(ScopeElement slice, AnimationReaderNode origin, TimeSpan begin, TimeSpan half, bool show_) {
			(double, double)? t3955_p = null;
			if ((!slice.pullOnly) || ((t3955_p = slice.pull) == null)) {
				return;
			}
			AnimationReaderTrackBuilder slide = mergedFn(AnimationReaderTargetDraft(AnimationReader.targetOf(slice), <ScopeElement>[slice], null, 0, false), 1, origin);
			MermaidValue outside = AnimationReader.out(t3955_p!, 40.0);
			slide.set(begin, show_ ? outside : (slide.valueAt(begin) ?? AnimationReader.out(t3955_p!, 0.0)), null);
			slide.set(half, show_ ? AnimationReader.out(t3955_p!, 0.0) : outside, "ease-out");
		}
		void pullOut(ScopeElement slice, AnimationReaderNode origin, int i, bool pulse) {
			(double, double)? t3956_p = null;
			if ((!slice.pullOnly) || ((t3956_p = slice.pull) == null)) {
				return;
			}
			String id = AnimationReader.targetOf(slice);
			TimeSpan begin = begins[i]!;
			TimeSpan half = AnimationReader.add(begin, AnimationReader.half(durations[i]!));
			AnimationReaderTrackBuilder pull = mergedFn(AnimationReaderTargetDraft(id, <ScopeElement>[slice], null, 0, false), 1, origin);
			if ((i == 0) || (!pulled[i - 1]!.contains(id))) {
				pull.set(begin, pull.valueAt(begin) ?? AnimationReader.out(t3956_p!, 0.0), null);
			}
			if (pulse) {
				pull.set(AnimationReader.add(begin, AnimationReader.quarter(durations[i]!)), AnimationReader.out(t3956_p!, 15.0), "ease-out");
				pull.set(half, AnimationReader.out(t3956_p!, 10.0), "ease-in-out");
			} else {
				pull.set(half, AnimationReader.out(t3956_p!, 10.0), "ease-out");
			}
			if ((i + 1) < steps.length) {
				pull.set(begins[i + 1]!, AnimationReader.out(t3956_p!, 10.0), null);
				if (!pulled[i + 1]!.contains(id)) {
					pull.set(AnimationReader.add(begins[i + 1]!, AnimationReader.quarter(durations[i + 1]!)), AnimationReader.out(t3956_p!, 0.0), "ease-in-out");
				}
			}
		}
		bool pullsOut(AnimationReaderTargetDraft node, AnimationReaderNode origin, int i) {
			if ((node.elements.length == 0) || (!node.elements.every((ScopeElement e) => e.pullOnly))) {
				return false;
			}
			List<ScopeElement> t3957_l = node.elements;
			int t3958_n = t3957_l.length;
			for (int t3959_i = 0; t3959_i < t3958_n; t3959_i++) {
				ScopeElement slice = t3957_l[t3959_i];
				{
					pullOut(slice, origin, i, false);
				}
			}
			return true;
		}
		void clear(AnimationReaderTargetDraft target, int property, TimeSpan begin) {
			List<AnimationReaderTrackBuilder?> builder = List<AnimationReaderTrackBuilder?>.filled(1, null);
			if ((dictionaryTryGetValue<(String, int), AnimationReaderTrackBuilder>(merged, (target.target, property), builder, null)) && (builder[0]!.keys.length > 0)) {
				builder[0]!.set(begin, AnimationReader.none, null);
			}
		}
		void fadeFn(AnimationReaderTargetDraft target, AnimationReaderNode origin, TimeSpan begin, TimeSpan half, double to) {
			AnimationReaderTrackBuilder fade = mergedFn(target, 0, origin);
			MermaidValue? last = null;
			double from = ((fade.keys.length > 0) && (((last = fade.valueAt(begin)) != null) && (last!.kind == 2))) ? last!.number : 1.0;
			if ((fade.keys.length == 0) || TimeSpan.lessThan(fade.lastKey, begin)) {
				fade.key(begin, MermaidValue.fromNumber(from), null);
			}
			fade.set(half, MermaidValue.fromNumber(to), "ease-out");
		}
		void retry(AnimationReaderActionDraft action, TimeSpan begin, TimeSpan duration) {
			AnimationReaderStateDraft state = action.state!;
			ScopeRoute route = action.targets[0].route!;
			int times = state.times;
			double units = (times.toDouble()) + 1.0;
			TimeSpan atFn(double unit) => AnimationReader.add(begin, TimeSpan.fromTicks((((duration.ticks.toDouble()) * unit) / units).toInt()));
			for (int k = 0; (k + 1) < times; k++) {
				units += state.backoff ? JsMath.pow(2.0, k.toDouble()) : 1.0;
			}
			TimeSpan end = AnimationReader.add(begin, duration);
			AnimationReaderTargetDraft first = this.targets(<ScopeElement>[route.first])[0];
			AnimationReaderTrackBuilder badge = stateFn(first, 9, action.node, begin);
			MermaidValue badgeBefore = badge.valueAt(begin) ?? AnimationReader.none;
			List<AnimationReaderTargetDraft> links = <AnimationReaderTargetDraft>[];
			List<AnimationReaderTargetDraft> t3962_l = action.targets;
			int t3963_n = t3962_l.length;
			for (int t3964_i = 0; t3964_i < t3963_n; t3964_i++) {
				AnimationReaderTargetDraft target = t3962_l[t3964_i];
				{
					listAddRange(links, this.each(target));
				}
			}
			List<AnimationReaderTrackBuilder> roles = <AnimationReaderTrackBuilder>[];
			List<AnimationReaderTargetDraft> t3965_l = links;
			int t3966_n = t3965_l.length;
			for (int t3967_i = 0; t3967_i < t3966_n; t3967_i++) {
				AnimationReaderTargetDraft l = t3965_l[t3967_i];
				{
					roles.add(stateFn(l, 8, action.node, begin));
				}
			}
			List<MermaidValue> rolesBefore = <MermaidValue>[];
			List<AnimationReaderTrackBuilder> t3968_l = roles;
			int t3969_n = t3968_l.length;
			for (int t3970_i = 0; t3970_i < t3969_n; t3970_i++) {
				AnimationReaderTrackBuilder r = t3968_l[t3970_i];
				{
					rolesBefore.add(r.valueAt(begin) ?? AnimationReader.none);
				}
			}
			double unit = 0.0;
			for (int k = 0; k < times; k++) {
				bool last = (k + 1) == times;
				String counted = "${k + 1}/${times}";
				badge.set(atFn(unit), AnimationReader.badgeValue(counted, 2), null);
				List<AnimationReaderTargetDraft> t3971_l = action.targets;
				int t3972_n = t3971_l.length;
				for (int t3973_i = 0; t3973_i < t3972_n; t3973_i++) {
					AnimationReaderTargetDraft hop = t3971_l[t3973_i];
					{
						TimeSpan hopBegin = atFn(unit + ((hop.hop.toDouble()) / (action.targets.length.toDouble())));
						TimeSpan hopEnd = atFn(unit + (((hop.hop + 1).toDouble()) / (action.targets.length.toDouble())));
						builders.add(AnimationReader.travelBuilder(hop, action.node, hopBegin, TimeSpan.subtraction(hopEnd, hopBegin), true, null, true, null, null, 0, null, null));
					}
				}
				unit++;
				TimeSpan arrived = atFn(unit);
				int role = (last && state.succeeds) ? 0 : 1;
				ListMembers.forEach<AnimationReaderTrackBuilder>(roles, (AnimationReaderTrackBuilder r) => r.set(arrived, AnimationReader.roleValue(role), null));
				if (last) {
					badge.set(arrived, AnimationReader.badgeValue(counted, role), null);
					break;
				}
				unit += state.backoff ? JsMath.pow(2.0, k.toDouble()) : 1.0;
				ListMembers.forEach<AnimationReaderTrackBuilder>(roles, (AnimationReaderTrackBuilder r) => r.set(atFn(unit), AnimationReader.none, null));
			}
			badge.set(end, badgeBefore, null);
			for (int r = 0; r < roles.length; r++) {
				roles[r].set(end, rolesBefore[r], null);
			}
		}
		Map<String, AnimationReaderStateMemory> memory = <String, AnimationReaderStateMemory>{};
		AnimationReaderStateMemory memoryFn(String target) {
			List<AnimationReaderStateMemory?> remembered = List<AnimationReaderStateMemory?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, AnimationReaderStateMemory>(memory, target, remembered, null))) {
				memory[target] = remembered[0] = AnimationReaderStateMemory();
			}
			return remembered[0]!;
		}
		Map<String, AnimationReaderFailure> failures = <String, AnimationReaderFailure>{};
		AnimationReaderFailure failureOf(String target) {
			List<AnimationReaderFailure?> failure = List<AnimationReaderFailure?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, AnimationReaderFailure>(failures, target, failure, null))) {
				failures[target] = failure[0] = AnimationReaderFailure();
			}
			return failure[0]!;
		}
		Set<String> cut = <String>{};
		Set<String> ghosted = <String>{};
		bool cutFn(AnimationReaderTargetDraft link, AnimationReaderNode origin, TimeSpan begin, TimeSpan half) {
			if (!cut.add(link.target)) {
				return false;
			}
			fadeFn(link, origin, begin, half, ghosted.contains(link.target) ? math.min(0.35, 0.4) : 0.35);
			stateFn(link, 16, origin, begin).set(begin, MermaidValue.true_, null);
			return true;
		}
		void fail(AnimationReaderTargetDraft node, AnimationReaderNode origin, TimeSpan begin, TimeSpan half, String? reason, bool cuts, bool pulled) {
			AnimationReaderFailure failure = failureOf(node.target);
			if (!pulled) {
				stateFn(node, 8, origin, begin).set(begin, AnimationReader.roleValue(1), null);
			}
			String? text = null;
			if ((text = reason ?? (failure.hung ? "timeout" : null)) != null) {
				stateFn(node, 9, origin, begin).set(begin, AnimationReader.badgeValue(text!, 1), null);
			}
			if (failure.hung) {
				clear(node, 10, begin);
				dictionaryRemove(memory, node.target);
				failure.hung = false;
			}
			if (!cuts) {
				return;
			}
			String? id = node.elements[0].sourceId;
			List<ScopeElement> links = this.linksAt(id, true);
			if (links.length == 0) {
				links = this.linksAt(id, false);
			}
			List<AnimationReaderTargetDraft> t3975_l = this.targets(links);
			int t3976_n = t3975_l.length;
			for (int t3977_i = 0; t3977_i < t3976_n; t3977_i++) {
				AnimationReaderTargetDraft link = t3975_l[t3977_i];
				{
					if (cutFn(link, origin, begin, half)) {
						failure.cuts.add(link);
					}
				}
			}
		}
		void restore(AnimationReaderTargetDraft link, AnimationReaderNode origin, TimeSpan begin, TimeSpan half) {
			if (cut.remove(link.target)) {
				fadeFn(link, origin, begin, half, ghosted.contains(link.target) ? 0.4 : 1.0);
				stateFn(link, 16, origin, begin).set(begin, AnimationReader.none, null);
			}
		}
		void ghost(AnimationReaderTargetDraft target, AnimationReaderNode origin, TimeSpan begin, TimeSpan half, bool on) {
			if (on ? (!ghosted.add(target.target)) : (!ghosted.remove(target.target))) {
				return;
			}
			fadeFn(target, origin, begin, half, on ? (cut.contains(target.target) ? math.min(0.35, 0.4) : 0.4) : (cut.contains(target.target) ? 0.35 : 1.0));
			stateFn(target, 17, origin, begin).set(begin, on ? MermaidValue.true_ : AnimationReader.none, null);
		}
		void recover(AnimationReaderTargetDraft node, AnimationReaderNode origin, int step) {
			TimeSpan begin = begins[step]!;
			TimeSpan duration = durations[step]!;
			TimeSpan half = AnimationReader.add(begin, AnimationReader.half(duration));
			clear(node, 8, begin);
			clear(node, 9, begin);
			List<AnimationReaderFailure?> failure = List<AnimationReaderFailure?>.filled(1, null);
			if ((dictionaryTryGetValue<String, AnimationReaderFailure>(failures, node.target, failure, null)) && dictionaryRemove(failures, node.target)) {
				if (failure[0]!.hung) {
					clear(node, 10, begin);
					dictionaryRemove(memory, node.target);
				}
				List<AnimationReaderTargetDraft> t3978_l = failure[0]!.cuts;
				int t3979_n = t3978_l.length;
				for (int t3980_i = 0; t3980_i < t3979_n; t3980_i++) {
					AnimationReaderTargetDraft link = t3978_l[t3980_i];
					{
						restore(link, origin, begin, half);
					}
				}
				List<AnimationReaderTargetDraft> t3981_l = failure[0]!.links;
				int t3982_n = t3981_l.length;
				for (int t3983_i = 0; t3983_i < t3982_n; t3983_i++) {
					AnimationReaderTargetDraft link = t3981_l[t3983_i];
					{
						clear(link, 8, begin);
					}
				}
			}
			if (pulsed[step]!.contains(node.target) || (node.elements[0].element.kind != 0)) {
				return;
			}
			AnimationReaderTrackBuilder pulse = mergedFn(node, 2, origin);
			if ((pulse.keys.length == 0) || (!(pulse.lastKey == begin))) {
				pulse.key(begin, MermaidValue.fromNumber(1.0), null);
			}
			pulse.key(AnimationReader.add(begin, AnimationReader.quarter(duration)), MermaidValue.fromNumber(1.12), "ease-out");
			pulse.key(half, MermaidValue.fromNumber(1.0), "ease-in-out");
		}
		void cascade(AnimationReaderActionDraft action, TimeSpan begin, TimeSpan duration) {
			ScopeRoute route = action.targets[0].route!;
			double share = (duration.ticks.toDouble()) / ((action.targets.length + 1).toDouble());
			fail(this.targets(<ScopeElement>[route.first])[0], action.node, begin, AnimationReader.add(begin, AnimationReader.half(duration)), action.state!.text, false, false);
			List<AnimationReaderTargetDraft> t3984_l = action.targets;
			int t3985_n = t3984_l.length;
			for (int t3986_i = 0; t3986_i < t3985_n; t3986_i++) {
				AnimationReaderTargetDraft hop = t3984_l[t3986_i];
				{
					TimeSpan hopBegin = AnimationReader.add(begin, TimeSpan.fromTicks((share * (hop.hop.toDouble())).toInt()));
					TimeSpan arrived = AnimationReader.add(begin, TimeSpan.fromTicks((share * ((hop.hop + 1).toDouble())).toInt()));
					builders.add(AnimationReader.travelBuilder(hop, action.node, hopBegin, TimeSpan.subtraction(arrived, hopBegin), true, null, true, null, null, 0, null, null));
					AnimationReaderFailure reached = failureOf(AnimationReader.targetOf(route.hops[hop.hop].to));
					List<AnimationReaderTargetDraft> t3987_l = this.each(hop);
					int t3988_n = t3987_l.length;
					for (int t3989_i = 0; t3989_i < t3988_n; t3989_i++) {
						AnimationReaderTargetDraft link = t3987_l[t3989_i];
						{
							stateFn(link, 8, action.node, begin).set(arrived, AnimationReader.roleValue(1), null);
							reached.links.add(link);
						}
					}
					stateFn(this.targets(<ScopeElement>[route.hops[hop.hop].to])[0], 8, action.node, begin).set(arrived, AnimationReader.roleValue(1), null);
				}
			}
		}
		Map<String, int> replicas = <String, int>{};
		AnimationReaderTargetDraft? ring = null;
		void ringFn(ScopeElement state, AnimationReaderNode origin, TimeSpan at) {
			AnimationReaderTargetDraft t3991_p;
			List<AnimationReaderTargetDraft> t3990_p;
			AnimationReaderTargetDraft? next = (AnimationReader.takes(state.element.kind, 8) && (((t3990_p = this.targets(<ScopeElement>[state])) != null) && ((t3990_p.length == 1) && ((identical(t3991_p = t3990_p[0], t3991_p)) || true)))) ? t3991_p : null;
			if ((ring != null) && (ring!.target != ((next == null) ? null : next!.target))) {
				stateFn(ring!, 8, origin, at).set(at, AnimationReader.none, null);
			}
			if ((next != null) && (((ring == null) ? null : ring!.target) != next!.target)) {
				stateFn(next!, 8, origin, at).set(at, AnimationReader.roleValue(3), null);
			}
			ring = next;
		}
		void run(AnimationReaderActionDraft action, TimeSpan begin, TimeSpan duration) {
			ScopeRoute route = action.targets[0].route!;
			TimeSpan end = AnimationReader.add(begin, duration);
			TimeSpan moving = AnimationReader.scale(duration, (action.targets.length.toDouble()) / ((action.targets.length.toDouble()) + 0.5));
			ringFn(route.first, action.node, begin);
			List<AnimationReaderTargetDraft> t3992_l = action.targets;
			int t3993_n = t3992_l.length;
			for (int t3994_i = 0; t3994_i < t3993_n; t3994_i++) {
				AnimationReaderTargetDraft hop = t3992_l[t3994_i];
				{
					(TimeSpan, TimeSpan) t3995_t = AnimationReader.part(begin, moving, hop.hop, action.targets.length);
					TimeSpan start = t3995_t.$1;
					TimeSpan length = t3995_t.$2;
					String? name = AnimationReader.event(route.hops[hop.hop]);
					builders.add(AnimationReader.travelBuilder(hop, action.node, start, length, name == null, end, true, (name == null) ? null : (AnimationToken(name!, null)), null, 0, null, null));
					ringFn(route.hops[hop.hop].to, action.node, AnimationReader.add(start, length));
				}
			}
		}
		void try_(AnimationReaderActionDraft action, int step) {
			TimeSpan begin = begins[step]!;
			AnimationReaderTargetDraft target = action.targets[0];
			ScopeHop hop = target.route!.hops[0];
			String? reason = action.state!.text;
			ringFn(hop.from, action.node, begin);
			if (target.elements[0].element.kind == 2) {
				TimeSpan end = AnimationReader.add(begin, durations[step]!);
				AnimationToken token = AnimationToken(AnimationReader.event(hop) ?? "", 1);
				builders.add(AnimationReader.travelBuilder(target, action.node, begin, durations[step]!, false, end, true, token, null, 2, null, null));
				if (reason != null) {
					AnimationReaderTrackBuilder callout = stateFn(target, 13, action.node, begin);
					callout.set(begin, AnimationReader.noteValue("text", reason!, 1), null);
					if ((step + 1) < steps.length) {
						callout.key(begins[step + 1]!, AnimationReader.none, null);
					}
				}
				return;
			}
			List<AnimationElement> refusedElements = <AnimationElement>[];
			List<ScopeElement> t3997_l = target.elements;
			int t3998_n = t3997_l.length;
			for (int t3999_i = 0; t3999_i < t3998_n; t3999_i++) {
				ScopeElement e = t3997_l[t3999_i];
				{
					refusedElements.add(e.element);
				}
			}
			AnimationReaderTrackBuilder refused = AnimationReaderTrackBuilder(target.target, 15, action.node, refusedElements);
			if (TimeSpan.greaterThan(begin, TimeSpan.zero)) {
				refused.key(TimeSpan.zero, AnimationReader.none, null);
			}
			refused.key(begin, AnimationReader.noteValue("text", reason, 1), null);
			if ((step + 1) < steps.length) {
				refused.key(begins[step + 1]!, AnimationReader.none, null);
			}
			builders.add(refused);
		}
		double? playhead = null;
		void sweep(AnimationReaderActionDraft action, TimeSpan begin, TimeSpan duration) {
			AnimationPlan plan = this._scope.plan!;
			double to = action.state!.date!;
			double from = playhead ?? plan.start;
			AnimationReaderTrackBuilder head = mergedFn(action.targets[0], 20, action.node);
			if ((head.keys.length == 0) || TimeSpan.lessThan(head.lastKey, begin)) {
				head.key(begin, MermaidValue.fromString(plan.format(from)), null);
			}
			head.key(AnimationReader.add(begin, duration), MermaidValue.fromString(plan.format(to)), "linear");
			List<ScopeElement> swept = <ScopeElement>[];
			List<ScopeElement> t4000_l = action.targets[0].elements;
			int t4001_n = t4000_l.length;
			for (int t4002_i = 0; t4002_i < t4001_n; t4002_i++) {
				ScopeElement e = t4000_l[t4002_i];
				{
					List<(double, double)?> span = List<(double, double)?>.filled(1, null);
					if (((dictionaryTryGetValue<String, (double, double)>(plan.tasks, e.element.id, span, (0.0, 0.0))) && (span[0]!.$1 >= math.min(from, to))) && (span[0]!.$1 < math.max(from, to))) {
						swept.add(e);
					}
				}
			}
			JsSort.sort<ScopeElement>(swept, (ScopeElement a, ScopeElement b) => NumberCompare.compareToDoubleDouble((dictionaryGet<String, (double, double)>(plan.tasks, a.element.id)).$1, (dictionaryGet<String, (double, double)>(plan.tasks, b.element.id)).$1).toDouble());
			List<String> reached = <String>[];
			List<ScopeElement> t4003_l = swept;
			int t4004_n = t4003_l.length;
			for (int t4005_i = 0; t4005_i < t4004_n; t4005_i++) {
				ScopeElement e = t4003_l[t4005_i];
				{
					reached.add(e.label);
				}
			}
			action.state!.text = (reached.length > 0) ? StringJoin.joinStringIEnumerable(", ", reached) : plan.format(to);
			playhead = to;
		}
		Map<String, String> columns = <String, String>{};
		void move(AnimationReaderActionDraft action, TimeSpan begin, TimeSpan half) {
			AnimationBoard board = this._scope.board!;
			ScopeElement to = action.state!.column!;
			List<AnimationReaderTargetDraft> t4006_l = this.targets(AnimationReader.elementsOf(action.targets));
			int t4007_n = t4006_l.length;
			for (int t4008_i = 0; t4008_i < t4007_n; t4008_i++) {
				AnimationReaderTargetDraft card = t4006_l[t4008_i];
				{
					String id = card.elements[0].element.id;
					String? from = null;
					if (((from = (columns[id]) ?? board.columnOf(id)) == null) || (from! == to.element.id)) {
						continue;
					}
					AnimationReaderTrackBuilder slide = mergedFn(card, 21, action.node);
					if ((slide.keys.length == 0) || TimeSpan.lessThan(slide.lastKey, begin)) {
						ScopeElement? standing = null;
						List<ScopeElement> t4010_l = board.columns;
						int t4011_n = t4010_l.length;
						for (int t4012_i = 0; t4012_i < t4011_n; t4012_i++) {
							ScopeElement column = t4010_l[t4012_i];
							{
								if (column.element.id == from!) {
									standing = column;
									break;
								}
							}
						}
						slide.key(begin, MermaidValue.fromString(AnimationReader.targetOf(standing ?? (throw StateError("The board has no column '${from!}'.")))), null);
					}
					slide.key(half, MermaidValue.fromString(AnimationReader.targetOf(to)), "ease-in-out");
					columns[id] = to.element.id;
				}
			}
		}
		Set<String> revealed = <String>{};
		void expandFn(AnimationReaderActionDraft action, int index, TimeSpan begin, TimeSpan duration) {
			Set<String> later = <String>{};
			for (int s = index + 1; s < steps.length; s++) {
				List<AnimationReaderActionDraft> t4013_l = steps[s].actions;
				int t4014_n = t4013_l.length;
				for (int t4015_i = 0; t4015_i < t4014_n; t4015_i++) {
					AnimationReaderActionDraft expand = t4013_l[t4015_i];
					{
						if (expand.kind != 33) {
							continue;
						}
						List<AnimationReaderTargetDraft> t4016_l = expand.targets;
						int t4017_n = t4016_l.length;
						for (int t4018_i = 0; t4018_i < t4017_n; t4018_i++) {
							AnimationReaderTargetDraft target = t4016_l[t4018_i];
							{
								List<ScopeElement> t4019_l = target.elements;
								int t4020_n = t4019_l.length;
								for (int t4021_i = 0; t4021_i < t4020_n; t4021_i++) {
									ScopeElement e = t4019_l[t4021_i];
									{
										later.add(e.element.id);
									}
								}
							}
						}
					}
				}
			}
			List<ScopeElement> t4022_l = AnimationReader.nodesOf(AnimationReader.elementsOf(action.targets));
			int t4023_n = t4022_l.length;
			for (int t4024_i = 0; t4024_i < t4023_n; t4024_i++) {
				ScopeElement node = t4022_l[t4024_i];
				{
					List<List<ScopeElement>> levels = this._scope.levels(node, later);
					for (int k = 0; k < levels.length; k++) {
						(TimeSpan, TimeSpan) t4025_t = AnimationReader.part(begin, duration, k, levels.length);
						TimeSpan start = t4025_t.$1;
						TimeSpan length = t4025_t.$2;
						List<AnimationReaderTargetDraft> t4026_l = this.targets(levels[k]);
						int t4027_n = t4026_l.length;
						for (int t4028_i = 0; t4028_i < t4027_n; t4028_i++) {
							AnimationReaderTargetDraft target = t4026_l[t4028_i];
							{
								if (!revealed.add(target.target)) {
									continue;
								}
								if (target.elements[0].element.kind == 2) {
									builders.add(AnimationReader.travelBuilder(target, action.node, start, AnimationReader.half(length), false, null, false, null, null, 0, null, 0));
									continue;
								}
								AnimationReaderTrackBuilder fade = mergedFn(target, 0, action.node);
								fade.key(start, MermaidValue.fromNumber(0.0), null);
								fade.key(AnimationReader.add(start, AnimationReader.half(length)), MermaidValue.fromNumber(1.0), "ease-out");
							}
						}
					}
				}
			}
		}
		List<AnimationReaderNode> marks = <AnimationReaderNode>[];
		for (int i = 0; i < steps.length; i++) {
			this._checkpoint.check(0, 0);
			AnimationReaderStepDraft step = steps[i];
			TimeSpan begin = begins[i]!;
			TimeSpan duration = durations[i]!;
			TimeSpan half = AnimationReader.add(begin, AnimationReader.half(duration));
			bool last = (i + 1) == steps.length;
			Set<String> travelled = <String>{};
			List<AnimationReaderActionDraft> t4029_l = step.actions;
			int t4030_n = t4029_l.length;
			for (int t4031_i = 0; t4031_i < t4030_n; t4031_i++) {
				AnimationReaderActionDraft action = t4029_l[t4031_i];
				{
					if (action.kind == 3) {
						List<AnimationReaderTargetDraft> t4032_l = action.targets;
						int t4033_n = t4032_l.length;
						for (int t4034_i = 0; t4034_i < t4033_n; t4034_i++) {
							AnimationReaderTargetDraft target = t4032_l[t4034_i];
							{
								travelled.add(target.target);
							}
						}
					}
				}
			}
			Map<String, TimeSpan> landed = <String, TimeSpan>{};
			List<AnimationReaderActionDraft> t4035_l = step.actions;
			int t4036_n = t4035_l.length;
			for (int t4037_i = 0; t4037_i < t4036_n; t4037_i++) {
				AnimationReaderActionDraft play = t4035_l[t4037_i];
				{
					if (play.kind != 29) {
						continue;
					}
					List<AnimationReaderTargetDraft> each = this.targets(AnimationReader.elementsOf(play.targets));
					for (int k = 0; k < each.length; k++) {
						(TimeSpan, TimeSpan) t4038_t = AnimationReader.part(begin, duration, k, each.length);
						TimeSpan start = t4038_t.$1;
						TimeSpan length = t4038_t.$2;
						dictionaryTryAdd(landed, each[k].target, AnimationReader.add(start, AnimationReader.half(length)));
					}
				}
			}
			List<AnimationReaderActionDraft> t4039_l = step.actions;
			int t4040_n = t4039_l.length;
			for (int t4041_i = 0; t4041_i < t4040_n; t4041_i++) {
				AnimationReaderActionDraft action = t4039_l[t4041_i];
				{
					int t4042_p;
					if (((t4042_p = action.kind) == 36) || (t4042_p == 37)) {
						continue;
					}
					if (action.kind == 18) {
						cascade(action, begin, duration);
						continue;
					}
					if (action.kind == 19) {
						retry(action, begin, duration);
						continue;
					}
					if (action.kind == 27) {
						run(action, begin, duration);
						continue;
					}
					if (action.kind == 28) {
						try_(action, i);
						continue;
					}
					if (action.kind == 31) {
						sweep(action, begin, duration);
						continue;
					}
					if (action.kind == 32) {
						move(action, begin, half);
						continue;
					}
					if (action.kind == 33) {
						expandFn(action, i, begin, duration);
						continue;
					}
					AnimationReaderStateDraft? t4043_p = null;
					if ((action.kind == 10) && (((t4043_p = action.state) != null) && (t4043_p!.all == true))) {
						List<AnimationReaderTrackBuilder> t4045_l = builders;
						int t4046_n = t4045_l.length;
						for (int t4047_i = 0; t4047_i < t4046_n; t4047_i++) {
							AnimationReaderTrackBuilder lifted = t4045_l[t4047_i];
							{
								MermaidValue? t4048_p = null;
								if (((lifted.property == 12) && (lifted.keys.length > 0)) && (!((((t4048_p = lifted.keys[lifted.keys.length - 1].getItem("value")) != null) && (t4048_p!.kind == 3)) && (t4048_p!.string == "none")))) {
									lifted.set(begin, AnimationReader.none, null);
								}
							}
						}
						continue;
					}
					if (action.kind == 29) {
						List<AnimationReaderTargetDraft> each = this.targets(AnimationReader.elementsOf(action.targets));
						for (int k = 0; k < each.length; k++) {
							(TimeSpan, TimeSpan) t4051_t = AnimationReader.part(begin, duration, k, each.length);
							TimeSpan start = t4051_t.$1;
							TimeSpan length = t4051_t.$2;
							if (each[k].elements[0].element.kind == 0) {
								land(each[k], action.node, start, length);
								continue;
							}
							builders.add(AnimationReader.travelBuilder(each[k], action.node, start, length, false, null, false, null, null, 0, null, 0));
						}
						continue;
					}
					int t4052_p;
					if ((((t4052_p = action.kind) == 12) || (t4052_p == 13)) || (t4052_p == 30)) {
						int t4053_s;
						int property = ((t4053_s = action.kind) == 12) ? 14 : ((t4053_s == 30) ? 19 : 15);
						List<AnimationElement> elements = <AnimationElement>[];
						Set<AnimationElement> seen = <AnimationElement>{};
						List<AnimationReaderTargetDraft> t4054_l = action.targets;
						int t4055_n = t4054_l.length;
						for (int t4056_i = 0; t4056_i < t4055_n; t4056_i++) {
							AnimationReaderTargetDraft target = t4054_l[t4056_i];
							{
								List<ScopeElement> t4057_l = target.elements;
								int t4058_n = t4057_l.length;
								for (int t4059_i = 0; t4059_i < t4058_n; t4059_i++) {
									ScopeElement e = t4057_l[t4059_i];
									{
										if (this.takesHere(e.element.kind, property, null) && seen.add(e.element)) {
											elements.add(e.element);
										}
									}
								}
							}
						}
						AnimationReaderTrackBuilder attention = AnimationReaderTrackBuilder(action.targets[0].target, property, action.node, elements);
						if ((action.kind == 12) || ((action.kind == 30) && (action.targets.length > 1))) {
							List<MermaidValue> named = <MermaidValue>[];
							List<AnimationReaderTargetDraft> t4061_l = action.targets;
							int t4062_n = t4061_l.length;
							for (int t4063_i = 0; t4063_i < t4062_n; t4063_i++) {
								AnimationReaderTargetDraft target = t4061_l[t4063_i];
								{
									named.add(MermaidValue.fromString(target.target));
								}
							}
							attention.targetValue = MermaidValue.fromItems(named);
						}
						if (TimeSpan.greaterThan(begin, TimeSpan.zero)) {
							attention.key(TimeSpan.zero, AnimationReader.none, null);
						}
						attention.key(begin, AnimationReader.noteValue((action.kind == 12) ? "label" : "text", action.state!.text, action.state!.role), null);
						if (!last) {
							attention.key(begins[i + 1]!, AnimationReader.none, null);
						}
						builders.add(attention);
						continue;
					}
					(AnimationToken?, AnimationToken?) t4064_t = tokens(action.message);
					AnimationToken? token = t4064_t.$1;
					AnimationToken? becomes = t4064_t.$2;
					List<AnimationReaderTargetDraft> t4065_l = action.targets;
					int t4066_n = t4065_l.length;
					for (int t4067_i = 0; t4067_i < t4066_n; t4067_i++) {
						AnimationReaderTargetDraft target = t4065_l[t4067_i];
						{
							int t4068_s = action.kind;
							if (t4068_s == 14) {
								List<AnimationReaderTargetDraft> t4069_l = this.each(target);
								int t4070_n = t4069_l.length;
								for (int t4071_i = 0; t4071_i < t4070_n; t4071_i++) {
									AnimationReaderTargetDraft node = t4069_l[t4071_i];
									{
										double waited = MathRound.roundDouble(TimeSpan.fromTicks(((duration.ticks.toDouble()) * 0.75).toInt()).totalMilliseconds);
										if (!pullsOut(node, action.node, i)) {
											stateFn(node, 8, action.node, begin).set(begin, AnimationReader.roleValue(2), null);
										}
										AnimationReaderTrackBuilder wait = stateFn(node, 10, action.node, begin);
										wait.set(begin, AnimationReader.countValue(0.0, "ms", 2), null);
										wait.key(AnimationReader.add(begin, TimeSpan.fromTicks(((duration.ticks.toDouble()) * 0.75).toInt())), AnimationReader.countValue(waited, "ms", 2), "linear");
										AnimationReaderStateMemory stalled = memoryFn(node.target);
										double t4072_d = waited;
										stalled.count = t4072_d;
										stalled.unit = "ms";
										failureOf(node.target).hung = true;
									}
								}
							} else if (t4068_s == 15) {
								List<AnimationReaderTargetDraft> t4073_l = this.each(target);
								int t4074_n = t4073_l.length;
								for (int t4075_i = 0; t4075_i < t4074_n; t4075_i++) {
									AnimationReaderTargetDraft node = t4073_l[t4075_i];
									{
										fail(node, action.node, begin, half, action.state!.text, true, pullsOut(node, action.node, i));
									}
								}
							} else if (t4068_s == 16) {
								List<AnimationReaderTargetDraft> t4076_l = this.each(target);
								int t4077_n = t4076_l.length;
								for (int t4078_i = 0; t4078_i < t4077_n; t4078_i++) {
									AnimationReaderTargetDraft link = t4076_l[t4078_i];
									{
										cutFn(link, action.node, begin, half);
									}
								}
							} else if (t4068_s == 17) {
								List<AnimationReaderTargetDraft> t4079_l = this.each(target);
								int t4080_n = t4079_l.length;
								for (int t4081_i = 0; t4081_i < t4080_n; t4081_i++) {
									AnimationReaderTargetDraft link = t4079_l[t4081_i];
									{
										restore(link, action.node, begin, half);
									}
								}
							} else if (t4068_s == 20) {
								List<AnimationReaderTargetDraft> t4082_l = this.each(target);
								int t4083_n = t4082_l.length;
								for (int t4084_i = 0; t4084_i < t4083_n; t4084_i++) {
									AnimationReaderTargetDraft node = t4082_l[t4084_i];
									{
										int running = dictionaryGetValueOrDefault<String, int>(replicas, node.target, 1);
										int scaled = action.state!.replicas!;
										if (running != scaled) {
											AnimationReaderTrackBuilder stack_ = stateFn(node, 18, action.node, begin);
											stack_.set(begin, MermaidValue.fromNumber(running.toDouble()), null);
											stack_.key(half, MermaidValue.fromNumber(scaled.toDouble()), "ease-out");
											replicas[node.target] = scaled;
										}
									}
								}
							} else if (t4068_s == 21) {
								List<AnimationReaderTargetDraft> t4085_l = this.each(target);
								int t4086_n = t4085_l.length;
								for (int t4087_i = 0; t4087_i < t4086_n; t4087_i++) {
									AnimationReaderTargetDraft node = t4085_l[t4087_i];
									{
										recover(node, action.node, i);
									}
								}
							} else if (t4068_s == 22) {
								List<AnimationReaderTargetDraft> t4088_l = this.each(target);
								int t4089_n = t4088_l.length;
								for (int t4090_i = 0; t4090_i < t4089_n; t4090_i++) {
									AnimationReaderTargetDraft element = t4088_l[t4090_i];
									{
										ghost(element, action.node, begin, half, !action.state!.clear);
									}
								}
							} else if (t4068_s == 10) {
								AnimationReaderTrackBuilder focus = stateFn(target, 12, action.node, begin);
								focus.set(begin, MermaidValue.fromString(action.state!.close ? "close" : "on"), null);
								if (!last) {
									focus.key(begins[i + 1]!, AnimationReader.none, null);
								} else if (action.state!.endsWithStep) {
									TimeSpan lifted = TimeSpan.subtraction(AnimationReader.add(begin, duration), FocusLowering.Fade);
									focus.key(TimeSpan.greaterThan(lifted, half) ? lifted : half, AnimationReader.none, null);
								}
							} else if (t4068_s == 11) {
								AnimationReaderTrackBuilder callout = stateFn(target, 13, action.node, begin);
								callout.set(begin, AnimationReader.noteValue("text", action.state!.text, action.state!.role), null);
								if (!last) {
									callout.key(begins[i + 1]!, AnimationReader.none, null);
								}
							} else if ((t4068_s == 0) || (t4068_s == 1)) {
								bool show_ = action.kind == 0;
								if ((dictionaryGet<String, bool>(visible, target.target)) != show_) {
									visible[target.target] = show_;
									AnimationReaderTrackBuilder fade = mergedFn(target, 0, action.node);
									fade.key(begin, MermaidValue.fromNumber((show_ ? 0 : 1).toDouble()), null);
									fade.key(half, MermaidValue.fromNumber((show_ ? 1 : 0).toDouble()), "ease-out");
									List<ScopeElement> t4091_l = target.elements;
									int t4092_n = t4091_l.length;
									for (int t4093_i = 0; t4093_i < t4092_n; t4093_i++) {
										ScopeElement slid = t4091_l[t4093_i];
										{
											slideFn(slid, action.node, begin, half, show_);
										}
									}
								}
							} else if (t4068_s == 2) {
								List<ScopeElement> t4094_l = target.elements;
								int t4095_n = t4094_l.length;
								for (int t4096_i = 0; t4096_i < t4095_n; t4096_i++) {
									ScopeElement slice = t4094_l[t4096_i];
									{
										pullOut(slice, action.node, i, true);
									}
								}
								if (target.elements.any((ScopeElement e) {
									int t4097_p;
									return (!(((t4097_p = e.element.kind) == 2) || (t4097_p == 4))) && (!e.pullOnly);
								})) {
									AnimationReaderTrackBuilder pulse = mergedFn(target, 2, action.node);
									if ((!(pulse.lastKey == begin)) || (pulse.keys.length == 0)) {
										pulse.key(begin, MermaidValue.fromNumber(1.0), null);
									}
									pulse.key(AnimationReader.add(begin, AnimationReader.quarter(duration)), MermaidValue.fromNumber(1.12), "ease-out");
									pulse.key(half, MermaidValue.fromNumber(1.06), "ease-in-out");
									if (!last) {
										pulse.key(begins[i + 1]!, MermaidValue.fromNumber(1.06), null);
										if (!highlighted[i + 1]!.contains(target.target)) {
											pulse.key(AnimationReader.add(begins[i + 1]!, AnimationReader.quarter(durations[i + 1]!)), MermaidValue.fromNumber(1.0), "ease-in-out");
										}
									}
								}
								if ((!travelled.contains(target.target)) && target.elements.any((ScopeElement e) => AnimationReader.takes(e.element.kind, 7))) {
									builders.add(AnimationReader.travelBuilder(target, action.node, begin, duration, false, null, true, null, null, 0, null, null));
								}
							} else if ((((t4068_s == 3) || (t4068_s == 24)) || (t4068_s == 25)) || (t4068_s == 26)) {
								builders.add(AnimationReader.messageBuilder(action, target, token, becomes, begin, duration, bases[i]!, total));
							} else if (t4068_s == 5) {
								MermaidValue role = action.state!.clear ? AnimationReader.none : MermaidValue.fromString(AnimationReader.RoleNames[action.state!.role!]!);
								List<ScopeElement> t4098_l = target.elements;
								int t4099_n = t4098_l.length;
								for (int t4100_i = 0; t4100_i < t4099_n; t4100_i++) {
									ScopeElement slice = t4098_l[t4100_i];
									{
										if (!action.state!.clear) {
											pullOut(slice, action.node, i, false);
										}
									}
								}
								List<AnimationReaderTargetDraft> t4101_l = ((landed.length > 0) && target.elements.any((ScopeElement e) => landed.containsKey(AnimationReader.targetOf(e)))) ? this.each(target) : (<AnimationReaderTargetDraft>[target]);
								int t4102_n = t4101_l.length;
								for (int t4103_i = 0; t4103_i < t4102_n; t4103_i++) {
									AnimationReaderTargetDraft marked = t4101_l[t4103_i];
									{
										if (marked.elements.every((ScopeElement e) => e.pullOnly)) {
											continue;
										}
										TimeSpan at = dictionaryGetValueOrDefault<String, TimeSpan>(landed, marked.target, begin);
										stateFn(marked, 8, action.node, at).set(at, role, null);
									}
								}
							} else if (t4068_s == 6) {
								stateFn(target, 9, action.node, begin).set(begin, AnimationReader.badgeValue(action.state!.text!, action.state!.role), null);
							} else if (t4068_s == 7) {
								AnimationReaderStateMemory counted = memoryFn(target.target);
								double from = action.state!.from ?? (counted.count ?? 0.0);
								double to = action.state!.to!;
								String unit = action.state!.unit ?? counted.unit;
								AnimationReaderTrackBuilder counter = stateFn(target, 10, action.node, begin);
								counter.set(begin, AnimationReader.countValue(from, unit, action.state!.role), null);
								counter.key(half, AnimationReader.countValue(to, unit, action.state!.role), "ease-out");
								double t4104_d = to;
								String t4105_d = unit;
								counted.count = t4104_d;
								counted.unit = t4105_d;
							} else if (t4068_s == 34) {
								List<AnimationReaderTargetDraft> t4106_l = this.each(target);
								int t4107_n = t4106_l.length;
								for (int t4108_i = 0; t4108_i < t4107_n; t4108_i++) {
									AnimationReaderTargetDraft bar = t4106_l[t4108_i];
									{
										AnimationReaderStateMemory held = memoryFn(bar.target);
										double start = action.state!.from ?? (held.bar ?? (dictionaryGetValueOrDefault<String, double>(this._scope.values, bar.elements[0].element.id, 0.0)));
										AnimationReaderTrackBuilder grown = mergedFn(bar, 22, action.node);
										if ((grown.keys.length == 0) && TimeSpan.greaterThan(begin, TimeSpan.zero)) {
											grown.key(TimeSpan.zero, MermaidValue.fromNumber(start), null);
										}
										grown.set(begin, MermaidValue.fromNumber(start), null);
										grown.key(half, MermaidValue.fromNumber(action.state!.to!), "ease-out");
										held.bar = action.state!.to;
									}
								}
							} else if (t4068_s == 8) {
								AnimationReaderStateMemory metered = memoryFn(target.target);
								int slots = action.state!.slots ?? (metered.slots ?? 8);
								int filled = math.min(action.state!.filled!, slots);
								AnimationReaderTrackBuilder meter = stateFn(target, 11, action.node, begin);
								meter.set(begin, AnimationReader.meterValue(((metered.slots != null) && (metered.slots! == slots)) ? (metered.filled ?? 0) : 0, slots), null);
								meter.key(half, AnimationReader.meterValue(filled, slots), "ease-out");
								int t4109_d = filled;
								int t4110_d = slots;
								metered.filled = t4109_d;
								metered.slots = t4110_d;
							} else if (t4068_s == 9) {
								Int32List t4111_a = Int32List.fromList([8, 9, 10, 11]);
								int t4112_o = 0;
								int t4113_n = t4111_a.length;
								for (int t4114_i = 0; t4114_i < t4113_n; t4114_i++) {
									int property = t4111_a[t4112_o + t4114_i];
									{
										List<AnimationReaderTrackBuilder?> cleared = List<AnimationReaderTrackBuilder?>.filled(1, null);
										if ((dictionaryTryGetValue<(String, int), AnimationReaderTrackBuilder>(merged, (target.target, property), cleared, null)) && (cleared[0]!.keys.length > 0)) {
											cleared[0]!.set(begin, AnimationReader.none, null);
										}
									}
								}
								dictionaryRemove(memory, target.target);
								List<AnimationReaderFailure?> waiting = List<AnimationReaderFailure?>.filled(1, null);
								if (dictionaryTryGetValue<String, AnimationReaderFailure>(failures, target.target, waiting, null)) {
									waiting[0]!.hung = false;
								}
							} else {
								AnimationReaderTrackBuilder flow = mergedFn(target, 6, action.node);
								if ((flow.keys.length == 0) && TimeSpan.greaterThan(total, begin)) {
									double patterns = math.max(1.0, MathRound.roundDouble((45.0 * TimeSpan.subtraction(total, begin).totalSeconds) / 14.0));
									flow.key(begin, AnimationReader.dash(0.0), null);
									flow.key(total, AnimationReader.dash((((target.reply ? 1 : (-1)).toDouble()) * patterns) * 14.0), "linear");
								}
							}
						}
					}
					AnimationReaderMessageDraft? carrier = null;
					String? name = null;
					AnimationToken? carried = null;
					if ((((carrier = action.message) != null) && ((name = carrier!.tokenName) != null)) && ((carried = becomes ?? token) != null)) {
						declared[name!] = carried!;
					}
				}
			}
			marks.add(this.mark(step, i + 1, AnimationReader.add(begin, duration)));
		}
		if (this._screenStates.length > 1) {
			this.crossfade(steps, begins, durations, builders);
		}
		if (walk != null) {
			this.walkTracks(steps, begins, durations, walk!, builders);
		}
		List<AnimationReaderGeneratedTrack> generated = <AnimationReaderGeneratedTrack>[];
		List<AnimationReaderTrackBuilder> t4118_l = builders;
		int t4119_n = t4118_l.length;
		for (int t4120_i = 0; t4120_i < t4119_n; t4120_i++) {
			AnimationReaderTrackBuilder builder = t4118_l[t4120_i];
			{
				AnimationReaderGeneratedTrack? track = null;
				if ((track = builder.toTrack()) != null) {
					generated.add(track!);
				}
			}
		}
		return AnimationReaderExpansion(generated, marks, AnimationReader.introListTimeSpanArrayNullableIntTimeSpan(steps, begins, shared, total), shared ?? steps.length, total);
	}

	static String? event(ScopeHop hop) {
		String? text = null;
		if (((text = hop.text) != null) && (text!.length > 0)) {
			return text!;
		}
		List<String> labels = <String>[];
		Set<String> seen = <String>{};
		List<ScopeElement> t4124_l = hop.links;
		int t4125_n = t4124_l.length;
		for (int t4126_i = 0; t4126_i < t4125_n; t4126_i++) {
			ScopeElement l = t4124_l[t4126_i];
			{
				String label = StringTrim.trimString(l.label);
				if (seen.add(label)) {
					labels.add(label);
				}
			}
		}
		String? shared = null;
		return ((labels != null) && ((labels.length == 1) && (((shared = labels[0]) != null) && (shared!.length > 0)))) ? shared! : null;
	}

	List<AnimationReaderTargetDraft> each(AnimationReaderTargetDraft target) {
		return this.targets(target.elements);
	}

	static MermaidValue roleValue(int role) {
		return MermaidValue.fromString(AnimationReader.RoleNames[role]!);
	}

	static MermaidValue out((double, double) way, double distance) {
		return AnimationReader.point(MathRound.roundDoubleInt(way.$1 * distance, 3) + 0.0, MathRound.roundDoubleInt(way.$2 * distance, 3) + 0.0);
	}

	static TimeSpan introListTimeSpanArrayNullableIntTimeSpan(List<AnimationReaderStepDraft> steps, List<TimeSpan?> begins, int? shared, TimeSpan total) {
		int limit = shared ?? steps.length;
		int count = 0;
		AnimationReaderStepDraft? leading = null;
		List<AnimationReaderActionDraft>? actions = null;
		while ((((count < limit) && (((leading = steps[count]) != null) && (leading!.label == null))) && (((actions = leading!.actions) != null) && (actions!.length > 0))) && actions!.every((AnimationReaderActionDraft a) => a.kind == 0)) {
			count++;
		}
		return (count == 0) ? TimeSpan.zero : ((count < steps.length) ? begins[count]! : ((shared == null) ? TimeSpan.zero : total));
	}

	static AnimationReaderTrackBuilder messageBuilder(AnimationReaderActionDraft action, AnimationReaderTargetDraft target, AnimationToken? token, AnimationToken? becomes, TimeSpan begin, TimeSpan duration, TimeSpan basis, TimeSpan total) {
		AnimationReaderMessageDraft? message = action.message;
		TimeSpan span = (message == null) ? duration : AnimationReader.min(duration, AnimationReader.scale(basis, message!.speed));
		(double, double) t4133_t = (message == null) ? (0.0, 1.0) : message!.window;
		double windowStart = t4133_t.$1;
		double windowLength = t4133_t.$2;
		TimeSpan start = AnimationReader.add(begin, AnimationReader.scale(span, windowStart));
		TimeSpan length = AnimationReader.scale(span, windowLength);
		(TimeSpan, TimeSpan) t4134_t = AnimationReader.part(start, length, target.share.index, target.share.count);
		start = t4134_t.$1;
		length = t4134_t.$2;
		ScopeRoute? route = null;
		(int, int) t4136_t = ((route = target.route) != null) ? (target.hop, route!.hops.length) : (0, 1);
		int hop = t4136_t.$1;
		int hops = t4136_t.$2;
		(TimeSpan, TimeSpan) t4137_t = AnimationReader.part(start, length, hop, hops);
		start = t4137_t.$1;
		length = t4137_t.$2;
		TimeSpan until = AnimationReader.add(begin, duration);
		if (action.kind == 24) {
			return message!.always ? AnimationReader.travelBuilder(target, action.node, TimeSpan.zero, total, false, null, false, null, null, 0, message!.rate, null) : AnimationReader.travelBuilder(target, action.node, start, length, false, null, false, null, null, 0, message!.rate, null);
		}
		int t4138_p;
		if (((t4138_p = action.kind) == 25) || (t4138_p == 26)) {
			return AnimationReader.travelBuilder(target, action.node, start, length, false, null, false, null, null, 0, null, (action.kind == 25) ? 0 : 1);
		}
		String? text = null;
		if ((token == null) && ((text = (target.route == null) ? null : target.route!.text) != null)) {
			token = AnimationToken(text!, null);
		}
		if ((becomes != null) && (hops > 1)) {
			if ((2 * (hop + 1)) <= hops) {
				becomes = null;
			} else if ((2 * hop) >= hops) {
				AnimationToken t4140_d = becomes!;
				token = t4140_d;
				becomes = null;
			}
		}
		int ends = ((hop + 1) == hops) ? ((message == null) ? 0 : message!.ends) : 0;
		return AnimationReader.travelBuilder(target, action.node, start, length, token == null, until, true, token, becomes, ends, null, null);
	}

	static (TimeSpan, TimeSpan) part(TimeSpan start, TimeSpan length, int index, int count) {
		if (count <= 1) {
			return (start, length);
		}
		TimeSpan from = AnimationReader.add(start, TimeSpan.fromTicks((length.ticks ~/ (count)) * (index)));
		TimeSpan to = ((index + 1) == count) ? AnimationReader.add(start, length) : AnimationReader.add(start, TimeSpan.fromTicks((length.ticks ~/ (count)) * (index + 1)));
		return (from, TimeSpan.subtraction(to, from));
	}

	static AnimationReaderTrackBuilder travelBuilder(AnimationReaderTargetDraft target, AnimationReaderNode origin, TimeSpan begin, TimeSpan duration, bool dot, TimeSpan? until, bool highlight, AnimationToken? token, AnimationToken? becomes, int ends, int? stream, int? link) {
		AnimationReaderTrackBuilder builder = AnimationReaderTrackBuilder(target.target, 7, origin, AnimationReader.takingAnimationReaderTargetDraftAnimationProperty(target, 7));
		Map<String, MermaidValue> span = <String, MermaidValue>{};
		span["begin"] = AnimationReader.time(begin);
		span["dur"] = AnimationReader.time(duration);
		span["ease"] = MermaidValue.fromString("linear");
		if (dot) {
			span["dot"] = MermaidValue.true_;
		}
		if (highlight) {
			MermaidValue t4142_c;
			if ((until != null) && TimeSpan.greaterThan(until!, AnimationReader.add(begin, duration))) {
				Map<String, MermaidValue> t4141_new = <String, MermaidValue>{};
				t4141_new["until"] = AnimationReader.time(until!);
				t4142_c = MermaidValue.fromEntries(t4141_new);
			} else {
				t4142_c = MermaidValue.true_;
			}
			span["highlight"] = t4142_c;
		}
		if (token != null) {
			span["token"] = AnimationReader.tokenValue(token!);
		}
		if (becomes != null) {
			span["becomes"] = AnimationReader.tokenValue(becomes!);
		}
		if (ends != 0) {
			span["ends"] = MermaidValue.fromString(AnimationReader.EndNames[ends]!);
		}
		if (stream != null) {
			span["stream"] = MermaidValue.fromString(AnimationReader.RateNames[stream!]!);
		}
		if (link != null) {
			span[(link! == 0) ? "draw" : "erase"] = MermaidValue.true_;
		}
		builder.travel = MermaidValue.fromEntries(span);
		return builder;
	}

	static MermaidValue tokenValue(AnimationToken token) {
		if ((token.role == null) && (token.text.length > 0)) {
			return MermaidValue.fromString(token.text);
		}
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		if (token.text.length > 0) {
			entries["text"] = MermaidValue.fromString(token.text);
		}
		int? t4143_p;
		if ((t4143_p = token.role) != null) {
			entries["as"] = MermaidValue.fromString(AnimationReader.RoleNames[t4143_p!]!);
		}
		return MermaidValue.fromEntries(entries);
	}

	static TimeSpan scale(TimeSpan time, double factor) {
		return (factor == 1.0) ? time : TimeSpan.fromTicks(math.min(MathRound.roundDouble((time.ticks.toDouble()) * factor), TimeSpan.maxValue.ticks.toDouble()).toInt());
	}

	static TimeSpan min(TimeSpan a, TimeSpan b) {
		return TimeSpan.lessThan(a, b) ? a : b;
	}

	static List<AnimationElement> takingAnimationReaderTargetDraftAnimationProperty(AnimationReaderTargetDraft target, int property) {
		return AnimationReader.takingListAnimationProperty(target.elements, property);
	}

	static List<AnimationElement> takingListAnimationProperty(List<ScopeElement> elements, int property) {
		List<AnimationElement> taking = <AnimationElement>[];
		List<ScopeElement> t4144_l = elements;
		int t4145_n = t4144_l.length;
		for (int t4146_i = 0; t4146_i < t4145_n; t4146_i++) {
			ScopeElement e = t4144_l[t4146_i];
			{
				if (AnimationReader.takes(e.element.kind, property)) {
					taking.add(e.element);
				}
			}
		}
		return taking;
	}

	AnimationReaderNode mark(AnimationReaderStepDraft step, int number, TimeSpan end) {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		entries["at"] = AnimationReader.time(end);
		entries["label"] = MermaidValue.fromString(step.label ?? this.defaultLabel(step, number));
		AnimationReaderActionDraft? travel = null;
		if ((travel = ListMembers.find<AnimationReaderActionDraft>(step.actions, (AnimationReaderActionDraft a) {
			int t4147_p;
			return (((((((t4147_p = a.kind) == 3) || (t4147_p == 24)) || (t4147_p == 25)) || (t4147_p == 26)) || (t4147_p == 27)) || (t4147_p == 28)) || (t4147_p == 29);
		})) != null) {
			(String?, String?) t4149_t = travel!.targets[0].ends;
			String? ends_1 = t4149_t.$1;
			String? ends_2 = t4149_t.$2;
			String? from = null;
			String? to = null;
			if (((from = ends_1) != null) && ((to = ends_2) != null)) {
				entries["from"] = MermaidValue.fromString(from!);
				entries["to"] = MermaidValue.fromString(to!);
			}
		}
		return AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(MermaidValue.fromEntries(entries), step.node.span, step.node.path, YamlSpan());
	}

	String defaultLabel(AnimationReaderStepDraft step, int number) {
		int? t4152_p;
		if (((t4152_p = step.state) != null) && (this._screenStates.length > 0)) {
			return this._screenStates[t4152_p!].name;
		}
		String? walked = null;
		if ((walked = this.walkLabel(step)) != null) {
			return walked!;
		}
		List<AnimationReaderActionDraft> t4154_l = step.actions;
		int t4155_n = t4154_l.length;
		for (int t4156_i = 0; t4156_i < t4155_n; t4156_i++) {
			AnimationReaderActionDraft action = t4154_l[t4156_i];
			{
				List<AnimationReaderTargetDraft> t4157_l = action.targets;
				int t4158_n = t4157_l.length;
				for (int t4159_i = 0; t4159_i < t4158_n; t4159_i++) {
					AnimationReaderTargetDraft routed = t4157_l[t4159_i];
					{
						String? text = null;
						if ((text = (routed.route == null) ? null : routed.route!.text) != null) {
							return text!;
						}
					}
				}
			}
		}
		int t4162_p = 0;
		AnimationReaderActionDraft t4161_p;
		AnimationReaderStateDraft? t4163_p = null;
		if (((step.actions.length == 0) || (((t4161_p = step.actions[0]) != null) && ((((t4162_p = t4161_p.kind) == 1) || (t4162_p == 4)) || (t4162_p == 9)))) || (((t4163_p = step.actions[0].state) != null) && (t4163_p!.all == true))) {
			return AnimationReader.stepLabel(number);
		}
		AnimationReaderActionDraft? noted = null;
		AnimationReaderStateDraft? notedState = null;
		String? note = null;
		int t4166_p;
		if ((((((noted = step.actions[0]) != null) && (((((((t4166_p = noted!.kind) == 11) || (t4166_p == 12)) || (t4166_p == 13)) || (t4166_p == 30)) || (t4166_p == 31)) || (t4166_p == 32))) && ((notedState = noted!.state) != null)) && ((note = notedState!.text) != null)) && (!CharIsWhiteSpace.isNullOrWhiteSpace(note!))) {
			return note!;
		}
		AnimationReaderActionDraft? lit = null;
		AnimationReaderStateDraft? litState = null;
		String? way = null;
		if (((((lit = step.actions[0]) != null) && (lit!.kind == 2)) && ((litState = lit!.state) != null)) && ((way = litState!.text) != null)) {
			return way!;
		}
		ScopeElement t4178_p;
		ScopeElement t4179_p;
		List<ScopeElement> t4177_p;
		AnimationReaderTargetDraft t4176_p;
		List<AnimationReaderTargetDraft> t4175_p;
		AnimationReaderActionDraft t4173_p;
		if ((((t4173_p = step.actions[0]) != null) && (t4173_p.kind == 13)) && (((t4175_p = t4173_p.targets) != null) && ((t4175_p.length == 1) && (((t4176_p = t4175_p[0]) != null) && (((t4177_p = t4176_p.elements) != null) && (((t4177_p.length == 2) && ((identical(t4178_p = t4177_p[0], t4178_p)) || true)) && ((identical(t4179_p = t4177_p[1], t4179_p)) || true))))))) {
			return "${t4178_p.label} \u2192 ${t4179_p.label}";
		}
		AnimationReaderActionDraft? machine = null;
		ScopeRoute? route = null;
		int t4181_p;
		if ((((machine = step.actions[0]) != null) && (((t4181_p = machine!.kind) == 27) || (t4181_p == 28))) && ((route = machine!.targets[0].route) != null)) {
			String? reason = null;
			String? name = null;
			return (((reason = (machine!.state == null) ? null : machine!.state!.text) != null) && (!CharIsWhiteSpace.isNullOrWhiteSpace(reason!))) ? reason! : ((((route!.hops.length == 1) && (machine!.kind == 27)) && ((name = AnimationReader.event(route!.hops[0])) != null)) ? name! : "${route!.first.label} \u2192 ${route!.last.label}");
		}
		AnimationReaderTargetDraft target = step.actions[0].targets[0];
		ScopeElement element = target.elements[0];
		(String?, String?) t4185_t = target.ends;
		String? ends_1 = t4185_t.$1;
		String? ends_2 = t4185_t.$2;
		String? from = null;
		String? to = null;
		int t4186_p = 0;
		String label = ((((element.label.length == 0) || (((t4186_p = step.actions[0].kind) == 18) || (t4186_p == 19))) && ((from = ends_1) != null)) && ((to = ends_2) != null)) ? "${this.nodeLabel(from!)} \u2192 ${this.nodeLabel(to!)}" : (CharIsWhiteSpace.isNullOrWhiteSpace(element.label) ? (this._scope.captionOf(element) ?? "") : element.label);
		return CharIsWhiteSpace.isNullOrWhiteSpace(label) ? AnimationReader.stepLabel(number) : label;
	}

	String nodeLabel(String? id) {
		return (id == null) ? "" : this._scope.labelOf(id!);
	}

	List<AnimationReaderGeneratedTrack> kept(List<AnimationReaderGeneratedTrack> generated, List<AnimationReaderNode?> lists) {
		List<MermaidValue> tracks = <MermaidValue>[];
		bool authored = false;
		List<AnimationReaderNode?> t4189_l = lists;
		int t4190_n = t4189_l.length;
		for (int t4191_i = 0; t4191_i < t4190_n; t4191_i++) {
			AnimationReaderNode? list = t4189_l[t4191_i];
			{
				if (list != null) {
					authored = true;
					listAddRange(tracks, list!.value.items);
				}
			}
		}
		if ((generated.length == 0) || (!authored)) {
			return generated;
		}
		List<(int, Set<AnimationElement>)> own = <(int, Set<AnimationElement>)>[];
		List<MermaidValue> t4192_l = tracks;
		int t4193_n = t4192_l.length;
		for (int t4194_i = 0; t4194_i < t4193_n; t4194_i++) {
			MermaidValue track = t4192_l[t4194_i];
			{
				MermaidValue? target = null;
				String? text = null;
				if (((track.kind != 5) || ((target = track.getItem("target")) == null)) || (!(((text = AnimationReader.scalar(target!)) != null) && (text!.length > 0)))) {
					continue;
				}
				int property = -1;
				for (final String key in track.entries.keys) {
					{
						property = ArrayIndexOf.indexOfStringArrayString(AnimationReader.PropertyNames, key);
						if (property >= 0) {
							break;
						}
					}
				}
				List<ScopeElement> found = <ScopeElement>[];
				if ((property >= 0) && (this._scope.resolve(text!, found, List<String?>.filled(1, null), null) == null)) {
					own.add((property, <AnimationElement>{...AnimationReader.takingListAnimationProperty(found, property)}));
				}
			}
		}
		List<AnimationReaderGeneratedTrack> kept = <AnimationReaderGeneratedTrack>[];
		List<AnimationReaderGeneratedTrack> t4198_l = generated;
		int t4199_n = t4198_l.length;
		for (int t4200_i = 0; t4200_i < t4199_n; t4200_i++) {
			AnimationReaderGeneratedTrack g = t4198_l[t4200_i];
			{
				if (!own.any(((int, Set<AnimationElement>) o) => (o.$1 == g.property) && AnimationReader.holdsHashSetIReadOnlyList(o.$2, g.elements))) {
					kept.add(g);
				}
			}
		}
		return kept;
	}

	static bool holdsHashSetIReadOnlyList(Set<AnimationElement> all, List<AnimationElement> elements) {
		List<AnimationElement> t4201_l = elements;
		int t4202_n = t4201_l.length;
		for (int t4203_i = 0; t4203_i < t4202_n; t4203_i++) {
			AnimationElement element = t4201_l[t4203_i];
			{
				if (!all.contains(element)) {
					return false;
				}
			}
		}
		return true;
	}

	static List<MermaidValue> valuesList(List<AnimationReaderGeneratedTrack> tracks) {
		List<MermaidValue> values = <MermaidValue>[];
		List<AnimationReaderGeneratedTrack> t4204_l = tracks;
		int t4205_n = t4204_l.length;
		for (int t4206_i = 0; t4206_i < t4205_n; t4206_i++) {
			AnimationReaderGeneratedTrack track = t4204_l[t4206_i];
			{
				values.add(track.node.value);
			}
		}
		return values;
	}

	static List<MermaidValue> valuesListIntInt(List<AnimationReaderNode> marks, int start, int end) {
		List<MermaidValue> values = <MermaidValue>[];
		for (int i = math.max(0, start); i < math.min(end, marks.length); i++) {
			values.add(marks[i].value);
		}
		return values;
	}

	static MermaidValue dash(double offset) {
		Map<String, MermaidValue> t4207_new = <String, MermaidValue>{};
		t4207_new["pattern"] = MermaidValue.fromItems(<MermaidValue>[MermaidValue.fromNumber(9.0), MermaidValue.fromNumber(5.0)]);
		t4207_new["offset"] = MermaidValue.fromNumber(offset);
		return MermaidValue.fromEntries(t4207_new);
	}

	static MermaidValue time(TimeSpan time) {
		return MermaidValue.fromString(AnimationGrammar.exactSeconds(time));
	}

	static MermaidValue get none {
		return MermaidValue.fromString("none");
	}

	static MermaidValue badgeValue(String text, int? role) {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		entries["text"] = MermaidValue.fromString(text);
		if (role != null) {
			entries["as"] = MermaidValue.fromString(AnimationReader.RoleNames[role!]!);
		}
		return MermaidValue.fromEntries(entries);
	}

	static MermaidValue noteValue(String key, String? text, int? role) {
		String? plain = null;
		if (((role == null) && (((plain = text) != null) && (plain!.length > 0))) && (plain! != "none")) {
			return MermaidValue.fromString(plain!);
		}
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		if (text != null) {
			entries[key] = MermaidValue.fromString(text!);
		}
		if (role != null) {
			entries["as"] = MermaidValue.fromString(AnimationReader.RoleNames[role!]!);
		}
		return MermaidValue.fromEntries(entries);
	}

	static MermaidValue countValue(double value, String unit, int? role) {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		entries["value"] = MermaidValue.fromNumber(value);
		if (unit.length > 0) {
			entries["unit"] = MermaidValue.fromString(unit);
		}
		if (role != null) {
			entries["as"] = MermaidValue.fromString(AnimationReader.RoleNames[role!]!);
		}
		return MermaidValue.fromEntries(entries);
	}

	static MermaidValue meterValue(int filled, int slots) {
		return MermaidValue.fromString("${filled.toString()}/${slots.toString()}");
	}

	static TimeSpan half(TimeSpan duration) {
		return TimeSpan.fromTicks(duration.ticks ~/ 2);
	}

	static TimeSpan quarter(TimeSpan duration) {
		return TimeSpan.fromTicks(duration.ticks ~/ 4);
	}

	static TimeSpan add(TimeSpan a, TimeSpan b) {
		return (a.ticks > (TimeSpan.maxValue.ticks - b.ticks)) ? TimeSpan.maxValue : TimeSpan.addition(a, b);
	}

	static List<String?> buildHighlightKinds() {
		return <String?>["node", "path", "flow"];
	}

	AnimationReaderExpansion? highlight(AnimationReaderExpansion? expansion, AnimationReaderNode highlights, AnimationReaderBlockParts parts) {
		TimeSpan end = (expansion == null) ? TimeSpan.zero : expansion!.end;
		TimeSpan? t4209_p;
		if (((t4209_p = this._duration) != null) && TimeSpan.greaterThan(t4209_p!, end)) {
			end = t4209_p!;
		}
		if (TimeSpan.lessThanOrEqual(end, TimeSpan.zero)) {
			end = AnimationReader.HighlightLoop;
		}
		TimeSpan intro = this._intro ?? ((parts.marks == null) ? ((expansion == null) ? TimeSpan.zero : expansion!.intro) : TimeSpan.zero);
		if (TimeSpan.greaterThanOrEqual(intro, end)) {
			intro = TimeSpan.zero;
		}
		TimeSpan loop = TimeSpan.subtraction(end, intro);
		int cycles = math.max(1, MathRound.roundDouble(loop.totalSeconds / AnimationReader.HighlightCycle.totalSeconds).toInt());
		List<AnimationReaderGeneratedTrack> lit = <AnimationReaderGeneratedTrack>[];
		Set<(String, int)> taken = <(String, int)>{};
		String? caption = null;
		bool pointRoleShown = false;
		bool pointRoleUnshown = false;
		for (int i = 0; i < highlights.value.items.length; i++) {
			this._checkpoint.check(0, 0);
			int before = lit.length;
			bool fromPoint = i < parts.pointHighlights;
			List<bool?> roleShown = List<bool?>.filled(1, null);
			String? read = this.readHighlightAnimationReaderNodeTimeSpanTimeSpanIntListHashSetBoolOutNullableBool(this.item(highlights, i), intro, end, cycles, lit, taken, fromPoint, roleShown);
			if (((lit.length > before) && (caption == null)) && (!CharIsWhiteSpace.isNullOrWhiteSpace(read))) {
				caption = read!;
			}
			bool? t4210_p = null;
			if (fromPoint && ((t4210_p = roleShown[0]) != null)) {
				pointRoleShown |= t4210_p!;
				pointRoleUnshown |= !t4210_p!;
			}
		}
		AnimationReaderNode? t4211_p;
		if ((((t4211_p = parts.roleNode) != null) && pointRoleUnshown) && (!pointRoleShown)) {
			this.report(6, t4211_p!, "a pie's slice is pulled out rather than ringed, so 'as' shows nothing on it: remove as", null, true);
		}
		if (lit.length == 0) {
			return expansion;
		}
		if (expansion == null) {
			List<AnimationReaderNode> t4213_c;
			if (caption == null) {
				t4213_c = <AnimationReaderNode>[];
			} else {
				Map<String, MermaidValue> t4212_new = <String, MermaidValue>{};
				t4212_new["at"] = AnimationReader.time(end);
				t4212_new["label"] = MermaidValue.fromString(caption!);
				t4213_c = <AnimationReaderNode>[AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(MermaidValue.fromEntries(t4212_new), highlights.span, highlights.path, YamlSpan())];
			}
			List<AnimationReaderNode> marks = t4213_c;
			return AnimationReaderExpansion(lit, marks, TimeSpan.zero, 0, end);
		}
		List<AnimationReaderGeneratedTrack> kept = <AnimationReaderGeneratedTrack>[];
		List<AnimationReaderGeneratedTrack> t4214_l = expansion!.tracks;
		int t4215_n = t4214_l.length;
		for (int t4216_i = 0; t4216_i < t4215_n; t4216_i++) {
			AnimationReaderGeneratedTrack g = t4214_l[t4216_i];
			{
				if (!lit.any((AnimationReaderGeneratedTrack h) => ((h.property != 7) && (h.property == g.property)) && AnimationReader.holdsIReadOnlyListIReadOnlyList(h.elements, g.elements))) {
					kept.add(g);
				}
			}
		}
		listAddRange(kept, lit);
		AnimationReaderExpansion t4217_new = expansion!.copy();
		t4217_new.tracks = kept;
		return t4217_new;
	}

	String? readHighlightAnimationReaderNodeTimeSpanTimeSpanIntListHashSetBoolOutNullableBool(AnimationReaderNode item, TimeSpan intro, TimeSpan end, int cycles, List<AnimationReaderGeneratedTrack> lit, Set<(String, int)> taken, bool fromPoint, List<bool?> roleShown) {
		roleShown[0] = null;
		MermaidValue? picked = null;
		String t4220_p;
		if ((((picked = item.value) != null) && (picked!.kind == 3)) && (((t4220_p = picked!.string) == "biggest") || (t4220_p == "lowest"))) {
			AnimationReaderNode t4221_new = item.copy();
			Map<String, MermaidValue> t4222_new = <String, MermaidValue>{};
			t4222_new[picked!.string] = MermaidValue.fromString("true");
			t4221_new.value = MermaidValue.fromEntries(t4222_new);
			item = t4221_new;
		}
		if (item.value.kind != 5) {
			this.report(5, item, "${AnimationReader.describe(item.value)} is not a highlight: write node, path or flow and a target, such as flow: A -> B -> C", null, false);
			return null;
		}
		String? kind = null;
		AnimationReaderNode target = AnimationReaderNode();
		int? role = null;
		AnimationReaderNode roleNode = AnimationReaderNode();
		List<(String, AnimationReaderNode)> t4223_l = this.entries(item);
		int t4224_n = t4223_l.length;
		for (int t4225_i = 0; t4225_i < t4224_n; t4225_i++) {
			(String, AnimationReaderNode) t4226_e = t4223_l[t4225_i];
			String key = t4226_e.$1;
			AnimationReaderNode node = t4226_e.$2;
			{
				String t4227_s = key!;
				if ((((t4227_s == "node") || (t4227_s == "path")) || (t4227_s == "flow")) && (kind == null)) {
					String t4228_d = key!;
					AnimationReaderNode t4229_d = node;
					kind = t4228_d;
					target = t4229_d;
				} else if (((t4227_s == "node") || (t4227_s == "path")) || (t4227_s == "flow")) {
					this.report(5, node, "a highlight is one of node, path or flow, and this one is already ${kind!}: write ${key!} as a highlight of its own", null, true);
				} else if (t4227_s == "as") {
					role = this.readRole(node, "a highlight");
					roleNode = node;
				} else if (((t4227_s == "biggest") || (t4227_s == "lowest")) && ((kind == null) && (this.ranked(key!).length > 0))) {
					String t4230_d = key!;
					AnimationReaderNode t4231_d = node;
					kind = t4230_d;
					target = t4231_d;
				} else if ((t4227_s == "biggest") || (t4227_s == "lowest")) {
					this.report(4, node, "the ${this._scope.typeName} diagram has no data for ${key!} to pick: write node, path or flow", null, true);
					kind = kind ?? key!;
				} else {
					this.report(5, node, "'${key!}' is not a key of a highlight: write one of ${StringJoin.joinStringStringArray(", ", AnimationReader.StandingKeys)}", Suggestions.closest(key!, AnimationReader.StandingKeys.cast<String>()), true);
				}
			}
		}
		if (kind == null) {
			this.report(5, item, "a highlight names node, path or flow: write node: API, path: A -> B or flow: A -> B", null, false);
			return null;
		}
		String t4232_p;
		if ((((t4232_p = kind!) == "biggest") || (t4232_p == "lowest")) && (this.ranked(kind!).length == 0)) {
			return null;
		}
		TimeSpan loop = TimeSpan.subtraction(end, intro);
		void lightPath(List<AnimationReaderTargetDraft> hops) {
			List<AnimationReaderTargetDraft> t4233_l = hops;
			int t4234_n = t4233_l.length;
			for (int t4235_i = 0; t4235_i < t4234_n; t4235_i++) {
				AnimationReaderTargetDraft hop = t4233_l[t4235_i];
				{
					AnimationReader.lit(hop, 8, target, taken, lit, (AnimationReaderTrackBuilder b) => b.key(TimeSpan.zero, AnimationReader.roleValue(role ?? 3), null));
				}
			}
			List<AnimationReaderTargetDraft> sheen = <AnimationReaderTargetDraft>[];
			List<AnimationReaderTargetDraft> t4236_l = hops;
			int t4237_n = t4236_l.length;
			for (int t4238_i = 0; t4238_i < t4237_n; t4238_i++) {
				AnimationReaderTargetDraft hop = t4236_l[t4238_i];
				{
					if (taken.add((hop.target, 7))) {
						sheen.add(hop);
					}
				}
			}
			for (int k = 0; (k < cycles) && (sheen.length > 0); k++) {
				(TimeSpan, TimeSpan) t4239_t = AnimationReader.part(intro, loop, k, cycles);
				TimeSpan start = t4239_t.$1;
				TimeSpan length = t4239_t.$2;
				for (int h = 0; h < sheen.length; h++) {
					(TimeSpan, TimeSpan) t4240_t = AnimationReader.part(start, length, h, sheen.length);
					TimeSpan begin = t4240_t.$1;
					TimeSpan span = t4240_t.$2;
					AnimationReaderGeneratedTrack? track = null;
					if ((track = AnimationReader.travelBuilder(sheen[h], target, begin, span, false, AnimationReader.add(start, length), true, null, null, 0, null, null).toTrack()) != null) {
						lit.add(track!);
					}
				}
			}
		}
		List<ScopeElement> ringed = <ScopeElement>[];
		bool pullsOnly = false;
		bool lights = false;
		String? way = null;
		String t4242_s = kind!;
		if (((t4242_s == "node") || (t4242_s == "biggest")) || (t4242_s == "lowest")) {
			List<AnimationReaderTargetDraft> drafts = (kind! == "node") ? this.readTargets(target, "node", null) : this.rankedTargets(kind!, false);
			if (kind! != "node") {
				listAddRange(ringed, this.ranked(kind!));
				List<AnimationReaderTargetDraft> links = this.rankedTargets(kind!, true);
				lights |= links.length > 0;
				lightPath(links);
			}
			List<AnimationReaderTargetDraft> t4243_l = drafts;
			int t4244_n = t4243_l.length;
			for (int t4245_i = 0; t4245_i < t4244_n; t4245_i++) {
				AnimationReaderTargetDraft draft = t4243_l[t4245_i];
				{
					List<ScopeElement> ringable = <ScopeElement>[];
					List<ScopeElement> t4246_l = draft.elements;
					int t4247_n = t4246_l.length;
					for (int t4248_i = 0; t4248_i < t4247_n; t4248_i++) {
						ScopeElement e = t4246_l[t4248_i];
						{
							int t4249_p;
							if ((((t4249_p = e.element.kind) == 0) || (t4249_p == 1)) || (t4249_p == 3)) {
								ringable.add(e);
							}
						}
					}
					AnimationReaderTargetDraft nodes = AnimationReaderTargetDraft(draft.target, ringable, null, 0, false);
					if (nodes.elements.length == 0) {
						this.report(4, target, "'${draft.target}' names no node, subgraph or participant: a node highlight rings one, so write path or flow for a link", null, false);
						continue;
					}
					if (kind! == "node") {
						listAddRange(ringed, nodes.elements);
					}
					List<ScopeElement> lightable = <ScopeElement>[];
					List<ScopeElement> t4250_l = nodes.elements;
					int t4251_n = t4250_l.length;
					for (int t4252_i = 0; t4252_i < t4251_n; t4252_i++) {
						ScopeElement e = t4250_l[t4252_i];
						{
							if (e.pullOnly) {
								pullsOnly = true;
							} else {
								lightable.add(e);
							}
						}
					}
					if (lightable.any((ScopeElement e) => AnimationReader.takes(e.element.kind, 8))) {
						lights = true;
						AnimationReaderTargetDraft t4253_new = nodes.copy();
						t4253_new.elements = lightable;
						AnimationReader.lit(t4253_new, 8, target, taken, lit, (AnimationReaderTrackBuilder b) => b.key(TimeSpan.zero, AnimationReader.roleValue(role ?? 3), null));
					}
					List<ScopeElement> still = <ScopeElement>[];
					List<ScopeElement> t4254_l = nodes.elements;
					int t4255_n = t4254_l.length;
					for (int t4256_i = 0; t4256_i < t4255_n; t4256_i++) {
						ScopeElement e = t4254_l[t4256_i];
						{
							if ((e.element.kind != 3) && (e.pull == null)) {
								still.add(e);
							}
						}
					}
					AnimationReaderTargetDraft breathing = nodes.copy();
					breathing.elements = still;
					AnimationReader.lit(breathing, 2, target, taken, lit, (AnimationReaderTrackBuilder b) {
						b.key(intro, MermaidValue.fromNumber(1.0), null);
						for (int k = 0; k < cycles; k++) {
							(TimeSpan, TimeSpan) t4257_t = AnimationReader.part(intro, loop, k, cycles);
							TimeSpan start = t4257_t.$1;
							TimeSpan length = t4257_t.$2;
							b.key(AnimationReader.add(start, AnimationReader.half(length)), MermaidValue.fromNumber(1.05), "ease-in-out");
							b.key(AnimationReader.add(start, length), MermaidValue.fromNumber(1.0), "ease-in-out");
						}
					});
					List<ScopeElement> t4258_l = nodes.elements;
					int t4259_n = t4258_l.length;
					for (int t4260_i = 0; t4260_i < t4259_n; t4260_i++) {
						ScopeElement pulled = t4258_l[t4260_i];
						{
							(double, double)? t4261_p;
							if ((t4261_p = pulled.pull) == null) {
								continue;
							}
							(double, double) t4262_t = t4261_p!;
							double x = t4262_t.$1;
							double y = t4262_t.$2;
							AnimationReader.lit(AnimationReaderTargetDraft(AnimationReader.targetOf(pulled), <ScopeElement>[pulled], null, 0, false), 1, target, taken, lit, (AnimationReaderTrackBuilder b) {
								b.key(intro, AnimationReader.point(0.0, 0.0), null);
								for (int k = 0; k < cycles; k++) {
									(TimeSpan, TimeSpan) t4263_t = AnimationReader.part(intro, loop, k, cycles);
									TimeSpan start = t4263_t.$1;
									TimeSpan length = t4263_t.$2;
									b.key(AnimationReader.add(start, AnimationReader.half(length)), AnimationReader.point(MathRound.roundDoubleInt(x * 10.0, 3), MathRound.roundDoubleInt(y * 10.0, 3)), "ease-in-out");
									b.key(AnimationReader.add(start, length), AnimationReader.point(0.0, 0.0), "ease-in-out");
								}
							});
						}
					}
				}
			}
		} else if (t4242_s == "path") {
			List<AnimationReaderTargetDraft> path = this.readTargets(target, "path", 3);
			way = this.way(path);
			lightPath(path);
		} else {
			List<AnimationReaderTargetDraft> flow = this.readTargets(target, "flow", 4);
			way = this.way(flow);
			List<AnimationReaderTargetDraft> t4264_l = flow;
			int t4265_n = t4264_l.length;
			for (int t4266_i = 0; t4266_i < t4265_n; t4266_i++) {
				AnimationReaderTargetDraft hop = t4264_l[t4266_i];
				{
					int? t4267_p;
					if ((t4267_p = role) != null) {
						AnimationReader.lit(hop, 8, target, taken, lit, (AnimationReaderTrackBuilder b) => b.key(TimeSpan.zero, AnimationReader.roleValue(t4267_p!), null));
					}
					double patterns = math.max(1.0, MathRound.roundDouble((45.0 * loop.totalSeconds) / 14.0));
					AnimationReader.lit(hop, 6, target, taken, lit, (AnimationReaderTrackBuilder b) {
						b.key(intro, AnimationReader.dash(0.0), null);
						b.key(end, AnimationReader.dash((((hop.reply ? 1 : (-1)).toDouble()) * patterns) * 14.0), "linear");
					});
				}
			}
		}
		if (way != null) {
			return way!;
		}
		if ((role != null) && (lights || pullsOnly)) {
			roleShown[0] = lights;
			if ((!lights) && (!fromPoint)) {
				this.report(4, roleNode, "a pie's slice is pulled out rather than ringed, so 'as' shows nothing on it: remove as", null, true);
			}
		}
		List<String> labels = <String>[];
		Set<String> seen = <String>{};
		List<ScopeElement> t4268_l = ringed;
		int t4269_n = t4268_l.length;
		for (int t4270_i = 0; t4270_i < t4269_n; t4270_i++) {
			ScopeElement element = t4268_l[t4270_i];
			{
				String label = this.pickedLabel(element);
				if ((label.length > 0) && seen.add(label)) {
					labels.add(label);
				}
			}
		}
		return StringJoin.joinStringIEnumerable(", ", labels);
	}

	String? way(List<AnimationReaderTargetDraft> hops) {
		if (hops.length == 0) {
			return null;
		}
		String from = (hops[0].route == null) ? this.nodeLabel(hops[0].ends.$1) : hops[0].route!.first.label;
		String to = (hops[hops.length - 1].route == null) ? this.nodeLabel(hops[hops.length - 1].ends.$2) : hops[hops.length - 1].route!.last.label;
		return ((from.length == 0) || (to.length == 0)) ? null : "${from} \u2192 ${to}";
	}

	String pickedLabel(ScopeElement element) {
		return ((((StringTrim.trimString(element.label).length > 0) || (!AnimationReader.isLink(element))) || (element.from == null)) || (element.to == null)) ? StringTrim.trimString(element.label) : "${this.nodeLabel(element.from!)} \u2192 ${this.nodeLabel(element.to!)}";
	}

	static MermaidValue point(double x, double y) {
		return MermaidValue.fromItems(<MermaidValue>[MermaidValue.fromNumber(x), MermaidValue.fromNumber(y)]);
	}

	static bool isLink(ScopeElement element) {
		int t4271_p;
		return ((t4271_p = element.element.kind) == 2) || (t4271_p == 4);
	}

	List<ScopeElement> ranked(String kind) {
		return (kind == "lowest") ? this._scope.lowest : this._scope.biggest;
	}

	List<AnimationReaderTargetDraft> rankedTargets(String kind, bool links) {
		List<AnimationReaderTargetDraft> targets = <AnimationReaderTargetDraft>[];
		List<ScopeElement> t4272_l = this.ranked(kind);
		int t4273_n = t4272_l.length;
		for (int t4274_i = 0; t4274_i < t4273_n; t4274_i++) {
			ScopeElement e = t4272_l[t4274_i];
			{
				if (AnimationReader.isLink(e) == links) {
					targets.add(AnimationReaderTargetDraft(AnimationReader.targetOf(e), <ScopeElement>[e], null, 0, false));
				}
			}
		}
		return targets;
	}

	static bool holdsIReadOnlyListIReadOnlyList(List<AnimationElement> all, List<AnimationElement> elements) {
		List<AnimationElement> t4275_l = elements;
		int t4276_n = t4275_l.length;
		for (int t4277_i = 0; t4277_i < t4276_n; t4277_i++) {
			AnimationElement element = t4275_l[t4277_i];
			{
				bool held = false;
				List<AnimationElement> t4278_l = all;
				int t4279_n = t4278_l.length;
				for (int t4280_i = 0; t4280_i < t4279_n; t4280_i++) {
					AnimationElement other = t4278_l[t4280_i];
					{
						if (other == element) {
							held = true;
							break;
						}
					}
				}
				if (!held) {
					return false;
				}
			}
		}
		return true;
	}

	static void lit(AnimationReaderTargetDraft target, int property, AnimationReaderNode origin, Set<(String, int)> taken, List<AnimationReaderGeneratedTrack> lit, void Function(AnimationReaderTrackBuilder) keys) {
		List<AnimationElement> elements = AnimationReader.takingAnimationReaderTargetDraftAnimationProperty(target, property);
		if ((elements.length == 0) || (!taken.add((target.target, property)))) {
			return;
		}
		AnimationReaderTrackBuilder builder = AnimationReaderTrackBuilder(target.target, property, origin, elements);
		keys(builder);
		AnimationReaderGeneratedTrack? track = null;
		if ((track = builder.toTrack()) != null) {
			lit.add(track!);
		}
	}

	static List<String?> buildTypeKeys() {
		return <String?>["at", "text"];
	}

	static bool isWalkOption(String key) {
		return ((key == "then") || (key == "pointer")) || (key == "pace");
	}

	bool walksScreen(AnimationReaderNode root) {
		MermaidValue? preset = null;
		bool t4285_b = this._scope.screen;
		if (t4285_b) {
			AnimationReaderNode? t4282_b = this.entry(root, "preset");
			t4285_b = ((preset = (t4282_b == null) ? null : t4282_b!.value) != null) && (preset!.kind == 3);
		}
		return t4285_b && ((preset!.string == "walk") || ((preset!.string == "auto") && (((this._order == null) ? null : this._order!.auto()) == "walk")));
	}

	List<AnimationReaderStepDraft> walkSteps(AnimationReaderNode node, Map<String, AnimationReaderNode> options) {
		this._pace = 1.0;
		this._pointer = true;
		List<AnimationReaderStepDraft> steps = <AnimationReaderStepDraft>[];
		List<AnimationReaderNode?> reveal = List<AnimationReaderNode?>.filled(1, null);
		if (dictionaryTryGetValue<String, AnimationReaderNode>(options, "reveal", reveal, AnimationReaderNode())) {
			this.report(6, reveal[0]!, "reveal shows a diagram as a request reaches it, and a walk on a ${this._scope.typeName} fills its form in: remove reveal", null, true);
		}
		List<AnimationReaderNode?> paceNode = List<AnimationReaderNode?>.filled(1, null);
		if (dictionaryTryGetValue<String, AnimationReaderNode>(options, "pace", paceNode, AnimationReaderNode())) {
			this._pace = this.readPace(paceNode[0]!) ?? 1.0;
		}
		List<AnimationReaderNode?> pointerNode = List<AnimationReaderNode?>.filled(1, null);
		if (dictionaryTryGetValue<String, AnimationReaderNode>(options, "pointer", pointerNode, AnimationReaderNode())) {
			if (pointerNode[0]!.value.kind == 1) {
				this._pointer = pointerNode[0]!.value.boolean_;
			} else {
				this.report(5, pointerNode[0]!, "write pointer: true, or pointer: false to move the focus with the Tab key", null, false);
			}
		}
		List<AnimationReaderNode?> thenNode = List<AnimationReaderNode?>.filled(1, null);
		int? then = (dictionaryTryGetValue<String, AnimationReaderNode>(options, "then", thenNode, AnimationReaderNode())) ? this.readScreenState(thenNode[0]!) : null;
		ScreenWalk? walk = null;
		if ((walk = this._order!.walk()) == null) {
			return steps;
		}
		List<ScreenControl> tabs = <ScreenControl>[];
		List<ScreenControl> t4287_l = walk!.controls;
		int t4288_n = t4287_l.length;
		for (int t4289_i = 0; t4289_i < t4288_n; t4289_i++) {
			ScreenControl control = t4287_l[t4289_i];
			{
				if ((control.state == 0) && (!control.disabled)) {
					tabs.add(control);
				}
			}
		}
		List<ScreenControl> visited = tabs;
		bool ordered = false;
		List<AnimationReaderNode?> pathNode = List<AnimationReaderNode?>.filled(1, null);
		if (dictionaryTryGetValue<String, AnimationReaderNode>(options, "path", pathNode, AnimationReaderNode())) {
			visited = this.walkControls(pathNode[0]!, "path", walk!);
			ordered = true;
		}
		List<AnimationReaderNode?> onlyNode = List<AnimationReaderNode?>.filled(1, null);
		if (dictionaryTryGetValue<String, AnimationReaderNode>(options, "only", onlyNode, AnimationReaderNode())) {
			List<ScreenControl> kept = this.walkControls(onlyNode[0]!, "only", walk!);
			visited = visited.where((ScreenControl x) => ListMembers.findIndex<ScreenControl>(kept, (ScreenControl t4290_e) => t4290_e == x) >= 0).toList();
		}
		List<AnimationReaderNode?> fromNode = List<AnimationReaderNode?>.filled(1, null);
		ScreenControl t4292_p;
		List<ScreenControl> t4291_p;
		if ((dictionaryTryGetValue<String, AnimationReaderNode>(options, "from", fromNode, AnimationReaderNode())) && (((t4291_p = this.walkControls(fromNode[0]!, "from", walk!)) != null) && ((t4291_p.length >= 1) && ((identical(t4292_p = t4291_p[0], t4292_p)) || true)))) {
			int at = ListMembers.findIndex<ScreenControl>(visited, (ScreenControl t4293_e) => t4293_e == t4292_p);
			visited = (at >= 0) ? ListMembers.getRange<ScreenControl>(visited, at, visited.length - at) : (<ScreenControl>[]);
		}
		ScreenControl? pressed = null;
		if (!ordered) {
			pressed = ListMembers.find<ScreenControl>(visited, (ScreenControl c) {
				int t4294_p;
				return (((t4294_p = c.kind) == 4) || (t4294_p == 5)) && c.primary;
			}) ?? ListMembers.findLast<ScreenControl>(visited, (ScreenControl c) => c.kind == 4);
		}
		List<ScreenControl> t4295_l = visited;
		int t4296_n = t4295_l.length;
		for (int t4297_i = 0; t4297_i < t4296_n; t4297_i++) {
			ScreenControl control = t4295_l[t4297_i];
			{
				int t4298_s;
				bool acts = (((t4298_s = control.kind) == 0) || (t4298_s == 1)) ? (control.value != null) : (((t4298_s == 2) || (t4298_s == 3)) ? (control.value != null) : ordered);
				if (!acts) {
					continue;
				}
				int t4299_p;
				bool type = ((t4299_p = control.kind) == 0) || (t4299_p == 1);
				AnimationReaderStateDraft controlState = AnimationReaderStateDraft();
				controlState.text = control.value;
				AnimationReaderActionDraft action = AnimationReaderActionDraft(type ? 36 : 37, node, this.targets(<ScopeElement>[control.element]), controlState, null);
				steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[action], null));
			}
		}
		if (pressed != null) {
			steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[AnimationReaderActionDraft(37, node, this.targets(<ScopeElement>[pressed!.element]), AnimationReaderStateDraft(), null)], null));
		}
		if ((then != null) && (steps.length > 0)) {
			AnimationReaderStepDraft shown = AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[], then!);
			AnimationReaderStepDraft t4300_new = shown.copy();
			t4300_new.duration = this.paced(this.reading(shown).totalSeconds);
			steps.add(t4300_new);
		}
		return steps;
	}

	List<ScreenControl> walkControls(AnimationReaderNode node, String name, ScreenWalk walk) {
		List<ScreenControl> controls = <ScreenControl>[];
		List<AnimationReaderTargetDraft> t4301_l = this.readTargets(node, name, null);
		int t4302_n = t4301_l.length;
		for (int t4303_i = 0; t4303_i < t4302_n; t4303_i++) {
			AnimationReaderTargetDraft target = t4301_l[t4303_i];
			{
				List<ScopeElement> t4304_l = target.elements;
				int t4305_n = t4304_l.length;
				for (int t4306_i = 0; t4306_i < t4305_n; t4306_i++) {
					ScopeElement element = t4304_l[t4306_i];
					{
						ScreenControl? control = null;
						if (((control = walk.of(element.element)) != null) && (control!.state == 0)) {
							if (!(ListMembers.findIndex<ScreenControl>(controls, (ScreenControl t4309_e) => t4309_e == control!) >= 0)) {
								controls.add(control!);
							}
						} else {
							this.report(5, node, "${this._scope.describe(element)} is not a control of the default state: ${name} names inputs, selects, textareas, buttons and links", null, false);
						}
					}
				}
			}
		}
		return controls;
	}

	double? readPace(AnimationReaderNode node) {
		double? t4310_p;
		if ((((t4310_p = AnimationReader.number(node.value)) != null) && (t4310_p! > 0.0)) && (t4310_p! <= 100.0)) {
			return t4310_p!;
		}
		this.report(5, node, "${AnimationReader.describe(node.value)} is not a pace: write a factor on every time above 0 and up to 100, such as 2 for twice as long", null, false);
		return null;
	}

	void readType(AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		List<AnimationReaderNode> items = <AnimationReaderNode>[];
		if ((node.value.kind == 4) && (node.value.items.length > 0)) {
			for (int i = 0; i < node.value.items.length; i++) {
				items.add(this.item(node, i));
			}
		} else {
			items.add(node);
		}
		List<AnimationReaderNode> t4311_l = items;
		int t4312_n = t4311_l.length;
		for (int t4313_i = 0; t4313_i < t4312_n; t4313_i++) {
			AnimationReaderNode item = t4311_l[t4313_i];
			{
				AnimationReaderNode? at = null;
				String? text = null;
				if (item.value.kind == 5) {
					List<(String, AnimationReaderNode)> t4314_l = this.entries(item);
					int t4315_n = t4314_l.length;
					for (int t4316_i = 0; t4316_i < t4315_n; t4316_i++) {
						(String, AnimationReaderNode) t4317_e = t4314_l[t4316_i];
						String key = t4317_e.$1;
						AnimationReaderNode value = t4317_e.$2;
						{
							String? written = null;
							String t4318_s = key!;
							if (t4318_s == "at") {
								at = value;
							} else if ((t4318_s == "text") && ((written = AnimationReader.scalar(value.value)) != null)) {
								text = written!;
							} else if (t4318_s == "text") {
								this.report(5, value, "${AnimationReader.describe(value.value)} is not a text: write what the control types, such as Alex Morgan", null, false);
							} else {
								this.report(5, value, "'${key!}' is not a key of type: write at and text", Suggestions.closest(key!, AnimationReader.TypeKeys.cast<String>()), true);
							}
						}
					}
				} else if (AnimationReader.scalar(item.value) != null) {
					at = item;
				}
				AnimationReaderNode? t4320_p;
				if ((t4320_p = at) == null) {
					this.report(5, item, "write type: and a field, or { at, text }, such as { at: Display name, text: Alex Morgan }", null, false);
					continue;
				}
				if (text == "auto") {
					this.report(5, item, "text: auto makes a value up, which is not built yet: write the text the control types", null, false);
					continue;
				}
				List<AnimationReaderTargetDraft> t4321_l = this.readTargets(t4320_p!, "type", null);
				int t4322_n = t4321_l.length;
				for (int t4323_i = 0; t4323_i < t4322_n; t4323_i++) {
					AnimationReaderTargetDraft target = t4321_l[t4323_i];
					{
						ScopeElement element = target.elements[0];
						ScreenControl? found = this.controlOf(element.element);
						int t4324_p;
						if (!((found != null) && (((t4324_p = found!.kind) == 0) || (t4324_p == 1)))) {
							this.report(4, t4320_p!, "type writes in an input or a textarea, and ${this._scope.describe(element)} is not one: ${(found == null) ? "name a field" : "write press"}", null, false);
							continue;
						}
						String? typed = null;
						if ((typed = text ?? found!.value) == null) {
							this.report(5, item, "${this._scope.describe(element)} has no value to type: write text, as type: { at: ${target.target}, text: Alex Morgan }", null, false);
							continue;
						}
						AnimationReaderStateDraft t4326_new = AnimationReaderStateDraft();
						t4326_new.text = typed!;
						actions.add(AnimationReaderActionDraft(36, item, <AnimationReaderTargetDraft>[target], t4326_new, null));
					}
				}
			}
		}
	}

	void readPress(AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		List<AnimationReaderTargetDraft> t4327_l = this.readTargets(node, "press", null);
		int t4328_n = t4327_l.length;
		for (int t4329_i = 0; t4329_i < t4328_n; t4329_i++) {
			AnimationReaderTargetDraft target = t4327_l[t4329_i];
			{
				ScopeElement element = target.elements[0];
				ScreenControl? found = this.controlOf(element.element);
				int t4330_p = 0;
				if ((found == null) || (((t4330_p = found!.kind) == 0) || (t4330_p == 1))) {
					this.report(4, node, "press clicks a button, a link, a checkbox, a radio or a select, and ${this._scope.describe(element)} is not one: ${(found == null) ? "name a control" : "write type"}", null, false);
					continue;
				}
				int t4331_s;
				String? shows = ((t4331_s = found!.kind) == 2) ? "on" : ((t4331_s == 3) ? found!.value : null);
				AnimationReaderStateDraft t4332_new = AnimationReaderStateDraft();
				t4332_new.text = shows;
				actions.add(AnimationReaderActionDraft(37, node, <AnimationReaderTargetDraft>[target], t4332_new, null));
			}
		}
	}

	ScreenControl? controlOf(AnimationElement element) {
		ScreenWalk? walk = (this._order == null) ? null : this._order!.walk();
		return (walk == null) ? null : walk!.of(element);
	}

	static bool walks(AnimationReaderStepDraft step) {
		return step.actions.any((AnimationReaderActionDraft a) {
			int t4333_p;
			return ((t4333_p = a.kind) == 36) || (t4333_p == 37);
		});
	}

	String? walkLabel(AnimationReaderStepDraft step) {
		AnimationReaderActionDraft? action = null;
		int t4335_p = 0;
		if (((step.actions.length == 0) || (!(((action = step.actions[0]) != null) && (((t4335_p = action!.kind) == 36) || (t4335_p == 37))))) || (action!.targets.length == 0)) {
			return null;
		}
		ScopeElement element = action!.targets[0].elements[0];
		String name = (element.label.length > 0) ? element.label : (this._scope.captionOf(element) ?? action!.targets[0].target);
		if (action!.kind == 37) {
			return "Press ${name}";
		}
		String text = ((action!.state == null) ? null : action!.state!.text) ?? "";
		ScreenControl? t4336_p;
		if (((t4336_p = this.controlOf(element.element)) != null) && (t4336_p!.password == true)) {
			text = StringRepeat.repeat(8226, text.length);
		}
		return "Type ${text} in ${name}";
	}

	TimeSpan paced(double seconds) {
		return TimeSpan.fromMillisecondsDouble(MathRound.roundDouble((seconds * this._pace) * 1000.0));
	}

	AnimationReaderWalkPlan planWalk(List<AnimationReaderStepDraft> steps) {
		ScreenWalk? walk = (this._order == null) ? null : this._order!.walk();
		AnimationReaderWalkPlan plan = AnimationReaderWalkPlan(steps.length);
		if (walk == null) {
			return plan;
		}
		double x = walk!.cornerX;
		double y = walk!.cornerY;
		ScreenControl? focused = null;
		AnimationReaderWalkRandom random = AnimationReaderWalkRandom.ofUInt(1);
		for (int i = 0; i < steps.length; i++) {
			if (!AnimationReader.walks(steps[i])) {
				continue;
			}
			List<AnimationReaderWalkAct> acts = <AnimationReaderWalkAct>[];
			TimeSpan t = TimeSpan.zero;
			List<AnimationReaderActionDraft> t4338_l = steps[i].actions;
			int t4339_n = t4338_l.length;
			for (int t4340_i = 0; t4340_i < t4339_n; t4340_i++) {
				AnimationReaderActionDraft action = t4338_l[t4340_i];
				{
					int t4341_p;
					if (!(((t4341_p = action.kind) == 36) || (t4341_p == 37))) {
						continue;
					}
					List<AnimationReaderTargetDraft> t4342_l = action.targets;
					int t4343_n = t4342_l.length;
					for (int t4344_i = 0; t4344_i < t4343_n; t4344_i++) {
						AnimationReaderTargetDraft target = t4342_l[t4344_i];
						{
							ScreenControl? control = null;
							if ((control = walk!.of(target.elements[0].element)) == null) {
								continue;
							}
							AnimationReaderWalkAct act = AnimationReaderWalkAct(control!, action.kind == 36, (action.state == null) ? null : action.state!.text);
							if (plan.acts == 0) {
								t = TimeSpan.addition(t, this.paced(MathClamp.clampDoubleDoubleDouble(0.25 * (control!.words.toDouble()), 0.8, 4.0)));
							}
							act.start = t;
							if (this._pointer) {
								double distance = math.sqrt(((control!.x - x) * (control!.x - x)) + ((control!.y - y) * (control!.y - y)));
								double move = 0.25 + (0.15 * JsMath.log2(1.0 + (distance / math.max(1.0, control!.width))));
								t = TimeSpan.addition(t, this.paced(MathClamp.clampDoubleDoubleDouble(MathRound.roundDoubleInt(move, 3), 0.3, 1.2)));
								act.arrive = t;
								t = TimeSpan.addition(t, this.paced(0.15));
							} else {
								int from = (focused == null) ? (-1) : walk!.indexOf(focused!);
								int to = walk!.indexOf(control!);
								List<ScreenControl> t4346_l = AnimationReader.passed(walk!, from, to);
								int t4347_n = t4346_l.length;
								for (int t4348_i = 0; t4348_i < t4347_n; t4348_i++) {
									ScreenControl passed = t4346_l[t4348_i];
									{
										t = TimeSpan.addition(t, this.paced(0.35));
										act.tabs.add((t, passed));
									}
								}
								act.arrive = t;
							}
							act.click = t;
							t = TimeSpan.addition(t, this.paced(0.12));
							if (act.types) {
								t = TimeSpan.addition(t, this.paced(0.3));
								String text = act.text ?? "";
								for (int k = 0; k < text.length; k++) {
									act.characters.add(t);
									if ((k + 1) < text.length) {
										t = TimeSpan.addition(t, this.paced(random.gap(k, text.length - 1) + (((CharIsWhiteSpace.isWhiteSpace(text.codeUnitAt(k)) || CharCategory.isPunctuation(text.codeUnitAt(k))) || CharCategory.isSymbol(text.codeUnitAt(k))) ? 0.12 : 0.0)));
									}
								}
								act.typed = t;
								act.after = t;
								t = TimeSpan.addition(t, this.paced(0.3));
							} else {
								if (control!.kind == 3) {
									t = TimeSpan.addition(act.click, this.paced(0.4));
								}
								act.shows = (control!.kind == 2) ? act.click : t;
								act.after = t;
								t = TimeSpan.addition(t, this.paced(0.3));
							}
							act.end = t;
							double t4349_d = control!.x;
							double t4350_d = control!.y;
							x = t4349_d;
							y = t4350_d;
							focused = control!;
							acts.add(act);
							plan.acts++;
						}
					}
				}
			}
			plan.steps[i] = acts;
			plan.natural[i] = t;
		}
		return plan;
	}

	static List<ScreenControl> passed(ScreenWalk walk, int from, int to) {
		List<ScreenControl> passed = <ScreenControl>[];
		if (from == to) {
			return passed;
		}
		ScreenControl target = walk.controls[to];
		int step = (to >= from) ? 1 : (-1);
		for (int i = from + step; (i >= 0) && (i < walk.controls.length); i += step) {
			ScreenControl control = walk.controls[i];
			if ((control.state == target.state) && (!control.disabled)) {
				passed.add(control);
			}
			if (i == to) {
				break;
			}
		}
		return passed;
	}

	void walkTracks(List<AnimationReaderStepDraft> steps, List<TimeSpan?> begins, List<TimeSpan?> durations, AnimationReaderWalkPlan plan, List<AnimationReaderTrackBuilder> builders) {
		AnimationReaderTrackBuilder of(Map<String, AnimationReaderTrackBuilder> made, AnimationReaderWalkAct act, int property, MermaidValue initial) {
			ScopeElement element = act.control.element;
			String target = AnimationReader.targetOf(element);
			List<AnimationReaderTrackBuilder?> builder = List<AnimationReaderTrackBuilder?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, AnimationReaderTrackBuilder>(made, target, builder, null))) {
				made[target] = builder[0] = AnimationReaderTrackBuilder(target, property, act.node, <AnimationElement>[element.element]);
				builders.add(builder[0]!);
				builder[0]!.key(TimeSpan.zero, initial, null);
			}
			return builder[0]!;
		}
		MermaidValue point(double x, double y) => MermaidValue.fromItems(<MermaidValue>[MermaidValue.fromNumber(MathRound.roundDoubleInt(x, 2)), MermaidValue.fromNumber(MathRound.roundDoubleInt(y, 2))]);
		List<AnimationReaderWalkAct> all = <AnimationReaderWalkAct>[];
		TimeSpan? walkBegin = null;
		for (int i = 0; i < steps.length; i++) {
			List<AnimationReaderWalkAct>? acts = null;
			if ((acts = plan.steps[i]) == null) {
				continue;
			}
			walkBegin = walkBegin ?? begins[i]!;
			double factor = (plan.natural[i]!.ticks > 0) ? ((durations[i]!.ticks.toDouble()) / (plan.natural[i]!.ticks.toDouble())) : 1.0;
			List<AnimationReaderWalkAct> t4352_l = acts!;
			int t4353_n = t4352_l.length;
			for (int t4354_i = 0; t4354_i < t4353_n; t4354_i++) {
				AnimationReaderWalkAct act = t4352_l[t4354_i];
				{
					act.place(begins[i]!, factor);
					act.node = steps[i].node;
					all.add(act);
				}
			}
		}
		ScreenWalk? walk = null;
		if ((all.length == 0) || ((walk = (this._order == null) ? null : this._order!.walk()) == null)) {
			return;
		}
		AnimationReaderWalkAct first = all[0];
		AnimationReaderWalkAct last = all[all.length - 1];
		AnimationReaderNode origin = first.node;
		TimeSpan fade = this.paced(0.12);
		ScopeElement? pointer = null;
		if (this._pointer && ((pointer = this._scope.layer("pointer")) != null)) {
			AnimationReaderTrackBuilder opacity = AnimationReaderTrackBuilder("pointer", 0, origin, <AnimationElement>[pointer!.element]);
			TimeSpan fadeStart = walkBegin!;
			opacity.key(fadeStart, MermaidValue.fromNumber(0.0), null);
			opacity.key(AnimationReader.min(first.start, TimeSpan.addition(fadeStart, this.paced(0.3))), MermaidValue.fromNumber(1.0), "linear");
			opacity.key(last.after, MermaidValue.fromNumber(1.0), null);
			opacity.key(last.end, MermaidValue.fromNumber(0.0), "linear");
			builders.add(opacity);
			AnimationReaderTrackBuilder moves = AnimationReaderTrackBuilder("pointer", 1, origin, <AnimationElement>[pointer!.element]);
			double x = walk!.cornerX;
			double y = walk!.cornerY;
			moves.key(fadeStart, point(x, y), null);
			List<AnimationReaderWalkAct> t4357_l = all;
			int t4358_n = t4357_l.length;
			for (int t4359_i = 0; t4359_i < t4358_n; t4359_i++) {
				AnimationReaderWalkAct act = t4357_l[t4359_i];
				{
					moves.key(act.start, point(x, y), null);
					double t4360_d = act.control.x;
					double t4361_d = act.control.y;
					x = t4360_d;
					y = t4361_d;
					moves.key(act.arrive, point(x, y), "ease-in-out");
				}
			}
			builders.add(moves);
		}
		List<(TimeSpan, ScreenControl?)> focus = <(TimeSpan, ScreenControl?)>[];
		void focusFn(TimeSpan at, ScreenControl? control) {
			if ((focus.length == 0) || (!((focus[focus.length - 1].$2 == null) ? (control == null) : ((control != null) && (focus[focus.length - 1].$2! == control!))))) {
				focus.add((at, control));
			}
		}
		List<AnimationReaderWalkAct> t4362_l = all;
		int t4363_n = t4362_l.length;
		for (int t4364_i = 0; t4364_i < t4363_n; t4364_i++) {
			AnimationReaderWalkAct act = t4362_l[t4364_i];
			{
				List<(TimeSpan, ScreenControl)> t4365_l = act.tabs;
				int t4366_n = t4365_l.length;
				for (int t4367_i = 0; t4367_i < t4366_n; t4367_i++) {
					(TimeSpan, ScreenControl) t4368_e = t4365_l[t4367_i];
					TimeSpan at = t4368_e.$1;
					ScreenControl passed = t4368_e.$2;
					{
						focusFn(at, passed!);
					}
				}
				int t4369_p = 0;
				focusFn(act.click, (this._pointer && ((((t4369_p = act.control.kind) == 4) || (t4369_p == 5)) || (t4369_p == 2))) ? null : act.control);
			}
		}
		int t4370_p;
		TimeSpan released = ((((t4370_p = last.control.kind) == 4) || (t4370_p == 5)) && this._pointer) ? last.click : TimeSpan.subtraction(last.end, fade);
		focusFn(TimeSpan.lessThan(released, last.click) ? last.click : released, null);
		Map<String, AnimationReaderTrackBuilder> rings = <String, AnimationReaderTrackBuilder>{};
		for (int f = 0; (f + 1) < focus.length; f++) {
			ScreenControl? control = null;
			ScopeElement? ring = null;
			if (((control = focus[f].$2) == null) || ((ring = this._scope.layer(AnimationReader.ringOf(control!))) == null)) {
				continue;
			}
			TimeSpan from = focus[f].$1;
			TimeSpan to = focus[f + 1].$1;
			List<AnimationReaderTrackBuilder?> builder = List<AnimationReaderTrackBuilder?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, AnimationReaderTrackBuilder>(rings, ring!.element.id, builder, null))) {
				rings[ring!.element.id] = builder[0] = AnimationReaderTrackBuilder(ring!.element.id, 0, origin, <AnimationElement>[ring!.element]);
				builders.add(builder[0]!);
			}
			builder[0]!.key(from, MermaidValue.fromNumber(0.0), null);
			builder[0]!.key(AnimationReader.min(TimeSpan.addition(from, fade), to), MermaidValue.fromNumber(1.0), "linear");
			builder[0]!.key(to, MermaidValue.fromNumber(1.0), null);
			builder[0]!.key(TimeSpan.addition(to, fade), MermaidValue.fromNumber(0.0), "linear");
		}
		Map<String, AnimationReaderTrackBuilder> texts = <String, AnimationReaderTrackBuilder>{};
		Map<String, AnimationReaderTrackBuilder> carets = <String, AnimationReaderTrackBuilder>{};
		List<AnimationReaderWalkAct> t4373_l = all;
		int t4374_n = t4373_l.length;
		for (int t4375_i = 0; t4375_i < t4374_n; t4375_i++) {
			AnimationReaderWalkAct act = t4373_l[t4375_i];
			{
				MermaidValue empty = act.control.placeholder ? MermaidValue.fromString("") : AnimationReader.none;
				if (act.types) {
					String text = act.text ?? "";
					AnimationReaderTrackBuilder shown = of(texts, act, 23, empty);
					for (int k = 0; k < act.characters.length; k++) {
						shown.set(act.characters[k], MermaidValue.fromString(text.substring(0, k + 1)), null);
					}
					TimeSpan leaves = AnimationReader.focusLeaves(focus, act);
					AnimationReaderTrackBuilder caret = of(carets, act, 24, AnimationReader.none);
					caret.set(act.click, MermaidValue.fromNumber(0.0), null);
					for (int k = 0; k < act.characters.length; k++) {
						caret.set(act.characters[k], MermaidValue.fromNumber((k + 1).toDouble()), null);
					}
					bool on = true;
					for (TimeSpan at = TimeSpan.addition(act.typed, this.paced(0.5)); TimeSpan.lessThan(at, leaves); at = TimeSpan.addition(at, this.paced(0.5))) {
						on = !on;
						caret.set(at, on ? MermaidValue.fromNumber(text.length.toDouble()) : AnimationReader.none, null);
					}
					caret.set(leaves, AnimationReader.none, null);
					continue;
				}
				String? value = null;
				int t4376_s = act.control.kind;
				if (((t4376_s == 2) || (t4376_s == 3)) && ((value = act.text) != null)) {
					of(texts, act, 23, (act.control.kind == 3) ? empty : AnimationReader.none).set(act.shows, MermaidValue.fromString(value!), null);
				} else if ((t4376_s == 4) || (t4376_s == 5)) {
					ScopeElement element = act.control.element;
					AnimationReaderTrackBuilder press = AnimationReaderTrackBuilder(AnimationReader.targetOf(element), 2, act.node, <AnimationElement>[element.element]);
					press.key(act.click, MermaidValue.fromNumber(1.0), null);
					press.key(TimeSpan.addition(act.click, this.paced(0.02)), MermaidValue.fromNumber(0.96), "ease-out");
					press.key(TimeSpan.addition(act.click, this.paced(0.12)), MermaidValue.fromNumber(0.96), null);
					press.key(TimeSpan.addition(act.click, this.paced(0.18)), MermaidValue.fromNumber(1.0), "ease-out");
					builders.add(press);
				}
			}
		}
	}

	static TimeSpan focusLeaves(List<(TimeSpan, ScreenControl?)> focus, AnimationReaderWalkAct act) {
		List<(TimeSpan, ScreenControl?)> t4378_l = focus;
		int t4379_n = t4378_l.length;
		for (int t4380_i = 0; t4380_i < t4379_n; t4380_i++) {
			(TimeSpan, ScreenControl?) t4381_e = t4378_l[t4380_i];
			TimeSpan at = t4381_e.$1;
			ScreenControl? control = t4381_e.$2;
			{
				if (TimeSpan.greaterThan(at, act.click) && (!((control == null) ? false : (control! == act.control)))) {
					return at;
				}
			}
		}
		return act.end;
	}

	static String ringOf(ScreenControl control) {
		return "${control.element.element.id}~ring-0";
	}

	static List<String?> buildBlockKeys() {
		return <String?>["preset", "path", "only", "from", "reveal", "as", "then", "pointer", "pace", "stepDuration", "loop", "hold", "intro", "duration", "tokens", "steps", "tracks", "marks", "endings", "highlights"];
	}

	static List<String?> buildPropertyNames() {
		return <String?>["opacity", "translate", "scale", "fill", "stroke", "stroke-width", "dash", "travel", "role", "badge", "count", "meter", "focus", "callout", "group", "because", "cut", "ghost", "replicas", "note", "sweep", "move", "value", "text", "caret"];
	}

	static List<String?> buildRoleNames() {
		return <String?>["ok", "fail", "warn", "info"];
	}

	static List<String?> buildBadgeKeys() {
		return <String?>["text", "as"];
	}

	static List<String?> buildGroupKeys() {
		return <String?>["label", "as"];
	}

	static List<String?> buildFocusValues() {
		return <String?>["on", "close", "none"];
	}

	static List<String?> buildCountKeys() {
		return <String?>["value", "unit", "as"];
	}

	static List<String?> buildKeyframeKeys() {
		return <String?>["at", "value", "ease"];
	}

	static List<String?> buildTravelKeys() {
		return <String?>["begin", "dur", "ease", "dot", "highlight", "token", "becomes", "ends", "stream", "draw", "erase"];
	}

	static List<String?> buildEndNames() {
		return <String?>["arrives", "lost", "stall"];
	}

	static List<String?> buildRateNames() {
		return <String?>["trickle", "steady", "busy"];
	}

	static List<String?> buildDotKeys() {
		return <String?>["r", "fill"];
	}

	static List<String?> buildHighlightKeys() {
		return <String?>["width", "opacity", "until"];
	}

	static List<String?> buildDashKeys() {
		return <String?>["pattern", "offset"];
	}

	static List<String?> buildMarkKeys() {
		return <String?>["at", "label", "from", "to"];
	}

	static List<String?> buildEndingKeys() {
		return <String?>["name", "as", "steps", "tracks", "marks"];
	}

	static List<String?> buildPresets() {
		return <String?>["walk", "build", "tour", "point", "flow", "auto"];
	}

	static List<String?> buildEaseNames() {
		return <String?>["linear", "ease", "ease-in", "ease-out", "ease-in-out"];
	}

	static DiagramAnimation read(MermaidValue value, YamlSpan span, YamlSpans? spans, AnimationScope scope, DiagramOrder? order, ResourceLimits limits, Checkpoint checkpoint) {
		if (value == null) {
			throw ArgumentError("ArgumentNullException: value");
		}
		return (AnimationReader(spans, scope, order, limits, checkpoint)).readBlock(AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(value, span, "", YamlSpan()));
	}

	static MermaidValue? expand(MermaidValue value, AnimationScope scope, DiagramOrder? order, ResourceLimits limits, Checkpoint checkpoint) {
		if (value == null) {
			throw ArgumentError("ArgumentNullException: value");
		}
		return (AnimationReader(null, scope, order, limits, checkpoint)).expandBlock(AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(value, YamlSpan(), "", YamlSpan()));
	}

	DiagramAnimation readBlock(AnimationReaderNode root) {
		int t4382_s = root.value.kind;
		String t4383_p;
		AnimationReaderNode? t4384_p;
		if (t4382_s == 5) {
		} else if ((t4382_s == 3) && ((((t4383_p = root.value.string) == "auto") || (t4383_p == "point")) && ((t4384_p = this.pointHighlights(root, null)) != null))) {
			this._hold = this._hold ?? TimeSpan.zero;
			return this.readExpanded(root, this.highlight(null, t4384_p!, AnimationReaderBlockParts()), null, null, null);
		} else if ((t4382_s == 3) && (SpanIndexOf.indexOfStringSpanString(AnimationReader.Presets, 0, AnimationReader.Presets.length, root.value.string) >= 0)) {
			return this.readExpanded(root, this.expandPreset(root, root.value.string, null), null, null, null);
		} else if (t4382_s == 3) {
			this.report(5, root, "'${root.value.string}' is not a preset: write walk, build, tour, point, flow or auto, or a map with tracks", Suggestions.closest(root.value.string, AnimationReader.Presets.cast<String>()), false);
			return this.build(null);
		} else {
			this.report(5, root, "the animation block is a ${AnimationReader.kind(root.value)}: write a preset such as auto, or a map with tracks", null, false);
			return this.build(null);
		}
		DiagramAnimation? exceeded = null;
		if ((exceeded = this.exceedsCounts(root)) != null) {
			return exceeded!;
		}
		AnimationReaderBlockParts parts = this.readOptions(root);
		AnimationReaderNode? t4386_p;
		List<AnimationReaderEndingDraft> endings = ((t4386_p = parts.endings) != null) ? this.readEndingList(t4386_p!, parts.marks != null) : (<AnimationReaderEndingDraft>[]);
		return (endings.length == 0) ? this.readExpanded(root, this.expandBasic(parts, null), parts.tracks, parts.marks, null) : this.readEndings(root, parts, endings);
	}

	DiagramAnimation readEndings(AnimationReaderNode root, AnimationReaderBlockParts parts, List<AnimationReaderEndingDraft> drafts) {
		List<AnimationEnding> endings = <AnimationEnding>[];
		List<AnimationProblem> problems = <AnimationProblem>[];
		Set<(int, String?, int, int, int)> reported = <(int, String?, int, int, int)>{};
		DiagramAnimation? first = null;
		AnimationReader reader = this;
		List<AnimationReaderEndingDraft> t4387_l = drafts;
		int t4388_n = t4387_l.length;
		for (int t4389_i = 0; t4389_i < t4388_n; t4389_i++) {
			AnimationReaderEndingDraft draft = t4387_l[t4389_i];
			{
				this._checkpoint.check(0, 0);
				if (first != null) {
					reader = this.fork(reader);
				}
				DiagramAnimation animation = reader.readExpanded(root, reader.expandBasic(parts, draft), parts.tracks, parts.marks, draft);
				if (reader._exceeded) {
					return animation;
				}
				List<AnimationProblem> t4390_l = animation.problems;
				int t4391_n = t4390_l.length;
				for (int t4392_i = 0; t4392_i < t4391_n; t4392_i++) {
					AnimationProblem problem = t4390_l[t4392_i];
					{
						if (reported.add((problem.code, problem.path, problem.line, problem.column, problem.length))) {
							problems.add(problem);
						}
					}
				}
				first = first ?? animation;
				DiagramAnimation unreported = animation.copy();
				unreported.problems = <AnimationProblem>[];
				AnimationEnding t4393_new = AnimationEnding();
				t4393_new.name = draft.name;
				t4393_new.role = draft.role;
				t4393_new.begin = reader._sharedEnd;
				t4393_new.animation = unreported;
				endings.add(t4393_new);
			}
		}
		DiagramAnimation t4394_new = first!.copy();
		t4394_new.endings = endings;
		t4394_new.problems = <AnimationProblem>[...AnimationReader.byPosition(problems)];
		return t4394_new;
	}

	AnimationReader fork(AnimationReader previous) {
		AnimationReader fork = AnimationReader(this._spans, this._scope, this._order, this._limits, this._checkpoint);
		fork._loop = this._loop;
		fork._duration = this._duration;
		fork._stepDuration = this._stepDuration;
		fork._hold = this._hold;
		fork._intro = this._intro;
		fork._introNode = this._introNode;
		fork._used = previous._counted;
		for (final MapEntry(key: name, value: token) in this._tokens.entries) {
			{
				fork._tokens[name] = token;
			}
		}
		return fork;
	}

	List<AnimationReaderEndingDraft> readEndingList(AnimationReaderNode list, bool blockMarks) {
		List<AnimationReaderEndingDraft> endings = <AnimationReaderEndingDraft>[];
		Set<String> names = <String>{};
		for (int i = 0; i < list.value.items.length; i++) {
			this._checkpoint.check(0, 0);
			AnimationReaderNode item = this.item(list, i);
			if (item.value.kind != 5) {
				this.report(5, item, "an ending is a map with a name and its steps, such as - name: Happy path, not a ${AnimationReader.kind(item.value)}", null, false);
				continue;
			}
			String? name = null;
			bool named = false;
			AnimationReaderNode nameNode = AnimationReaderNode();
			int? role = null;
			AnimationReaderNode? steps = null;
			AnimationReaderNode? tracks = null;
			AnimationReaderNode? marks = null;
			List<(String, AnimationReaderNode)> t4396_l = this.entries(item);
			int t4397_n = t4396_l.length;
			for (int t4398_i = 0; t4398_i < t4397_n; t4398_i++) {
				(String, AnimationReaderNode) t4399_e = t4396_l[t4398_i];
				String key = t4399_e.$1;
				AnimationReaderNode node = t4399_e.$2;
				{
					String t4400_s = key!;
					if (t4400_s == "name") {
						named = true;
						String? text = null;
						if (((text = AnimationReader.scalar(node.value)) != null) && (!CharIsWhiteSpace.isNullOrWhiteSpace(text!))) {
							String t4402_d = text!;
							AnimationReaderNode t4403_d = node;
							name = t4402_d;
							nameNode = t4403_d;
						} else {
							this.report(5, node, "${AnimationReader.describe(node.value)} is not a name: write what the ending shows as text, such as Happy path", null, false);
						}
					} else if (t4400_s == "as") {
						role = this.readRole(node, "an ending");
					} else if (t4400_s == "steps") {
						steps = this.listOf(node, "write steps: and a list of the steps after the shared ones");
					} else if (t4400_s == "tracks") {
						tracks = this.listOf(node, "write tracks: and a list of tracks, each with a target and one property");
					} else if (t4400_s == "marks") {
						marks = this.listOf(node, "write marks: and a list of marks, each with an at");
					} else {
						this.report(5, node, "'${key!}' is not a key of an ending: write name, as, steps, tracks and marks", Suggestions.closest(key!, AnimationReader.EndingKeys.cast<String>()), true);
					}
				}
			}
			if (name == null) {
				if (!named) {
					this.report(5, item, "the ending has no name: write name: and what the ending shows, such as Happy path", null, false);
				}
				continue;
			}
			if (!names.add(name!)) {
				this.report(5, nameNode, "two endings are named '${name!}': give each its own name", null, false);
				continue;
			}
			if (((steps == null) && (tracks == null)) && (marks == null)) {
				this.report(5, item, "the ending '${name!}' has no steps: write steps: and the steps after the shared ones", null, false);
				continue;
			}
			AnimationReaderNode? t4404_p = null;
			if (blockMarks && ((t4404_p = steps) != null)) {
				this.report(5, t4404_p!, "the block has marks, so the steps of the ending '${name!}' have no place after them: write the shared beginning as steps without marks, or give the ending its tracks and marks", null, true);
				steps = null;
				if ((tracks == null) && (marks == null)) {
					continue;
				}
			}
			endings.add(AnimationReaderEndingDraft(name!, role, steps, tracks, marks));
		}
		return endings;
	}

	AnimationReaderNode? listOf(AnimationReaderNode node, String message) {
		if (node.value.kind == 4) {
			return node;
		}
		this.report(5, node, message, null, false);
		return null;
	}

	AnimationReaderBlockParts readOptions(AnimationReaderNode root) {
		AnimationReaderBlockParts parts = AnimationReaderBlockParts();
		List<(String, AnimationReaderNode)> t4405_l = this.entries(root);
		int t4406_n = t4405_l.length;
		for (int t4407_i = 0; t4407_i < t4406_n; t4407_i++) {
			(String, AnimationReaderNode) t4408_e = t4405_l[t4407_i];
			String key = t4408_e.$1;
			AnimationReaderNode node = t4408_e.$2;
			{
				String t4409_s = key!;
				if (t4409_s == "loop") {
					if (node.value.kind == 1) {
						this._loop = node.value.boolean_;
					} else {
						this.report(5, node, "write loop: true or loop: false", null, false);
					}
				} else if (t4409_s == "duration") {
					this._duration = this.readDuration(node);
				} else if (t4409_s == "stepDuration") {
					this._stepDuration = this.readDuration(node);
				} else if (t4409_s == "hold") {
					this._hold = this.readDuration(node);
				} else if (t4409_s == "intro") {
					this._intro = this.readDuration(node);
					this._introNode = (this._intro == null) ? null : node;
				} else if (t4409_s == "tracks") {
					if (node.value.kind == 4) {
						parts.tracks = node;
					} else {
						this.report(5, node, "write tracks: and a list of tracks, each with a target and one property", null, false);
					}
				} else if (t4409_s == "marks") {
					if (node.value.kind == 4) {
						parts.marks = node;
					} else {
						this.report(5, node, "write marks: and a list of marks, each with an at", null, false);
					}
				} else if ((((((t4409_s == "path") || (t4409_s == "only")) || (t4409_s == "from")) || (t4409_s == "then")) || (t4409_s == "pointer")) || (t4409_s == "pace")) {
					if (this.checkPresetOption(root, key!, node)) {
						parts.options[key!] = node;
					}
				} else if (t4409_s == "reveal") {
					if (this.checkPresetOption(root, key!, node)) {
						if (node.value.kind == 1) {
							parts.options[key!] = node;
						} else {
							this.report(5, node, "write reveal: true or reveal: false", null, false);
						}
					}
				} else if (t4409_s == "as") {
					if (this.checkPresetOption(root, key!, node)) {
						parts.role = this.readRole(node, "the preset point");
						parts.roleNode = node;
					}
				} else if (t4409_s == "preset") {
					parts.preset = node;
				} else if (t4409_s == "tokens") {
					if (node.value.kind != 5) {
						this.report(5, node, "write tokens: and a map of names to texts, such as { order: \"order #42\" }", null, false);
					} else {
						List<(String, AnimationReaderNode)> t4410_l = this.entries(node);
						int t4411_n = t4410_l.length;
						for (int t4412_i = 0; t4412_i < t4411_n; t4412_i++) {
							(String, AnimationReaderNode) t4413_e = t4410_l[t4412_i];
							String name = t4413_e.$1;
							AnimationReaderNode value = t4413_e.$2;
							{
								AnimationToken? token = null;
								if ((token = this.readToken(value, "token")) != null) {
									this._tokens[name!] = token!;
								}
							}
						}
					}
				} else if (t4409_s == "steps") {
					parts.steps = node;
				} else if (t4409_s == "endings") {
					parts.endings = this.listOf(node, "write endings: and a list of endings, each with a name and the steps after the shared ones");
				} else if (t4409_s == "highlights") {
					parts.highlights = this.listOf(node, "write highlights: and a list of highlights, each node, path or flow and a target, such as flow: A -> B");
				} else {
					this.report(5, node, "'${key!}' is not an option of the animation block: write one of ${StringJoin.joinStringStringArray(", ", AnimationReader.BlockKeys)}", Suggestions.closest(key!, AnimationReader.BlockKeys.cast<String>()), true);
				}
			}
		}
		if ((parts.preset != null) && (parts.steps != null)) {
			this.report(5, parts.steps!, "a block has a preset or steps, not both: remove steps, or remove the preset and its options", null, true);
			parts.steps = null;
		}
		if ((parts.preset != null) && (parts.endings != null)) {
			this.report(5, parts.endings!, "a block has a preset or endings, not both: write the shared beginning as steps, or remove endings", null, true);
			parts.endings = null;
		}
		AnimationReaderNode? t4415_p;
		String t4418_p;
		MermaidValue t4416_p;
		AnimationReaderNode? t4419_p = null;
		if ((((t4415_p = parts.preset) != null) && ((((t4416_p = t4415_p!.value) != null) && (t4416_p.kind == 3)) && (((t4418_p = t4416_p.string) == "auto") || (t4418_p == "point")))) && ((t4419_p = this.pointHighlights(t4415_p!, parts)) != null)) {
			parts.pointHighlights = t4419_p!.value.items.length;
			AnimationReaderNode? t4420_p;
			if ((t4420_p = parts.highlights) != null) {
				AnimationReaderNode joined = t4420_p!.copy();
				joined.value = MermaidValue.fromItems(<MermaidValue>[...t4419_p!.value.items, ...t4420_p!.value.items]);
				parts.highlights = joined;
			} else {
				parts.highlights = t4419_p!;
			}
			parts.preset = null;
		}
		if ((((((parts != null) && (parts.highlights != null)) && (parts.preset == null)) && (parts.steps == null)) && (parts.endings == null)) && (parts.marks == null)) {
			this._hold = this._hold ?? TimeSpan.zero;
		}
		return parts;
	}

	DiagramAnimation readExpanded(AnimationReaderNode root, AnimationReaderExpansion? expansion, AnimationReaderNode? tracks, AnimationReaderNode? marks, AnimationReaderEndingDraft? ending) {
		List<AnimationReaderNode?> own = <AnimationReaderNode?>[tracks, (ending == null) ? null : ending!.tracks];
		List<AnimationReaderGeneratedTrack> generated = (expansion == null) ? (<AnimationReaderGeneratedTrack>[]) : this.kept(expansion!.tracks, own);
		DiagramAnimation? exceeded = null;
		if (((expansion != null) || (ending != null)) && ((exceeded = this.exceedsExpanded(root, generated, expansion, own, marks, ending)) != null)) {
			return exceeded!;
		}
		List<AnimationReaderGeneratedTrack> t4427_l = generated;
		int t4428_n = t4427_l.length;
		for (int t4429_i = 0; t4429_i < t4428_n; t4429_i++) {
			AnimationReaderGeneratedTrack track = t4427_l[t4429_i];
			{
				this._checkpoint.check(0, 0);
				this.readTrack(track.node);
			}
		}
		List<AnimationReaderNode?> t4430_a = own;
		int t4431_o = 0;
		int t4432_n = own.length;
		for (int t4433_i = 0; t4433_i < t4432_n; t4433_i++) {
			AnimationReaderNode? list = t4430_a[t4431_o + t4433_i];
			{
				if (list != null) {
					this.readTracks(list!);
				}
			}
		}
		this.resolveTimes();
		this.resolveHighlights();
		int shared = (ending == null) ? ((expansion == null) ? 0 : expansion!.marks.length) : ((expansion == null) ? 0 : expansion!.shared);
		if (marks != null) {
			this.readMarksAnimationReaderNode(marks!);
		} else if (expansion != null) {
			this.readMarksListIntInt(expansion!.marks, 0, shared);
			this._expandedIntro = expansion!.intro;
		}
		if (ending != null) {
			this._sharedEnd = TimeSpan.zero;
			for (int i = 0; i < this._marks.length; i++) {
				if ((i == 0) || TimeSpan.greaterThan(this._marks[i].at, this._sharedEnd)) {
					this._sharedEnd = this._marks[i].at;
				}
			}
			AnimationReaderNode? t4434_p;
			if ((t4434_p = ending!.marks) != null) {
				this.readMarksAnimationReaderNode(t4434_p!);
			} else if (expansion != null) {
				this.readMarksListIntInt(expansion!.marks, shared, expansion!.marks.length);
			}
		}
		this.trimOverlaps();
		return this.build(root);
	}

	void readMarksAnimationReaderNode(AnimationReaderNode list) {
		for (int i = 0; i < list.value.items.length; i++) {
			this._checkpoint.check(0, 0);
			this.readMark(this.item(list, i));
		}
	}

	void readMarksListIntInt(List<AnimationReaderNode> marks, int start, int end) {
		for (int i = math.max(0, start); i < math.min(end, marks.length); i++) {
			this._checkpoint.check(0, 0);
			this.readMark(marks[i]);
		}
	}

	DiagramAnimation? exceedsCounts(AnimationReaderNode root) {
		int keyframes = 0;
		AnimationReaderNode? t4435_p;
		MermaidValue t4436_p;
		if (((t4435_p = this.entry(root, "tracks")) != null) && (((t4436_p = t4435_p!.value) != null) && (t4436_p.kind == 4))) {
			if (t4435_p!.value.items.length > this._limits.maxAnimationTracks) {
				return this.exceeded(t4435_p!, "the block has ${t4435_p!.value.items.length} tracks, more than ResourceLimits.MaxAnimationTracks, ${this._limits.maxAnimationTracks}: animate fewer elements, or raise the limit");
			}
			keyframes += AnimationReader.keyframes(t4435_p!.value.items);
		}
		AnimationReaderNode? t4438_p;
		MermaidValue t4439_p;
		if (((t4438_p = this.entry(root, "marks")) != null) && (((t4439_p = t4438_p!.value) != null) && (t4439_p.kind == 4))) {
			keyframes += t4438_p!.value.items.length;
		}
		AnimationReaderNode? t4441_p;
		MermaidValue t4442_p;
		if (((t4441_p = this.entry(root, "endings")) != null) && (((t4442_p = t4441_p!.value) != null) && (t4442_p.kind == 4))) {
			AnimationReaderNode? t4444_p;
			MermaidValue t4445_p;
			int count = (((t4444_p = this.entry(root, "tracks")) != null) && (((t4445_p = t4444_p!.value) != null) && (t4445_p.kind == 4))) ? t4444_p!.value.items.length : 0;
			List<MermaidValue> t4447_l = t4441_p!.value.items;
			int t4448_n = t4447_l.length;
			for (int t4449_i = 0; t4449_i < t4448_n; t4449_i++) {
				MermaidValue ending = t4447_l[t4449_i];
				{
					if (ending.kind != 5) {
						continue;
					}
					MermaidValue? own = null;
					if (((own = ending.getItem("tracks")) != null) && (own!.kind == 4)) {
						count += own!.items.length;
						keyframes += AnimationReader.keyframes(own!.items);
					}
					MermaidValue? endingMarks = null;
					if (((endingMarks = ending.getItem("marks")) != null) && (endingMarks!.kind == 4)) {
						keyframes += endingMarks!.items.length;
					}
				}
			}
			if (count > (this._limits.maxAnimationTracks)) {
				return this.exceeded(t4441_p!, "the block and its endings have ${count} tracks, more than ResourceLimits.MaxAnimationTracks, ${this._limits.maxAnimationTracks}: animate fewer elements, or raise the limit");
			}
		}
		return (keyframes > (this._limits.maxAnimationKeyframes)) ? this.exceeded(root, "the block has ${keyframes} keyframes and marks, more than ResourceLimits.MaxAnimationKeyframes, ${this._limits.maxAnimationKeyframes}: use fewer keyframes, or raise the limit") : null;
	}

	static int keyframes(List<MermaidValue> tracks) {
		int keyframes = 0;
		List<MermaidValue> t4454_l = tracks;
		int t4455_n = t4454_l.length;
		for (int t4456_i = 0; t4456_i < t4455_n; t4456_i++) {
			MermaidValue track = t4454_l[t4456_i];
			{
				if (track.kind != 5) {
					continue;
				}
				for (final MapEntry(value: value) in track.entries.entries) {
					{
						if (value.kind == 4) {
							keyframes += value.items.length;
						}
					}
				}
			}
		}
		return keyframes;
	}

	DiagramAnimation? exceedsExpanded(AnimationReaderNode root, List<AnimationReaderGeneratedTrack> generated, AnimationReaderExpansion? expansion, List<AnimationReaderNode?> own, AnimationReaderNode? marks, AnimationReaderEndingDraft? ending) {
		List<MermaidValue> authored = <MermaidValue>[];
		List<AnimationReaderNode?> t4458_a = own;
		int t4459_o = 0;
		int t4460_n = own.length;
		for (int t4461_i = 0; t4461_i < t4460_n; t4461_i++) {
			AnimationReaderNode? list = t4458_a[t4459_o + t4461_i];
			{
				if (list != null) {
					listAddRange(authored, list!.value.items);
				}
			}
		}
		String what = (ending == null) ? "the block expands" : "the block's endings expand";
		int count = (this._used.$1 + (generated.length)) + (authored.length);
		if (count > (this._limits.maxAnimationTracks)) {
			return this.exceeded(root, "${what} to ${count} tracks, more than ResourceLimits.MaxAnimationTracks, ${this._limits.maxAnimationTracks}: animate fewer elements with only or path, or raise the limit");
		}
		int expanded = (expansion == null) ? 0 : expansion!.marks.length;
		int shared = (ending == null) ? expanded : ((expansion == null) ? 0 : expansion!.shared);
		int markCount = ((marks == null) ? shared : marks!.value.items.length) + ((ending == null) ? 0 : ((ending!.marks == null) ? (expanded - shared) : ending!.marks!.value.items.length));
		List<MermaidValue> generatedTracks = <MermaidValue>[];
		List<AnimationReaderGeneratedTrack> t4462_l = generated;
		int t4463_n = t4462_l.length;
		for (int t4464_i = 0; t4464_i < t4463_n; t4464_i++) {
			AnimationReaderGeneratedTrack track = t4462_l[t4464_i];
			{
				generatedTracks.add(track.node.value);
			}
		}
		int keyframes = ((this._used.$2 + AnimationReader.keyframes(generatedTracks)) + AnimationReader.keyframes(authored)) + (markCount);
		this._counted = (count, keyframes);
		return (keyframes > (this._limits.maxAnimationKeyframes)) ? this.exceeded(root, "${what} to ${keyframes} keyframes and marks, more than ResourceLimits.MaxAnimationKeyframes, ${this._limits.maxAnimationKeyframes}: animate fewer elements with only or path, or raise the limit") : null;
	}

	DiagramAnimation exceeded(AnimationReaderNode at, String message) {
		this._exceeded = true;
		this._problems.clear();
		this.report(8, at, message, null, false);
		DiagramAnimation t4465_new = DiagramAnimation();
		t4465_new.loop = this._loop;
		t4465_new.hold = this.hold;
		t4465_new.steps = <AnimationStep>[AnimationStep(TimeSpan.zero, TimeSpan.zero, AnimationReader.stepLabel(1), null, null)];
		t4465_new.problems = <AnimationProblem>[...this._problems];
		return t4465_new;
	}

	TimeSpan get hold {
		return this._hold ?? (this._stepDuration ?? TimeSpan.fromSecondsLong(1));
	}

	bool checkPresetOption(AnimationReaderNode root, String key, AnimationReaderNode node) {
		String message;
		AnimationReaderNode? preset = this.entry(root, "preset");
		if (preset == null) {
			message = (key == "as") ? "'as' applies only to the preset point: write preset: point, or remove as" : "'${key}' applies only to a preset: write preset: and walk, build, tour, point, flow or auto, or remove ${key}";
		} else if ((!this._scope.animated) || (this._order == null)) {
			return false;
		} else {
			MermaidValue t4466_p;
			MermaidValue t4469_p;
			if ((key == "as") && (!(((((t4466_p = preset!.value) != null) && (t4466_p.kind == 3)) && (t4466_p.string == "point")) || (((((t4469_p = preset!.value) != null) && (t4469_p.kind == 3)) && (t4469_p.string == "auto")) && (this._order!.auto() == "point"))))) {
				message = "'as' applies only to the preset point: write preset: point, or remove as";
			} else if (AnimationReader.isWalkOption(key) && (!this.walksScreen(root))) {
				message = this._scope.screen ? "'${key}' applies only to the preset walk: write preset: walk, or remove ${key}" : "'${key}' applies only to the preset walk on a mockup: remove ${key}";
			} else {
				MermaidValue t4472_p;
				if ((key == "from") && ((((t4472_p = preset!.value) != null) && (t4472_p.kind == 3)) && (t4472_p.string == "point"))) {
					message = "the preset 'point' has no order, so 'from' does not apply: remove it, or name what point rings with only";
				} else if ((key == "from") && this._scope.sequence) {
					message = "the natural order of a ${this._scope.typeName} is its messages in source order, so 'from' does not apply: remove it, or use only";
				} else {
					return true;
				}
			}
		}
		this.report(6, node, message, null, true);
		return false;
	}

	TimeSpan? readDuration(AnimationReaderNode node) {
		List<TimeSpan?> duration = List<TimeSpan?>.filled(1, null);
		String? text = null;
		if (((text = AnimationReader.scalar(node.value)) != null) && AnimationGrammar.tryDuration(chars(text!), 0, text!.length, duration)) {
			return duration[0]!;
		}
		this.report(5, node, "${AnimationReader.describe(node.value)} is not a duration: write seconds such as 0.5s or milliseconds such as 500ms", null, false);
		return null;
	}

	void readTracks(AnimationReaderNode list) {
		for (int i = 0; i < list.value.items.length; i++) {
			this._checkpoint.check(0, 0);
			AnimationReaderNode item = this.item(list, i);
			if (item.value.kind != 5) {
				this.report(5, item, "a track is a map with a target and one property, such as opacity, not a ${AnimationReader.kind(item.value)}", null, false);
				continue;
			}
			this.readTrack(item);
		}
	}

	void readTrack(AnimationReaderNode item) {
		AnimationReaderTrackDraft draft = AnimationReaderTrackDraft(item);
		this._tracks.add(draft);
		AnimationReaderNode? target = null;
		List<(String, AnimationReaderNode)> t4476_l = this.entries(item);
		int t4477_n = t4476_l.length;
		for (int t4478_i = 0; t4478_i < t4477_n; t4478_i++) {
			(String, AnimationReaderNode) t4479_e = t4476_l[t4478_i];
			String key = t4479_e.$1;
			AnimationReaderNode node = t4479_e.$2;
			{
				if (key! == "id") {
					this.readId(draft, node);
				} else if (key! == "target") {
					target = node;
				} else {
					int t4480_p;
					if ((t4480_p = ArrayIndexOf.indexOfStringArrayString(AnimationReader.PropertyNames, key!)) >= 0) {
						if (draft.propertyNode == null) {
							draft.property = t4480_p;
							draft.propertyNode = node;
						} else {
							this.report(5, node, "a track animates one property: move '${key!}' to a track of its own", null, true);
						}
					} else {
						this.report(5, node, "'${key!}' is not a key of a track: write id, target, or one of opacity, translate, scale, fill, stroke, stroke-width, dash, travel, role, badge, count, meter, focus, callout, group, because, cut, ghost, replicas, note, sweep, move or value", Suggestions.closest(key!, AnimationReader.TrackKeys.cast<String>()), true);
					}
				}
			}
		}
		AnimationReaderNode? t4481_p;
		if ((t4481_p = target) != null) {
			String? text = null;
			if (((text = AnimationReader.targetText(t4481_p!.value)) != null) && (text!.length > 0)) {
				draft.target = text!;
				draft.targetNode = t4481_p!;
				List<List<AnimationReaderTrackDraft>?> same = List<List<AnimationReaderTrackDraft>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<AnimationReaderTrackDraft>>(this._byTarget, text!, same, null))) {
					this._byTarget[text!] = same[0] = <AnimationReaderTrackDraft>[];
				}
				same[0]!.add(draft);
			} else {
				this.report(5, t4481_p!, "${AnimationReader.describe(t4481_p!.value)} is not a target: write a source id, class:<name>, nodes, edges, msg:<n>, A-->B or a list of them", null, false);
				draft.failed = true;
			}
		} else {
			this.report(5, item, "the track has no target: write target: and the id of a node or an edge", null, false);
			draft.failed = true;
		}
		AnimationReaderNode? t4484_p;
		if ((t4484_p = draft.propertyNode) == null) {
			this.report(5, item, "the track animates nothing: write one of opacity, translate, scale, fill, stroke, stroke-width, dash, travel, role, badge, count, meter, focus, callout, group, because, cut, ghost, replicas, note, sweep, move or value", null, false);
			draft.failed = true;
			return;
		}
		if (draft.property == 7) {
			this.readTravel(draft, t4484_p!);
		} else {
			this.readKeyframes(draft, t4484_p!);
		}
		if (!draft.failed) {
			this.resolveTarget(draft);
		}
	}

	void readId(AnimationReaderTrackDraft draft, AnimationReaderNode node) {
		String? id = AnimationReader.scalar(node.value);
		if ((id == null) || (!AnimationReader.isTrackId(id!))) {
			this.report(5, node, "${AnimationReader.describe(node.value)} is not a track id: write a letter or _ and then letters, digits, _ or -", null, false);
			return;
		}
		if (!dictionaryTryAdd(this._ids, id!, draft)) {
			this.report(5, node, "the id '${id!}' is given to ${(dictionaryGet<String, AnimationReaderTrackDraft>(this._ids, id!)).node.path} already: give each track its own id", null, false);
			return;
		}
		draft.id = id!;
	}

	static bool isTrackId(String id) {
		if ((id.length == 0) || (!(CharIsAscii.isAsciiLetter(id.codeUnitAt(0)) || (id.codeUnitAt(0) == 95)))) {
			return false;
		}
		String t4485_l = id;
		int t4486_n = t4485_l.length;
		for (int t4487_i = 0; t4487_i < t4486_n; t4487_i++) {
			int c = t4485_l.codeUnitAt(t4487_i);
			{
				if (!(CharIsAscii.isAsciiLetterOrDigit(c) || ((c == 95) || (c == 45)))) {
					return false;
				}
			}
		}
		return true;
	}

	static String? targetText(MermaidValue value) {
		if (value.kind != 4) {
			return AnimationReader.scalar(value);
		}
		List<String?> items = <String?>[];
		List<MermaidValue> t4488_l = value.items;
		int t4489_n = t4488_l.length;
		for (int t4490_i = 0; t4490_i < t4489_n; t4490_i++) {
			MermaidValue item = t4488_l[t4490_i];
			{
				items.add(AnimationReader.scalar(item));
			}
		}
		return ((items.length == 0) || items.any((String? i) => !((i != null) && (i!.length > 0)))) ? null : StringJoin.joinStringIEnumerable(", ", items);
	}

	void resolveTarget(AnimationReaderTrackDraft draft) {
		List<ScopeElement> found = <ScopeElement>[];
		List<ScopeElement> replies = <ScopeElement>[];
		String? message = null;
		List<String?> suggestion = List<String?>.filled(1, null);
		suggestion[0] = null;
		if (draft.property == 15) {
			message = this._scope.pair(draft.target!, found, suggestion);
		} else if (draft.targetNode.value.kind == 4) {
			List<MermaidValue> t4492_l = draft.targetNode.value.items;
			int t4493_n = t4492_l.length;
			for (int t4494_i = 0; t4494_i < t4493_n; t4494_i++) {
				MermaidValue item = t4492_l[t4494_i];
				{
					message = message ?? this._scope.resolve(AnimationReader.scalar(item)!, found, suggestion, replies);
				}
			}
		} else {
			message = this._scope.resolve(draft.target!, found, suggestion, replies);
		}
		if (message != null) {
			this.report(1, draft.targetNode, message!, suggestion[0], false);
			draft.plays = false;
			return;
		}
		if ((draft.property == 12) && (this._scope.branches.length > 0)) {
			List<ScopeElement> subtrees = <ScopeElement>[];
			List<ScopeElement> t4495_l = found;
			int t4496_n = t4495_l.length;
			for (int t4497_i = 0; t4497_i < t4496_n; t4497_i++) {
				ScopeElement e = t4495_l[t4497_i];
				{
					if (e.element.kind == 0) {
						List<List<ScopeElement>> t4498_l = this._scope.levels(e, null);
						int t4499_n = t4498_l.length;
						for (int t4500_i = 0; t4500_i < t4499_n; t4500_i++) {
							List<ScopeElement> level = t4498_l[t4500_i];
							{
								listAddRange(subtrees, level);
							}
						}
					}
				}
			}
			listAddRange(found, subtrees);
		}
		Set<ScopeElement> distinct = <ScopeElement>{};
		List<ScopeElement> t4501_l = found;
		int t4502_n = t4501_l.length;
		for (int t4503_i = 0; t4503_i < t4502_n; t4503_i++) {
			ScopeElement element = t4501_l[t4503_i];
			{
				if ((!distinct.add(element)) || (ListMembers.findIndex<AnimationElement>(draft.elements, (AnimationElement t4504_e) => t4504_e == element.element) >= 0)) {
					continue;
				}
				if (this.takesHere(element.element.kind, draft.property, null)) {
					draft.elements.add(element.element);
					if ((draft.property == 7) && (ListMembers.findIndex<ScopeElement>(replies, (ScopeElement t4505_e) => t4505_e == element) >= 0)) {
						draft.reversed.add(element.element);
					}
				}
			}
		}
		if (draft.elements.length == 0) {
			this.report(4, draft.propertyNode!, this.notApplicable(draft.property, AnimationReader.PropertyNames[draft.property]!, found[0]), null, true);
			draft.plays = false;
		}
	}

	static bool takes(int kind, int property) {
		return (property == 3) ? (((((kind == 0) || (kind == 1)) || (kind == 3)) || (kind == 6)) || (kind == 7)) : (((property == 6) || (property == 7)) ? ((kind == 2) || (kind == 4)) : ((property == 8) ? (!(((kind == 1) || (kind == 6)) || (kind == 7))) : ((((property == 9) || (property == 10)) || (property == 11)) ? ((kind == 0) || (kind == 3)) : (((property == 14) || (property == 15)) ? (((kind == 0) || (kind == 1)) || (kind == 3)) : ((property == 16) ? ((kind == 2) || (kind == 4)) : ((property == 17) ? (!((((kind == 1) || (kind == 5)) || (kind == 6)) || (kind == 7))) : ((property == 18) ? (kind == 0) : ((property == 19) ? ((kind == 4) || (kind == 0)) : ((property == 20) ? (kind == 0) : ((property == 21) ? (kind == 0) : ((((property == 22) || (property == 23)) || (property == 24)) ? (kind == 0) : (!(kind == 5)))))))))))));
	}

	bool takesHere(int kind, int property, int? action) {
		return (AnimationReader.takes(kind, property) && (this._scope.screen || (!((property == 23) || (property == 24))))) || ((this._scope.lands && (kind == 0)) && ((action != null) && (action! == 29)));
	}

	String notApplicable(int property, String name, ScopeElement element) {
		int t4506_s;
		String what = (((identical(t4506_s = element.element.kind, t4506_s)) || true) && this._scope.screen) ? this._scope.describe(element) : ((t4506_s == 0) ? "node '${element.element.id}'" : ((t4506_s == 1) ? "subgraph '${element.element.id}'" : ((t4506_s == 2) ? "edge '${element.element.id}'" : ((t4506_s == 3) ? "participant '${element.element.id}'" : ((t4506_s == 6) ? "note '${element.element.id}'" : ((t4506_s == 7) ? "activation '${element.element.id}'" : "message '${element.element.id}'"))))));
		String hint = (property == 3) ? "fill colours nodes: write stroke for the colour of an edge" : ((property == 8) ? "${name} marks nodes, participants, edges and messages: target one of those" : ((((property == 9) || (property == 10)) || (property == 11)) ? "${name} is drawn on a node or a participant: target one of those" : ((property == 14) ? "${name} draws an outline around nodes, subgraphs or participants: name those" : ((property == 15) ? "${name} draws a line between two nodes or participants: write a route of two, such as Cron -> DB" : ((property == 17) ? "${name} fades nodes, participants, edges and messages: target one of those" : ((property == 18) ? "${name} stacks copies of a flowchart node: target a node" : ((property == 16) ? "${name} breaks edges and messages: target an edge, such as A-->B" : (((property == 19) && this._scope.lands) ? "${name} brackets a span of commits: write a range such as commit:2..commit:4" : ((property == 19) ? "${name} brackets a span of messages, tasks or periods: write a range such as msg:4..msg:5 or task:2..task:3" : ((property == 20) ? "${name} grows a gantt chart's tasks: target its tasks, such as nodes" : ((property == 21) ? "${name} moves a kanban board's cards: target a card" : ((property == 22) ? "${name} grows an XY chart's bars: target a bar, such as bar:1" : (((property == 23) || (property == 24)) ? "${name} is drawn in a mockup's control: target an input, a textarea, a select, a checkbox or a radio" : ((this._scope.lands && (name == "play")) ? "${name} lands commits and draws arrows: target a commit, a range such as commit:1..commit:3, or an arrow such as A-->B" : "${name} runs along edges and messages: target an edge, such as A-->B"))))))))))))));
		return "${name} does not apply to ${what}: ${hint}";
	}

	void readKeyframes(AnimationReaderTrackDraft draft, AnimationReaderNode list) {
		String? name = AnimationReader.PropertyNames[draft.property];
		if ((list.value.kind != 4) || (list.value.items.length == 0)) {
			this.report(5, list, "write ${name!}: and a list of keyframes, such as - { at: 0s, value: ${AnimationReader.example(draft.property)} }", null, false);
			draft.failed = true;
			return;
		}
		for (int i = 0; i < list.value.items.length; i++) {
			AnimationReaderNode item = this.item(list, i);
			if (item.value.kind != 5) {
				this.report(5, item, "a keyframe is a map with at and value, such as { at: 0s, value: ${AnimationReader.example(draft.property)} }", null, false);
				continue;
			}
			AnimationReaderKeyDraft? key = null;
			if ((key = this.readKeyframe(draft.property, item)) != null) {
				draft.keys.add(key!);
			}
		}
		draft.failed = draft.keys.length == 0;
	}

	AnimationReaderKeyDraft? readKeyframe(int property, AnimationReaderNode item) {
		AnimationReaderNode? at = null;
		AnimationReaderNode? value = null;
		AnimationReaderNode? ease = null;
		List<(String, AnimationReaderNode)> t4508_l = this.entries(item);
		int t4509_n = t4508_l.length;
		for (int t4510_i = 0; t4510_i < t4509_n; t4510_i++) {
			(String, AnimationReaderNode) t4511_e = t4508_l[t4510_i];
			String key = t4511_e.$1;
			AnimationReaderNode node = t4511_e.$2;
			{
				String t4512_s = key!;
				if (t4512_s == "at") {
					at = node;
				} else if (t4512_s == "value") {
					value = node;
				} else if (t4512_s == "ease") {
					ease = node;
				} else {
					this.report(5, node, "'${key!}' is not a key of a keyframe: write at, value and ease", Suggestions.closest(key!, AnimationReader.KeyframeKeys.cast<String>()), true);
				}
			}
		}
		AnimationReaderNode? t4513_p;
		if ((t4513_p = at) == null) {
			this.report(5, item, "the keyframe has no at: write at: and a time such as 0.5s", null, false);
			return null;
		}
		AnimationReaderNode? t4514_p;
		if ((t4514_p = value) == null) {
			this.report(5, item, "the keyframe has no value: write value: and a value such as ${AnimationReader.example(property)}", null, false);
			return null;
		}
		AnimationValue? read = null;
		AnimationTime? t4515_p;
		if (((t4515_p = this.readTime(t4513_p!)) == null) || ((read = this.readValue(property, t4514_p!)) == null)) {
			return null;
		}
		AnimationEase easing = AnimationEase.linear;
		AnimationReaderNode? t4517_p;
		if ((t4517_p = ease) != null) {
			AnimationEase? t4518_p;
			if ((t4518_p = this.readEase(t4517_p!)) == null) {
				return null;
			}
			easing = t4518_p!;
		}
		return AnimationReaderKeyDraft(AnimationReaderTimeRef.ofAnimationTimeAnimationReaderNode(t4515_p!, t4513_p!), read!, easing);
	}

	AnimationTime? readTime(AnimationReaderNode node) {
		List<AnimationTime?> time = List<AnimationTime?>.filled(1, null);
		String? text = null;
		if (((text = AnimationReader.scalar(node.value)) != null) && AnimationGrammar.tryTime(text!, time)) {
			return time[0]!;
		}
		String message = (node.value.kind == 2) ? "${AnimationReader.describe(node.value)} has no unit: write ${AnimationReader.scalar(node.value) ?? ""}s or ${AnimationReader.scalar(node.value) ?? ""}ms" : "${AnimationReader.describe(node.value)} is not a time: write a time such as 0.5s or 500ms, or a track's begin or end such as intro.end + 0.2s";
		this.report(5, node, message, null, false);
		return null;
	}

	AnimationEase? readEase(AnimationReaderNode node) {
		String? text = AnimationReader.scalar(node.value);
		List<AnimationEase?> ease = List<AnimationEase?>.filled(1, null);
		if ((text != null) && AnimationGrammar.tryEase(text!, ease)) {
			return ease[0]!;
		}
		this.report(5, node, "${AnimationReader.describe(node.value)} is not an ease: write linear, ease, ease-in, ease-out, ease-in-out or cubic-bezier(x1, y1, x2, y2) with x1 and x2 from 0 to 1", (text == null) ? null : Suggestions.closest(text!, AnimationReader.EaseNames.cast<String>()), false);
		return null;
	}

	AnimationValue? readValue(int property, AnimationReaderNode node) {
		MermaidValue value = node.value;
		if (property == 0) {
			double? t4520_p;
			if ((((t4520_p = AnimationReader.number(value)) != null) && (t4520_p! >= 0.0)) && (t4520_p! <= 1.0)) {
				return AnimationNumber(t4520_p!);
			}
			this.report(5, node, "${AnimationReader.describe(value)} is not an opacity: write a number from 0 to 1", null, false);
			return null;
		} else if ((property == 2) || (property == 5)) {
			double? t4521_p;
			if (((t4521_p = AnimationReader.number(value)) != null) && (t4521_p! >= 0.0)) {
				return AnimationNumber(t4521_p!);
			}
			this.report(5, node, (property == 2) ? "${AnimationReader.describe(value)} is not a scale: write a factor of 0 or more, such as 1.2" : "${AnimationReader.describe(value)} is not a stroke width: write a number of diagram units of 0 or more, such as 2", null, false);
			return null;
		} else if (property == 1) {
			double? t4522_p = null;
			double? t4523_p = null;
			if ((((value.kind == 4) && (value.items.length == 2)) && ((t4522_p = AnimationReader.number(value.items[0])) != null)) && ((t4523_p = AnimationReader.number(value.items[1])) != null)) {
				return AnimationPoint(t4522_p!, t4523_p!);
			}
			this.report(5, node, "${AnimationReader.describe(value)} is not a translation: write [x, y] in diagram units, such as [0, -10]", null, false);
			return null;
		} else if ((property == 3) || (property == 4)) {
			String? color = null;
			return ((color = this.readColor(node)) != null) ? (AnimationColor(color!)) : null;
		} else if (property == 8) {
			if (AnimationReader.isNone(value)) {
				return AnimationNone.instance;
			}
			int? t4525_p;
			return ((t4525_p = this.readRole(node, "role")) != null) ? (AnimationRoleValue(t4525_p!)) : null;
		} else if (property == 9) {
			return this.readBadge(node);
		} else if (property == 10) {
			return this.readCount(node);
		} else if (property == 11) {
			return this.readMeter(node);
		} else if ((property == 16) || (property == 17)) {
			if (AnimationReader.isNone(value) || (((value != null) && (value.kind == 1)) && (value.boolean_ == false))) {
				return AnimationNone.instance;
			}
			if (((value != null) && (value.kind == 1)) && (value.boolean_ == true)) {
				return AnimationOn.instance;
			}
			this.report(5, node, "${AnimationReader.describe(value)} is not a value of ${AnimationReader.PropertyNames[property]!}: write true, or none", null, false);
			return null;
		} else if (property == 18) {
			if (AnimationReader.isNone(value)) {
				return AnimationNone.instance;
			}
			double? t4530_p;
			if (((((t4530_p = AnimationReader.number(value)) != null) && (t4530_p! >= 1.0)) && (t4530_p! <= 99.0)) && (t4530_p! == t4530_p!.floorToDouble())) {
				return AnimationNumber(t4530_p!);
			}
			this.report(5, node, "${AnimationReader.describe(value)} is not a number of replicas: write a whole number from 1 to 99, or none", null, false);
			return null;
		} else if (property == 12) {
			return this.readFocus(node);
		} else if ((((property == 13) || (property == 14)) || (property == 15)) || (property == 19)) {
			return this.readNote(property, node);
		} else if (property == 20) {
			double? t4531_p;
			return ((t4531_p = this.readSweepDate(node)) != null) ? (AnimationDate(t4531_p!)) : null;
		} else if (property == 21) {
			ScopeElement? column = null;
			return ((column = this.readColumn(node)) != null) ? (AnimationColumn(column!.element.id)) : null;
		} else if (property == 22) {
			double? t4533_p;
			return ((t4533_p = this.readBarValue(node)) != null) ? (AnimationNumber(t4533_p!)) : null;
		} else if (property == 23) {
			if (AnimationReader.isNone(value)) {
				return AnimationNone.instance;
			}
			String? text = null;
			if ((text = AnimationReader.scalar(value)) != null) {
				return AnimationText(text!);
			}
			this.report(5, node, "${AnimationReader.describe(value)} is not a text: write what the control shows, such as Alex, \"\" for its placeholder, or none", null, false);
			return null;
		} else if (property == 24) {
			if (AnimationReader.isNone(value)) {
				return AnimationNone.instance;
			}
			double? t4535_p;
			if (((((t4535_p = AnimationReader.number(value)) != null) && (t4535_p! >= 0.0)) && (t4535_p! == t4535_p!.floorToDouble())) && (t4535_p! <= 2147483647.0)) {
				return AnimationNumber(t4535_p!);
			}
			this.report(5, node, "${AnimationReader.describe(value)} is not a caret: write the number of characters before it, such as 4, or none", null, false);
			return null;
		} else {
			return this.readDash(node);
		}
	}

	double? readBarValue(AnimationReaderNode node) {
		if (this._scope.values.length == 0) {
			this.report(4, node, "value grows the bars of an XY chart, and the ${this._scope.typeName} has none: write show or highlight", null, false);
			return null;
		}
		double? t4536_p;
		if (((t4536_p = AnimationReader.number(node.value)) != null) && t4536_p!.isFinite) {
			return t4536_p!;
		}
		this.report(5, node, "${AnimationReader.describe(node.value)} is not a bar's value: write a number, such as 75", null, false);
		return null;
	}

	double? readSweepDate(AnimationReaderNode node) {
		AnimationPlan? plan = null;
		if ((plan = this._scope.plan) == null) {
			this.report(4, node, "sweep moves the playhead of a gantt chart, and the ${this._scope.typeName} has none: write show or highlight", null, false);
			return null;
		}
		String? scalar = AnimationReader.scalar(node.value);
		String? text = null;
		if (((text = (scalar == null) ? null : StringTrim.trimString(scalar!)) != null) && (text!.length > 0)) {
			if (text! == "end") {
				return plan!.end;
			}
			if (text! == "start") {
				return plan!.start;
			}
			double? t4540_p;
			if ((t4540_p = plan!.parse(text!)) != null) {
				return t4540_p!;
			}
			List<ScopeElement> found = <ScopeElement>[];
			List<(double, double)?> span = List<(double, double)?>.filled(1, null);
			ScopeElement t4541_p;
			if (((this._scope.resolve(text!, found, List<String?>.filled(1, null), null) == null) && ((found != null) && ((found.length == 1) && ((identical(t4541_p = found[0], t4541_p)) || true)))) && (dictionaryTryGetValue<String, (double, double)>(plan!.tasks, t4541_p.element.id, span, (0.0, 0.0)))) {
				return span[0]!.$2;
			}
		}
		this.report(5, node, "${AnimationReader.describe(node.value)} is no date or task of the ${this._scope.typeName}: write end, a date such as ${plan!.format(plan!.start)}, or a task's id or name, whose end the playhead moves to", null, false);
		return null;
	}

	ScopeElement? readColumn(AnimationReaderNode node) {
		AnimationBoard? board = null;
		if ((board = this._scope.board) == null) {
			this.report(4, node, "move moves the cards of a kanban board, and the ${this._scope.typeName} has none: write show or highlight", null, false);
			return null;
		}
		List<ScopeElement> found = <ScopeElement>[];
		String? scalar = AnimationReader.scalar(node.value);
		String? text = null;
		ScopeElement t4545_p;
		if (((((text = (scalar == null) ? null : StringTrim.trimString(scalar!)) != null) && (text!.length > 0)) && (this._scope.resolve(text!, found, List<String?>.filled(1, null), null) == null)) && ((found != null) && ((found.length == 1) && ((identical(t4545_p = found[0], t4545_p)) || true)))) {
			List<ScopeElement> t4546_l = board!.columns;
			int t4547_n = t4546_l.length;
			for (int t4548_i = 0; t4548_i < t4547_n; t4548_i++) {
				ScopeElement known = t4546_l[t4548_i];
				{
					if (known == t4545_p) {
						return t4545_p;
					}
				}
			}
		}
		List<String> labels = <String>[];
		List<ScopeElement> t4549_l = board!.columns;
		int t4550_n = t4549_l.length;
		for (int t4551_i = 0; t4551_i < t4550_n; t4551_i++) {
			ScopeElement known = t4549_l[t4551_i];
			{
				labels.add(known.label);
			}
		}
		String names = StringJoin.joinStringIEnumerable(", ", labels);
		this.report(1, node, "${AnimationReader.describe(node.value)} names no column of the ${this._scope.typeName}: write the id or the label of one of its columns, ${names}", Suggestions.closest(AnimationReader.scalar(node.value) ?? "", labels), false);
		return null;
	}

	static bool isNone(MermaidValue value) {
		return (value.kind == 3) && (value.string == "none");
	}

	int? readRole(AnimationReaderNode node, String what) {
		String? text = null;
		int t4553_p = 0;
		if (((text = AnimationReader.scalar(node.value)) != null) && ((t4553_p = ArrayIndexOf.indexOfStringArrayString(AnimationReader.RoleNames, text!)) >= 0)) {
			return t4553_p;
		}
		String? written = null;
		this.report(5, node, "${AnimationReader.describe(node.value)} is not a role of ${what}: write ok, fail, warn or info", ((written = AnimationReader.scalar(node.value)) != null) ? Suggestions.closest(written!, AnimationReader.RoleNames.cast<String>()) : null, false);
		return null;
	}

	AnimationValue? readBadge(AnimationReaderNode node) {
		String Form = "write a short text, { text: timeout, as: fail } with as ok, fail, warn or info, or none";
		MermaidValue value = node.value;
		if (AnimationReader.isNone(value)) {
			return AnimationNone.instance;
		}
		String? plain = null;
		if (((plain = AnimationReader.scalar(value)) != null) && (plain!.length > 0)) {
			return AnimationBadge(plain!, null);
		}
		if (value.kind != 5) {
			this.report(5, node, "${AnimationReader.describe(value)} is not a badge: write a short text, { text: timeout, as: fail } with as ok, fail, warn or info, or none", null, false);
			return null;
		}
		String? text = null;
		int? role = null;
		List<(String, AnimationReaderNode)> t4557_l = this.entries(node);
		int t4558_n = t4557_l.length;
		for (int t4559_i = 0; t4559_i < t4558_n; t4559_i++) {
			(String, AnimationReaderNode) t4560_e = t4557_l[t4559_i];
			String key = t4560_e.$1;
			AnimationReaderNode child = t4560_e.$2;
			{
				String t4561_s = key!;
				if (t4561_s == "text") {
					String? written = null;
					if (!(((written = AnimationReader.scalar(child.value)) != null) && (written!.length > 0))) {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a badge's text: write a short text, such as timeout", null, false);
						return null;
					}
					text = written!;
				} else if (t4561_s == "as") {
					int? t4564_p;
					if ((t4564_p = this.readRole(child, "the badge")) == null) {
						return null;
					}
					role = t4564_p!;
				} else {
					this.report(5, child, "'${key!}' is not a key of a badge: write a short text, { text: timeout, as: fail } with as ok, fail, warn or info, or none", Suggestions.closest(key!, AnimationReader.BadgeKeys.cast<String>()), true);
					return null;
				}
			}
		}
		if (text == null) {
			this.report(5, node, "the badge has no text: write a short text, { text: timeout, as: fail } with as ok, fail, warn or info, or none", null, false);
			return null;
		}
		return AnimationBadge(text!, role);
	}

	AnimationValue? readFocus(AnimationReaderNode node) {
		String? t4565_s = AnimationReader.scalar(node.value);
		if (t4565_s == "on") {
			return AnimationFocus.on;
		} else if (t4565_s == "close") {
			return AnimationFocus.closeIn;
		} else if (t4565_s == "none") {
			return AnimationNone.instance;
		} else if (true) {
			this.report(5, node, "${AnimationReader.describe(node.value)} is not a focus: write on, close to move the view in too, or none", (t4565_s == null) ? null : Suggestions.closest(t4565_s!, AnimationReader.FocusValues.cast<String>()), false);
			return null;
		}
	}

	AnimationValue? readNote(int property, AnimationReaderNode node) {
		(String, String, List<String?>) t4566_t = (property == 13) ? ("callout", "text", AnimationReader.BadgeKeys) : ((property == 14) ? ("group", "label", AnimationReader.GroupKeys) : ((property == 19) ? ("note", "text", AnimationReader.BadgeKeys) : ("because", "text", AnimationReader.BadgeKeys)));
		String? name = t4566_t.$1;
		String? textKey = t4566_t.$2;
		List<String?>? keys = t4566_t.$3;
		String form = (property == 13) ? "write a short text, { text: pool exhausted, as: fail } with as ok, fail, warn or info, or none" : ((property == 14) ? "write a label, { label: Payments, as: info } with as ok, fail, warn or info, or none" : ((property == 19) ? "write a short text, { text: 38 ms, as: warn } with as ok, fail, warn or info, or none" : "write a reason, { text: table locks, as: warn } with as ok, fail, warn or info, or none"));
		MermaidValue value = node.value;
		if (AnimationReader.isNone(value)) {
			return AnimationNone.instance;
		}
		String? plain = null;
		if (((plain = AnimationReader.scalar(value)) != null) && (plain!.length > 0)) {
			return AnimationNote(plain!, null);
		}
		if (value.kind != 5) {
			this.report(5, node, "${AnimationReader.describe(value)} is not a ${name!}: ${form}", null, false);
			return null;
		}
		String? text = null;
		int? role = null;
		List<(String, AnimationReaderNode)> t4569_l = this.entries(node);
		int t4570_n = t4569_l.length;
		for (int t4571_i = 0; t4571_i < t4570_n; t4571_i++) {
			(String, AnimationReaderNode) t4572_e = t4569_l[t4571_i];
			String key = t4572_e.$1;
			AnimationReaderNode child = t4572_e.$2;
			{
				if (key! == textKey!) {
					String? written = null;
					if ((written = AnimationReader.scalar(child.value)) == null) {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not the ${textKey!} of a ${name!}: ${form}", null, false);
						return null;
					}
					text = written!;
				} else if (key! == "as") {
					int? t4574_p;
					if ((t4574_p = this.readRole(child, "the ${name!}")) == null) {
						return null;
					}
					role = t4574_p!;
				} else {
					this.report(5, child, "'${key!}' is not a key of a ${name!}: ${form}", Suggestions.closest(key!, keys!.cast<String>()), true);
					return null;
				}
			}
		}
		if (((property == 13) || (property == 19)) && CharIsWhiteSpace.isNullOrWhiteSpace(text)) {
			this.report(5, node, "the ${name!} has no text: ${form}", null, false);
			return null;
		}
		return AnimationNote(text ?? "", role);
	}

	AnimationValue? readCount(AnimationReaderNode node) {
		String Form = "write a number, { value: 1200, unit: ms, as: warn } with as ok, fail, warn or info, or none";
		MermaidValue value = node.value;
		if (AnimationReader.isNone(value)) {
			return AnimationNone.instance;
		}
		if (value.kind == 2) {
			double? t4575_p;
			return ((t4575_p = this.countNumber(node)) != null) ? (AnimationCount(t4575_p!, "", null)) : null;
		}
		if (value.kind != 5) {
			this.report(5, node, "${AnimationReader.describe(value)} is not a count: write a number, { value: 1200, unit: ms, as: warn } with as ok, fail, warn or info, or none", null, false);
			return null;
		}
		double? number = null;
		String unit = "";
		int? role = null;
		List<(String, AnimationReaderNode)> t4576_l = this.entries(node);
		int t4577_n = t4576_l.length;
		for (int t4578_i = 0; t4578_i < t4577_n; t4578_i++) {
			(String, AnimationReaderNode) t4579_e = t4576_l[t4578_i];
			String key = t4579_e.$1;
			AnimationReaderNode child = t4579_e.$2;
			{
				String t4580_s = key!;
				if (t4580_s == "value") {
					double? t4581_p;
					if ((t4581_p = this.countNumber(child)) == null) {
						return null;
					}
					number = t4581_p!;
				} else if (t4580_s == "unit") {
					String? written = null;
					if ((written = AnimationReader.scalar(child.value)) == null) {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a unit: write the text after the number, such as ms", null, false);
						return null;
					}
					unit = written!;
				} else if (t4580_s == "as") {
					int? t4583_p;
					if ((t4583_p = this.readRole(child, "the count")) == null) {
						return null;
					}
					role = t4583_p!;
				} else {
					this.report(5, child, "'${key!}' is not a key of a count: write a number, { value: 1200, unit: ms, as: warn } with as ok, fail, warn or info, or none", Suggestions.closest(key!, AnimationReader.CountKeys.cast<String>()), true);
					return null;
				}
			}
		}
		if (number == null) {
			this.report(5, node, "the count has no value: write a number, { value: 1200, unit: ms, as: warn } with as ok, fail, warn or info, or none", null, false);
			return null;
		}
		return AnimationCount(number!, unit, role);
	}

	double? countNumber(AnimationReaderNode node) {
		double? t4584_p;
		if (((t4584_p = AnimationReader.number(node.value)) != null) && (t4584_p!.abs() <= 1000000000000000.0)) {
			return t4584_p!;
		}
		this.report(5, node, "${AnimationReader.describe(node.value)} is not a count: write a number between -1e15 and 1e15, such as 1200", null, false);
		return null;
	}

	AnimationValue? readMeter(AnimationReaderNode node) {
		String form = "write the filled slots and the slots, such as 6/8, with 1 to 64 slots, or none";
		MermaidValue value = node.value;
		if (AnimationReader.isNone(value)) {
			return AnimationNone.instance;
		}
		Int32List filled = Int32List(1);
		Int32List slots = Int32List(1);
		String? text = null;
		int t4586_p = 0;
		if (((((text = AnimationReader.scalar(value)) != null) && AnimationGrammar.tryMeter(text!, filled, slots)) && (((t4586_p = slots[0]) >= 1) && (t4586_p <= 64))) && (filled[0] <= slots[0])) {
			return AnimationMeter(filled[0], slots[0]);
		}
		this.report(5, node, "${AnimationReader.describe(value)} is not a meter: ${form}", null, false);
		return null;
	}

	String? readColor(AnimationReaderNode node) {
		List<String?> color = List<String?>.filled(1, null);
		if ((node.value.kind == 3) && AnimationGrammar.tryColor(node.value.string, color)) {
			return color[0]!;
		}
		this.report(5, node, "${AnimationReader.describe(node.value)} is not a colour STM reads: write #rrggbb, rgb(), hsl(), a colour name or inherit, and quote a # colour", null, false);
		return null;
	}

	AnimationDash? readDash(AnimationReaderNode node) {
		String Form = "write { pattern: [9, 5], offset: 0 } with lengths of 0 or more in diagram units";
		if (node.value.kind != 5) {
			this.report(5, node, "${AnimationReader.describe(node.value)} is not a dash: write { pattern: [9, 5], offset: 0 } with lengths of 0 or more in diagram units", null, false);
			return null;
		}
		List<double>? pattern = null;
		double offset = 0.0;
		bool valid = true;
		List<(String, AnimationReaderNode)> t4587_l = this.entries(node);
		int t4588_n = t4587_l.length;
		for (int t4589_i = 0; t4589_i < t4588_n; t4589_i++) {
			(String, AnimationReaderNode) t4590_e = t4587_l[t4589_i];
			String key = t4590_e.$1;
			AnimationReaderNode child = t4590_e.$2;
			{
				String t4591_s = key!;
				if (t4591_s == "pattern") {
					pattern = <double>[];
					if ((child.value.kind == 4) && (child.value.items.length > 0)) {
						List<MermaidValue> t4592_l = child.value.items;
						int t4593_n = t4592_l.length;
						for (int t4594_i = 0; t4594_i < t4593_n; t4594_i++) {
							MermaidValue item = t4592_l[t4594_i];
							{
								double? t4595_p;
								if (((t4595_p = AnimationReader.number(item)) != null) && (t4595_p! >= 0.0)) {
									pattern!.add(t4595_p!);
								} else {
									valid = false;
								}
							}
						}
					} else {
						valid = false;
					}
					if (!valid) {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a dash pattern: write { pattern: [9, 5], offset: 0 } with lengths of 0 or more in diagram units", null, false);
						return null;
					}
				} else if (t4591_s == "offset") {
					double? t4596_p;
					if ((t4596_p = AnimationReader.number(child.value)) != null) {
						offset = t4596_p!;
					} else {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a dash offset: write a number of diagram units", null, false);
						return null;
					}
				} else {
					this.report(5, child, "'${key!}' is not a key of a dash: write { pattern: [9, 5], offset: 0 } with lengths of 0 or more in diagram units", Suggestions.closest(key!, AnimationReader.DashKeys.cast<String>()), true);
					return null;
				}
			}
		}
		if (pattern == null) {
			this.report(5, node, "the dash has no pattern: write { pattern: [9, 5], offset: 0 } with lengths of 0 or more in diagram units", null, false);
			return null;
		}
		return AnimationDash(pattern!, offset);
	}

	void readTravel(AnimationReaderTrackDraft draft, AnimationReaderNode node) {
		if (node.value.kind != 5) {
			this.report(5, node, "write travel: { begin: 0s, dur: 1s, dot: true }, with dot, highlight or both", null, false);
			draft.failed = true;
			return;
		}
		AnimationReaderNode? begin = null;
		AnimationReaderNode? dur = null;
		AnimationEase ease = AnimationEase.linear;
		AnimationDot? dot = null;
		AnimationReaderHighlightDraft? highlight = null;
		AnimationToken? token = null;
		AnimationToken? becomes = null;
		int ends = 0;
		int? stream = null;
		int? link = null;
		bool drawingDropped = false;
		List<(String, AnimationReaderNode)> t4597_l = this.entries(node);
		int t4598_n = t4597_l.length;
		for (int t4599_i = 0; t4599_i < t4598_n; t4599_i++) {
			(String, AnimationReaderNode) t4600_e = t4597_l[t4599_i];
			String key = t4600_e.$1;
			AnimationReaderNode child = t4600_e.$2;
			{
				String t4601_s = key!;
				if (t4601_s == "begin") {
					begin = child;
				} else if (t4601_s == "dur") {
					dur = child;
				} else if (t4601_s == "ease") {
					ease = this.readEase(child) ?? AnimationEase.linear;
				} else if (t4601_s == "dot") {
					dot = this.readDot(child);
					drawingDropped |= dot == null;
				} else if (t4601_s == "highlight") {
					highlight = this.readHighlightAnimationReaderNode(child);
					drawingDropped |= highlight == null;
				} else if (t4601_s == "token") {
					token = this.readToken(child, "token");
					drawingDropped |= token == null;
				} else if (t4601_s == "becomes") {
					becomes = this.readToken(child, "becomes");
				} else if (t4601_s == "ends") {
					ends = this.readEnds(child);
				} else if (t4601_s == "stream") {
					stream = this.readRate(child);
					drawingDropped |= stream == null;
				} else if ((t4601_s == "draw") || (t4601_s == "erase")) {
					if (child.value.kind == 1) {
						if (child.value.boolean_ && (link != null)) {
							this.report(5, child, "a travel draws its link or erases it, not both: remove draw or erase", null, true);
						} else if (child.value.boolean_) {
							link = (key! == "draw") ? 0 : 1;
						}
					} else {
						this.report(5, child, "write ${key!}: true or ${key!}: false", null, false);
						drawingDropped = true;
					}
				} else {
					this.report(5, child, "'${key!}' is not a key of travel: write ${StringJoin.joinStringStringArray(", ", AnimationReader.TravelKeys.sublist(0, AnimationReader.TravelKeys.length - 1))} and ${AnimationReader.TravelKeys[AnimationReader.TravelKeys.length - 1]!}", Suggestions.closest(key!, AnimationReader.TravelKeys.cast<String>()), true);
				}
			}
		}
		AnimationTime? beginTime = null;
		TimeSpan? duration = null;
		AnimationReaderNode? t4602_p;
		if ((t4602_p = begin) != null) {
			beginTime = this.readTime(t4602_p!);
		} else {
			this.report(5, node, "the travel has no begin: write begin: and a time such as 0s", null, false);
		}
		AnimationReaderNode? t4603_p;
		if ((t4603_p = dur) != null) {
			duration = this.readDuration(t4603_p!);
		} else {
			this.report(5, node, "the travel has no dur: write dur: and a duration such as 1s", null, false);
		}
		bool draws = (((((dot != null) || (highlight != null)) || (token != null)) || (becomes != null)) || (stream != null)) || (link != null);
		if ((!draws) && (!drawingDropped)) {
			this.report(5, node, "the travel draws nothing: write dot: true, highlight: true, token, stream or draw", null, false);
		}
		AnimationTime? t4604_p;
		TimeSpan? t4605_p = null;
		if ((((t4604_p = beginTime) == null) || ((t4605_p = duration) == null)) || (!draws)) {
			draft.failed = true;
			return;
		}
		AnimationReaderTravelDraft travel = AnimationReaderTravelDraft(AnimationReaderTimeRef.ofAnimationTimeAnimationReaderNode(t4604_p!, begin!), t4605_p!, ease, dot, highlight);
		travel.token = token;
		travel.becomes = becomes;
		travel.ends = ends;
		travel.stream = stream;
		travel.link = link;
		draft.travel = travel;
	}

	AnimationToken? readToken(AnimationReaderNode node, String name) {
		String? text = null;
		if (((text = AnimationReader.scalar(node.value)) != null) && (text!.length > 0)) {
			return AnimationToken(text!, null);
		}
		if (node.value.kind != 5) {
			this.report(5, node, "${AnimationReader.describe(node.value)} is not a ${name}: write its text, such as \"GET /orders\", or { text: rejected, as: fail }", null, false);
			return null;
		}
		String label = "";
		int? role = null;
		List<(String, AnimationReaderNode)> t4608_l = this.entries(node);
		int t4609_n = t4608_l.length;
		for (int t4610_i = 0; t4610_i < t4609_n; t4610_i++) {
			(String, AnimationReaderNode) t4611_e = t4608_l[t4610_i];
			String key = t4611_e.$1;
			AnimationReaderNode child = t4611_e.$2;
			{
				String t4612_s = key!;
				if (t4612_s == "text") {
					String? written = null;
					if ((written = AnimationReader.scalar(child.value)) != null) {
						label = written!;
					} else {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a ${name}'s text: write a short text, such as \"GET /orders\"", null, false);
					}
				} else if (t4612_s == "as") {
					role = this.readRole(child, "the ${name}");
				} else {
					this.report(5, child, "'${key!}' is not a key of a ${name}: write text and as", Suggestions.closest(key!, AnimationReader.BadgeKeys.cast<String>()), true);
				}
			}
		}
		return AnimationToken(label, role);
	}

	int readEnds(AnimationReaderNode node) {
		String? t4614_s = AnimationReader.scalar(node.value);
		if (t4614_s == "arrives") {
			return 0;
		} else if (t4614_s == "lost") {
			return 1;
		} else if (t4614_s == "stall") {
			return 2;
		} else if (true) {
			this.report(5, node, "${AnimationReader.describe(node.value)} is not an end of a travel: write arrives, lost or stall", (t4614_s == null) ? null : Suggestions.closest(t4614_s!, AnimationReader.EndNames.cast<String>()), false);
			return 0;
		}
	}

	int? readRate(AnimationReaderNode node) {
		String? text = null;
		int t4616_p = 0;
		if (((text = AnimationReader.scalar(node.value)) != null) && ((t4616_p = ArrayIndexOf.indexOfStringArrayString(AnimationReader.RateNames, text!)) >= 0)) {
			return t4616_p;
		}
		String? written = null;
		this.report(5, node, "${AnimationReader.describe(node.value)} is not a rate of a stream: write trickle, steady or busy", ((written = AnimationReader.scalar(node.value)) != null) ? Suggestions.closest(written!, AnimationReader.RateNames.cast<String>()) : null, false);
		return null;
	}

	AnimationDot? readDot(AnimationReaderNode node) {
		if ((node.value.kind == 1) && node.value.boolean_) {
			return AnimationDot.default_;
		}
		if (node.value.kind != 5) {
			this.report(5, node, "${AnimationReader.describe(node.value)} is not a dot: write dot: true, or { r: 5, fill: \"#d33\" }", null, false);
			return null;
		}
		double radius = AnimationDot.default_.radius;
		String? fill = null;
		List<(String, AnimationReaderNode)> t4618_l = this.entries(node);
		int t4619_n = t4618_l.length;
		for (int t4620_i = 0; t4620_i < t4619_n; t4620_i++) {
			(String, AnimationReaderNode) t4621_e = t4618_l[t4620_i];
			String key = t4621_e.$1;
			AnimationReaderNode child = t4621_e.$2;
			{
				String t4622_s = key!;
				if (t4622_s == "r") {
					double? t4623_p;
					if (((t4623_p = AnimationReader.number(child.value)) != null) && (t4623_p! > 0.0)) {
						radius = t4623_p!;
					} else {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a radius: write a number of diagram units more than 0, such as 4", null, false);
					}
				} else if (t4622_s == "fill") {
					String? color = null;
					fill = (((color = this.readColor(child)) != null) && (color! != "inherit")) ? color! : null;
				} else {
					this.report(5, child, "'${key!}' is not a key of a dot: write r and fill", Suggestions.closest(key!, AnimationReader.DotKeys.cast<String>()), true);
				}
			}
		}
		return AnimationDot(radius, fill);
	}

	AnimationReaderHighlightDraft? readHighlightAnimationReaderNode(AnimationReaderNode node) {
		if ((node.value.kind == 1) && node.value.boolean_) {
			return AnimationReaderHighlightDraft(4.0, 0.6, null);
		}
		if (node.value.kind != 5) {
			this.report(5, node, "${AnimationReader.describe(node.value)} is not a highlight: write highlight: true, or { width: 4, opacity: 0.6, until: 2s }", null, false);
			return null;
		}
		double width = 4.0;
		double opacity = 0.6;
		AnimationReaderTimeRef? until = null;
		List<(String, AnimationReaderNode)> t4625_l = this.entries(node);
		int t4626_n = t4625_l.length;
		for (int t4627_i = 0; t4627_i < t4626_n; t4627_i++) {
			(String, AnimationReaderNode) t4628_e = t4625_l[t4627_i];
			String key = t4628_e.$1;
			AnimationReaderNode child = t4628_e.$2;
			{
				String t4629_s = key!;
				if (t4629_s == "width") {
					double? t4630_p;
					if (((t4630_p = AnimationReader.number(child.value)) != null) && (t4630_p! > 0.0)) {
						width = t4630_p!;
					} else {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a width: write a number of diagram units more than 0, such as 4", null, false);
					}
				} else if (t4629_s == "opacity") {
					double? t4631_p;
					if ((((t4631_p = AnimationReader.number(child.value)) != null) && (t4631_p! >= 0.0)) && (t4631_p! <= 1.0)) {
						opacity = t4631_p!;
					} else {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not an opacity: write a number from 0 to 1", null, false);
					}
				} else if (t4629_s == "until") {
					AnimationTime? t4632_p;
					if ((t4632_p = this.readTime(child)) != null) {
						until = AnimationReaderTimeRef.ofAnimationTimeAnimationReaderNode(t4632_p!, child);
					}
				} else {
					this.report(5, child, "'${key!}' is not a key of a highlight: write width, opacity and until", Suggestions.closest(key!, AnimationReader.HighlightKeys.cast<String>()), true);
				}
			}
		}
		return AnimationReaderHighlightDraft(width, opacity, until);
	}

	AnimationReaderTrackDraft? lookup(String name, AnimationReaderNode at, List<bool> reported) {
		reported[0] = false;
		List<AnimationReaderTrackDraft?> byId = List<AnimationReaderTrackDraft?>.filled(1, null);
		if (dictionaryTryGetValue<String, AnimationReaderTrackDraft>(this._ids, name, byId, null)) {
			return byId[0]!;
		}
		reported[0] = true;
		List<List<AnimationReaderTrackDraft>?> same = List<List<AnimationReaderTrackDraft>?>.filled(1, null);
		if (dictionaryTryGetValue<String, List<AnimationReaderTrackDraft>>(this._byTarget, name, same, null)) {
			if ((same[0]!.length == 1) && (same[0]![0].id == null)) {
				reported[0] = false;
				return same[0]![0];
			}
			if (same[0]!.length == 1) {
				this.report(2, at, "the track on '${name}' has the id '${same[0]![0].id ?? ""}': write ${same[0]![0].id ?? ""}.begin or ${same[0]![0].id ?? ""}.end", same[0]![0].id, false);
			} else {
				this.report(2, at, "${same[0]!.length} tracks have the target '${name}': give the one you mean an id, and write that id before .begin or .end", null, false);
			}
			return null;
		}
		List<String> names = List.of(<String>[...(this._ids.keys)]);
		for (final MapEntry(key: target, value: tracks) in this._byTarget.entries) {
			{
				if ((tracks.length == 1) && (tracks[0].id == null)) {
					names.add(target);
				}
			}
		}
		this.report(2, at, "'${name}' names no track: write the id of a track, or the target of the only track on it, before .begin or .end", Suggestions.closest(name, names), false);
		return null;
	}

	void resolveTimes() {
		List<AnimationReaderTrackDraft> t4634_l = this._tracks;
		int t4635_n = t4634_l.length;
		for (int t4636_i = 0; t4636_i < t4635_n; t4636_i++) {
			AnimationReaderTrackDraft draft = t4634_l[t4636_i];
			{
				if (draft.failed) {
					continue;
				}
				List<AnimationReaderTimeRef> t4637_l = draft.times();
				int t4638_n = t4637_l.length;
				for (int t4639_i = 0; t4639_i < t4638_n; t4639_i++) {
					AnimationReaderTimeRef time = t4637_l[t4639_i];
					{
						String? name = null;
						if ((name = time.time.track) == null) {
							continue;
						}
						AnimationReaderTrackDraft? track = null;
						if ((track = this.lookup(name!, time.node, List<bool>.filled(1, false))) != null) {
							draft.dependencies.add((track!, time));
						} else {
							draft.failed = true;
							break;
						}
					}
				}
			}
		}
		bool progress;
		do {
			this._checkpoint.check(0, 0);
			progress = false;
			List<AnimationReaderTrackDraft> t4642_l = this._tracks;
			int t4643_n = t4642_l.length;
			for (int t4644_i = 0; t4644_i < t4643_n; t4644_i++) {
				AnimationReaderTrackDraft draft = t4642_l[t4644_i];
				{
					if (draft.failed || draft.resolved) {
						continue;
					}
					if (draft.dependencies.any(((AnimationReaderTrackDraft, AnimationReaderTimeRef) d) => d.$1.failed)) {
						draft.failed = true;
						progress = true;
					} else if (draft.dependencies.every(((AnimationReaderTrackDraft, AnimationReaderTimeRef) d) => d.$1.resolved)) {
						this.resolve(draft);
						progress = true;
					}
				}
			}
		} while (progress);
		List<AnimationReaderTrackDraft> pending = <AnimationReaderTrackDraft>[];
		List<AnimationReaderTrackDraft> t4645_l = this._tracks;
		int t4646_n = t4645_l.length;
		for (int t4647_i = 0; t4647_i < t4646_n; t4647_i++) {
			AnimationReaderTrackDraft draft = t4645_l[t4647_i];
			{
				if ((!draft.failed) && (!draft.resolved)) {
					pending.add(draft);
				}
			}
		}
		List<AnimationReaderTrackDraft> t4648_l = pending;
		int t4649_n = t4648_l.length;
		for (int t4650_i = 0; t4650_i < t4649_n; t4650_i++) {
			AnimationReaderTrackDraft draft = t4648_l[t4650_i];
			{
				this._checkpoint.check(0, 0);
				List<(AnimationReaderTrackDraft, AnimationReaderTimeRef)> t4651_l = draft.dependencies;
				int t4652_n = t4651_l.length;
				for (int t4653_i = 0; t4653_i < t4652_n; t4653_i++) {
					(AnimationReaderTrackDraft, AnimationReaderTimeRef) t4654_e = t4651_l[t4653_i];
					AnimationReaderTrackDraft track = t4654_e.$1;
					AnimationReaderTimeRef time = t4654_e.$2;
					{
						if ((!pending.contains(track!)) || (!AnimationReader.reaches(track!, draft, pending))) {
							continue;
						}
						List<String> members = <String>[];
						List<AnimationReaderTrackDraft> t4655_l = pending;
						int t4656_n = t4655_l.length;
						for (int t4657_i = 0; t4657_i < t4656_n; t4657_i++) {
							AnimationReaderTrackDraft member = t4655_l[t4657_i];
							{
								if (AnimationReader.reaches(draft, member, pending) && AnimationReader.reaches(member, draft, pending)) {
									members.add(AnimationReader.name(member));
								}
							}
						}
						this.report(3, time.node, "the times of ${StringJoin.joinStringIEnumerable(", ", members)} depend on each other: give one of them an absolute time, such as 1s", null, false);
						break;
					}
				}
			}
		}
		List<AnimationReaderTrackDraft> t4658_l = pending;
		int t4659_n = t4658_l.length;
		for (int t4660_i = 0; t4660_i < t4659_n; t4660_i++) {
			AnimationReaderTrackDraft draft = t4658_l[t4660_i];
			{
				draft.failed = true;
			}
		}
	}

	static bool reaches(AnimationReaderTrackDraft from, AnimationReaderTrackDraft to, List<AnimationReaderTrackDraft> pending) {
		Set<AnimationReaderTrackDraft> seen = <AnimationReaderTrackDraft>{};
		Stack<AnimationReaderTrackDraft> stack_ = Stack<AnimationReaderTrackDraft>();
		stack_.push(from);
		while (stack_.count > 0) {
			List<(AnimationReaderTrackDraft, AnimationReaderTimeRef)> t4661_l = stack_.pop().dependencies;
			int t4662_n = t4661_l.length;
			for (int t4663_i = 0; t4663_i < t4662_n; t4663_i++) {
				(AnimationReaderTrackDraft, AnimationReaderTimeRef) t4664_e = t4661_l[t4663_i];
				AnimationReaderTrackDraft next = t4664_e.$1;
				{
					if (next! == to) {
						return true;
					}
					if (pending.contains(next!) && seen.add(next!)) {
						stack_.push(next!);
					}
				}
			}
		}
		return false;
	}

	TimeSpan? absolute(AnimationReaderTimeRef time) {
		AnimationTime at = time.time;
		if (at.track == null) {
			return at.offset;
		}
		AnimationReaderTrackDraft track = this.lookup(at.track!, time.node, List<bool>.filled(1, false))!;
		return this.sum(at.end ? track.end : track.begin, at.offset, time.node);
	}

	TimeSpan? sum(TimeSpan a, TimeSpan b, AnimationReaderNode at) {
		int ticks = a.ticks + b.ticks;
		if (((a.ticks ^ ticks) & (b.ticks ^ ticks)) < 0) {
			this.report(5, at, "the time is past the longest time STM holds: write a time within the cycle, such as 2s or intro.end + 0.5s", null, false);
			return null;
		}
		return TimeSpan.fromTicks(ticks);
	}

	void resolve(AnimationReaderTrackDraft draft) {
		AnimationReaderTravelDraft? travel = null;
		if ((travel = draft.travel) != null) {
			TimeSpan? t4666_p;
			if ((t4666_p = this.absolute(travel!.begin)) == null) {
				draft.failed = true;
				return;
			}
			if (TimeSpan.lessThan(t4666_p!, TimeSpan.zero)) {
				this.report(5, travel!.begin.node, "the begin is ${AnimationGrammar.seconds(TimeSpan.unaryNegation(t4666_p!))} before the start of the cycle: write a time such as 0.5s or 500ms, or a track's begin or end such as intro.end + 0.2s", null, false);
				draft.failed = true;
				return;
			}
			TimeSpan? t4667_p;
			if ((t4667_p = this.sum(t4666_p!, travel!.duration, travel!.begin.node)) == null) {
				draft.failed = true;
				return;
			}
			draft.begin = t4666_p!;
			draft.end = t4667_p!;
			draft.resolved = true;
			return;
		}
		List<AnimationReaderKeyDraft> t4668_l = draft.keys;
		int t4669_n = t4668_l.length;
		for (int t4670_i = 0; t4670_i < t4669_n; t4670_i++) {
			AnimationReaderKeyDraft key = t4668_l[t4670_i];
			{
				TimeSpan? t4671_p;
				if ((t4671_p = this.absolute(key.at)) == null) {
					key.dropped = true;
					continue;
				}
				key.time = t4671_p!;
				if (TimeSpan.lessThan(key.time, TimeSpan.zero)) {
					this.report(5, key.at.node, "the time is ${AnimationGrammar.seconds(TimeSpan.unaryNegation(key.time))} before the start of the cycle: write a time such as 0.5s or 500ms, or a track's begin or end such as intro.end + 0.2s", null, false);
					key.dropped = true;
				}
			}
		}
		List<AnimationReaderKeyDraft> keys = <AnimationReaderKeyDraft>[];
		List<AnimationReaderKeyDraft> t4672_l = draft.keys;
		int t4673_n = t4672_l.length;
		for (int t4674_i = 0; t4674_i < t4673_n; t4674_i++) {
			AnimationReaderKeyDraft key = t4672_l[t4674_i];
			{
				if (!key.dropped) {
					keys.add(key);
				}
			}
		}
		JsSort.sort<AnimationReaderKeyDraft>(keys, (AnimationReaderKeyDraft a, AnimationReaderKeyDraft b) => a.time.compareTo(b.time).toDouble());
		if (keys.length == 0) {
			draft.failed = true;
			return;
		}
		draft.keys.clear();
		listAddRange(draft.keys, keys);
		draft.begin = keys[0].time;
		draft.end = keys[keys.length - 1].time;
		draft.resolved = true;
	}

	void resolveHighlights() {
		List<AnimationReaderTrackDraft> t4675_l = this._tracks;
		int t4676_n = t4675_l.length;
		for (int t4677_i = 0; t4677_i < t4676_n; t4677_i++) {
			AnimationReaderTrackDraft draft = t4675_l[t4677_i];
			{
				AnimationReaderHighlightDraft? highlight = null;
				if ((!draft.resolved) || ((highlight = (draft.travel == null) ? null : draft.travel!.highlight) == null)) {
					continue;
				}
				highlight!.resolved = draft.end;
				AnimationReaderTimeRef? t4679_p;
				if ((t4679_p = highlight!.until) == null) {
					continue;
				}
				String? name = null;
				if ((name = t4679_p!.time.track) != null) {
					AnimationReaderTrackDraft? track = this.lookup(name!, t4679_p!.node, List<bool>.filled(1, false));
					if ((track == null) || (!track!.resolved)) {
						continue;
					}
				}
				TimeSpan? t4681_p;
				if ((t4681_p = this.absolute(t4679_p!)) == null) {
					continue;
				}
				if (TimeSpan.lessThan(t4681_p!, draft.begin)) {
					this.report(5, t4679_p!.node, "the highlight ends at ${AnimationGrammar.seconds(t4681_p!)}, before the travel begins at ${AnimationGrammar.seconds(draft.begin)}: write a time at or after its begin", null, false);
					continue;
				}
				highlight!.resolved = t4681_p!;
			}
		}
	}

	void readMark(AnimationReaderNode item) {
		if (item.value.kind != 5) {
			this.report(5, item, "a mark is a map with at and an optional label, from and to, such as { at: intro.end, label: Ready }", null, false);
			return;
		}
		AnimationReaderNode? at = null;
		String? label = null;
		String? from = null;
		String? to = null;
		List<(String, AnimationReaderNode)> t4682_l = this.entries(item);
		int t4683_n = t4682_l.length;
		for (int t4684_i = 0; t4684_i < t4683_n; t4684_i++) {
			(String, AnimationReaderNode) t4685_e = t4682_l[t4684_i];
			String key = t4685_e.$1;
			AnimationReaderNode node = t4685_e.$2;
			{
				String t4686_s = key!;
				if (t4686_s == "at") {
					at = node;
				} else if (t4686_s == "label") {
					String? text = null;
					if ((text = AnimationReader.scalar(node.value)) != null) {
						label = text!;
					} else {
						this.report(5, node, "${AnimationReader.describe(node.value)} is not a label: write the step's caption as text", null, false);
					}
				} else if (t4686_s == "from") {
					from = this.readEnd(node);
				} else if (t4686_s == "to") {
					to = this.readEnd(node);
				} else {
					this.report(5, node, "'${key!}' is not a key of a mark: write at, label, from and to", Suggestions.closest(key!, AnimationReader.MarkKeys.cast<String>()), true);
				}
			}
		}
		AnimationReaderNode? t4688_p;
		if ((t4688_p = at) == null) {
			this.report(5, item, "the mark has no at: write at: and the time its step ends, such as 2s or intro.end", null, false);
			return;
		}
		AnimationTime? t4689_p;
		if ((t4689_p = this.readTime(t4688_p!)) == null) {
			return;
		}
		String? name = null;
		AnimationReaderTrackDraft? t4691_p = null;
		if (((name = t4689_p!.track) != null) && (!(((t4691_p = this.lookup(name!, t4688_p!, List<bool>.filled(1, false))) != null) && (t4691_p!.resolved == true)))) {
			return;
		}
		TimeSpan? t4693_p;
		if ((t4693_p = this.absolute(AnimationReaderTimeRef.ofAnimationTimeAnimationReaderNode(t4689_p!, t4688_p!))) == null) {
			return;
		}
		if (TimeSpan.lessThan(t4693_p!, TimeSpan.zero)) {
			this.report(5, t4688_p!, "the time is ${AnimationGrammar.seconds(TimeSpan.unaryNegation(t4693_p!))} before the start of the cycle: write a time such as 0.5s or 500ms, or a track's begin or end such as intro.end + 0.2s", null, false);
			return;
		}
		this._marks.add(AnimationReaderMarkDraft(t4693_p!, label, from, to));
	}

	String? readEnd(AnimationReaderNode node) {
		String? name = null;
		if (!(((name = AnimationReader.scalar(node.value)) != null) && (name!.length > 0))) {
			this.report(1, node, "${AnimationReader.describe(node.value)} names no node of the ${this._scope.typeName}: write the id or the label of a node or participant at an end of the step's edge", null, false);
			return null;
		}
		List<String?> message = List<String?>.filled(1, null);
		List<String?> suggestion = List<String?>.filled(1, null);
		ScopeElement? end = null;
		if ((end = this._scope.end(name!, message, suggestion)) != null) {
			return end!.sourceId;
		}
		this.report(1, node, message[0]!, suggestion[0], false);
		return null;
	}

	void trimOverlaps() {
		Map<(String, int, int), List<AnimationReaderTrackDraft>> groups = <(String, int, int), List<AnimationReaderTrackDraft>>{};
		List<AnimationReaderTrackDraft> t4697_l = this._tracks;
		int t4698_n = t4697_l.length;
		for (int t4699_i = 0; t4699_i < t4698_n; t4699_i++) {
			AnimationReaderTrackDraft draft = t4697_l[t4699_i];
			{
				AnimationReaderTravelDraft? t4700_p = null;
				if (((!draft.plays) || (!draft.resolved)) || (((((((t4700_p = draft.travel) != null) && (t4700_p!.dot == null)) && (t4700_p!.token == null)) && (t4700_p!.becomes == null)) && (t4700_p!.stream == null)) && (t4700_p!.link == null))) {
					continue;
				}
				AnimationReaderTravelDraft? t4706_s;
				String key_1 = draft.target!;
				int key_2 = draft.property;
				int key_3 = (((t4706_s = draft.travel) != null) && (t4706_s!.stream != null)) ? 1 : (((t4706_s != null) && (t4706_s!.link != null)) ? 2 : 0);
				List<List<AnimationReaderTrackDraft>?> group = List<List<AnimationReaderTrackDraft>?>.filled(1, null);
				if (!(dictionaryTryGetValue<(String, int, int), List<AnimationReaderTrackDraft>>(groups, (key_1, key_2, key_3), group, null))) {
					groups[(key_1, key_2, key_3)] = group[0] = <AnimationReaderTrackDraft>[];
				}
				group[0]!.add(draft);
			}
		}
		for (final List<AnimationReaderTrackDraft> group in groups.values) {
			{
				if (group.length < 2) {
					continue;
				}
				List<AnimationReaderTrackDraft> ordered = List.of(group);
				JsSort.sort<AnimationReaderTrackDraft>(ordered, (AnimationReaderTrackDraft a, AnimationReaderTrackDraft b) => a.begin.compareTo(b.begin).toDouble());
				for (int i = 0; (i + 1) < ordered.length; i++) {
					AnimationReaderTrackDraft earlier = ordered[i];
					AnimationReaderTrackDraft later = ordered[i + 1];
					if (TimeSpan.greaterThanOrEqual(later.begin, earlier.end) && (!((later.begin == earlier.begin) && (earlier.begin == earlier.end)))) {
						continue;
					}
					this.report(7, earlier.propertyNode!, "${AnimationReader.name(earlier)} and ${AnimationReader.name(later)} both animate ${AnimationReader.PropertyNames[earlier.property]!} of '${earlier.target ?? ""}' at ${AnimationGrammar.seconds(later.begin)}, so ${AnimationReader.name(earlier)} stops there: end it before ${AnimationGrammar.seconds(later.begin)}, or begin ${AnimationReader.name(later)} after ${AnimationGrammar.seconds(earlier.end)}", null, true);
					AnimationReader.trim(earlier, later.begin);
				}
			}
		}
	}

	static void trim(AnimationReaderTrackDraft draft, TimeSpan at) {
		AnimationReaderTravelDraft? travel = null;
		if ((travel = draft.travel) != null) {
			if (TimeSpan.lessThanOrEqual(at, draft.begin)) {
				draft.plays = false;
				return;
			}
			AnimationReaderTravelDraft cut = travel!.copy();
			cut.duration = TimeSpan.subtraction(at, draft.begin);
			draft.travel = cut;
			AnimationReaderHighlightDraft? highlight = null;
			if (((highlight = travel!.highlight) != null) && TimeSpan.greaterThan(highlight!.resolved, at)) {
				highlight!.resolved = at;
			}
			draft.end = at;
			return;
		}
		ListMembers.removeAll<AnimationReaderKeyDraft>(draft.keys, (AnimationReaderKeyDraft k) => TimeSpan.greaterThanOrEqual(k.time, at));
		if (draft.keys.length == 0) {
			draft.plays = false;
			return;
		}
		draft.end = draft.keys[draft.keys.length - 1].time;
	}

	DiagramAnimation build(AnimationReaderNode? root) {
		List<AnimationTrack> tracks = <AnimationTrack>[];
		TimeSpan end = TimeSpan.zero;
		List<AnimationReaderTrackDraft> t4711_l = this._tracks;
		int t4712_n = t4711_l.length;
		for (int t4713_i = 0; t4713_i < t4712_n; t4713_i++) {
			AnimationReaderTrackDraft draft = t4711_l[t4713_i];
			{
				if ((!draft.plays) || (!draft.resolved)) {
					continue;
				}
				AnimationTrack track = AnimationReader.toTrack(draft);
				tracks.add(track);
				end = AnimationReader.max(end, track.end);
				AnimationHighlight? highlight = null;
				if ((highlight = (track.travel == null) ? null : track.travel!.highlight) != null) {
					end = AnimationReader.max(end, highlight!.until);
				}
			}
		}
		List<AnimationReaderMarkDraft> marks = List.of(this._marks);
		JsSort.sort<AnimationReaderMarkDraft>(marks, (AnimationReaderMarkDraft a, AnimationReaderMarkDraft b) => a.at.compareTo(b.at).toDouble());
		TimeSpan duration = AnimationReader.max(AnimationReader.max(this._duration ?? TimeSpan.zero, end), (marks.length > 0) ? marks[marks.length - 1].at : TimeSpan.zero);
		if (TimeSpan.greaterThan(duration, this._limits.maxAnimationDuration)) {
			return this.exceeded(root ?? (AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(MermaidValue.null_, YamlSpan(), "", YamlSpan())), "the animation lasts ${AnimationGrammar.seconds(duration)}, longer than ResourceLimits.MaxAnimationDuration, ${AnimationGrammar.seconds(this._limits.maxAnimationDuration)}: shorten it, or raise the limit");
		}
		List<AnimationStep> steps = <AnimationStep>[];
		TimeSpan previous = TimeSpan.zero;
		List<AnimationReaderMarkDraft> t4715_l = marks;
		int t4716_n = t4715_l.length;
		for (int t4717_i = 0; t4717_i < t4716_n; t4717_i++) {
			AnimationReaderMarkDraft mark = t4715_l[t4717_i];
			{
				if (TimeSpan.lessThanOrEqual(mark.at, previous)) {
					continue;
				}
				steps.add(AnimationStep(previous, mark.at, mark.label ?? AnimationReader.stepLabel(steps.length + 1), mark.from, mark.to));
				previous = mark.at;
			}
		}
		if (TimeSpan.greaterThan(duration, previous) || ((steps.length == 0) && (tracks.length > 0))) {
			steps.add(AnimationStep(previous, duration, AnimationReader.stepLabel(steps.length + 1), null, null));
		}
		DiagramAnimation t4718_new = DiagramAnimation();
		t4718_new.duration = duration;
		t4718_new.loop = this._loop;
		t4718_new.hold = this.hold;
		t4718_new.intro = this.introList(steps);
		t4718_new.tracks = tracks;
		t4718_new.steps = steps;
		t4718_new.problems = <AnimationProblem>[...AnimationReader.byPosition(this._problems)];
		return t4718_new;
	}

	static List<AnimationProblem> byPosition(List<AnimationProblem> problems) {
		List<AnimationProblem> sorted = List.of(problems);
		JsSort.sort<AnimationProblem>(sorted, (AnimationProblem a, AnimationProblem b) => ((a.line != b.line) ? a.line.compareTo(b.line) : a.column.compareTo(b.column)).toDouble());
		return sorted;
	}

	TimeSpan introList(List<AnimationStep> steps) {
		TimeSpan intro = this._intro ?? this._expandedIntro;
		if (TimeSpan.lessThanOrEqual(intro, TimeSpan.zero)) {
			return TimeSpan.zero;
		}
		for (int i = 0; (i + 1) < steps.length; i++) {
			if (steps[i].end == intro) {
				return intro;
			}
		}
		AnimationReaderNode? t4719_p;
		if ((t4719_p = this._introNode) != null) {
			List<String> earlier = <String>[];
			for (int i = 0; (i + 1) < steps.length; i++) {
				earlier.add(AnimationGrammar.seconds(steps[i].end));
			}
			String ends = StringJoin.joinStringIEnumerable(", ", earlier);
			this.report(5, t4719_p!, (ends.length == 0) ? "the animation has one step, so it has no intro: remove intro" : "intro is ${AnimationGrammar.seconds(intro)}, which is not the end of a step before the last: write one of ${ends}, or 0s for no intro", null, false);
		}
		return TimeSpan.zero;
	}

	static AnimationTrack toTrack(AnimationReaderTrackDraft draft) {
		AnimationTravel? resolved = null;
		AnimationReaderTravelDraft? travel = null;
		if ((travel = draft.travel) != null) {
			AnimationReaderHighlightDraft? h = null;
			AnimationTravel t4722_new = AnimationTravel(draft.begin, travel!.duration, travel!.ease, travel!.dot, ((h = travel!.highlight) != null) ? (AnimationHighlight(h!.width, h!.opacity, h!.resolved)) : null);
			t4722_new.token = travel!.token;
			t4722_new.becomes = travel!.becomes;
			t4722_new.ends = travel!.ends;
			t4722_new.stream = travel!.stream;
			t4722_new.link = travel!.link;
			resolved = t4722_new;
		}
		AnimationTrack t4723_new = AnimationTrack();
		t4723_new.id = draft.id;
		t4723_new.target = draft.target!;
		t4723_new.elements = <AnimationElement>[...draft.elements];
		t4723_new.reversed = <AnimationElement>[...draft.reversed];
		t4723_new.property = draft.property;
		t4723_new.keyframes = AnimationReader.keyframesOf(draft.keys).cast<AnimationKeyframe>();
		t4723_new.travel = resolved;
		t4723_new.begin = draft.begin;
		t4723_new.end = draft.end;
		return t4723_new;
	}

	static List<AnimationKeyframe?> keyframesOf(List<AnimationReaderKeyDraft> keys) {
		List<AnimationKeyframe?> keyframes = List<AnimationKeyframe?>.filled(keys.length, null);
		for (int i = 0; i < keys.length; i++) {
			keyframes[i] = AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(keys[i].time, keys[i].value, keys[i].ease);
		}
		return keyframes;
	}

	static String stepLabel(int number) {
		return "Step ${number.toString()}";
	}

	static TimeSpan max(TimeSpan a, TimeSpan b) {
		return TimeSpan.greaterThan(a, b) ? a : b;
	}

	static String name(AnimationReaderTrackDraft draft) {
		String? target = null;
		return draft.id ?? (((target = draft.target) != null) ? "the track on '${target!}'" : draft.node.path);
	}

	static String example(int property) {
		return (property == 1) ? "[0, -10]" : (((property == 3) || (property == 4)) ? "\"#d33\"" : ((property == 6) ? "{ pattern: [9, 5] }" : ((property == 2) ? "1.2" : ((property == 5) ? "2" : ((property == 8) ? "fail" : ((property == 9) ? "{ text: timeout, as: fail }" : ((property == 10) ? "{ value: 1200, unit: ms }" : ((property == 11) ? "6/8" : ((property == 12) ? "on" : ((property == 13) ? "{ text: pool exhausted, as: fail }" : ((property == 14) ? "{ label: Payments }" : ((property == 15) ? "{ text: table locks }" : (((property == 16) || (property == 17)) ? "true" : ((property == 18) ? "3" : ((property == 19) ? "{ text: 38 ms }" : ((property == 20) ? "2024-01-06" : ((property == 21) ? "Review" : ((property == 22) ? "75" : ((property == 23) ? "Alex" : ((property == 24) ? "4" : "1"))))))))))))))))))));
	}

	static String? scalar(MermaidValue value) {
		int t4725_s;
		return ((t4725_s = value.kind) == 3) ? value.string : (((t4725_s == 2) || (t4725_s == 1)) ? PreambleParser.toJsString(value) : null);
	}

	static double? number(MermaidValue value) {
		return ((value.kind == 2) && value.number.isFinite) ? value.number : null;
	}

	static String describe(MermaidValue value) {
		String? text = null;
		return ((text = AnimationReader.scalar(value)) != null) ? "'${text!}'" : "a ${AnimationReader.kind(value)}";
	}

	static String kind(MermaidValue value) {
		int t4727_s;
		return ((t4727_s = value.kind) == 5) ? "map" : ((t4727_s == 4) ? "list" : ((t4727_s == 0) ? "null" : ((t4727_s == 1) ? "boolean" : ((t4727_s == 2) ? "number" : "string"))));
	}

	void report(int code, AnimationReaderNode at, String message, String? suggestion, bool onKey) {
		YamlSpan span = onKey ? at.keySpan : at.span;
		int severity = ((code == 6) || (code == 7)) ? 1 : 0;
		this._problems.add(AnimationProblem.ofAnimationProblemCodeDiagnosticSeverityStringIntIntIntStringString(code, severity, message, span.line, span.column, span.length, (at.path.length == 0) ? null : at.path, suggestion));
	}

	AnimationReaderNode? entry(AnimationReaderNode map, String key) {
		int index = map.value.indexOfKey(key);
		return (index < 0) ? null : this.entryNode(map, index).$2;
	}

	List<(String, AnimationReaderNode)> entries(AnimationReaderNode map) {
		List<(String, AnimationReaderNode)> entries = <(String, AnimationReaderNode)>[];
		for (int i = 0; i < map.value.entries.length; i++) {
			entries.add(this.entryNode(map, i));
		}
		return entries;
	}

	(String, AnimationReaderNode) entryNode(AnimationReaderNode map, int index) {
		(String, MermaidValue) entry = map.value.entryAt(index);
		String key = entry.$1;
		MermaidValue value = entry.$2;
		String path = (map.path.length == 0) ? key : "${map.path}.${key}";
		YamlSpan span = (this._spans == null) ? (YamlSpan()) : this._spans!.value(map.value, index);
		YamlSpan keySpan = (this._spans == null) ? (YamlSpan()) : this._spans!.key(map.value, index);
		return (key, AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(value, span, path, keySpan));
	}

	AnimationReaderNode item(AnimationReaderNode list, int index) {
		return AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(list.value.items[index], (this._spans == null) ? (YamlSpan()) : this._spans!.item(list.value, index), "${list.path}[${index.toString()}]", YamlSpan());
	}
}
