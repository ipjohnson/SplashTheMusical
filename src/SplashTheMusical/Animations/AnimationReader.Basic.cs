using InauguralSwim;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Animations;

/// <summary>
/// The basic syntax: a preset or a list of steps, expanded into the tracks and marks of the advanced syntax, which the
/// rest of the reader reads as it reads the block's own.
/// </summary>
internal sealed partial class AnimationReader
{
	internal static readonly string[] ActionNames = BuildActionNames();

	private static string[] BuildActionNames() =>
	[
		"show", "hide", "highlight", "travel", "flow", "mark", "badge", "count", "fill", "clear",
		"focus", "callout", "group", "because",
		"hang", "fail", "cut", "restore", "cascade", "retry", "scale", "recover", "ghost",
		"ping", "stream", "draw", "erase",
		"run", "try",
		"play", "note",
		"sweep",
		"move", "expand",
		"set",
		"trace",
		"type", "press",
	];

	private static readonly string[] StepKeys = [.. ActionNames, "label", "duration", "state", "drill"];
	private static readonly string[] NoteActionKeys = BuildNoteActionKeys();
	private static string[] BuildNoteActionKeys() => ["span", "text", "as"];
	private static readonly string[] BadgeActionKeys = BuildBadgeActionKeys();
	private static string[] BuildBadgeActionKeys() => ["at", "text", "as"];
	private static readonly string[] CountActionKeys = BuildCountActionKeys();
	private static string[] BuildCountActionKeys() => ["at", "from", "to", "unit", "as"];
	private static readonly string[] FillActionKeys = BuildFillActionKeys();
	private static string[] BuildFillActionKeys() => ["at", "value"];
	private static readonly string[] FocusActionKeys = BuildFocusActionKeys();
	private static string[] BuildFocusActionKeys() => ["at", "close"];
	private static readonly string[] GroupActionKeys = BuildGroupActionKeys();
	private static string[] BuildGroupActionKeys() => ["nodes", "label", "as"];
	private static readonly string[] BecauseActionKeys = BuildBecauseActionKeys();
	private static string[] BuildBecauseActionKeys() => ["route", "text", "as"];
	private static readonly string[] CascadeKeys = BuildCascadeKeys();
	private static string[] BuildCascadeKeys() => ["route", "reason"];
	private static readonly string[] RetryKeys = BuildRetryKeys();
	private static string[] BuildRetryKeys() => ["route", "times", "backoff", "succeeds"];
	private static readonly string[] TravelActionKeys = BuildTravelActionKeys();
	private static string[] BuildTravelActionKeys() => ["route", "from", "to", "token", "becomes", "as", "each", "ends", "speed"];
	private static readonly string[] PingActionKeys = BuildPingActionKeys();
	private static string[] BuildPingActionKeys() => ["route", "from", "to", "request", "reply", "as", "speed"];
	private static readonly string[] StreamActionKeys = BuildStreamActionKeys();
	private static string[] BuildStreamActionKeys() => ["route", "from", "to", "rate", "always"];
	private static readonly string[] TryKeys = BuildTryKeys();
	private static string[] BuildTryKeys() => ["route", "reason"];
	private static readonly string[] MoveKeys = BuildMoveKeys();
	private static string[] BuildMoveKeys() => ["cards", "to"];
	private static readonly string[] SetActionKeys = BuildSetActionKeys();
	private static string[] BuildSetActionKeys() => ["bar", "value"];
	/// <summary>How long a screen's state takes to fade into the next, or the step when it is shorter.</summary>
	private static readonly TimeSpan StateFade = TimeSpan.FromSeconds(0.3);

	/// <summary>The time a screen's step takes to read for each word of its targets' text, about 240 words a minute.</summary>
	private static readonly TimeSpan ReadingPerWord = TimeSpan.FromSeconds(0.25);

	/// <summary>The least time a screen's step takes to read, so a highlight holds long enough to see.</summary>
	private static readonly TimeSpan ReadingLeast = TimeSpan.FromSeconds(1.2);

	/// <summary>The most time a screen's step takes to read.</summary>
	private static readonly TimeSpan ReadingMost = TimeSpan.FromSeconds(5);

	/// <summary>The actions a screen's step takes, as docs/mockup.md lists them.</summary>
	private static readonly ActionKind[] ScreenActions = BuildScreenActions();
	private static ActionKind[] BuildScreenActions() =>
		[ActionKind.Show, ActionKind.Hide, ActionKind.Highlight, ActionKind.Focus, ActionKind.Callout, ActionKind.Badge, ActionKind.Mark, ActionKind.Clear, ActionKind.Type, ActionKind.Press];

	/// <summary>The screen's actions as a sentence lists them.</summary>
	private const string ScreenActionList = "show, hide, highlight, focus, callout, badge, mark, clear, type or press";

	private const string ActionList = "show, hide, highlight, travel, flow, mark, badge, count, fill, clear, focus, callout, group, because, hang, fail, cut, restore, cascade, retry, scale, recover, ghost, ping, stream, draw, erase, run, try, play, note, sweep, move, expand, set or trace";

	/// <summary>How much longer than a step a <c>speed: slow</c> message takes.</summary>
	private const double SlowSpeed = 2;

	/// <summary>How much of a step a <c>speed: fast</c> message takes.</summary>
	private const double FastSpeed = 0.5;

	/// <summary>The opacity a <c>cut</c> fades its link to.</summary>
	private const double CutOpacity = 0.35;

	/// <summary>The opacity a <c>ghost</c> fades its target to.</summary>
	private const double GhostOpacity = 0.4;

	/// <summary>The most attempts a <c>retry</c> makes.</summary>
	internal const int MaxRetries = 10;

	/// <summary>The attempts of a <c>retry</c> that names none.</summary>
	private const int DefaultRetries = 3;

	/// <summary>The share of its step a <c>hang</c>'s wait rolls through, so the step's end shows the wait.</summary>
	private const double HangShare = 0.75;

	/// <summary>The slots of a <c>fill</c> whose value names none and whose target has no meter yet.</summary>
	private const int DefaultSlots = 8;

	/// <summary>The speed of <c>flow</c>'s dashes in diagram units a second: mermaid's <c>edge-animation-fast</c> moves them 900 in 20 s.</summary>
	private const double FlowSpeed = 45;

	private const double FlowDash = 9;
	private const double FlowGap = 5;

	/// <summary>
	/// The steps a <c>run</c> rests on its last state after its last transition, so the ring has moved before the step's
	/// end and the step's still shows it.
	/// </summary>
	private const double RunRest = 0.5;

	/// <summary>The scale a <c>highlight</c> pulses a node to.</summary>
	private const double PulsePeak = 1.12;

	/// <summary>The scale a <c>highlight</c> keeps a node at until the next step begins.</summary>
	private const double PulseHeld = 1.06;

	/// <summary>
	/// How far a <c>highlight</c> pulls a pie's slice out at a quarter of the step, before it settles at
	/// <see cref="HighlightPull"/> until the next step begins.
	/// </summary>
	internal const double PulsePull = 15;

	/// <summary>How far out along its direction a <c>show</c> slides a pie's slice in from, and a <c>hide</c> slides it out to.</summary>
	internal const double ShowSlide = 40;

	/// <summary>How far a level a <c>drill</c> moves to slides in, and the level before it slides out, in diagram units.</summary>
	internal const double DrillSlide = 32;

	/// <summary>The levels the steps <c>drill</c> to, the top level first once a step names one, by their index in a step.</summary>
	private readonly List<LevelTrail> _drills = [];

	private enum ActionKind
	{
		Show,
		Hide,
		Highlight,
		Travel,
		Flow,
		Mark,
		Badge,
		Count,
		Fill,
		Clear,
		Focus,
		Callout,
		Group,
		Because,
		Hang,
		Fail,
		Cut,
		Restore,
		Cascade,
		Retry,
		Scale,
		Recover,
		Ghost,
		Ping,
		Stream,
		Draw,
		Erase,
		Run,
		Try,
		Play,
		Note,
		Sweep,
		Move,
		Expand,
		Set,
		Trace,
		Type,
		Press,
	}

	/// <summary>
	/// The block of tracks and marks a block that is a map or a preset name expands to, or <c>null</c> when it has no
	/// preset and no steps or the diagram has no natural order. Its options are the ones the reader read: a valid
	/// duration, loop and hold.
	/// </summary>
	private MermaidValue? ExpandBlock(Node root)
	{
		if (!_scope.Animated || _order is null)
		{
			return null;
		}

		Expansion? expansion;
		BlockParts? parts = null;
		List<EndingDraft> endings = [];
		if (root.Value is { Kind: MermaidValueKind.String, String: "auto" or "point" } && PointHighlights(root) is { } picked)
		{
			_hold ??= TimeSpan.Zero;
			expansion = Highlight(null, picked, new BlockParts());
		}
		else if (root.Value.Kind == MermaidValueKind.String && Presets.Contains(root.Value.String))
		{
			expansion = ExpandPreset(root, root.Value.String, null);
		}
		else if (root.Value.Kind == MermaidValueKind.Mapping)
		{
			parts = ReadOptions(root);
			endings = parts.Endings is { } list ? ReadEndingList(list, parts.Marks is not null) : [];
			expansion = ExpandBasic(parts, endings.Count > 0 ? endings[0] : null);

			// The first ending may have no steps of its own where a later one has.
			if (expansion is null && endings.Exists(e => e.Steps is not null))
			{
				expansion = new Expansion([], [], TimeSpan.Zero);
			}
		}
		else
		{
			return null;
		}

		if (expansion is null)
		{
			return null;
		}

		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		if (_duration is { } duration)
		{
			entries["duration"] = Time(duration);
		}

		if (!_loop)
		{
			entries["loop"] = MermaidValue.False;
		}

		if (_hold is not null || _stepDuration is not null)
		{
			entries["hold"] = Time(Hold);
		}

		// The block's own marks replace the steps the expansion's intro ends one of.
		if ((_intro ?? (parts is null || parts.Marks is null ? expansion.Intro : TimeSpan.Zero)) is { Ticks: > 0 } intro)
		{
			entries["intro"] = Time(intro);
		}

		if (endings.Count > 0)
		{
			ExpandEndings(entries, parts!, endings, expansion);
			return MermaidValue.FromEntries(entries);
		}

		var tracks = Values(Kept(expansion.Tracks, [parts is null ? null : parts.Tracks]));
		if (parts is not null && parts.Tracks is { } own)
		{
			tracks.AddRange(own.Value.Items);
		}

		if (tracks.Count > 0)
		{
			entries["tracks"] = MermaidValue.FromItems(tracks);
		}

		var marks = parts is not null && parts.Marks is { } ownMarks ? [.. ownMarks.Value.Items] : Values(expansion.Marks, 0, expansion.Marks.Count);
		if (marks.Count > 0)
		{
			entries["marks"] = MermaidValue.FromItems(marks);
		}

		return MermaidValue.FromEntries(entries);
	}

	/// <summary>
	/// Adds the expansion of a block with endings to <paramref name="entries"/>: the marks of the shared steps, or the
	/// block's own, as the block's marks, and each ending with its name and role, all its tracks, the block's own after
	/// the expanded ones and its own after those, and its marks, or the marks of its steps. An ending without either has
	/// an empty list of marks, so it stays an ending.
	/// </summary>
	private void ExpandEndings(OrderedDictionary<string, MermaidValue> entries, BlockParts parts, List<EndingDraft> endings, Expansion first)
	{
		var shared = parts.Marks is { } ownMarks ? [.. ownMarks.Value.Items] : Values(first.Marks, 0, first.Shared);
		if (shared.Count > 0)
		{
			entries["marks"] = MermaidValue.FromItems(shared);
		}

		var written = new List<MermaidValue>(endings.Count);
		for (var i = 0; i < endings.Count; i++)
		{
			_checkpoint.Check();
			var ending = endings[i];
			var expansion = i == 0 ? first : ExpandBasic(parts, ending);
			var item = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["name"] = MermaidValue.FromString(ending.Name) };
			if (ending.Role is { } role)
			{
				item["as"] = MermaidValue.FromString(RoleNames[(int)role]);
			}

			var tracks = expansion is null ? [] : Values(Kept(expansion.Tracks, [parts.Tracks, ending.Tracks]));
			tracks.AddRange(parts.Tracks?.Value.Items ?? []);
			tracks.AddRange(ending.Tracks?.Value.Items ?? []);
			if (tracks.Count > 0)
			{
				item["tracks"] = MermaidValue.FromItems(tracks);
			}

			List<MermaidValue> marks = ending.Marks is { } endingMarks
				? [.. endingMarks.Value.Items]
				: expansion is null ? [] : Values(expansion.Marks, expansion.Shared, expansion.Marks.Count);
			if (marks.Count > 0 || tracks.Count == 0)
			{
				item["marks"] = MermaidValue.FromItems(marks);
			}

			written.Add(MermaidValue.FromEntries(item));
		}

		entries["endings"] = MermaidValue.FromItems(written);
	}

	/// <summary>
	/// The expansion of the block's preset or steps and its highlights, or <c>null</c> when it has none of them or its
	/// preset is not one. With <paramref name="ending"/>, the steps are the block's followed by the ending's.
	/// </summary>
	private Expansion? ExpandBasic(BlockParts parts, EndingDraft? ending)
	{
		var expansion = ExpandSteps(parts, ending);
		return parts.Highlights is { } highlights ? Highlight(expansion, highlights, parts) : expansion;
	}

	private Expansion? ExpandSteps(BlockParts parts, EndingDraft? ending)
	{
		if (parts.Preset is { } preset)
		{
			if (preset.Value.Kind == MermaidValueKind.String && Presets.Contains(preset.Value.String))
			{
				return ExpandPreset(preset, preset.Value.String, parts.Options);
			}

			Report(
				AnimationProblemCode.InvalidValue,
				preset,
				$"{Describe(preset.Value)} is not a preset: write {PresetList}",
				Scalar(preset.Value) is { } text ? Suggestions.Closest(text, Presets) : null);
			return null;
		}

		if (ending is null)
		{
			return parts.Steps is { } steps ? Generate(ReadSteps(steps)) : null;
		}

		if (parts.Steps is null && ending.Steps is null)
		{
			return null;
		}

		var all = parts.Steps is { } sharedSteps ? ReadSteps(sharedSteps) : [];
		var shared = all.Count;
		if (ending.Steps is { } own)
		{
			all.AddRange(ReadSteps(own, StateAfter(all)));
		}

		return Generate(all, shared);
	}

	/// <summary>
	/// The steps of preset <paramref name="name"/> along the diagram's natural order, limited by the options
	/// <c>path</c>, <c>only</c> and <c>from</c> of <paramref name="options"/>. <c>auto</c> plays the preset the type's
	/// <see cref="Diagrams.DiagramModuleBase.Auto"/> names, or <c>build</c> when that preset has nothing to play. A <c>point</c>
	/// that comes here has nothing to pick. Another preset with no step is reported, as <see cref="NothingToPlay"/> says,
	/// and expands to nothing.
	/// </summary>
	private Expansion ExpandPreset(Node node, string name, Dictionary<string, Node>? options)
	{
		if (!_scope.Animated || _order is null)
		{
			Report(
				AnimationProblemCode.OptionNotApplicable,
				node,
				$"the {_scope.TypeName} diagram has no natural order yet, so the preset '{name}' animates nothing: remove it, or write tracks");
			return new Expansion([], [], TimeSpan.Zero);
		}

		options ??= [];
		if (_scope.Screen && name == "flow")
		{
			Report(AnimationProblemCode.OptionNotApplicable, node, $"flow runs along links, and a {_scope.TypeName} has none: write walk, tour, build or point");
			return new Expansion([], [], TimeSpan.Zero);
		}

		if (name == "auto")
		{
			_isAuto = true;

			// A point that comes here has nothing to pick, and the problems of a preset auto does not play are not the block's.
			var picked = _order.Auto();
			if (picked is not ("build" or "point"))
			{
				var reported = _problems.Count;
				var steps = PresetSteps(node, picked, options);
				if (steps.Count > 0)
				{
					return Generate(steps);
				}

				_problems.RemoveRange(reported, _problems.Count - reported);
			}

			return Generate(PresetSteps(node, "build", options));
		}

		if (name == "point")
		{
			Report(
				AnimationProblemCode.OptionNotApplicable,
				node,
				_scope.Screen
					? $"the {_scope.TypeName} has nothing for the preset 'point' to pick, so it animates nothing: name the boxes to light with only, such as only: [Save changes]"
					: $"the {_scope.TypeName} has nothing for the preset 'point' to pick, so it animates nothing: name a target with only, such as only: [API], or a route with path, such as path: Client -> API");
			return new Expansion([], [], TimeSpan.Zero);
		}

		var before = _problems.Count;
		var played = PresetSteps(node, name, options);
		if (played.Count > 0)
		{
			return Generate(played);
		}

		if (NothingToPlay(name, options, before) is { } nothing)
		{
			Report(AnimationProblemCode.OptionNotApplicable, node, nothing);
		}

		return new Expansion([], [], TimeSpan.Zero);
	}

	/// <summary>The options that limit what a preset plays to part of the diagram.</summary>
	private static readonly string[] LimitingOptions = BuildLimitingOptions();
	private static string[] BuildLimitingOptions() => ["path", "only", "from"];

	/// <summary>
	/// The problem of preset <paramref name="name"/>, which has no step on the diagram with <paramref name="options"/>:
	/// the options that leave it nothing when it plays without them, or else why the type gives it nothing and the
	/// presets that play on the diagram, found by trying each. <c>null</c> when an option already reported an error after
	/// the problem at <paramref name="before"/>, because that error says what was dropped.
	/// </summary>
	private string? NothingToPlay(string name, Dictionary<string, Node> options, int before)
	{
		var limits = new List<string>();
		foreach (var option in LimitingOptions)
		{
			if (options.ContainsKey(option))
			{
				limits.Add(option);
			}
		}

		if (limits.Count > 0 && Plays(name))
		{
			for (var i = Math.Max(0, before); i < _problems.Count; i++)
			{
				if (_problems[i].Severity == DiagnosticSeverity.Error)
				{
					return null;
				}
			}

			var quoted = new List<string>(limits.Count);
			foreach (var limit in limits)
			{
				quoted.Add($"'{limit}'");
			}

			var named = limits.Count == 1 ? $"'{limits[0]}' leaves" : $"{Joined(quoted, "and")} leave";
			var them = limits.Count == 1 ? "it" : "them";
			return $"{named} {name} nothing to play on this {_scope.TypeName}: change {them}, or remove {them}";
		}

		var kind = name == "walk" ? (_scope.Screen ? "walk" : WalkKind()) : name;
		var reason = kind switch
		{
			"walk" => "which has no control with a value to type or press",
			WalkRun => "which has no transitions",
			WalkSweep => "which has no tasks",
			WalkPlay when _scope.Sequence => "which has no messages",
			WalkPlay when _scope.Lands => "which has no commits",
			WalkTravel or WalkPlay or "flow" => "which has no links",
			"tour" => "which has no parts to light",
			_ => "which has nothing to show",
		};
		var playing = new List<string>();
		foreach (var preset in Presets)
		{
			if (preset != name && preset != "auto" && Plays(preset))
			{
				playing.Add(preset);
			}
		}

		var write = playing.Count > 0 ? $"write {Joined(playing, "or")}" : "write steps or tracks, or remove it";
		return $"{name} has nothing to play on this {_scope.TypeName}, {reason}: {write}";
	}

	/// <summary><paramref name="words"/> as a sentence lists them, such as <c>build, tour or point</c>.</summary>
	private static string Joined(List<string> words, string last) =>
		words.Count == 1 ? words[0] : $"{string.Join(", ", words.GetRange(0, words.Count - 1))} {last} {words[^1]}";

	/// <summary>Whether preset <paramref name="name"/> without options has a step on the diagram, or for <c>point</c> something to pick. What trying it reports is dropped.</summary>
	private bool Plays(string name)
	{
		if (name == "point")
		{
			return _order!.Point() is not null;
		}

		var reported = _problems.Count;
		var plays = PresetSteps(new Node(MermaidValue.FromString(name), default, ""), name, []).Count > 0;
		_problems.RemoveRange(reported, _problems.Count - reported);
		return plays;
	}

	/// <summary>
	/// The steps of preset <paramref name="name"/>, <c>walk</c>, <c>build</c>, <c>tour</c> or <c>flow</c>, on the
	/// diagram. <c>walk</c> repeats the action <see cref="WalkKind"/> gives the type, and <c>flow</c> runs along the
	/// type's <see cref="Diagrams.DiagramModuleBase.FlowPath"/> when the block has no <c>path</c> of its own.
	/// </summary>
	private List<StepDraft> PresetSteps(Node node, string name, Dictionary<string, Node> options)
	{
		if (name == "walk" && _scope.Screen)
		{
			return WalkSteps(node, options);
		}

		var kind = name == "walk" ? WalkKind() : name;
		var only = options.TryGetValue("only", out var onlyNode) ? ReadOnly(onlyNode) : null;
		var path = options.TryGetValue("path", out var pathNode) ? ReadPath(pathNode) : null;
		var from = options.TryGetValue("from", out var fromNode) ? ReadFrom(fromNode, name, kind, path is not null) : null;
		if (kind == "flow" && path is null && _order!.FlowPath() is { } route)
		{
			path = PathOf(route);
		}

		var reveal = ReadReveal(options, name, kind);

		var order = _order!.Natural(from);
		bool Keep(ScopeElement element) => only is null || only.Contains(element.Element);

		// The elements that only keeps, of those that where takes.
		List<ScopeElement> Keeping(IEnumerable<ScopeElement> elements, Func<ScopeElement, bool>? where = null)
		{
			var kept = new List<ScopeElement>();
			foreach (var element in elements)
			{
				if ((where is null || where(element)) && Keep(element))
				{
					kept.Add(element);
				}
			}

			return kept;
		}

		bool KeepsAll(IReadOnlyList<ScopeElement> elements)
		{
			foreach (var element in elements)
			{
				if (!Keep(element))
				{
					return false;
				}
			}

			return true;
		}

		var steps = new List<StepDraft>();
		void Step(ActionKind kind, IEnumerable<ScopeElement> elements, Func<ScopeElement, bool>? where = null) => StepOf(kind, Targets(Keeping(elements, where)));
		void StepOf(ActionKind kind, List<TargetDraft> targets)
		{
			if (targets.Count > 0)
			{
				steps.Add(new StepDraft(node, null, null, [new ActionDraft(kind, node, targets)]));
			}
		}

		// The one step of a flow, which has no target to take a label from, says what it flows.
		void Caption(string? label)
		{
			if (steps.Count > 0 && !string.IsNullOrWhiteSpace(label))
			{
				var last = steps[^1];
				steps[^1] = new StepDraft(last.Node, last.Duration, label, last.Actions, last.State, last.Drill);
			}
		}

		// A tour's step dims everything but its part and raises the part. A screen's box is focused alone.
		void TourStep(List<TargetDraft> part)
		{
			if (part.Count > 0)
			{
				var focus = new ActionDraft(ActionKind.Focus, node, part, new StateDraft());
				steps.Add(new StepDraft(node, null, null, _scope.Screen ? [focus] : [focus, new ActionDraft(ActionKind.Highlight, node, part)]));
			}
		}

		void RunStep(TargetDraft transition)
		{
			var message = new MessageDraft { Speed = 1 + RunRest };
			steps.Add(new StepDraft(node, null, null, [new ActionDraft(ActionKind.Run, node, [transition], message: message)]));
		}

		// A hop whose links only keeps whole is named as the hop, so a reply stays one.
		List<TargetDraft> Hop(ScopeHop hop) => KeepsAll(hop.Links)
			? [new TargetDraft(hop.Target, [.. hop.Links], reply: hop.Reply)]
			: Targets(Keeping(hop.Links));

		var nodesOfPath = path is not null && path.Nodes[0].Element.Kind != AnimationElementKind.Participant;
		switch (kind)
		{
			case "build" when path is not null:
				var shown = new HashSet<string>(StringComparer.Ordinal);
				if (nodesOfPath)
				{
					shown.Add(path.Nodes[0].Element.Id);
					Step(ActionKind.Show, [path.Nodes[0]]);
				}

				foreach (var hop in path.Hops)
				{
					StepOf(ActionKind.Show, nodesOfPath && shown.Add(hop.To.Element.Id) ? [.. Targets(Keeping([hop.To])), .. Hop(hop)] : Hop(hop));
				}

				break;
			case "build" when _scope.Values.Count > 0:
				// A chart's bars grow from their baseline, and the rest of each position shows.
				foreach (var position in order.Positions)
				{
					_checkpoint.Check();
					var actions = new List<ActionDraft>();
					foreach (var t in Targets(Keeping(position, e => _scope.Values.ContainsKey(e.Element.Id))))
					{
						var state = new StateDraft { From = 0, To = _scope.Values[t.Elements[0].Element.Id] };
						actions.Add(new ActionDraft(ActionKind.Set, node, [t], state));
					}

					if (Targets(Keeping(position, e => !_scope.Values.ContainsKey(e.Element.Id))) is { Count: > 0 } shownTargets)
					{
						actions.Add(new ActionDraft(ActionKind.Show, node, shownTargets));
					}

					if (actions.Count > 0)
					{
						steps.Add(new StepDraft(node, null, null, actions));
					}
				}

				break;
			case "build" when _scope.Branches.Count > 0:
				// A tree's level shows its nodes as the edges into them draw from their parents, as expand grows it.
				foreach (var position in order.Positions)
				{
					_checkpoint.Check();
					var actions = new List<ActionDraft>();
					if (Targets(Keeping(position, e => e.Element.Kind != AnimationElementKind.Edge)) is { Count: > 0 } nodes)
					{
						actions.Add(new ActionDraft(ActionKind.Show, node, nodes));
					}

					if (Targets(Keeping(position, e => e.Element.Kind == AnimationElementKind.Edge)) is { Count: > 0 } links)
					{
						actions.Add(new ActionDraft(ActionKind.Draw, node, links));
					}

					if (actions.Count > 0)
					{
						steps.Add(new StepDraft(node, null, null, actions));
					}
				}

				break;
			case "build":
				foreach (var position in order.Positions)
				{
					_checkpoint.Check();
					Step(ActionKind.Show, position);
				}

				break;
			case WalkTravel when reveal:
				steps.AddRange(RevealSteps(node, order, path, Keep, Hop));
				break;
			case WalkTravel when path is not null:
				foreach (var hop in path.Hops)
				{
					StepOf(ActionKind.Travel, Hop(hop));
				}

				break;
			case WalkTravel:
				var traced = new HashSet<string>(StringComparer.Ordinal);
				foreach (var edge in Connected(order, Keep))
				{
					_checkpoint.Check();
					if (traced.Add(TargetOf(edge)))
					{
						Step(ActionKind.Travel, [edge]);
					}
				}

				break;
			case WalkPlay when path is not null:
				foreach (var hop in path.Hops)
				{
					StepOf(reveal ? ActionKind.Play : ActionKind.Travel, Hop(hop));
				}

				break;
			case WalkPlay when _scope.Sequence && !reveal:
				foreach (var position in order.Positions)
				{
					_checkpoint.Check();
					Step(ActionKind.Travel, position, e => e.Element.Kind == AnimationElementKind.Message);
				}

				break;
			case WalkPlay when _scope.Sequence:
				// A message draws with the notes and activations that come with it, which show as it lands.
				foreach (var position in order.Positions)
				{
					_checkpoint.Check();
					var links = Targets(Keeping(position, e => e.Element.Kind == AnimationElementKind.Message));
					var shownWith = Targets(Keeping(position, e => e.Element.Kind != AnimationElementKind.Message));
					if (links.Count == 0)
					{
						StepOf(ActionKind.Show, shownWith);
						continue;
					}

					var actions = new List<ActionDraft> { new(ActionKind.Play, node, links) };
					if (shownWith.Count > 0)
					{
						actions.Add(new ActionDraft(ActionKind.Show, node, shownWith));
					}

					steps.Add(new StepDraft(node, null, null, actions));
				}

				break;
			case WalkPlay when _scope.Lands:
				// Each node lands in its own step, with the links into it.
				foreach (var position in order.Positions)
				{
					_checkpoint.Check();
					Step(ActionKind.Play, position, e => e.Element.Kind == AnimationElementKind.Node);
				}

				break;
			case WalkPlay:
				var drawn = new HashSet<string>(StringComparer.Ordinal);
				foreach (var edge in order.Edges)
				{
					_checkpoint.Check();
					if (drawn.Add(TargetOf(edge)))
					{
						Step(ActionKind.Play, [edge]);
					}
				}

				break;
			case "flow" when path is not null:
				var flowing = new HashSet<AnimationElement>();
				var flows = new List<TargetDraft>();
				foreach (var hop in path.Hops)
				{
					foreach (var t in Hop(hop))
					{
						var added = 0;
						foreach (var e in t.Elements)
						{
							if (flowing.Add(e.Element))
							{
								added++;
							}
						}

						if (added > 0)
						{
							flows.Add(t);
						}
					}
				}

				StepOf(ActionKind.Flow, flows);
				Caption($"{path.Nodes[0].Label} → {path.Nodes[^1].Label}");
				break;
			case "flow":
				Step(ActionKind.Flow, order.Edges);
				Caption(_scope.Title);
				break;
			case "tour" when path is not null && nodesOfPath:
				foreach (var element in path.Nodes)
				{
					TourStep(Targets(Keeping([element])));
				}

				break;
			case "tour" when path is not null:
				foreach (var hop in path.Hops)
				{
					TourStep(Hop(hop));
				}

				break;
			case "tour" when _screenStates.Count > 1 && only is null:
				// A screen with several states shows each in turn, and each step is captioned with its state's name.
				for (var state = 0; state < _screenStates.Count; state++)
				{
					steps.Add(new StepDraft(node, null, null, [], state));
				}

				break;
			case "tour" when _scope.Drill is not null && path is null && only is null:
				// A tree drawn one level at a time shows its top level, then drills into each row of it that opens a level.
				foreach (var level in TourLevels())
				{
					steps.Add(new StepDraft(node, null, null, [], drill: level));
				}

				break;
			case "tour" when _scope.Screen && only is not null:
				// A screen's tour with only focuses each box it names, in document order.
				foreach (var element in Keeping(_scope.Elements))
				{
					TourStep(Targets([element]));
				}

				break;
			case "tour":
				foreach (var part in TourParts(order))
				{
					_checkpoint.Check();
					TourStep(Targets(Keeping(part)));
				}

				break;
			case WalkRun when path is not null:
				foreach (var hop in path.Hops)
				{
					if (hop.Reply || !KeepsAll(hop.Links))
					{
						continue;
					}

					RunStep(new TargetDraft(hop.Target, [.. hop.Links], new ScopeRoute([hop], null)));
				}

				break;
			case WalkRun:
				foreach (var transition in order.Edges)
				{
					if (!Keep(transition))
					{
						continue;
					}

					_checkpoint.Check();
					if (transition.From is { } source && _scope.Find(source) is { } first && transition.To is { } reached && _scope.Find(reached) is { } next)
					{
						var hop = new ScopeHop(first, next, [transition], false, null);
						RunStep(new TargetDraft(_scope.NameOf(transition), [transition], new ScopeRoute([hop], null)));
					}
				}

				break;
			case WalkSweep when _scope.Plan is { } plan:
				// Each step sweeps to where the next position's tasks start, and the last to the plan's end.
				var starts = new List<double>();
				foreach (var position in order.Positions)
				{
					var start = EarliestStart(plan, position);
					if (double.IsFinite(start))
					{
						starts.Add(start);
					}
				}

				for (var k = 0; k < starts.Count; k++)
				{
					var to = k + 1 < starts.Count ? starts[k + 1] : plan.End;
					var state = new StateDraft { Date = to };
					steps.Add(new StepDraft(node, null, null, [new ActionDraft(ActionKind.Sweep, node, [SweptTasks()], state)]));
				}

				break;
		}

		// The last step's focus ends with it, so the final state is the whole diagram undimmed.
		if (kind == "tour" && steps.Count > 0 && steps[^1].Actions.Count > 0)
		{
			steps[^1].Actions[0].State!.EndsWithStep = true;
		}

		return steps;
	}

	/// <summary>
	/// Whether <c>walk</c> shows what each hop reaches, as the option <c>reveal</c> gives it, or <c>true</c> without
	/// it. It applies where the preset's steps, <paramref name="kind"/>, travel links in source order or play a sequence
	/// diagram's messages, and is reported on another preset or type.
	/// </summary>
	private bool ReadReveal(Dictionary<string, Node> options, string preset, string kind)
	{
		if (!options.TryGetValue("reveal", out var node))
		{
			return true;
		}

		if (kind == WalkTravel || (kind == WalkPlay && _scope.Sequence))
		{
			return node.Value.Boolean;
		}

		var message = preset == "walk"
			? $"walk on a {_scope.TypeName} travels no links, so 'reveal' does not apply: remove it"
			: $"'reveal' applies only to walk: remove it, or write preset: walk";
		Report(AnimationProblemCode.OptionNotApplicable, node, message, onKey: true);
		return true;
	}

	/// <summary>
	/// The edges of <paramref name="order"/> that <paramref name="keep"/> keeps, in the order a walk travels them. Each
	/// next edge is the first in source order whose source is on screen, else the first whose source no kept edge
	/// enters, else the first left. An edge puts its ends on screen, and with each end the groups it is a member of. When
	/// each edge in source order leaves a node already on screen, the order is the source's.
	/// </summary>
	private List<ScopeElement> Connected(AnimationOrder order, Func<ScopeElement, bool> keep)
	{
		var edges = new List<ScopeElement>();
		foreach (var edge in order.Edges)
		{
			if (keep(edge))
			{
				edges.Add(edge);
			}
		}

		var outgoing = new Dictionary<string, List<int>>(StringComparer.Ordinal);
		var entered = new HashSet<string>(StringComparer.Ordinal);
		for (var i = 0; i < edges.Count; i++)
		{
			if (edges[i].From is { } from)
			{
				if (!outgoing.TryGetValue(from, out var leaving))
				{
					leaving = [];
					outgoing[from] = leaving;
				}

				leaving.Add(i);
			}

			if (edges[i].To is { } to)
			{
				entered.Add(to);
			}
		}

		var roots = new List<int>();
		for (var i = 0; i < edges.Count; i++)
		{
			if (edges[i].From is not { } from || !entered.Contains(from))
			{
				roots.Add(i);
			}
		}

		// The edges whose source is on screen, a binary heap with the least index first.
		var ready = new List<int>();
		var onScreen = new HashSet<string>(StringComparer.Ordinal);
		var travelled = new bool[edges.Count];
		var ordered = new List<ScopeElement>(edges.Count);
		var (nextRoot, nextLeft) = (0, 0);
		while (ordered.Count < edges.Count)
		{
			_checkpoint.Check();
			int at;
			if (ready.Count > 0)
			{
				at = Pop();
			}
			else
			{
				while (nextRoot < roots.Count && travelled[roots[nextRoot]])
				{
					nextRoot++;
				}

				while (travelled[nextLeft])
				{
					nextLeft++;
				}

				at = nextRoot < roots.Count ? roots[nextRoot] : nextLeft;
			}

			travelled[at] = true;
			ordered.Add(edges[at]);
			Reach(edges[at].From);
			Reach(edges[at].To);
		}

		return ordered;

		void Reach(string? id)
		{
			for (var depth = 0; id is not null && depth < 64 && onScreen.Add(id); depth++)
			{
				if (outgoing.TryGetValue(id, out var leaving))
				{
					foreach (var i in leaving)
					{
						if (!travelled[i])
						{
							Push(i);
						}
					}
				}

				id = order.Groups.GetValueOrDefault(id);
			}
		}

		void Push(int index)
		{
			ready.Add(index);
			for (var child = ready.Count - 1; child > 0;)
			{
				var parent = (child - 1) / 2;
				if (ready[parent] <= ready[child])
				{
					break;
				}

				Swap(parent, child);
				child = parent;
			}
		}

		int Pop()
		{
			var least = ready[0];
			ready[0] = ready[ready.Count - 1];
			ready.RemoveAt(ready.Count - 1);
			for (var parent = 0; ;)
			{
				var (left, right, smallest) = (2 * parent + 1, 2 * parent + 2, parent);
				if (left < ready.Count && ready[left] < ready[smallest])
				{
					smallest = left;
				}

				if (right < ready.Count && ready[right] < ready[smallest])
				{
					smallest = right;
				}

				if (smallest == parent)
				{
					return least;
				}

				Swap(parent, smallest);
				parent = smallest;
			}
		}

		void Swap(int a, int b)
		{
			var held = ready[a];
			ready[a] = ready[b];
			ready[b] = held;
		}
	}

	/// <summary>
	/// The steps of a <c>walk</c> that reveals a graph as the request reaches it: a <c>show</c> of the first hop's source,
	/// then per hop a <c>travel</c> of its links with a <c>show</c> of each of its ends not on screen yet and of the
	/// links. The hops are the links in the order <see cref="Connected"/> gives, parallel links without an id together,
	/// or the hops of <paramref name="path"/>. A group shows with its first member. A node no hop reaches stays on screen from the
	/// start, and so does a group with such a member.
	/// </summary>
	private List<StepDraft> RevealSteps(Node node, AnimationOrder order, PathDraft? path, Func<ScopeElement, bool> keep, Func<ScopeHop, List<TargetDraft>> hopTargets)
	{
		var hops = new List<(List<TargetDraft> Links, ScopeElement? From, ScopeElement? To)>();
		if (path is not null)
		{
			foreach (var h in path.Hops)
			{
				hops.Add((hopTargets(h), h.From, h.To));
			}
		}
		else
		{
			var traced = new HashSet<string>(StringComparer.Ordinal);
			foreach (var edge in Connected(order, keep))
			{
				_checkpoint.Check();
				if (traced.Add(TargetOf(edge)))
				{
					hops.Add((Targets([edge]), Find(edge.From), Find(edge.To)));
				}
			}
		}

		hops.RemoveAll(h => h.Links.Count == 0);
		var steps = new List<StepDraft>();
		if (hops.Count == 0)
		{
			return steps;
		}

		var ends = new HashSet<AnimationElement>();
		foreach (var (_, from, to) in hops)
		{
			foreach (var end in new[] { from, to })
			{
				if (end is not null && keep(end))
				{
					ends.Add(end.Element);
				}
			}
		}

		var members = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var (member, group) in order.Groups)
		{
			if (!members.TryGetValue(group, out var inGroup))
			{
				inGroup = [];
				members[group] = inGroup;
			}

			inGroup.Add(member);
		}
		var hiddenGroups = new Dictionary<string, bool>(StringComparer.Ordinal);
		var onScreen = new HashSet<AnimationElement>();

		var intro = Targets(Reached(hops[0].From, null));
		if (intro.Count > 0)
		{
			steps.Add(new StepDraft(node, null, null, [new ActionDraft(ActionKind.Show, node, intro)]));
		}

		foreach (var (links, from, to) in hops)
		{
			_checkpoint.Check();
			var actions = new List<ActionDraft> { new(ActionKind.Travel, node, links) };
			var reached = Reached(from, to);
			foreach (var link in links)
			{
				reached.AddRange(link.Elements);
			}

			if (Targets(reached) is { Count: > 0 } shown)
			{
				actions.Add(new ActionDraft(ActionKind.Show, node, shown));
			}

			steps.Add(new StepDraft(node, null, null, actions));
		}

		return steps;

		ScopeElement? Find(string? id) => id is null ? null : _scope.Find(id);

		// The ends a hop reaches that are not on screen yet, each followed by the groups it is the first member of to show.
		List<ScopeElement> Reached(ScopeElement? first, ScopeElement? second)
		{
			var reached = new List<ScopeElement>();
			foreach (var end in new[] { first, second })
			{
				var element = end;
				for (var depth = 0; element is not null && depth < 64; depth++)
				{
					if (Hidden(element, 0) && onScreen.Add(element.Element))
					{
						reached.Add(element);
					}

					element = Find(order.Groups.GetValueOrDefault(AnimationOrder.Key(element)));
				}
			}

			return reached;
		}

		// Whether the element is hidden until a hop reaches it: an end of a hop, or a group whose members all are.
		bool Hidden(ScopeElement element, int depth)
		{
			if (element.Element.Kind != AnimationElementKind.Group)
			{
				return ends.Contains(element.Element);
			}

			var key = AnimationOrder.Key(element);
			if (hiddenGroups.TryGetValue(key, out var known))
			{
				return known;
			}

			var hidden = keep(element) && depth < 64;
			var any = ends.Contains(element.Element);
			foreach (var member in members.GetValueOrDefault(key) ?? [])
			{
				if (hidden && Find(member) is { } child)
				{
					hidden = Hidden(child, depth + 1);
					any = true;
				}
			}

			hiddenGroups[key] = hidden && any;
			return hidden && any;
		}
	}

	/// <summary>
	/// The parts <c>tour</c> lights one per step, in natural order: a kanban board's columns, each with its cards, a
	/// sequence or ZenUML diagram's messages, a gantt chart's tasks, and else the nodes of each position, or the whole
	/// position when it has no node, such as a Cynefin diagram's transition or an XY chart's line. A position of only
	/// links between nodes of other parts, which <c>from</c> can leave, is no part.
	/// </summary>
	private List<List<ScopeElement>> TourParts(AnimationOrder order)
	{
		var parts = new List<List<ScopeElement>>();
		if (_scope.Screen)
		{
			// Each box of the canvas, which its focus lights with what it holds.
			var inside = new HashSet<string>(StringComparer.Ordinal);
			foreach (var branches in _scope.Branches.Values)
			{
				foreach (var branch in branches)
				{
					inside.Add(branch.Child.Element.Id);
				}
			}

			foreach (var element in _scope.Elements)
			{
				if (!inside.Contains(element.Element.Id))
				{
					parts.Add([element]);
				}
			}

			return parts;
		}

		if (_scope.Board is { } board)
		{
			foreach (var column in board.Columns)
			{
				parts.Add([column, .. board.Cards[column.Element.Id]]);
			}

			return parts;
		}

		var placed = new HashSet<string>(StringComparer.Ordinal);
		foreach (var position in order.Positions)
		{
			foreach (var e in position)
			{
				if (e.Element.Kind == AnimationElementKind.Node && e.SourceId is not null)
				{
					placed.Add(e.SourceId);
				}
			}
		}

		foreach (var position in order.Positions)
		{
			if (_scope.Sequence)
			{
				foreach (var message in position)
				{
					if (message.Element.Kind == AnimationElementKind.Message)
					{
						parts.Add([message]);
					}
				}

				continue;
			}

			var nodes = NodesOf(position);
			if (_scope.Plan is not null)
			{
				foreach (var task in nodes)
				{
					parts.Add([task]);
				}
			}
			else if (nodes.Count > 0)
			{
				parts.Add(nodes);
			}
			else if (!Between(position, placed))
			{
				var part = new List<ScopeElement>();
				foreach (var e in position)
				{
					if (e.Element.Kind is not (AnimationElementKind.Note or AnimationElementKind.Activation))
					{
						part.Add(e);
					}
				}

				parts.Add(part);
			}
		}

		return parts;
	}

	/// <summary>Whether every element of <paramref name="position"/> is a link between two nodes of <paramref name="placed"/>.</summary>
	private static bool Between(IReadOnlyList<ScopeElement> position, HashSet<string> placed)
	{
		foreach (var e in position)
		{
			if (e.From is not { } from || e.To is not { } to || !placed.Contains(from) || !placed.Contains(to))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	/// What <c>walk</c> repeats on the diagram, one hop per step: <see cref="WalkPlay"/> of each message, numbered
	/// relation or landing commit, <see cref="WalkRun"/> of each transition, <see cref="WalkSweep"/> through a plan,
	/// <c>build</c> of each period or task that arrives, and else <see cref="WalkTravel"/> of each link in source order.
	/// </summary>
	private string WalkKind() =>
		_scope.Sequence || _scope.Lands || _scope.NumbersLinks ? WalkPlay
		: _scope.StateMachine ? WalkRun
		: _scope.Plan is not null ? WalkSweep
		: _scope.Arrives ? "build"
		: WalkTravel;

	/// <summary>A <c>walk</c> that is a <c>run</c> of each transition in the order the source gives them.</summary>
	private const string WalkRun = "run";

	/// <summary>
	/// A <c>walk</c> that is a <c>sweep</c> through a plan, a step per position of the natural order, each to the start of
	/// the next position's tasks and the last to the plan's end.
	/// </summary>
	private const string WalkSweep = "sweep";

	/// <summary>A <c>walk</c> that is a <c>travel</c> of each link in source order.</summary>
	private const string WalkTravel = "travel";

	/// <summary>A <c>walk</c> that is a <c>play</c> of each link in source order, of each message or of each landing node.</summary>
	private const string WalkPlay = "play";

	/// <summary>
	/// The highlights <c>point</c> becomes, and <c>auto</c> on a type whose auto is <c>point</c>, at the place of
	/// <paramref name="node"/>: what the block's <c>only</c> and <c>path</c> name, as <see cref="NamedPoint"/> gives
	/// them, or else what the type's <see cref="Diagrams.DiagramModuleBase.Point"/> picks, such as a journey's <c>lowest</c> as
	/// <c>fail</c>, a chart's <c>biggest</c>, or a <c>node</c> and a <c>path</c> on what its data picks. The block's
	/// <c>as</c> is the role of each. <c>null</c> when the block names no target and the type has nothing to pick, or its
	/// auto is another preset.
	/// </summary>
	private Node? PointHighlights(Node node, BlockParts? parts = null)
	{
		if (_order is null || (node.Value.String == "auto" && _order.Auto() != "point"))
		{
			return null;
		}

		var role = parts is null ? null : parts.Role;
		if (parts is not null && (parts.Options.ContainsKey("only") || parts.Options.ContainsKey("path")))
		{
			return NamedPoint(node, parts.Options, role);
		}

		OrderedDictionary<string, MermaidValue> highlight;
		switch (_order.Point())
		{
			case { Kind: PointPickKind.Lit, Lit: var lit }:
				var items = new List<MermaidValue>(lit.Count);
				foreach (var element in lit)
				{
					items.Add(PointItem(IsLink(element) ? "path" : "node", MermaidValue.FromString(TargetOf(element)), role));
				}

				return new Node(MermaidValue.FromItems(items), node.Span, node.Path);
			case { Kind: PointPickKind.Lowest }:
				highlight = new(StringComparer.Ordinal)
				{
					["lowest"] = MermaidValue.FromString("true"),
					["as"] = MermaidValue.FromString(RoleNames[(int)(role ?? AnimationRole.Fail)]),
				};
				break;
			case { Kind: PointPickKind.Biggest }:
				return new Node(MermaidValue.FromItems([PointItem("biggest", MermaidValue.FromString("true"), role)]), node.Span, node.Path);
			default:
				return null;
		}

		return new Node(MermaidValue.FromItems([MermaidValue.FromEntries(highlight)]), node.Span, node.Path);
	}

	/// <summary>
	/// The highlights of a point that names its targets: a <c>node</c> of each target of <c>only</c> that names a node,
	/// a subgraph or a participant, a <c>path</c> of each that names a link or is a route, and a <c>path</c> of the
	/// route of <c>path</c>. A target that names nothing, or nothing a point lights, is reported here at its place and
	/// left out, so the highlights read without a problem.
	/// </summary>
	private Node NamedPoint(Node node, Dictionary<string, Node> options, AnimationRole? role)
	{
		var items = new List<MermaidValue>();
		if (options.TryGetValue("only", out var only))
		{
			var named = new List<Node>();
			if (Scalar(only.Value) is not null)
			{
				named.Add(only);
			}
			else if (only.Value.Kind == MermaidValueKind.Sequence && only.Value.Items.Count > 0)
			{
				for (var i = 0; i < only.Value.Items.Count; i++)
				{
					named.Add(Item(only, i));
				}
			}
			else
			{
				Report(AnimationProblemCode.InvalidValue, only, "write only: and a target or a list of targets, such as [A, e1]");
			}

			var seen = new HashSet<string>(StringComparer.Ordinal);
			foreach (var item in named)
			{
				if (Scalar(item.Value) is not { Length: > 0 } text)
				{
					Report(AnimationProblemCode.InvalidValue, item, $"{Describe(item.Value)} is not a target: write an id or a label, class:<name>, nodes, edges, msg:<n> or a route such as A -> B");
					continue;
				}

				if (!seen.Add(text))
				{
					continue;
				}

				if (AnimationScope.IsRoute(text))
				{
					if (_scope.Route(text, out _, out var routeSuggestion) is { } routeMessage)
					{
						Report(AnimationProblemCode.UnknownTarget, item, routeMessage, routeSuggestion);
						continue;
					}

					items.Add(PointItem("path", MermaidValue.FromString(text), role));
					continue;
				}

				var found = new List<ScopeElement>();
				if (_scope.Resolve(text, found, out var suggestion) is { } message)
				{
					Report(AnimationProblemCode.UnknownTarget, item, message, suggestion);
					continue;
				}

				var nodes = found.Exists(e => e.Element.Kind is AnimationElementKind.Node or AnimationElementKind.Group or AnimationElementKind.Participant);
				var links = found.Exists(IsLink);
				if (!nodes && !links)
				{
					Report(AnimationProblemCode.PropertyNotApplicable, item, $"'{text}' names no node, subgraph, participant or link: point rings a node or lights a link, so name one");
					continue;
				}

				if (nodes)
				{
					items.Add(PointItem("node", MermaidValue.FromString(text), role));
				}

				if (links)
				{
					items.Add(PointItem("path", MermaidValue.FromString(text), role));
				}
			}
		}

		// A route as written keeps its text and replies. A list of names becomes a route per hop it links.
		if (options.TryGetValue("path", out var pathNode) && ReadPath(pathNode) is { } path && path.Hops is { Count: > 0 })
		{
			items.Add(PointItem(
				"path",
				Scalar(pathNode.Value) is { } route
					? MermaidValue.FromString(route)
					: MermaidValue.FromItems(HopNames(path.Hops)),
				role));
		}

		return new Node(MermaidValue.FromItems(items), node.Span, node.Path);
	}

	/// <summary>A highlight of <paramref name="kind"/> on <paramref name="target"/>, with <c>as</c> when <paramref name="role"/> is not <c>null</c>.</summary>
	private static MermaidValue PointItem(string kind, MermaidValue target, AnimationRole? role)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { [kind] = target };
		if (role is { } named)
		{
			entries["as"] = MermaidValue.FromString(RoleNames[(int)named]);
		}

		return MermaidValue.FromEntries(entries);
	}

	/// <summary>What a <c>sweep</c> grows: every task of the chart, as <c>nodes</c>.</summary>
	private TargetDraft SweptTasks() => new("nodes", NodesOf(_scope.Elements));

	/// <summary>The links and messages of the scope into <paramref name="id"/>, or out of it.</summary>
	private List<ScopeElement> LinksAt(string? id, bool into)
	{
		var links = new List<ScopeElement>();
		foreach (var e in _scope.Elements)
		{
			if (e.Element.Kind is AnimationElementKind.Edge or AnimationElementKind.Message && (into ? e.To == id : e.From == id))
			{
				links.Add(e);
			}
		}

		return links;
	}

	/// <summary>The elements of <paramref name="targets"/>, each once, in order.</summary>
	private static List<ScopeElement> ElementsOf(List<TargetDraft> targets)
	{
		var elements = new List<ScopeElement>();
		var seen = new HashSet<ScopeElement>();
		foreach (var target in targets)
		{
			foreach (var e in target.Elements)
			{
				if (seen.Add(e))
				{
					elements.Add(e);
				}
			}
		}

		return elements;
	}

	/// <summary>The greatest speed of a message of <paramref name="actions"/>, 1 for an action without one, and 1 without actions.</summary>
	private static double Slowest(List<ActionDraft> actions)
	{
		if (actions.Count == 0)
		{
			return 1;
		}

		var slowest = double.NaN;
		foreach (var action in actions)
		{
			var speed = action.Message?.Speed ?? 1;
			if (double.IsNaN(slowest) || speed > slowest)
			{
				slowest = speed;
			}
		}

		return slowest;
	}

	private static ScopeHop? FirstReply(IReadOnlyList<ScopeHop> hops)
	{
		foreach (var hop in hops)
		{
			if (hop.Reply)
			{
				return hop;
			}
		}

		return null;
	}

	/// <summary>Each of <paramref name="hops"/> as <c>A -&gt; B</c>.</summary>
	private static List<MermaidValue> HopNames(List<ScopeHop> hops)
	{
		var names = new List<MermaidValue>(hops.Count);
		foreach (var h in hops)
		{
			names.Add(MermaidValue.FromString($"{TargetOf(h.From)} -> {TargetOf(h.To)}"));
		}

		return names;
	}

	private static List<ScopeElement> NodesOf(IEnumerable<ScopeElement> elements)
	{
		var nodes = new List<ScopeElement>();
		foreach (var e in elements)
		{
			if (e.Element.Kind == AnimationElementKind.Node)
			{
				nodes.Add(e);
			}
		}

		return nodes;
	}

	/// <summary>The earliest start of a task of <paramref name="position"/>, or NaN when it has no task or a task starts at NaN.</summary>
	private static double EarliestStart(AnimationPlan plan, IReadOnlyList<ScopeElement> position)
	{
		var earliest = double.NaN;
		var any = false;
		foreach (var e in position)
		{
			if (!plan.Tasks.TryGetValue(e.Element.Id, out var task))
			{
				continue;
			}

			if (double.IsNaN(task.Start))
			{
				return double.NaN;
			}

			if (!any || task.Start < earliest)
			{
				earliest = task.Start;
				any = true;
			}
		}

		return earliest;
	}

	/// <summary>The targets of <paramref name="elements"/>, each once, with the elements each names.</summary>
	private List<TargetDraft> Targets(IEnumerable<ScopeElement> elements)
	{
		var targets = new List<TargetDraft>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var element in elements)
		{
			var target = TargetOf(element);
			var found = new List<ScopeElement>();
			if (seen.Add(target) && _scope.Resolve(target, found, out _) is null)
			{
				targets.Add(new TargetDraft(target, found));
			}
		}

		return targets;
	}

	/// <summary>
	/// The target that names <paramref name="element"/>: its source id, <c>msg:&lt;n&gt;</c>, <c>note:&lt;n&gt;</c>,
	/// <c>activation:&lt;n&gt;</c>, a numbered id such as <c>task:&lt;n&gt;</c>, or <c>A--&gt;B</c> for an edge without an id.
	/// </summary>
	private static string TargetOf(ScopeElement element) =>
		element.SourceId
		?? (element.Element.Kind is AnimationElementKind.Message or AnimationElementKind.Note or AnimationElementKind.Activation || element.From is null
			? element.Element.Id
			: $"{element.From}-->{element.To}");

	/// <summary>The elements <c>only</c> names, or <c>null</c> when it names none.</summary>
	private HashSet<AnimationElement>? ReadOnly(Node node)
	{
		var elements = new HashSet<AnimationElement>();
		foreach (var target in ReadTargets(node, "only", null))
		{
			foreach (var e in target.Elements)
			{
				elements.Add(e.Element);
			}
		}

		return elements.Count > 0 ? elements : null;
	}

	/// <summary>
	/// The nodes and hops of <c>path</c>, a route such as <c>Client -&gt; API</c> or a list of names, or <c>null</c> when
	/// it is not a route of two known nodes or more. A hop of a list without a link is reported and left out.
	/// </summary>
	private PathDraft? ReadPath(Node node)
	{
		if (Scalar(node.Value) is { } text && AnimationScope.IsRoute(text))
		{
			if (_scope.Route(text, out var route, out var suggestion) is { } message)
			{
				Report(AnimationProblemCode.UnknownTarget, node, message, suggestion);
				return null;
			}

			var routeNodes = new List<ScopeElement> { route!.First };
			foreach (var hop in route.Hops)
			{
				routeNodes.Add(hop.To);
			}

			return new PathDraft(routeNodes, [.. route.Hops]);
		}

		if (node.Value.Kind != MermaidValueKind.Sequence || node.Value.Items.Count < 2)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a route: write path: and a route such as Client -> API, or a list of two nodes or more, such as [Client, API]");
			return null;
		}

		var nodes = new List<ScopeElement>();
		var valid = true;
		for (var i = 0; i < node.Value.Items.Count; i++)
		{
			var item = Item(node, i);
			if (NodeOf(item) is { } element)
			{
				nodes.Add(element);
			}
			else
			{
				valid = false;
			}
		}

		if (!valid)
		{
			return null;
		}

		var hops = new List<ScopeHop>();
		for (var i = 0; i + 1 < nodes.Count; i++)
		{
			var fromName = Scalar(Item(node, i).Value)!.Trim();
			var toName = Scalar(Item(node, i + 1).Value)!.Trim();
			if (_scope.Hop(nodes[i], nodes[i + 1], null, fromName, toName, out var message) is { } hop)
			{
				hops.Add(hop);
			}
			else
			{
				Report(AnimationProblemCode.UnknownTarget, Item(node, i + 1), message!);
			}
		}

		return new PathDraft(nodes, hops);
	}

	/// <summary>The path along the nodes of <paramref name="ids"/>, each linked to the next, or <c>null</c> when one is not in the scope or not linked.</summary>
	private PathDraft? PathOf(IReadOnlyList<string> ids)
	{
		var nodes = new List<ScopeElement>(ids.Count);
		foreach (var id in ids)
		{
			if (_scope.Find(id) is not { } element)
			{
				return null;
			}

			nodes.Add(element);
		}

		var hops = new List<ScopeHop>(ids.Count - 1);
		for (var i = 0; i + 1 < nodes.Count; i++)
		{
			if (_scope.Hop(nodes[i], nodes[i + 1], null, ids[i], ids[i + 1], out _) is not { } hop)
			{
				return null;
			}

			hops.Add(hop);
		}

		return hops.Count > 0 ? new PathDraft(nodes, hops) : null;
	}

	/// <summary>
	/// The node <c>from</c> names, or <c>null</c> when it names none or does not apply to <paramref name="preset"/>, whose
	/// steps are those of <paramref name="kind"/>.
	/// </summary>
	private string? ReadFrom(Node node, string preset, string kind, bool hasPath)
	{
		string? message = kind switch
		{
			WalkTravel or WalkPlay when kind == WalkTravel || !_scope.Lands => $"{preset} takes the edges in the order the source declares them, so 'from' does not apply: remove it, or use path or only",
			"flow" => "flow runs every edge in one step, so 'from' does not apply: remove it, or use path or only",
			_ when hasPath => "path gives the order, so 'from' does not apply: remove it, or start the path at that node",
			_ => null,
		};
		if (message is not null)
		{
			Report(AnimationProblemCode.OptionNotApplicable, node, message, onKey: true);
			return null;
		}

		return NodeOf(node) is { } element && element.Element is { Kind: AnimationElementKind.Node } ? element.SourceId : null;
	}

	/// <summary>The node, group or participant <paramref name="node"/> names by its id or its label, or <c>null</c> with a problem.</summary>
	private ScopeElement? NodeOf(Node node)
	{
		if (Scalar(node.Value) is not { Length: > 0 } name)
		{
			Report(AnimationProblemCode.UnknownTarget, node, $"{Describe(node.Value)} names no node of the {_scope.TypeName}: write the id or the label of a node or participant");
			return null;
		}

		if (_scope.End(name, out var message, out var suggestion) is { } element)
		{
			return element;
		}

		Report(AnimationProblemCode.UnknownTarget, node, message!, suggestion);
		return null;
	}

	/// <param name="screen">The state of a screen the steps start in, the state after the steps before them.</param>
	private List<StepDraft> ReadSteps(Node list, int screen = 0)
	{
		var steps = new List<StepDraft>();
		if (list.Value.Kind != MermaidValueKind.Sequence)
		{
			Report(AnimationProblemCode.InvalidValue, list, $"write steps: and a list of steps, each with {ActionList}");
			return steps;
		}

		for (var i = 0; i < list.Value.Items.Count; i++)
		{
			_checkpoint.Check();
			var item = Item(list, i);
			if (item.Value.Kind != MermaidValueKind.Mapping)
			{
				Report(AnimationProblemCode.InvalidValue, item, $"a step is a map of actions, such as - show: [A], not a {Kind(item.Value)}");
				continue;
			}

			TimeSpan? duration = null;
			string? label = null;
			int? drill = null;
			var drills = false;
			var actions = new List<ActionDraft>();
			var acts = false;

			// A screen's step finds its targets in its state, which its state key names wherever the key stands.
			int? named = null;
			foreach (var (key, node) in Entries(item))
			{
				if (key == "state")
				{
					named = ReadScreenState(node);
					acts |= named is not null;
				}
			}

			screen = named ?? screen;
			if (_screenStates.Count > 0)
			{
				_scope = _screenStates[screen].Scope;
			}

			foreach (var (key, node) in Entries(item))
			{
				if (key == "state")
				{
					continue;
				}

				if (key == "drill")
				{
					drills = true;
					drill = ReadDrill(node);
					acts |= drill is not null;
					continue;
				}

				var action = Array.IndexOf(ActionNames, key);
				if (action >= 0)
				{
					acts = true;
					var kind = (ActionKind)action;
					if (_scope.Screen && Array.IndexOf(ScreenActions, kind) < 0)
					{
						var why = kind is ActionKind.Travel or ActionKind.Flow or ActionKind.Ping or ActionKind.Stream or ActionKind.Draw or ActionKind.Erase or ActionKind.Play or ActionKind.Cut or ActionKind.Cascade or ActionKind.Retry or ActionKind.Trace
							? $"{key} runs along links, and a {_scope.TypeName} has none"
							: $"a {_scope.TypeName} does not take {key}";
						Report(AnimationProblemCode.PropertyNotApplicable, node, $"{why}: write {ScreenActionList}", onKey: true);
						continue;
					}

					if (kind is ActionKind.Type or ActionKind.Press)
					{
						if (!_scope.Screen)
						{
							Report(AnimationProblemCode.PropertyNotApplicable, node, $"{key} fills a mockup's form in, and a {_scope.TypeName} has none: write {ActionList}", onKey: true);
						}
						else if (kind == ActionKind.Type)
						{
							ReadType(node, actions);
						}
						else
						{
							ReadPress(node, actions);
						}

						continue;
					}

					if (kind is ActionKind.Mark or ActionKind.Badge or ActionKind.Count or ActionKind.Fill)
					{
						ReadState(kind, key, node, actions);
						continue;
					}

					if (kind is ActionKind.Focus or ActionKind.Callout or ActionKind.Group or ActionKind.Because or ActionKind.Note)
					{
						ReadAttention(kind, key, node, actions);
						continue;
					}

					if (kind is ActionKind.Fail or ActionKind.Scale or ActionKind.Ghost)
					{
						ReadMapped(kind, key, node, actions);
						continue;
					}

					if (kind is ActionKind.Cascade or ActionKind.Retry)
					{
						ReadRouted(kind, key, node, actions);
						continue;
					}

					if (kind is ActionKind.Run or ActionKind.Try)
					{
						ReadMachine(kind, key, node, actions);
						continue;
					}

					if (kind == ActionKind.Trace)
					{
						ReadTrace(node, actions);
						continue;
					}

					if (kind == ActionKind.Sweep)
					{
						if (ReadSweepDate(node) is { } date)
						{
							var state = new StateDraft { Date = date };
							actions.Add(new ActionDraft(ActionKind.Sweep, node, [SweptTasks()], state));
						}

						continue;
					}

					if (kind == ActionKind.Move)
					{
						ReadMove(key, node, actions);
						continue;
					}

					if (kind == ActionKind.Expand && _scope.Branches.Count == 0)
					{
						Report(AnimationProblemCode.PropertyNotApplicable, node, $"expand grows the subtree of a mindmap's or a tree view's node, and the {_scope.TypeName} has none: write show");
						continue;
					}

					if (kind == ActionKind.Set)
					{
						ReadSet(key, node, actions);
						continue;
					}

					if (kind == ActionKind.Ping || (kind is ActionKind.Travel or ActionKind.Stream && node.Value.Kind == MermaidValueKind.Mapping))
					{
						ReadMessage(kind, key, node, actions);
						continue;
					}

					var targets = ReadTargets(node, key, kind);
					if (targets.Count > 0)
					{
						MessageDraft? message = null;
						if (kind == ActionKind.Stream)
						{
							message = new MessageDraft { Rate = AnimationStreamRate.Steady };
						}

						actions.Add(new ActionDraft(kind, node, targets, message: message));
					}
				}
				else if (key == "duration")
				{
					duration = ReadDuration(node);
				}
				else if (key == "label")
				{
					if (Scalar(node.Value) is { } text)
					{
						label = text;
					}
					else
					{
						Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a label: write the step's caption as text");
					}
				}
				else
				{
					Report(
						AnimationProblemCode.InvalidValue,
						node,
						$"'{key}' is not a key of a step: write {ActionList.Replace(" or ", ", ", StringComparison.Ordinal)}, label and duration",
						Suggestions.Closest(key, StepKeys),
						onKey: true);
				}
			}

			if (_screenStates.Count > 0)
			{
				if (screen > 0)
				{
					NameExactly(actions);
				}

				_scope = _screenStates[0].Scope;
			}

			// A drill that names no level has been reported.
			if (!acts)
			{
				if (!drills)
				{
					Report(
						AnimationProblemCode.InvalidValue,
						item,
						_scope.Drill is null
							? $"the step does nothing: write {ActionList} and its targets"
							: "the step does nothing: write drill and the trail of a level, such as drill: '/plans > GET'");
				}

				continue;
			}

			steps.Add(new StepDraft(item, duration, label, actions, named, drill));
		}

		return steps;
	}

	/// <summary>
	/// The index of the state of <c>states</c> a screen's step names with <c>state</c>, or <c>null</c> after reporting why
	/// it names none.
	/// </summary>
	private int? ReadScreenState(Node node)
	{
		if (!_scope.Screen)
		{
			Report(AnimationProblemCode.PropertyNotApplicable, node, $"state names one of a mockup's states, and a {_scope.TypeName} has none: write {ActionList}", onKey: true);
			return null;
		}

		var names = new List<string>(_screenStates.Count);
		foreach (var screen in _screenStates)
		{
			names.Add(screen.Name);
		}

		if (Scalar(node.Value) is not { } name)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a state: write the name of one of the {_scope.TypeName}'s states, as state: {(names.Count > 0 ? names[0] : "Dialog")}");
			return null;
		}

		var index = names.IndexOf(name.Trim());
		if (index >= 0)
		{
			return index;
		}

		Report(
			AnimationProblemCode.UnknownTarget,
			node,
			names.Count == 0
				? $"'{name}' is not a state: the {_scope.TypeName} has none. List its states in the key states, as states: [List, Dialog]"
				: $"'{name}' is not a state of the {_scope.TypeName}: write {Joined(names, "or")}",
			Suggestions.Closest(name, names));
		return null;
	}

	/// <summary>
	/// Names each target of <paramref name="actions"/>, which a step of a state other than the default found in that
	/// state, by the animation ids of its elements, which the tracks it expands to are read by in the default state.
	/// </summary>
	private static void NameExactly(List<ActionDraft> actions)
	{
		foreach (var action in actions)
		{
			var exact = new List<TargetDraft>(action.Targets.Count);
			foreach (var target in action.Targets)
			{
				foreach (var element in target.Elements)
				{
					var id = element.Element.Id;
					if (!exact.Exists(t => t.Target == id))
					{
						exact.Add(new TargetDraft(id, [element with { SourceId = id }]));
					}
				}
			}

			action.Targets.Clear();
			action.Targets.AddRange(exact);
		}
	}

	/// <summary>The state of a screen after <paramref name="steps"/>, which start in the default state.</summary>
	private static int StateAfter(List<StepDraft> steps)
	{
		var state = 0;
		foreach (var step in steps)
		{
			state = step.State ?? state;
		}

		return state;
	}

	/// <summary>
	/// The actions of <c>move</c>: a map of <c>cards</c>, the cards that slide, and <c>to</c>, the column whose bottom they
	/// slide to, or a list of them. A part with a problem is reported and left out.
	/// </summary>
	private void ReadMove(string name, Node node, List<ActionDraft> actions)
	{
		const string Form = "{ cards: [Fix login], to: Review }";
		var maps = new List<Node>();
		if (node.Value.Kind == MermaidValueKind.Mapping)
		{
			maps.Add(node);
		}
		else if (node.Value.Kind == MermaidValueKind.Sequence)
		{
			for (var i = 0; i < node.Value.Items.Count; i++)
			{
				maps.Add(Item(node, i));
			}
		}

		if (maps.Count == 0)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"write {name}: and a map such as {Form}, or a list of them");
			return;
		}

		foreach (var map in maps)
		{
			if (map.Value.Kind != MermaidValueKind.Mapping)
			{
				Report(AnimationProblemCode.InvalidValue, map, $"{Describe(map.Value)} is not a {name}: write a map such as {Form}");
				continue;
			}

			Node? cards = null;
			Node? to = null;
			foreach (var (key, child) in Entries(map))
			{
				switch (key)
				{
					case "cards":
						cards = child;
						break;
					case "to":
						to = child;
						break;
					default:
						Report(AnimationProblemCode.InvalidValue, child, $"'{key}' is not a key of {name}: write cards and to", Suggestions.Closest(key, MoveKeys), onKey: true);
						break;
				}
			}

			if (cards is null || to is null)
			{
				Report(AnimationProblemCode.InvalidValue, map, $"{name} needs cards and to, such as {Form}");
				continue;
			}

			var column = ReadColumn(to.Value);
			var targets = column is null ? [] : ReadTargets(cards.Value, name, ActionKind.Move);
			if (column is null || targets.Count == 0)
			{
				continue;
			}

			var labels = new List<string>();
			foreach (var e in ElementsOf(targets))
			{
				labels.Add(e.Label);
			}

			var moved = string.Join(", ", labels);
			actions.Add(new ActionDraft(ActionKind.Move, map, targets, new StateDraft { Column = column, Text = $"{moved} → {column.Label}" }));
		}
	}

	/// <summary>
	/// The actions of <c>mark</c>, a map of targets to roles, or of <c>badge</c>, <c>count</c> or <c>fill</c>, a map
	/// with <c>at</c> and the action's keys or a list of them. A part with a problem is reported and left out.
	/// </summary>
	private void ReadState(ActionKind kind, string name, Node node, List<ActionDraft> actions)
	{
		if (kind == ActionKind.Mark)
		{
			if (node.Value.Kind != MermaidValueKind.Mapping || node.Value.Entries.Count == 0)
			{
				Report(AnimationProblemCode.InvalidValue, node, "write mark: and a map of targets to roles, such as { API: fail }, with ok, fail, warn, info or clear");
				return;
			}

			foreach (var (key, value) in Entries(node))
			{
				var clear = Scalar(value.Value) is "clear" or "none";
				var role = clear ? null : ReadRole(value, "mark");
				if (!clear && role is null)
				{
					continue;
				}

				var targets = ReadTargets(new Node(MermaidValue.FromString(key), value.KeySpan, value.Path, value.KeySpan), name, kind);
				if (targets.Count > 0)
				{
					actions.Add(new ActionDraft(kind, value, targets, new StateDraft { Role = role, Clear = clear }));
				}
			}

			return;
		}

		var maps = new List<Node>();
		if (node.Value.Kind == MermaidValueKind.Mapping)
		{
			maps.Add(node);
		}
		else if (node.Value.Kind == MermaidValueKind.Sequence && node.Value.Items.Count > 0)
		{
			for (var i = 0; i < node.Value.Items.Count; i++)
			{
				maps.Add(Item(node, i));
			}
		}

		var (form, keys) = kind switch
		{
			ActionKind.Badge => ("{ at: API, text: timeout, as: fail }", BadgeActionKeys),
			ActionKind.Count => ("{ at: API, from: 38, to: 1200, unit: ms, as: warn }", CountActionKeys),
			_ => ("{ at: Queue, value: 6/8 }", FillActionKeys),
		};
		if (maps.Count == 0)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"write {name}: and a map such as {form}, or a list of them");
			return;
		}

		foreach (var map in maps)
		{
			if (map.Value.Kind != MermaidValueKind.Mapping)
			{
				Report(AnimationProblemCode.InvalidValue, map, $"{Describe(map.Value)} is not a {name}: write a map such as {form}");
				continue;
			}

			if (ReadStateMap(kind, name, map, form, keys) is { } action)
			{
				actions.Add(action);
			}
		}
	}

	private ActionDraft? ReadStateMap(ActionKind kind, string name, Node map, string form, string[] keys)
	{
		Node? at = null;
		var state = new StateDraft();
		var valid = true;
		foreach (var (key, child) in Entries(map))
		{
			switch (key)
			{
				case "at":
					at = child;
					break;
				case "as" when kind is ActionKind.Badge or ActionKind.Count:
					state.Role = ReadRole(child, $"the {name}");
					valid &= state.Role is not null;
					break;
				case "text" when kind == ActionKind.Badge:
					state.Text = Scalar(child.Value) is { Length: > 0 } text ? text : null;
					if (state.Text is null)
					{
						Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a badge's text: write a short text, such as timeout");
						valid = false;
					}

					break;
				case "from" when kind == ActionKind.Count:
					state.From = CountNumber(child);
					valid &= state.From is not null;
					break;
				case "to" when kind == ActionKind.Count:
					state.To = CountNumber(child);
					valid &= state.To is not null;
					break;
				case "unit" when kind == ActionKind.Count:
					state.Unit = Scalar(child.Value);
					if (state.Unit is null)
					{
						Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a unit: write the text after the number, such as ms");
						valid = false;
					}

					break;
				case "value" when kind == ActionKind.Fill:
					valid &= ReadFillValue(child, state);
					break;
				default:
					Report(
						AnimationProblemCode.InvalidValue,
						child,
						$"'{key}' is not a key of {name}: write a map such as {form}",
						Suggestions.Closest(key, keys),
						onKey: true);
					valid = false;
					break;
			}
		}

		var missing = kind switch
		{
			ActionKind.Badge when state.Text is null && valid => "text",
			ActionKind.Count when state.To is null && valid => "to",
			ActionKind.Fill when state.Filled is null && valid => "value",
			_ => null,
		};
		if (missing is not null)
		{
			Report(AnimationProblemCode.InvalidValue, map, $"the {name} has no {missing}: write a map such as {form}");
			return null;
		}

		if (at is not { } atNode)
		{
			Report(AnimationProblemCode.InvalidValue, map, $"the {name} has no at: write at: and the node it is on, such as {form}");
			return null;
		}

		if (!valid)
		{
			return null;
		}

		var targets = ReadTargets(atNode, name, kind);
		return targets.Count > 0 ? new ActionDraft(kind, map, targets, state) : null;
	}

	/// <summary>
	/// The actions of <c>set</c>, a map of <c>bar</c> and <c>value</c> or a list of them, each of which grows or shrinks
	/// the bars it names to the value. A part with a problem is reported and left out.
	/// </summary>
	private void ReadSet(string name, Node node, List<ActionDraft> actions)
	{
		const string Form = "{ bar: Q3, value: 75 }";
		var maps = new List<Node>();
		if (node.Value.Kind == MermaidValueKind.Mapping)
		{
			maps.Add(node);
		}
		else if (node.Value.Kind == MermaidValueKind.Sequence)
		{
			for (var i = 0; i < node.Value.Items.Count; i++)
			{
				maps.Add(Item(node, i));
			}
		}

		if (maps.Count == 0)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"write {name}: and a map such as {Form}, or a list of them");
			return;
		}

		foreach (var map in maps)
		{
			if (map.Value.Kind != MermaidValueKind.Mapping)
			{
				Report(AnimationProblemCode.InvalidValue, map, $"{Describe(map.Value)} is not a {name}: write a map such as {Form}");
				continue;
			}

			Node? bar = null;
			double? value = null;
			var valid = true;
			foreach (var (key, child) in Entries(map))
			{
				switch (key)
				{
					case "bar":
						bar = child;
						break;
					case "value":
						value = ReadBarValue(child);
						valid &= value is not null;
						break;
					default:
						Report(AnimationProblemCode.InvalidValue, child, $"'{key}' is not a key of {name}: write a map such as {Form}", Suggestions.Closest(key, SetActionKeys), onKey: true);
						valid = false;
						break;
				}
			}

			if (!valid)
			{
				continue;
			}

			if (bar is not { } barNode || value is null)
			{
				Report(AnimationProblemCode.InvalidValue, map, $"the {name} has no {(bar is null ? "bar" : "value")}: write a map such as {Form}");
				continue;
			}

			var targets = new List<TargetDraft>();
			foreach (var target in ReadTargets(barNode, name, ActionKind.Set))
			{
				var bars = new List<ScopeElement>();
				foreach (var e in target.Elements)
				{
					if (_scope.Values.ContainsKey(e.Element.Id))
					{
						bars.Add(e);
					}
				}

				if (bars.Count == 0)
				{
					Report(AnimationProblemCode.PropertyNotApplicable, barNode, $"'{target.Target}' names no bar: {name} grows an XY chart's bars, so name a bar by its category or as bar:<n>");
					continue;
				}

				targets.Add(target.Of(bars));
			}

			if (targets.Count > 0)
			{
				actions.Add(new ActionDraft(ActionKind.Set, map, targets, new StateDraft { To = value }));
			}
		}
	}

	/// <summary>
	/// The actions of <c>focus</c>, targets, <c>{ at, close }</c> or <c>all</c>, and of <c>callout</c>, <c>group</c> and
	/// <c>because</c>, a map with their keys or a list of them. A part with a problem is reported and left out.
	/// </summary>
	private void ReadAttention(ActionKind kind, string name, Node node, List<ActionDraft> actions)
	{
		if (kind == ActionKind.Focus)
		{
			ReadFocusAction(name, node, actions);
			return;
		}

		var (form, keys) = kind switch
		{
			ActionKind.Callout => ("{ at: Orders DB, text: pool exhausted, as: fail }", BadgeActionKeys),
			ActionKind.Group => ("{ nodes: [Billing, Ledger], label: Payments }", GroupActionKeys),
			ActionKind.Note => ("{ span: msg:4..msg:5, text: 38 ms, as: warn }", NoteActionKeys),
			_ => ("{ route: Cron -> Orders DB, text: table locks }", BecauseActionKeys),
		};
		var maps = new List<Node>();
		if (node.Value.Kind == MermaidValueKind.Mapping)
		{
			maps.Add(node);
		}
		else if (node.Value.Kind == MermaidValueKind.Sequence && node.Value.Items.Count > 0)
		{
			for (var i = 0; i < node.Value.Items.Count; i++)
			{
				maps.Add(Item(node, i));
			}
		}
		else
		{
			Report(AnimationProblemCode.InvalidValue, node, $"write {name}: and a map such as {form}, or a list of them");
			return;
		}

		foreach (var map in maps)
		{
			if (map.Value.Kind != MermaidValueKind.Mapping)
			{
				Report(AnimationProblemCode.InvalidValue, map, $"{Describe(map.Value)} is not a {name}: write a map such as {form}");
				continue;
			}

			if (ReadAttentionMap(kind, name, map, form, keys) is { } action)
			{
				actions.Add(action);
			}
		}
	}

	/// <summary>
	/// The actions of <c>trace: Source -&gt; Target</c>: a highlight of every link on a way from the first node to the
	/// second, in the scope's order, and a focus on them, which lights their ends and dims the rest. A link is on a way when
	/// the first node reaches its start and its end reaches the second node, each along links in their direction.
	/// </summary>
	private void ReadTrace(Node node, List<ActionDraft> actions)
	{
		const string Form = "trace: Source -> Target";
		var links = new List<ScopeElement>();
		foreach (var e in _scope.Elements)
		{
			if (e.Element.Kind == AnimationElementKind.Edge && e.From is not null && e.To is not null)
			{
				links.Add(e);
			}
		}

		if (links.Count == 0)
		{
			Report(AnimationProblemCode.PropertyNotApplicable, node, $"the {_scope.TypeName} has no links for trace to follow: write focus or highlight", onKey: true);
			return;
		}

		var ends = new List<ScopeElement>();
		if (Scalar(node.Value) is not { } route || !AnimationScope.IsRoute(route))
		{
			Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a route of two nodes: write {Form}");
			return;
		}

		if (_scope.Pair(route, ends, out var suggestion) is { } message)
		{
			Report(AnimationProblemCode.UnknownTarget, node, message, suggestion);
			return;
		}

		var (source, target) = (ends[0], ends[1]);
		var reached = Reach(source.SourceId!, l => l.From!, l => l.To!);
		var reaching = Reach(target.SourceId!, l => l.To!, l => l.From!);
		var targets = new List<TargetDraft>();
		foreach (var l in links)
		{
			if (reached.Contains(l.From!) && reaching.Contains(l.To!))
			{
				targets.Add(new TargetDraft(TargetOf(l), [l]));
			}
		}

		if (targets.Count == 0)
		{
			Report(AnimationProblemCode.UnknownTarget, node, $"{_scope.NameOf(source)} has no way to {_scope.NameOf(target)}: trace follows links in their direction, so name a node the first one reaches");
			return;
		}

		actions.Add(new ActionDraft(ActionKind.Highlight, node, targets, new StateDraft { Text = $"{source.Label} → {target.Label}" }));
		actions.Add(new ActionDraft(ActionKind.Focus, node, targets, new StateDraft()));

		// The ids a pass from the start reaches along the links, the start among them.
		HashSet<string> Reach(string start, Func<ScopeElement, string> from, Func<ScopeElement, string> to)
		{
			var seen = new HashSet<string>(StringComparer.Ordinal) { start };
			var queue = new Queue<string>();
			queue.Enqueue(start);
			while (queue.TryDequeue(out var id))
			{
				foreach (var link in links)
				{
					if (from(link) == id && seen.Add(to(link)))
					{
						queue.Enqueue(to(link));
					}
				}
			}

			return seen;
		}
	}

	private void ReadFocusAction(string name, Node node, List<ActionDraft> actions)
	{
		const string Form = "focus: [API, Orders DB], focus: { at: [API, Orders DB], close: true } or focus: all";
		if (Scalar(node.Value) == "all")
		{
			var all = new StateDraft { All = true };
			actions.Add(new ActionDraft(ActionKind.Focus, node, [], all));
			return;
		}

		var at = node;
		var close = false;
		if (node.Value.Kind == MermaidValueKind.Mapping)
		{
			Node? targets = null;
			foreach (var (key, child) in Entries(node))
			{
				switch (key)
				{
					case "at":
						targets = child;
						break;
					case "close" when child.Value.Kind == MermaidValueKind.Boolean:
						close = child.Value.Boolean;
						break;
					case "close":
						Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not whether the view moves in: write close: true or close: false");
						break;
					default:
						Report(AnimationProblemCode.InvalidValue, child, $"'{key}' is not a key of focus: write {Form}", Suggestions.Closest(key, FocusActionKeys), onKey: true);
						break;
				}
			}

			if (targets is not { } named)
			{
				Report(AnimationProblemCode.InvalidValue, node, $"the focus has no at: write {Form}");
				return;
			}

			at = named;
		}

		var found = ReadTargets(at, name, ActionKind.Focus);
		if (found.Count > 0)
		{
			actions.Add(new ActionDraft(ActionKind.Focus, node, found, new StateDraft { Close = close }));
		}
	}

	private ActionDraft? ReadAttentionMap(ActionKind kind, string name, Node map, string form, string[] keys)
	{
		Node? at = null;
		var state = new StateDraft();
		var valid = true;
		var textKey = kind == ActionKind.Group ? "label" : "text";
		var atKey = kind switch
		{
			ActionKind.Callout => "at",
			ActionKind.Group => "nodes",
			ActionKind.Note => "span",
			_ => "route",
		};
		foreach (var (key, child) in Entries(map))
		{
			if (key == atKey)
			{
				at = child;
			}
			else if (key == "as")
			{
				state.Role = ReadRole(child, $"the {name}");
				valid &= state.Role is not null;
			}
			else if (key == textKey)
			{
				state.Text = Scalar(child.Value);
				if (state.Text is null || (kind is ActionKind.Callout or ActionKind.Note && string.IsNullOrWhiteSpace(state.Text)))
				{
					Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not the {textKey} of a {name}: write a short text, such as {form}");
					valid = false;
				}
			}
			else
			{
				Report(AnimationProblemCode.InvalidValue, child, $"'{key}' is not a key of {name}: write a map such as {form}", Suggestions.Closest(key, keys), onKey: true);
				valid = false;
			}
		}

		if (kind is ActionKind.Callout or ActionKind.Note && state.Text is null && valid)
		{
			Report(AnimationProblemCode.InvalidValue, map, $"the {name} has no text: write a map such as {form}");
			return null;
		}

		if (at is not { } atNode)
		{
			Report(AnimationProblemCode.InvalidValue, map, $"the {name} has no {atKey}: write a map such as {form}");
			return null;
		}

		if (!valid)
		{
			return null;
		}

		if (kind == ActionKind.Because)
		{
			var pair = new List<ScopeElement>();
			if (Scalar(atNode.Value) is not { Length: > 0 } route)
			{
				Report(AnimationProblemCode.InvalidValue, atNode, $"{Describe(atNode.Value)} is not a route: write the cause and its effect, such as {form}");
				return null;
			}

			if (_scope.Pair(route, pair, out var suggestion) is { } message)
			{
				Report(AnimationProblemCode.UnknownTarget, atNode, message, suggestion);
				return null;
			}

			return new ActionDraft(kind, map, [new TargetDraft($"{_scope.NameOf(pair[0])} -> {_scope.NameOf(pair[1])}", pair)], state);
		}

		var targets = ReadTargets(atNode, name, kind);
		return targets.Count > 0 ? new ActionDraft(kind, map, targets, state) : null;
	}

	/// <summary>A <c>fill</c>'s value: <c>6/8</c>, or a number of filled slots of the meter's slots.</summary>
	private bool ReadFillValue(Node node, StateDraft state)
	{
		if (Scalar(node.Value) is { } text)
		{
			if (AnimationGrammar.TryMeter(text, out var filled, out var slots) && slots is >= 1 and <= MaxMeterSlots && filled <= slots)
			{
				state.Filled = filled;
				state.Slots = slots;
				return true;
			}

			if (Number(node.Value) is { } number && number >= 0 && number <= MaxMeterSlots && number == Math.Floor(number))
			{
				state.Filled = (int)number;
				return true;
			}
		}

		Report(
			AnimationProblemCode.InvalidValue,
			node,
			$"{Describe(node.Value)} is not a fill: write the filled slots and the slots, such as 6/8, with 1 to {MaxMeterSlots} slots, or the filled slots alone, such as 6");
		return false;
	}

	/// <summary>
	/// A <c>travel</c> or <c>stream</c> written as a map, or a <c>ping</c>: its links, by <c>route</c> or by <c>from</c>
	/// and <c>to</c>, each a name or a list of names, and what the message carries. A <c>ping</c> is two travels, the
	/// request along its links in the first half of its span and the reply back in the second.
	/// </summary>
	private void ReadMessage(ActionKind kind, string name, Node node, List<ActionDraft> actions)
	{
		var keys = kind switch
		{
			ActionKind.Ping => PingActionKeys,
			ActionKind.Stream => StreamActionKeys,
			_ => TravelActionKeys,
		};
		var form = kind switch
		{
			ActionKind.Ping => "{ route: Client -> API, request: GET, reply: \"200\" }",
			ActionKind.Stream => "{ route: Producers -> Topic, rate: steady }",
			_ => "{ from: Topic, to: [Billing, Shipping], token: order }",
		};
		var message = new MessageDraft { Rate = kind == ActionKind.Stream ? AnimationStreamRate.Steady : null };
		Node? route = null, from = null, to = null;
		string? request = null, reply = null;
		AnimationRole? role = null;
		var valid = true;
		if (node.Value.Kind != MermaidValueKind.Mapping)
		{
			route = node;
		}
		else
		{
			foreach (var (key, child) in Entries(node))
			{
				if (Array.IndexOf(keys, key) < 0)
				{
					Report(AnimationProblemCode.InvalidValue, child, $"'{key}' is not a key of {name}: write {string.Join(", ", keys[..^1])} or {keys[^1]}", Suggestions.Closest(key, keys), onKey: true);
					continue;
				}

				switch (key)
				{
					case "route":
						route = child;
						break;
					case "from":
						from = child;
						break;
					case "to":
						to = child;
						break;
					case "token":
						if (Scalar(child.Value) is { Length: > 0 } token)
						{
							if (_tokens.ContainsKey(token))
							{
								message.TokenName = token;
							}
							else
							{
								message.Token = new AnimationToken(token, null);
							}
						}
						else
						{
							Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a token: write the name of a token under tokens:, or its text, such as \"GET /orders\"");
							valid = false;
						}

						break;
					case "becomes" or "request" or "reply":
						if (Scalar(child.Value) is not { Length: > 0 } text)
						{
							Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a token's text: write a short text, such as rejected");
							valid = false;
						}
						else if (key == "becomes")
						{
							message.Becomes = text;
						}
						else if (key == "request")
						{
							request = text;
						}
						else
						{
							reply = text;
						}

						break;
					case "as":
						role = ReadRole(child, name);
						valid &= role is not null;
						break;
					case "each" or "always":
						if (child.Value.Kind != MermaidValueKind.Boolean)
						{
							Report(AnimationProblemCode.InvalidValue, child, $"write {key}: true or {key}: false");
							valid = false;
						}
						else if (key == "each")
						{
							message.Each = child.Value.Boolean;
						}
						else
						{
							message.Always = child.Value.Boolean;
						}

						break;
					case "ends":
						message.Ends = ReadEnds(child);
						break;
					case "speed":
						switch (Scalar(child.Value))
						{
							case "slow":
								message.Speed = SlowSpeed;
								break;
							case "fast":
								message.Speed = FastSpeed;
								break;
							case "normal":
								break;
							case var written:
								Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a speed: write slow, normal or fast", written is null ? null : Suggestions.Closest(written, ["slow", "normal", "fast"]));
								valid = false;
								break;
						}

						break;
					default:
						message.Rate = ReadRate(child);
						valid &= message.Rate is not null;
						break;
				}
			}
		}

		if (!valid)
		{
			return;
		}

		List<TargetDraft> targets;
		if (route is { } routeNode)
		{
			if (from is not null || to is not null)
			{
				Report(AnimationProblemCode.InvalidValue, node, $"the {name} has a route and from and to: write one of them, such as {form}");
				return;
			}

			targets = ReadTargets(routeNode, name, kind);
		}
		else if (from is { } fromNode && to is { } toNode)
		{
			targets = FanOut(fromNode, toNode);
		}
		else
		{
			Report(AnimationProblemCode.InvalidValue, node, $"the {name} has no links: write route: and a route, or from: and to:, such as {form}");
			return;
		}

		if (targets.Count == 0)
		{
			return;
		}

		message.Role = role;
		if (message.Each)
		{
			Share(targets);
		}

		if (kind != ActionKind.Ping)
		{
			actions.Add(new ActionDraft(kind, node, targets, message: message));
			return;
		}

		var replies = Replies(targets, node);
		message.Token = request is null ? null : new AnimationToken(request, null);
		message.Window = (0, 0.5);
		actions.Add(new ActionDraft(ActionKind.Travel, node, targets, message: message));
		if (replies.Count > 0)
		{
			var back = message.With(reply is null ? null : new AnimationToken(reply, null), (0.5, 0.5));
			actions.Add(new ActionDraft(ActionKind.Travel, node, replies, message: back));
		}
	}

	/// <summary>The links from each node <paramref name="fromNode"/> names to each node <paramref name="toNode"/> names, one target per pair.</summary>
	private List<TargetDraft> FanOut(Node fromNode, Node toNode)
	{
		var froms = Names(fromNode);
		var tos = Names(toNode);
		var targets = new List<TargetDraft>();
		foreach (var (fromItem, fromElement) in froms)
		{
			foreach (var (toItem, toElement) in tos)
			{
				if (_scope.Hop(fromElement, toElement, null, Scalar(fromItem.Value)!.Trim(), Scalar(toItem.Value)!.Trim(), out var problem) is { } hop)
				{
					targets.Add(new TargetDraft(hop.Target, [.. hop.Links], reply: hop.Reply));
				}
				else
				{
					Report(AnimationProblemCode.UnknownTarget, toItem, problem!);
				}
			}
		}

		return targets;

		List<(Node, ScopeElement)> Names(Node node)
		{
			var names = new List<(Node, ScopeElement)>();
			var sequence = node.Value.Kind == MermaidValueKind.Sequence;
			var count = sequence ? node.Value.Items.Count : 1;
			for (var i = 0; i < count; i++)
			{
				var item = sequence ? Item(node, i) : node;
				if (NodeOf(item) is { } element)
				{
					names.Add((item, element));
				}
			}

			return names;
		}
	}

	/// <summary>
	/// The links back along <paramref name="targets"/>, last hop first, each the links the other way or the same links as
	/// a reply. A link whose ends the scope does not hold has none.
	/// </summary>
	private List<TargetDraft> Replies(List<TargetDraft> targets, Node node)
	{
		var hops = new List<ScopeHop>();
		for (var i = targets.Count - 1; i >= 0; i--)
		{
			var target = targets[i];
			ScopeElement? from, to;
			if (target.Route is { } route)
			{
				(from, to) = (route.Hops[target.Hop].From, route.Hops[target.Hop].To);
			}
			else
			{
				var link = target.Elements[0];
				from = link.From is { } f ? _scope.Find(f) : null;
				to = link.To is { } t ? _scope.Find(t) : null;
				if (target.Reply)
				{
					(from, to) = (to, from);
				}
			}

			if (from is null || to is null)
			{
				continue;
			}

			if (_scope.Hop(to, from, null, _scope.NameOf(to), _scope.NameOf(from), out var problem) is { } hop)
			{
				hops.Add(hop);
			}
			else
			{
				Report(AnimationProblemCode.UnknownTarget, node, problem!);
			}
		}

		if (hops.Count == 0)
		{
			return [];
		}

		var back = new ScopeRoute(hops, null);
		var replies = new List<TargetDraft>(hops.Count);
		for (var i = 0; i < hops.Count; i++)
		{
			replies.Add(new TargetDraft(hops[i].Target, [.. hops[i].Links], back, i, hops[i].Reply));
		}

		return replies;
	}

	/// <summary>Gives each written target of <paramref name="targets"/>, a route's hops together, an equal share of the action's time, one after another.</summary>
	private static void Share(List<TargetDraft> targets)
	{
		var groups = new int[targets.Count];
		var count = 0;
		for (var i = 0; i < targets.Count; i++)
		{
			if (i > 0 && targets[i].Route is { } route && ReferenceEquals(route, targets[i - 1].Route))
			{
				groups[i] = groups[i - 1];
				continue;
			}

			groups[i] = count++;
		}

		for (var i = 0; i < targets.Count; i++)
		{
			var target = targets[i];
			var shared = new TargetDraft(target.Target, target.Elements, target.Route, target.Hop, target.Reply) { Share = new TargetShare(groups[i], count) };
			targets[i] = shared;
		}
	}

	/// <summary>
	/// The actions of <c>fail</c>, targets or a map of targets to reasons, of <c>scale</c>, a map of nodes to their
	/// replicas, or of <c>ghost</c>, targets or a map of targets to <c>true</c> or <c>clear</c>. A part with a problem is
	/// reported and left out.
	/// </summary>
	private void ReadMapped(ActionKind kind, string name, Node node, List<ActionDraft> actions)
	{
		if (node.Value.Kind != MermaidValueKind.Mapping)
		{
			if (kind == ActionKind.Scale)
			{
				Report(AnimationProblemCode.InvalidValue, node, $"write scale: and a map of nodes to replicas, such as {{ API: 3 }}, with 1 to {MaxReplicas}");
				return;
			}

			var targets = ReadTargets(node, name, kind);
			if (targets.Count > 0)
			{
				actions.Add(new ActionDraft(kind, node, targets, new StateDraft()));
			}

			return;
		}

		foreach (var (key, value) in Entries(node))
		{
			var state = new StateDraft();
			switch (kind)
			{
				case ActionKind.Fail when value.Value.Kind == MermaidValueKind.Null:
					break;
				case ActionKind.Fail:
					state.Text = Scalar(value.Value) is { Length: > 0 } reason ? reason : null;
					if (state.Text is null)
					{
						Report(AnimationProblemCode.InvalidValue, value, $"{Describe(value.Value)} is not a reason: write fail: and a map of nodes to short reasons, such as {{ API: timeout }}");
						continue;
					}

					break;
				case ActionKind.Scale:
					if (Number(value.Value) is not { } replicas || replicas < 1 || replicas > MaxReplicas || replicas != Math.Floor(replicas))
					{
						Report(AnimationProblemCode.InvalidValue, value, $"{Describe(value.Value)} is not a number of replicas: write a whole number from 1 to {MaxReplicas}, such as {{ API: 3 }}");
						continue;
					}

					state.Replicas = (int)replicas;
					break;
				default:
					if (Scalar(value.Value) is "clear" or "none" or "false")
					{
						state.Clear = true;
					}
					else if (Scalar(value.Value) is not "true")
					{
						Report(AnimationProblemCode.InvalidValue, value, $"{Describe(value.Value)} is not a value of ghost: write true, or clear to bring the target back");
						continue;
					}

					break;
			}

			var targets = ReadTargets(new Node(MermaidValue.FromString(key), value.KeySpan, value.Path, value.KeySpan), name, kind);
			if (targets.Count > 0)
			{
				actions.Add(new ActionDraft(kind, value, targets, state));
			}
		}
	}

	/// <summary>
	/// The actions of <c>cascade</c> or <c>retry</c>: a route, a map with <c>route</c> and the action's keys, or a list of
	/// them. Each action's targets are its route's hops, in order.
	/// </summary>
	private void ReadRouted(ActionKind kind, string name, Node node, List<ActionDraft> actions)
	{
		var (form, keys) = kind == ActionKind.Cascade
			? ("{ route: DB -> API -> Balancer, reason: disk full }", CascadeKeys)
			: ("{ route: Balancer -> API, times: 3, backoff: true, succeeds: true }", RetryKeys);
		var items = new List<Node>();
		if (node.Value.Kind == MermaidValueKind.Sequence && node.Value.Items.Count > 0)
		{
			for (var i = 0; i < node.Value.Items.Count; i++)
			{
				items.Add(Item(node, i));
			}
		}
		else
		{
			items.Add(node);
		}

		foreach (var item in items)
		{
			Node? route = null;
			var state = new StateDraft { Times = DefaultRetries };
			var valid = true;
			if (Scalar(item.Value) is not null)
			{
				route = item;
			}
			else if (item.Value.Kind == MermaidValueKind.Mapping)
			{
				foreach (var (key, child) in Entries(item))
				{
					switch (key)
					{
						case "route":
							route = child;
							break;
						case "reason" when kind == ActionKind.Cascade:
							state.Text = Scalar(child.Value) is { Length: > 0 } reason ? reason : null;
							if (state.Text is null)
							{
								Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a reason: write a short text, such as disk full");
								valid = false;
							}

							break;
						case "times" when kind == ActionKind.Retry:
							if (Number(child.Value) is { } times && times >= 1 && times <= MaxRetries && times == Math.Floor(times))
							{
								state.Times = (int)times;
							}
							else
							{
								Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a number of attempts: write a whole number from 1 to {MaxRetries}");
								valid = false;
							}

							break;
						case "backoff" or "succeeds" when kind == ActionKind.Retry:
							if (child.Value.Kind != MermaidValueKind.Boolean)
							{
								Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not true or false: write {key}: true or {key}: false");
								valid = false;
							}
							else if (key == "backoff")
							{
								state.Backoff = child.Value.Boolean;
							}
							else
							{
								state.Succeeds = child.Value.Boolean;
							}

							break;
						default:
							Report(AnimationProblemCode.InvalidValue, child, $"'{key}' is not a key of {name}: write a map such as {form}", Suggestions.Closest(key, keys), onKey: true);
							valid = false;
							break;
					}
				}
			}
			else
			{
				Report(AnimationProblemCode.InvalidValue, item, $"{Describe(item.Value)} is not a {name}: write a route, or a map such as {form}");
				continue;
			}

			if (route is not { } routeNode)
			{
				Report(AnimationProblemCode.InvalidValue, item, $"the {name} has no route: write a map such as {form}");
				continue;
			}

			if (Scalar(routeNode.Value) is not { } text || !AnimationScope.IsRoute(text))
			{
				Report(AnimationProblemCode.InvalidValue, routeNode, $"{Describe(routeNode.Value)} is not a route: write the nodes it runs through, such as {(kind == ActionKind.Cascade ? "DB -> API" : "Balancer -> API")}");
				continue;
			}

			if (!valid)
			{
				continue;
			}

			var targets = ReadTargets(routeNode, name, kind);
			if (targets.Count > 0 && targets[0].Route is { } read && targets.Count == read.Hops.Count)
			{
				actions.Add(new ActionDraft(kind, item, targets, state));
			}
		}
	}

	/// <summary>
	/// The action of <c>run</c>, a route of a state diagram's transitions, each hop of which the machine has, or of
	/// <c>try</c>, one transition as a route or <c>{ route, reason }</c>, or a list of them, which the machine refuses. A
	/// <c>try</c>'s transition need not be one the machine has. Its target is the hop, with the transition's links when
	/// the machine has it, and else the two states.
	/// </summary>
	private void ReadMachine(ActionKind kind, string name, Node node, List<ActionDraft> actions)
	{
		var example = kind == ActionKind.Run ? "\"[*] -> Idle -> Loading\"" : "{ route: Ready -> Error, reason: no transition }";
		if (!_scope.StateMachine)
		{
			Report(AnimationProblemCode.PropertyNotApplicable, node, $"{name} follows the transitions of a state diagram: on a {_scope.TypeName} write travel and a route, such as A -> B");
			return;
		}

		var items = new List<Node>();
		if (kind == ActionKind.Try && node.Value.Kind == MermaidValueKind.Sequence && node.Value.Items.Count > 0)
		{
			for (var i = 0; i < node.Value.Items.Count; i++)
			{
				items.Add(Item(node, i));
			}
		}
		else
		{
			items.Add(node);
		}

		foreach (var item in items)
		{
			var routeNode = item;
			string? reason = null;
			if (kind == ActionKind.Try && item.Value.Kind == MermaidValueKind.Mapping)
			{
				Node? found = null;
				var valid = true;
				foreach (var (key, child) in Entries(item))
				{
					if (key == "route")
					{
						found = child;
					}
					else if (key == "reason" && Scalar(child.Value) is { Length: > 0 } text)
					{
						reason = text;
					}
					else if (key == "reason")
					{
						Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a reason: write a short text, such as no transition");
						valid = false;
					}
					else
					{
						Report(AnimationProblemCode.InvalidValue, child, $"'{key}' is not a key of try: write a map such as {example}", Suggestions.Closest(key, TryKeys), onKey: true);
						valid = false;
					}
				}

				if (found is not { } written)
				{
					Report(AnimationProblemCode.InvalidValue, item, $"the try has no route: write a map such as {example}");
					continue;
				}

				if (!valid)
				{
					continue;
				}

				routeNode = written;
			}

			if (Scalar(routeNode.Value) is not { } route || !AnimationScope.IsRoute(route))
			{
				Report(
					AnimationProblemCode.InvalidValue,
					routeNode,
					$"{Describe(routeNode.Value)} is not a route: write the states it runs through, such as {example}, and quote a route that starts with {AnimationScope.StartOrEnd}");
				continue;
			}

			if (_scope.Route(route, out var read, out var suggestion, missing: kind == ActionKind.Try) is { } message)
			{
				Report(AnimationProblemCode.UnknownTarget, routeNode, message, suggestion);
				continue;
			}

			if (kind == ActionKind.Try)
			{
				if (read!.Hops.Count != 1)
				{
					Report(AnimationProblemCode.InvalidValue, routeNode, $"a try refuses one transition, so '{route}' has one hop too many: write two states, such as Ready -> Error");
					continue;
				}

				var hop = read.Hops[0];
				if (hop.From == hop.To && (hop.Links.Count == 0 || hop.Reply))
				{
					Report(AnimationProblemCode.UnknownTarget, routeNode, $"'{route}' runs from {_scope.Display(hop.From.Element.Id)} to itself, which has no transition: name a state it has a transition to, or none");
					continue;
				}

				var target = hop.Links.Count > 0 && !hop.Reply
					? new TargetDraft(hop.Target, [.. hop.Links], read)
					: new TargetDraft($"{hop.From.SourceId} -> {hop.To.SourceId}", [hop.From, hop.To], read);
				var state = new StateDraft { Text = reason };
				actions.Add(new ActionDraft(kind, item, [target], state));
				continue;
			}

			if (FirstReply(read!.Hops) is { } back)
			{
				Report(AnimationProblemCode.UnknownTarget, routeNode, _scope.NoLink(back.From, _scope.Display(back.From.Element.Id), _scope.Display(back.To.Element.Id)));
				continue;
			}

			// Each transition takes a step's time, as a slow message takes two, and the ring rests on the last state.
			var transitions = new List<TargetDraft>(read.Hops.Count);
			for (var k = 0; k < read.Hops.Count; k++)
			{
				transitions.Add(new TargetDraft(read.Hops[k].Target, [.. read.Hops[k].Links], read, k));
			}

			actions.Add(new ActionDraft(kind, item, transitions, message: new MessageDraft { Speed = read.Hops.Count + RunRest }));
		}
	}

	/// <summary>
	/// The targets of an action or of <c>only</c>: one target or a list. A target that names nothing, or only elements
	/// the action does not apply to, is reported and left out.
	/// </summary>
	private List<TargetDraft> ReadTargets(Node node, string name, ActionKind? action)
	{
		var items = new List<Node>();
		if (Scalar(node.Value) is not null)
		{
			items.Add(node);
		}
		else if (node.Value.Kind == MermaidValueKind.Sequence && node.Value.Items.Count > 0)
		{
			for (var i = 0; i < node.Value.Items.Count; i++)
			{
				items.Add(Item(node, i));
			}
		}
		else
		{
			Report(AnimationProblemCode.InvalidValue, node, $"write {name}: and a target or a list of targets, such as [A, e1]");
			return [];
		}

		var property = action switch
		{
			ActionKind.Travel or ActionKind.Ping or ActionKind.Stream or ActionKind.Draw or ActionKind.Erase or ActionKind.Play => AnimationProperty.Travel,
			ActionKind.Note => AnimationProperty.Note,
			ActionKind.Flow => AnimationProperty.Dash,
			ActionKind.Mark => AnimationProperty.Role,
			ActionKind.Badge => AnimationProperty.Badge,
			ActionKind.Count => AnimationProperty.Count,
			ActionKind.Set => AnimationProperty.Value,
			ActionKind.Fill => AnimationProperty.Meter,
			ActionKind.Focus => AnimationProperty.Focus,
			ActionKind.Callout => AnimationProperty.Callout,
			ActionKind.Group => AnimationProperty.Group,
			ActionKind.Hang or ActionKind.Fail or ActionKind.Recover => AnimationProperty.Badge,
			ActionKind.Cut or ActionKind.Restore => AnimationProperty.Cut,
			ActionKind.Ghost => AnimationProperty.Ghost,
			ActionKind.Scale => AnimationProperty.Replicas,
			ActionKind.Cascade or ActionKind.Retry => AnimationProperty.Travel,
			ActionKind.Move => AnimationProperty.Move,
			_ => (AnimationProperty?)null,
		};
		var targets = new List<TargetDraft>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var item in items)
		{
			if (Scalar(item.Value) is not { Length: > 0 } text)
			{
				Report(AnimationProblemCode.InvalidValue, item, $"{Describe(item.Value)} is not a target: write an id or a label, class:<name>, nodes, edges, msg:<n>, msg:<first>..msg:<last> or a route such as A -> B");
				continue;
			}

			if (!seen.Add(text))
			{
				continue;
			}

			if (AnimationScope.IsRoute(text))
			{
				if (_scope.Route(text, out var route, out var routeSuggestion) is { } routeMessage)
				{
					Report(AnimationProblemCode.UnknownTarget, item, routeMessage, routeSuggestion);
					continue;
				}

				for (var hop = 0; hop < route!.Hops.Count; hop++)
				{
					List<ScopeElement> links = [.. route.Hops[hop].Links];
					if (property is { } linked && !links.Exists(e => TakesHere(e.Element.Kind, linked, action)))
					{
						Report(AnimationProblemCode.PropertyNotApplicable, item, NotApplicable(linked, name, links[0]));
						break;
					}

					targets.Add(new TargetDraft(route.Hops[hop].Target, links, route, hop, route.Hops[hop].Reply));
				}

				continue;
			}

			var found = new List<ScopeElement>();
			if (_scope.Resolve(text, found, out var suggestion) is { } message)
			{
				Report(AnimationProblemCode.UnknownTarget, item, message, suggestion);
				continue;
			}

			if (property is { } taken)
			{
				var taking = new List<ScopeElement>();
				foreach (var e in found)
				{
					if (TakesHere(e.Element.Kind, taken, action))
					{
						taking.Add(e);
					}
				}

				if (taking.Count == 0)
				{
					Report(AnimationProblemCode.PropertyNotApplicable, item, NotApplicable(taken, name, found[0]));
					continue;
				}

				found = taking;
			}

			targets.Add(new TargetDraft(_scope.NamesByLabel(text) ? _scope.NameOf(found[0]) : text, found));
		}

		return targets;
	}

	/// <summary>
	/// The time to read what a screen's step lights: <see cref="ReadingPerWord"/> for each word of its targets' text, and
	/// of what a focused box holds, between <see cref="ReadingLeast"/> and <see cref="ReadingMost"/>.
	/// </summary>
	private TimeSpan Reading(StepDraft step)
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var words = 0;
		void Read(ScopeElement element)
		{
			if (seen.Add(element.Element.Id))
			{
				words += Words(element.Label);
			}
		}

		foreach (var action in step.Actions)
		{
			foreach (var target in action.Targets)
			{
				foreach (var element in target.Elements)
				{
					Read(element);
					if (action.Kind == ActionKind.Focus)
					{
						foreach (var level in _scope.Levels(element))
						{
							level.ForEach(Read);
						}
					}
				}
			}
		}

		// A step that names a state shows the whole state.
		if (step.State is { } named && _screenStates.Count > 0)
		{
			foreach (var element in _screenStates[named].Scope.Elements)
			{
				Read(element);
			}
		}

		var time = TimeSpan.FromTicks(ReadingPerWord.Ticks * words);
		return time < ReadingLeast ? ReadingLeast : time > ReadingMost ? ReadingMost : time;

		static int Words(string text)
		{
			var count = 0;
			var inWord = false;
			foreach (var c in text)
			{
				var letter = !char.IsWhiteSpace(c);
				count += letter && !inWord ? 1 : 0;
				inWord = letter;
			}

			return count;
		}
	}

	/// <summary>
	/// Adds to <paramref name="builders"/> the opacity of the frame of each state a screen's <paramref name="steps"/>
	/// change: a step that names a state other than the one before fades its frame in from the step's begin over
	/// <see cref="StateFade"/>, or the step when it is shorter, and the frame of the state before out. The renderer and
	/// the players give each box of a state its frame's opacity, as docs/mockup.md says.
	/// </summary>
	private void Crossfade(List<StepDraft> steps, TimeSpan[] begins, TimeSpan[] durations, List<TrackBuilder> builders)
	{
		var frames = new TrackBuilder?[_screenStates.Count];
		var state = 0;
		for (var i = 0; i < steps.Count; i++)
		{
			if (steps[i].State is not { } next || next == state)
			{
				continue;
			}

			var begin = begins[i];
			var end = Add(begin, Min(Scale(StateFade, _pace), durations[i]));
			for (var pass = 0; pass < 2; pass++)
			{
				var fading = pass == 0 ? state : next;
				var from = pass == 0 ? 1.0 : 0.0;
				var frame = _screenStates[fading].Frame.Element;
				var builder = frames[fading] ??= new TrackBuilder(frame.Id, AnimationProperty.Opacity, steps[i].Node, [frame]);
				builder.Key(begin, MermaidValue.FromNumber(from), null);
				builder.Key(end, MermaidValue.FromNumber(1 - from), "linear");
			}

			state = next;
		}

		foreach (var frame in frames)
		{
			if (frame is not null)
			{
				builders.Add(frame);
			}
		}
	}

	/// <summary>
	/// Adds to <paramref name="builders"/> the opacity and the translation of each level <paramref name="steps"/> drill
	/// to, from the top level. A step that names a level other than the one before slides it in from the step's begin
	/// over <see cref="StateFade"/>, or the step when it is shorter, from <see cref="DrillSlide"/> to the right as it fades
	/// in, and slides the level before out to the left as it fades out. A level no deeper than the one before comes in
	/// from the left, so a step back up slides the other way.
	/// </summary>
	private void SlideLevels(List<StepDraft> steps, TimeSpan[] begins, TimeSpan[] durations, List<TrackBuilder> builders)
	{
		var opacity = new TrackBuilder?[_drills.Count];
		var translate = new TrackBuilder?[_drills.Count];
		var level = 0;
		for (var i = 0; i < steps.Count; i++)
		{
			if (steps[i].Drill is not { } next || next == level)
			{
				continue;
			}

			var begin = begins[i];
			var end = Add(begin, Min(Scale(StateFade, _pace), durations[i]));
			var way = _drills[next].Depth > _drills[level].Depth ? 1.0 : -1.0;
			for (var pass = 0; pass < 2; pass++)
			{
				var moving = pass == 0 ? level : next;
				var element = LevelDrill.ElementOf(_drills[moving]).Element;
				var fades = opacity[moving] ??= new TrackBuilder(element.Id, AnimationProperty.Opacity, steps[i].Node, [element]);
				var slides = translate[moving] ??= new TrackBuilder(element.Id, AnimationProperty.Translate, steps[i].Node, [element]);
				var from = pass == 0 ? 1.0 : 0.0;
				fades.Key(begin, MermaidValue.FromNumber(from), null);
				fades.Key(end, MermaidValue.FromNumber(1 - from), "linear");
				var start = pass == 0 ? 0 : way * DrillSlide;
				var stop = pass == 0 ? -way * DrillSlide : 0;
				slides.Key(begin, Point(start, 0), null);
				slides.Key(end, Point(stop, 0), "ease-out");
			}

			level = next;
		}

		for (var i = 0; i < _drills.Count; i++)
		{
			if (opacity[i] is { } fades)
			{
				builders.Add(fades);
				builders.Add(translate[i]!);
			}
		}
	}

	/// <summary>
	/// The index in <see cref="_drills"/> of the level a step's <c>drill</c> names, or <c>null</c> after reporting why it
	/// names none.
	/// </summary>
	private int? ReadDrill(Node node)
	{
		if (_scope.Drill is not { } drill)
		{
			Report(
				AnimationProblemCode.PropertyNotApplicable,
				node,
				$"drill walks the levels of a diagram drawn one level at a time, such as an OpenAPI spec, and a {_scope.TypeName} has none: write {(_scope.Screen ? ScreenActionList : ActionList)}",
				onKey: true);
			return null;
		}

		if (Scalar(node.Value) is not { } focus)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a trail: write the trail of a level, its rows' keys with > between them, such as drill: '/plans > GET'");
			return null;
		}

		if (drill.Resolve(focus, out var why) is not { } trail)
		{
			Report(AnimationProblemCode.UnknownTarget, node, $"'{focus}' names no level of the {_scope.TypeName}: {why}");
			return null;
		}

		return DrillIndex(trail);
	}

	/// <summary>The index in <see cref="_drills"/> of <paramref name="trail"/>'s level, added when it is not there, after the top level.</summary>
	private int DrillIndex(LevelTrail trail)
	{
		if (_drills.Count == 0)
		{
			_drills.Add(LevelTrail.Top(_scope.Drill!.Tree));
		}

		var id = LevelDrill.IdOf(trail);
		for (var i = 0; i < _drills.Count; i++)
		{
			if (LevelDrill.IdOf(_drills[i]) == id)
			{
				return i;
			}
		}

		_drills.Add(trail);
		return _drills.Count - 1;
	}

	/// <summary>The levels a <c>tour</c> of a drilled scope shows: the top level, then the level of each of its rows that opens one.</summary>
	private List<int> TourLevels()
	{
		var top = LevelTrail.Top(_scope.Drill!.Tree);
		var levels = new List<int> { DrillIndex(top) };
		foreach (var row in top.Level.Rows)
		{
			_checkpoint.Check();
			if (top.Drill(row) is { } trail)
			{
				levels.Add(DrillIndex(trail));
			}
		}

		return levels;
	}

	/// <summary>
	/// Adds to each <c>show</c> and <c>hide</c> of a screen's <paramref name="steps"/> what its boxes hold, each element
	/// inside them that no <c>show</c> or <c>hide</c> names itself, so a box fades with its content and a step that shows
	/// a box's content later still does.
	/// </summary>
	private void ShowInside(List<StepDraft> steps)
	{
		var named = new HashSet<string>(StringComparer.Ordinal);
		foreach (var step in steps)
		{
			foreach (var action in step.Actions)
			{
				if (action.Kind is ActionKind.Show or ActionKind.Hide)
				{
					foreach (var target in action.Targets)
					{
						foreach (var element in target.Elements)
						{
							named.Add(element.Element.Id);
						}
					}
				}
			}
		}

		foreach (var step in steps)
		{
			foreach (var action in step.Actions)
			{
				if (action.Kind is not (ActionKind.Show or ActionKind.Hide))
				{
					continue;
				}

				var inside = new List<ScopeElement>();
				var taken = new HashSet<string>(StringComparer.Ordinal);
				foreach (var target in action.Targets)
				{
					foreach (var element in target.Elements)
					{
						taken.Add(element.Element.Id);
					}
				}

				foreach (var target in action.Targets)
				{
					foreach (var element in target.Elements)
					{
						foreach (var level in _scope.Levels(element, named))
						{
							foreach (var held in level)
							{
								if (!named.Contains(held.Element.Id) && taken.Add(held.Element.Id))
								{
									inside.Add(held);
								}
							}
						}
					}
				}

				action.Targets.AddRange(Targets(inside));
			}
		}
	}

	/// <summary>
	/// The tracks and marks of <paramref name="steps"/>, which follow one another from 0. A step's tracks follow its
	/// actions in source order, and each action's tracks follow its targets. The opacity, scale and dash of one target
	/// are one track, at the place of its first action. Each step ends with a mark. The first <paramref name="shared"/>
	/// steps are the ones every ending shares, and the intro is only among them.
	/// </summary>
	private Expansion Generate(List<StepDraft> steps, int? shared = null)
	{
		var stepDuration = _stepDuration ?? TimeSpan.FromSeconds(1);
		if (_scope.Screen)
		{
			ShowInside(steps);
		}

		var begins = new TimeSpan[steps.Count];
		var durations = new TimeSpan[steps.Count];
		var bases = new TimeSpan[steps.Count];
		var total = TimeSpan.Zero;
		var walk = _scope.Screen && steps.Exists(Walks) ? PlanWalk(steps) : null;
		for (var i = 0; i < steps.Count; i++)
		{
			// A step without its own duration takes as long as its slowest message, and a screen's the time to read it. A
			// step that types or presses takes the sum of its parts, whatever stepDuration says.
			var own = steps[i].Duration ?? (walk?.Steps[i] is not null ? walk.Natural[i] : _scope.Screen && _stepDuration is null ? Reading(steps[i]) : stepDuration);
			bases[i] = own;
			durations[i] = steps[i].Duration ?? Scale(own, Slowest(steps[i].Actions));
			begins[i] = total;
			total = Add(total, durations[i]);
		}

		var declared = new Dictionary<string, AnimationToken>(_tokens, StringComparer.Ordinal);

		// Targets that no show names are visible from the start.
		var visible = new Dictionary<string, bool>(StringComparer.Ordinal);
		// A recover pulses its node too, so a highlight of the step before holds into it.
		var highlighted = new HashSet<string>[steps.Count];
		var pulsed = new HashSet<string>[steps.Count];

		// The pie's slices a highlight, a mark, a hang or a fail pulls out in each step, so one pulled in the step before
		// stays out.
		var pulled = new HashSet<string>[steps.Count];
		for (var i = 0; i < steps.Count; i++)
		{
			highlighted[i] = new HashSet<string>(StringComparer.Ordinal);
			pulsed[i] = new HashSet<string>(StringComparer.Ordinal);
			pulled[i] = new HashSet<string>(StringComparer.Ordinal);
			foreach (var action in steps[i].Actions)
			{
				if (action.Kind is ActionKind.Highlight or ActionKind.Hang or ActionKind.Fail || (action.Kind == ActionKind.Mark && !action.State!.Clear))
				{
					foreach (var target in action.Targets)
					{
						foreach (var element in target.Elements)
						{
							if (element.PullOnly)
							{
								pulled[i].Add(TargetOf(element));
							}
						}
					}
				}

				// A node a play lands is hidden until it lands.
				if (action.Kind == ActionKind.Play && _scope.Lands)
				{
					foreach (var target in action.Targets)
					{
						foreach (var element in target.Elements)
						{
							if (element.Element.Kind == AnimationElementKind.Node)
							{
								visible.TryAdd(TargetOf(element), false);
							}
						}
					}
				}

				foreach (var target in action.Targets)
				{
					if (action.Kind is ActionKind.Show or ActionKind.Hide)
					{
						visible.TryAdd(target.Target, action.Kind == ActionKind.Hide);
					}
					else if (action.Kind == ActionKind.Highlight)
					{
						highlighted[i].Add(target.Target);
						pulsed[i].Add(target.Target);
					}
					else if (action.Kind == ActionKind.Recover)
					{
						foreach (var each in Each(target))
						{
							highlighted[i].Add(each.Target);
						}
					}
				}
			}
		}

		var builders = new List<TrackBuilder>();
		var merged = new Dictionary<(string, AnimationProperty), TrackBuilder>();
		var memory = new Dictionary<string, StateMemory>(StringComparer.Ordinal);
		var failures = new Dictionary<string, Failure>(StringComparer.Ordinal);
		var cut = new HashSet<string>(StringComparer.Ordinal);
		var ghosted = new HashSet<string>(StringComparer.Ordinal);
		var replicas = new Dictionary<string, int>(StringComparer.Ordinal);

		// The state a run or a try left the machine in, which its ring marks.
		TargetDraft? ring = null;

		// Where the last sweep left the playhead, which starts at the plan's start.
		double? playhead = null;

		// The column each card a move took stands in, and the tree's elements an expand revealed.
		var columns = new Dictionary<string, string>(StringComparer.Ordinal);
		var revealed = new HashSet<string>(StringComparer.Ordinal);
		var marks = new List<Node>();
		for (var i = 0; i < steps.Count; i++)
		{
			_checkpoint.Check();
			var step = steps[i];
			var begin = begins[i];
			var duration = durations[i];
			var half = Add(begin, Half(duration));
			var last = i + 1 == steps.Count;
			var travelled = new HashSet<string>(StringComparer.Ordinal);
			foreach (var action in step.Actions)
			{
				if (action.Kind == ActionKind.Travel)
				{
					foreach (var target in action.Targets)
					{
						travelled.Add(target.Target);
					}
				}
			}

			// A mark of a link a play draws waits until the drawing is halfway, so it shows by the step's end.
			var landed = new Dictionary<string, TimeSpan>(StringComparer.Ordinal);
			foreach (var play in step.Actions)
			{
				if (play.Kind != ActionKind.Play)
				{
					continue;
				}

				var each = Targets(ElementsOf(play.Targets));
				for (var k = 0; k < each.Count; k++)
				{
					var (start, length) = Part(begin, duration, k, each.Count);
					landed.TryAdd(each[k].Target, Add(start, Half(length)));
				}
			}
			foreach (var action in step.Actions)
			{
				// A type or a press is drawn by the walk's tracks, after the steps.
				if (action.Kind is ActionKind.Type or ActionKind.Press)
				{
					continue;
				}

				if (action.Kind == ActionKind.Cascade)
				{
					Cascade(action, begin, duration);
					continue;
				}

				if (action.Kind == ActionKind.Retry)
				{
					Retry(action, begin, duration);
					continue;
				}

				if (action.Kind == ActionKind.Run)
				{
					Run(action, begin, duration);
					continue;
				}

				if (action.Kind == ActionKind.Try)
				{
					Try(action, i);
					continue;
				}

				if (action.Kind == ActionKind.Sweep)
				{
					Sweep(action, begin, duration);
					continue;
				}

				if (action.Kind == ActionKind.Move)
				{
					Move(action, begin, half);
					continue;
				}

				if (action.Kind == ActionKind.Expand)
				{
					Expand(action, i, begin, duration);
					continue;
				}

				if (action.Kind == ActionKind.Focus && action.State is { All: true })
				{
					foreach (var lifted in builders)
					{
						if (lifted.Property == AnimationProperty.Focus && lifted.Keys.Count > 0 && lifted.Keys[^1]["value"] is not { Kind: MermaidValueKind.String, String: "none" })
						{
							lifted.Set(begin, None, null);
						}
					}

					continue;
				}

				if (action.Kind == ActionKind.Play)
				{
					// Each link draws from its sender to its receiver in an equal share of the step, in the order written, and
					// each node that lands draws the links into it in the first half of its share and fades in after them.
					var each = Targets(ElementsOf(action.Targets));
					for (var k = 0; k < each.Count; k++)
					{
						var (start, length) = Part(begin, duration, k, each.Count);
						if (each[k].Elements[0].Element.Kind == AnimationElementKind.Node)
						{
							Land(each[k], action.Node, start, length);
							continue;
						}

						builders.Add(TravelBuilder(each[k], action.Node, start, length, dot: false, highlight: false, link: AnimationLinkChange.Draw));
					}

					continue;
				}

				if (action.Kind is ActionKind.Group or ActionKind.Because or ActionKind.Note)
				{
					// A group, a reason or a note is a track of its own, which holds for the rest of its step.
					var property = action.Kind switch
					{
						ActionKind.Group => AnimationProperty.Group,
						ActionKind.Note => AnimationProperty.Note,
						_ => AnimationProperty.Because,
					};
					var elements = new List<AnimationElement>();
					var seen = new HashSet<AnimationElement>();
					foreach (var target in action.Targets)
					{
						foreach (var e in target.Elements)
						{
							if (TakesHere(e.Element.Kind, property) && seen.Add(e.Element))
							{
								elements.Add(e.Element);
							}
						}
					}

					var attention = new TrackBuilder(action.Targets[0].Target, property, action.Node, elements);
					if (action.Kind is ActionKind.Group || (action.Kind == ActionKind.Note && action.Targets.Count > 1))
					{
						var named = new List<MermaidValue>(action.Targets.Count);
						foreach (var target in action.Targets)
						{
							named.Add(MermaidValue.FromString(target.Target));
						}

						attention.TargetValue = MermaidValue.FromItems(named);
					}

					if (begin > TimeSpan.Zero)
					{
						attention.Key(TimeSpan.Zero, None, null);
					}

					attention.Key(begin, NoteValue(action.Kind == ActionKind.Group ? "label" : "text", action.State!.Text, action.State.Role), null);
					if (!last)
					{
						attention.Key(begins[i + 1], None, null);
					}

					builders.Add(attention);
					continue;
				}

				var (token, becomes) = Tokens(action.Message);
				foreach (var target in action.Targets)
				{
					switch (action.Kind)
					{
						case ActionKind.Hang:
							foreach (var node in Each(target))
							{
								var waited = Math.Round(TimeSpan.FromTicks((long)(duration.Ticks * HangShare)).TotalMilliseconds);
								if (!PullsOut(node, action.Node, i))
								{
									State(node, AnimationProperty.Role, action.Node, begin).Set(begin, RoleValue(AnimationRole.Warn), null);
								}

								var wait = State(node, AnimationProperty.Count, action.Node, begin);
								wait.Set(begin, CountValue(0, "ms", AnimationRole.Warn), null);
								wait.Key(Add(begin, TimeSpan.FromTicks((long)(duration.Ticks * HangShare))), CountValue(waited, "ms", AnimationRole.Warn), "linear");
								var stalled = Memory(node.Target);
								(stalled.Count, stalled.Unit) = (waited, "ms");
								FailureOf(node.Target).Hung = true;
							}

							break;
						case ActionKind.Fail:
							foreach (var node in Each(target))
							{
								Fail(node, action.Node, begin, half, action.State!.Text, pulled: PullsOut(node, action.Node, i));
							}

							break;
						case ActionKind.Cut:
							foreach (var link in Each(target))
							{
								Cut(link, action.Node, begin, half);
							}

							break;
						case ActionKind.Restore:
							foreach (var link in Each(target))
							{
								Restore(link, action.Node, begin, half);
							}

							break;
						case ActionKind.Scale:
							foreach (var node in Each(target))
							{
								var running = replicas.GetValueOrDefault(node.Target, 1);
								var scaled = action.State!.Replicas!.Value;
								if (running != scaled)
								{
									var stack = State(node, AnimationProperty.Replicas, action.Node, begin);
									stack.Set(begin, MermaidValue.FromNumber(running), null);
									stack.Key(half, MermaidValue.FromNumber(scaled), "ease-out");
									replicas[node.Target] = scaled;
								}
							}

							break;
						case ActionKind.Recover:
							foreach (var node in Each(target))
							{
								Recover(node, action.Node, i);
							}

							break;
						case ActionKind.Ghost:
							foreach (var element in Each(target))
							{
								Ghost(element, action.Node, begin, half, !action.State!.Clear);
							}

							break;
						case ActionKind.Focus:
							var focus = State(target, AnimationProperty.Focus, action.Node, begin);
							focus.Set(begin, MermaidValue.FromString(action.State!.Close ? "close" : "on"), null);
							if (!last)
							{
								focus.Key(begins[i + 1], None, null);
							}
							else if (action.State.EndsWithStep)
							{
								// The dim fades out by the step's end, which is the final state, and lasts at least half the step.
								var lifted = Add(begin, duration) - FocusLowering.Fade;
								focus.Key(lifted > half ? lifted : half, None, null);
							}

							break;
						case ActionKind.Callout:
							var callout = State(target, AnimationProperty.Callout, action.Node, begin);
							callout.Set(begin, NoteValue("text", action.State!.Text, action.State.Role), null);
							if (!last)
							{
								callout.Key(begins[i + 1], None, null);
							}

							break;
						case ActionKind.Show or ActionKind.Hide:
							var show = action.Kind == ActionKind.Show;
							if (visible[target.Target] != show)
							{
								visible[target.Target] = show;
								var fade = Merged(target, AnimationProperty.Opacity, action.Node);
								fade.Key(begin, MermaidValue.FromNumber(show ? 0 : 1), null);
								fade.Key(half, MermaidValue.FromNumber(show ? 1 : 0), "ease-out");
								foreach (var slid in target.Elements)
								{
									Slide(slid, action.Node, begin, half, show);
								}
							}

							break;
						case ActionKind.Highlight:
							foreach (var slice in target.Elements)
							{
								PullOut(slice, action.Node, i, pulse: true);
							}

							if (target.Elements.Exists(e => e.Element.Kind is not (AnimationElementKind.Edge or AnimationElementKind.Message) && !e.PullOnly))
							{
								var pulse = Merged(target, AnimationProperty.Scale, action.Node);
								if (pulse.LastKey != begin || pulse.Keys.Count == 0)
								{
									pulse.Key(begin, MermaidValue.FromNumber(1), null);
								}

								pulse.Key(Add(begin, Quarter(duration)), MermaidValue.FromNumber(PulsePeak), "ease-out");
								pulse.Key(half, MermaidValue.FromNumber(PulseHeld), "ease-in-out");
								if (!last)
								{
									pulse.Key(begins[i + 1], MermaidValue.FromNumber(PulseHeld), null);
									if (!highlighted[i + 1].Contains(target.Target))
									{
										pulse.Key(Add(begins[i + 1], Quarter(durations[i + 1])), MermaidValue.FromNumber(1), "ease-in-out");
									}
								}
							}

							if (!travelled.Contains(target.Target) && target.Elements.Exists(e => Takes(e.Element.Kind, AnimationProperty.Travel)))
							{
								builders.Add(TravelBuilder(target, action.Node, begin, duration, dot: false));
							}

							break;
						case ActionKind.Travel or ActionKind.Stream or ActionKind.Draw or ActionKind.Erase:
							builders.Add(MessageBuilder(action, target, token, becomes, begin, duration, bases[i], total));
							break;
						case ActionKind.Mark:
							var role = action.State!.Clear ? None : MermaidValue.FromString(RoleNames[(int)action.State.Role!.Value]);
							foreach (var slice in target.Elements)
							{
								if (!action.State.Clear)
								{
									PullOut(slice, action.Node, i, pulse: false);
								}
							}

							foreach (var marked in landed.Count > 0 && target.Elements.Exists(e => landed.ContainsKey(TargetOf(e))) ? Each(target) : [target])
							{
								// A pie's slice is pulled out for the step rather than ringed.
								if (marked.Elements.TrueForAll(e => e.PullOnly))
								{
									continue;
								}

								var at = landed.GetValueOrDefault(marked.Target, begin);
								State(marked, AnimationProperty.Role, action.Node, at).Set(at, role, null);
							}

							break;
						case ActionKind.Badge:
							State(target, AnimationProperty.Badge, action.Node, begin).Set(begin, BadgeValue(action.State!.Text!, action.State.Role), null);
							break;
						case ActionKind.Count:
							var counted = Memory(target.Target);
							var from = action.State!.From ?? counted.Count ?? 0;
							var to = action.State.To!.Value;
							var unit = action.State.Unit ?? counted.Unit;
							var counter = State(target, AnimationProperty.Count, action.Node, begin);
							counter.Set(begin, CountValue(from, unit, action.State.Role), null);
							counter.Key(half, CountValue(to, unit, action.State.Role), "ease-out");
							(counted.Count, counted.Unit) = (to, unit);
							break;
						case ActionKind.Set:
							// A bar grows from the value it shows, its data's before the first set, over the first half of the step.
							foreach (var bar in Each(target))
							{
								var held = Memory(bar.Target);
								var start = action.State!.From ?? held.Bar ?? _scope.Values.GetValueOrDefault(bar.Elements[0].Element.Id);
								var grown = Merged(bar, AnimationProperty.Value, action.Node);
								if (grown.Keys.Count == 0 && begin > TimeSpan.Zero)
								{
									grown.Key(TimeSpan.Zero, MermaidValue.FromNumber(start), null);
								}

								grown.Set(begin, MermaidValue.FromNumber(start), null);
								grown.Key(half, MermaidValue.FromNumber(action.State.To!.Value), "ease-out");
								held.Bar = action.State.To;
							}

							break;
						case ActionKind.Fill:
							var metered = Memory(target.Target);
							var slots = action.State!.Slots ?? metered.Slots ?? DefaultSlots;
							var filled = Math.Min(action.State.Filled!.Value, slots);
							var meter = State(target, AnimationProperty.Meter, action.Node, begin);
							meter.Set(begin, MeterValue(metered.Slots.HasValue && metered.Slots.Value == slots ? metered.Filled ?? 0 : 0, slots), null);
							meter.Key(half, MeterValue(filled, slots), "ease-out");
							(metered.Filled, metered.Slots) = (filled, slots);
							break;
						case ActionKind.Clear:
							foreach (var property in (AnimationProperty[])[AnimationProperty.Role, AnimationProperty.Badge, AnimationProperty.Count, AnimationProperty.Meter])
							{
								if (merged.TryGetValue((target.Target, property), out var cleared) && cleared.Keys.Count > 0)
								{
									cleared.Set(begin, None, null);
								}
							}

							memory.Remove(target.Target);
							if (failures.TryGetValue(target.Target, out var waiting))
							{
								waiting.Hung = false;
							}

							break;
						default:
							var flow = Merged(target, AnimationProperty.Dash, action.Node);
							if (flow.Keys.Count == 0 && total > begin)
							{
								var patterns = Math.Max(1, Math.Round(FlowSpeed * (total - begin).TotalSeconds / (FlowDash + FlowGap)));
								flow.Key(begin, Dash(0), null);
								flow.Key(total, Dash((target.Reply ? 1 : -1) * patterns * (FlowDash + FlowGap)), "linear");
							}

							break;
					}
				}

				// A token of the block carries on with what it became and the role it took.
				if (action.Message is { } carrier && carrier.TokenName is { } name && (becomes ?? token) is { } carried)
				{
					declared[name] = carried;
				}
			}

			marks.Add(Mark(step, i + 1, Add(begin, duration)));
		}

		if (_screenStates.Count > 1)
		{
			Crossfade(steps, begins, durations, builders);
		}

		if (_drills.Count > 1)
		{
			SlideLevels(steps, begins, durations, builders);
		}

		if (walk is not null)
		{
			WalkTracks(steps, begins, durations, walk, builders);
		}

		var generated = new List<GeneratedTrack>();
		foreach (var builder in builders)
		{
			if (builder.ToTrack() is { } track)
			{
				generated.Add(track);
			}
		}

		return new Expansion(generated, marks, Intro(steps, begins, shared, total), shared ?? steps.Count, total);

		// The token a message action carries, from its own token, its block token's last label or neither, and what it
		// becomes. A role colours the token, or what it becomes when it becomes something.
		(AnimationToken?, AnimationToken?) Tokens(MessageDraft? message)
		{
			if (message is null)
			{
				return (null, null);
			}

			var carried = message.TokenName is { } name ? declared[name] : message.Token;
			if (message.Becomes is { } text)
			{
				return (carried, new AnimationToken(text, message.Role ?? (carried is null ? null : carried.Role)));
			}

			if (message.Role is { } role)
			{
				var recoloured = (carried ?? new AnimationToken("", null)) with { Role = role };
				return (recoloured, null);
			}

			return (carried, null);
		}

		// The playhead moves, linear over the step, from where the last sweep left it, and the step's label names the tasks
		// it reaches, or else the date it moves to.
		void Sweep(ActionDraft action, TimeSpan begin, TimeSpan duration)
		{
			var plan = _scope.Plan!;
			var to = action.State!.Date!.Value;
			var from = playhead ?? plan.Start;
			var head = Merged(action.Targets[0], AnimationProperty.Sweep, action.Node);
			if (head.Keys.Count == 0 || head.LastKey < begin)
			{
				head.Key(begin, MermaidValue.FromString(plan.Format(from)), null);
			}

			head.Key(Add(begin, duration), MermaidValue.FromString(plan.Format(to)), "linear");
			var swept = new List<ScopeElement>();
			foreach (var e in action.Targets[0].Elements)
			{
				if (plan.Tasks.TryGetValue(e.Element.Id, out var span) && span.Start >= Math.Min(from, to) && span.Start < Math.Max(from, to))
				{
					swept.Add(e);
				}
			}

			Layout.Dagre.JsSort.Sort(swept, (a, b) => plan.Tasks[a.Element.Id].Start.CompareTo(plan.Tasks[b.Element.Id].Start));
			var reached = new List<string>(swept.Count);
			foreach (var e in swept)
			{
				reached.Add(e.Label);
			}
			action.State.Text = reached.Count > 0 ? string.Join(", ", reached) : plan.Format(to);
			playhead = to;
		}

		// Each card slides from the column it stands in to the bottom of the move's column by the middle of the step.
		void Move(ActionDraft action, TimeSpan begin, TimeSpan half)
		{
			var board = _scope.Board!;
			var to = action.State!.Column!;
			foreach (var card in Targets(ElementsOf(action.Targets)))
			{
				var id = card.Elements[0].Element.Id;
				if ((columns.GetValueOrDefault(id) ?? board.ColumnOf(id)) is not { } from || from == to.Element.Id)
				{
					continue;
				}

				var slide = Merged(card, AnimationProperty.Move, action.Node);
				if (slide.Keys.Count == 0 || slide.LastKey < begin)
				{
					ScopeElement? standing = null;
					foreach (var column in board.Columns)
					{
						if (column.Element.Id == from)
						{
							standing = column;
							break;
						}
					}

					slide.Key(begin, MermaidValue.FromString(TargetOf(standing ?? throw new InvalidOperationException($"The board has no column '{from}'."))), null);
				}

				slide.Key(half, MermaidValue.FromString(TargetOf(to)), "ease-in-out");
				columns[id] = to.Element.Id;
			}
		}

		// The node's subtree shows level by level, each level in an equal share of the step: its edges drawn from their
		// parents and its nodes faded in. A node a later step expands shows, and its subtree waits for that step.
		void Expand(ActionDraft action, int index, TimeSpan begin, TimeSpan duration)
		{
			var later = new HashSet<string>(StringComparer.Ordinal);
			for (var s = index + 1; s < steps.Count; s++)
			{
				foreach (var expand in steps[s].Actions)
				{
					if (expand.Kind != ActionKind.Expand)
					{
						continue;
					}

					foreach (var target in expand.Targets)
					{
						foreach (var e in target.Elements)
						{
							later.Add(e.Element.Id);
						}
					}
				}
			}

			foreach (var node in NodesOf(ElementsOf(action.Targets)))
			{
				var levels = _scope.Levels(node, later);
				for (var k = 0; k < levels.Count; k++)
				{
					var (start, length) = Part(begin, duration, k, levels.Count);
					foreach (var target in Targets(levels[k]))
					{
						if (!revealed.Add(target.Target))
						{
							continue;
						}

						if (target.Elements[0].Element.Kind == AnimationElementKind.Edge)
						{
							builders.Add(TravelBuilder(target, action.Node, start, Half(length), dot: false, highlight: false, link: AnimationLinkChange.Draw));
							continue;
						}

						var fade = Merged(target, AnimationProperty.Opacity, action.Node);
						fade.Key(start, MermaidValue.FromNumber(0), null);
						fade.Key(Add(start, Half(length)), MermaidValue.FromNumber(1), "ease-out");
					}
				}
			}
		}

		// A state track starts at none, so the state shows from its step and not from the start.
		TrackBuilder State(TargetDraft target, AnimationProperty property, Node origin, TimeSpan begin)
		{
			var builder = Merged(target, property, origin);
			if (builder.Keys.Count == 0 && begin > TimeSpan.Zero)
			{
				builder.Key(TimeSpan.Zero, None, null);
			}

			return builder;
		}

		// A node that lands draws the links into it in the first half of its span and fades in over the half after them,
		// or over the first half without links. A node that shows already lands no more.
		void Land(TargetDraft node, Node origin, TimeSpan start, TimeSpan length)
		{
			if (visible.GetValueOrDefault(node.Target, true))
			{
				return;
			}

			visible[node.Target] = true;
			var id = node.Elements[0].SourceId;
			var into = new List<ScopeElement>();
			foreach (var e in _scope.Elements)
			{
				if (e.Element.Kind == AnimationElementKind.Edge && e.To == id)
				{
					into.Add(e);
				}
			}

			var links = Targets(into);
			var landing = start;
			if (links.Count > 0)
			{
				foreach (var link in links)
				{
					builders.Add(TravelBuilder(link, origin, start, Half(length), dot: false, highlight: false, link: AnimationLinkChange.Draw));
				}

				landing = Add(start, Half(length));
			}

			var fade = Merged(node, AnimationProperty.Opacity, origin);
			fade.Key(landing, MermaidValue.FromNumber(0), null);
			fade.Key(Add(landing, Half(length)), MermaidValue.FromNumber(1), "ease-out");
		}

		StateMemory Memory(string target)
		{
			if (!memory.TryGetValue(target, out var remembered))
			{
				memory[target] = remembered = new StateMemory();
			}

			return remembered;
		}

		// A pie's slice slides in from outside along its direction as it shows, and out as it hides.
		void Slide(ScopeElement slice, Node origin, TimeSpan begin, TimeSpan half, bool show)
		{
			if (!slice.PullOnly || slice.Pull is not { } way)
			{
				return;
			}

			var slide = Merged(new TargetDraft(TargetOf(slice), [slice]), AnimationProperty.Translate, origin);
			var outside = Out(way, ShowSlide);
			slide.Set(begin, show ? outside : slide.ValueAt(begin) ?? Out(way, 0), null);
			slide.Set(half, show ? Out(way, 0) : outside, "ease-out");
		}

		// A highlight pulls a pie's slice out past HighlightPull and settles it there, and a mark pulls it out to it. Either
		// holds it until the next step begins, and it moves back over a quarter of that step unless that step pulls it too.
		void PullOut(ScopeElement slice, Node origin, int i, bool pulse)
		{
			if (!slice.PullOnly || slice.Pull is not { } way)
			{
				return;
			}

			var id = TargetOf(slice);
			var begin = begins[i];
			var half = Add(begin, Half(durations[i]));
			var pull = Merged(new TargetDraft(id, [slice]), AnimationProperty.Translate, origin);
			if (i == 0 || !pulled[i - 1].Contains(id))
			{
				pull.Set(begin, pull.ValueAt(begin) ?? Out(way, 0), null);
			}

			if (pulse)
			{
				pull.Set(Add(begin, Quarter(durations[i])), Out(way, PulsePull), "ease-out");
				pull.Set(half, Out(way, HighlightPull), "ease-in-out");
			}
			else
			{
				pull.Set(half, Out(way, HighlightPull), "ease-out");
			}

			if (i + 1 < steps.Count)
			{
				pull.Set(begins[i + 1], Out(way, HighlightPull), null);
				if (!pulled[i + 1].Contains(id))
				{
					pull.Set(Add(begins[i + 1], Quarter(durations[i + 1])), Out(way, 0), "ease-in-out");
				}
			}
		}

		// Pulls out a target of only pie slices, as a mark does, in place of the role a failure gives it, and returns whether
		// it did.
		bool PullsOut(TargetDraft node, Node origin, int i)
		{
			if (node.Elements.Count == 0 || !node.Elements.TrueForAll(e => e.PullOnly))
			{
				return false;
			}

			foreach (var slice in node.Elements)
			{
				PullOut(slice, origin, i, pulse: false);
			}

			return true;
		}

		TrackBuilder Merged(TargetDraft target, AnimationProperty property, Node origin)
		{
			if (!merged.TryGetValue((target.Target, property), out var builder))
			{
				builder = new TrackBuilder(target.Target, property, origin, Taking(target, property));
				merged[(target.Target, property)] = builder;
				builders.Add(builder);
			}

			return builder;
		}

		// A state track the target has keys on, which a key of none at begin clears.
		void Clear(TargetDraft target, AnimationProperty property, TimeSpan begin)
		{
			if (merged.TryGetValue((target.Target, property), out var builder) && builder.Keys.Count > 0)
			{
				builder.Set(begin, None, null);
			}
		}

		Failure FailureOf(string target)
		{
			if (!failures.TryGetValue(target, out var failure))
			{
				failures[target] = failure = new Failure();
			}

			return failure;
		}

		// The opacity from the target's last key, or 1, to the value at the middle of the step. A second fade in one
		// step changes where the first one ends.
		void Fade(TargetDraft target, Node origin, TimeSpan begin, TimeSpan half, double to)
		{
			var fade = Merged(target, AnimationProperty.Opacity, origin);
			var from = fade.Keys.Count > 0 && fade.ValueAt(begin) is { Kind: MermaidValueKind.Number } last ? last.Number : 1;
			if (fade.Keys.Count == 0 || fade.LastKey < begin)
			{
				fade.Key(begin, MermaidValue.FromNumber(from), null);
			}

			fade.Set(half, MermaidValue.FromNumber(to), "ease-out");
		}

		// A pie's slice that fails is pulled out for the step rather than ringed, and keeps its reason's badge.
		void Fail(TargetDraft node, Node origin, TimeSpan begin, TimeSpan half, string? reason, bool cuts = true, bool pulled = false)
		{
			var failure = FailureOf(node.Target);
			if (!pulled)
			{
				State(node, AnimationProperty.Role, origin, begin).Set(begin, RoleValue(AnimationRole.Fail), null);
			}

			if ((reason ?? (failure.Hung ? "timeout" : null)) is { } text)
			{
				State(node, AnimationProperty.Badge, origin, begin).Set(begin, BadgeValue(text, AnimationRole.Fail), null);
			}

			if (failure.Hung)
			{
				Clear(node, AnimationProperty.Count, begin);
				memory.Remove(node.Target);
				failure.Hung = false;
			}

			if (!cuts)
			{
				return;
			}

			// What leads into the node, or what leaves it where the flow starts.
			var id = node.Elements[0].SourceId;
			var links = LinksAt(id, into: true);
			if (links.Count == 0)
			{
				links = LinksAt(id, into: false);
			}

			foreach (var link in Targets(links))
			{
				if (Cut(link, origin, begin, half))
				{
					failure.Cuts.Add(link);
				}
			}
		}

		bool Cut(TargetDraft link, Node origin, TimeSpan begin, TimeSpan half)
		{
			if (!cut.Add(link.Target))
			{
				return false;
			}

			Fade(link, origin, begin, half, ghosted.Contains(link.Target) ? Math.Min(CutOpacity, GhostOpacity) : CutOpacity);
			State(link, AnimationProperty.Cut, origin, begin).Set(begin, MermaidValue.True, null);
			return true;
		}

		void Restore(TargetDraft link, Node origin, TimeSpan begin, TimeSpan half)
		{
			if (cut.Remove(link.Target))
			{
				Fade(link, origin, begin, half, ghosted.Contains(link.Target) ? GhostOpacity : 1);
				State(link, AnimationProperty.Cut, origin, begin).Set(begin, None, null);
			}
		}

		void Ghost(TargetDraft target, Node origin, TimeSpan begin, TimeSpan half, bool on)
		{
			if (on ? !ghosted.Add(target.Target) : !ghosted.Remove(target.Target))
			{
				return;
			}

			Fade(target, origin, begin, half, on ? (cut.Contains(target.Target) ? Math.Min(CutOpacity, GhostOpacity) : GhostOpacity) : (cut.Contains(target.Target) ? CutOpacity : 1));
			State(target, AnimationProperty.Ghost, origin, begin).Set(begin, on ? MermaidValue.True : None, null);
		}

		// Undoes what hang, fail and cascade did to the node, and pulses a flowchart node back to its size by the middle
		// of the step.
		void Recover(TargetDraft node, Node origin, int step)
		{
			var begin = begins[step];
			var duration = durations[step];
			var half = Add(begin, Half(duration));
			Clear(node, AnimationProperty.Role, begin);
			Clear(node, AnimationProperty.Badge, begin);
			if (failures.Remove(node.Target, out var failure))
			{
				if (failure.Hung)
				{
					Clear(node, AnimationProperty.Count, begin);
					memory.Remove(node.Target);
				}

				foreach (var link in failure.Cuts)
				{
					Restore(link, origin, begin, half);
				}

				foreach (var link in failure.Links)
				{
					Clear(link, AnimationProperty.Role, begin);
				}
			}

			// A participant's scale grows its whole layer about one centre in FrameAt, and each of its boxes in CSS.
			if (pulsed[step].Contains(node.Target) || node.Elements[0].Element.Kind != AnimationElementKind.Node)
			{
				return;
			}

			var pulse = Merged(node, AnimationProperty.Scale, origin);
			if (pulse.Keys.Count == 0 || pulse.LastKey != begin)
			{
				pulse.Key(begin, MermaidValue.FromNumber(1), null);
			}

			pulse.Key(Add(begin, Quarter(duration)), MermaidValue.FromNumber(PulsePeak), "ease-out");
			pulse.Key(half, MermaidValue.FromNumber(1), "ease-in-out");
		}

		// The cause fails, then a dot runs each hop in turn, and each link and the node it reaches fail as it arrives.
		void Cascade(ActionDraft action, TimeSpan begin, TimeSpan duration)
		{
			var route = action.Targets[0].Route!;
			var share = duration.Ticks / (double)(action.Targets.Count + 1);
			Fail(Targets([route.First])[0], action.Node, begin, Add(begin, Half(duration)), action.State!.Text, cuts: false);
			foreach (var hop in action.Targets)
			{
				var hopBegin = Add(begin, TimeSpan.FromTicks((long)(share * hop.Hop)));
				var arrived = Add(begin, TimeSpan.FromTicks((long)(share * (hop.Hop + 1))));
				builders.Add(TravelBuilder(hop, action.Node, hopBegin, arrived - hopBegin, dot: true));
				var reached = FailureOf(TargetOf(route.Hops[hop.Hop].To));
				foreach (var link in Each(hop))
				{
					State(link, AnimationProperty.Role, action.Node, begin).Set(arrived, RoleValue(AnimationRole.Fail), null);
					reached.Links.Add(link);
				}

				State(Targets([route.Hops[hop.Hop].To])[0], AnimationProperty.Role, action.Node, begin).Set(arrived, RoleValue(AnimationRole.Fail), null);
			}
		}

		// Numbered attempts along the route, each lost but the last with succeeds, the wait after each doubling with
		// backoff. The badge and the links' colours last until the step ends.
		void Retry(ActionDraft action, TimeSpan begin, TimeSpan duration)
		{
			var state = action.State!;
			var route = action.Targets[0].Route!;
			var times = state.Times;
			var units = times + 1.0;
			for (var k = 0; k + 1 < times; k++)
			{
				units += state.Backoff ? JsMath.Pow(2, k) : 1;
			}

			TimeSpan At(double unit) => Add(begin, TimeSpan.FromTicks((long)(duration.Ticks * unit / units)));
			var end = Add(begin, duration);
			var first = Targets([route.First])[0];
			var badge = State(first, AnimationProperty.Badge, action.Node, begin);
			var badgeBefore = badge.ValueAt(begin) ?? None;
			var links = new List<TargetDraft>();
			foreach (var target in action.Targets)
			{
				links.AddRange(Each(target));
			}

			var roles = new List<TrackBuilder>(links.Count);
			foreach (var l in links)
			{
				roles.Add(State(l, AnimationProperty.Role, action.Node, begin));
			}

			var rolesBefore = new List<MermaidValue>(roles.Count);
			foreach (var r in roles)
			{
				rolesBefore.Add(r.ValueAt(begin) ?? None);
			}
			var unit = 0.0;
			for (var k = 0; k < times; k++)
			{
				var last = k + 1 == times;
				var counted = $"{k + 1}/{times}";
				badge.Set(At(unit), BadgeValue(counted, AnimationRole.Warn), null);
				foreach (var hop in action.Targets)
				{
					var hopBegin = At(unit + (hop.Hop / (double)action.Targets.Count));
					var hopEnd = At(unit + ((hop.Hop + 1) / (double)action.Targets.Count));
					builders.Add(TravelBuilder(hop, action.Node, hopBegin, hopEnd - hopBegin, dot: true));
				}

				unit++;
				var arrived = At(unit);
				var role = last && state.Succeeds ? AnimationRole.Ok : AnimationRole.Fail;
				roles.ForEach(r => r.Set(arrived, RoleValue(role), null));
				if (last)
				{
					badge.Set(arrived, BadgeValue(counted, role), null);
					break;
				}

				unit += state.Backoff ? JsMath.Pow(2, k) : 1;
				roles.ForEach(r => r.Set(At(unit), None, null));
			}

			badge.Set(end, badgeBefore, null);
			for (var r = 0; r < roles.Count; r++)
			{
				roles[r].Set(end, rolesBefore[r], null);
			}
		}

		// The machine starts in the route's first state, and each hop's event travels its transition, an equal share of
		// the step before its rest, and moves the ring to the state it reaches.
		void Run(ActionDraft action, TimeSpan begin, TimeSpan duration)
		{
			var route = action.Targets[0].Route!;
			var end = Add(begin, duration);
			var moving = Scale(duration, action.Targets.Count / (action.Targets.Count + RunRest));
			Ring(route.First, action.Node, begin);
			foreach (var hop in action.Targets)
			{
				var (start, length) = Part(begin, moving, hop.Hop, action.Targets.Count);
				var name = Event(route.Hops[hop.Hop]);
				builders.Add(TravelBuilder(hop, action.Node, start, length, dot: name is null, until: end, token: name is null ? null : new AnimationToken(name, null)));
				Ring(route.Hops[hop.Hop].To, action.Node, Add(start, length));
			}
		}

		// The machine is in the transition's first state, and stays there. A transition it has runs its event in fail's
		// colour, which stops short, with the reason as a callout on it. One it lacks draws the reason from state to state.
		void Try(ActionDraft action, int step)
		{
			var begin = begins[step];
			var target = action.Targets[0];
			var hop = target.Route!.Hops[0];
			var reason = action.State!.Text;
			Ring(hop.From, action.Node, begin);
			if (target.Elements[0].Element.Kind is AnimationElementKind.Edge)
			{
				var end = Add(begin, durations[step]);
				var token = new AnimationToken(Event(hop) ?? "", AnimationRole.Fail);
				builders.Add(TravelBuilder(target, action.Node, begin, durations[step], dot: false, until: end, token: token, ends: AnimationTravelEnd.Stall));
				if (reason is not null)
				{
					var callout = State(target, AnimationProperty.Callout, action.Node, begin);
					callout.Set(begin, NoteValue("text", reason, AnimationRole.Fail), null);
					if (step + 1 < steps.Count)
					{
						callout.Key(begins[step + 1], None, null);
					}
				}

				return;
			}

			var refusedElements = new List<AnimationElement>(target.Elements.Count);
			foreach (var e in target.Elements)
			{
				refusedElements.Add(e.Element);
			}

			var refused = new TrackBuilder(target.Target, AnimationProperty.Because, action.Node, refusedElements);
			if (begin > TimeSpan.Zero)
			{
				refused.Key(TimeSpan.Zero, None, null);
			}

			refused.Key(begin, NoteValue("text", reason, AnimationRole.Fail), null);
			if (step + 1 < steps.Count)
			{
				refused.Key(begins[step + 1], None, null);
			}

			builders.Add(refused);
		}

		// Moves the ring to the state at the time: info's ring, which a composite state does not take.
		void Ring(ScopeElement state, Node origin, TimeSpan at)
		{
			var next = Takes(state.Element.Kind, AnimationProperty.Role) && Targets([state]) is [var only] ? only : null;
			if (ring is not null && ring.Target != next?.Target)
			{
				State(ring, AnimationProperty.Role, origin, at).Set(at, None, null);
			}

			if (next is not null && ring?.Target != next.Target)
			{
				State(next, AnimationProperty.Role, origin, at).Set(at, RoleValue(AnimationRole.Info), null);
			}

			ring = next;
		}
	}

	/// <summary>The event of a transition: the hop's <c>|text|</c>, or the label its transitions share, or <c>null</c>.</summary>
	private static string? Event(ScopeHop hop)
	{
		if (hop.Text is { Length: > 0 } text)
		{
			return text;
		}

		var labels = new List<string>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var l in hop.Links)
		{
			var label = l.Label.Trim();
			if (seen.Add(label))
			{
				labels.Add(label);
			}
		}

		return labels is [{ Length: > 0 } shared] ? shared : null;
	}

	/// <summary>
	/// The targets that name one element each of <paramref name="target"/>'s, by its source id, or <c>A--&gt;B</c> for an
	/// edge without one, which also names its parallel edges.
	/// </summary>
	private List<TargetDraft> Each(TargetDraft target) => Targets(target.Elements);

	private static MermaidValue RoleValue(AnimationRole role) => MermaidValue.FromString(RoleNames[(int)role]);

	/// <summary>The point <paramref name="distance"/> out along <paramref name="way"/>, as a translate's value.</summary>
	private static MermaidValue Out((double X, double Y) way, double distance) =>
		Point(Math.Round(way.X * distance, 3) + 0, Math.Round(way.Y * distance, 3) + 0);

	/// <summary>
	/// The end of the leading steps that only <c>show</c> and have no label, which play once before the loop repeats the
	/// steps after them, or zero when no step or every step is one of them. With endings, only the <paramref name="shared"/>
	/// steps can be one of them, and when every step is one, the intro is their end, which an ending whose tracks or marks
	/// give a later step keeps.
	/// </summary>
	private static TimeSpan Intro(List<StepDraft> steps, TimeSpan[] begins, int? shared, TimeSpan total)
	{
		var limit = shared ?? steps.Count;
		var count = 0;
		while (count < limit && steps[count] is { Label: null } leading && leading.Actions is { Count: > 0 } actions && actions.TrueForAll(a => a.Kind == ActionKind.Show))
		{
			count++;
		}

		return count == 0 ? TimeSpan.Zero
			: count < steps.Count ? begins[count]
			: shared is null ? TimeSpan.Zero
			: total;
	}

	/// <summary>
	/// The travel of a <c>travel</c>, <c>stream</c>, <c>draw</c> or <c>erase</c> on one target. The action takes its
	/// speed's share of the step, a ping's half its window of that, and a target of <c>each</c> its share of the rest.
	/// A route's hops run one after another in it, each lit until the step ends: the token becomes what it becomes
	/// halfway along the route, and only the last hop is lost or stalls. A stream with <c>always</c> runs for the whole
	/// cycle.
	/// </summary>
	private static TrackBuilder MessageBuilder(ActionDraft action, TargetDraft target, AnimationToken? token, AnimationToken? becomes, TimeSpan begin, TimeSpan duration, TimeSpan basis, TimeSpan total)
	{
		var message = action.Message;
		var span = message is null ? duration : Min(duration, Scale(basis, message.Speed));
		var (windowStart, windowLength) = message?.Window ?? (0, 1);
		var start = Add(begin, Scale(span, windowStart));
		var length = Scale(span, windowLength);
		(start, length) = Part(start, length, target.Share.Index, target.Share.Count);
		var (hop, hops) = target.Route is { } route ? (target.Hop, route.Hops.Count) : (0, 1);
		(start, length) = Part(start, length, hop, hops);
		var until = Add(begin, duration);
		if (action.Kind == ActionKind.Stream)
		{
			return message!.Always
				? TravelBuilder(target, action.Node, TimeSpan.Zero, total, dot: false, highlight: false, stream: message.Rate)
				: TravelBuilder(target, action.Node, start, length, dot: false, highlight: false, stream: message.Rate);
		}

		if (action.Kind is ActionKind.Draw or ActionKind.Erase)
		{
			return TravelBuilder(target, action.Node, start, length, dot: false, highlight: false, link: action.Kind == ActionKind.Draw ? AnimationLinkChange.Draw : AnimationLinkChange.Erase);
		}

		if (token is null && target.Route?.Text is { } text)
		{
			token = new AnimationToken(text, null);
		}

		// Halfway along the route: the hops before it carry the token, the ones after what it became, and the hop it
		// falls in, on a route of an odd number of hops, both.
		if (becomes is not null && hops > 1)
		{
			if (2 * (hop + 1) <= hops)
			{
				becomes = null;
			}
			else if (2 * hop >= hops)
			{
				(token, becomes) = (becomes, null);
			}
		}

		var ends = hop + 1 == hops ? message?.Ends ?? AnimationTravelEnd.Arrives : AnimationTravelEnd.Arrives;
		return TravelBuilder(target, action.Node, start, length, dot: token is null, until: until, token: token, becomes: becomes, ends: ends);
	}

	/// <summary>The <paramref name="index"/>th of <paramref name="count"/> equal parts of a span, the last to its end.</summary>
	private static (TimeSpan Start, TimeSpan Length) Part(TimeSpan start, TimeSpan length, int index, int count)
	{
		if (count <= 1)
		{
			return (start, length);
		}

		var from = Add(start, TimeSpan.FromTicks(length.Ticks / count * index));
		var to = index + 1 == count ? Add(start, length) : Add(start, TimeSpan.FromTicks(length.Ticks / count * (index + 1)));
		return (from, to - from);
	}

	/// <param name="until">The end of the highlight, when it lasts past the travel.</param>
	private static TrackBuilder TravelBuilder(
		TargetDraft target,
		Node origin,
		TimeSpan begin,
		TimeSpan duration,
		bool dot,
		TimeSpan? until = null,
		bool highlight = true,
		AnimationToken? token = null,
		AnimationToken? becomes = null,
		AnimationTravelEnd ends = AnimationTravelEnd.Arrives,
		AnimationStreamRate? stream = null,
		AnimationLinkChange? link = null)
	{
		var builder = new TrackBuilder(target.Target, AnimationProperty.Travel, origin, Taking(target, AnimationProperty.Travel));
		var span = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
		{
			["begin"] = Time(begin),
			["dur"] = Time(duration),
			["ease"] = MermaidValue.FromString("linear"),
		};
		if (dot)
		{
			span["dot"] = MermaidValue.True;
		}

		if (highlight)
		{
			span["highlight"] = until is { } end && end > Add(begin, duration)
				? MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["until"] = Time(end) })
				: MermaidValue.True;
		}

		if (token is not null)
		{
			span["token"] = TokenValue(token);
		}

		if (becomes is not null)
		{
			span["becomes"] = TokenValue(becomes);
		}

		if (ends != AnimationTravelEnd.Arrives)
		{
			span["ends"] = MermaidValue.FromString(EndNames[(int)ends]);
		}

		if (stream is { } rate)
		{
			span["stream"] = MermaidValue.FromString(RateNames[(int)rate]);
		}

		if (link is { } change)
		{
			span[change == AnimationLinkChange.Draw ? "draw" : "erase"] = MermaidValue.True;
		}

		builder.Travel = MermaidValue.FromEntries(span);
		return builder;
	}

	/// <summary>A token as its text, or as a map of its text, when it has one, and its role.</summary>
	private static MermaidValue TokenValue(AnimationToken token)
	{
		if (token.Role is null && token.Text.Length > 0)
		{
			return MermaidValue.FromString(token.Text);
		}

		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		if (token.Text.Length > 0)
		{
			entries["text"] = MermaidValue.FromString(token.Text);
		}

		if (token.Role is { } role)
		{
			entries["as"] = MermaidValue.FromString(RoleNames[(int)role]);
		}

		return MermaidValue.FromEntries(entries);
	}

	private static TimeSpan Scale(TimeSpan time, double factor) =>
		factor == 1 ? time : TimeSpan.FromTicks((long)Math.Min(Math.Round(time.Ticks * factor), TimeSpan.MaxValue.Ticks));

	private static TimeSpan Min(TimeSpan a, TimeSpan b) => a < b ? a : b;

	private static List<AnimationElement> Taking(TargetDraft target, AnimationProperty property) => Taking(target.Elements, property);

	private static List<AnimationElement> Taking(List<ScopeElement> elements, AnimationProperty property)
	{
		var taking = new List<AnimationElement>();
		foreach (var e in elements)
		{
			if (Takes(e.Element.Kind, property))
			{
				taking.Add(e.Element);
			}
		}

		return taking;
	}

	/// <summary>The mark that ends a step at <paramref name="end"/>, with its label and the ends of its first travel.</summary>
	private Node Mark(StepDraft step, int number, TimeSpan end)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
		{
			["at"] = Time(end),
			["label"] = MermaidValue.FromString(step.Label ?? DefaultLabel(step, number)),
		};
		if (step.Actions.Find(a => a.Kind is ActionKind.Travel or ActionKind.Stream or ActionKind.Draw or ActionKind.Erase or ActionKind.Run or ActionKind.Try or ActionKind.Play) is { } travel)
		{
			var ends = travel.Targets[0].Ends;
			if (ends.From is { } from && ends.To is { } to)
			{
				entries["from"] = MermaidValue.FromString(from);
				entries["to"] = MermaidValue.FromString(to);
			}
		}

		return new Node(MermaidValue.FromEntries(entries), step.Node.Span, step.Node.Path);
	}

	/// <summary>
	/// The label of a step without one: the name of the state a screen's step names, or the text at the end of the first route of its actions, or else the label of the
	/// first target of its first action, and "Step n" for <c>hide</c>, <c>flow</c>, <c>clear</c> and <c>focus: all</c>.
	/// A <c>callout</c>, a <c>group</c> or a <c>because</c> gives its text or label, and a <c>because</c> without one
	/// "cause → effect". An edge or a message without a label, and the route of a <c>cascade</c> or a <c>retry</c>, is
	/// "from → to" with the labels of the ends the target runs between. A <c>run</c> of one transition gives its event, and
	/// a <c>try</c> its reason, and otherwise each gives "from → to" with the labels of its route's first and last states.
	/// </summary>
	private string DefaultLabel(StepDraft step, int number)
	{
		if (step.State is { } state && _screenStates.Count > 0)
		{
			return _screenStates[state].Name;
		}

		if (step.Drill is { } drill)
		{
			return _drills[drill].Level.Title;
		}

		if (WalkLabel(step) is { } walked)
		{
			return walked;
		}

		foreach (var action in step.Actions)
		{
			foreach (var routed in action.Targets)
			{
				if (routed.Route?.Text is { } text)
				{
					return text;
				}
			}
		}

		if (step.Actions.Count == 0 || step.Actions[0] is { Kind: ActionKind.Hide or ActionKind.Flow or ActionKind.Clear } || step.Actions[0].State is { All: true })
		{
			return StepLabel(number);
		}

		if (step.Actions[0] is { Kind: ActionKind.Callout or ActionKind.Group or ActionKind.Because or ActionKind.Note or ActionKind.Sweep or ActionKind.Move } noted && noted.State is { } notedState && notedState.Text is { } note && !string.IsNullOrWhiteSpace(note))
		{
			return note;
		}

		if (step.Actions[0] is { Kind: ActionKind.Highlight } lit && lit.State is { } litState && litState.Text is { } way)
		{
			return way;
		}

		if (step.Actions[0] is { Kind: ActionKind.Because, Targets: [{ Elements: [var cause, var effect] }] })
		{
			return $"{cause.Label} → {effect.Label}";
		}

		if (step.Actions[0] is { Kind: ActionKind.Run or ActionKind.Try } machine && machine.Targets[0].Route is { } route)
		{
			return machine.State?.Text is { } reason && !string.IsNullOrWhiteSpace(reason) ? reason
				: route.Hops.Count == 1 && machine.Kind == ActionKind.Run && Event(route.Hops[0]) is { } name ? name
				: $"{route.First.Label} → {route.Last.Label}";
		}

		var target = step.Actions[0].Targets[0];
		var element = target.Elements[0];
		var ends = target.Ends;
		var label = (element.Label.Length == 0 || step.Actions[0].Kind is ActionKind.Cascade or ActionKind.Retry) && ends.From is { } from && ends.To is { } to
			? $"{NodeLabel(from)} → {NodeLabel(to)}"
			: string.IsNullOrWhiteSpace(element.Label) ? _scope.CaptionOf(element) ?? "" : element.Label;
		return string.IsNullOrWhiteSpace(label) ? StepLabel(number) : label;
	}

	private string NodeLabel(string? id) => id is null ? "" : _scope.LabelOf(id);

	/// <summary>
	/// The expanded tracks that no track of the block replaces. A track of the block replaces an expanded track of the
	/// same property when its target names every element the expanded one names.
	/// </summary>
	private List<GeneratedTrack> Kept(List<GeneratedTrack> generated, IReadOnlyList<Node?> lists)
	{
		var tracks = new List<MermaidValue>();
		var authored = false;
		foreach (var list in lists)
		{
			if (list is { } items)
			{
				authored = true;
				tracks.AddRange(items.Value.Items);
			}
		}

		if (generated.Count == 0 || !authored)
		{
			return generated;
		}

		var own = new List<(AnimationProperty Property, HashSet<AnimationElement> Elements)>();
		foreach (var track in tracks)
		{
			if (track.Kind != MermaidValueKind.Mapping || track["target"] is not { } target || Scalar(target) is not { Length: > 0 } text)
			{
				continue;
			}

			var property = -1;
			foreach (var key in track.Entries.Keys)
			{
				property = Array.IndexOf(PropertyNames, key);
				if (property >= 0)
				{
					break;
				}
			}

			var found = new List<ScopeElement>();
			if (property >= 0 && _scope.Resolve(text, found, out _) is null)
			{
				own.Add(((AnimationProperty)property, [.. Taking(found, (AnimationProperty)property)]));
			}
		}

		var kept = new List<GeneratedTrack>();
		foreach (var g in generated)
		{
			if (!own.Exists(o => o.Property == g.Property && Holds(o.Elements, g.Elements)))
			{
				kept.Add(g);
			}
		}

		return kept;
	}

	/// <summary>Whether <paramref name="all"/> holds every one of <paramref name="elements"/>.</summary>
	private static bool Holds(HashSet<AnimationElement> all, IReadOnlyList<AnimationElement> elements)
	{
		foreach (var element in elements)
		{
			if (!all.Contains(element))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>The values of the nodes of <paramref name="tracks"/>.</summary>
	private static List<MermaidValue> Values(List<GeneratedTrack> tracks)
	{
		var values = new List<MermaidValue>(tracks.Count);
		foreach (var track in tracks)
		{
			values.Add(track.Node.Value);
		}

		return values;
	}

	/// <summary>The values of <paramref name="marks"/> from <paramref name="start"/> up to <paramref name="end"/>, as many of them as there are.</summary>
	private static List<MermaidValue> Values(List<Node> marks, int start, int end)
	{
		var values = new List<MermaidValue>();
		for (var i = Math.Max(0, start); i < Math.Min(end, marks.Count); i++)
		{
			values.Add(marks[i].Value);
		}

		return values;
	}

	private static MermaidValue Dash(double offset) => MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
	{
		["pattern"] = MermaidValue.FromItems([MermaidValue.FromNumber(FlowDash), MermaidValue.FromNumber(FlowGap)]),
		["offset"] = MermaidValue.FromNumber(offset),
	});

	private static MermaidValue Time(TimeSpan time) => MermaidValue.FromString(AnimationGrammar.ExactSeconds(time));

	private static MermaidValue None => MermaidValue.FromString("none");

	private static MermaidValue BadgeValue(string text, AnimationRole? role)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["text"] = MermaidValue.FromString(text) };
		if (role is { } named)
		{
			entries["as"] = MermaidValue.FromString(RoleNames[(int)named]);
		}

		return MermaidValue.FromEntries(entries);
	}

	/// <summary>A callout's or a reason's <c>{ text, as }</c>, or a group's <c>{ label, as }</c>, or its text alone.</summary>
	private static MermaidValue NoteValue(string key, string? text, AnimationRole? role)
	{
		if (role is null && text is { Length: > 0 } plain && plain != "none")
		{
			return MermaidValue.FromString(plain);
		}

		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		if (text is not null)
		{
			entries[key] = MermaidValue.FromString(text);
		}

		if (role is { } named)
		{
			entries["as"] = MermaidValue.FromString(RoleNames[(int)named]);
		}

		return MermaidValue.FromEntries(entries);
	}

	private static MermaidValue CountValue(double value, string unit, AnimationRole? role)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["value"] = MermaidValue.FromNumber(value) };
		if (unit.Length > 0)
		{
			entries["unit"] = MermaidValue.FromString(unit);
		}

		if (role is { } named)
		{
			entries["as"] = MermaidValue.FromString(RoleNames[(int)named]);
		}

		return MermaidValue.FromEntries(entries);
	}

	private static MermaidValue MeterValue(int filled, int slots) =>
		MermaidValue.FromString(filled.ToString(System.Globalization.CultureInfo.InvariantCulture) + "/" + slots.ToString(System.Globalization.CultureInfo.InvariantCulture));

	private static TimeSpan Half(TimeSpan duration) => TimeSpan.FromTicks(duration.Ticks / 2);

	private static TimeSpan Quarter(TimeSpan duration) => TimeSpan.FromTicks(duration.Ticks / 4);

	/// <summary><paramref name="a"/> plus <paramref name="b"/>, or the longest time a <see cref="TimeSpan"/> holds.</summary>
	private static TimeSpan Add(TimeSpan a, TimeSpan b) =>
		a.Ticks > TimeSpan.MaxValue.Ticks - b.Ticks ? TimeSpan.MaxValue : a + b;

	/// <summary>A block's parts that the passes after its options read.</summary>
	private sealed class BlockParts
	{
		public Node? Preset { get; set; }

		public Node? Steps { get; set; }

		public Node? Tracks { get; set; }

		public Node? Marks { get; set; }

		public Node? Endings { get; set; }

		public Node? Highlights { get; set; }

		/// <summary>The preset options that apply: <c>path</c>, <c>only</c> and <c>from</c>.</summary>
		public Dictionary<string, Node> Options { get; } = new(StringComparer.Ordinal);

		/// <summary>The role of what a point lights, its <c>as</c>, or <c>null</c> for the role of the type's pick.</summary>
		public AnimationRole? Role { get; set; }

		/// <summary>Where the block writes <c>as</c>, when <see cref="Role"/> comes from it.</summary>
		public Node? RoleNode { get; set; }

		/// <summary>How many of the first highlights the point or auto wrote, which take the block's <c>as</c>.</summary>
		public int PointHighlights { get; set; }
	}

	private sealed class StepDraft(Node node, TimeSpan? duration, string? label, List<ActionDraft> actions, int? state = null, int? drill = null)
	{
		public Node Node { get; } = node;

		public TimeSpan? Duration { get; } = duration;

		public string? Label { get; } = label;

		public List<ActionDraft> Actions { get; } = actions;

		/// <summary>The index of the state a screen's step names with <c>state</c>, or <c>null</c> when it keeps the state before it.</summary>
		public int? State { get; } = state;

		/// <summary>The index in <see cref="_drills"/> of the level a <c>drill</c> moves to, or <c>null</c>.</summary>
		public int? Drill { get; } = drill;
	}

	/// <summary>
	/// An action of a step, with at least one target, the state a <c>mark</c>, <c>badge</c>, <c>count</c> or <c>fill</c>
	/// sets, and what a <c>travel</c>, <c>ping</c> or <c>stream</c> carries.
	/// </summary>
	private sealed class ActionDraft(ActionKind kind, Node node, List<TargetDraft> targets, StateDraft? state = null, MessageDraft? message = null)
	{
		public ActionKind Kind { get; } = kind;

		public Node Node { get; } = node;

		public List<TargetDraft> Targets { get; } = targets;

		public StateDraft? State { get; } = state;

		public MessageDraft? Message { get; } = message;
	}

	/// <summary>What a message action carries, by its keys.</summary>
	private sealed class MessageDraft
	{
		/// <summary>The token's text and role as written, or <c>null</c>.</summary>
		public AnimationToken? Token { get; set; }

		/// <summary>The name of a token of the block's <c>tokens</c>, whose label the steps carry on, or <c>null</c>.</summary>
		public string? TokenName { get; set; }

		public string? Becomes { get; set; }

		/// <summary>The role of the token, or of what it becomes when it becomes something.</summary>
		public AnimationRole? Role { get; set; }

		public AnimationTravelEnd Ends { get; set; }

		/// <summary>The share of a step the message takes: 2 for slow, 0.5 for fast.</summary>
		public double Speed { get; set; } = 1;

		/// <summary>Whether the targets run one after another, each an equal share of the time.</summary>
		public bool Each { get; set; }

		public AnimationStreamRate? Rate { get; set; }

		/// <summary>Whether a stream runs for the whole animation.</summary>
		public bool Always { get; set; }

		/// <summary>The part of the message's time the action takes: the first half of a ping, or its second.</summary>
		public (double Start, double Length) Window { get; set; } = (0, 1);

		public MessageDraft With(AnimationToken? token, (double, double) window) => new()
		{
			Token = token,
			Role = Role,
			Speed = Speed,
			Each = Each,
			Window = window,
		};
	}

	/// <summary>What a state action sets, by its keys.</summary>
	private sealed class StateDraft
	{
		public AnimationRole? Role { get; set; }

		/// <summary>A <c>mark</c> or a <c>ghost</c> of <c>clear</c>.</summary>
		public bool Clear { get; set; }

		/// <summary>A badge's text, or the reason of a <c>fail</c> or a <c>cascade</c>.</summary>
		public string? Text { get; set; }

		public int? Replicas { get; set; }

		public int Times { get; set; }

		public bool Backoff { get; set; }

		public bool Succeeds { get; set; }

		public double? From { get; set; }

		public double? To { get; set; }

		public string? Unit { get; set; }

		public int? Filled { get; set; }

		public int? Slots { get; set; }

		/// <summary>A <c>focus</c> that also moves the view in.</summary>
		public bool Close { get; set; }

		/// <summary>A <c>focus</c> of <c>all</c>, which lifts every focus.</summary>
		public bool All { get; set; }

		/// <summary>
		/// A <c>focus</c> of the last step that ends with it, its dim faded out by the step's end, as a <c>tour</c>'s does.
		/// </summary>
		public bool EndsWithStep { get; set; }

		/// <summary>The time a <c>sweep</c> moves the playhead to.</summary>
		public double? Date { get; set; }

		/// <summary>The column a <c>move</c> slides its cards to.</summary>
		public ScopeElement? Column { get; set; }
	}

	/// <summary>What the failure actions did to a node, which a <c>recover</c> of it undoes.</summary>
	private sealed class Failure
	{
		/// <summary>Whether a <c>hang</c>'s wait shows as the node's count.</summary>
		public bool Hung { get; set; }

		/// <summary>The links a <c>fail</c> of the node cut.</summary>
		public List<TargetDraft> Cuts { get; } = [];

		/// <summary>The links a <c>cascade</c> marked on its way to the node.</summary>
		public List<TargetDraft> Links { get; } = [];
	}

	/// <summary>The last value the steps gave a target's count and meter, which the next <c>count</c> and <c>fill</c> start from.</summary>
	private sealed class StateMemory
	{
		public double? Count { get; set; }

		public string Unit { get; set; } = "";

		public int? Filled { get; set; }

		public int? Slots { get; set; }

		/// <summary>The value a <c>set</c> left the bar at.</summary>
		public double? Bar { get; set; }
	}

	/// <summary>
	/// A target, as written or as the ids that name the same elements, with the elements it names that its action
	/// applies to, at least one. A hop of a route has the route and its place in it, and is a reply when it runs its
	/// links backwards.
	/// </summary>
	private sealed class TargetDraft(string target, List<ScopeElement> elements, ScopeRoute? route = null, int hop = 0, bool reply = false)
	{
		public string Target { get; } = target;

		public List<ScopeElement> Elements { get; } = elements;

		public ScopeRoute? Route { get; } = route;

		public int Hop { get; } = hop;

		public bool Reply { get; } = reply;

		/// <summary>The target's place among the ones that run one after another, and their number.</summary>
		public TargetShare Share { get; init; } = new(0, 1);

		/// <summary>The source ids of the ends the target runs from and to: a route's first and last, or its element's in the target's direction.</summary>
		public (string? From, string? To) Ends => Route is { } route
			? (route.First.SourceId, route.Last.SourceId)
			: Reply ? (Elements[0].To, Elements[0].From) : (Elements[0].From, Elements[0].To);

		/// <summary>The target with <paramref name="elements"/> in place of its own.</summary>
		public TargetDraft Of(List<ScopeElement> elements) => new(Target, elements, Route, Hop, Reply) { Share = Share };
	}

	/// <summary>A target's place among the ones that run one after another, and their number.</summary>
	private readonly struct TargetShare(int index, int count)
	{
		public int Index { get; } = index;

		public int Count { get; } = count;
	}

	/// <summary>The nodes a preset's <c>path</c> names and the hops between them.</summary>
	private sealed class PathDraft(List<ScopeElement> nodes, List<ScopeHop> hops)
	{
		public List<ScopeElement> Nodes { get; } = nodes;

		public List<ScopeHop> Hops { get; } = hops;
	}

	/// <summary>A track a preset or steps expand to, at the place of the action it came from.</summary>
	private sealed class GeneratedTrack(Node node, AnimationProperty property, IReadOnlyList<AnimationElement> elements)
	{
		public Node Node { get; } = node;

		public AnimationProperty Property { get; } = property;

		public IReadOnlyList<AnimationElement> Elements { get; } = elements;
	}

	/// <summary>
	/// The tracks and marks of a preset or steps, and the end of its intro, or zero. <see cref="Shared"/> counts the marks
	/// of the steps every ending shares, which come before the ending's own, and <see cref="End"/> is the end of the last step.
	/// </summary>
	private sealed class Expansion(List<GeneratedTrack> tracks, List<Node> marks, TimeSpan intro, int shared = 0, TimeSpan end = default)
	{
		public List<GeneratedTrack> Tracks { get; } = tracks;

		public List<Node> Marks { get; } = marks;

		public TimeSpan Intro { get; } = intro;

		public int Shared { get; } = shared;

		public TimeSpan End { get; } = end;
	}

	/// <summary>A track's keys in time order, or its travel.</summary>
	private sealed class TrackBuilder(string target, AnimationProperty property, Node origin, IReadOnlyList<AnimationElement> elements)
	{
		private readonly List<TimeSpan> _times = [];

		public AnimationProperty Property => property;

		/// <summary>The target as a value, such as the list of a group's nodes, in place of the target's text.</summary>
		public MermaidValue? TargetValue { get; set; }

		public List<MermaidValue> Keys { get; } = [];

		public MermaidValue? Travel { get; set; }

		/// <summary>The time of the latest key.</summary>
		public TimeSpan LastKey => _times.Count > 0 ? _times[^1] : TimeSpan.Zero;

		/// <summary>The value of the latest key at or before <paramref name="at"/>, or <c>null</c>.</summary>
		public MermaidValue? ValueAt(TimeSpan at)
		{
			for (var i = _times.Count - 1; i >= 0; i--)
			{
				if (_times[i] <= at)
				{
					return Keys[i]["value"];
				}
			}

			return null;
		}

		/// <summary>A key at <paramref name="at"/>, which replaces the keys at the same time.</summary>
		public void Set(TimeSpan at, MermaidValue value, string? ease)
		{
			for (var i = _times.Count - 1; i >= 0; i--)
			{
				if (_times[i] == at)
				{
					_times.RemoveAt(i);
					Keys.RemoveAt(i);
				}
			}

			Key(at, value, ease);
		}

		/// <summary>A key at <paramref name="at"/>, after the keys at or before it.</summary>
		public void Key(TimeSpan at, MermaidValue value, string? ease)
		{
			var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
			{
				["at"] = Time(at),
				["value"] = value,
			};
			if (ease is not null)
			{
				entries["ease"] = MermaidValue.FromString(ease);
			}

			var index = _times.Count;
			while (index > 0 && _times[index - 1] > at)
			{
				index--;
			}

			_times.Insert(index, at);
			Keys.Insert(index, MermaidValue.FromEntries(entries));
		}

		public GeneratedTrack? ToTrack()
		{
			if (Travel is null && Keys.Count == 0)
			{
				return null;
			}

			var track = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
			{
				["target"] = TargetValue ?? MermaidValue.FromString(target),
				[PropertyNames[(int)property]] = Travel ?? MermaidValue.FromItems(Keys),
			});
			return new GeneratedTrack(new Node(track, origin.Span, origin.Path), property, elements);
		}
	}
}
