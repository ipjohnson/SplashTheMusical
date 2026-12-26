// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReader {
	static final List<String?> ActionNames = AnimationReader.buildActionNames();
	static final List<String?> StepKeys = List<String?>.of(<String?>[...AnimationReader.ActionNames, "label", "duration", "state", "drill"], growable: false);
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
	static const double DrillSlide = 32.0;
	final List<LevelTrail> _drills = <LevelTrail>[];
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
		String t3404_p;
		MermaidValue t3402_p;
		AnimationReaderNode? t3405_p = null;
		if (((((t3402_p = root.value) != null) && (t3402_p.kind == 3)) && (((t3404_p = t3402_p.string) == "auto") || (t3404_p == "point"))) && ((t3405_p = this.pointHighlights(root, null)) != null)) {
			this._hold = this._hold ?? TimeSpan.zero;
			expansion = this.highlight(null, t3405_p!, AnimationReaderBlockParts());
		} else if ((root.value.kind == 3) && (SpanIndexOf.indexOfStringSpanString(AnimationReader.Presets, 0, AnimationReader.Presets.length, root.value.string) >= 0)) {
			expansion = this.expandPreset(root, root.value.string, null);
		} else if (root.value.kind == 5) {
			parts = this.readOptions(root);
			AnimationReaderNode? t3406_p;
			endings = ((t3406_p = parts!.endings) != null) ? this.readEndingList(t3406_p!, parts!.marks != null) : (<AnimationReaderEndingDraft>[]);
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
		TimeSpan? t3407_p;
		if ((t3407_p = this._duration) != null) {
			entries["duration"] = AnimationReader.time(t3407_p!);
		}
		if (!this._loop) {
			entries["loop"] = MermaidValue.false_;
		}
		if ((this._hold != null) || (this._stepDuration != null)) {
			entries["hold"] = AnimationReader.time(this.hold);
		}
		TimeSpan t3408_p;
		if ((t3408_p = this._intro ?? (((parts == null) || (parts!.marks == null)) ? expansion!.intro : TimeSpan.zero)).ticks > 0) {
			entries["intro"] = AnimationReader.time(t3408_p);
		}
		if (endings.length > 0) {
			this.expandEndings(entries, parts!, endings, expansion!);
			return MermaidValue.fromEntries(entries);
		}
		List<MermaidValue> tracks = AnimationReader.valuesList(this.kept(expansion!.tracks, <AnimationReaderNode?>[(parts == null) ? null : parts!.tracks]));
		AnimationReaderNode? t3410_p = null;
		if ((parts != null) && ((t3410_p = parts!.tracks) != null)) {
			listAddRange(tracks, t3410_p!.value.items);
		}
		if (tracks.length > 0) {
			entries["tracks"] = MermaidValue.fromItems(tracks);
		}
		AnimationReaderNode? t3411_p = null;
		List<MermaidValue> marks = ((parts != null) && ((t3411_p = parts!.marks) != null)) ? (<MermaidValue>[...t3411_p!.value.items]) : AnimationReader.valuesListIntInt(expansion!.marks, 0, expansion!.marks.length);
		if (marks.length > 0) {
			entries["marks"] = MermaidValue.fromItems(marks);
		}
		return MermaidValue.fromEntries(entries);
	}

	void expandEndings(Map<String, MermaidValue> entries, AnimationReaderBlockParts parts, List<AnimationReaderEndingDraft> endings, AnimationReaderExpansion first) {
		AnimationReaderNode? t3412_p;
		List<MermaidValue> shared = ((t3412_p = parts.marks) != null) ? (<MermaidValue>[...t3412_p!.value.items]) : AnimationReader.valuesListIntInt(first.marks, 0, first.shared);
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
			int? t3413_p;
			if ((t3413_p = ending.role) != null) {
				item["as"] = MermaidValue.fromString(AnimationReader.RoleNames[t3413_p!]!);
			}
			List<MermaidValue> tracks = (expansion == null) ? (<MermaidValue>[]) : AnimationReader.valuesList(this.kept(expansion!.tracks, <AnimationReaderNode?>[parts.tracks, ending.tracks]));
			listAddRange(tracks, (parts.tracks == null) ? (<MermaidValue>[]) : parts.tracks!.value.items);
			listAddRange(tracks, (ending.tracks == null) ? (<MermaidValue>[]) : ending.tracks!.value.items);
			if (tracks.length > 0) {
				item["tracks"] = MermaidValue.fromItems(tracks);
			}
			AnimationReaderNode? t3414_p;
			List<MermaidValue> marks = ((t3414_p = ending.marks) != null) ? (<MermaidValue>[...t3414_p!.value.items]) : ((expansion == null) ? (<MermaidValue>[]) : AnimationReader.valuesListIntInt(expansion!.marks, expansion!.shared, expansion!.marks.length));
			if ((marks.length > 0) || (tracks.length == 0)) {
				item["marks"] = MermaidValue.fromItems(marks);
			}
			written.add(MermaidValue.fromEntries(item));
		}
		entries["endings"] = MermaidValue.fromItems(written);
	}

	AnimationReaderExpansion? expandBasic(AnimationReaderBlockParts parts, AnimationReaderEndingDraft? ending) {
		AnimationReaderExpansion? expansion = this.expandSteps(parts, ending);
		AnimationReaderNode? t3415_p;
		return ((t3415_p = parts.highlights) != null) ? this.highlight(expansion, t3415_p!, parts) : expansion;
	}

	AnimationReaderExpansion? expandSteps(AnimationReaderBlockParts parts, AnimationReaderEndingDraft? ending) {
		AnimationReaderNode? t3416_p;
		if ((t3416_p = parts.preset) != null) {
			if ((t3416_p!.value.kind == 3) && (SpanIndexOf.indexOfStringSpanString(AnimationReader.Presets, 0, AnimationReader.Presets.length, t3416_p!.value.string) >= 0)) {
				return this.expandPreset(t3416_p!, t3416_p!.value.string, parts.options);
			}
			String? text = null;
			this.report(5, t3416_p!, "${AnimationReader.describe(t3416_p!.value)} is not a preset: write walk, build, tour, point, flow or auto", ((text = AnimationReader.scalar(t3416_p!.value)) != null) ? Suggestions.closest(text!, AnimationReader.Presets.cast<String>()) : null, false);
			return null;
		}
		if (ending == null) {
			AnimationReaderNode? t3418_p;
			return ((t3418_p = parts.steps) != null) ? this.generate(this.readSteps(t3418_p!, 0), null) : null;
		}
		if ((parts.steps == null) && (ending!.steps == null)) {
			return null;
		}
		AnimationReaderNode? t3419_p;
		List<AnimationReaderStepDraft> all = ((t3419_p = parts.steps) != null) ? this.readSteps(t3419_p!, 0) : (<AnimationReaderStepDraft>[]);
		int shared = all.length;
		AnimationReaderNode? t3420_p;
		if ((t3420_p = ending!.steps) != null) {
			listAddRange(all, this.readSteps(t3420_p!, AnimationReader.stateAfter(all)));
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
		List<String?> t3422_a = AnimationReader.LimitingOptions;
		int t3423_o = 0;
		int t3424_n = AnimationReader.LimitingOptions.length;
		for (int t3425_i = 0; t3425_i < t3424_n; t3425_i++) {
			String option = t3422_a[t3423_o + t3425_i]!;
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
			List<String> t3426_l = limits;
			int t3427_n = t3426_l.length;
			for (int t3428_i = 0; t3428_i < t3427_n; t3428_i++) {
				String limit = t3426_l[t3428_i];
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
		List<String?> t3429_a = AnimationReader.Presets;
		int t3430_o = 0;
		int t3431_n = AnimationReader.Presets.length;
		for (int t3432_i = 0; t3432_i < t3431_n; t3432_i++) {
			String preset = t3429_a[t3430_o + t3432_i]!;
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
			List<ScopeElement> t3433_l = elements;
			int t3434_n = t3433_l.length;
			for (int t3435_i = 0; t3435_i < t3434_n; t3435_i++) {
				ScopeElement element = t3433_l[t3435_i];
				{
					if (((where == null) || where!(element)) && keep(element)) {
						kept.add(element);
					}
				}
			}
			return kept;
		}
		bool keepsAll(List<ScopeElement> elements) {
			List<ScopeElement> t3436_l = elements;
			int t3437_n = t3436_l.length;
			for (int t3438_i = 0; t3438_i < t3437_n; t3438_i++) {
				ScopeElement element = t3436_l[t3438_i];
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
				steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[AnimationReaderActionDraft(kind, node, targets, null, null)], null, null));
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
				steps.add(AnimationReaderStepDraft(node, null, null, this._scope.screen ? (<AnimationReaderActionDraft>[focus]) : (<AnimationReaderActionDraft>[focus, AnimationReaderActionDraft(2, node, part_, null, null)]), null, null));
			}
		}
		void runStep(AnimationReaderTargetDraft transition) {
			AnimationReaderMessageDraft message = AnimationReaderMessageDraft();
			message.speed = 1.5;
			steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[AnimationReaderActionDraft(27, node, <AnimationReaderTargetDraft>[transition], null, message)], null, null));
		}
		bool nodesOfPath = (path != null) && (path!.nodes[0].element.kind != 3);
		AnimationPlan? plan = null;
		String t3440_s = kind;
		if ((t3440_s == "build") && (path != null)) {
			Set<String> shown = <String>{};
			if (nodesOfPath) {
				shown.add(path!.nodes[0].element.id);
				step(0, <ScopeElement>[path!.nodes[0]], null);
			}
			List<ScopeHop> t3441_l = path!.hops;
			int t3442_n = t3441_l.length;
			for (int t3443_i = 0; t3443_i < t3442_n; t3443_i++) {
				ScopeHop hop = t3441_l[t3443_i];
				{
					stepOf(0, (nodesOfPath && shown.add(hop.to.element.id)) ? (<AnimationReaderTargetDraft>[...this.targets(keeping(<ScopeElement>[hop.to], null)), ...hopFn(hop)]) : hopFn(hop));
				}
			}
		} else if ((t3440_s == "build") && (this._scope.values.length > 0)) {
			List<List<ScopeElement>> t3444_l = order.positions;
			int t3445_n = t3444_l.length;
			for (int t3446_i = 0; t3446_i < t3445_n; t3446_i++) {
				List<ScopeElement> position = t3444_l[t3446_i];
				{
					this._checkpoint.check(0, 0);
					List<AnimationReaderActionDraft> actions = <AnimationReaderActionDraft>[];
					List<AnimationReaderTargetDraft> t3447_l = this.targets(keeping(position, (ScopeElement e) => this._scope.values.containsKey(e.element.id)));
					int t3448_n = t3447_l.length;
					for (int t3449_i = 0; t3449_i < t3448_n; t3449_i++) {
						AnimationReaderTargetDraft t = t3447_l[t3449_i];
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
						steps.add(AnimationReaderStepDraft(node, null, null, actions, null, null));
					}
				}
			}
		} else if ((t3440_s == "build") && (this._scope.branches.length > 0)) {
			List<List<ScopeElement>> t3452_l = order.positions;
			int t3453_n = t3452_l.length;
			for (int t3454_i = 0; t3454_i < t3453_n; t3454_i++) {
				List<ScopeElement> position = t3452_l[t3454_i];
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
						steps.add(AnimationReaderStepDraft(node, null, null, actions, null, null));
					}
				}
			}
		} else if (t3440_s == "build") {
			List<List<ScopeElement>> t3459_l = order.positions;
			int t3460_n = t3459_l.length;
			for (int t3461_i = 0; t3461_i < t3460_n; t3461_i++) {
				List<ScopeElement> position = t3459_l[t3461_i];
				{
					this._checkpoint.check(0, 0);
					step(0, position, null);
				}
			}
		} else if ((t3440_s == "travel") && reveal) {
			listAddRange(steps, this.revealSteps(node, order, path, (ScopeElement t3462_v) => keep(t3462_v), (ScopeHop t3463_v) => hopFn(t3463_v)));
		} else if ((t3440_s == "travel") && (path != null)) {
			List<ScopeHop> t3464_l = path!.hops;
			int t3465_n = t3464_l.length;
			for (int t3466_i = 0; t3466_i < t3465_n; t3466_i++) {
				ScopeHop hop = t3464_l[t3466_i];
				{
					stepOf(3, hopFn(hop));
				}
			}
		} else if (t3440_s == "travel") {
			Set<String> traced = <String>{};
			List<ScopeElement> t3468_l = this.connected(order, (ScopeElement t3467_v) => keep(t3467_v));
			int t3469_n = t3468_l.length;
			for (int t3470_i = 0; t3470_i < t3469_n; t3470_i++) {
				ScopeElement edge = t3468_l[t3470_i];
				{
					this._checkpoint.check(0, 0);
					if (traced.add(AnimationReader.targetOf(edge))) {
						step(3, <ScopeElement>[edge], null);
					}
				}
			}
		} else if ((t3440_s == "play") && (path != null)) {
			List<ScopeHop> t3471_l = path!.hops;
			int t3472_n = t3471_l.length;
			for (int t3473_i = 0; t3473_i < t3472_n; t3473_i++) {
				ScopeHop hop = t3471_l[t3473_i];
				{
					stepOf(reveal ? 29 : 3, hopFn(hop));
				}
			}
		} else if ((t3440_s == "play") && (this._scope.sequence && (!reveal))) {
			List<List<ScopeElement>> t3474_l = order.positions;
			int t3475_n = t3474_l.length;
			for (int t3476_i = 0; t3476_i < t3475_n; t3476_i++) {
				List<ScopeElement> position = t3474_l[t3476_i];
				{
					this._checkpoint.check(0, 0);
					step(3, position, (ScopeElement e) => e.element.kind == 4);
				}
			}
		} else if ((t3440_s == "play") && this._scope.sequence) {
			List<List<ScopeElement>> t3477_l = order.positions;
			int t3478_n = t3477_l.length;
			for (int t3479_i = 0; t3479_i < t3478_n; t3479_i++) {
				List<ScopeElement> position = t3477_l[t3479_i];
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
					steps.add(AnimationReaderStepDraft(node, null, null, actions, null, null));
				}
			}
		} else if ((t3440_s == "play") && this._scope.lands) {
			List<List<ScopeElement>> t3480_l = order.positions;
			int t3481_n = t3480_l.length;
			for (int t3482_i = 0; t3482_i < t3481_n; t3482_i++) {
				List<ScopeElement> position = t3480_l[t3482_i];
				{
					this._checkpoint.check(0, 0);
					step(29, position, (ScopeElement e) => e.element.kind == 0);
				}
			}
		} else if (t3440_s == "play") {
			Set<String> drawn = <String>{};
			List<ScopeElement> t3483_l = order.edges;
			int t3484_n = t3483_l.length;
			for (int t3485_i = 0; t3485_i < t3484_n; t3485_i++) {
				ScopeElement edge = t3483_l[t3485_i];
				{
					this._checkpoint.check(0, 0);
					if (drawn.add(AnimationReader.targetOf(edge))) {
						step(29, <ScopeElement>[edge], null);
					}
				}
			}
		} else if ((t3440_s == "flow") && (path != null)) {
			Set<AnimationElement> flowing = <AnimationElement>{};
			List<AnimationReaderTargetDraft> flows = <AnimationReaderTargetDraft>[];
			List<ScopeHop> t3486_l = path!.hops;
			int t3487_n = t3486_l.length;
			for (int t3488_i = 0; t3488_i < t3487_n; t3488_i++) {
				ScopeHop hop = t3486_l[t3488_i];
				{
					List<AnimationReaderTargetDraft> t3489_l = hopFn(hop);
					int t3490_n = t3489_l.length;
					for (int t3491_i = 0; t3491_i < t3490_n; t3491_i++) {
						AnimationReaderTargetDraft t = t3489_l[t3491_i];
						{
							int added = 0;
							List<ScopeElement> t3492_l = t.elements;
							int t3493_n = t3492_l.length;
							for (int t3494_i = 0; t3494_i < t3493_n; t3494_i++) {
								ScopeElement e = t3492_l[t3494_i];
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
		} else if (t3440_s == "flow") {
			step(4, order.edges, null);
			caption(this._scope.title);
		} else if ((t3440_s == "tour") && ((path != null) && nodesOfPath)) {
			List<ScopeElement> t3495_l = path!.nodes;
			int t3496_n = t3495_l.length;
			for (int t3497_i = 0; t3497_i < t3496_n; t3497_i++) {
				ScopeElement element = t3495_l[t3497_i];
				{
					tourStep(this.targets(keeping(<ScopeElement>[element], null)));
				}
			}
		} else if ((t3440_s == "tour") && (path != null)) {
			List<ScopeHop> t3498_l = path!.hops;
			int t3499_n = t3498_l.length;
			for (int t3500_i = 0; t3500_i < t3499_n; t3500_i++) {
				ScopeHop hop = t3498_l[t3500_i];
				{
					tourStep(hopFn(hop));
				}
			}
		} else if ((t3440_s == "tour") && ((this._screenStates.length > 1) && (only == null))) {
			for (int state = 0; state < this._screenStates.length; state++) {
				steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[], state, null));
			}
		} else if ((t3440_s == "tour") && (((this._scope.drill != null) && (path == null)) && (only == null))) {
			List<int> t3501_l = this.tourLevels();
			int t3502_n = t3501_l.length;
			for (int t3503_i = 0; t3503_i < t3502_n; t3503_i++) {
				int level = t3501_l[t3503_i];
				{
					steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[], null, level));
				}
			}
		} else if ((t3440_s == "tour") && (this._scope.screen && (only != null))) {
			List<ScopeElement> t3504_l = keeping(this._scope.elements, null);
			int t3505_n = t3504_l.length;
			for (int t3506_i = 0; t3506_i < t3505_n; t3506_i++) {
				ScopeElement element = t3504_l[t3506_i];
				{
					tourStep(this.targets(<ScopeElement>[element]));
				}
			}
		} else if (t3440_s == "tour") {
			List<List<ScopeElement>> t3507_l = this.tourParts(order);
			int t3508_n = t3507_l.length;
			for (int t3509_i = 0; t3509_i < t3508_n; t3509_i++) {
				List<ScopeElement> part_ = t3507_l[t3509_i];
				{
					this._checkpoint.check(0, 0);
					tourStep(this.targets(keeping(part_, null)));
				}
			}
		} else if ((t3440_s == "run") && (path != null)) {
			List<ScopeHop> t3510_l = path!.hops;
			int t3511_n = t3510_l.length;
			for (int t3512_i = 0; t3512_i < t3511_n; t3512_i++) {
				ScopeHop hop = t3510_l[t3512_i];
				{
					if (hop.reply || (!keepsAll(hop.links))) {
						continue;
					}
					runStep(AnimationReaderTargetDraft(hop.target, <ScopeElement>[...hop.links], ScopeRoute(<ScopeHop>[hop], null), 0, false));
				}
			}
		} else if (t3440_s == "run") {
			List<ScopeElement> t3513_l = order.edges;
			int t3514_n = t3513_l.length;
			for (int t3515_i = 0; t3515_i < t3514_n; t3515_i++) {
				ScopeElement transition = t3513_l[t3515_i];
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
		} else if ((t3440_s == "sweep") && ((plan = this._scope.plan) != null)) {
			List<double> starts = <double>[];
			List<List<ScopeElement>> t3521_l = order.positions;
			int t3522_n = t3521_l.length;
			for (int t3523_i = 0; t3523_i < t3522_n; t3523_i++) {
				List<ScopeElement> position = t3521_l[t3523_i];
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
				steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[AnimationReaderActionDraft(31, node, <AnimationReaderTargetDraft>[this.sweptTasks()], state, null)], null, null));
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
		List<ScopeElement> t3524_l = order.edges;
		int t3525_n = t3524_l.length;
		for (int t3526_i = 0; t3526_i < t3525_n; t3526_i++) {
			ScopeElement edge = t3524_l[t3526_i];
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
					List<int> t3530_l = leaving[0]!;
					int t3531_n = t3530_l.length;
					for (int t3532_i = 0; t3532_i < t3531_n; t3532_i++) {
						int i = t3530_l[t3532_i];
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
			List<ScopeHop> t3533_l = path!.hops;
			int t3534_n = t3533_l.length;
			for (int t3535_i = 0; t3535_i < t3534_n; t3535_i++) {
				ScopeHop h = t3533_l[t3535_i];
				{
					hops.add((hopTargets(h), h.from, h.to));
				}
			}
		} else {
			Set<String> traced = <String>{};
			List<ScopeElement> t3536_l = this.connected(order, keep);
			int t3537_n = t3536_l.length;
			for (int t3538_i = 0; t3538_i < t3537_n; t3538_i++) {
				ScopeElement edge = t3536_l[t3538_i];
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
		List<(List<AnimationReaderTargetDraft>, ScopeElement?, ScopeElement?)> t3539_l = hops;
		int t3540_n = t3539_l.length;
		for (int t3541_i = 0; t3541_i < t3540_n; t3541_i++) {
			(List<AnimationReaderTargetDraft>, ScopeElement?, ScopeElement?) t3542_e = t3539_l[t3541_i];
			ScopeElement? from = t3542_e.$2;
			ScopeElement? to = t3542_e.$3;
			{
				List<ScopeElement?> t3543_a = <ScopeElement?>[from, to];
				int t3544_o = 0;
				int t3545_n = t3543_a.length;
				for (int t3546_i = 0; t3546_i < t3545_n; t3546_i++) {
					ScopeElement? end = t3543_a[t3544_o + t3546_i];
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
			List<String> t3548_l = (members[key]) ?? (<String>[]);
			int t3549_n = t3548_l.length;
			for (int t3550_i = 0; t3550_i < t3549_n; t3550_i++) {
				String member = t3548_l[t3550_i];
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
			List<ScopeElement?> t3552_a = <ScopeElement?>[first, second];
			int t3553_o = 0;
			int t3554_n = t3552_a.length;
			for (int t3555_i = 0; t3555_i < t3554_n; t3555_i++) {
				ScopeElement? end = t3552_a[t3553_o + t3555_i];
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
			steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[AnimationReaderActionDraft(0, node, intro, null, null)], null, null));
		}
		List<(List<AnimationReaderTargetDraft>, ScopeElement?, ScopeElement?)> t3556_l = hops;
		int t3557_n = t3556_l.length;
		for (int t3558_i = 0; t3558_i < t3557_n; t3558_i++) {
			(List<AnimationReaderTargetDraft>, ScopeElement?, ScopeElement?) t3559_e = t3556_l[t3558_i];
			List<AnimationReaderTargetDraft> links = t3559_e.$1;
			ScopeElement? from = t3559_e.$2;
			ScopeElement? to = t3559_e.$3;
			{
				this._checkpoint.check(0, 0);
				List<AnimationReaderActionDraft> actions = <AnimationReaderActionDraft>[AnimationReaderActionDraft(3, node, links!, null, null)];
				List<ScopeElement> reached = reachedFn(from, to);
				List<AnimationReaderTargetDraft> t3560_l = links!;
				int t3561_n = t3560_l.length;
				for (int t3562_i = 0; t3562_i < t3561_n; t3562_i++) {
					AnimationReaderTargetDraft link = t3560_l[t3562_i];
					{
						listAddRange(reached, link.elements);
					}
				}
				List<AnimationReaderTargetDraft>? shown = null;
				if (((shown = this.targets(reached)) != null) && (shown!.length > 0)) {
					actions.add(AnimationReaderActionDraft(0, node, shown!, null, null));
				}
				steps.add(AnimationReaderStepDraft(node, null, null, actions, null, null));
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
					List<ScopeBranch> t3565_l = branches;
					int t3566_n = t3565_l.length;
					for (int t3567_i = 0; t3567_i < t3566_n; t3567_i++) {
						ScopeBranch branch = t3565_l[t3567_i];
						{
							inside.add(branch.child.element.id);
						}
					}
				}
			}
			List<ScopeElement> t3568_l = this._scope.elements;
			int t3569_n = t3568_l.length;
			for (int t3570_i = 0; t3570_i < t3569_n; t3570_i++) {
				ScopeElement element = t3568_l[t3570_i];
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
			List<ScopeElement> t3572_l = board!.columns;
			int t3573_n = t3572_l.length;
			for (int t3574_i = 0; t3574_i < t3573_n; t3574_i++) {
				ScopeElement column = t3572_l[t3574_i];
				{
					parts.add(<ScopeElement>[column, ...(dictionaryGet<String, List<ScopeElement>>(board!.cards, column.element.id))]);
				}
			}
			return parts;
		}
		Set<String> placed = <String>{};
		List<List<ScopeElement>> t3575_l = order.positions;
		int t3576_n = t3575_l.length;
		for (int t3577_i = 0; t3577_i < t3576_n; t3577_i++) {
			List<ScopeElement> position = t3575_l[t3577_i];
			{
				List<ScopeElement> t3578_l = position;
				int t3579_n = t3578_l.length;
				for (int t3580_i = 0; t3580_i < t3579_n; t3580_i++) {
					ScopeElement e = t3578_l[t3580_i];
					{
						if ((e.element.kind == 0) && (e.sourceId != null)) {
							placed.add(e.sourceId!);
						}
					}
				}
			}
		}
		List<List<ScopeElement>> t3581_l = order.positions;
		int t3582_n = t3581_l.length;
		for (int t3583_i = 0; t3583_i < t3582_n; t3583_i++) {
			List<ScopeElement> position = t3581_l[t3583_i];
			{
				if (this._scope.sequence) {
					List<ScopeElement> t3584_l = position;
					int t3585_n = t3584_l.length;
					for (int t3586_i = 0; t3586_i < t3585_n; t3586_i++) {
						ScopeElement message = t3584_l[t3586_i];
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
					List<ScopeElement> t3587_l = nodes;
					int t3588_n = t3587_l.length;
					for (int t3589_i = 0; t3589_i < t3588_n; t3589_i++) {
						ScopeElement task = t3587_l[t3589_i];
						{
							parts.add(<ScopeElement>[task]);
						}
					}
				} else if (nodes.length > 0) {
					parts.add(nodes);
				} else if (!AnimationReader.between(position, placed)) {
					List<ScopeElement> part_ = <ScopeElement>[];
					List<ScopeElement> t3590_l = position;
					int t3591_n = t3590_l.length;
					for (int t3592_i = 0; t3592_i < t3591_n; t3592_i++) {
						ScopeElement e = t3590_l[t3592_i];
						{
							int t3593_p;
							if (!(((t3593_p = e.element.kind) == 6) || (t3593_p == 7))) {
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
		List<ScopeElement> t3594_l = position;
		int t3595_n = t3594_l.length;
		for (int t3596_i = 0; t3596_i < t3595_n; t3596_i++) {
			ScopeElement e = t3594_l[t3596_i];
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
		PointPick? t3599_s = this._order!.point();
		List<ScopeElement> t3601_p;
		if (((t3599_s != null) && (t3599_s!.kind == 2)) && ((identical(t3601_p = t3599_s!.lit, t3601_p)) || true)) {
			List<MermaidValue> items = <MermaidValue>[];
			List<ScopeElement> t3602_l = t3601_p;
			int t3603_n = t3602_l.length;
			for (int t3604_i = 0; t3604_i < t3603_n; t3604_i++) {
				ScopeElement element = t3602_l[t3604_i];
				{
					items.add(AnimationReader.pointItem(AnimationReader.isLink(element) ? "path" : "node", MermaidValue.fromString(AnimationReader.targetOf(element)), role));
				}
			}
			return AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(MermaidValue.fromItems(items), node.span, node.path, YamlSpan());
		} else if ((t3599_s != null) && (t3599_s!.kind == 0)) {
			Map<String, MermaidValue> t3606_new = <String, MermaidValue>{};
			t3606_new["lowest"] = MermaidValue.fromString("true");
			t3606_new["as"] = MermaidValue.fromString(AnimationReader.RoleNames[role ?? 1]!);
			highlight = t3606_new;
		} else if ((t3599_s != null) && (t3599_s!.kind == 1)) {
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
			List<AnimationReaderNode> t3608_l = named;
			int t3609_n = t3608_l.length;
			for (int t3610_i = 0; t3610_i < t3609_n; t3610_i++) {
				AnimationReaderNode item = t3608_l[t3610_i];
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
						int t3615_p;
						return (((t3615_p = e.element.kind) == 0) || (t3615_p == 1)) || (t3615_p == 3);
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
		List<ScopeHop> t3617_p;
		if (((dictionaryTryGetValue<String, AnimationReaderNode>(options, "path", pathNode, AnimationReaderNode())) && ((path = this.readPath(pathNode[0]!)) != null)) && (((t3617_p = path!.hops) != null) && (t3617_p.length > 0))) {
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
		List<ScopeElement> t3620_l = this._scope.elements;
		int t3621_n = t3620_l.length;
		for (int t3622_i = 0; t3622_i < t3621_n; t3622_i++) {
			ScopeElement e = t3620_l[t3622_i];
			{
				int t3623_p;
				if ((((t3623_p = e.element.kind) == 2) || (t3623_p == 4)) && (into ? (e.to == id) : (e.from == id))) {
					links.add(e);
				}
			}
		}
		return links;
	}

	static List<ScopeElement> elementsOf(List<AnimationReaderTargetDraft> targets) {
		List<ScopeElement> elements = <ScopeElement>[];
		Set<ScopeElement> seen = <ScopeElement>{};
		List<AnimationReaderTargetDraft> t3624_l = targets;
		int t3625_n = t3624_l.length;
		for (int t3626_i = 0; t3626_i < t3625_n; t3626_i++) {
			AnimationReaderTargetDraft target = t3624_l[t3626_i];
			{
				List<ScopeElement> t3627_l = target.elements;
				int t3628_n = t3627_l.length;
				for (int t3629_i = 0; t3629_i < t3628_n; t3629_i++) {
					ScopeElement e = t3627_l[t3629_i];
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
		List<AnimationReaderActionDraft> t3630_l = actions;
		int t3631_n = t3630_l.length;
		for (int t3632_i = 0; t3632_i < t3631_n; t3632_i++) {
			AnimationReaderActionDraft action = t3630_l[t3632_i];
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
		List<ScopeHop> t3633_l = hops;
		int t3634_n = t3633_l.length;
		for (int t3635_i = 0; t3635_i < t3634_n; t3635_i++) {
			ScopeHop hop = t3633_l[t3635_i];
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
		List<ScopeHop> t3636_l = hops;
		int t3637_n = t3636_l.length;
		for (int t3638_i = 0; t3638_i < t3637_n; t3638_i++) {
			ScopeHop h = t3636_l[t3638_i];
			{
				names.add(MermaidValue.fromString("${AnimationReader.targetOf(h.from)} -> ${AnimationReader.targetOf(h.to)}"));
			}
		}
		return names;
	}

	static List<ScopeElement> nodesOf(List<ScopeElement> elements) {
		List<ScopeElement> nodes = <ScopeElement>[];
		List<ScopeElement> t3639_l = elements;
		int t3640_n = t3639_l.length;
		for (int t3641_i = 0; t3641_i < t3640_n; t3641_i++) {
			ScopeElement e = t3639_l[t3641_i];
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
		List<ScopeElement> t3642_l = position;
		int t3643_n = t3642_l.length;
		for (int t3644_i = 0; t3644_i < t3643_n; t3644_i++) {
			ScopeElement e = t3642_l[t3644_i];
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
		List<ScopeElement> t3645_l = elements;
		int t3646_n = t3645_l.length;
		for (int t3647_i = 0; t3647_i < t3646_n; t3647_i++) {
			ScopeElement element = t3645_l[t3647_i];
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
		int t3648_p;
		return element.sourceId ?? ((((((t3648_p = element.element.kind) == 4) || (t3648_p == 6)) || (t3648_p == 7)) || (element.from == null)) ? element.element.id : "${element.from!}-->${element.to ?? ""}");
	}

	Set<AnimationElement>? readOnly(AnimationReaderNode node) {
		Set<AnimationElement> elements = <AnimationElement>{};
		List<AnimationReaderTargetDraft> t3649_l = this.readTargets(node, "only", null);
		int t3650_n = t3649_l.length;
		for (int t3651_i = 0; t3651_i < t3650_n; t3651_i++) {
			AnimationReaderTargetDraft target = t3649_l[t3651_i];
			{
				List<ScopeElement> t3652_l = target.elements;
				int t3653_n = t3652_l.length;
				for (int t3654_i = 0; t3654_i < t3653_n; t3654_i++) {
					ScopeElement e = t3652_l[t3654_i];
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
			List<ScopeHop> t3657_l = route[0]!.hops;
			int t3658_n = t3657_l.length;
			for (int t3659_i = 0; t3659_i < t3658_n; t3659_i++) {
				ScopeHop hop = t3657_l[t3659_i];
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
		List<String> t3662_l = ids;
		int t3663_n = t3662_l.length;
		for (int t3664_i = 0; t3664_i < t3663_n; t3664_i++) {
			String id = t3662_l[t3664_i];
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
			int? drill = null;
			bool drills = false;
			List<AnimationReaderActionDraft> actions = <AnimationReaderActionDraft>[];
			bool acts = false;
			int? named = null;
			List<(String, AnimationReaderNode)> t3673_l = this.entries(item);
			int t3674_n = t3673_l.length;
			for (int t3675_i = 0; t3675_i < t3674_n; t3675_i++) {
				(String, AnimationReaderNode) t3676_e = t3673_l[t3675_i];
				String key = t3676_e.$1;
				AnimationReaderNode node = t3676_e.$2;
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
			List<(String, AnimationReaderNode)> t3677_l = this.entries(item);
			int t3678_n = t3677_l.length;
			for (int t3679_i = 0; t3679_i < t3678_n; t3679_i++) {
				(String, AnimationReaderNode) t3680_e = t3677_l[t3679_i];
				String key = t3680_e.$1;
				AnimationReaderNode node = t3680_e.$2;
				{
					if (key! == "state") {
						continue;
					}
					if (key! == "drill") {
						drills = true;
						drill = this.readDrill(node);
						acts |= drill != null;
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
							double? t3681_p;
							if ((t3681_p = this.readSweepDate(node)) != null) {
								AnimationReaderStateDraft state = AnimationReaderStateDraft();
								state.date = t3681_p!;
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
								AnimationReaderMessageDraft t3682_new = AnimationReaderMessageDraft();
								t3682_new.rate = 1;
								message = t3682_new;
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
				if (!drills) {
					this.report(5, item, (this._scope.drill == null) ? "the step does nothing: write show, hide, highlight, travel, flow, mark, badge, count, fill, clear, focus, callout, group, because, hang, fail, cut, restore, cascade, retry, scale, recover, ghost, ping, stream, draw, erase, run, try, play, note, sweep, move, expand, set or trace and its targets" : "the step does nothing: write drill and the trail of a level, such as drill: '/plans > GET'", null, false);
				}
				continue;
			}
			steps.add(AnimationReaderStepDraft(item, duration, label, actions, named, drill));
		}
		return steps;
	}

	int? readScreenState(AnimationReaderNode node) {
		if (!this._scope.screen) {
			this.report(4, node, "state names one of a mockup's states, and a ${this._scope.typeName} has none: write show, hide, highlight, travel, flow, mark, badge, count, fill, clear, focus, callout, group, because, hang, fail, cut, restore, cascade, retry, scale, recover, ghost, ping, stream, draw, erase, run, try, play, note, sweep, move, expand, set or trace", null, true);
			return null;
		}
		List<String> names = <String>[];
		List<ScreenState> t3684_l = this._screenStates;
		int t3685_n = t3684_l.length;
		for (int t3686_i = 0; t3686_i < t3685_n; t3686_i++) {
			ScreenState screen = t3684_l[t3686_i];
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
		List<AnimationReaderActionDraft> t3688_l = actions;
		int t3689_n = t3688_l.length;
		for (int t3690_i = 0; t3690_i < t3689_n; t3690_i++) {
			AnimationReaderActionDraft action = t3688_l[t3690_i];
			{
				List<AnimationReaderTargetDraft> exact = <AnimationReaderTargetDraft>[];
				List<AnimationReaderTargetDraft> t3691_l = action.targets;
				int t3692_n = t3691_l.length;
				for (int t3693_i = 0; t3693_i < t3692_n; t3693_i++) {
					AnimationReaderTargetDraft target = t3691_l[t3693_i];
					{
						List<ScopeElement> t3694_l = target.elements;
						int t3695_n = t3694_l.length;
						for (int t3696_i = 0; t3696_i < t3695_n; t3696_i++) {
							ScopeElement element = t3694_l[t3696_i];
							{
								String id = element.element.id;
								if (!exact.any((AnimationReaderTargetDraft t) => t.target == id)) {
									ScopeElement t3697_new = element.copy();
									t3697_new.sourceId = id;
									exact.add(AnimationReaderTargetDraft(id, <ScopeElement>[t3697_new], null, 0, false));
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
		List<AnimationReaderStepDraft> t3698_l = steps;
		int t3699_n = t3698_l.length;
		for (int t3700_i = 0; t3700_i < t3699_n; t3700_i++) {
			AnimationReaderStepDraft step = t3698_l[t3700_i];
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
		List<AnimationReaderNode> t3701_l = maps;
		int t3702_n = t3701_l.length;
		for (int t3703_i = 0; t3703_i < t3702_n; t3703_i++) {
			AnimationReaderNode map = t3701_l[t3703_i];
			{
				if (map.value.kind != 5) {
					this.report(5, map, "${AnimationReader.describe(map.value)} is not a ${name}: write a map such as { cards: [Fix login], to: Review }", null, false);
					continue;
				}
				AnimationReaderNode? cards = null;
				AnimationReaderNode? to = null;
				List<(String, AnimationReaderNode)> t3704_l = this.entries(map);
				int t3705_n = t3704_l.length;
				for (int t3706_i = 0; t3706_i < t3705_n; t3706_i++) {
					(String, AnimationReaderNode) t3707_e = t3704_l[t3706_i];
					String key = t3707_e.$1;
					AnimationReaderNode child = t3707_e.$2;
					{
						String t3708_s = key!;
						if (t3708_s == "cards") {
							cards = child;
						} else if (t3708_s == "to") {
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
				List<ScopeElement> t3709_l = AnimationReader.elementsOf(targets);
				int t3710_n = t3709_l.length;
				for (int t3711_i = 0; t3711_i < t3710_n; t3711_i++) {
					ScopeElement e = t3709_l[t3711_i];
					{
						labels.add(e.label);
					}
				}
				String moved = StringJoin.joinStringIEnumerable(", ", labels);
				AnimationReaderStateDraft t3712_new = AnimationReaderStateDraft();
				t3712_new.column = column!;
				t3712_new.text = "${moved} \u2192 ${column!.label}";
				actions.add(AnimationReaderActionDraft(32, map, targets, t3712_new, null));
			}
		}
	}

	void readState(int kind, String name, AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		if (kind == 5) {
			if ((node.value.kind != 5) || (node.value.entries.length == 0)) {
				this.report(5, node, "write mark: and a map of targets to roles, such as { API: fail }, with ok, fail, warn, info or clear", null, false);
				return;
			}
			List<(String, AnimationReaderNode)> t3713_l = this.entries(node);
			int t3714_n = t3713_l.length;
			for (int t3715_i = 0; t3715_i < t3714_n; t3715_i++) {
				(String, AnimationReaderNode) t3716_e = t3713_l[t3715_i];
				String key = t3716_e.$1;
				AnimationReaderNode value = t3716_e.$2;
				{
					String? t3717_p;
					bool clear = ((t3717_p = AnimationReader.scalar(value.value)) == "clear") || (t3717_p == "none");
					int? role = clear ? null : this.readRole(value, "mark");
					if ((!clear) && (role == null)) {
						continue;
					}
					List<AnimationReaderTargetDraft> targets = this.readTargets(AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(MermaidValue.fromString(key!), value.keySpan, value.path, value.keySpan), name, kind);
					if (targets.length > 0) {
						AnimationReaderStateDraft t3718_new = AnimationReaderStateDraft();
						t3718_new.role = role;
						t3718_new.clear = clear;
						actions.add(AnimationReaderActionDraft(kind, value, targets, t3718_new, null));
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
		(String, List<String?>) t3719_t = (kind == 6) ? ("{ at: API, text: timeout, as: fail }", AnimationReader.BadgeActionKeys) : ((kind == 7) ? ("{ at: API, from: 38, to: 1200, unit: ms, as: warn }", AnimationReader.CountActionKeys) : ("{ at: Queue, value: 6/8 }", AnimationReader.FillActionKeys));
		String? form = t3719_t.$1;
		List<String?>? keys = t3719_t.$2;
		if (maps.length == 0) {
			this.report(5, node, "write ${name}: and a map such as ${form!}, or a list of them", null, false);
			return;
		}
		List<AnimationReaderNode> t3720_l = maps;
		int t3721_n = t3720_l.length;
		for (int t3722_i = 0; t3722_i < t3721_n; t3722_i++) {
			AnimationReaderNode map = t3720_l[t3722_i];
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
		List<(String, AnimationReaderNode)> t3724_l = this.entries(map);
		int t3725_n = t3724_l.length;
		for (int t3726_i = 0; t3726_i < t3725_n; t3726_i++) {
			(String, AnimationReaderNode) t3727_e = t3724_l[t3726_i];
			String key = t3727_e.$1;
			AnimationReaderNode child = t3727_e.$2;
			{
				String t3728_s = key!;
				if (t3728_s == "at") {
					at = child;
				} else if ((t3728_s == "as") && ((kind == 6) || (kind == 7))) {
					state.role = this.readRole(child, "the ${name}");
					valid &= state.role != null;
				} else if ((t3728_s == "text") && (kind == 6)) {
					String? text = null;
					state.text = (((text = AnimationReader.scalar(child.value)) != null) && (text!.length > 0)) ? text! : null;
					if (state.text == null) {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a badge's text: write a short text, such as timeout", null, false);
						valid = false;
					}
				} else if ((t3728_s == "from") && (kind == 7)) {
					state.from = this.countNumber(child);
					valid &= state.from != null;
				} else if ((t3728_s == "to") && (kind == 7)) {
					state.to = this.countNumber(child);
					valid &= state.to != null;
				} else if ((t3728_s == "unit") && (kind == 7)) {
					state.unit = AnimationReader.scalar(child.value);
					if (state.unit == null) {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a unit: write the text after the number, such as ms", null, false);
						valid = false;
					}
				} else if ((t3728_s == "value") && (kind == 8)) {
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
		AnimationReaderNode? t3731_p;
		if ((t3731_p = at) == null) {
			this.report(5, map, "the ${name} has no at: write at: and the node it is on, such as ${form}", null, false);
			return null;
		}
		if (!valid) {
			return null;
		}
		List<AnimationReaderTargetDraft> targets = this.readTargets(t3731_p!, name, kind);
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
		List<AnimationReaderNode> t3732_l = maps;
		int t3733_n = t3732_l.length;
		for (int t3734_i = 0; t3734_i < t3733_n; t3734_i++) {
			AnimationReaderNode map = t3732_l[t3734_i];
			{
				if (map.value.kind != 5) {
					this.report(5, map, "${AnimationReader.describe(map.value)} is not a ${name}: write a map such as { bar: Q3, value: 75 }", null, false);
					continue;
				}
				AnimationReaderNode? bar = null;
				double? value = null;
				bool valid = true;
				List<(String, AnimationReaderNode)> t3735_l = this.entries(map);
				int t3736_n = t3735_l.length;
				for (int t3737_i = 0; t3737_i < t3736_n; t3737_i++) {
					(String, AnimationReaderNode) t3738_e = t3735_l[t3737_i];
					String key = t3738_e.$1;
					AnimationReaderNode child = t3738_e.$2;
					{
						String t3739_s = key!;
						if (t3739_s == "bar") {
							bar = child;
						} else if (t3739_s == "value") {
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
				AnimationReaderNode? t3740_p;
				if (((t3740_p = bar) == null) || (value == null)) {
					this.report(5, map, "the ${name} has no ${(bar == null) ? "bar" : "value"}: write a map such as { bar: Q3, value: 75 }", null, false);
					continue;
				}
				List<AnimationReaderTargetDraft> targets = <AnimationReaderTargetDraft>[];
				List<AnimationReaderTargetDraft> t3741_l = this.readTargets(t3740_p!, name, 34);
				int t3742_n = t3741_l.length;
				for (int t3743_i = 0; t3743_i < t3742_n; t3743_i++) {
					AnimationReaderTargetDraft target = t3741_l[t3743_i];
					{
						List<ScopeElement> bars = <ScopeElement>[];
						List<ScopeElement> t3744_l = target.elements;
						int t3745_n = t3744_l.length;
						for (int t3746_i = 0; t3746_i < t3745_n; t3746_i++) {
							ScopeElement e = t3744_l[t3746_i];
							{
								if (this._scope.values.containsKey(e.element.id)) {
									bars.add(e);
								}
							}
						}
						if (bars.length == 0) {
							this.report(4, t3740_p!, "'${target.target}' names no bar: ${name} grows an XY chart's bars, so name a bar by its category or as bar:<n>", null, false);
							continue;
						}
						AnimationReaderTargetDraft t3747_new = target.copy();
						t3747_new.elements = bars;
						targets.add(t3747_new);
					}
				}
				if (targets.length > 0) {
					AnimationReaderStateDraft t3748_new = AnimationReaderStateDraft();
					t3748_new.to = value;
					actions.add(AnimationReaderActionDraft(34, map, targets, t3748_new, null));
				}
			}
		}
	}

	void readAttention(int kind, String name, AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		if (kind == 10) {
			this.readFocusAction(name, node, actions);
			return;
		}
		(String, List<String?>) t3749_t = (kind == 11) ? ("{ at: Orders DB, text: pool exhausted, as: fail }", AnimationReader.BadgeActionKeys) : ((kind == 12) ? ("{ nodes: [Billing, Ledger], label: Payments }", AnimationReader.GroupActionKeys) : ((kind == 30) ? ("{ span: msg:4..msg:5, text: 38 ms, as: warn }", AnimationReader.NoteActionKeys) : ("{ route: Cron -> Orders DB, text: table locks }", AnimationReader.BecauseActionKeys)));
		String? form = t3749_t.$1;
		List<String?>? keys = t3749_t.$2;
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
		List<AnimationReaderNode> t3750_l = maps;
		int t3751_n = t3750_l.length;
		for (int t3752_i = 0; t3752_i < t3751_n; t3752_i++) {
			AnimationReaderNode map = t3750_l[t3752_i];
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
				List<ScopeElement> t3754_l = links;
				int t3755_n = t3754_l.length;
				for (int t3756_i = 0; t3756_i < t3755_n; t3756_i++) {
					ScopeElement link = t3754_l[t3756_i];
					{
						if ((from(link) == id[0]!) && seen.add(to(link))) {
							queue.enqueue(to(link));
						}
					}
				}
			}
			return seen;
		}
		List<ScopeElement> t3757_l = this._scope.elements;
		int t3758_n = t3757_l.length;
		for (int t3759_i = 0; t3759_i < t3758_n; t3759_i++) {
			ScopeElement e = t3757_l[t3759_i];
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
		List<ScopeElement> t3762_l = links;
		int t3763_n = t3762_l.length;
		for (int t3764_i = 0; t3764_i < t3763_n; t3764_i++) {
			ScopeElement l = t3762_l[t3764_i];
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
		AnimationReaderStateDraft t3765_new = AnimationReaderStateDraft();
		t3765_new.text = "${source!.label} \u2192 ${target!.label}";
		actions.add(AnimationReaderActionDraft(2, node, targets, t3765_new, null));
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
			List<(String, AnimationReaderNode)> t3766_l = this.entries(node);
			int t3767_n = t3766_l.length;
			for (int t3768_i = 0; t3768_i < t3767_n; t3768_i++) {
				(String, AnimationReaderNode) t3769_e = t3766_l[t3768_i];
				String key = t3769_e.$1;
				AnimationReaderNode child = t3769_e.$2;
				{
					String t3770_s = key!;
					if (t3770_s == "at") {
						targets = child;
					} else if ((t3770_s == "close") && (child.value.kind == 1)) {
						close = child.value.boolean_;
					} else if (t3770_s == "close") {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not whether the view moves in: write close: true or close: false", null, false);
					} else {
						this.report(5, child, "'${key!}' is not a key of focus: write focus: [API, Orders DB], focus: { at: [API, Orders DB], close: true } or focus: all", Suggestions.closest(key!, AnimationReader.FocusActionKeys.cast<String>()), true);
					}
				}
			}
			AnimationReaderNode? t3771_p;
			if ((t3771_p = targets) == null) {
				this.report(5, node, "the focus has no at: write focus: [API, Orders DB], focus: { at: [API, Orders DB], close: true } or focus: all", null, false);
				return;
			}
			at = t3771_p!;
		}
		List<AnimationReaderTargetDraft> found = this.readTargets(at, name, 10);
		if (found.length > 0) {
			AnimationReaderStateDraft t3772_new = AnimationReaderStateDraft();
			t3772_new.close = close;
			actions.add(AnimationReaderActionDraft(10, node, found, t3772_new, null));
		}
	}

	AnimationReaderActionDraft? readAttentionMap(int kind, String name, AnimationReaderNode map, String form, List<String?> keys) {
		AnimationReaderNode? at = null;
		AnimationReaderStateDraft state = AnimationReaderStateDraft();
		bool valid = true;
		String textKey = (kind == 12) ? "label" : "text";
		String atKey = (kind == 11) ? "at" : ((kind == 12) ? "nodes" : ((kind == 30) ? "span" : "route"));
		List<(String, AnimationReaderNode)> t3773_l = this.entries(map);
		int t3774_n = t3773_l.length;
		for (int t3775_i = 0; t3775_i < t3774_n; t3775_i++) {
			(String, AnimationReaderNode) t3776_e = t3773_l[t3775_i];
			String key = t3776_e.$1;
			AnimationReaderNode child = t3776_e.$2;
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
		AnimationReaderNode? t3777_p;
		if ((t3777_p = at) == null) {
			this.report(5, map, "the ${name} has no ${atKey}: write a map such as ${form}", null, false);
			return null;
		}
		if (!valid) {
			return null;
		}
		if (kind == 13) {
			List<ScopeElement> pair = <ScopeElement>[];
			String? route = null;
			if (!(((route = AnimationReader.scalar(t3777_p!.value)) != null) && (route!.length > 0))) {
				this.report(5, t3777_p!, "${AnimationReader.describe(t3777_p!.value)} is not a route: write the cause and its effect, such as ${form}", null, false);
				return null;
			}
			List<String?> suggestion = List<String?>.filled(1, null);
			String? message = null;
			if ((message = this._scope.pair(route!, pair, suggestion)) != null) {
				this.report(1, t3777_p!, message!, suggestion[0], false);
				return null;
			}
			return AnimationReaderActionDraft(kind, map, <AnimationReaderTargetDraft>[AnimationReaderTargetDraft("${this._scope.nameOf(pair[0])} -> ${this._scope.nameOf(pair[1])}", pair, null, 0, false)], state, null);
		}
		List<AnimationReaderTargetDraft> targets = this.readTargets(t3777_p!, name, kind);
		return (targets.length > 0) ? (AnimationReaderActionDraft(kind, map, targets, state, null)) : null;
	}

	bool readFillValue(AnimationReaderNode node, AnimationReaderStateDraft state) {
		String? text = null;
		if ((text = AnimationReader.scalar(node.value)) != null) {
			Int32List filled = Int32List(1);
			Int32List slots = Int32List(1);
			int t3782_p = 0;
			if ((AnimationGrammar.tryMeter(text!, filled, slots) && (((t3782_p = slots[0]) >= 1) && (t3782_p <= 64))) && (filled[0] <= slots[0])) {
				state.filled = filled[0];
				state.slots = slots[0];
				return true;
			}
			double? t3783_p;
			if (((((t3783_p = AnimationReader.number(node.value)) != null) && (t3783_p! >= 0.0)) && (t3783_p! <= 64.0)) && (t3783_p! == t3783_p!.floorToDouble())) {
				state.filled = t3783_p!.toInt();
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
			List<(String, AnimationReaderNode)> t3784_l = this.entries(node);
			int t3785_n = t3784_l.length;
			for (int t3786_i = 0; t3786_i < t3785_n; t3786_i++) {
				(String, AnimationReaderNode) t3787_e = t3784_l[t3786_i];
				String key = t3787_e.$1;
				AnimationReaderNode child = t3787_e.$2;
				{
					if (ArrayIndexOf.indexOfStringArrayString(keys, key!) < 0) {
						this.report(5, child, "'${key!}' is not a key of ${name}: write ${StringJoin.joinStringStringArray(", ", keys.sublist(0, keys.length - 1))} or ${keys[keys.length - 1]!}", Suggestions.closest(key!, keys.cast<String>()), true);
						continue;
					}
					String t3788_s = key!;
					if (t3788_s == "route") {
						route = child;
					} else if (t3788_s == "from") {
						from = child;
					} else if (t3788_s == "to") {
						to = child;
					} else if (t3788_s == "token") {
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
					} else if (((t3788_s == "becomes") || (t3788_s == "request")) || (t3788_s == "reply")) {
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
					} else if (t3788_s == "as") {
						role = this.readRole(child, name);
						valid &= role != null;
					} else if ((t3788_s == "each") || (t3788_s == "always")) {
						if (child.value.kind != 1) {
							this.report(5, child, "write ${key!}: true or ${key!}: false", null, false);
							valid = false;
						} else if (key! == "each") {
							message.each = child.value.boolean_;
						} else {
							message.always = child.value.boolean_;
						}
					} else if (t3788_s == "ends") {
						message.ends = this.readEnds(child);
					} else if (t3788_s == "speed") {
						String? t3793_s = AnimationReader.scalar(child.value);
						if (t3793_s == "slow") {
							message.speed = 2.0;
						} else if (t3793_s == "fast") {
							message.speed = 0.5;
						} else if (t3793_s == "normal") {
						} else if (true) {
							this.report(5, child, "${AnimationReader.describe(child.value)} is not a speed: write slow, normal or fast", (t3793_s == null) ? null : Suggestions.closest(t3793_s!, <String>["slow", "normal", "fast"]), false);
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
		AnimationReaderNode? t3794_p;
		if ((t3794_p = route) != null) {
			if ((from != null) || (to != null)) {
				this.report(5, node, "the ${name} has a route and from and to: write one of them, such as ${form}", null, false);
				return;
			}
			targets = this.readTargets(t3794_p!, name, kind);
		} else {
			AnimationReaderNode? t3795_p;
			AnimationReaderNode? t3796_p = null;
			if (((t3795_p = from) != null) && ((t3796_p = to) != null)) {
				targets = this.fanOut(t3795_p!, t3796_p!);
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
		List<(AnimationReaderNode, ScopeElement)> t3798_l = froms;
		int t3799_n = t3798_l.length;
		for (int t3800_i = 0; t3800_i < t3799_n; t3800_i++) {
			(AnimationReaderNode, ScopeElement) t3801_e = t3798_l[t3800_i];
			AnimationReaderNode fromItem = t3801_e.$1;
			ScopeElement fromElement = t3801_e.$2;
			{
				List<(AnimationReaderNode, ScopeElement)> t3802_l = tos;
				int t3803_n = t3802_l.length;
				for (int t3804_i = 0; t3804_i < t3803_n; t3804_i++) {
					(AnimationReaderNode, ScopeElement) t3805_e = t3802_l[t3804_i];
					AnimationReaderNode toItem = t3805_e.$1;
					ScopeElement toElement = t3805_e.$2;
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
				ScopeElement t3808_d = route!.hops[target.hop].from;
				ScopeElement t3809_d = route!.hops[target.hop].to;
				from = t3808_d;
				to = t3809_d;
			} else {
				ScopeElement link = target.elements[0];
				String? f = null;
				from = ((f = link.from) != null) ? this._scope.find(f!) : null;
				String? t = null;
				to = ((t = link.to) != null) ? this._scope.find(t!) : null;
				if (target.reply) {
					ScopeElement? t3812_d = to;
					ScopeElement? t3813_d = from;
					from = t3812_d;
					to = t3813_d;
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
		List<(String, AnimationReaderNode)> t3816_l = this.entries(node);
		int t3817_n = t3816_l.length;
		for (int t3818_i = 0; t3818_i < t3817_n; t3818_i++) {
			(String, AnimationReaderNode) t3819_e = t3816_l[t3818_i];
			String key = t3819_e.$1;
			AnimationReaderNode value = t3819_e.$2;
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
					double? t3822_p;
					if (((((t3822_p = AnimationReader.number(value.value)) == null) || (t3822_p! < 1.0)) || (t3822_p! > 99.0)) || (t3822_p! != t3822_p!.floorToDouble())) {
						this.report(5, value, "${AnimationReader.describe(value.value)} is not a number of replicas: write a whole number from 1 to 99, such as { API: 3 }", null, false);
						continue;
					}
					state.replicas = t3822_p!.toInt();
				} else {
					String? t3823_p;
					if ((((t3823_p = AnimationReader.scalar(value.value)) == "clear") || (t3823_p == "none")) || (t3823_p == "false")) {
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
		(String, List<String?>) t3825_t = (kind == 18) ? ("{ route: DB -> API -> Balancer, reason: disk full }", AnimationReader.CascadeKeys) : ("{ route: Balancer -> API, times: 3, backoff: true, succeeds: true }", AnimationReader.RetryKeys);
		String? form = t3825_t.$1;
		List<String?>? keys = t3825_t.$2;
		List<AnimationReaderNode> items = <AnimationReaderNode>[];
		if ((node.value.kind == 4) && (node.value.items.length > 0)) {
			for (int i = 0; i < node.value.items.length; i++) {
				items.add(this.item(node, i));
			}
		} else {
			items.add(node);
		}
		List<AnimationReaderNode> t3826_l = items;
		int t3827_n = t3826_l.length;
		for (int t3828_i = 0; t3828_i < t3827_n; t3828_i++) {
			AnimationReaderNode item = t3826_l[t3828_i];
			{
				AnimationReaderNode? route = null;
				AnimationReaderStateDraft state = AnimationReaderStateDraft();
				state.times = 3;
				bool valid = true;
				if (AnimationReader.scalar(item.value) != null) {
					route = item;
				} else if (item.value.kind == 5) {
					List<(String, AnimationReaderNode)> t3829_l = this.entries(item);
					int t3830_n = t3829_l.length;
					for (int t3831_i = 0; t3831_i < t3830_n; t3831_i++) {
						(String, AnimationReaderNode) t3832_e = t3829_l[t3831_i];
						String key = t3832_e.$1;
						AnimationReaderNode child = t3832_e.$2;
						{
							String t3833_s = key!;
							if (t3833_s == "route") {
								route = child;
							} else if ((t3833_s == "reason") && (kind == 18)) {
								String? reason = null;
								state.text = (((reason = AnimationReader.scalar(child.value)) != null) && (reason!.length > 0)) ? reason! : null;
								if (state.text == null) {
									this.report(5, child, "${AnimationReader.describe(child.value)} is not a reason: write a short text, such as disk full", null, false);
									valid = false;
								}
							} else if ((t3833_s == "times") && (kind == 19)) {
								double? t3836_p;
								if (((((t3836_p = AnimationReader.number(child.value)) != null) && (t3836_p! >= 1.0)) && (t3836_p! <= 10.0)) && (t3836_p! == t3836_p!.floorToDouble())) {
									state.times = t3836_p!.toInt();
								} else {
									this.report(5, child, "${AnimationReader.describe(child.value)} is not a number of attempts: write a whole number from 1 to 10", null, false);
									valid = false;
								}
							} else if (((t3833_s == "backoff") || (t3833_s == "succeeds")) && (kind == 19)) {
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
				AnimationReaderNode? t3837_p;
				if ((t3837_p = route) == null) {
					this.report(5, item, "the ${name} has no route: write a map such as ${form!}", null, false);
					continue;
				}
				String? text = null;
				if (((text = AnimationReader.scalar(t3837_p!.value)) == null) || (!AnimationScope.isRoute(text!))) {
					this.report(5, t3837_p!, "${AnimationReader.describe(t3837_p!.value)} is not a route: write the nodes it runs through, such as ${(kind == 18) ? "DB -> API" : "Balancer -> API"}", null, false);
					continue;
				}
				if (!valid) {
					continue;
				}
				List<AnimationReaderTargetDraft> targets = this.readTargets(t3837_p!, name, kind);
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
		List<AnimationReaderNode> t3840_l = items;
		int t3841_n = t3840_l.length;
		for (int t3842_i = 0; t3842_i < t3841_n; t3842_i++) {
			AnimationReaderNode item = t3840_l[t3842_i];
			{
				AnimationReaderNode routeNode = item;
				String? reason = null;
				if ((kind == 28) && (item.value.kind == 5)) {
					AnimationReaderNode? found = null;
					bool valid = true;
					List<(String, AnimationReaderNode)> t3843_l = this.entries(item);
					int t3844_n = t3843_l.length;
					for (int t3845_i = 0; t3845_i < t3844_n; t3845_i++) {
						(String, AnimationReaderNode) t3846_e = t3843_l[t3845_i];
						String key = t3846_e.$1;
						AnimationReaderNode child = t3846_e.$2;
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
					AnimationReaderNode? t3849_p;
					if ((t3849_p = found) == null) {
						this.report(5, item, "the try has no route: write a map such as ${example}", null, false);
						continue;
					}
					if (!valid) {
						continue;
					}
					routeNode = t3849_p!;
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
				AnimationReaderMessageDraft t3853_new = AnimationReaderMessageDraft();
				t3853_new.speed = (read[0]!.hops.length.toDouble()) + 0.5;
				actions.add(AnimationReaderActionDraft(kind, item, transitions, null, t3853_new));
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
		List<AnimationReaderNode> t3854_l = items;
		int t3855_n = t3854_l.length;
		for (int t3856_i = 0; t3856_i < t3855_n; t3856_i++) {
			AnimationReaderNode item = t3854_l[t3856_i];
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
					List<ScopeElement> t3861_l = found;
					int t3862_n = t3861_l.length;
					for (int t3863_i = 0; t3863_i < t3862_n; t3863_i++) {
						ScopeElement e = t3861_l[t3863_i];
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
			String t3864_l = text;
			int t3865_n = t3864_l.length;
			for (int t3866_i = 0; t3866_i < t3865_n; t3866_i++) {
				int c = t3864_l.codeUnitAt(t3866_i);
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
		List<AnimationReaderActionDraft> t3867_l = step.actions;
		int t3868_n = t3867_l.length;
		for (int t3869_i = 0; t3869_i < t3868_n; t3869_i++) {
			AnimationReaderActionDraft action = t3867_l[t3869_i];
			{
				List<AnimationReaderTargetDraft> t3870_l = action.targets;
				int t3871_n = t3870_l.length;
				for (int t3872_i = 0; t3872_i < t3871_n; t3872_i++) {
					AnimationReaderTargetDraft target = t3870_l[t3872_i];
					{
						List<ScopeElement> t3873_l = target.elements;
						int t3874_n = t3873_l.length;
						for (int t3875_i = 0; t3875_i < t3874_n; t3875_i++) {
							ScopeElement element = t3873_l[t3875_i];
							{
								read(element);
								if (action.kind == 10) {
									List<List<ScopeElement>> t3876_l = this._scope.levels(element, null);
									int t3877_n = t3876_l.length;
									for (int t3878_i = 0; t3878_i < t3877_n; t3878_i++) {
										List<ScopeElement> level = t3876_l[t3878_i];
										{
											ListMembers.forEach<ScopeElement>(level, (ScopeElement t3879_v) => read(t3879_v));
										}
									}
								}
							}
						}
					}
				}
			}
		}
		int? t3880_p;
		if (((t3880_p = step.state) != null) && (this._screenStates.length > 0)) {
			List<ScopeElement> t3881_l = this._screenStates[t3880_p!].scope.elements;
			int t3882_n = t3881_l.length;
			for (int t3883_i = 0; t3883_i < t3882_n; t3883_i++) {
				ScopeElement element = t3881_l[t3883_i];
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
			int? t3884_p;
			if (((t3884_p = steps[i].state) == null) || (t3884_p! == state)) {
				continue;
			}
			TimeSpan begin = begins[i]!;
			TimeSpan end = AnimationReader.add(begin, AnimationReader.min(AnimationReader.scale(AnimationReader.StateFade, this._pace), durations[i]!));
			for (int pass = 0; pass < 2; pass++) {
				int fading = (pass == 0) ? state : t3884_p!;
				double from = (pass == 0) ? 1.0 : 0.0;
				AnimationElement frame = this._screenStates[fading].frame.element;
				AnimationReaderTrackBuilder builder = frames[fading] = frames[fading] ?? (AnimationReaderTrackBuilder(frame.id, 0, steps[i].node, <AnimationElement>[frame]));
				builder.key(begin, MermaidValue.fromNumber(from), null);
				builder.key(end, MermaidValue.fromNumber(1.0 - from), "linear");
			}
			state = t3884_p!;
		}
		List<AnimationReaderTrackBuilder?> t3885_a = frames;
		int t3886_o = 0;
		int t3887_n = frames.length;
		for (int t3888_i = 0; t3888_i < t3887_n; t3888_i++) {
			AnimationReaderTrackBuilder? frame = t3885_a[t3886_o + t3888_i];
			{
				if (frame != null) {
					builders.add(frame!);
				}
			}
		}
	}

	void slideLevels(List<AnimationReaderStepDraft> steps, List<TimeSpan?> begins, List<TimeSpan?> durations, List<AnimationReaderTrackBuilder> builders) {
		List<AnimationReaderTrackBuilder?> opacity = List<AnimationReaderTrackBuilder?>.filled(this._drills.length, null);
		List<AnimationReaderTrackBuilder?> translate = List<AnimationReaderTrackBuilder?>.filled(this._drills.length, null);
		int level = 0;
		for (int i = 0; i < steps.length; i++) {
			int? t3889_p;
			if (((t3889_p = steps[i].drill) == null) || (t3889_p! == level)) {
				continue;
			}
			TimeSpan begin = begins[i]!;
			TimeSpan end = AnimationReader.add(begin, AnimationReader.min(AnimationReader.scale(AnimationReader.StateFade, this._pace), durations[i]!));
			double way = (this._drills[t3889_p!].depth > this._drills[level].depth) ? 1.0 : (-1.0);
			for (int pass = 0; pass < 2; pass++) {
				int moving = (pass == 0) ? level : t3889_p!;
				AnimationElement element = LevelDrill.elementOf(this._drills[moving]).element;
				AnimationReaderTrackBuilder fades = opacity[moving] = opacity[moving] ?? (AnimationReaderTrackBuilder(element.id, 0, steps[i].node, <AnimationElement>[element]));
				AnimationReaderTrackBuilder slides = translate[moving] = translate[moving] ?? (AnimationReaderTrackBuilder(element.id, 1, steps[i].node, <AnimationElement>[element]));
				double from = (pass == 0) ? 1.0 : 0.0;
				fades.key(begin, MermaidValue.fromNumber(from), null);
				fades.key(end, MermaidValue.fromNumber(1.0 - from), "linear");
				double start = (pass == 0) ? 0.0 : (way * 32.0);
				double stop = (pass == 0) ? ((-way) * 32.0) : 0.0;
				slides.key(begin, AnimationReader.point(start, 0.0), null);
				slides.key(end, AnimationReader.point(stop, 0.0), "ease-out");
			}
			level = t3889_p!;
		}
		for (int i = 0; i < this._drills.length; i++) {
			AnimationReaderTrackBuilder? fades = null;
			if ((fades = opacity[i]) != null) {
				builders.add(fades!);
				builders.add(translate[i]!);
			}
		}
	}

	int? readDrill(AnimationReaderNode node) {
		LevelDrill? drill = null;
		if ((drill = this._scope.drill) == null) {
			this.report(4, node, "drill walks the levels of an OpenAPI spec or a data document, and a ${this._scope.typeName} has none: write ${this._scope.screen ? "show, hide, highlight, focus, callout, badge, mark, clear, type or press" : "show, hide, highlight, travel, flow, mark, badge, count, fill, clear, focus, callout, group, because, hang, fail, cut, restore, cascade, retry, scale, recover, ghost, ping, stream, draw, erase, run, try, play, note, sweep, move, expand, set or trace"}", null, true);
			return null;
		}
		String? focus = null;
		if ((focus = AnimationReader.scalar(node.value)) == null) {
			this.report(5, node, "${AnimationReader.describe(node.value)} is not a trail: write the trail of a level, its rows' keys with > between them, such as drill: '/plans > GET'", null, false);
			return null;
		}
		List<String?> why = List<String?>.filled(1, null);
		LevelTrail? trail = null;
		if ((trail = drill!.resolve(focus!, why)) == null) {
			this.report(1, node, "'${focus!}' names no level of the ${this._scope.typeName}: ${why[0] ?? ""}", null, false);
			return null;
		}
		return this.drillIndex(trail!);
	}

	int drillIndex(LevelTrail trail) {
		if (this._drills.length == 0) {
			this._drills.add(LevelTrail.top(this._scope.drill!.tree));
		}
		String id = LevelDrill.idOf(trail);
		for (int i = 0; i < this._drills.length; i++) {
			if (LevelDrill.idOf(this._drills[i]) == id) {
				return i;
			}
		}
		this._drills.add(trail);
		return this._drills.length - 1;
	}

	List<int> tourLevels() {
		LevelTrail top = LevelTrail.top(this._scope.drill!.tree);
		List<int> levels = <int>[this.drillIndex(top)];
		List<LevelRow> t3894_l = top.level.rows;
		int t3895_n = t3894_l.length;
		for (int t3896_i = 0; t3896_i < t3895_n; t3896_i++) {
			LevelRow row = t3894_l[t3896_i];
			{
				this._checkpoint.check(0, 0);
				LevelTrail? trail = null;
				if ((trail = top.drill(row)) != null) {
					levels.add(this.drillIndex(trail!));
				}
			}
		}
		return levels;
	}

	void showInside(List<AnimationReaderStepDraft> steps) {
		Set<String> named = <String>{};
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
						if (((t3904_p = action.kind) == 0) || (t3904_p == 1)) {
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
		List<AnimationReaderStepDraft> t3911_l = steps;
		int t3912_n = t3911_l.length;
		for (int t3913_i = 0; t3913_i < t3912_n; t3913_i++) {
			AnimationReaderStepDraft step = t3911_l[t3913_i];
			{
				List<AnimationReaderActionDraft> t3914_l = step.actions;
				int t3915_n = t3914_l.length;
				for (int t3916_i = 0; t3916_i < t3915_n; t3916_i++) {
					AnimationReaderActionDraft action = t3914_l[t3916_i];
					{
						int t3917_p;
						if (!(((t3917_p = action.kind) == 0) || (t3917_p == 1))) {
							continue;
						}
						List<ScopeElement> inside = <ScopeElement>[];
						Set<String> taken = <String>{};
						List<AnimationReaderTargetDraft> t3918_l = action.targets;
						int t3919_n = t3918_l.length;
						for (int t3920_i = 0; t3920_i < t3919_n; t3920_i++) {
							AnimationReaderTargetDraft target = t3918_l[t3920_i];
							{
								List<ScopeElement> t3921_l = target.elements;
								int t3922_n = t3921_l.length;
								for (int t3923_i = 0; t3923_i < t3922_n; t3923_i++) {
									ScopeElement element = t3921_l[t3923_i];
									{
										taken.add(element.element.id);
									}
								}
							}
						}
						List<AnimationReaderTargetDraft> t3924_l = action.targets;
						int t3925_n = t3924_l.length;
						for (int t3926_i = 0; t3926_i < t3925_n; t3926_i++) {
							AnimationReaderTargetDraft target = t3924_l[t3926_i];
							{
								List<ScopeElement> t3927_l = target.elements;
								int t3928_n = t3927_l.length;
								for (int t3929_i = 0; t3929_i < t3928_n; t3929_i++) {
									ScopeElement element = t3927_l[t3929_i];
									{
										List<List<ScopeElement>> t3930_l = this._scope.levels(element, named);
										int t3931_n = t3930_l.length;
										for (int t3932_i = 0; t3932_i < t3931_n; t3932_i++) {
											List<ScopeElement> level = t3930_l[t3932_i];
											{
												List<ScopeElement> t3933_l = level;
												int t3934_n = t3933_l.length;
												for (int t3935_i = 0; t3935_i < t3934_n; t3935_i++) {
													ScopeElement held = t3933_l[t3935_i];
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
			int? t3938_p;
			if ((t3938_p = message!.role) != null) {
				AnimationToken recoloured = (carried ?? (AnimationToken("", null))).copy();
				recoloured.role = t3938_p!;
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
			List<AnimationReaderActionDraft> t3939_l = steps[i].actions;
			int t3940_n = t3939_l.length;
			for (int t3941_i = 0; t3941_i < t3940_n; t3941_i++) {
				AnimationReaderActionDraft action = t3939_l[t3941_i];
				{
					int t3942_p;
					if (((((t3942_p = action.kind) == 2) || (t3942_p == 14)) || (t3942_p == 15)) || ((action.kind == 5) && (!action.state!.clear))) {
						List<AnimationReaderTargetDraft> t3943_l = action.targets;
						int t3944_n = t3943_l.length;
						for (int t3945_i = 0; t3945_i < t3944_n; t3945_i++) {
							AnimationReaderTargetDraft target = t3943_l[t3945_i];
							{
								List<ScopeElement> t3946_l = target.elements;
								int t3947_n = t3946_l.length;
								for (int t3948_i = 0; t3948_i < t3947_n; t3948_i++) {
									ScopeElement element = t3946_l[t3948_i];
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
						List<AnimationReaderTargetDraft> t3949_l = action.targets;
						int t3950_n = t3949_l.length;
						for (int t3951_i = 0; t3951_i < t3950_n; t3951_i++) {
							AnimationReaderTargetDraft target = t3949_l[t3951_i];
							{
								List<ScopeElement> t3952_l = target.elements;
								int t3953_n = t3952_l.length;
								for (int t3954_i = 0; t3954_i < t3953_n; t3954_i++) {
									ScopeElement element = t3952_l[t3954_i];
									{
										if (element.element.kind == 0) {
											dictionaryTryAdd(visible, AnimationReader.targetOf(element), false);
										}
									}
								}
							}
						}
					}
					List<AnimationReaderTargetDraft> t3955_l = action.targets;
					int t3956_n = t3955_l.length;
					for (int t3957_i = 0; t3957_i < t3956_n; t3957_i++) {
						AnimationReaderTargetDraft target = t3955_l[t3957_i];
						{
							int t3958_p;
							if (((t3958_p = action.kind) == 0) || (t3958_p == 1)) {
								dictionaryTryAdd(visible, target.target, action.kind == 1);
							} else if (action.kind == 2) {
								highlighted[i]!.add(target.target);
								pulsed[i]!.add(target.target);
							} else if (action.kind == 21) {
								List<AnimationReaderTargetDraft> t3959_l = this.each(target);
								int t3960_n = t3959_l.length;
								for (int t3961_i = 0; t3961_i < t3960_n; t3961_i++) {
									AnimationReaderTargetDraft each = t3959_l[t3961_i];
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
			List<ScopeElement> t3962_l = this._scope.elements;
			int t3963_n = t3962_l.length;
			for (int t3964_i = 0; t3964_i < t3963_n; t3964_i++) {
				ScopeElement e = t3962_l[t3964_i];
				{
					if ((e.element.kind == 2) && (e.to == id)) {
						into.add(e);
					}
				}
			}
			List<AnimationReaderTargetDraft> links = this.targets(into);
			TimeSpan landing = start;
			if (links.length > 0) {
				List<AnimationReaderTargetDraft> t3965_l = links;
				int t3966_n = t3965_l.length;
				for (int t3967_i = 0; t3967_i < t3966_n; t3967_i++) {
					AnimationReaderTargetDraft link = t3965_l[t3967_i];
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
			(double, double)? t3968_p = null;
			if ((!slice.pullOnly) || ((t3968_p = slice.pull) == null)) {
				return;
			}
			AnimationReaderTrackBuilder slide = mergedFn(AnimationReaderTargetDraft(AnimationReader.targetOf(slice), <ScopeElement>[slice], null, 0, false), 1, origin);
			MermaidValue outside = AnimationReader.out(t3968_p!, 40.0);
			slide.set(begin, show_ ? outside : (slide.valueAt(begin) ?? AnimationReader.out(t3968_p!, 0.0)), null);
			slide.set(half, show_ ? AnimationReader.out(t3968_p!, 0.0) : outside, "ease-out");
		}
		void pullOut(ScopeElement slice, AnimationReaderNode origin, int i, bool pulse) {
			(double, double)? t3969_p = null;
			if ((!slice.pullOnly) || ((t3969_p = slice.pull) == null)) {
				return;
			}
			String id = AnimationReader.targetOf(slice);
			TimeSpan begin = begins[i]!;
			TimeSpan half = AnimationReader.add(begin, AnimationReader.half(durations[i]!));
			AnimationReaderTrackBuilder pull = mergedFn(AnimationReaderTargetDraft(id, <ScopeElement>[slice], null, 0, false), 1, origin);
			if ((i == 0) || (!pulled[i - 1]!.contains(id))) {
				pull.set(begin, pull.valueAt(begin) ?? AnimationReader.out(t3969_p!, 0.0), null);
			}
			if (pulse) {
				pull.set(AnimationReader.add(begin, AnimationReader.quarter(durations[i]!)), AnimationReader.out(t3969_p!, 15.0), "ease-out");
				pull.set(half, AnimationReader.out(t3969_p!, 10.0), "ease-in-out");
			} else {
				pull.set(half, AnimationReader.out(t3969_p!, 10.0), "ease-out");
			}
			if ((i + 1) < steps.length) {
				pull.set(begins[i + 1]!, AnimationReader.out(t3969_p!, 10.0), null);
				if (!pulled[i + 1]!.contains(id)) {
					pull.set(AnimationReader.add(begins[i + 1]!, AnimationReader.quarter(durations[i + 1]!)), AnimationReader.out(t3969_p!, 0.0), "ease-in-out");
				}
			}
		}
		bool pullsOut(AnimationReaderTargetDraft node, AnimationReaderNode origin, int i) {
			if ((node.elements.length == 0) || (!node.elements.every((ScopeElement e) => e.pullOnly))) {
				return false;
			}
			List<ScopeElement> t3970_l = node.elements;
			int t3971_n = t3970_l.length;
			for (int t3972_i = 0; t3972_i < t3971_n; t3972_i++) {
				ScopeElement slice = t3970_l[t3972_i];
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
			List<AnimationReaderTargetDraft> t3975_l = action.targets;
			int t3976_n = t3975_l.length;
			for (int t3977_i = 0; t3977_i < t3976_n; t3977_i++) {
				AnimationReaderTargetDraft target = t3975_l[t3977_i];
				{
					listAddRange(links, this.each(target));
				}
			}
			List<AnimationReaderTrackBuilder> roles = <AnimationReaderTrackBuilder>[];
			List<AnimationReaderTargetDraft> t3978_l = links;
			int t3979_n = t3978_l.length;
			for (int t3980_i = 0; t3980_i < t3979_n; t3980_i++) {
				AnimationReaderTargetDraft l = t3978_l[t3980_i];
				{
					roles.add(stateFn(l, 8, action.node, begin));
				}
			}
			List<MermaidValue> rolesBefore = <MermaidValue>[];
			List<AnimationReaderTrackBuilder> t3981_l = roles;
			int t3982_n = t3981_l.length;
			for (int t3983_i = 0; t3983_i < t3982_n; t3983_i++) {
				AnimationReaderTrackBuilder r = t3981_l[t3983_i];
				{
					rolesBefore.add(r.valueAt(begin) ?? AnimationReader.none);
				}
			}
			double unit = 0.0;
			for (int k = 0; k < times; k++) {
				bool last = (k + 1) == times;
				String counted = "${k + 1}/${times}";
				badge.set(atFn(unit), AnimationReader.badgeValue(counted, 2), null);
				List<AnimationReaderTargetDraft> t3984_l = action.targets;
				int t3985_n = t3984_l.length;
				for (int t3986_i = 0; t3986_i < t3985_n; t3986_i++) {
					AnimationReaderTargetDraft hop = t3984_l[t3986_i];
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
			List<AnimationReaderTargetDraft> t3988_l = this.targets(links);
			int t3989_n = t3988_l.length;
			for (int t3990_i = 0; t3990_i < t3989_n; t3990_i++) {
				AnimationReaderTargetDraft link = t3988_l[t3990_i];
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
				List<AnimationReaderTargetDraft> t3991_l = failure[0]!.cuts;
				int t3992_n = t3991_l.length;
				for (int t3993_i = 0; t3993_i < t3992_n; t3993_i++) {
					AnimationReaderTargetDraft link = t3991_l[t3993_i];
					{
						restore(link, origin, begin, half);
					}
				}
				List<AnimationReaderTargetDraft> t3994_l = failure[0]!.links;
				int t3995_n = t3994_l.length;
				for (int t3996_i = 0; t3996_i < t3995_n; t3996_i++) {
					AnimationReaderTargetDraft link = t3994_l[t3996_i];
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
			List<AnimationReaderTargetDraft> t3997_l = action.targets;
			int t3998_n = t3997_l.length;
			for (int t3999_i = 0; t3999_i < t3998_n; t3999_i++) {
				AnimationReaderTargetDraft hop = t3997_l[t3999_i];
				{
					TimeSpan hopBegin = AnimationReader.add(begin, TimeSpan.fromTicks((share * (hop.hop.toDouble())).toInt()));
					TimeSpan arrived = AnimationReader.add(begin, TimeSpan.fromTicks((share * ((hop.hop + 1).toDouble())).toInt()));
					builders.add(AnimationReader.travelBuilder(hop, action.node, hopBegin, TimeSpan.subtraction(arrived, hopBegin), true, null, true, null, null, 0, null, null));
					AnimationReaderFailure reached = failureOf(AnimationReader.targetOf(route.hops[hop.hop].to));
					List<AnimationReaderTargetDraft> t4000_l = this.each(hop);
					int t4001_n = t4000_l.length;
					for (int t4002_i = 0; t4002_i < t4001_n; t4002_i++) {
						AnimationReaderTargetDraft link = t4000_l[t4002_i];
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
			AnimationReaderTargetDraft t4004_p;
			List<AnimationReaderTargetDraft> t4003_p;
			AnimationReaderTargetDraft? next = (AnimationReader.takes(state.element.kind, 8) && (((t4003_p = this.targets(<ScopeElement>[state])) != null) && ((t4003_p.length == 1) && ((identical(t4004_p = t4003_p[0], t4004_p)) || true)))) ? t4004_p : null;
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
			List<AnimationReaderTargetDraft> t4005_l = action.targets;
			int t4006_n = t4005_l.length;
			for (int t4007_i = 0; t4007_i < t4006_n; t4007_i++) {
				AnimationReaderTargetDraft hop = t4005_l[t4007_i];
				{
					(TimeSpan, TimeSpan) t4008_t = AnimationReader.part(begin, moving, hop.hop, action.targets.length);
					TimeSpan start = t4008_t.$1;
					TimeSpan length = t4008_t.$2;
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
			List<ScopeElement> t4010_l = target.elements;
			int t4011_n = t4010_l.length;
			for (int t4012_i = 0; t4012_i < t4011_n; t4012_i++) {
				ScopeElement e = t4010_l[t4012_i];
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
			List<ScopeElement> t4013_l = action.targets[0].elements;
			int t4014_n = t4013_l.length;
			for (int t4015_i = 0; t4015_i < t4014_n; t4015_i++) {
				ScopeElement e = t4013_l[t4015_i];
				{
					List<(double, double)?> span = List<(double, double)?>.filled(1, null);
					if (((dictionaryTryGetValue<String, (double, double)>(plan.tasks, e.element.id, span, (0.0, 0.0))) && (span[0]!.$1 >= math.min(from, to))) && (span[0]!.$1 < math.max(from, to))) {
						swept.add(e);
					}
				}
			}
			JsSort.sort<ScopeElement>(swept, (ScopeElement a, ScopeElement b) => NumberCompare.compareToDoubleDouble((dictionaryGet<String, (double, double)>(plan.tasks, a.element.id)).$1, (dictionaryGet<String, (double, double)>(plan.tasks, b.element.id)).$1).toDouble());
			List<String> reached = <String>[];
			List<ScopeElement> t4016_l = swept;
			int t4017_n = t4016_l.length;
			for (int t4018_i = 0; t4018_i < t4017_n; t4018_i++) {
				ScopeElement e = t4016_l[t4018_i];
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
			List<AnimationReaderTargetDraft> t4019_l = this.targets(AnimationReader.elementsOf(action.targets));
			int t4020_n = t4019_l.length;
			for (int t4021_i = 0; t4021_i < t4020_n; t4021_i++) {
				AnimationReaderTargetDraft card = t4019_l[t4021_i];
				{
					String id = card.elements[0].element.id;
					String? from = null;
					if (((from = (columns[id]) ?? board.columnOf(id)) == null) || (from! == to.element.id)) {
						continue;
					}
					AnimationReaderTrackBuilder slide = mergedFn(card, 21, action.node);
					if ((slide.keys.length == 0) || TimeSpan.lessThan(slide.lastKey, begin)) {
						ScopeElement? standing = null;
						List<ScopeElement> t4023_l = board.columns;
						int t4024_n = t4023_l.length;
						for (int t4025_i = 0; t4025_i < t4024_n; t4025_i++) {
							ScopeElement column = t4023_l[t4025_i];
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
				List<AnimationReaderActionDraft> t4026_l = steps[s].actions;
				int t4027_n = t4026_l.length;
				for (int t4028_i = 0; t4028_i < t4027_n; t4028_i++) {
					AnimationReaderActionDraft expand = t4026_l[t4028_i];
					{
						if (expand.kind != 33) {
							continue;
						}
						List<AnimationReaderTargetDraft> t4029_l = expand.targets;
						int t4030_n = t4029_l.length;
						for (int t4031_i = 0; t4031_i < t4030_n; t4031_i++) {
							AnimationReaderTargetDraft target = t4029_l[t4031_i];
							{
								List<ScopeElement> t4032_l = target.elements;
								int t4033_n = t4032_l.length;
								for (int t4034_i = 0; t4034_i < t4033_n; t4034_i++) {
									ScopeElement e = t4032_l[t4034_i];
									{
										later.add(e.element.id);
									}
								}
							}
						}
					}
				}
			}
			List<ScopeElement> t4035_l = AnimationReader.nodesOf(AnimationReader.elementsOf(action.targets));
			int t4036_n = t4035_l.length;
			for (int t4037_i = 0; t4037_i < t4036_n; t4037_i++) {
				ScopeElement node = t4035_l[t4037_i];
				{
					List<List<ScopeElement>> levels = this._scope.levels(node, later);
					for (int k = 0; k < levels.length; k++) {
						(TimeSpan, TimeSpan) t4038_t = AnimationReader.part(begin, duration, k, levels.length);
						TimeSpan start = t4038_t.$1;
						TimeSpan length = t4038_t.$2;
						List<AnimationReaderTargetDraft> t4039_l = this.targets(levels[k]);
						int t4040_n = t4039_l.length;
						for (int t4041_i = 0; t4041_i < t4040_n; t4041_i++) {
							AnimationReaderTargetDraft target = t4039_l[t4041_i];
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
			List<AnimationReaderActionDraft> t4042_l = step.actions;
			int t4043_n = t4042_l.length;
			for (int t4044_i = 0; t4044_i < t4043_n; t4044_i++) {
				AnimationReaderActionDraft action = t4042_l[t4044_i];
				{
					if (action.kind == 3) {
						List<AnimationReaderTargetDraft> t4045_l = action.targets;
						int t4046_n = t4045_l.length;
						for (int t4047_i = 0; t4047_i < t4046_n; t4047_i++) {
							AnimationReaderTargetDraft target = t4045_l[t4047_i];
							{
								travelled.add(target.target);
							}
						}
					}
				}
			}
			Map<String, TimeSpan> landed = <String, TimeSpan>{};
			List<AnimationReaderActionDraft> t4048_l = step.actions;
			int t4049_n = t4048_l.length;
			for (int t4050_i = 0; t4050_i < t4049_n; t4050_i++) {
				AnimationReaderActionDraft play = t4048_l[t4050_i];
				{
					if (play.kind != 29) {
						continue;
					}
					List<AnimationReaderTargetDraft> each = this.targets(AnimationReader.elementsOf(play.targets));
					for (int k = 0; k < each.length; k++) {
						(TimeSpan, TimeSpan) t4051_t = AnimationReader.part(begin, duration, k, each.length);
						TimeSpan start = t4051_t.$1;
						TimeSpan length = t4051_t.$2;
						dictionaryTryAdd(landed, each[k].target, AnimationReader.add(start, AnimationReader.half(length)));
					}
				}
			}
			List<AnimationReaderActionDraft> t4052_l = step.actions;
			int t4053_n = t4052_l.length;
			for (int t4054_i = 0; t4054_i < t4053_n; t4054_i++) {
				AnimationReaderActionDraft action = t4052_l[t4054_i];
				{
					int t4055_p;
					if (((t4055_p = action.kind) == 36) || (t4055_p == 37)) {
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
					AnimationReaderStateDraft? t4056_p = null;
					if ((action.kind == 10) && (((t4056_p = action.state) != null) && (t4056_p!.all == true))) {
						List<AnimationReaderTrackBuilder> t4058_l = builders;
						int t4059_n = t4058_l.length;
						for (int t4060_i = 0; t4060_i < t4059_n; t4060_i++) {
							AnimationReaderTrackBuilder lifted = t4058_l[t4060_i];
							{
								MermaidValue? t4061_p = null;
								if (((lifted.property == 12) && (lifted.keys.length > 0)) && (!((((t4061_p = lifted.keys[lifted.keys.length - 1].getItem("value")) != null) && (t4061_p!.kind == 3)) && (t4061_p!.string == "none")))) {
									lifted.set(begin, AnimationReader.none, null);
								}
							}
						}
						continue;
					}
					if (action.kind == 29) {
						List<AnimationReaderTargetDraft> each = this.targets(AnimationReader.elementsOf(action.targets));
						for (int k = 0; k < each.length; k++) {
							(TimeSpan, TimeSpan) t4064_t = AnimationReader.part(begin, duration, k, each.length);
							TimeSpan start = t4064_t.$1;
							TimeSpan length = t4064_t.$2;
							if (each[k].elements[0].element.kind == 0) {
								land(each[k], action.node, start, length);
								continue;
							}
							builders.add(AnimationReader.travelBuilder(each[k], action.node, start, length, false, null, false, null, null, 0, null, 0));
						}
						continue;
					}
					int t4065_p;
					if ((((t4065_p = action.kind) == 12) || (t4065_p == 13)) || (t4065_p == 30)) {
						int t4066_s;
						int property = ((t4066_s = action.kind) == 12) ? 14 : ((t4066_s == 30) ? 19 : 15);
						List<AnimationElement> elements = <AnimationElement>[];
						Set<AnimationElement> seen = <AnimationElement>{};
						List<AnimationReaderTargetDraft> t4067_l = action.targets;
						int t4068_n = t4067_l.length;
						for (int t4069_i = 0; t4069_i < t4068_n; t4069_i++) {
							AnimationReaderTargetDraft target = t4067_l[t4069_i];
							{
								List<ScopeElement> t4070_l = target.elements;
								int t4071_n = t4070_l.length;
								for (int t4072_i = 0; t4072_i < t4071_n; t4072_i++) {
									ScopeElement e = t4070_l[t4072_i];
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
							List<AnimationReaderTargetDraft> t4074_l = action.targets;
							int t4075_n = t4074_l.length;
							for (int t4076_i = 0; t4076_i < t4075_n; t4076_i++) {
								AnimationReaderTargetDraft target = t4074_l[t4076_i];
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
					(AnimationToken?, AnimationToken?) t4077_t = tokens(action.message);
					AnimationToken? token = t4077_t.$1;
					AnimationToken? becomes = t4077_t.$2;
					List<AnimationReaderTargetDraft> t4078_l = action.targets;
					int t4079_n = t4078_l.length;
					for (int t4080_i = 0; t4080_i < t4079_n; t4080_i++) {
						AnimationReaderTargetDraft target = t4078_l[t4080_i];
						{
							int t4081_s = action.kind;
							if (t4081_s == 14) {
								List<AnimationReaderTargetDraft> t4082_l = this.each(target);
								int t4083_n = t4082_l.length;
								for (int t4084_i = 0; t4084_i < t4083_n; t4084_i++) {
									AnimationReaderTargetDraft node = t4082_l[t4084_i];
									{
										double waited = MathRound.roundDouble(TimeSpan.fromTicks(((duration.ticks.toDouble()) * 0.75).toInt()).totalMilliseconds);
										if (!pullsOut(node, action.node, i)) {
											stateFn(node, 8, action.node, begin).set(begin, AnimationReader.roleValue(2), null);
										}
										AnimationReaderTrackBuilder wait = stateFn(node, 10, action.node, begin);
										wait.set(begin, AnimationReader.countValue(0.0, "ms", 2), null);
										wait.key(AnimationReader.add(begin, TimeSpan.fromTicks(((duration.ticks.toDouble()) * 0.75).toInt())), AnimationReader.countValue(waited, "ms", 2), "linear");
										AnimationReaderStateMemory stalled = memoryFn(node.target);
										double t4085_d = waited;
										stalled.count = t4085_d;
										stalled.unit = "ms";
										failureOf(node.target).hung = true;
									}
								}
							} else if (t4081_s == 15) {
								List<AnimationReaderTargetDraft> t4086_l = this.each(target);
								int t4087_n = t4086_l.length;
								for (int t4088_i = 0; t4088_i < t4087_n; t4088_i++) {
									AnimationReaderTargetDraft node = t4086_l[t4088_i];
									{
										fail(node, action.node, begin, half, action.state!.text, true, pullsOut(node, action.node, i));
									}
								}
							} else if (t4081_s == 16) {
								List<AnimationReaderTargetDraft> t4089_l = this.each(target);
								int t4090_n = t4089_l.length;
								for (int t4091_i = 0; t4091_i < t4090_n; t4091_i++) {
									AnimationReaderTargetDraft link = t4089_l[t4091_i];
									{
										cutFn(link, action.node, begin, half);
									}
								}
							} else if (t4081_s == 17) {
								List<AnimationReaderTargetDraft> t4092_l = this.each(target);
								int t4093_n = t4092_l.length;
								for (int t4094_i = 0; t4094_i < t4093_n; t4094_i++) {
									AnimationReaderTargetDraft link = t4092_l[t4094_i];
									{
										restore(link, action.node, begin, half);
									}
								}
							} else if (t4081_s == 20) {
								List<AnimationReaderTargetDraft> t4095_l = this.each(target);
								int t4096_n = t4095_l.length;
								for (int t4097_i = 0; t4097_i < t4096_n; t4097_i++) {
									AnimationReaderTargetDraft node = t4095_l[t4097_i];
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
							} else if (t4081_s == 21) {
								List<AnimationReaderTargetDraft> t4098_l = this.each(target);
								int t4099_n = t4098_l.length;
								for (int t4100_i = 0; t4100_i < t4099_n; t4100_i++) {
									AnimationReaderTargetDraft node = t4098_l[t4100_i];
									{
										recover(node, action.node, i);
									}
								}
							} else if (t4081_s == 22) {
								List<AnimationReaderTargetDraft> t4101_l = this.each(target);
								int t4102_n = t4101_l.length;
								for (int t4103_i = 0; t4103_i < t4102_n; t4103_i++) {
									AnimationReaderTargetDraft element = t4101_l[t4103_i];
									{
										ghost(element, action.node, begin, half, !action.state!.clear);
									}
								}
							} else if (t4081_s == 10) {
								AnimationReaderTrackBuilder focus = stateFn(target, 12, action.node, begin);
								focus.set(begin, MermaidValue.fromString(action.state!.close ? "close" : "on"), null);
								if (!last) {
									focus.key(begins[i + 1]!, AnimationReader.none, null);
								} else if (action.state!.endsWithStep) {
									TimeSpan lifted = TimeSpan.subtraction(AnimationReader.add(begin, duration), FocusLowering.Fade);
									focus.key(TimeSpan.greaterThan(lifted, half) ? lifted : half, AnimationReader.none, null);
								}
							} else if (t4081_s == 11) {
								AnimationReaderTrackBuilder callout = stateFn(target, 13, action.node, begin);
								callout.set(begin, AnimationReader.noteValue("text", action.state!.text, action.state!.role), null);
								if (!last) {
									callout.key(begins[i + 1]!, AnimationReader.none, null);
								}
							} else if ((t4081_s == 0) || (t4081_s == 1)) {
								bool show_ = action.kind == 0;
								if ((dictionaryGet<String, bool>(visible, target.target)) != show_) {
									visible[target.target] = show_;
									AnimationReaderTrackBuilder fade = mergedFn(target, 0, action.node);
									fade.key(begin, MermaidValue.fromNumber((show_ ? 0 : 1).toDouble()), null);
									fade.key(half, MermaidValue.fromNumber((show_ ? 1 : 0).toDouble()), "ease-out");
									List<ScopeElement> t4104_l = target.elements;
									int t4105_n = t4104_l.length;
									for (int t4106_i = 0; t4106_i < t4105_n; t4106_i++) {
										ScopeElement slid = t4104_l[t4106_i];
										{
											slideFn(slid, action.node, begin, half, show_);
										}
									}
								}
							} else if (t4081_s == 2) {
								List<ScopeElement> t4107_l = target.elements;
								int t4108_n = t4107_l.length;
								for (int t4109_i = 0; t4109_i < t4108_n; t4109_i++) {
									ScopeElement slice = t4107_l[t4109_i];
									{
										pullOut(slice, action.node, i, true);
									}
								}
								if (target.elements.any((ScopeElement e) {
									int t4110_p;
									return (!(((t4110_p = e.element.kind) == 2) || (t4110_p == 4))) && (!e.pullOnly);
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
							} else if ((((t4081_s == 3) || (t4081_s == 24)) || (t4081_s == 25)) || (t4081_s == 26)) {
								builders.add(AnimationReader.messageBuilder(action, target, token, becomes, begin, duration, bases[i]!, total));
							} else if (t4081_s == 5) {
								MermaidValue role = action.state!.clear ? AnimationReader.none : MermaidValue.fromString(AnimationReader.RoleNames[action.state!.role!]!);
								List<ScopeElement> t4111_l = target.elements;
								int t4112_n = t4111_l.length;
								for (int t4113_i = 0; t4113_i < t4112_n; t4113_i++) {
									ScopeElement slice = t4111_l[t4113_i];
									{
										if (!action.state!.clear) {
											pullOut(slice, action.node, i, false);
										}
									}
								}
								List<AnimationReaderTargetDraft> t4114_l = ((landed.length > 0) && target.elements.any((ScopeElement e) => landed.containsKey(AnimationReader.targetOf(e)))) ? this.each(target) : (<AnimationReaderTargetDraft>[target]);
								int t4115_n = t4114_l.length;
								for (int t4116_i = 0; t4116_i < t4115_n; t4116_i++) {
									AnimationReaderTargetDraft marked = t4114_l[t4116_i];
									{
										if (marked.elements.every((ScopeElement e) => e.pullOnly)) {
											continue;
										}
										TimeSpan at = dictionaryGetValueOrDefault<String, TimeSpan>(landed, marked.target, begin);
										stateFn(marked, 8, action.node, at).set(at, role, null);
									}
								}
							} else if (t4081_s == 6) {
								stateFn(target, 9, action.node, begin).set(begin, AnimationReader.badgeValue(action.state!.text!, action.state!.role), null);
							} else if (t4081_s == 7) {
								AnimationReaderStateMemory counted = memoryFn(target.target);
								double from = action.state!.from ?? (counted.count ?? 0.0);
								double to = action.state!.to!;
								String unit = action.state!.unit ?? counted.unit;
								AnimationReaderTrackBuilder counter = stateFn(target, 10, action.node, begin);
								counter.set(begin, AnimationReader.countValue(from, unit, action.state!.role), null);
								counter.key(half, AnimationReader.countValue(to, unit, action.state!.role), "ease-out");
								double t4117_d = to;
								String t4118_d = unit;
								counted.count = t4117_d;
								counted.unit = t4118_d;
							} else if (t4081_s == 34) {
								List<AnimationReaderTargetDraft> t4119_l = this.each(target);
								int t4120_n = t4119_l.length;
								for (int t4121_i = 0; t4121_i < t4120_n; t4121_i++) {
									AnimationReaderTargetDraft bar = t4119_l[t4121_i];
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
							} else if (t4081_s == 8) {
								AnimationReaderStateMemory metered = memoryFn(target.target);
								int slots = action.state!.slots ?? (metered.slots ?? 8);
								int filled = math.min(action.state!.filled!, slots);
								AnimationReaderTrackBuilder meter = stateFn(target, 11, action.node, begin);
								meter.set(begin, AnimationReader.meterValue(((metered.slots != null) && (metered.slots! == slots)) ? (metered.filled ?? 0) : 0, slots), null);
								meter.key(half, AnimationReader.meterValue(filled, slots), "ease-out");
								int t4122_d = filled;
								int t4123_d = slots;
								metered.filled = t4122_d;
								metered.slots = t4123_d;
							} else if (t4081_s == 9) {
								Int32List t4124_a = Int32List.fromList([8, 9, 10, 11]);
								int t4125_o = 0;
								int t4126_n = t4124_a.length;
								for (int t4127_i = 0; t4127_i < t4126_n; t4127_i++) {
									int property = t4124_a[t4125_o + t4127_i];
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
		if (this._drills.length > 1) {
			this.slideLevels(steps, begins, durations, builders);
		}
		if (walk != null) {
			this.walkTracks(steps, begins, durations, walk!, builders);
		}
		List<AnimationReaderGeneratedTrack> generated = <AnimationReaderGeneratedTrack>[];
		List<AnimationReaderTrackBuilder> t4131_l = builders;
		int t4132_n = t4131_l.length;
		for (int t4133_i = 0; t4133_i < t4132_n; t4133_i++) {
			AnimationReaderTrackBuilder builder = t4131_l[t4133_i];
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
		List<ScopeElement> t4137_l = hop.links;
		int t4138_n = t4137_l.length;
		for (int t4139_i = 0; t4139_i < t4138_n; t4139_i++) {
			ScopeElement l = t4137_l[t4139_i];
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
		(double, double) t4146_t = (message == null) ? (0.0, 1.0) : message!.window;
		double windowStart = t4146_t.$1;
		double windowLength = t4146_t.$2;
		TimeSpan start = AnimationReader.add(begin, AnimationReader.scale(span, windowStart));
		TimeSpan length = AnimationReader.scale(span, windowLength);
		(TimeSpan, TimeSpan) t4147_t = AnimationReader.part(start, length, target.share.index, target.share.count);
		start = t4147_t.$1;
		length = t4147_t.$2;
		ScopeRoute? route = null;
		(int, int) t4149_t = ((route = target.route) != null) ? (target.hop, route!.hops.length) : (0, 1);
		int hop = t4149_t.$1;
		int hops = t4149_t.$2;
		(TimeSpan, TimeSpan) t4150_t = AnimationReader.part(start, length, hop, hops);
		start = t4150_t.$1;
		length = t4150_t.$2;
		TimeSpan until = AnimationReader.add(begin, duration);
		if (action.kind == 24) {
			return message!.always ? AnimationReader.travelBuilder(target, action.node, TimeSpan.zero, total, false, null, false, null, null, 0, message!.rate, null) : AnimationReader.travelBuilder(target, action.node, start, length, false, null, false, null, null, 0, message!.rate, null);
		}
		int t4151_p;
		if (((t4151_p = action.kind) == 25) || (t4151_p == 26)) {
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
				AnimationToken t4153_d = becomes!;
				token = t4153_d;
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
			MermaidValue t4155_c;
			if ((until != null) && TimeSpan.greaterThan(until!, AnimationReader.add(begin, duration))) {
				Map<String, MermaidValue> t4154_new = <String, MermaidValue>{};
				t4154_new["until"] = AnimationReader.time(until!);
				t4155_c = MermaidValue.fromEntries(t4154_new);
			} else {
				t4155_c = MermaidValue.true_;
			}
			span["highlight"] = t4155_c;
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
		int? t4156_p;
		if ((t4156_p = token.role) != null) {
			entries["as"] = MermaidValue.fromString(AnimationReader.RoleNames[t4156_p!]!);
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
		List<ScopeElement> t4157_l = elements;
		int t4158_n = t4157_l.length;
		for (int t4159_i = 0; t4159_i < t4158_n; t4159_i++) {
			ScopeElement e = t4157_l[t4159_i];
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
			int t4160_p;
			return (((((((t4160_p = a.kind) == 3) || (t4160_p == 24)) || (t4160_p == 25)) || (t4160_p == 26)) || (t4160_p == 27)) || (t4160_p == 28)) || (t4160_p == 29);
		})) != null) {
			(String?, String?) t4162_t = travel!.targets[0].ends;
			String? ends_1 = t4162_t.$1;
			String? ends_2 = t4162_t.$2;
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
		int? t4165_p;
		if (((t4165_p = step.state) != null) && (this._screenStates.length > 0)) {
			return this._screenStates[t4165_p!].name;
		}
		int? t4166_p;
		if ((t4166_p = step.drill) != null) {
			return this._drills[t4166_p!].level.title;
		}
		String? walked = null;
		if ((walked = this.walkLabel(step)) != null) {
			return walked!;
		}
		List<AnimationReaderActionDraft> t4168_l = step.actions;
		int t4169_n = t4168_l.length;
		for (int t4170_i = 0; t4170_i < t4169_n; t4170_i++) {
			AnimationReaderActionDraft action = t4168_l[t4170_i];
			{
				List<AnimationReaderTargetDraft> t4171_l = action.targets;
				int t4172_n = t4171_l.length;
				for (int t4173_i = 0; t4173_i < t4172_n; t4173_i++) {
					AnimationReaderTargetDraft routed = t4171_l[t4173_i];
					{
						String? text = null;
						if ((text = (routed.route == null) ? null : routed.route!.text) != null) {
							return text!;
						}
					}
				}
			}
		}
		int t4176_p = 0;
		AnimationReaderActionDraft t4175_p;
		AnimationReaderStateDraft? t4177_p = null;
		if (((step.actions.length == 0) || (((t4175_p = step.actions[0]) != null) && ((((t4176_p = t4175_p.kind) == 1) || (t4176_p == 4)) || (t4176_p == 9)))) || (((t4177_p = step.actions[0].state) != null) && (t4177_p!.all == true))) {
			return AnimationReader.stepLabel(number);
		}
		AnimationReaderActionDraft? noted = null;
		AnimationReaderStateDraft? notedState = null;
		String? note = null;
		int t4180_p;
		if ((((((noted = step.actions[0]) != null) && (((((((t4180_p = noted!.kind) == 11) || (t4180_p == 12)) || (t4180_p == 13)) || (t4180_p == 30)) || (t4180_p == 31)) || (t4180_p == 32))) && ((notedState = noted!.state) != null)) && ((note = notedState!.text) != null)) && (!CharIsWhiteSpace.isNullOrWhiteSpace(note!))) {
			return note!;
		}
		AnimationReaderActionDraft? lit = null;
		AnimationReaderStateDraft? litState = null;
		String? way = null;
		if (((((lit = step.actions[0]) != null) && (lit!.kind == 2)) && ((litState = lit!.state) != null)) && ((way = litState!.text) != null)) {
			return way!;
		}
		ScopeElement t4192_p;
		ScopeElement t4193_p;
		List<ScopeElement> t4191_p;
		AnimationReaderTargetDraft t4190_p;
		List<AnimationReaderTargetDraft> t4189_p;
		AnimationReaderActionDraft t4187_p;
		if ((((t4187_p = step.actions[0]) != null) && (t4187_p.kind == 13)) && (((t4189_p = t4187_p.targets) != null) && ((t4189_p.length == 1) && (((t4190_p = t4189_p[0]) != null) && (((t4191_p = t4190_p.elements) != null) && (((t4191_p.length == 2) && ((identical(t4192_p = t4191_p[0], t4192_p)) || true)) && ((identical(t4193_p = t4191_p[1], t4193_p)) || true))))))) {
			return "${t4192_p.label} \u2192 ${t4193_p.label}";
		}
		AnimationReaderActionDraft? machine = null;
		ScopeRoute? route = null;
		int t4195_p;
		if ((((machine = step.actions[0]) != null) && (((t4195_p = machine!.kind) == 27) || (t4195_p == 28))) && ((route = machine!.targets[0].route) != null)) {
			String? reason = null;
			String? name = null;
			return (((reason = (machine!.state == null) ? null : machine!.state!.text) != null) && (!CharIsWhiteSpace.isNullOrWhiteSpace(reason!))) ? reason! : ((((route!.hops.length == 1) && (machine!.kind == 27)) && ((name = AnimationReader.event(route!.hops[0])) != null)) ? name! : "${route!.first.label} \u2192 ${route!.last.label}");
		}
		AnimationReaderTargetDraft target = step.actions[0].targets[0];
		ScopeElement element = target.elements[0];
		(String?, String?) t4199_t = target.ends;
		String? ends_1 = t4199_t.$1;
		String? ends_2 = t4199_t.$2;
		String? from = null;
		String? to = null;
		int t4200_p = 0;
		String label = ((((element.label.length == 0) || (((t4200_p = step.actions[0].kind) == 18) || (t4200_p == 19))) && ((from = ends_1) != null)) && ((to = ends_2) != null)) ? "${this.nodeLabel(from!)} \u2192 ${this.nodeLabel(to!)}" : (CharIsWhiteSpace.isNullOrWhiteSpace(element.label) ? (this._scope.captionOf(element) ?? "") : element.label);
		return CharIsWhiteSpace.isNullOrWhiteSpace(label) ? AnimationReader.stepLabel(number) : label;
	}

	String nodeLabel(String? id) {
		return (id == null) ? "" : this._scope.labelOf(id!);
	}

	List<AnimationReaderGeneratedTrack> kept(List<AnimationReaderGeneratedTrack> generated, List<AnimationReaderNode?> lists) {
		List<MermaidValue> tracks = <MermaidValue>[];
		bool authored = false;
		List<AnimationReaderNode?> t4203_l = lists;
		int t4204_n = t4203_l.length;
		for (int t4205_i = 0; t4205_i < t4204_n; t4205_i++) {
			AnimationReaderNode? list = t4203_l[t4205_i];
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
		List<MermaidValue> t4206_l = tracks;
		int t4207_n = t4206_l.length;
		for (int t4208_i = 0; t4208_i < t4207_n; t4208_i++) {
			MermaidValue track = t4206_l[t4208_i];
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
		List<AnimationReaderGeneratedTrack> t4212_l = generated;
		int t4213_n = t4212_l.length;
		for (int t4214_i = 0; t4214_i < t4213_n; t4214_i++) {
			AnimationReaderGeneratedTrack g = t4212_l[t4214_i];
			{
				if (!own.any(((int, Set<AnimationElement>) o) => (o.$1 == g.property) && AnimationReader.holdsHashSetIReadOnlyList(o.$2, g.elements))) {
					kept.add(g);
				}
			}
		}
		return kept;
	}

	static bool holdsHashSetIReadOnlyList(Set<AnimationElement> all, List<AnimationElement> elements) {
		List<AnimationElement> t4215_l = elements;
		int t4216_n = t4215_l.length;
		for (int t4217_i = 0; t4217_i < t4216_n; t4217_i++) {
			AnimationElement element = t4215_l[t4217_i];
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
		List<AnimationReaderGeneratedTrack> t4218_l = tracks;
		int t4219_n = t4218_l.length;
		for (int t4220_i = 0; t4220_i < t4219_n; t4220_i++) {
			AnimationReaderGeneratedTrack track = t4218_l[t4220_i];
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
		Map<String, MermaidValue> t4221_new = <String, MermaidValue>{};
		t4221_new["pattern"] = MermaidValue.fromItems(<MermaidValue>[MermaidValue.fromNumber(9.0), MermaidValue.fromNumber(5.0)]);
		t4221_new["offset"] = MermaidValue.fromNumber(offset);
		return MermaidValue.fromEntries(t4221_new);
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
		TimeSpan? t4223_p;
		if (((t4223_p = this._duration) != null) && TimeSpan.greaterThan(t4223_p!, end)) {
			end = t4223_p!;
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
			bool? t4224_p = null;
			if (fromPoint && ((t4224_p = roleShown[0]) != null)) {
				pointRoleShown |= t4224_p!;
				pointRoleUnshown |= !t4224_p!;
			}
		}
		AnimationReaderNode? t4225_p;
		if ((((t4225_p = parts.roleNode) != null) && pointRoleUnshown) && (!pointRoleShown)) {
			this.report(6, t4225_p!, "a pie's slice is pulled out rather than ringed, so 'as' shows nothing on it: remove as", null, true);
		}
		if (lit.length == 0) {
			return expansion;
		}
		if (expansion == null) {
			List<AnimationReaderNode> t4227_c;
			if (caption == null) {
				t4227_c = <AnimationReaderNode>[];
			} else {
				Map<String, MermaidValue> t4226_new = <String, MermaidValue>{};
				t4226_new["at"] = AnimationReader.time(end);
				t4226_new["label"] = MermaidValue.fromString(caption!);
				t4227_c = <AnimationReaderNode>[AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(MermaidValue.fromEntries(t4226_new), highlights.span, highlights.path, YamlSpan())];
			}
			List<AnimationReaderNode> marks = t4227_c;
			return AnimationReaderExpansion(lit, marks, TimeSpan.zero, 0, end);
		}
		List<AnimationReaderGeneratedTrack> kept = <AnimationReaderGeneratedTrack>[];
		List<AnimationReaderGeneratedTrack> t4228_l = expansion!.tracks;
		int t4229_n = t4228_l.length;
		for (int t4230_i = 0; t4230_i < t4229_n; t4230_i++) {
			AnimationReaderGeneratedTrack g = t4228_l[t4230_i];
			{
				if (!lit.any((AnimationReaderGeneratedTrack h) => ((h.property != 7) && (h.property == g.property)) && AnimationReader.holdsIReadOnlyListIReadOnlyList(h.elements, g.elements))) {
					kept.add(g);
				}
			}
		}
		listAddRange(kept, lit);
		AnimationReaderExpansion t4231_new = expansion!.copy();
		t4231_new.tracks = kept;
		return t4231_new;
	}

	String? readHighlightAnimationReaderNodeTimeSpanTimeSpanIntListHashSetBoolOutNullableBool(AnimationReaderNode item, TimeSpan intro, TimeSpan end, int cycles, List<AnimationReaderGeneratedTrack> lit, Set<(String, int)> taken, bool fromPoint, List<bool?> roleShown) {
		roleShown[0] = null;
		MermaidValue? picked = null;
		String t4234_p;
		if ((((picked = item.value) != null) && (picked!.kind == 3)) && (((t4234_p = picked!.string) == "biggest") || (t4234_p == "lowest"))) {
			AnimationReaderNode t4235_new = item.copy();
			Map<String, MermaidValue> t4236_new = <String, MermaidValue>{};
			t4236_new[picked!.string] = MermaidValue.fromString("true");
			t4235_new.value = MermaidValue.fromEntries(t4236_new);
			item = t4235_new;
		}
		if (item.value.kind != 5) {
			this.report(5, item, "${AnimationReader.describe(item.value)} is not a highlight: write node, path or flow and a target, such as flow: A -> B -> C", null, false);
			return null;
		}
		String? kind = null;
		AnimationReaderNode target = AnimationReaderNode();
		int? role = null;
		AnimationReaderNode roleNode = AnimationReaderNode();
		List<(String, AnimationReaderNode)> t4237_l = this.entries(item);
		int t4238_n = t4237_l.length;
		for (int t4239_i = 0; t4239_i < t4238_n; t4239_i++) {
			(String, AnimationReaderNode) t4240_e = t4237_l[t4239_i];
			String key = t4240_e.$1;
			AnimationReaderNode node = t4240_e.$2;
			{
				String t4241_s = key!;
				if ((((t4241_s == "node") || (t4241_s == "path")) || (t4241_s == "flow")) && (kind == null)) {
					String t4242_d = key!;
					AnimationReaderNode t4243_d = node;
					kind = t4242_d;
					target = t4243_d;
				} else if (((t4241_s == "node") || (t4241_s == "path")) || (t4241_s == "flow")) {
					this.report(5, node, "a highlight is one of node, path or flow, and this one is already ${kind!}: write ${key!} as a highlight of its own", null, true);
				} else if (t4241_s == "as") {
					role = this.readRole(node, "a highlight");
					roleNode = node;
				} else if (((t4241_s == "biggest") || (t4241_s == "lowest")) && ((kind == null) && (this.ranked(key!).length > 0))) {
					String t4244_d = key!;
					AnimationReaderNode t4245_d = node;
					kind = t4244_d;
					target = t4245_d;
				} else if ((t4241_s == "biggest") || (t4241_s == "lowest")) {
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
		String t4246_p;
		if ((((t4246_p = kind!) == "biggest") || (t4246_p == "lowest")) && (this.ranked(kind!).length == 0)) {
			return null;
		}
		TimeSpan loop = TimeSpan.subtraction(end, intro);
		void lightPath(List<AnimationReaderTargetDraft> hops) {
			List<AnimationReaderTargetDraft> t4247_l = hops;
			int t4248_n = t4247_l.length;
			for (int t4249_i = 0; t4249_i < t4248_n; t4249_i++) {
				AnimationReaderTargetDraft hop = t4247_l[t4249_i];
				{
					AnimationReader.lit(hop, 8, target, taken, lit, (AnimationReaderTrackBuilder b) => b.key(TimeSpan.zero, AnimationReader.roleValue(role ?? 3), null));
				}
			}
			List<AnimationReaderTargetDraft> sheen = <AnimationReaderTargetDraft>[];
			List<AnimationReaderTargetDraft> t4250_l = hops;
			int t4251_n = t4250_l.length;
			for (int t4252_i = 0; t4252_i < t4251_n; t4252_i++) {
				AnimationReaderTargetDraft hop = t4250_l[t4252_i];
				{
					if (taken.add((hop.target, 7))) {
						sheen.add(hop);
					}
				}
			}
			for (int k = 0; (k < cycles) && (sheen.length > 0); k++) {
				(TimeSpan, TimeSpan) t4253_t = AnimationReader.part(intro, loop, k, cycles);
				TimeSpan start = t4253_t.$1;
				TimeSpan length = t4253_t.$2;
				for (int h = 0; h < sheen.length; h++) {
					(TimeSpan, TimeSpan) t4254_t = AnimationReader.part(start, length, h, sheen.length);
					TimeSpan begin = t4254_t.$1;
					TimeSpan span = t4254_t.$2;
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
		String t4256_s = kind!;
		if (((t4256_s == "node") || (t4256_s == "biggest")) || (t4256_s == "lowest")) {
			List<AnimationReaderTargetDraft> drafts = (kind! == "node") ? this.readTargets(target, "node", null) : this.rankedTargets(kind!, false);
			if (kind! != "node") {
				listAddRange(ringed, this.ranked(kind!));
				List<AnimationReaderTargetDraft> links = this.rankedTargets(kind!, true);
				lights |= links.length > 0;
				lightPath(links);
			}
			List<AnimationReaderTargetDraft> t4257_l = drafts;
			int t4258_n = t4257_l.length;
			for (int t4259_i = 0; t4259_i < t4258_n; t4259_i++) {
				AnimationReaderTargetDraft draft = t4257_l[t4259_i];
				{
					List<ScopeElement> ringable = <ScopeElement>[];
					List<ScopeElement> t4260_l = draft.elements;
					int t4261_n = t4260_l.length;
					for (int t4262_i = 0; t4262_i < t4261_n; t4262_i++) {
						ScopeElement e = t4260_l[t4262_i];
						{
							int t4263_p;
							if ((((t4263_p = e.element.kind) == 0) || (t4263_p == 1)) || (t4263_p == 3)) {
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
					List<ScopeElement> t4264_l = nodes.elements;
					int t4265_n = t4264_l.length;
					for (int t4266_i = 0; t4266_i < t4265_n; t4266_i++) {
						ScopeElement e = t4264_l[t4266_i];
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
						AnimationReaderTargetDraft t4267_new = nodes.copy();
						t4267_new.elements = lightable;
						AnimationReader.lit(t4267_new, 8, target, taken, lit, (AnimationReaderTrackBuilder b) => b.key(TimeSpan.zero, AnimationReader.roleValue(role ?? 3), null));
					}
					List<ScopeElement> still = <ScopeElement>[];
					List<ScopeElement> t4268_l = nodes.elements;
					int t4269_n = t4268_l.length;
					for (int t4270_i = 0; t4270_i < t4269_n; t4270_i++) {
						ScopeElement e = t4268_l[t4270_i];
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
							(TimeSpan, TimeSpan) t4271_t = AnimationReader.part(intro, loop, k, cycles);
							TimeSpan start = t4271_t.$1;
							TimeSpan length = t4271_t.$2;
							b.key(AnimationReader.add(start, AnimationReader.half(length)), MermaidValue.fromNumber(1.05), "ease-in-out");
							b.key(AnimationReader.add(start, length), MermaidValue.fromNumber(1.0), "ease-in-out");
						}
					});
					List<ScopeElement> t4272_l = nodes.elements;
					int t4273_n = t4272_l.length;
					for (int t4274_i = 0; t4274_i < t4273_n; t4274_i++) {
						ScopeElement pulled = t4272_l[t4274_i];
						{
							(double, double)? t4275_p;
							if ((t4275_p = pulled.pull) == null) {
								continue;
							}
							(double, double) t4276_t = t4275_p!;
							double x = t4276_t.$1;
							double y = t4276_t.$2;
							AnimationReader.lit(AnimationReaderTargetDraft(AnimationReader.targetOf(pulled), <ScopeElement>[pulled], null, 0, false), 1, target, taken, lit, (AnimationReaderTrackBuilder b) {
								b.key(intro, AnimationReader.point(0.0, 0.0), null);
								for (int k = 0; k < cycles; k++) {
									(TimeSpan, TimeSpan) t4277_t = AnimationReader.part(intro, loop, k, cycles);
									TimeSpan start = t4277_t.$1;
									TimeSpan length = t4277_t.$2;
									b.key(AnimationReader.add(start, AnimationReader.half(length)), AnimationReader.point(MathRound.roundDoubleInt(x * 10.0, 3), MathRound.roundDoubleInt(y * 10.0, 3)), "ease-in-out");
									b.key(AnimationReader.add(start, length), AnimationReader.point(0.0, 0.0), "ease-in-out");
								}
							});
						}
					}
				}
			}
		} else if (t4256_s == "path") {
			List<AnimationReaderTargetDraft> path = this.readTargets(target, "path", 3);
			way = this.way(path);
			lightPath(path);
		} else {
			List<AnimationReaderTargetDraft> flow = this.readTargets(target, "flow", 4);
			way = this.way(flow);
			List<AnimationReaderTargetDraft> t4278_l = flow;
			int t4279_n = t4278_l.length;
			for (int t4280_i = 0; t4280_i < t4279_n; t4280_i++) {
				AnimationReaderTargetDraft hop = t4278_l[t4280_i];
				{
					int? t4281_p;
					if ((t4281_p = role) != null) {
						AnimationReader.lit(hop, 8, target, taken, lit, (AnimationReaderTrackBuilder b) => b.key(TimeSpan.zero, AnimationReader.roleValue(t4281_p!), null));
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
		List<ScopeElement> t4282_l = ringed;
		int t4283_n = t4282_l.length;
		for (int t4284_i = 0; t4284_i < t4283_n; t4284_i++) {
			ScopeElement element = t4282_l[t4284_i];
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
		int t4285_p;
		return ((t4285_p = element.element.kind) == 2) || (t4285_p == 4);
	}

	List<ScopeElement> ranked(String kind) {
		return (kind == "lowest") ? this._scope.lowest : this._scope.biggest;
	}

	List<AnimationReaderTargetDraft> rankedTargets(String kind, bool links) {
		List<AnimationReaderTargetDraft> targets = <AnimationReaderTargetDraft>[];
		List<ScopeElement> t4286_l = this.ranked(kind);
		int t4287_n = t4286_l.length;
		for (int t4288_i = 0; t4288_i < t4287_n; t4288_i++) {
			ScopeElement e = t4286_l[t4288_i];
			{
				if (AnimationReader.isLink(e) == links) {
					targets.add(AnimationReaderTargetDraft(AnimationReader.targetOf(e), <ScopeElement>[e], null, 0, false));
				}
			}
		}
		return targets;
	}

	static bool holdsIReadOnlyListIReadOnlyList(List<AnimationElement> all, List<AnimationElement> elements) {
		List<AnimationElement> t4289_l = elements;
		int t4290_n = t4289_l.length;
		for (int t4291_i = 0; t4291_i < t4290_n; t4291_i++) {
			AnimationElement element = t4289_l[t4291_i];
			{
				bool held = false;
				List<AnimationElement> t4292_l = all;
				int t4293_n = t4292_l.length;
				for (int t4294_i = 0; t4294_i < t4293_n; t4294_i++) {
					AnimationElement other = t4292_l[t4294_i];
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
		bool t4299_b = this._scope.screen;
		if (t4299_b) {
			AnimationReaderNode? t4296_b = this.entry(root, "preset");
			t4299_b = ((preset = (t4296_b == null) ? null : t4296_b!.value) != null) && (preset!.kind == 3);
		}
		return t4299_b && ((preset!.string == "walk") || ((preset!.string == "auto") && (((this._order == null) ? null : this._order!.auto()) == "walk")));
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
		List<ScreenControl> t4301_l = walk!.controls;
		int t4302_n = t4301_l.length;
		for (int t4303_i = 0; t4303_i < t4302_n; t4303_i++) {
			ScreenControl control = t4301_l[t4303_i];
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
			visited = visited.where((ScreenControl x) => ListMembers.findIndex<ScreenControl>(kept, (ScreenControl t4304_e) => t4304_e == x) >= 0).toList();
		}
		List<AnimationReaderNode?> fromNode = List<AnimationReaderNode?>.filled(1, null);
		ScreenControl t4306_p;
		List<ScreenControl> t4305_p;
		if ((dictionaryTryGetValue<String, AnimationReaderNode>(options, "from", fromNode, AnimationReaderNode())) && (((t4305_p = this.walkControls(fromNode[0]!, "from", walk!)) != null) && ((t4305_p.length >= 1) && ((identical(t4306_p = t4305_p[0], t4306_p)) || true)))) {
			int at = ListMembers.findIndex<ScreenControl>(visited, (ScreenControl t4307_e) => t4307_e == t4306_p);
			visited = (at >= 0) ? ListMembers.getRange<ScreenControl>(visited, at, visited.length - at) : (<ScreenControl>[]);
		}
		ScreenControl? pressed = null;
		if (!ordered) {
			pressed = ListMembers.find<ScreenControl>(visited, (ScreenControl c) {
				int t4308_p;
				return (((t4308_p = c.kind) == 4) || (t4308_p == 5)) && c.primary;
			}) ?? ListMembers.findLast<ScreenControl>(visited, (ScreenControl c) => c.kind == 4);
		}
		List<ScreenControl> t4309_l = visited;
		int t4310_n = t4309_l.length;
		for (int t4311_i = 0; t4311_i < t4310_n; t4311_i++) {
			ScreenControl control = t4309_l[t4311_i];
			{
				int t4312_s;
				bool acts = (((t4312_s = control.kind) == 0) || (t4312_s == 1)) ? (control.value != null) : (((t4312_s == 2) || (t4312_s == 3)) ? (control.value != null) : ordered);
				if (!acts) {
					continue;
				}
				int t4313_p;
				bool type = ((t4313_p = control.kind) == 0) || (t4313_p == 1);
				AnimationReaderStateDraft controlState = AnimationReaderStateDraft();
				controlState.text = control.value;
				AnimationReaderActionDraft action = AnimationReaderActionDraft(type ? 36 : 37, node, this.targets(<ScopeElement>[control.element]), controlState, null);
				steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[action], null, null));
			}
		}
		if (pressed != null) {
			steps.add(AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[AnimationReaderActionDraft(37, node, this.targets(<ScopeElement>[pressed!.element]), AnimationReaderStateDraft(), null)], null, null));
		}
		if ((then != null) && (steps.length > 0)) {
			AnimationReaderStepDraft shown = AnimationReaderStepDraft(node, null, null, <AnimationReaderActionDraft>[], then!, null);
			AnimationReaderStepDraft t4314_new = shown.copy();
			t4314_new.duration = this.paced(this.reading(shown).totalSeconds);
			steps.add(t4314_new);
		}
		return steps;
	}

	List<ScreenControl> walkControls(AnimationReaderNode node, String name, ScreenWalk walk) {
		List<ScreenControl> controls = <ScreenControl>[];
		List<AnimationReaderTargetDraft> t4315_l = this.readTargets(node, name, null);
		int t4316_n = t4315_l.length;
		for (int t4317_i = 0; t4317_i < t4316_n; t4317_i++) {
			AnimationReaderTargetDraft target = t4315_l[t4317_i];
			{
				List<ScopeElement> t4318_l = target.elements;
				int t4319_n = t4318_l.length;
				for (int t4320_i = 0; t4320_i < t4319_n; t4320_i++) {
					ScopeElement element = t4318_l[t4320_i];
					{
						ScreenControl? control = null;
						if (((control = walk.of(element.element)) != null) && (control!.state == 0)) {
							if (!(ListMembers.findIndex<ScreenControl>(controls, (ScreenControl t4323_e) => t4323_e == control!) >= 0)) {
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
		double? t4324_p;
		if ((((t4324_p = AnimationReader.number(node.value)) != null) && (t4324_p! > 0.0)) && (t4324_p! <= 100.0)) {
			return t4324_p!;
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
		List<AnimationReaderNode> t4325_l = items;
		int t4326_n = t4325_l.length;
		for (int t4327_i = 0; t4327_i < t4326_n; t4327_i++) {
			AnimationReaderNode item = t4325_l[t4327_i];
			{
				AnimationReaderNode? at = null;
				String? text = null;
				if (item.value.kind == 5) {
					List<(String, AnimationReaderNode)> t4328_l = this.entries(item);
					int t4329_n = t4328_l.length;
					for (int t4330_i = 0; t4330_i < t4329_n; t4330_i++) {
						(String, AnimationReaderNode) t4331_e = t4328_l[t4330_i];
						String key = t4331_e.$1;
						AnimationReaderNode value = t4331_e.$2;
						{
							String? written = null;
							String t4332_s = key!;
							if (t4332_s == "at") {
								at = value;
							} else if ((t4332_s == "text") && ((written = AnimationReader.scalar(value.value)) != null)) {
								text = written!;
							} else if (t4332_s == "text") {
								this.report(5, value, "${AnimationReader.describe(value.value)} is not a text: write what the control types, such as Alex Morgan", null, false);
							} else {
								this.report(5, value, "'${key!}' is not a key of type: write at and text", Suggestions.closest(key!, AnimationReader.TypeKeys.cast<String>()), true);
							}
						}
					}
				} else if (AnimationReader.scalar(item.value) != null) {
					at = item;
				}
				AnimationReaderNode? t4334_p;
				if ((t4334_p = at) == null) {
					this.report(5, item, "write type: and a field, or { at, text }, such as { at: Display name, text: Alex Morgan }", null, false);
					continue;
				}
				if (text == "auto") {
					this.report(5, item, "text: auto makes a value up, which is not built yet: write the text the control types", null, false);
					continue;
				}
				List<AnimationReaderTargetDraft> t4335_l = this.readTargets(t4334_p!, "type", null);
				int t4336_n = t4335_l.length;
				for (int t4337_i = 0; t4337_i < t4336_n; t4337_i++) {
					AnimationReaderTargetDraft target = t4335_l[t4337_i];
					{
						ScopeElement element = target.elements[0];
						ScreenControl? found = this.controlOf(element.element);
						int t4338_p;
						if (!((found != null) && (((t4338_p = found!.kind) == 0) || (t4338_p == 1)))) {
							this.report(4, t4334_p!, "type writes in an input or a textarea, and ${this._scope.describe(element)} is not one: ${(found == null) ? "name a field" : "write press"}", null, false);
							continue;
						}
						String? typed = null;
						if ((typed = text ?? found!.value) == null) {
							this.report(5, item, "${this._scope.describe(element)} has no value to type: write text, as type: { at: ${target.target}, text: Alex Morgan }", null, false);
							continue;
						}
						AnimationReaderStateDraft t4340_new = AnimationReaderStateDraft();
						t4340_new.text = typed!;
						actions.add(AnimationReaderActionDraft(36, item, <AnimationReaderTargetDraft>[target], t4340_new, null));
					}
				}
			}
		}
	}

	void readPress(AnimationReaderNode node, List<AnimationReaderActionDraft> actions) {
		List<AnimationReaderTargetDraft> t4341_l = this.readTargets(node, "press", null);
		int t4342_n = t4341_l.length;
		for (int t4343_i = 0; t4343_i < t4342_n; t4343_i++) {
			AnimationReaderTargetDraft target = t4341_l[t4343_i];
			{
				ScopeElement element = target.elements[0];
				ScreenControl? found = this.controlOf(element.element);
				int t4344_p = 0;
				if ((found == null) || (((t4344_p = found!.kind) == 0) || (t4344_p == 1))) {
					this.report(4, node, "press clicks a button, a link, a checkbox, a radio or a select, and ${this._scope.describe(element)} is not one: ${(found == null) ? "name a control" : "write type"}", null, false);
					continue;
				}
				int t4345_s;
				String? shows = ((t4345_s = found!.kind) == 2) ? "on" : ((t4345_s == 3) ? found!.value : null);
				AnimationReaderStateDraft t4346_new = AnimationReaderStateDraft();
				t4346_new.text = shows;
				actions.add(AnimationReaderActionDraft(37, node, <AnimationReaderTargetDraft>[target], t4346_new, null));
			}
		}
	}

	ScreenControl? controlOf(AnimationElement element) {
		ScreenWalk? walk = (this._order == null) ? null : this._order!.walk();
		return (walk == null) ? null : walk!.of(element);
	}

	static bool walks(AnimationReaderStepDraft step) {
		return step.actions.any((AnimationReaderActionDraft a) {
			int t4347_p;
			return ((t4347_p = a.kind) == 36) || (t4347_p == 37);
		});
	}

	String? walkLabel(AnimationReaderStepDraft step) {
		AnimationReaderActionDraft? action = null;
		int t4349_p = 0;
		if (((step.actions.length == 0) || (!(((action = step.actions[0]) != null) && (((t4349_p = action!.kind) == 36) || (t4349_p == 37))))) || (action!.targets.length == 0)) {
			return null;
		}
		ScopeElement element = action!.targets[0].elements[0];
		String name = (element.label.length > 0) ? element.label : (this._scope.captionOf(element) ?? action!.targets[0].target);
		if (action!.kind == 37) {
			return "Press ${name}";
		}
		String text = ((action!.state == null) ? null : action!.state!.text) ?? "";
		ScreenControl? t4350_p;
		if (((t4350_p = this.controlOf(element.element)) != null) && (t4350_p!.password == true)) {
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
			List<AnimationReaderActionDraft> t4352_l = steps[i].actions;
			int t4353_n = t4352_l.length;
			for (int t4354_i = 0; t4354_i < t4353_n; t4354_i++) {
				AnimationReaderActionDraft action = t4352_l[t4354_i];
				{
					int t4355_p;
					if (!(((t4355_p = action.kind) == 36) || (t4355_p == 37))) {
						continue;
					}
					List<AnimationReaderTargetDraft> t4356_l = action.targets;
					int t4357_n = t4356_l.length;
					for (int t4358_i = 0; t4358_i < t4357_n; t4358_i++) {
						AnimationReaderTargetDraft target = t4356_l[t4358_i];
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
								List<ScreenControl> t4360_l = AnimationReader.passed(walk!, from, to);
								int t4361_n = t4360_l.length;
								for (int t4362_i = 0; t4362_i < t4361_n; t4362_i++) {
									ScreenControl passed = t4360_l[t4362_i];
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
							double t4363_d = control!.x;
							double t4364_d = control!.y;
							x = t4363_d;
							y = t4364_d;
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
			List<AnimationReaderWalkAct> t4366_l = acts!;
			int t4367_n = t4366_l.length;
			for (int t4368_i = 0; t4368_i < t4367_n; t4368_i++) {
				AnimationReaderWalkAct act = t4366_l[t4368_i];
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
			List<AnimationReaderWalkAct> t4371_l = all;
			int t4372_n = t4371_l.length;
			for (int t4373_i = 0; t4373_i < t4372_n; t4373_i++) {
				AnimationReaderWalkAct act = t4371_l[t4373_i];
				{
					moves.key(act.start, point(x, y), null);
					double t4374_d = act.control.x;
					double t4375_d = act.control.y;
					x = t4374_d;
					y = t4375_d;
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
		List<AnimationReaderWalkAct> t4376_l = all;
		int t4377_n = t4376_l.length;
		for (int t4378_i = 0; t4378_i < t4377_n; t4378_i++) {
			AnimationReaderWalkAct act = t4376_l[t4378_i];
			{
				List<(TimeSpan, ScreenControl)> t4379_l = act.tabs;
				int t4380_n = t4379_l.length;
				for (int t4381_i = 0; t4381_i < t4380_n; t4381_i++) {
					(TimeSpan, ScreenControl) t4382_e = t4379_l[t4381_i];
					TimeSpan at = t4382_e.$1;
					ScreenControl passed = t4382_e.$2;
					{
						focusFn(at, passed!);
					}
				}
				int t4383_p = 0;
				focusFn(act.click, (this._pointer && ((((t4383_p = act.control.kind) == 4) || (t4383_p == 5)) || (t4383_p == 2))) ? null : act.control);
			}
		}
		int t4384_p;
		TimeSpan released = ((((t4384_p = last.control.kind) == 4) || (t4384_p == 5)) && this._pointer) ? last.click : TimeSpan.subtraction(last.end, fade);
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
		List<AnimationReaderWalkAct> t4387_l = all;
		int t4388_n = t4387_l.length;
		for (int t4389_i = 0; t4389_i < t4388_n; t4389_i++) {
			AnimationReaderWalkAct act = t4387_l[t4389_i];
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
				int t4390_s = act.control.kind;
				if (((t4390_s == 2) || (t4390_s == 3)) && ((value = act.text) != null)) {
					of(texts, act, 23, (act.control.kind == 3) ? empty : AnimationReader.none).set(act.shows, MermaidValue.fromString(value!), null);
				} else if ((t4390_s == 4) || (t4390_s == 5)) {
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
		List<(TimeSpan, ScreenControl?)> t4392_l = focus;
		int t4393_n = t4392_l.length;
		for (int t4394_i = 0; t4394_i < t4393_n; t4394_i++) {
			(TimeSpan, ScreenControl?) t4395_e = t4392_l[t4394_i];
			TimeSpan at = t4395_e.$1;
			ScreenControl? control = t4395_e.$2;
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
		return (AnimationReader(spans, scope, order, limits, checkpoint)).readBlock(AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(AnimationReader.alias(value), span, "", YamlSpan()));
	}

	static MermaidValue? expand(MermaidValue value, AnimationScope scope, DiagramOrder? order, ResourceLimits limits, Checkpoint checkpoint) {
		if (value == null) {
			throw ArgumentError("ArgumentNullException: value");
		}
		return (AnimationReader(null, scope, order, limits, checkpoint)).expandBlock(AnimationReaderNode.ofMermaidValueYamlSpanStringYamlSpan(AnimationReader.alias(value), YamlSpan(), "", YamlSpan()));
	}

	static MermaidValue alias(MermaidValue value) {
		return (((value != null) && (value.kind == 1)) && (value.boolean_ == true)) ? MermaidValue.fromString("auto") : value;
	}

	DiagramAnimation readBlock(AnimationReaderNode root) {
		int t4398_s = root.value.kind;
		String t4399_p;
		AnimationReaderNode? t4400_p;
		if (t4398_s == 5) {
		} else if ((t4398_s == 3) && ((((t4399_p = root.value.string) == "auto") || (t4399_p == "point")) && ((t4400_p = this.pointHighlights(root, null)) != null))) {
			this._hold = this._hold ?? TimeSpan.zero;
			return this.readExpanded(root, this.highlight(null, t4400_p!, AnimationReaderBlockParts()), null, null, null);
		} else if ((t4398_s == 3) && (SpanIndexOf.indexOfStringSpanString(AnimationReader.Presets, 0, AnimationReader.Presets.length, root.value.string) >= 0)) {
			return this.readExpanded(root, this.expandPreset(root, root.value.string, null), null, null, null);
		} else if (t4398_s == 3) {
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
		AnimationReaderNode? t4402_p;
		List<AnimationReaderEndingDraft> endings = ((t4402_p = parts.endings) != null) ? this.readEndingList(t4402_p!, parts.marks != null) : (<AnimationReaderEndingDraft>[]);
		return (endings.length == 0) ? this.readExpanded(root, this.expandBasic(parts, null), parts.tracks, parts.marks, null) : this.readEndings(root, parts, endings);
	}

	DiagramAnimation readEndings(AnimationReaderNode root, AnimationReaderBlockParts parts, List<AnimationReaderEndingDraft> drafts) {
		List<AnimationEnding> endings = <AnimationEnding>[];
		List<AnimationProblem> problems = <AnimationProblem>[];
		Set<(int, String?, int, int, int)> reported = <(int, String?, int, int, int)>{};
		DiagramAnimation? first = null;
		AnimationReader reader = this;
		List<AnimationReaderEndingDraft> t4403_l = drafts;
		int t4404_n = t4403_l.length;
		for (int t4405_i = 0; t4405_i < t4404_n; t4405_i++) {
			AnimationReaderEndingDraft draft = t4403_l[t4405_i];
			{
				this._checkpoint.check(0, 0);
				if (first != null) {
					reader = this.fork(reader);
				}
				DiagramAnimation animation = reader.readExpanded(root, reader.expandBasic(parts, draft), parts.tracks, parts.marks, draft);
				if (reader._exceeded) {
					return animation;
				}
				List<AnimationProblem> t4406_l = animation.problems;
				int t4407_n = t4406_l.length;
				for (int t4408_i = 0; t4408_i < t4407_n; t4408_i++) {
					AnimationProblem problem = t4406_l[t4408_i];
					{
						if (reported.add((problem.code, problem.path, problem.line, problem.column, problem.length))) {
							problems.add(problem);
						}
					}
				}
				first = first ?? animation;
				DiagramAnimation unreported = animation.copy();
				unreported.problems = <AnimationProblem>[];
				AnimationEnding t4409_new = AnimationEnding();
				t4409_new.name = draft.name;
				t4409_new.role = draft.role;
				t4409_new.begin = reader._sharedEnd;
				t4409_new.animation = unreported;
				endings.add(t4409_new);
			}
		}
		DiagramAnimation t4410_new = first!.copy();
		t4410_new.endings = endings;
		t4410_new.problems = <AnimationProblem>[...AnimationReader.byPosition(problems)];
		return t4410_new;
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
			List<(String, AnimationReaderNode)> t4412_l = this.entries(item);
			int t4413_n = t4412_l.length;
			for (int t4414_i = 0; t4414_i < t4413_n; t4414_i++) {
				(String, AnimationReaderNode) t4415_e = t4412_l[t4414_i];
				String key = t4415_e.$1;
				AnimationReaderNode node = t4415_e.$2;
				{
					String t4416_s = key!;
					if (t4416_s == "name") {
						named = true;
						String? text = null;
						if (((text = AnimationReader.scalar(node.value)) != null) && (!CharIsWhiteSpace.isNullOrWhiteSpace(text!))) {
							String t4418_d = text!;
							AnimationReaderNode t4419_d = node;
							name = t4418_d;
							nameNode = t4419_d;
						} else {
							this.report(5, node, "${AnimationReader.describe(node.value)} is not a name: write what the ending shows as text, such as Happy path", null, false);
						}
					} else if (t4416_s == "as") {
						role = this.readRole(node, "an ending");
					} else if (t4416_s == "steps") {
						steps = this.listOf(node, "write steps: and a list of the steps after the shared ones");
					} else if (t4416_s == "tracks") {
						tracks = this.listOf(node, "write tracks: and a list of tracks, each with a target and one property");
					} else if (t4416_s == "marks") {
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
			AnimationReaderNode? t4420_p = null;
			if (blockMarks && ((t4420_p = steps) != null)) {
				this.report(5, t4420_p!, "the block has marks, so the steps of the ending '${name!}' have no place after them: write the shared beginning as steps without marks, or give the ending its tracks and marks", null, true);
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
		List<(String, AnimationReaderNode)> t4421_l = this.entries(root);
		int t4422_n = t4421_l.length;
		for (int t4423_i = 0; t4423_i < t4422_n; t4423_i++) {
			(String, AnimationReaderNode) t4424_e = t4421_l[t4423_i];
			String key = t4424_e.$1;
			AnimationReaderNode node = t4424_e.$2;
			{
				String t4425_s = key!;
				if (t4425_s == "loop") {
					if (node.value.kind == 1) {
						this._loop = node.value.boolean_;
					} else {
						this.report(5, node, "write loop: true or loop: false", null, false);
					}
				} else if (t4425_s == "duration") {
					this._duration = this.readDuration(node);
				} else if (t4425_s == "stepDuration") {
					this._stepDuration = this.readDuration(node);
				} else if (t4425_s == "hold") {
					this._hold = this.readDuration(node);
				} else if (t4425_s == "intro") {
					this._intro = this.readDuration(node);
					this._introNode = (this._intro == null) ? null : node;
				} else if (t4425_s == "tracks") {
					if (node.value.kind == 4) {
						parts.tracks = node;
					} else {
						this.report(5, node, "write tracks: and a list of tracks, each with a target and one property", null, false);
					}
				} else if (t4425_s == "marks") {
					if (node.value.kind == 4) {
						parts.marks = node;
					} else {
						this.report(5, node, "write marks: and a list of marks, each with an at", null, false);
					}
				} else if ((((((t4425_s == "path") || (t4425_s == "only")) || (t4425_s == "from")) || (t4425_s == "then")) || (t4425_s == "pointer")) || (t4425_s == "pace")) {
					if (this.checkPresetOption(root, key!, node)) {
						parts.options[key!] = node;
					}
				} else if (t4425_s == "reveal") {
					if (this.checkPresetOption(root, key!, node)) {
						if (node.value.kind == 1) {
							parts.options[key!] = node;
						} else {
							this.report(5, node, "write reveal: true or reveal: false", null, false);
						}
					}
				} else if (t4425_s == "as") {
					if (this.checkPresetOption(root, key!, node)) {
						parts.role = this.readRole(node, "the preset point");
						parts.roleNode = node;
					}
				} else if (t4425_s == "preset") {
					parts.preset = node;
				} else if (t4425_s == "tokens") {
					if (node.value.kind != 5) {
						this.report(5, node, "write tokens: and a map of names to texts, such as { order: \"order #42\" }", null, false);
					} else {
						List<(String, AnimationReaderNode)> t4426_l = this.entries(node);
						int t4427_n = t4426_l.length;
						for (int t4428_i = 0; t4428_i < t4427_n; t4428_i++) {
							(String, AnimationReaderNode) t4429_e = t4426_l[t4428_i];
							String name = t4429_e.$1;
							AnimationReaderNode value = t4429_e.$2;
							{
								AnimationToken? token = null;
								if ((token = this.readToken(value, "token")) != null) {
									this._tokens[name!] = token!;
								}
							}
						}
					}
				} else if (t4425_s == "steps") {
					parts.steps = node;
				} else if (t4425_s == "endings") {
					parts.endings = this.listOf(node, "write endings: and a list of endings, each with a name and the steps after the shared ones");
				} else if (t4425_s == "highlights") {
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
		AnimationReaderNode? t4431_p;
		String t4434_p;
		MermaidValue t4432_p;
		AnimationReaderNode? t4435_p = null;
		if ((((t4431_p = parts.preset) != null) && ((((t4432_p = t4431_p!.value) != null) && (t4432_p.kind == 3)) && (((t4434_p = t4432_p.string) == "auto") || (t4434_p == "point")))) && ((t4435_p = this.pointHighlights(t4431_p!, parts)) != null)) {
			parts.pointHighlights = t4435_p!.value.items.length;
			AnimationReaderNode? t4436_p;
			if ((t4436_p = parts.highlights) != null) {
				AnimationReaderNode joined = t4436_p!.copy();
				joined.value = MermaidValue.fromItems(<MermaidValue>[...t4435_p!.value.items, ...t4436_p!.value.items]);
				parts.highlights = joined;
			} else {
				parts.highlights = t4435_p!;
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
		List<AnimationReaderGeneratedTrack> t4443_l = generated;
		int t4444_n = t4443_l.length;
		for (int t4445_i = 0; t4445_i < t4444_n; t4445_i++) {
			AnimationReaderGeneratedTrack track = t4443_l[t4445_i];
			{
				this._checkpoint.check(0, 0);
				this.readTrack(track.node);
			}
		}
		List<AnimationReaderNode?> t4446_a = own;
		int t4447_o = 0;
		int t4448_n = own.length;
		for (int t4449_i = 0; t4449_i < t4448_n; t4449_i++) {
			AnimationReaderNode? list = t4446_a[t4447_o + t4449_i];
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
			AnimationReaderNode? t4450_p;
			if ((t4450_p = ending!.marks) != null) {
				this.readMarksAnimationReaderNode(t4450_p!);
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
		AnimationReaderNode? t4451_p;
		MermaidValue t4452_p;
		if (((t4451_p = this.entry(root, "tracks")) != null) && (((t4452_p = t4451_p!.value) != null) && (t4452_p.kind == 4))) {
			if (t4451_p!.value.items.length > this._limits.maxAnimationTracks) {
				return this.exceeded(t4451_p!, "the block has ${t4451_p!.value.items.length} tracks, more than ResourceLimits.MaxAnimationTracks, ${this._limits.maxAnimationTracks}: animate fewer elements, or raise the limit");
			}
			keyframes += AnimationReader.keyframes(t4451_p!.value.items);
		}
		AnimationReaderNode? t4454_p;
		MermaidValue t4455_p;
		if (((t4454_p = this.entry(root, "marks")) != null) && (((t4455_p = t4454_p!.value) != null) && (t4455_p.kind == 4))) {
			keyframes += t4454_p!.value.items.length;
		}
		AnimationReaderNode? t4457_p;
		MermaidValue t4458_p;
		if (((t4457_p = this.entry(root, "endings")) != null) && (((t4458_p = t4457_p!.value) != null) && (t4458_p.kind == 4))) {
			AnimationReaderNode? t4460_p;
			MermaidValue t4461_p;
			int count = (((t4460_p = this.entry(root, "tracks")) != null) && (((t4461_p = t4460_p!.value) != null) && (t4461_p.kind == 4))) ? t4460_p!.value.items.length : 0;
			List<MermaidValue> t4463_l = t4457_p!.value.items;
			int t4464_n = t4463_l.length;
			for (int t4465_i = 0; t4465_i < t4464_n; t4465_i++) {
				MermaidValue ending = t4463_l[t4465_i];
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
				return this.exceeded(t4457_p!, "the block and its endings have ${count} tracks, more than ResourceLimits.MaxAnimationTracks, ${this._limits.maxAnimationTracks}: animate fewer elements, or raise the limit");
			}
		}
		return (keyframes > (this._limits.maxAnimationKeyframes)) ? this.exceeded(root, "the block has ${keyframes} keyframes and marks, more than ResourceLimits.MaxAnimationKeyframes, ${this._limits.maxAnimationKeyframes}: use fewer keyframes, or raise the limit") : null;
	}

	static int keyframes(List<MermaidValue> tracks) {
		int keyframes = 0;
		List<MermaidValue> t4470_l = tracks;
		int t4471_n = t4470_l.length;
		for (int t4472_i = 0; t4472_i < t4471_n; t4472_i++) {
			MermaidValue track = t4470_l[t4472_i];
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
		List<AnimationReaderNode?> t4474_a = own;
		int t4475_o = 0;
		int t4476_n = own.length;
		for (int t4477_i = 0; t4477_i < t4476_n; t4477_i++) {
			AnimationReaderNode? list = t4474_a[t4475_o + t4477_i];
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
		List<AnimationReaderGeneratedTrack> t4478_l = generated;
		int t4479_n = t4478_l.length;
		for (int t4480_i = 0; t4480_i < t4479_n; t4480_i++) {
			AnimationReaderGeneratedTrack track = t4478_l[t4480_i];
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
		DiagramAnimation t4481_new = DiagramAnimation();
		t4481_new.loop = this._loop;
		t4481_new.hold = this.hold;
		t4481_new.steps = <AnimationStep>[AnimationStep(TimeSpan.zero, TimeSpan.zero, AnimationReader.stepLabel(1), null, null)];
		t4481_new.problems = <AnimationProblem>[...this._problems];
		return t4481_new;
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
			MermaidValue t4482_p;
			MermaidValue t4485_p;
			if ((key == "as") && (!(((((t4482_p = preset!.value) != null) && (t4482_p.kind == 3)) && (t4482_p.string == "point")) || (((((t4485_p = preset!.value) != null) && (t4485_p.kind == 3)) && (t4485_p.string == "auto")) && (this._order!.auto() == "point"))))) {
				message = "'as' applies only to the preset point: write preset: point, or remove as";
			} else if (AnimationReader.isWalkOption(key) && (!this.walksScreen(root))) {
				message = this._scope.screen ? "'${key}' applies only to the preset walk: write preset: walk, or remove ${key}" : "'${key}' applies only to the preset walk on a mockup: remove ${key}";
			} else {
				MermaidValue t4488_p;
				if ((key == "from") && ((((t4488_p = preset!.value) != null) && (t4488_p.kind == 3)) && (t4488_p.string == "point"))) {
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
		List<(String, AnimationReaderNode)> t4492_l = this.entries(item);
		int t4493_n = t4492_l.length;
		for (int t4494_i = 0; t4494_i < t4493_n; t4494_i++) {
			(String, AnimationReaderNode) t4495_e = t4492_l[t4494_i];
			String key = t4495_e.$1;
			AnimationReaderNode node = t4495_e.$2;
			{
				if (key! == "id") {
					this.readId(draft, node);
				} else if (key! == "target") {
					target = node;
				} else {
					int t4496_p;
					if ((t4496_p = ArrayIndexOf.indexOfStringArrayString(AnimationReader.PropertyNames, key!)) >= 0) {
						if (draft.propertyNode == null) {
							draft.property = t4496_p;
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
		AnimationReaderNode? t4497_p;
		if ((t4497_p = target) != null) {
			String? text = null;
			if (((text = AnimationReader.targetText(t4497_p!.value)) != null) && (text!.length > 0)) {
				draft.target = text!;
				draft.targetNode = t4497_p!;
				List<List<AnimationReaderTrackDraft>?> same = List<List<AnimationReaderTrackDraft>?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, List<AnimationReaderTrackDraft>>(this._byTarget, text!, same, null))) {
					this._byTarget[text!] = same[0] = <AnimationReaderTrackDraft>[];
				}
				same[0]!.add(draft);
			} else {
				this.report(5, t4497_p!, "${AnimationReader.describe(t4497_p!.value)} is not a target: write a source id, class:<name>, nodes, edges, msg:<n>, A-->B or a list of them", null, false);
				draft.failed = true;
			}
		} else {
			this.report(5, item, "the track has no target: write target: and the id of a node or an edge", null, false);
			draft.failed = true;
		}
		AnimationReaderNode? t4500_p;
		if ((t4500_p = draft.propertyNode) == null) {
			this.report(5, item, "the track animates nothing: write one of opacity, translate, scale, fill, stroke, stroke-width, dash, travel, role, badge, count, meter, focus, callout, group, because, cut, ghost, replicas, note, sweep, move or value", null, false);
			draft.failed = true;
			return;
		}
		if (draft.property == 7) {
			this.readTravel(draft, t4500_p!);
		} else {
			this.readKeyframes(draft, t4500_p!);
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
		String t4501_l = id;
		int t4502_n = t4501_l.length;
		for (int t4503_i = 0; t4503_i < t4502_n; t4503_i++) {
			int c = t4501_l.codeUnitAt(t4503_i);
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
		List<MermaidValue> t4504_l = value.items;
		int t4505_n = t4504_l.length;
		for (int t4506_i = 0; t4506_i < t4505_n; t4506_i++) {
			MermaidValue item = t4504_l[t4506_i];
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
			List<MermaidValue> t4508_l = draft.targetNode.value.items;
			int t4509_n = t4508_l.length;
			for (int t4510_i = 0; t4510_i < t4509_n; t4510_i++) {
				MermaidValue item = t4508_l[t4510_i];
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
			List<ScopeElement> t4511_l = found;
			int t4512_n = t4511_l.length;
			for (int t4513_i = 0; t4513_i < t4512_n; t4513_i++) {
				ScopeElement e = t4511_l[t4513_i];
				{
					if (e.element.kind == 0) {
						List<List<ScopeElement>> t4514_l = this._scope.levels(e, null);
						int t4515_n = t4514_l.length;
						for (int t4516_i = 0; t4516_i < t4515_n; t4516_i++) {
							List<ScopeElement> level = t4514_l[t4516_i];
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
		List<ScopeElement> t4517_l = found;
		int t4518_n = t4517_l.length;
		for (int t4519_i = 0; t4519_i < t4518_n; t4519_i++) {
			ScopeElement element = t4517_l[t4519_i];
			{
				if ((!distinct.add(element)) || (ListMembers.findIndex<AnimationElement>(draft.elements, (AnimationElement t4520_e) => t4520_e == element.element) >= 0)) {
					continue;
				}
				if (this.takesHere(element.element.kind, draft.property, null)) {
					draft.elements.add(element.element);
					if ((draft.property == 7) && (ListMembers.findIndex<ScopeElement>(replies, (ScopeElement t4521_e) => t4521_e == element) >= 0)) {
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
		int t4522_s;
		String what = (((identical(t4522_s = element.element.kind, t4522_s)) || true) && this._scope.screen) ? this._scope.describe(element) : ((t4522_s == 0) ? "node '${element.element.id}'" : ((t4522_s == 1) ? "subgraph '${element.element.id}'" : ((t4522_s == 2) ? "edge '${element.element.id}'" : ((t4522_s == 3) ? "participant '${element.element.id}'" : ((t4522_s == 6) ? "note '${element.element.id}'" : ((t4522_s == 7) ? "activation '${element.element.id}'" : "message '${element.element.id}'"))))));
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
		List<(String, AnimationReaderNode)> t4524_l = this.entries(item);
		int t4525_n = t4524_l.length;
		for (int t4526_i = 0; t4526_i < t4525_n; t4526_i++) {
			(String, AnimationReaderNode) t4527_e = t4524_l[t4526_i];
			String key = t4527_e.$1;
			AnimationReaderNode node = t4527_e.$2;
			{
				String t4528_s = key!;
				if (t4528_s == "at") {
					at = node;
				} else if (t4528_s == "value") {
					value = node;
				} else if (t4528_s == "ease") {
					ease = node;
				} else {
					this.report(5, node, "'${key!}' is not a key of a keyframe: write at, value and ease", Suggestions.closest(key!, AnimationReader.KeyframeKeys.cast<String>()), true);
				}
			}
		}
		AnimationReaderNode? t4529_p;
		if ((t4529_p = at) == null) {
			this.report(5, item, "the keyframe has no at: write at: and a time such as 0.5s", null, false);
			return null;
		}
		AnimationReaderNode? t4530_p;
		if ((t4530_p = value) == null) {
			this.report(5, item, "the keyframe has no value: write value: and a value such as ${AnimationReader.example(property)}", null, false);
			return null;
		}
		AnimationValue? read = null;
		AnimationTime? t4531_p;
		if (((t4531_p = this.readTime(t4529_p!)) == null) || ((read = this.readValue(property, t4530_p!)) == null)) {
			return null;
		}
		AnimationEase easing = AnimationEase.linear;
		AnimationReaderNode? t4533_p;
		if ((t4533_p = ease) != null) {
			AnimationEase? t4534_p;
			if ((t4534_p = this.readEase(t4533_p!)) == null) {
				return null;
			}
			easing = t4534_p!;
		}
		return AnimationReaderKeyDraft(AnimationReaderTimeRef.ofAnimationTimeAnimationReaderNode(t4531_p!, t4529_p!), read!, easing);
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
			double? t4536_p;
			if ((((t4536_p = AnimationReader.number(value)) != null) && (t4536_p! >= 0.0)) && (t4536_p! <= 1.0)) {
				return AnimationNumber(t4536_p!);
			}
			this.report(5, node, "${AnimationReader.describe(value)} is not an opacity: write a number from 0 to 1", null, false);
			return null;
		} else if ((property == 2) || (property == 5)) {
			double? t4537_p;
			if (((t4537_p = AnimationReader.number(value)) != null) && (t4537_p! >= 0.0)) {
				return AnimationNumber(t4537_p!);
			}
			this.report(5, node, (property == 2) ? "${AnimationReader.describe(value)} is not a scale: write a factor of 0 or more, such as 1.2" : "${AnimationReader.describe(value)} is not a stroke width: write a number of diagram units of 0 or more, such as 2", null, false);
			return null;
		} else if (property == 1) {
			double? t4538_p = null;
			double? t4539_p = null;
			if ((((value.kind == 4) && (value.items.length == 2)) && ((t4538_p = AnimationReader.number(value.items[0])) != null)) && ((t4539_p = AnimationReader.number(value.items[1])) != null)) {
				return AnimationPoint(t4538_p!, t4539_p!);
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
			int? t4541_p;
			return ((t4541_p = this.readRole(node, "role")) != null) ? (AnimationRoleValue(t4541_p!)) : null;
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
			double? t4546_p;
			if (((((t4546_p = AnimationReader.number(value)) != null) && (t4546_p! >= 1.0)) && (t4546_p! <= 99.0)) && (t4546_p! == t4546_p!.floorToDouble())) {
				return AnimationNumber(t4546_p!);
			}
			this.report(5, node, "${AnimationReader.describe(value)} is not a number of replicas: write a whole number from 1 to 99, or none", null, false);
			return null;
		} else if (property == 12) {
			return this.readFocus(node);
		} else if ((((property == 13) || (property == 14)) || (property == 15)) || (property == 19)) {
			return this.readNote(property, node);
		} else if (property == 20) {
			double? t4547_p;
			return ((t4547_p = this.readSweepDate(node)) != null) ? (AnimationDate(t4547_p!)) : null;
		} else if (property == 21) {
			ScopeElement? column = null;
			return ((column = this.readColumn(node)) != null) ? (AnimationColumn(column!.element.id)) : null;
		} else if (property == 22) {
			double? t4549_p;
			return ((t4549_p = this.readBarValue(node)) != null) ? (AnimationNumber(t4549_p!)) : null;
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
			double? t4551_p;
			if (((((t4551_p = AnimationReader.number(value)) != null) && (t4551_p! >= 0.0)) && (t4551_p! == t4551_p!.floorToDouble())) && (t4551_p! <= 2147483647.0)) {
				return AnimationNumber(t4551_p!);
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
		double? t4552_p;
		if (((t4552_p = AnimationReader.number(node.value)) != null) && t4552_p!.isFinite) {
			return t4552_p!;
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
			double? t4556_p;
			if ((t4556_p = plan!.parse(text!)) != null) {
				return t4556_p!;
			}
			List<ScopeElement> found = <ScopeElement>[];
			List<(double, double)?> span = List<(double, double)?>.filled(1, null);
			ScopeElement t4557_p;
			if (((this._scope.resolve(text!, found, List<String?>.filled(1, null), null) == null) && ((found != null) && ((found.length == 1) && ((identical(t4557_p = found[0], t4557_p)) || true)))) && (dictionaryTryGetValue<String, (double, double)>(plan!.tasks, t4557_p.element.id, span, (0.0, 0.0)))) {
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
		ScopeElement t4561_p;
		if (((((text = (scalar == null) ? null : StringTrim.trimString(scalar!)) != null) && (text!.length > 0)) && (this._scope.resolve(text!, found, List<String?>.filled(1, null), null) == null)) && ((found != null) && ((found.length == 1) && ((identical(t4561_p = found[0], t4561_p)) || true)))) {
			List<ScopeElement> t4562_l = board!.columns;
			int t4563_n = t4562_l.length;
			for (int t4564_i = 0; t4564_i < t4563_n; t4564_i++) {
				ScopeElement known = t4562_l[t4564_i];
				{
					if (known == t4561_p) {
						return t4561_p;
					}
				}
			}
		}
		List<String> labels = <String>[];
		List<ScopeElement> t4565_l = board!.columns;
		int t4566_n = t4565_l.length;
		for (int t4567_i = 0; t4567_i < t4566_n; t4567_i++) {
			ScopeElement known = t4565_l[t4567_i];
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
		int t4569_p = 0;
		if (((text = AnimationReader.scalar(node.value)) != null) && ((t4569_p = ArrayIndexOf.indexOfStringArrayString(AnimationReader.RoleNames, text!)) >= 0)) {
			return t4569_p;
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
		List<(String, AnimationReaderNode)> t4573_l = this.entries(node);
		int t4574_n = t4573_l.length;
		for (int t4575_i = 0; t4575_i < t4574_n; t4575_i++) {
			(String, AnimationReaderNode) t4576_e = t4573_l[t4575_i];
			String key = t4576_e.$1;
			AnimationReaderNode child = t4576_e.$2;
			{
				String t4577_s = key!;
				if (t4577_s == "text") {
					String? written = null;
					if (!(((written = AnimationReader.scalar(child.value)) != null) && (written!.length > 0))) {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a badge's text: write a short text, such as timeout", null, false);
						return null;
					}
					text = written!;
				} else if (t4577_s == "as") {
					int? t4580_p;
					if ((t4580_p = this.readRole(child, "the badge")) == null) {
						return null;
					}
					role = t4580_p!;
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
		String? t4581_s = AnimationReader.scalar(node.value);
		if (t4581_s == "on") {
			return AnimationFocus.on;
		} else if (t4581_s == "close") {
			return AnimationFocus.closeIn;
		} else if (t4581_s == "none") {
			return AnimationNone.instance;
		} else if (true) {
			this.report(5, node, "${AnimationReader.describe(node.value)} is not a focus: write on, close to move the view in too, or none", (t4581_s == null) ? null : Suggestions.closest(t4581_s!, AnimationReader.FocusValues.cast<String>()), false);
			return null;
		}
	}

	AnimationValue? readNote(int property, AnimationReaderNode node) {
		(String, String, List<String?>) t4582_t = (property == 13) ? ("callout", "text", AnimationReader.BadgeKeys) : ((property == 14) ? ("group", "label", AnimationReader.GroupKeys) : ((property == 19) ? ("note", "text", AnimationReader.BadgeKeys) : ("because", "text", AnimationReader.BadgeKeys)));
		String? name = t4582_t.$1;
		String? textKey = t4582_t.$2;
		List<String?>? keys = t4582_t.$3;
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
		List<(String, AnimationReaderNode)> t4585_l = this.entries(node);
		int t4586_n = t4585_l.length;
		for (int t4587_i = 0; t4587_i < t4586_n; t4587_i++) {
			(String, AnimationReaderNode) t4588_e = t4585_l[t4587_i];
			String key = t4588_e.$1;
			AnimationReaderNode child = t4588_e.$2;
			{
				if (key! == textKey!) {
					String? written = null;
					if ((written = AnimationReader.scalar(child.value)) == null) {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not the ${textKey!} of a ${name!}: ${form}", null, false);
						return null;
					}
					text = written!;
				} else if (key! == "as") {
					int? t4590_p;
					if ((t4590_p = this.readRole(child, "the ${name!}")) == null) {
						return null;
					}
					role = t4590_p!;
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
			double? t4591_p;
			return ((t4591_p = this.countNumber(node)) != null) ? (AnimationCount(t4591_p!, "", null)) : null;
		}
		if (value.kind != 5) {
			this.report(5, node, "${AnimationReader.describe(value)} is not a count: write a number, { value: 1200, unit: ms, as: warn } with as ok, fail, warn or info, or none", null, false);
			return null;
		}
		double? number = null;
		String unit = "";
		int? role = null;
		List<(String, AnimationReaderNode)> t4592_l = this.entries(node);
		int t4593_n = t4592_l.length;
		for (int t4594_i = 0; t4594_i < t4593_n; t4594_i++) {
			(String, AnimationReaderNode) t4595_e = t4592_l[t4594_i];
			String key = t4595_e.$1;
			AnimationReaderNode child = t4595_e.$2;
			{
				String t4596_s = key!;
				if (t4596_s == "value") {
					double? t4597_p;
					if ((t4597_p = this.countNumber(child)) == null) {
						return null;
					}
					number = t4597_p!;
				} else if (t4596_s == "unit") {
					String? written = null;
					if ((written = AnimationReader.scalar(child.value)) == null) {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a unit: write the text after the number, such as ms", null, false);
						return null;
					}
					unit = written!;
				} else if (t4596_s == "as") {
					int? t4599_p;
					if ((t4599_p = this.readRole(child, "the count")) == null) {
						return null;
					}
					role = t4599_p!;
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
		double? t4600_p;
		if (((t4600_p = AnimationReader.number(node.value)) != null) && (t4600_p!.abs() <= 1000000000000000.0)) {
			return t4600_p!;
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
		int t4602_p = 0;
		if (((((text = AnimationReader.scalar(value)) != null) && AnimationGrammar.tryMeter(text!, filled, slots)) && (((t4602_p = slots[0]) >= 1) && (t4602_p <= 64))) && (filled[0] <= slots[0])) {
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
		List<(String, AnimationReaderNode)> t4603_l = this.entries(node);
		int t4604_n = t4603_l.length;
		for (int t4605_i = 0; t4605_i < t4604_n; t4605_i++) {
			(String, AnimationReaderNode) t4606_e = t4603_l[t4605_i];
			String key = t4606_e.$1;
			AnimationReaderNode child = t4606_e.$2;
			{
				String t4607_s = key!;
				if (t4607_s == "pattern") {
					pattern = <double>[];
					if ((child.value.kind == 4) && (child.value.items.length > 0)) {
						List<MermaidValue> t4608_l = child.value.items;
						int t4609_n = t4608_l.length;
						for (int t4610_i = 0; t4610_i < t4609_n; t4610_i++) {
							MermaidValue item = t4608_l[t4610_i];
							{
								double? t4611_p;
								if (((t4611_p = AnimationReader.number(item)) != null) && (t4611_p! >= 0.0)) {
									pattern!.add(t4611_p!);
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
				} else if (t4607_s == "offset") {
					double? t4612_p;
					if ((t4612_p = AnimationReader.number(child.value)) != null) {
						offset = t4612_p!;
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
		List<(String, AnimationReaderNode)> t4613_l = this.entries(node);
		int t4614_n = t4613_l.length;
		for (int t4615_i = 0; t4615_i < t4614_n; t4615_i++) {
			(String, AnimationReaderNode) t4616_e = t4613_l[t4615_i];
			String key = t4616_e.$1;
			AnimationReaderNode child = t4616_e.$2;
			{
				String t4617_s = key!;
				if (t4617_s == "begin") {
					begin = child;
				} else if (t4617_s == "dur") {
					dur = child;
				} else if (t4617_s == "ease") {
					ease = this.readEase(child) ?? AnimationEase.linear;
				} else if (t4617_s == "dot") {
					dot = this.readDot(child);
					drawingDropped |= dot == null;
				} else if (t4617_s == "highlight") {
					highlight = this.readHighlightAnimationReaderNode(child);
					drawingDropped |= highlight == null;
				} else if (t4617_s == "token") {
					token = this.readToken(child, "token");
					drawingDropped |= token == null;
				} else if (t4617_s == "becomes") {
					becomes = this.readToken(child, "becomes");
				} else if (t4617_s == "ends") {
					ends = this.readEnds(child);
				} else if (t4617_s == "stream") {
					stream = this.readRate(child);
					drawingDropped |= stream == null;
				} else if ((t4617_s == "draw") || (t4617_s == "erase")) {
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
		AnimationReaderNode? t4618_p;
		if ((t4618_p = begin) != null) {
			beginTime = this.readTime(t4618_p!);
		} else {
			this.report(5, node, "the travel has no begin: write begin: and a time such as 0s", null, false);
		}
		AnimationReaderNode? t4619_p;
		if ((t4619_p = dur) != null) {
			duration = this.readDuration(t4619_p!);
		} else {
			this.report(5, node, "the travel has no dur: write dur: and a duration such as 1s", null, false);
		}
		bool draws = (((((dot != null) || (highlight != null)) || (token != null)) || (becomes != null)) || (stream != null)) || (link != null);
		if ((!draws) && (!drawingDropped)) {
			this.report(5, node, "the travel draws nothing: write dot: true, highlight: true, token, stream or draw", null, false);
		}
		AnimationTime? t4620_p;
		TimeSpan? t4621_p = null;
		if ((((t4620_p = beginTime) == null) || ((t4621_p = duration) == null)) || (!draws)) {
			draft.failed = true;
			return;
		}
		AnimationReaderTravelDraft travel = AnimationReaderTravelDraft(AnimationReaderTimeRef.ofAnimationTimeAnimationReaderNode(t4620_p!, begin!), t4621_p!, ease, dot, highlight);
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
		List<(String, AnimationReaderNode)> t4624_l = this.entries(node);
		int t4625_n = t4624_l.length;
		for (int t4626_i = 0; t4626_i < t4625_n; t4626_i++) {
			(String, AnimationReaderNode) t4627_e = t4624_l[t4626_i];
			String key = t4627_e.$1;
			AnimationReaderNode child = t4627_e.$2;
			{
				String t4628_s = key!;
				if (t4628_s == "text") {
					String? written = null;
					if ((written = AnimationReader.scalar(child.value)) != null) {
						label = written!;
					} else {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a ${name}'s text: write a short text, such as \"GET /orders\"", null, false);
					}
				} else if (t4628_s == "as") {
					role = this.readRole(child, "the ${name}");
				} else {
					this.report(5, child, "'${key!}' is not a key of a ${name}: write text and as", Suggestions.closest(key!, AnimationReader.BadgeKeys.cast<String>()), true);
				}
			}
		}
		return AnimationToken(label, role);
	}

	int readEnds(AnimationReaderNode node) {
		String? t4630_s = AnimationReader.scalar(node.value);
		if (t4630_s == "arrives") {
			return 0;
		} else if (t4630_s == "lost") {
			return 1;
		} else if (t4630_s == "stall") {
			return 2;
		} else if (true) {
			this.report(5, node, "${AnimationReader.describe(node.value)} is not an end of a travel: write arrives, lost or stall", (t4630_s == null) ? null : Suggestions.closest(t4630_s!, AnimationReader.EndNames.cast<String>()), false);
			return 0;
		}
	}

	int? readRate(AnimationReaderNode node) {
		String? text = null;
		int t4632_p = 0;
		if (((text = AnimationReader.scalar(node.value)) != null) && ((t4632_p = ArrayIndexOf.indexOfStringArrayString(AnimationReader.RateNames, text!)) >= 0)) {
			return t4632_p;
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
		List<(String, AnimationReaderNode)> t4634_l = this.entries(node);
		int t4635_n = t4634_l.length;
		for (int t4636_i = 0; t4636_i < t4635_n; t4636_i++) {
			(String, AnimationReaderNode) t4637_e = t4634_l[t4636_i];
			String key = t4637_e.$1;
			AnimationReaderNode child = t4637_e.$2;
			{
				String t4638_s = key!;
				if (t4638_s == "r") {
					double? t4639_p;
					if (((t4639_p = AnimationReader.number(child.value)) != null) && (t4639_p! > 0.0)) {
						radius = t4639_p!;
					} else {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a radius: write a number of diagram units more than 0, such as 4", null, false);
					}
				} else if (t4638_s == "fill") {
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
		List<(String, AnimationReaderNode)> t4641_l = this.entries(node);
		int t4642_n = t4641_l.length;
		for (int t4643_i = 0; t4643_i < t4642_n; t4643_i++) {
			(String, AnimationReaderNode) t4644_e = t4641_l[t4643_i];
			String key = t4644_e.$1;
			AnimationReaderNode child = t4644_e.$2;
			{
				String t4645_s = key!;
				if (t4645_s == "width") {
					double? t4646_p;
					if (((t4646_p = AnimationReader.number(child.value)) != null) && (t4646_p! > 0.0)) {
						width = t4646_p!;
					} else {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not a width: write a number of diagram units more than 0, such as 4", null, false);
					}
				} else if (t4645_s == "opacity") {
					double? t4647_p;
					if ((((t4647_p = AnimationReader.number(child.value)) != null) && (t4647_p! >= 0.0)) && (t4647_p! <= 1.0)) {
						opacity = t4647_p!;
					} else {
						this.report(5, child, "${AnimationReader.describe(child.value)} is not an opacity: write a number from 0 to 1", null, false);
					}
				} else if (t4645_s == "until") {
					AnimationTime? t4648_p;
					if ((t4648_p = this.readTime(child)) != null) {
						until = AnimationReaderTimeRef.ofAnimationTimeAnimationReaderNode(t4648_p!, child);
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
		List<AnimationReaderTrackDraft> t4650_l = this._tracks;
		int t4651_n = t4650_l.length;
		for (int t4652_i = 0; t4652_i < t4651_n; t4652_i++) {
			AnimationReaderTrackDraft draft = t4650_l[t4652_i];
			{
				if (draft.failed) {
					continue;
				}
				List<AnimationReaderTimeRef> t4653_l = draft.times();
				int t4654_n = t4653_l.length;
				for (int t4655_i = 0; t4655_i < t4654_n; t4655_i++) {
					AnimationReaderTimeRef time = t4653_l[t4655_i];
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
			List<AnimationReaderTrackDraft> t4658_l = this._tracks;
			int t4659_n = t4658_l.length;
			for (int t4660_i = 0; t4660_i < t4659_n; t4660_i++) {
				AnimationReaderTrackDraft draft = t4658_l[t4660_i];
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
		List<AnimationReaderTrackDraft> t4661_l = this._tracks;
		int t4662_n = t4661_l.length;
		for (int t4663_i = 0; t4663_i < t4662_n; t4663_i++) {
			AnimationReaderTrackDraft draft = t4661_l[t4663_i];
			{
				if ((!draft.failed) && (!draft.resolved)) {
					pending.add(draft);
				}
			}
		}
		List<AnimationReaderTrackDraft> t4664_l = pending;
		int t4665_n = t4664_l.length;
		for (int t4666_i = 0; t4666_i < t4665_n; t4666_i++) {
			AnimationReaderTrackDraft draft = t4664_l[t4666_i];
			{
				this._checkpoint.check(0, 0);
				List<(AnimationReaderTrackDraft, AnimationReaderTimeRef)> t4667_l = draft.dependencies;
				int t4668_n = t4667_l.length;
				for (int t4669_i = 0; t4669_i < t4668_n; t4669_i++) {
					(AnimationReaderTrackDraft, AnimationReaderTimeRef) t4670_e = t4667_l[t4669_i];
					AnimationReaderTrackDraft track = t4670_e.$1;
					AnimationReaderTimeRef time = t4670_e.$2;
					{
						if ((!pending.contains(track!)) || (!AnimationReader.reaches(track!, draft, pending))) {
							continue;
						}
						List<String> members = <String>[];
						List<AnimationReaderTrackDraft> t4671_l = pending;
						int t4672_n = t4671_l.length;
						for (int t4673_i = 0; t4673_i < t4672_n; t4673_i++) {
							AnimationReaderTrackDraft member = t4671_l[t4673_i];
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
		List<AnimationReaderTrackDraft> t4674_l = pending;
		int t4675_n = t4674_l.length;
		for (int t4676_i = 0; t4676_i < t4675_n; t4676_i++) {
			AnimationReaderTrackDraft draft = t4674_l[t4676_i];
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
			List<(AnimationReaderTrackDraft, AnimationReaderTimeRef)> t4677_l = stack_.pop().dependencies;
			int t4678_n = t4677_l.length;
			for (int t4679_i = 0; t4679_i < t4678_n; t4679_i++) {
				(AnimationReaderTrackDraft, AnimationReaderTimeRef) t4680_e = t4677_l[t4679_i];
				AnimationReaderTrackDraft next = t4680_e.$1;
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
			TimeSpan? t4682_p;
			if ((t4682_p = this.absolute(travel!.begin)) == null) {
				draft.failed = true;
				return;
			}
			if (TimeSpan.lessThan(t4682_p!, TimeSpan.zero)) {
				this.report(5, travel!.begin.node, "the begin is ${AnimationGrammar.seconds(TimeSpan.unaryNegation(t4682_p!))} before the start of the cycle: write a time such as 0.5s or 500ms, or a track's begin or end such as intro.end + 0.2s", null, false);
				draft.failed = true;
				return;
			}
			TimeSpan? t4683_p;
			if ((t4683_p = this.sum(t4682_p!, travel!.duration, travel!.begin.node)) == null) {
				draft.failed = true;
				return;
			}
			draft.begin = t4682_p!;
			draft.end = t4683_p!;
			draft.resolved = true;
			return;
		}
		List<AnimationReaderKeyDraft> t4684_l = draft.keys;
		int t4685_n = t4684_l.length;
		for (int t4686_i = 0; t4686_i < t4685_n; t4686_i++) {
			AnimationReaderKeyDraft key = t4684_l[t4686_i];
			{
				TimeSpan? t4687_p;
				if ((t4687_p = this.absolute(key.at)) == null) {
					key.dropped = true;
					continue;
				}
				key.time = t4687_p!;
				if (TimeSpan.lessThan(key.time, TimeSpan.zero)) {
					this.report(5, key.at.node, "the time is ${AnimationGrammar.seconds(TimeSpan.unaryNegation(key.time))} before the start of the cycle: write a time such as 0.5s or 500ms, or a track's begin or end such as intro.end + 0.2s", null, false);
					key.dropped = true;
				}
			}
		}
		List<AnimationReaderKeyDraft> keys = <AnimationReaderKeyDraft>[];
		List<AnimationReaderKeyDraft> t4688_l = draft.keys;
		int t4689_n = t4688_l.length;
		for (int t4690_i = 0; t4690_i < t4689_n; t4690_i++) {
			AnimationReaderKeyDraft key = t4688_l[t4690_i];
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
		List<AnimationReaderTrackDraft> t4691_l = this._tracks;
		int t4692_n = t4691_l.length;
		for (int t4693_i = 0; t4693_i < t4692_n; t4693_i++) {
			AnimationReaderTrackDraft draft = t4691_l[t4693_i];
			{
				AnimationReaderHighlightDraft? highlight = null;
				if ((!draft.resolved) || ((highlight = (draft.travel == null) ? null : draft.travel!.highlight) == null)) {
					continue;
				}
				highlight!.resolved = draft.end;
				AnimationReaderTimeRef? t4695_p;
				if ((t4695_p = highlight!.until) == null) {
					continue;
				}
				String? name = null;
				if ((name = t4695_p!.time.track) != null) {
					AnimationReaderTrackDraft? track = this.lookup(name!, t4695_p!.node, List<bool>.filled(1, false));
					if ((track == null) || (!track!.resolved)) {
						continue;
					}
				}
				TimeSpan? t4697_p;
				if ((t4697_p = this.absolute(t4695_p!)) == null) {
					continue;
				}
				if (TimeSpan.lessThan(t4697_p!, draft.begin)) {
					this.report(5, t4695_p!.node, "the highlight ends at ${AnimationGrammar.seconds(t4697_p!)}, before the travel begins at ${AnimationGrammar.seconds(draft.begin)}: write a time at or after its begin", null, false);
					continue;
				}
				highlight!.resolved = t4697_p!;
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
		List<(String, AnimationReaderNode)> t4698_l = this.entries(item);
		int t4699_n = t4698_l.length;
		for (int t4700_i = 0; t4700_i < t4699_n; t4700_i++) {
			(String, AnimationReaderNode) t4701_e = t4698_l[t4700_i];
			String key = t4701_e.$1;
			AnimationReaderNode node = t4701_e.$2;
			{
				String t4702_s = key!;
				if (t4702_s == "at") {
					at = node;
				} else if (t4702_s == "label") {
					String? text = null;
					if ((text = AnimationReader.scalar(node.value)) != null) {
						label = text!;
					} else {
						this.report(5, node, "${AnimationReader.describe(node.value)} is not a label: write the step's caption as text", null, false);
					}
				} else if (t4702_s == "from") {
					from = this.readEnd(node);
				} else if (t4702_s == "to") {
					to = this.readEnd(node);
				} else {
					this.report(5, node, "'${key!}' is not a key of a mark: write at, label, from and to", Suggestions.closest(key!, AnimationReader.MarkKeys.cast<String>()), true);
				}
			}
		}
		AnimationReaderNode? t4704_p;
		if ((t4704_p = at) == null) {
			this.report(5, item, "the mark has no at: write at: and the time its step ends, such as 2s or intro.end", null, false);
			return;
		}
		AnimationTime? t4705_p;
		if ((t4705_p = this.readTime(t4704_p!)) == null) {
			return;
		}
		String? name = null;
		AnimationReaderTrackDraft? t4707_p = null;
		if (((name = t4705_p!.track) != null) && (!(((t4707_p = this.lookup(name!, t4704_p!, List<bool>.filled(1, false))) != null) && (t4707_p!.resolved == true)))) {
			return;
		}
		TimeSpan? t4709_p;
		if ((t4709_p = this.absolute(AnimationReaderTimeRef.ofAnimationTimeAnimationReaderNode(t4705_p!, t4704_p!))) == null) {
			return;
		}
		if (TimeSpan.lessThan(t4709_p!, TimeSpan.zero)) {
			this.report(5, t4704_p!, "the time is ${AnimationGrammar.seconds(TimeSpan.unaryNegation(t4709_p!))} before the start of the cycle: write a time such as 0.5s or 500ms, or a track's begin or end such as intro.end + 0.2s", null, false);
			return;
		}
		this._marks.add(AnimationReaderMarkDraft(t4709_p!, label, from, to));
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
		List<AnimationReaderTrackDraft> t4713_l = this._tracks;
		int t4714_n = t4713_l.length;
		for (int t4715_i = 0; t4715_i < t4714_n; t4715_i++) {
			AnimationReaderTrackDraft draft = t4713_l[t4715_i];
			{
				AnimationReaderTravelDraft? t4716_p = null;
				if (((!draft.plays) || (!draft.resolved)) || (((((((t4716_p = draft.travel) != null) && (t4716_p!.dot == null)) && (t4716_p!.token == null)) && (t4716_p!.becomes == null)) && (t4716_p!.stream == null)) && (t4716_p!.link == null))) {
					continue;
				}
				AnimationReaderTravelDraft? t4722_s;
				String key_1 = draft.target!;
				int key_2 = draft.property;
				int key_3 = (((t4722_s = draft.travel) != null) && (t4722_s!.stream != null)) ? 1 : (((t4722_s != null) && (t4722_s!.link != null)) ? 2 : 0);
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
		List<AnimationReaderTrackDraft> t4727_l = this._tracks;
		int t4728_n = t4727_l.length;
		for (int t4729_i = 0; t4729_i < t4728_n; t4729_i++) {
			AnimationReaderTrackDraft draft = t4727_l[t4729_i];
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
		List<AnimationReaderMarkDraft> t4731_l = marks;
		int t4732_n = t4731_l.length;
		for (int t4733_i = 0; t4733_i < t4732_n; t4733_i++) {
			AnimationReaderMarkDraft mark = t4731_l[t4733_i];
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
		DiagramAnimation t4734_new = DiagramAnimation();
		t4734_new.duration = duration;
		t4734_new.loop = this._loop;
		t4734_new.hold = this.hold;
		t4734_new.intro = this.introList(steps);
		t4734_new.tracks = tracks;
		t4734_new.steps = steps;
		t4734_new.problems = <AnimationProblem>[...AnimationReader.byPosition(this._problems)];
		return t4734_new;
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
		AnimationReaderNode? t4735_p;
		if ((t4735_p = this._introNode) != null) {
			List<String> earlier = <String>[];
			for (int i = 0; (i + 1) < steps.length; i++) {
				earlier.add(AnimationGrammar.seconds(steps[i].end));
			}
			String ends = StringJoin.joinStringIEnumerable(", ", earlier);
			this.report(5, t4735_p!, (ends.length == 0) ? "the animation has one step, so it has no intro: remove intro" : "intro is ${AnimationGrammar.seconds(intro)}, which is not the end of a step before the last: write one of ${ends}, or 0s for no intro", null, false);
		}
		return TimeSpan.zero;
	}

	static AnimationTrack toTrack(AnimationReaderTrackDraft draft) {
		AnimationTravel? resolved = null;
		AnimationReaderTravelDraft? travel = null;
		if ((travel = draft.travel) != null) {
			AnimationReaderHighlightDraft? h = null;
			AnimationTravel t4738_new = AnimationTravel(draft.begin, travel!.duration, travel!.ease, travel!.dot, ((h = travel!.highlight) != null) ? (AnimationHighlight(h!.width, h!.opacity, h!.resolved)) : null);
			t4738_new.token = travel!.token;
			t4738_new.becomes = travel!.becomes;
			t4738_new.ends = travel!.ends;
			t4738_new.stream = travel!.stream;
			t4738_new.link = travel!.link;
			resolved = t4738_new;
		}
		AnimationTrack t4739_new = AnimationTrack();
		t4739_new.id = draft.id;
		t4739_new.target = draft.target!;
		t4739_new.elements = <AnimationElement>[...draft.elements];
		t4739_new.reversed = <AnimationElement>[...draft.reversed];
		t4739_new.property = draft.property;
		t4739_new.keyframes = AnimationReader.keyframesOf(draft.keys).cast<AnimationKeyframe>();
		t4739_new.travel = resolved;
		t4739_new.begin = draft.begin;
		t4739_new.end = draft.end;
		return t4739_new;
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
		int t4741_s;
		return ((t4741_s = value.kind) == 3) ? value.string : (((t4741_s == 2) || (t4741_s == 1)) ? PreambleParser.toJsString(value) : null);
	}

	static double? number(MermaidValue value) {
		return ((value.kind == 2) && value.number.isFinite) ? value.number : null;
	}

	static String describe(MermaidValue value) {
		String? text = null;
		return ((text = AnimationReader.scalar(value)) != null) ? "'${text!}'" : "a ${AnimationReader.kind(value)}";
	}

	static String kind(MermaidValue value) {
		int t4743_s;
		return ((t4743_s = value.kind) == 5) ? "map" : ((t4743_s == 4) ? "list" : ((t4743_s == 0) ? "null" : ((t4743_s == 1) ? "boolean" : ((t4743_s == 2) ? "number" : "string"))));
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
