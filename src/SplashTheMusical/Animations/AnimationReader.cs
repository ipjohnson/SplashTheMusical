using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Animations;

/// <summary>
/// Reads the front matter's <c>animation</c> value into a <see cref="DiagramAnimation"/>: it expands a preset or steps
/// into tracks and marks, checks the block, resolves each target to the diagram's elements and each reference to an
/// absolute time, refuses cycles, and makes the marks steps. Each problem drops only the part it is in, and a reference
/// to a dropped part is dropped without a second problem.
/// </summary>
internal sealed partial class AnimationReader
{
	private const string PropertyList = "opacity, translate, scale, fill, stroke, stroke-width, dash, travel, role, badge, count, meter, focus, callout, group, because, cut, ghost, replicas, note, sweep, move or value";
	private const string RoleForms = "write ok, fail, warn or info";
	private const string TimeForms = "write a time such as 0.5s or 500ms, or a track's begin or end such as intro.end + 0.2s";
	private const string EaseForms = "write linear, ease, ease-in, ease-out, ease-in-out or cubic-bezier(x1, y1, x2, y2) with x1 and x2 from 0 to 1";

	/// <summary>The width of a travel's highlight that gives none.</summary>
	internal const double HighlightWidth = 4;

	/// <summary>The opacity of a travel's highlight that gives none.</summary>
	internal const double HighlightOpacity = 0.6;

	private static readonly string[] BlockKeys = BuildBlockKeys();
	private static string[] BuildBlockKeys() => ["preset", "path", "only", "from", "reveal", "as", "then", "pointer", "pace", "stepDuration", "loop", "hold", "intro", "duration", "tokens", "steps", "tracks", "marks", "endings", "highlights"];
	private static readonly string[] PropertyNames = BuildPropertyNames();

	private static string[] BuildPropertyNames() =>
	[
		"opacity", "translate", "scale", "fill", "stroke", "stroke-width", "dash", "travel", "role", "badge", "count", "meter",
		"focus", "callout", "group", "because", "cut", "ghost", "replicas", "note", "sweep", "move", "value", "text", "caret",
	];
	private static readonly string[] RoleNames = BuildRoleNames();
	private static string[] BuildRoleNames() => ["ok", "fail", "warn", "info"];
	private static readonly string[] BadgeKeys = BuildBadgeKeys();
	private static string[] BuildBadgeKeys() => ["text", "as"];
	private static readonly string[] GroupKeys = BuildGroupKeys();
	private static string[] BuildGroupKeys() => ["label", "as"];
	private static readonly string[] FocusValues = BuildFocusValues();
	private static string[] BuildFocusValues() => ["on", "close", "none"];
	private static readonly string[] CountKeys = BuildCountKeys();
	private static string[] BuildCountKeys() => ["value", "unit", "as"];
	private static readonly string[] TrackKeys = ["id", "target", .. PropertyNames];
	private static readonly string[] KeyframeKeys = BuildKeyframeKeys();
	private static string[] BuildKeyframeKeys() => ["at", "value", "ease"];
	private static readonly string[] TravelKeys = BuildTravelKeys();
	private static string[] BuildTravelKeys() => ["begin", "dur", "ease", "dot", "highlight", "token", "becomes", "ends", "stream", "draw", "erase"];
	private static readonly string[] EndNames = BuildEndNames();
	private static string[] BuildEndNames() => ["arrives", "lost", "stall"];
	private static readonly string[] RateNames = BuildRateNames();
	private static string[] BuildRateNames() => ["trickle", "steady", "busy"];
	private static readonly string[] DotKeys = BuildDotKeys();
	private static string[] BuildDotKeys() => ["r", "fill"];
	private static readonly string[] HighlightKeys = BuildHighlightKeys();
	private static string[] BuildHighlightKeys() => ["width", "opacity", "until"];
	private static readonly string[] DashKeys = BuildDashKeys();
	private static string[] BuildDashKeys() => ["pattern", "offset"];
	private static readonly string[] MarkKeys = BuildMarkKeys();
	private static string[] BuildMarkKeys() => ["at", "label", "from", "to"];
	private static readonly string[] EndingKeys = BuildEndingKeys();
	private static string[] BuildEndingKeys() => ["name", "as", "steps", "tracks", "marks"];
	internal static readonly string[] Presets = BuildPresets();
	private static string[] BuildPresets() => ["walk", "build", "tour", "point", "flow", "auto"];
	private const string PresetList = "walk, build, tour, point, flow or auto";
	private static readonly string[] EaseNames = BuildEaseNames();
	private static string[] BuildEaseNames() => ["linear", "ease", "ease-in", "ease-out", "ease-in-out"];

	private readonly YamlSpans? _spans;

	// The scope the targets are found in: the diagram's, or on a screen with several states the scope of the state the
	// step being read is in, which is the default state's outside a step.
	private AnimationScope _scope;

	/// <summary>The states of a screen with several, the default first, or none.</summary>
	private readonly IReadOnlyList<ScreenState> _screenStates;
	private readonly DiagramOrder? _order;
	private readonly ResourceLimits _limits;
	private readonly Checkpoint _checkpoint;
	private readonly List<AnimationProblem> _problems = [];
	private readonly List<TrackDraft> _tracks = [];
	private readonly List<MarkDraft> _marks = [];
	private readonly Dictionary<string, TrackDraft> _ids = new(StringComparer.Ordinal);
	private readonly Dictionary<string, List<TrackDraft>> _byTarget = new(StringComparer.Ordinal);

	/// <summary>The block's <c>tokens</c>, by name, which a step's <c>token</c> names.</summary>
	private readonly Dictionary<string, AnimationToken> _tokens = new(StringComparer.Ordinal);
	private bool _loop = true;

	/// <summary>Whether the preset is the one <c>auto</c> picked.</summary>
	private bool _isAuto;

	/// <summary>How many of the tracks, from the first, <see cref="_isAuto"/> gave.</summary>
	private int _unasked;
	private TimeSpan? _duration;
	private TimeSpan? _stepDuration;
	private TimeSpan? _hold;
	private TimeSpan? _intro;
	private Node? _introNode;

	/// <summary>The end of the leading steps of a basic form that play once, which <see cref="Build"/> uses when the block gives no <c>intro</c>.</summary>
	private TimeSpan _expandedIntro;

	/// <summary>The end of the steps the endings share, the latest of the block's marks or of the shared steps' marks.</summary>
	private TimeSpan _sharedEnd;

	/// <summary>The tracks and the keyframes and marks the endings read before this reader's ending, held to the limits with its own.</summary>
	private (long Tracks, long Keyframes) _used;

	/// <summary><see cref="_used"/> with this reader's ending.</summary>
	private (long Tracks, long Keyframes) _counted;

	/// <summary>Whether a limit made the block still, so the endings after it are not read.</summary>
	private bool _exceeded;

	private AnimationReader(YamlSpans? spans, AnimationScope scope, DiagramOrder? order, ResourceLimits limits, Checkpoint checkpoint)
	{
		_spans = spans;
		_screenStates = scope.States;
		_scope = _screenStates.Count > 0 ? _screenStates[0].Scope : scope;
		_order = order;
		_limits = limits;
		_checkpoint = checkpoint;
	}

	/// <summary>
	/// The animation <paramref name="value"/> gives the diagram <paramref name="scope"/> holds. <paramref name="span"/>
	/// and <paramref name="spans"/> place the problems in the source, and are empty when the value has no source.
	/// <paramref name="order"/> gives the diagram's natural order and its <c>auto</c>, and is <c>null</c> for a type that
	/// has none.
	/// </summary>
	/// <exception cref="OperationCanceledException">The checkpoint's token is cancelled.</exception>
	/// <exception cref="MermaidResourceLimitException">The checkpoint's deadline passes.</exception>
	public static DiagramAnimation Read(
		MermaidValue value,
		YamlSpan span,
		YamlSpans? spans,
		AnimationScope scope,
		DiagramOrder? order,
		ResourceLimits limits,
		Checkpoint checkpoint = default)
	{
		ArgumentNullException.ThrowIfNull(value);
		return new AnimationReader(spans, scope, order, limits, checkpoint).ReadBlock(new Node(Alias(value), span, ""));
	}

	/// <summary>
	/// The block of tracks and marks a preset, steps or highlights in <paramref name="value"/> expand to, with the block's own tracks
	/// after them and its own marks in place of theirs, or <c>null</c> when the block has no preset, no steps and no highlights.
	/// <see cref="Read"/> of the result gives the tracks and steps <see cref="Read"/> of <paramref name="value"/> gives.
	/// </summary>
	public static MermaidValue? Expand(
		MermaidValue value,
		AnimationScope scope,
		DiagramOrder? order,
		ResourceLimits limits,
		Checkpoint checkpoint = default)
	{
		ArgumentNullException.ThrowIfNull(value);
		return new AnimationReader(null, scope, order, limits, checkpoint).ExpandBlock(new Node(Alias(value), default, ""));
	}

	/// <summary><c>animation: true</c> is <c>animation: auto</c>.</summary>
	private static MermaidValue Alias(MermaidValue value) =>
		value is { Kind: MermaidValueKind.Boolean, Boolean: true } ? MermaidValue.FromString("auto") : value;

	private DiagramAnimation ReadBlock(Node root)
	{
		switch (root.Value.Kind)
		{
			case MermaidValueKind.Mapping:
				break;
			case MermaidValueKind.String when root.Value.String is "auto" or "point" && PointHighlights(root) is { } picked:
				_hold ??= TimeSpan.Zero;
				return ReadExpanded(root, Highlight(null, picked, new BlockParts()), null, null, null);
			case MermaidValueKind.String when Presets.Contains(root.Value.String):
				return ReadExpanded(root, ExpandPreset(root, root.Value.String, null), null, null, null);
			case MermaidValueKind.String:
				Report(
					AnimationProblemCode.InvalidValue,
					root,
					$"'{root.Value.String}' is not a preset: write {PresetList}, or a map with tracks",
					Suggestions.Closest(root.Value.String, Presets));
				return Build();
			default:
				Report(AnimationProblemCode.InvalidValue, root, $"the animation block is a {Kind(root.Value)}: write a preset such as auto, or a map with tracks");
				return Build();
		}

		if (ExceedsCounts(root) is { } exceeded)
		{
			return exceeded;
		}

		var parts = ReadOptions(root);
		var endings = parts.Endings is { } list ? ReadEndingList(list, parts.Marks is not null) : [];
		return endings.Count == 0
			? ReadExpanded(root, ExpandBasic(parts, null), parts.Tracks, parts.Marks, null)
			: ReadEndings(root, parts, endings);
	}

	/// <summary>
	/// Reads each ending as a whole animation, as <see cref="ReadExpanded"/> reads it with the ending, each by a reader of
	/// its own with the block's options. The first ending's is the block's animation, and a problem the endings share, in
	/// the shared steps or the block's tracks, is reported once.
	/// </summary>
	private DiagramAnimation ReadEndings(Node root, BlockParts parts, List<EndingDraft> drafts)
	{
		var endings = new List<AnimationEnding>(drafts.Count);
		var problems = new List<AnimationProblem>();
		var reported = new HashSet<(AnimationProblemCode, string?, int, int, int)>();
		DiagramAnimation? first = null;
		var reader = this;
		foreach (var draft in drafts)
		{
			_checkpoint.Check();
			if (first is not null)
			{
				reader = Fork(reader);
			}

			var animation = reader.ReadExpanded(root, reader.ExpandBasic(parts, draft), parts.Tracks, parts.Marks, draft);
			if (reader._exceeded)
			{
				return animation;
			}

			foreach (var problem in animation.Problems)
			{
				if (reported.Add((problem.Code, problem.Path, problem.Line, problem.Column, problem.Length)))
				{
					problems.Add(problem);
				}
			}

			first ??= animation;
			var unreported = animation with { Problems = [] };
			endings.Add(new AnimationEnding
			{
				Name = draft.Name,
				Role = draft.Role,
				Begin = reader._sharedEnd,
				Animation = unreported,
			});
		}

		return first! with { Endings = endings, Problems = [.. ByPosition(problems)] };
	}

	/// <summary>A reader of the next ending, with the block's options and tokens and the tracks and keyframes the endings so far read.</summary>
	private AnimationReader Fork(AnimationReader previous)
	{
		var fork = new AnimationReader(_spans, _scope, _order, _limits, _checkpoint)
		{
			_loop = _loop,
			_duration = _duration,
			_stepDuration = _stepDuration,
			_hold = _hold,
			_intro = _intro,
			_introNode = _introNode,
			_used = previous._counted,
		};
		foreach (var (name, token) in _tokens)
		{
			fork._tokens[name] = token;
		}

		return fork;
	}

	/// <summary>
	/// The endings of <c>endings</c>, each with a name no ending before it has. An ending with a problem in its name or
	/// without steps, tracks or marks is reported and left out. With <paramref name="blockMarks"/>, the steps of every
	/// ending are reported and dropped, and the ending with them when it has no tracks and no marks.
	/// </summary>
	private List<EndingDraft> ReadEndingList(Node list, bool blockMarks)
	{
		var endings = new List<EndingDraft>();
		var names = new HashSet<string>(StringComparer.Ordinal);
		for (var i = 0; i < list.Value.Items.Count; i++)
		{
			_checkpoint.Check();
			var item = Item(list, i);
			if (item.Value.Kind != MermaidValueKind.Mapping)
			{
				Report(AnimationProblemCode.InvalidValue, item, $"an ending is a map with a name and its steps, such as - name: Happy path, not a {Kind(item.Value)}");
				continue;
			}

			string? name = null;
			var named = false;
			Node nameNode = default;
			AnimationRole? role = null;
			Node? steps = null;
			Node? tracks = null;
			Node? marks = null;
			foreach (var (key, node) in Entries(item))
			{
				switch (key)
				{
					case "name":
						named = true;
						if (Scalar(node.Value) is { } text && !string.IsNullOrWhiteSpace(text))
						{
							(name, nameNode) = (text, node);
						}
						else
						{
							Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a name: write what the ending shows as text, such as Happy path");
						}

						break;
					case "as":
						role = ReadRole(node, "an ending");
						break;
					case "steps":
						steps = ListOf(node, "write steps: and a list of the steps after the shared ones");
						break;
					case "tracks":
						tracks = ListOf(node, "write tracks: and a list of tracks, each with a target and one property");
						break;
					case "marks":
						marks = ListOf(node, "write marks: and a list of marks, each with an at");
						break;
					default:
						Report(
							AnimationProblemCode.InvalidValue,
							node,
							$"'{key}' is not a key of an ending: write name, as, steps, tracks and marks",
							Suggestions.Closest(key, EndingKeys),
							onKey: true);
						break;
				}
			}

			if (name is null)
			{
				if (!named)
				{
					Report(AnimationProblemCode.InvalidValue, item, "the ending has no name: write name: and what the ending shows, such as Happy path");
				}

				continue;
			}

			if (!names.Add(name))
			{
				Report(AnimationProblemCode.InvalidValue, nameNode, $"two endings are named '{name}': give each its own name");
				continue;
			}

			if (steps is null && tracks is null && marks is null)
			{
				Report(AnimationProblemCode.InvalidValue, item, $"the ending '{name}' has no steps: write steps: and the steps after the shared ones");
				continue;
			}

			// The block's marks replace the shared steps' marks, so the ending's steps, which begin where the shared
			// steps end, would play before the block's marks end, whatever marks the ending gives them.
			if (blockMarks && steps is { } placed)
			{
				Report(
					AnimationProblemCode.InvalidValue,
					placed,
					$"the block has marks, so the steps of the ending '{name}' have no place after them: write the shared beginning as steps without marks, or give the ending its tracks and marks",
					onKey: true);
				steps = null;
				if (tracks is null && marks is null)
				{
					continue;
				}
			}

			endings.Add(new EndingDraft(name, role, steps, tracks, marks));
		}

		return endings;
	}

	/// <summary><paramref name="node"/> when it is a list, or <c>null</c> with <paramref name="message"/>.</summary>
	private Node? ListOf(Node node, string message)
	{
		if (node.Value.Kind == MermaidValueKind.Sequence)
		{
			return node;
		}

		Report(AnimationProblemCode.InvalidValue, node, message);
		return null;
	}

	/// <summary>The options of a block that is a map, and its parts the other passes read.</summary>
	private BlockParts ReadOptions(Node root)
	{
		var parts = new BlockParts();
		foreach (var (key, node) in Entries(root))
		{
			switch (key)
			{
				case "loop":
					if (node.Value.Kind == MermaidValueKind.Boolean)
					{
						_loop = node.Value.Boolean;
					}
					else
					{
						Report(AnimationProblemCode.InvalidValue, node, "write loop: true or loop: false");
					}

					break;
				case "duration":
					_duration = ReadDuration(node);
					break;
				case "stepDuration":
					_stepDuration = ReadDuration(node);
					break;
				case "hold":
					_hold = ReadDuration(node);
					break;
				case "intro":
					_intro = ReadDuration(node);
					_introNode = _intro is null ? null : node;
					break;
				case "tracks":
					if (node.Value.Kind == MermaidValueKind.Sequence)
					{
						parts.Tracks = node;
					}
					else
					{
						Report(AnimationProblemCode.InvalidValue, node, "write tracks: and a list of tracks, each with a target and one property");
					}

					break;
				case "marks":
					if (node.Value.Kind == MermaidValueKind.Sequence)
					{
						parts.Marks = node;
					}
					else
					{
						Report(AnimationProblemCode.InvalidValue, node, "write marks: and a list of marks, each with an at");
					}

					break;
				case "path":
				case "only":
				case "from":
				case "then":
				case "pointer":
				case "pace":
					if (CheckPresetOption(root, key, node))
					{
						parts.Options[key] = node;
					}

					break;
				case "reveal":
					if (CheckPresetOption(root, key, node))
					{
						if (node.Value.Kind == MermaidValueKind.Boolean)
						{
							parts.Options[key] = node;
						}
						else
						{
							Report(AnimationProblemCode.InvalidValue, node, "write reveal: true or reveal: false");
						}
					}

					break;
				case "as":
					if (CheckPresetOption(root, key, node))
					{
						parts.Role = ReadRole(node, "the preset point");
						parts.RoleNode = node;
					}

					break;
				case "preset":
					parts.Preset = node;
					break;
				case "tokens":
					if (node.Value.Kind != MermaidValueKind.Mapping)
					{
						Report(AnimationProblemCode.InvalidValue, node, "write tokens: and a map of names to texts, such as { order: \"order #42\" }");
					}
					else
					{
						foreach (var (name, value) in Entries(node))
						{
							if (ReadToken(value, "token") is { } token)
							{
								_tokens[name] = token;
							}
						}
					}

					break;
				case "steps":
					parts.Steps = node;
					break;
				case "endings":
					parts.Endings = ListOf(node, "write endings: and a list of endings, each with a name and the steps after the shared ones");
					break;
				case "highlights":
					parts.Highlights = ListOf(node, "write highlights: and a list of highlights, each node, path or flow and a target, such as flow: A -> B");
					break;
				default:
					Report(
						AnimationProblemCode.InvalidValue,
						node,
						$"'{key}' is not an option of the animation block: write one of {string.Join(", ", BlockKeys)}",
						Suggestions.Closest(key, BlockKeys),
						onKey: true);
					break;
			}
		}

		if (parts.Preset is not null && parts.Steps.HasValue)
		{
			Report(
				AnimationProblemCode.InvalidValue,
				parts.Steps.Value,
				"a block has a preset or steps, not both: remove steps, or remove the preset and its options",
				onKey: true);
			parts.Steps = null;
		}

		if (parts.Preset is not null && parts.Endings.HasValue)
		{
			Report(
				AnimationProblemCode.InvalidValue,
				parts.Endings.Value,
				"a block has a preset or endings, not both: write the shared beginning as steps, or remove endings",
				onKey: true);
			parts.Endings = null;
		}

		// A point, or an auto that is a point, such as a journey's, joins the block's highlights.
		if (parts.Preset is { } auto && auto.Value is { Kind: MermaidValueKind.String, String: "auto" or "point" } && PointHighlights(auto, parts) is { } picked)
		{
			parts.PointHighlights = picked.Value.Items.Count;
			if (parts.Highlights is { } own)
			{
				var joined = own with { Value = MermaidValue.FromItems([.. picked.Value.Items, .. own.Value.Items]) };
				parts.Highlights = joined;
			}
			else
			{
				parts.Highlights = picked;
			}

			parts.Preset = null;
		}

		// Highlights alone loop without a pause, because no step has a final state to hold.
		if (parts is { Highlights: not null, Preset: null, Steps: null, Endings: null, Marks: null })
		{
			_hold ??= TimeSpan.Zero;
		}

		return parts;
	}

	/// <summary>
	/// Reads the tracks a preset or steps expand to, if any, then the block's own <paramref name="tracks"/>, and makes
	/// steps of the block's own <paramref name="marks"/>, or of the expansion's when the block has none. With
	/// <paramref name="ending"/>, the steps are the shared ones followed by the ending's, its tracks follow the block's,
	/// and its marks, or else the marks of its steps, follow the block's marks, or else the marks of the shared steps.
	/// </summary>
	private DiagramAnimation ReadExpanded(Node root, Expansion? expansion, Node? tracks, Node? marks, EndingDraft? ending)
	{
		Node?[] own = [tracks, ending is null ? null : ending.Tracks];
		var generated = expansion is null ? new List<GeneratedTrack>() : Kept(expansion.Tracks, own);
		if ((expansion is not null || ending is not null) && ExceedsExpanded(root, generated, expansion, own, marks, ending) is { } exceeded)
		{
			return exceeded;
		}

		foreach (var track in generated)
		{
			_checkpoint.Check();
			ReadTrack(track.Node);
		}

		_unasked = _isAuto ? _tracks.Count : 0;
		foreach (var list in own)
		{
			if (list is { } trackList)
			{
				ReadTracks(trackList);
			}
		}

		ResolveTimes();
		ResolveHighlights();
		var shared = ending is null ? expansion?.Marks.Count ?? 0 : expansion?.Shared ?? 0;
		if (marks is { } markList)
		{
			ReadMarks(markList);
		}
		else if (expansion is not null)
		{
			ReadMarks(expansion.Marks, 0, shared);
			_expandedIntro = expansion.Intro;
		}

		if (ending is not null)
		{
			_sharedEnd = TimeSpan.Zero;
			for (var i = 0; i < _marks.Count; i++)
			{
				if (i == 0 || _marks[i].At > _sharedEnd)
				{
					_sharedEnd = _marks[i].At;
				}
			}

			if (ending.Marks is { } endingMarks)
			{
				ReadMarks(endingMarks);
			}
			else if (expansion is not null)
			{
				ReadMarks(expansion.Marks, shared, expansion.Marks.Count);
			}
		}

		TrimOverlaps();
		return Build(root);
	}

	private void ReadMarks(Node list)
	{
		for (var i = 0; i < list.Value.Items.Count; i++)
		{
			_checkpoint.Check();
			ReadMark(Item(list, i));
		}
	}

	/// <summary>Reads the marks of <paramref name="marks"/> from <paramref name="start"/> up to <paramref name="end"/>, as many of them as there are.</summary>
	private void ReadMarks(List<Node> marks, int start, int end)
	{
		for (var i = Math.Max(0, start); i < Math.Min(end, marks.Count); i++)
		{
			_checkpoint.Check();
			ReadMark(marks[i]);
		}
	}

	/// <summary>The still block of a block past <see cref="ResourceLimits.MaxAnimationTracks"/> or <see cref="ResourceLimits.MaxAnimationKeyframes"/>, or <c>null</c>.</summary>
	private DiagramAnimation? ExceedsCounts(Node root)
	{
		var keyframes = 0L;
		if (Entry(root, "tracks") is { } tracks && tracks.Value is { Kind: MermaidValueKind.Sequence })
		{
			if (tracks.Value.Items.Count > _limits.MaxAnimationTracks)
			{
				return Exceeded(
					tracks,
					$"the block has {tracks.Value.Items.Count} tracks, more than ResourceLimits.MaxAnimationTracks, {_limits.MaxAnimationTracks}: animate fewer elements, or raise the limit");
			}

			keyframes += Keyframes(tracks.Value.Items);
		}

		if (Entry(root, "marks") is { } marks && marks.Value is { Kind: MermaidValueKind.Sequence })
		{
			keyframes += marks.Value.Items.Count;
		}

		// An ending's own tracks and marks, which are read once per ending as the block's are.
		if (Entry(root, "endings") is { } endings && endings.Value is { Kind: MermaidValueKind.Sequence })
		{
			var count = (long)(Entry(root, "tracks") is { } shared && shared.Value is { Kind: MermaidValueKind.Sequence } ? shared.Value.Items.Count : 0);
			foreach (var ending in endings.Value.Items)
			{
				if (ending.Kind != MermaidValueKind.Mapping)
				{
					continue;
				}

				if (ending["tracks"] is { Kind: MermaidValueKind.Sequence } own)
				{
					count += own.Items.Count;
					keyframes += Keyframes(own.Items);
				}

				if (ending["marks"] is { Kind: MermaidValueKind.Sequence } endingMarks)
				{
					keyframes += endingMarks.Items.Count;
				}
			}

			if (count > _limits.MaxAnimationTracks)
			{
				return Exceeded(
					endings,
					$"the block and its endings have {count} tracks, more than ResourceLimits.MaxAnimationTracks, {_limits.MaxAnimationTracks}: animate fewer elements, or raise the limit");
			}
		}

		return keyframes > _limits.MaxAnimationKeyframes
			? Exceeded(
				root,
				$"the block has {keyframes} keyframes and marks, more than ResourceLimits.MaxAnimationKeyframes, {_limits.MaxAnimationKeyframes}: use fewer keyframes, or raise the limit")
			: null;
	}

	/// <summary>The keyframes of <paramref name="tracks"/>: the items of each list a track holds.</summary>
	private static long Keyframes(IEnumerable<MermaidValue> tracks)
	{
		var keyframes = 0L;
		foreach (var track in tracks)
		{
			if (track.Kind != MermaidValueKind.Mapping)
			{
				continue;
			}

			foreach (var (_, value) in track.Entries)
			{
				if (value.Kind == MermaidValueKind.Sequence)
				{
					keyframes += value.Items.Count;
				}
			}
		}

		return keyframes;
	}

	/// <summary>
	/// The still block of an expansion that, with the block's own tracks and marks, is past a limit, or <c>null</c>. The
	/// endings are held to the limits together: each adds its tracks, keyframes and marks to those of the endings before it.
	/// </summary>
	private DiagramAnimation? ExceedsExpanded(Node root, List<GeneratedTrack> generated, Expansion? expansion, Node?[] own, Node? marks, EndingDraft? ending)
	{
		var authored = new List<MermaidValue>();
		foreach (var list in own)
		{
			if (list is { } items)
			{
				authored.AddRange(items.Value.Items);
			}
		}

		var what = ending is null ? "the block expands" : "the block's endings expand";
		var count = _used.Tracks + generated.Count + authored.Count;
		if (count > _limits.MaxAnimationTracks)
		{
			return Exceeded(
				root,
				$"{what} to {count} tracks, more than ResourceLimits.MaxAnimationTracks, {_limits.MaxAnimationTracks}: animate fewer elements with only or path, or raise the limit");
		}

		var expanded = expansion?.Marks.Count ?? 0;
		var shared = ending is null ? expanded : expansion?.Shared ?? 0;
		var markCount = (marks?.Value.Items.Count ?? shared) + (ending is null ? 0 : ending.Marks?.Value.Items.Count ?? expanded - shared);
		var generatedTracks = new List<MermaidValue>(generated.Count);
		foreach (var track in generated)
		{
			generatedTracks.Add(track.Node.Value);
		}

		var keyframes = _used.Keyframes + Keyframes(generatedTracks) + Keyframes(authored) + markCount;
		_counted = (count, keyframes);
		return keyframes > _limits.MaxAnimationKeyframes
			? Exceeded(
				root,
				$"{what} to {keyframes} keyframes and marks, more than ResourceLimits.MaxAnimationKeyframes, {_limits.MaxAnimationKeyframes}: animate fewer elements with only or path, or raise the limit")
			: null;
	}

	private DiagramAnimation Exceeded(Node at, string message)
	{
		_exceeded = true;
		_problems.Clear();
		Report(AnimationProblemCode.LimitExceeded, at, message);
		return new DiagramAnimation
		{
			Loop = _loop,
			Hold = Hold,
			Steps = [new AnimationStep(TimeSpan.Zero, TimeSpan.Zero, StepLabel(1), null, null)],
			Problems = [.. _problems],
		};
	}

	private TimeSpan Hold => _hold ?? _stepDuration ?? TimeSpan.FromSeconds(1);

	/// <summary>
	/// Whether a preset option applies. Warns of one the block has no preset for, the preset does not take, or the
	/// diagram's type does not take. <c>as</c> applies only to a point, and <c>from</c> not to one. The option of a type
	/// without a natural order is dropped without a warning, because its preset has one.
	/// </summary>
	private bool CheckPresetOption(Node root, string key, Node node)
	{
		string message;
		var preset = Entry(root, "preset");
		if (preset is null)
		{
			message = key == "as"
				? "'as' applies only to the preset point: write preset: point, or remove as"
				: $"'{key}' applies only to a preset: write preset: and {PresetList}, or remove {key}";
		}
		else if (!_scope.Animated || _order is null)
		{
			return false;
		}
		else if (key == "as" && !(preset.Value.Value is { Kind: MermaidValueKind.String, String: "point" } || (preset.Value.Value is { Kind: MermaidValueKind.String, String: "auto" } && _order.Auto() == "point")))
		{
			message = "'as' applies only to the preset point: write preset: point, or remove as";
		}
		else if (IsWalkOption(key) && !WalksScreen(root))
		{
			message = _scope.Screen
				? $"'{key}' applies only to the preset walk: write preset: walk, or remove {key}"
				: $"'{key}' applies only to the preset walk on a mockup: remove {key}";
		}
		else if (key == "from" && preset.Value.Value is { Kind: MermaidValueKind.String, String: "point" })
		{
			message = "the preset 'point' has no order, so 'from' does not apply: remove it, or name what point rings with only";
		}
		else if (key == "from" && _scope.Sequence)
		{
			message = $"the natural order of a {_scope.TypeName} is its messages in source order, so 'from' does not apply: remove it, or use only";
		}
		else
		{
			return true;
		}

		Report(AnimationProblemCode.OptionNotApplicable, node, message, onKey: true);
		return false;
	}

	private TimeSpan? ReadDuration(Node node)
	{
		if (Scalar(node.Value) is { } text && AnimationGrammar.TryDuration(text, out var duration))
		{
			return duration;
		}

		Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a duration: write seconds such as 0.5s or milliseconds such as 500ms");
		return null;
	}

	private void ReadTracks(Node list)
	{
		for (var i = 0; i < list.Value.Items.Count; i++)
		{
			_checkpoint.Check();
			var item = Item(list, i);
			if (item.Value.Kind != MermaidValueKind.Mapping)
			{
				Report(AnimationProblemCode.InvalidValue, item, $"a track is a map with a target and one property, such as opacity, not a {Kind(item.Value)}");
				continue;
			}

			ReadTrack(item);
		}
	}

	private void ReadTrack(Node item)
	{
		var draft = new TrackDraft(item);
		_tracks.Add(draft);
		Node? target = null;
		foreach (var (key, node) in Entries(item))
		{
			if (key == "id")
			{
				ReadId(draft, node);
			}
			else if (key == "target")
			{
				target = node;
			}
			else if (Array.IndexOf(PropertyNames, key) is var property and >= 0)
			{
				if (draft.PropertyNode is null)
				{
					draft.Property = (AnimationProperty)property;
					draft.PropertyNode = node;
				}
				else
				{
					Report(AnimationProblemCode.InvalidValue, node, $"a track animates one property: move '{key}' to a track of its own", onKey: true);
				}
			}
			else
			{
				Report(
					AnimationProblemCode.InvalidValue,
					node,
					$"'{key}' is not a key of a track: write id, target, or one of {PropertyList}",
					Suggestions.Closest(key, TrackKeys),
					onKey: true);
			}
		}

		if (target is { } targetNode)
		{
			if (TargetText(targetNode.Value) is { Length: > 0 } text)
			{
				draft.Target = text;
				draft.TargetNode = targetNode;
				if (!_byTarget.TryGetValue(text, out var same))
				{
					_byTarget[text] = same = [];
				}

				same.Add(draft);
			}
			else
			{
				Report(AnimationProblemCode.InvalidValue, targetNode, $"{Describe(targetNode.Value)} is not a target: write a source id, class:<name>, nodes, edges, msg:<n>, A-->B or a list of them");
				draft.Failed = true;
			}
		}
		else
		{
			Report(AnimationProblemCode.InvalidValue, item, "the track has no target: write target: and the id of a node or an edge");
			draft.Failed = true;
		}

		if (draft.PropertyNode is not { } propertyNode)
		{
			Report(AnimationProblemCode.InvalidValue, item, $"the track animates nothing: write one of {PropertyList}");
			draft.Failed = true;
			return;
		}

		if (draft.Property == AnimationProperty.Travel)
		{
			ReadTravel(draft, propertyNode);
		}
		else
		{
			ReadKeyframes(draft, propertyNode);
		}

		if (!draft.Failed)
		{
			ResolveTarget(draft);
		}
	}

	private void ReadId(TrackDraft draft, Node node)
	{
		var id = Scalar(node.Value);
		if (id is null || !IsTrackId(id))
		{
			Report(
				AnimationProblemCode.InvalidValue,
				node,
				$"{Describe(node.Value)} is not a track id: write a letter or _ and then letters, digits, _ or -");
			return;
		}

		if (!_ids.TryAdd(id, draft))
		{
			Report(AnimationProblemCode.InvalidValue, node, $"the id '{id}' is given to {_ids[id].Node.Path} already: give each track its own id");
			return;
		}

		draft.Id = id;
	}

	private static bool IsTrackId(string id)
	{
		if (id.Length == 0 || !(char.IsAsciiLetter(id[0]) || id[0] == '_'))
		{
			return false;
		}

		foreach (var c in id)
		{
			if (!(char.IsAsciiLetterOrDigit(c) || c is '_' or '-'))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	/// The text of a track's target: a scalar, or the items of a list of scalars joined by <c>", "</c>, or <c>null</c>
	/// for another value or a list with an empty item.
	/// </summary>
	private static string? TargetText(MermaidValue value)
	{
		if (value.Kind != MermaidValueKind.Sequence)
		{
			return Scalar(value);
		}

		var items = new List<string?>(value.Items.Count);
		foreach (var item in value.Items)
		{
			items.Add(Scalar(item));
		}

		return items.Count == 0 || items.Exists(i => i is not { Length: > 0 }) ? null : string.Join(", ", items);
	}

	/// <summary>Gives the track the elements its target names that take its property, or reports why there are none.</summary>
	private void ResolveTarget(TrackDraft draft)
	{
		var found = new List<ScopeElement>();
		var replies = new List<ScopeElement>();
		string? message = null;
		string? suggestion = null;
		if (draft.Property == AnimationProperty.Because)
		{
			message = _scope.Pair(draft.Target!, found, out suggestion);
		}
		else if (draft.TargetNode.Value.Kind == MermaidValueKind.Sequence)
		{
			foreach (var item in draft.TargetNode.Value.Items)
			{
				message ??= _scope.Resolve(Scalar(item)!, found, out suggestion, replies);
			}
		}
		else
		{
			message = _scope.Resolve(draft.Target!, found, out suggestion, replies);
		}

		if (message is not null)
		{
			Report(AnimationProblemCode.UnknownTarget, draft.TargetNode, message, suggestion);
			draft.Plays = false;
			return;
		}

		// A focus on a tree's node keeps its subtree lit.
		if (draft.Property == AnimationProperty.Focus && _scope.Branches.Count > 0)
		{
			var subtrees = new List<ScopeElement>();
			foreach (var e in found)
			{
				if (e.Element.Kind == AnimationElementKind.Node)
				{
					foreach (var level in _scope.Levels(e))
					{
						subtrees.AddRange(level);
					}
				}
			}

			found.AddRange(subtrees);
		}

		var distinct = new HashSet<ScopeElement>();
		foreach (var element in found)
		{
			if (!distinct.Add(element) || draft.Elements.Contains(element.Element))
			{
				continue;
			}

			if (TakesHere(element.Element.Kind, draft.Property))
			{
				draft.Elements.Add(element.Element);
				if (draft.Property == AnimationProperty.Travel && replies.Contains(element))
				{
					draft.Reversed.Add(element.Element);
				}
			}
		}

		if (draft.Elements.Count == 0)
		{
			Report(
				AnimationProblemCode.PropertyNotApplicable,
				draft.PropertyNode!.Value,
				NotApplicable(draft.Property, PropertyNames[(int)draft.Property], found[0]),
				onKey: true);
			draft.Plays = false;
		}
	}

	internal static bool Takes(AnimationElementKind kind, AnimationProperty property) => property switch
	{
		AnimationProperty.Fill => kind is AnimationElementKind.Node or AnimationElementKind.Group or AnimationElementKind.Participant
			or AnimationElementKind.Note or AnimationElementKind.Activation,
		AnimationProperty.Dash or AnimationProperty.Travel => kind is AnimationElementKind.Edge or AnimationElementKind.Message,
		AnimationProperty.Role => kind is not (AnimationElementKind.Group or AnimationElementKind.Note or AnimationElementKind.Activation),
		AnimationProperty.Badge or AnimationProperty.Count or AnimationProperty.Meter => kind is AnimationElementKind.Node or AnimationElementKind.Participant,
		AnimationProperty.Group or AnimationProperty.Because => kind is AnimationElementKind.Node or AnimationElementKind.Group or AnimationElementKind.Participant,
		AnimationProperty.Cut => kind is AnimationElementKind.Edge or AnimationElementKind.Message,
		AnimationProperty.Ghost => kind is not (AnimationElementKind.Group or AnimationElementKind.Overlay or AnimationElementKind.Note or AnimationElementKind.Activation),
		AnimationProperty.Replicas => kind is AnimationElementKind.Node,
		AnimationProperty.Note => kind is AnimationElementKind.Message or AnimationElementKind.Node,
		AnimationProperty.Sweep => kind is AnimationElementKind.Node,
		AnimationProperty.Move => kind is AnimationElementKind.Node,
		AnimationProperty.Value or AnimationProperty.Text or AnimationProperty.Caret => kind is AnimationElementKind.Node,
		_ => kind is not AnimationElementKind.Overlay,
	};

	/// <summary>
	/// Whether an element of <paramref name="kind"/> takes <paramref name="property"/> on this diagram: as
	/// <see cref="Takes"/> says, and where nodes land, as a git graph's commits do, a play of one.
	/// </summary>
	/// <param name="action">The action of a step that animates the property, or <c>null</c> for a track.</param>
	private bool TakesHere(AnimationElementKind kind, AnimationProperty property, ActionKind? action = null) =>
		(Takes(kind, property) && (_scope.Screen || property is not (AnimationProperty.Text or AnimationProperty.Caret)))
		|| (_scope.Lands && kind == AnimationElementKind.Node && action is ActionKind.Play);

	/// <param name="name">The property, or the action of a step that animates it, such as <c>flow</c>.</param>
	private string NotApplicable(AnimationProperty property, string name, ScopeElement element)
	{
		var what = element.Element.Kind switch
		{
			_ when _scope.Screen => _scope.Describe(element),
			AnimationElementKind.Node => $"node '{element.Element.Id}'",
			AnimationElementKind.Group => $"subgraph '{element.Element.Id}'",
			AnimationElementKind.Edge => $"edge '{element.Element.Id}'",
			AnimationElementKind.Participant => $"participant '{element.Element.Id}'",
			AnimationElementKind.Note => $"note '{element.Element.Id}'",
			AnimationElementKind.Activation => $"activation '{element.Element.Id}'",
			_ => $"message '{element.Element.Id}'",
		};
		var hint = property switch
		{
			AnimationProperty.Fill => "fill colours nodes: write stroke for the colour of an edge",
			AnimationProperty.Role => $"{name} marks nodes, participants, edges and messages: target one of those",
			AnimationProperty.Badge or AnimationProperty.Count or AnimationProperty.Meter => $"{name} is drawn on a node or a participant: target one of those",
			AnimationProperty.Group => $"{name} draws an outline around nodes, subgraphs or participants: name those",
			AnimationProperty.Because => $"{name} draws a line between two nodes or participants: write a route of two, such as Cron -> DB",
			AnimationProperty.Ghost => $"{name} fades nodes, participants, edges and messages: target one of those",
			AnimationProperty.Replicas => $"{name} stacks copies of a flowchart node: target a node",
			AnimationProperty.Cut => $"{name} breaks edges and messages: target an edge, such as A-->B",
			AnimationProperty.Note when _scope.Lands => $"{name} brackets a span of commits: write a range such as {AnimationScope.CommitPrefix}2..{AnimationScope.CommitPrefix}4",
			AnimationProperty.Note => $"{name} brackets a span of messages, tasks or periods: write a range such as msg:4..msg:5 or task:2..task:3",
			AnimationProperty.Sweep => $"{name} grows a gantt chart's tasks: target its tasks, such as nodes",
			AnimationProperty.Move => $"{name} moves a kanban board's cards: target a card",
			AnimationProperty.Value => $"{name} grows an XY chart's bars: target a bar, such as bar:1",
			AnimationProperty.Text or AnimationProperty.Caret => $"{name} is drawn in a mockup's control: target an input, a textarea, a select, a checkbox or a radio",
			_ when _scope.Lands && name == "play" => $"{name} lands commits and draws arrows: target a commit, a range such as {AnimationScope.CommitPrefix}1..{AnimationScope.CommitPrefix}3, or an arrow such as A-->B",
			_ => $"{name} runs along edges and messages: target an edge, such as A-->B",
		};
		return $"{name} does not apply to {what}: {hint}";
	}

	private void ReadKeyframes(TrackDraft draft, Node list)
	{
		var name = PropertyNames[(int)draft.Property];
		if (list.Value.Kind != MermaidValueKind.Sequence || list.Value.Items.Count == 0)
		{
			Report(AnimationProblemCode.InvalidValue, list, $"write {name}: and a list of keyframes, such as - {{ at: 0s, value: {Example(draft.Property)} }}");
			draft.Failed = true;
			return;
		}

		for (var i = 0; i < list.Value.Items.Count; i++)
		{
			var item = Item(list, i);
			if (item.Value.Kind != MermaidValueKind.Mapping)
			{
				Report(AnimationProblemCode.InvalidValue, item, $"a keyframe is a map with at and value, such as {{ at: 0s, value: {Example(draft.Property)} }}");
				continue;
			}

			if (ReadKeyframe(draft.Property, item) is { } key)
			{
				draft.Keys.Add(key);
			}
		}

		draft.Failed = draft.Keys.Count == 0;
	}

	private KeyDraft? ReadKeyframe(AnimationProperty property, Node item)
	{
		Node? at = null;
		Node? value = null;
		Node? ease = null;
		foreach (var (key, node) in Entries(item))
		{
			switch (key)
			{
				case "at":
					at = node;
					break;
				case "value":
					value = node;
					break;
				case "ease":
					ease = node;
					break;
				default:
					Report(
						AnimationProblemCode.InvalidValue,
						node,
						$"'{key}' is not a key of a keyframe: write at, value and ease",
						Suggestions.Closest(key, KeyframeKeys),
						onKey: true);
					break;
			}
		}

		if (at is not { } atNode)
		{
			Report(AnimationProblemCode.InvalidValue, item, "the keyframe has no at: write at: and a time such as 0.5s");
			return null;
		}

		if (value is not { } valueNode)
		{
			Report(AnimationProblemCode.InvalidValue, item, $"the keyframe has no value: write value: and a value such as {Example(property)}");
			return null;
		}

		if (ReadTime(atNode) is not { } time || ReadValue(property, valueNode) is not { } read)
		{
			return null;
		}

		var easing = AnimationEase.Linear;
		if (ease is { } easeNode)
		{
			if (ReadEase(easeNode) is not { } parsed)
			{
				return null;
			}

			easing = parsed;
		}

		return new KeyDraft(new TimeRef(time, atNode), read, easing);
	}

	private AnimationTime? ReadTime(Node node)
	{
		if (Scalar(node.Value) is { } text && AnimationGrammar.TryTime(text, out var time))
		{
			return time;
		}

		var message = node.Value.Kind == MermaidValueKind.Number
			? $"{Describe(node.Value)} has no unit: write {Scalar(node.Value)}s or {Scalar(node.Value)}ms"
			: $"{Describe(node.Value)} is not a time: {TimeForms}";
		Report(AnimationProblemCode.InvalidValue, node, message);
		return null;
	}

	private AnimationEase? ReadEase(Node node)
	{
		var text = Scalar(node.Value);
		if (text is not null && AnimationGrammar.TryEase(text, out var ease))
		{
			return ease;
		}

		Report(
			AnimationProblemCode.InvalidValue,
			node,
			$"{Describe(node.Value)} is not an ease: {EaseForms}",
			text is null ? null : Suggestions.Closest(text, EaseNames));
		return null;
	}

	private AnimationValue? ReadValue(AnimationProperty property, Node node)
	{
		var value = node.Value;
		switch (property)
		{
			case AnimationProperty.Opacity:
				if (Number(value) is { } opacity and >= 0 and <= 1)
				{
					return new AnimationNumber(opacity);
				}

				Report(AnimationProblemCode.InvalidValue, node, $"{Describe(value)} is not an opacity: write a number from 0 to 1");
				return null;
			case AnimationProperty.Scale:
			case AnimationProperty.StrokeWidth:
				if (Number(value) is { } number and >= 0)
				{
					return new AnimationNumber(number);
				}

				Report(
					AnimationProblemCode.InvalidValue,
					node,
					property == AnimationProperty.Scale
						? $"{Describe(value)} is not a scale: write a factor of 0 or more, such as 1.2"
						: $"{Describe(value)} is not a stroke width: write a number of diagram units of 0 or more, such as 2");
				return null;
			case AnimationProperty.Translate:
				if (value.Kind == MermaidValueKind.Sequence
					&& value.Items.Count == 2
					&& Number(value.Items[0]) is { } x
					&& Number(value.Items[1]) is { } y)
				{
					return new AnimationPoint(x, y);
				}

				Report(AnimationProblemCode.InvalidValue, node, $"{Describe(value)} is not a translation: write [x, y] in diagram units, such as [0, -10]");
				return null;
			case AnimationProperty.Fill:
			case AnimationProperty.Stroke:
				return ReadColor(node) is { } color ? new AnimationColor(color) : null;
			case AnimationProperty.Role:
				if (IsNone(value))
				{
					return AnimationNone.Instance;
				}

				return ReadRole(node, "role") is { } role ? new AnimationRoleValue(role) : null;
			case AnimationProperty.Badge:
				return ReadBadge(node);
			case AnimationProperty.Count:
				return ReadCount(node);
			case AnimationProperty.Meter:
				return ReadMeter(node);
			case AnimationProperty.Cut or AnimationProperty.Ghost:
				if (IsNone(value) || value is { Kind: MermaidValueKind.Boolean, Boolean: false })
				{
					return AnimationNone.Instance;
				}

				if (value is { Kind: MermaidValueKind.Boolean, Boolean: true })
				{
					return AnimationOn.Instance;
				}

				Report(AnimationProblemCode.InvalidValue, node, $"{Describe(value)} is not a value of {PropertyNames[(int)property]}: write true, or none");
				return null;
			case AnimationProperty.Replicas:
				if (IsNone(value))
				{
					return AnimationNone.Instance;
				}

				if (Number(value) is { } replicas && replicas >= 1 && replicas <= MaxReplicas && replicas == Math.Floor(replicas))
				{
					return new AnimationNumber(replicas);
				}

				Report(AnimationProblemCode.InvalidValue, node, $"{Describe(value)} is not a number of replicas: write a whole number from 1 to {MaxReplicas}, or none");
				return null;
			case AnimationProperty.Focus:
				return ReadFocus(node);
			case AnimationProperty.Callout or AnimationProperty.Group or AnimationProperty.Because or AnimationProperty.Note:
				return ReadNote(property, node);
			case AnimationProperty.Sweep:
				return ReadSweepDate(node) is { } date ? new AnimationDate(date) : null;
			case AnimationProperty.Move:
				return ReadColumn(node) is { } column ? new AnimationColumn(column.Element.Id) : null;
			case AnimationProperty.Value:
				return ReadBarValue(node) is { } bar ? new AnimationNumber(bar) : null;
			case AnimationProperty.Text:
				if (IsNone(value))
				{
					return AnimationNone.Instance;
				}

				if (Scalar(value) is { } text)
				{
					return new AnimationText(text);
				}

				Report(AnimationProblemCode.InvalidValue, node, $"{Describe(value)} is not a text: write what the control shows, such as Alex, \"\" for its placeholder, or none");
				return null;
			case AnimationProperty.Caret:
				if (IsNone(value))
				{
					return AnimationNone.Instance;
				}

				if (Number(value) is { } characters && characters >= 0 && characters == Math.Floor(characters) && characters <= int.MaxValue)
				{
					return new AnimationNumber(characters);
				}

				Report(AnimationProblemCode.InvalidValue, node, $"{Describe(value)} is not a caret: write the number of characters before it, such as 4, or none");
				return null;
			default:
				return ReadDash(node);
		}
	}

	/// <summary>The value a bar of an XY chart grows to, a finite number. A type without bars has no value.</summary>
	private double? ReadBarValue(Node node)
	{
		if (_scope.Values.Count == 0)
		{
			Report(AnimationProblemCode.PropertyNotApplicable, node, $"value grows the bars of an XY chart, and the {_scope.TypeName} has none: write show or highlight");
			return null;
		}

		if (Number(node.Value) is { } value && double.IsFinite(value))
		{
			return value;
		}

		Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a bar's value: write a number, such as 75");
		return null;
	}

	/// <summary>
	/// The time a sweep's value names: <c>end</c> or <c>start</c> of the plan, a date in the chart's <c>dateFormat</c>
	/// or ISO 8601, or a task, whose end it names. A type without a plan has no sweep.
	/// </summary>
	private double? ReadSweepDate(Node node)
	{
		if (_scope.Plan is not { } plan)
		{
			Report(AnimationProblemCode.PropertyNotApplicable, node, $"sweep moves the playhead of a gantt chart, and the {_scope.TypeName} has none: write show or highlight");
			return null;
		}

		var scalar = Scalar(node.Value);
		if (scalar?.Trim() is { Length: > 0 } text)
		{
			if (text == "end")
			{
				return plan.End;
			}

			if (text == "start")
			{
				return plan.Start;
			}

			if (plan.Parse(text) is { } date)
			{
				return date;
			}

			var found = new List<ScopeElement>();
			if (_scope.Resolve(text, found, out _) is null && found is [var task] && plan.Tasks.TryGetValue(task.Element.Id, out var span))
			{
				return span.End;
			}
		}

		Report(
			AnimationProblemCode.InvalidValue,
			node,
			$"{Describe(node.Value)} is no date or task of the {_scope.TypeName}: write end, a date such as {plan.Format(plan.Start)}, or a task's id or name, whose end the playhead moves to");
		return null;
	}

	/// <summary>The column a <c>move</c> names, by its id or its label. A type without a board has no move.</summary>
	private ScopeElement? ReadColumn(Node node)
	{
		if (_scope.Board is not { } board)
		{
			Report(AnimationProblemCode.PropertyNotApplicable, node, $"move moves the cards of a kanban board, and the {_scope.TypeName} has none: write show or highlight");
			return null;
		}

		var found = new List<ScopeElement>();
		var scalar = Scalar(node.Value);
		if (scalar?.Trim() is { Length: > 0 } text
			&& _scope.Resolve(text, found, out _) is null
			&& found is [var column])
		{
			foreach (var known in board.Columns)
			{
				if (known == column)
				{
					return column;
				}
			}
		}

		var labels = new List<string>(board.Columns.Count);
		foreach (var known in board.Columns)
		{
			labels.Add(known.Label);
		}

		var names = string.Join(", ", labels);
		Report(
			AnimationProblemCode.UnknownTarget,
			node,
			$"{Describe(node.Value)} names no column of the {_scope.TypeName}: write the id or the label of one of its columns, {names}",
			Suggestions.Closest(Scalar(node.Value) ?? "", labels));
		return null;
	}

	/// <summary>The most replicas a node runs as.</summary>
	internal const int MaxReplicas = 99;

	/// <summary>The most slots a meter has.</summary>
	internal const int MaxMeterSlots = 64;

	/// <summary>The largest count, past which a number is no longer written in full.</summary>
	internal const double MaxCount = 1e15;

	private static bool IsNone(MermaidValue value) => value.Kind == MermaidValueKind.String && value.String == "none";

	/// <param name="what">What the role is of, such as <c>role</c> or <c>the badge's as</c>.</param>
	private AnimationRole? ReadRole(Node node, string what)
	{
		if (Scalar(node.Value) is { } text && Array.IndexOf(RoleNames, text) is var index and >= 0)
		{
			return (AnimationRole)index;
		}

		Report(
			AnimationProblemCode.InvalidValue,
			node,
			$"{Describe(node.Value)} is not a role of {what}: {RoleForms}",
			Scalar(node.Value) is { } written ? Suggestions.Closest(written, RoleNames) : null);
		return null;
	}

	private AnimationValue? ReadBadge(Node node)
	{
		const string Form = "write a short text, { text: timeout, as: fail } with as ok, fail, warn or info, or none";
		var value = node.Value;
		if (IsNone(value))
		{
			return AnimationNone.Instance;
		}

		if (Scalar(value) is { Length: > 0 } plain)
		{
			return new AnimationBadge(plain, null);
		}

		if (value.Kind != MermaidValueKind.Mapping)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"{Describe(value)} is not a badge: {Form}");
			return null;
		}

		string? text = null;
		AnimationRole? role = null;
		foreach (var (key, child) in Entries(node))
		{
			switch (key)
			{
				case "text":
					if (Scalar(child.Value) is not { Length: > 0 } written)
					{
						Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a badge's text: write a short text, such as timeout");
						return null;
					}

					text = written;
					break;
				case "as":
					if (ReadRole(child, "the badge") is not { } read)
					{
						return null;
					}

					role = read;
					break;
				default:
					Report(AnimationProblemCode.InvalidValue, child, $"'{key}' is not a key of a badge: {Form}", Suggestions.Closest(key, BadgeKeys), onKey: true);
					return null;
			}
		}

		if (text is null)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"the badge has no text: {Form}");
			return null;
		}

		return new AnimationBadge(text, role);
	}

	private AnimationValue? ReadFocus(Node node)
	{
		switch (Scalar(node.Value))
		{
			case "on":
				return AnimationFocus.On;
			case "close":
				return AnimationFocus.CloseIn;
			case "none":
				return AnimationNone.Instance;
			case var other:
				Report(
					AnimationProblemCode.InvalidValue,
					node,
					$"{Describe(node.Value)} is not a focus: write on, close to move the view in too, or none",
					other is null ? null : Suggestions.Closest(other, FocusValues));
				return null;
		}
	}

	/// <summary>
	/// The value of <c>callout</c>, <c>because</c> and <c>note</c>, a text or <c>{ text, as }</c>, or of <c>group</c>, a
	/// label or <c>{ label, as }</c>, or <c>none</c>. Only a callout and a note need their text.
	/// </summary>
	private AnimationValue? ReadNote(AnimationProperty property, Node node)
	{
		var (name, textKey, keys) = property switch
		{
			AnimationProperty.Callout => ("callout", "text", BadgeKeys),
			AnimationProperty.Group => ("group", "label", GroupKeys),
			AnimationProperty.Note => ("note", "text", BadgeKeys),
			_ => ("because", "text", BadgeKeys),
		};
		var form = property switch
		{
			AnimationProperty.Callout => "write a short text, { text: pool exhausted, as: fail } with as ok, fail, warn or info, or none",
			AnimationProperty.Group => "write a label, { label: Payments, as: info } with as ok, fail, warn or info, or none",
			AnimationProperty.Note => "write a short text, { text: 38 ms, as: warn } with as ok, fail, warn or info, or none",
			_ => "write a reason, { text: table locks, as: warn } with as ok, fail, warn or info, or none",
		};
		var value = node.Value;
		if (IsNone(value))
		{
			return AnimationNone.Instance;
		}

		if (Scalar(value) is { Length: > 0 } plain)
		{
			return new AnimationNote(plain, null);
		}

		if (value.Kind != MermaidValueKind.Mapping)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"{Describe(value)} is not a {name}: {form}");
			return null;
		}

		string? text = null;
		AnimationRole? role = null;
		foreach (var (key, child) in Entries(node))
		{
			if (key == textKey)
			{
				if (Scalar(child.Value) is not { } written)
				{
					Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not the {textKey} of a {name}: {form}");
					return null;
				}

				text = written;
			}
			else if (key == "as")
			{
				if (ReadRole(child, $"the {name}") is not { } read)
				{
					return null;
				}

				role = read;
			}
			else
			{
				Report(AnimationProblemCode.InvalidValue, child, $"'{key}' is not a key of a {name}: {form}", Suggestions.Closest(key, keys), onKey: true);
				return null;
			}
		}

		if (property is AnimationProperty.Callout or AnimationProperty.Note && string.IsNullOrWhiteSpace(text))
		{
			Report(AnimationProblemCode.InvalidValue, node, $"the {name} has no text: {form}");
			return null;
		}

		return new AnimationNote(text ?? "", role);
	}

	private AnimationValue? ReadCount(Node node)
	{
		const string Form = "write a number, { value: 1200, unit: ms, as: warn } with as ok, fail, warn or info, or none";
		var value = node.Value;
		if (IsNone(value))
		{
			return AnimationNone.Instance;
		}

		if (value.Kind == MermaidValueKind.Number)
		{
			return CountNumber(node) is { } plain ? new AnimationCount(plain, "", null) : null;
		}

		if (value.Kind != MermaidValueKind.Mapping)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"{Describe(value)} is not a count: {Form}");
			return null;
		}

		double? number = null;
		var unit = "";
		AnimationRole? role = null;
		foreach (var (key, child) in Entries(node))
		{
			switch (key)
			{
				case "value":
					if (CountNumber(child) is not { } read)
					{
						return null;
					}

					number = read;
					break;
				case "unit":
					if (Scalar(child.Value) is not { } written)
					{
						Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a unit: write the text after the number, such as ms");
						return null;
					}

					unit = written;
					break;
				case "as":
					if (ReadRole(child, "the count") is not { } readRole)
					{
						return null;
					}

					role = readRole;
					break;
				default:
					Report(AnimationProblemCode.InvalidValue, child, $"'{key}' is not a key of a count: {Form}", Suggestions.Closest(key, CountKeys), onKey: true);
					return null;
			}
		}

		if (number is null)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"the count has no value: {Form}");
			return null;
		}

		return new AnimationCount(number.Value, unit, role);
	}

	private double? CountNumber(Node node)
	{
		if (Number(node.Value) is { } number && Math.Abs(number) <= MaxCount)
		{
			return number;
		}

		Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a count: write a number between -1e15 and 1e15, such as 1200");
		return null;
	}

	private AnimationValue? ReadMeter(Node node)
	{
		var form = $"write the filled slots and the slots, such as 6/8, with 1 to {MaxMeterSlots} slots, or none";
		var value = node.Value;
		if (IsNone(value))
		{
			return AnimationNone.Instance;
		}

		if (Scalar(value) is { } text && AnimationGrammar.TryMeter(text, out var filled, out var slots) && slots is >= 1 and <= MaxMeterSlots && filled <= slots)
		{
			return new AnimationMeter(filled, slots);
		}

		Report(AnimationProblemCode.InvalidValue, node, $"{Describe(value)} is not a meter: {form}");
		return null;
	}

	private string? ReadColor(Node node)
	{
		if (node.Value.Kind == MermaidValueKind.String && AnimationGrammar.TryColor(node.Value.String, out var color))
		{
			return color;
		}

		Report(
			AnimationProblemCode.InvalidValue,
			node,
			$"{Describe(node.Value)} is not a colour STM reads: write #rrggbb, rgb(), hsl(), a colour name or inherit, and quote a # colour");
		return null;
	}

	private AnimationDash? ReadDash(Node node)
	{
		const string Form = "write { pattern: [9, 5], offset: 0 } with lengths of 0 or more in diagram units";
		if (node.Value.Kind != MermaidValueKind.Mapping)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a dash: {Form}");
			return null;
		}

		List<double>? pattern = null;
		var offset = 0.0;
		var valid = true;
		foreach (var (key, child) in Entries(node))
		{
			switch (key)
			{
				case "pattern":
					pattern = [];
					if (child.Value.Kind == MermaidValueKind.Sequence && child.Value.Items.Count > 0)
					{
						foreach (var item in child.Value.Items)
						{
							if (Number(item) is { } length and >= 0)
							{
								pattern.Add(length);
							}
							else
							{
								valid = false;
							}
						}
					}
					else
					{
						valid = false;
					}

					if (!valid)
					{
						Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a dash pattern: {Form}");
						return null;
					}

					break;
				case "offset":
					if (Number(child.Value) is { } number)
					{
						offset = number;
					}
					else
					{
						Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a dash offset: write a number of diagram units");
						return null;
					}

					break;
				default:
					Report(
						AnimationProblemCode.InvalidValue,
						child,
						$"'{key}' is not a key of a dash: {Form}",
						Suggestions.Closest(key, DashKeys),
						onKey: true);
					return null;
			}
		}

		if (pattern is null)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"the dash has no pattern: {Form}");
			return null;
		}

		return new AnimationDash(pattern, offset);
	}

	private void ReadTravel(TrackDraft draft, Node node)
	{
		if (node.Value.Kind != MermaidValueKind.Mapping)
		{
			Report(AnimationProblemCode.InvalidValue, node, "write travel: { begin: 0s, dur: 1s, dot: true }, with dot, highlight or both");
			draft.Failed = true;
			return;
		}

		Node? begin = null;
		Node? dur = null;
		var ease = AnimationEase.Linear;
		AnimationDot? dot = null;
		HighlightDraft? highlight = null;
		AnimationToken? token = null;
		AnimationToken? becomes = null;
		var ends = AnimationTravelEnd.Arrives;
		AnimationStreamRate? stream = null;
		AnimationLinkChange? link = null;
		var drawingDropped = false;
		foreach (var (key, child) in Entries(node))
		{
			switch (key)
			{
				case "begin":
					begin = child;
					break;
				case "dur":
					dur = child;
					break;
				case "ease":
					ease = ReadEase(child) ?? AnimationEase.Linear;
					break;
				case "dot":
					dot = ReadDot(child);
					drawingDropped |= dot is null;
					break;
				case "highlight":
					highlight = ReadHighlight(child);
					drawingDropped |= highlight is null;
					break;
				case "token":
					token = ReadToken(child, "token");
					drawingDropped |= token is null;
					break;
				case "becomes":
					becomes = ReadToken(child, "becomes");
					break;
				case "ends":
					ends = ReadEnds(child);
					break;
				case "stream":
					stream = ReadRate(child);
					drawingDropped |= stream is null;
					break;
				case "draw" or "erase":
					if (child.Value.Kind == MermaidValueKind.Boolean)
					{
						if (child.Value.Boolean && link is not null)
						{
							Report(AnimationProblemCode.InvalidValue, child, "a travel draws its link or erases it, not both: remove draw or erase", onKey: true);
						}
						else if (child.Value.Boolean)
						{
							link = key == "draw" ? AnimationLinkChange.Draw : AnimationLinkChange.Erase;
						}
					}
					else
					{
						Report(AnimationProblemCode.InvalidValue, child, $"write {key}: true or {key}: false");
						drawingDropped = true;
					}

					break;
				default:
					Report(
						AnimationProblemCode.InvalidValue,
						child,
						$"'{key}' is not a key of travel: write {string.Join(", ", TravelKeys[..^1])} and {TravelKeys[^1]}",
						Suggestions.Closest(key, TravelKeys),
						onKey: true);
					break;
			}
		}

		AnimationTime? beginTime = null;
		TimeSpan? duration = null;
		if (begin is { } beginNode)
		{
			beginTime = ReadTime(beginNode);
		}
		else
		{
			Report(AnimationProblemCode.InvalidValue, node, "the travel has no begin: write begin: and a time such as 0s");
		}

		if (dur is { } durNode)
		{
			duration = ReadDuration(durNode);
		}
		else
		{
			Report(AnimationProblemCode.InvalidValue, node, "the travel has no dur: write dur: and a duration such as 1s");
		}

		var draws = dot is not null || highlight is not null || token is not null || becomes is not null || stream is not null || link is not null;
		if (!draws && !drawingDropped)
		{
			Report(AnimationProblemCode.InvalidValue, node, "the travel draws nothing: write dot: true, highlight: true, token, stream or draw");
		}

		if (beginTime is not { } time || duration is not { } length || !draws)
		{
			draft.Failed = true;
			return;
		}

		var travel = new TravelDraft(new TimeRef(time, begin!.Value), length, ease, dot, highlight)
		{
			Token = token,
			Becomes = becomes,
			Ends = ends,
			Stream = stream,
			Link = link,
		};
		draft.Travel = travel;
	}

	/// <summary>A token: its text, or a map of an optional <c>text</c> and <c>as</c>. <c>null</c> with a problem otherwise.</summary>
	private AnimationToken? ReadToken(Node node, string name)
	{
		if (Scalar(node.Value) is { Length: > 0 } text)
		{
			return new AnimationToken(text, null);
		}

		if (node.Value.Kind != MermaidValueKind.Mapping)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a {name}: write its text, such as \"GET /orders\", or {{ text: rejected, as: fail }}");
			return null;
		}

		var label = "";
		AnimationRole? role = null;
		foreach (var (key, child) in Entries(node))
		{
			switch (key)
			{
				case "text":
					if (Scalar(child.Value) is { } written)
					{
						label = written;
					}
					else
					{
						Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a {name}'s text: write a short text, such as \"GET /orders\"");
					}

					break;
				case "as":
					role = ReadRole(child, $"the {name}");
					break;
				default:
					Report(AnimationProblemCode.InvalidValue, child, $"'{key}' is not a key of a {name}: write text and as", Suggestions.Closest(key, BadgeKeys), onKey: true);
					break;
			}
		}

		return new AnimationToken(label, role);
	}

	private AnimationTravelEnd ReadEnds(Node node)
	{
		switch (Scalar(node.Value))
		{
			case "arrives":
				return AnimationTravelEnd.Arrives;
			case "lost":
				return AnimationTravelEnd.Lost;
			case "stall":
				return AnimationTravelEnd.Stall;
			case var written:
				Report(
					AnimationProblemCode.InvalidValue,
					node,
					$"{Describe(node.Value)} is not an end of a travel: write arrives, lost or stall",
					written is null ? null : Suggestions.Closest(written, EndNames));
				return AnimationTravelEnd.Arrives;
		}
	}

	private AnimationStreamRate? ReadRate(Node node)
	{
		if (Scalar(node.Value) is { } text && Array.IndexOf(RateNames, text) is var index and >= 0)
		{
			return (AnimationStreamRate)index;
		}

		Report(
			AnimationProblemCode.InvalidValue,
			node,
			$"{Describe(node.Value)} is not a rate of a stream: write trickle, steady or busy",
			Scalar(node.Value) is { } written ? Suggestions.Closest(written, RateNames) : null);
		return null;
	}

	private AnimationDot? ReadDot(Node node)
	{
		if (node.Value.Kind == MermaidValueKind.Boolean && node.Value.Boolean)
		{
			return AnimationDot.Default;
		}

		if (node.Value.Kind != MermaidValueKind.Mapping)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a dot: write dot: true, or {{ r: 5, fill: \"#d33\" }}");
			return null;
		}

		var radius = AnimationDot.Default.Radius;
		string? fill = null;
		foreach (var (key, child) in Entries(node))
		{
			switch (key)
			{
				case "r":
					if (Number(child.Value) is { } r and > 0)
					{
						radius = r;
					}
					else
					{
						Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a radius: write a number of diagram units more than 0, such as 4");
					}

					break;
				case "fill":
					fill = ReadColor(child) is { } color && color != AnimationColor.InheritValue ? color : null;
					break;
				default:
					Report(
						AnimationProblemCode.InvalidValue,
						child,
						$"'{key}' is not a key of a dot: write r and fill",
						Suggestions.Closest(key, DotKeys),
						onKey: true);
					break;
			}
		}

		return new AnimationDot(radius, fill);
	}

	private HighlightDraft? ReadHighlight(Node node)
	{
		if (node.Value.Kind == MermaidValueKind.Boolean && node.Value.Boolean)
		{
			return new HighlightDraft(HighlightWidth, HighlightOpacity, null);
		}

		if (node.Value.Kind != MermaidValueKind.Mapping)
		{
			Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a highlight: write highlight: true, or {{ width: 4, opacity: 0.6, until: 2s }}");
			return null;
		}

		var width = HighlightWidth;
		var opacity = HighlightOpacity;
		TimeRef? until = null;
		foreach (var (key, child) in Entries(node))
		{
			switch (key)
			{
				case "width":
					if (Number(child.Value) is { } w and > 0)
					{
						width = w;
					}
					else
					{
						Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not a width: write a number of diagram units more than 0, such as 4");
					}

					break;
				case "opacity":
					if (Number(child.Value) is { } o and >= 0 and <= 1)
					{
						opacity = o;
					}
					else
					{
						Report(AnimationProblemCode.InvalidValue, child, $"{Describe(child.Value)} is not an opacity: write a number from 0 to 1");
					}

					break;
				case "until":
					if (ReadTime(child) is { } time)
					{
						until = new TimeRef(time, child);
					}

					break;
				default:
					Report(
						AnimationProblemCode.InvalidValue,
						child,
						$"'{key}' is not a key of a highlight: write width, opacity and until",
						Suggestions.Closest(key, HighlightKeys),
						onKey: true);
					break;
			}
		}

		return new HighlightDraft(width, opacity, until);
	}

	/// <summary>
	/// Finds the track a reference names, or reports why none: an id, or the target of the only track on it when that
	/// track has no id. <paramref name="reported"/> is <c>false</c> when the name is found.
	/// </summary>
	private TrackDraft? Lookup(string name, Node at, out bool reported)
	{
		reported = false;
		if (_ids.TryGetValue(name, out var byId))
		{
			return byId;
		}

		reported = true;
		if (_byTarget.TryGetValue(name, out var same))
		{
			if (same.Count == 1 && same[0].Id is null)
			{
				reported = false;
				return same[0];
			}

			if (same.Count == 1)
			{
				Report(
					AnimationProblemCode.UnknownReference,
					at,
					$"the track on '{name}' has the id '{same[0].Id}': write {same[0].Id}.begin or {same[0].Id}.end",
					same[0].Id);
			}
			else
			{
				Report(
					AnimationProblemCode.UnknownReference,
					at,
					$"{same.Count} tracks have the target '{name}': give the one you mean an id, and write that id before .begin or .end");
			}

			return null;
		}

		var names = new List<string>(_ids.Keys);
		foreach (var (target, tracks) in _byTarget)
		{
			if (tracks.Count == 1 && tracks[0].Id is null)
			{
				names.Add(target);
			}
		}

		Report(
			AnimationProblemCode.UnknownReference,
			at,
			$"'{name}' names no track: write the id of a track, or the target of the only track on it, before .begin or .end",
			Suggestions.Closest(name, names));
		return null;
	}

	/// <summary>
	/// Resolves the times of every track whose references can be resolved, in dependency order. A track whose reference
	/// names nothing is dropped with a problem, one that depends on a dropped track is dropped without one, and each
	/// track of a cycle is dropped with a problem.
	/// </summary>
	private void ResolveTimes()
	{
		foreach (var draft in _tracks)
		{
			if (draft.Failed)
			{
				continue;
			}

			foreach (var time in draft.Times())
			{
				if (time.Time.Track is not { } name)
				{
					continue;
				}

				if (Lookup(name, time.Node, out _) is { } track)
				{
					draft.Dependencies.Add((track, time));
				}
				else
				{
					draft.Failed = true;
					break;
				}
			}
		}

		bool progress;
		do
		{
			_checkpoint.Check();
			progress = false;
			foreach (var draft in _tracks)
			{
				if (draft.Failed || draft.Resolved)
				{
					continue;
				}

				if (draft.Dependencies.Exists(d => d.Track.Failed))
				{
					draft.Failed = true;
					progress = true;
				}
				else if (draft.Dependencies.TrueForAll(d => d.Track.Resolved))
				{
					Resolve(draft);
					progress = true;
				}
			}
		}
		while (progress);

		var pending = new List<TrackDraft>();
		foreach (var draft in _tracks)
		{
			if (!draft.Failed && !draft.Resolved)
			{
				pending.Add(draft);
			}
		}

		foreach (var draft in pending)
		{
			_checkpoint.Check();
			foreach (var (track, time) in draft.Dependencies)
			{
				if (!pending.Contains(track) || !Reaches(track, draft, pending))
				{
					continue;
				}

				var members = new List<string>();
				foreach (var member in pending)
				{
					if (Reaches(draft, member, pending) && Reaches(member, draft, pending))
					{
						members.Add(Name(member));
					}
				}

				Report(
					AnimationProblemCode.ReferenceCycle,
					time.Node,
					$"the times of {string.Join(", ", members)} depend on each other: give one of them an absolute time, such as 1s");
				break;
			}
		}

		foreach (var draft in pending)
		{
			draft.Failed = true;
		}
	}

	/// <summary>Whether <paramref name="to"/> can be reached from <paramref name="from"/> by references between pending tracks.</summary>
	private static bool Reaches(TrackDraft from, TrackDraft to, List<TrackDraft> pending)
	{
		var seen = new HashSet<TrackDraft>(ReferenceEqualityComparer.Instance);
		var stack = new Stack<TrackDraft>();
		stack.Push(from);
		while (stack.Count > 0)
		{
			foreach (var (next, _) in stack.Pop().Dependencies)
			{
				if (next == to)
				{
					return true;
				}

				if (pending.Contains(next) && seen.Add(next))
				{
					stack.Push(next);
				}
			}
		}

		return false;
	}

	/// <summary>
	/// The absolute time of <paramref name="time"/>, whose reference, if any, names a resolved track, or <c>null</c>
	/// with a problem when the sum is past the longest time a <see cref="TimeSpan"/> holds.
	/// </summary>
	private TimeSpan? Absolute(TimeRef time)
	{
		var at = time.Time;
		if (at.Track is null)
		{
			return at.Offset;
		}

		var track = Lookup(at.Track, time.Node, out _)!;
		return Sum(at.End ? track.End : track.Begin, at.Offset, time.Node);
	}

	/// <summary><paramref name="a"/> plus <paramref name="b"/>, or <c>null</c> with a problem on <paramref name="at"/> when the sum is out of range.</summary>
	private TimeSpan? Sum(TimeSpan a, TimeSpan b, Node at)
	{
		var ticks = unchecked(a.Ticks + b.Ticks);
		if (((a.Ticks ^ ticks) & (b.Ticks ^ ticks)) < 0)
		{
			Report(
				AnimationProblemCode.InvalidValue,
				at,
				"the time is past the longest time STM holds: write a time within the cycle, such as 2s or intro.end + 0.5s");
			return null;
		}

		return TimeSpan.FromTicks(ticks);
	}

	private void Resolve(TrackDraft draft)
	{
		if (draft.Travel is { } travel)
		{
			if (Absolute(travel.Begin) is not { } begin)
			{
				draft.Failed = true;
				return;
			}

			if (begin < TimeSpan.Zero)
			{
				Report(AnimationProblemCode.InvalidValue, travel.Begin.Node, $"the begin is {AnimationGrammar.Seconds(-begin)} before the start of the cycle: {TimeForms}");
				draft.Failed = true;
				return;
			}

			if (Sum(begin, travel.Duration, travel.Begin.Node) is not { } end)
			{
				draft.Failed = true;
				return;
			}

			draft.Begin = begin;
			draft.End = end;
			draft.Resolved = true;
			return;
		}

		foreach (var key in draft.Keys)
		{
			if (Absolute(key.At) is not { } time)
			{
				key.Dropped = true;
				continue;
			}

			key.Time = time;
			if (key.Time < TimeSpan.Zero)
			{
				Report(AnimationProblemCode.InvalidValue, key.At.Node, $"the time is {AnimationGrammar.Seconds(-key.Time)} before the start of the cycle: {TimeForms}");
				key.Dropped = true;
			}
		}

		var keys = new List<KeyDraft>();
		foreach (var key in draft.Keys)
		{
			if (!key.Dropped)
			{
				keys.Add(key);
			}
		}

		Layout.Dagre.JsSort.Sort(keys, (a, b) => a.Time.CompareTo(b.Time));
		if (keys.Count == 0)
		{
			draft.Failed = true;
			return;
		}

		draft.Keys.Clear();
		draft.Keys.AddRange(keys);
		draft.Begin = keys[0].Time;
		draft.End = keys[^1].Time;
		draft.Resolved = true;
	}

	/// <summary>
	/// Resolves each highlight's <c>until</c>, which may name any track, its own too. Without a valid one, the highlight
	/// lasts until the travel ends.
	/// </summary>
	private void ResolveHighlights()
	{
		foreach (var draft in _tracks)
		{
			if (!draft.Resolved || draft.Travel?.Highlight is not { } highlight)
			{
				continue;
			}

			highlight.Resolved = draft.End;
			if (highlight.Until is not { } until)
			{
				continue;
			}

			if (until.Time.Track is { } name)
			{
				var track = Lookup(name, until.Node, out _);
				if (track is null || !track.Resolved)
				{
					continue;
				}
			}

			if (Absolute(until) is not { } time)
			{
				continue;
			}

			if (time < draft.Begin)
			{
				Report(
					AnimationProblemCode.InvalidValue,
					until.Node,
					$"the highlight ends at {AnimationGrammar.Seconds(time)}, before the travel begins at {AnimationGrammar.Seconds(draft.Begin)}: write a time at or after its begin");
				continue;
			}

			highlight.Resolved = time;
		}
	}

	private void ReadMark(Node item)
	{
		if (item.Value.Kind != MermaidValueKind.Mapping)
		{
			Report(AnimationProblemCode.InvalidValue, item, "a mark is a map with at and an optional label, from and to, such as { at: intro.end, label: Ready }");
			return;
		}

		Node? at = null;
		string? label = null;
		string? from = null;
		string? to = null;
		foreach (var (key, node) in Entries(item))
		{
			switch (key)
			{
				case "at":
					at = node;
					break;
				case "label":
					if (Scalar(node.Value) is { } text)
					{
						label = text;
					}
					else
					{
						Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a label: write the step's caption as text");
					}

					break;
				case "from":
					from = ReadEnd(node);
					break;
				case "to":
					to = ReadEnd(node);
					break;
				default:
					Report(
						AnimationProblemCode.InvalidValue,
						node,
						$"'{key}' is not a key of a mark: write at, label, from and to",
						Suggestions.Closest(key, MarkKeys),
						onKey: true);
					break;
			}
		}

		if (at is not { } atNode)
		{
			Report(AnimationProblemCode.InvalidValue, item, "the mark has no at: write at: and the time its step ends, such as 2s or intro.end");
			return;
		}

		if (ReadTime(atNode) is not { } time)
		{
			return;
		}

		if (time.Track is { } name && Lookup(name, atNode, out _) is not { Resolved: true })
		{
			return;
		}

		if (Absolute(new TimeRef(time, atNode)) is not { } absolute)
		{
			return;
		}

		if (absolute < TimeSpan.Zero)
		{
			Report(AnimationProblemCode.InvalidValue, atNode, $"the time is {AnimationGrammar.Seconds(-absolute)} before the start of the cycle: {TimeForms}");
			return;
		}

		_marks.Add(new MarkDraft(absolute, label, from, to));
	}

	/// <summary>The source id of the node a mark's <c>from</c> or <c>to</c> names, or <c>null</c> when it names none.</summary>
	private string? ReadEnd(Node node)
	{
		if (Scalar(node.Value) is not { Length: > 0 } name)
		{
			Report(AnimationProblemCode.UnknownTarget, node, $"{Describe(node.Value)} names no node of the {_scope.TypeName}: write the id or the label of a node or participant at an end of the step's edge");
			return null;
		}

		if (_scope.End(name, out var message, out var suggestion) is { } end)
		{
			return end.SourceId;
		}

		Report(AnimationProblemCode.UnknownTarget, node, message!, suggestion);
		return null;
	}

	/// <summary>
	/// Where two playing tracks on one target and property overlap in time, drops the earlier one from the overlap on,
	/// with a warning.
	/// </summary>
	private void TrimOverlaps()
	{
		// A stream, a drawing of the link and a travel that runs along it draw apart, so only travels of one kind overlap.
		var groups = new Dictionary<(string, AnimationProperty, int), List<TrackDraft>>();
		foreach (var draft in _tracks)
		{
			// A travel that only lights its path, as a highlight's sheen does, draws beside any other.
			if (!draft.Plays || !draft.Resolved || draft.Travel is { Dot: null, Token: null, Becomes: null, Stream: null, Link: null })
			{
				continue;
			}

			var key = (draft.Target!, draft.Property, draft.Travel switch
			{
				{ Stream: not null } => 1,
				{ Link: not null } => 2,
				_ => 0,
			});
			if (!groups.TryGetValue(key, out var group))
			{
				groups[key] = group = [];
			}

			group.Add(draft);
		}

		foreach (var group in groups.Values)
		{
			if (group.Count < 2)
			{
				continue;
			}

			var ordered = new List<TrackDraft>(group);
			Layout.Dagre.JsSort.Sort(ordered, (a, b) => a.Begin.CompareTo(b.Begin));
			for (var i = 0; i + 1 < ordered.Count; i++)
			{
				var earlier = ordered[i];
				var later = ordered[i + 1];
				if (later.Begin >= earlier.End && !(later.Begin == earlier.Begin && earlier.Begin == earlier.End))
				{
					continue;
				}

				Report(
					AnimationProblemCode.OverlappingTracks,
					earlier.PropertyNode!.Value,
					$"{Name(earlier)} and {Name(later)} both animate {PropertyNames[(int)earlier.Property]} of '{earlier.Target}' at {AnimationGrammar.Seconds(later.Begin)}, so {Name(earlier)} stops there: end it before {AnimationGrammar.Seconds(later.Begin)}, or begin {Name(later)} after {AnimationGrammar.Seconds(earlier.End)}",
					onKey: true);
				Trim(earlier, later.Begin);
			}
		}
	}

	private static void Trim(TrackDraft draft, TimeSpan at)
	{
		if (draft.Travel is { } travel)
		{
			if (at <= draft.Begin)
			{
				draft.Plays = false;
				return;
			}

			var cut = new TravelDraft(travel.Begin, at - draft.Begin, travel.Ease, travel.Dot, travel.Highlight)
			{
				Token = travel.Token,
				Becomes = travel.Becomes,
				Ends = travel.Ends,
				Stream = travel.Stream,
				Link = travel.Link,
			};
			draft.Travel = cut;
			if (travel.Highlight is { } highlight && highlight.Resolved > at)
			{
				highlight.Resolved = at;
			}

			draft.End = at;
			return;
		}

		draft.Keys.RemoveAll(k => k.Time >= at);
		if (draft.Keys.Count == 0)
		{
			draft.Plays = false;
			return;
		}

		draft.End = draft.Keys[^1].Time;
	}

	/// <summary>
	/// Warns of the first track that runs something along the links of a matrix, which are cells. What <c>auto</c> picked is
	/// no choice of the block, so it gives no warning.
	/// </summary>
	private void WarnOfCells()
	{
		if (!_scope.LinksAreCells)
		{
			return;
		}

		for (var i = _unasked; i < _tracks.Count; i++)
		{
			var draft = _tracks[i];
			if (draft.Plays && draft.Resolved && (draft.Property == AnimationProperty.Dash || draft.Travel is { Dot: not null } or { Token: not null } or { Becomes: not null } or { Stream: not null }))
			{
				Report(
					AnimationProblemCode.OptionNotApplicable,
					draft.Node,
					"a matrix draws an edge as a cell, with no line for a dot, a token or dashes to run along, so each of them highlights the cell there");
				return;
			}
		}
	}

	private DiagramAnimation Build(Node? root = null)
	{
		WarnOfCells();
		var tracks = new List<AnimationTrack>();
		var end = TimeSpan.Zero;
		foreach (var draft in _tracks)
		{
			if (!draft.Plays || !draft.Resolved)
			{
				continue;
			}

			var track = ToTrack(draft);
			tracks.Add(track);
			end = Max(end, track.End);
			if (track.Travel?.Highlight is { } highlight)
			{
				end = Max(end, highlight.Until);
			}
		}

		var marks = new List<MarkDraft>(_marks);
		Layout.Dagre.JsSort.Sort(marks, (a, b) => a.At.CompareTo(b.At));
		var duration = Max(Max(_duration ?? TimeSpan.Zero, end), marks.Count > 0 ? marks[^1].At : TimeSpan.Zero);
		if (duration > _limits.MaxAnimationDuration)
		{
			return Exceeded(
				root ?? new Node(MermaidValue.Null, default, ""),
				$"the animation lasts {AnimationGrammar.Seconds(duration)}, longer than ResourceLimits.MaxAnimationDuration, {AnimationGrammar.Seconds(_limits.MaxAnimationDuration)}: shorten it, or raise the limit");
		}

		var steps = new List<AnimationStep>();
		var previous = TimeSpan.Zero;
		foreach (var mark in marks)
		{
			if (mark.At <= previous)
			{
				continue;
			}

			steps.Add(new AnimationStep(previous, mark.At, mark.Label ?? StepLabel(steps.Count + 1), mark.From, mark.To));
			previous = mark.At;
		}

		// A block that plays nothing, as a preset with nothing to play leaves it, has no step.
		if (duration > previous || (steps.Count == 0 && tracks.Count > 0))
		{
			steps.Add(new AnimationStep(previous, duration, StepLabel(steps.Count + 1), null, null));
		}

		return new DiagramAnimation
		{
			Duration = duration,
			Loop = _loop,
			Hold = Hold,
			Intro = Intro(steps),
			Tracks = tracks,
			Steps = steps,
			Problems = [.. ByPosition(_problems)],
		};
	}

	/// <summary><paramref name="problems"/> by line and then column, in the order reported where both are equal.</summary>
	private static List<AnimationProblem> ByPosition(List<AnimationProblem> problems)
	{
		var sorted = new List<AnimationProblem>(problems);
		Layout.Dagre.JsSort.Sort(sorted, (a, b) => a.Line != b.Line ? a.Line.CompareTo(b.Line) : a.Column.CompareTo(b.Column));
		return sorted;
	}

	/// <summary>
	/// The block's <c>intro</c>, or the expansion's when it gives none. An <c>intro</c> that is not the end of a step
	/// before the last is reported and dropped.
	/// </summary>
	private TimeSpan Intro(List<AnimationStep> steps)
	{
		var intro = _intro ?? _expandedIntro;
		if (intro <= TimeSpan.Zero)
		{
			return TimeSpan.Zero;
		}

		for (var i = 0; i + 1 < steps.Count; i++)
		{
			if (steps[i].End == intro)
			{
				return intro;
			}
		}

		if (_introNode is { } node)
		{
			var earlier = new List<string>();
			for (var i = 0; i + 1 < steps.Count; i++)
			{
				earlier.Add(AnimationGrammar.Seconds(steps[i].End));
			}

			var ends = string.Join(", ", earlier);
			Report(
				AnimationProblemCode.InvalidValue,
				node,
				ends.Length == 0
					? "the animation has one step, so it has no intro: remove intro"
					: $"intro is {AnimationGrammar.Seconds(intro)}, which is not the end of a step before the last: write one of {ends}, or 0s for no intro");
		}

		return TimeSpan.Zero;
	}

	private static AnimationTrack ToTrack(TrackDraft draft)
	{
		AnimationTravel? resolved = null;
		if (draft.Travel is { } travel)
		{
			resolved = new AnimationTravel(
				draft.Begin,
				travel.Duration,
				travel.Ease,
				travel.Dot,
				travel.Highlight is { } h ? new AnimationHighlight(h.Width, h.Opacity, h.Resolved) : null)
			{
				Token = travel.Token,
				Becomes = travel.Becomes,
				Ends = travel.Ends,
				Stream = travel.Stream,
				Link = travel.Link,
			};
		}

		return new()
		{
			Id = draft.Id,
			Target = draft.Target!,
			Elements = [.. draft.Elements],
			Reversed = [.. draft.Reversed],
			Property = draft.Property,
			Keyframes = KeyframesOf(draft.Keys),
			Travel = resolved,
			Begin = draft.Begin,
			End = draft.End,
		};
	}

	private static AnimationKeyframe[] KeyframesOf(List<KeyDraft> keys)
	{
		var keyframes = new AnimationKeyframe[keys.Count];
		for (var i = 0; i < keys.Count; i++)
		{
			keyframes[i] = new AnimationKeyframe(keys[i].Time, keys[i].Value, keys[i].Ease);
		}

		return keyframes;
	}

	private static string StepLabel(int number) => "Step " + number.ToString(CultureInfo.InvariantCulture);

	private static TimeSpan Max(TimeSpan a, TimeSpan b) => a > b ? a : b;

	private static string Name(TrackDraft draft) => draft.Id ?? (draft.Target is { } target ? $"the track on '{target}'" : draft.Node.Path);

	private static string Example(AnimationProperty property) => property switch
	{
		AnimationProperty.Translate => "[0, -10]",
		AnimationProperty.Fill or AnimationProperty.Stroke => "\"#d33\"",
		AnimationProperty.Dash => "{ pattern: [9, 5] }",
		AnimationProperty.Scale => "1.2",
		AnimationProperty.StrokeWidth => "2",
		AnimationProperty.Role => "fail",
		AnimationProperty.Badge => "{ text: timeout, as: fail }",
		AnimationProperty.Count => "{ value: 1200, unit: ms }",
		AnimationProperty.Meter => "6/8",
		AnimationProperty.Focus => "on",
		AnimationProperty.Callout => "{ text: pool exhausted, as: fail }",
		AnimationProperty.Group => "{ label: Payments }",
		AnimationProperty.Because => "{ text: table locks }",
		AnimationProperty.Cut or AnimationProperty.Ghost => "true",
		AnimationProperty.Replicas => "3",
		AnimationProperty.Note => "{ text: 38 ms }",
		AnimationProperty.Sweep => "2024-01-06",
		AnimationProperty.Move => "Review",
		AnimationProperty.Value => "75",
		AnimationProperty.Text => "Alex",
		AnimationProperty.Caret => "4",
		_ => "1",
	};

	/// <summary>The text of a scalar, as JavaScript's <c>String</c> writes a number or a boolean, or <c>null</c> for a collection or null.</summary>
	private static string? Scalar(MermaidValue value) => value.Kind switch
	{
		MermaidValueKind.String => value.String,
		MermaidValueKind.Number or MermaidValueKind.Boolean => PreambleParser.ToJsString(value),
		_ => null,
	};

	private static double? Number(MermaidValue value) =>
		value.Kind == MermaidValueKind.Number && double.IsFinite(value.Number) ? value.Number : null;

	private static string Describe(MermaidValue value) => Scalar(value) is { } text ? $"'{text}'" : $"a {Kind(value)}";

	private static string Kind(MermaidValue value) => value.Kind switch
	{
		MermaidValueKind.Mapping => "map",
		MermaidValueKind.Sequence => "list",
		MermaidValueKind.Null => "null",
		MermaidValueKind.Boolean => "boolean",
		MermaidValueKind.Number => "number",
		_ => "string",
	};

	private void Report(AnimationProblemCode code, Node at, string message, string? suggestion = null, bool onKey = false)
	{
		var span = onKey ? at.KeySpan : at.Span;
		var severity = code is AnimationProblemCode.OptionNotApplicable or AnimationProblemCode.OverlappingTracks
			? DiagnosticSeverity.Warning
			: DiagnosticSeverity.Error;
		_problems.Add(new AnimationProblem(code, severity, message, span.Line, span.Column, span.Length, at.Path.Length == 0 ? null : at.Path, suggestion));
	}

	private Node? Entry(Node map, string key)
	{
		var index = map.Value.IndexOfKey(key);
		return index < 0 ? null : EntryNode(map, index).Node;
	}

	private List<(string Key, Node Node)> Entries(Node map)
	{
		var entries = new List<(string Key, Node Node)>(map.Value.Entries.Count);
		for (var i = 0; i < map.Value.Entries.Count; i++)
		{
			entries.Add(EntryNode(map, i));
		}

		return entries;
	}

	private (string Key, Node Node) EntryNode(Node map, int index)
	{
		var entry = map.Value.EntryAt(index);
		var key = entry.Key;
		var value = entry.Value;
		var path = map.Path.Length == 0 ? key : $"{map.Path}.{key}";
		var span = _spans?.Value(map.Value, index) ?? default;
		var keySpan = _spans?.Key(map.Value, index) ?? default;
		return (key, new Node(value, span, path, keySpan));
	}

	private Node Item(Node list, int index) => new(
		list.Value.Items[index],
		_spans?.Item(list.Value, index) ?? default,
		$"{list.Path}[{index.ToString(CultureInfo.InvariantCulture)}]");

	/// <summary>A value of the block with its place: its span, the span of its key when it is a mapping entry, and its path.</summary>
	private readonly struct Node(MermaidValue value, YamlSpan span, string path, YamlSpan keySpan = default)
	{
		public MermaidValue Value { get; init; } = value;

		public YamlSpan Span { get; } = span;

		public string Path { get; } = path;

		public YamlSpan KeySpan { get; } = keySpan;
	}

	/// <summary>A time and where the source wrote it.</summary>
	private readonly struct TimeRef(AnimationTime time, Node node)
	{
		public AnimationTime Time { get; } = time;

		public Node Node { get; } = node;
	}

	private sealed class TrackDraft(Node node)
	{
		public Node Node { get; } = node;

		public string? Id { get; set; }

		public string? Target { get; set; }

		public Node TargetNode { get; set; }

		public AnimationProperty Property { get; set; }

		public Node? PropertyNode { get; set; }

		public List<AnimationElement> Elements { get; } = [];

		/// <summary>The elements a travel runs backwards, as a reply.</summary>
		public List<AnimationElement> Reversed { get; } = [];

		public List<KeyDraft> Keys { get; } = [];

		public TravelDraft? Travel { get; set; }

		public List<(TrackDraft Track, TimeRef Time)> Dependencies { get; } = [];

		/// <summary>Whether a problem dropped the track's times, so a reference to it drops its referrer too.</summary>
		public bool Failed { get; set; }

		public bool Resolved { get; set; }

		/// <summary>Whether the track plays. A track whose target names nothing still has times other tracks can reference.</summary>
		public bool Plays { get; set; } = true;

		public TimeSpan Begin { get; set; }

		public TimeSpan End { get; set; }

		/// <summary>The times the track's begin and end depend on.</summary>
		public List<TimeRef> Times()
		{
			if (Travel is { } travel)
			{
				return [travel.Begin];
			}

			var times = new List<TimeRef>(Keys.Count);
			foreach (var key in Keys)
			{
				times.Add(key.At);
			}

			return times;
		}
	}

	private sealed class KeyDraft(TimeRef at, AnimationValue value, AnimationEase ease)
	{
		public TimeRef At { get; } = at;

		public AnimationValue Value { get; } = value;

		public AnimationEase Ease { get; } = ease;

		public TimeSpan Time { get; set; }

		public bool Dropped { get; set; }
	}

	private sealed class TravelDraft(TimeRef begin, TimeSpan duration, AnimationEase ease, AnimationDot? dot, HighlightDraft? highlight)
	{
		public TimeRef Begin { get; } = begin;

		public TimeSpan Duration { get; } = duration;

		public AnimationEase Ease { get; } = ease;

		public AnimationDot? Dot { get; } = dot;

		public HighlightDraft? Highlight { get; } = highlight;

		public AnimationToken? Token { get; init; }

		public AnimationToken? Becomes { get; init; }

		public AnimationTravelEnd Ends { get; init; }

		public AnimationStreamRate? Stream { get; init; }

		public AnimationLinkChange? Link { get; init; }
	}

	private sealed class HighlightDraft(double width, double opacity, TimeRef? until)
	{
		public double Width { get; } = width;

		public double Opacity { get; } = opacity;

		public TimeRef? Until { get; } = until;

		public TimeSpan Resolved { get; set; }
	}

	private sealed class MarkDraft(TimeSpan at, string? label, string? from, string? to)
	{
		public TimeSpan At { get; } = at;

		public string? Label { get; } = label;

		public string? From { get; } = from;

		public string? To { get; } = to;
	}

	/// <summary>An ending of <c>endings</c>: its name and role, and its own steps, tracks and marks, any of which may be missing.</summary>
	private sealed class EndingDraft(string name, AnimationRole? role, Node? steps, Node? tracks, Node? marks)
	{
		public string Name { get; } = name;

		public AnimationRole? Role { get; } = role;

		public Node? Steps { get; } = steps;

		public Node? Tracks { get; } = tracks;

		public Node? Marks { get; } = marks;
	}
}
