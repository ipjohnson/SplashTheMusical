namespace SplashTheMusical.Animations;

/// <summary>
/// The block's <c>highlights</c>: standing highlights that hold for the whole animation, expanded into tracks that move
/// in whole cycles over the loop, from the intro's end to the cycle's end, so the loop restarts on the value it ends on.
/// </summary>
internal sealed partial class AnimationReader
{
	private static readonly string[] HighlightKinds = BuildHighlightKinds();
	private static string[] BuildHighlightKinds() => ["node", "path", "flow"];
	private static readonly string[] StandingKeys = [.. HighlightKinds, "as"];

	/// <summary>The cycle of a highlights-only block, which no step gives a length.</summary>
	internal static readonly TimeSpan HighlightLoop = TimeSpan.FromSeconds(4);

	/// <summary>The length a highlight's breath or sheen takes, rounded so the loop holds whole cycles of it.</summary>
	internal static readonly TimeSpan HighlightCycle = TimeSpan.FromSeconds(2);

	/// <summary>The scale a <c>node</c> highlight breathes out to at the middle of each cycle.</summary>
	internal const double HighlightBreath = 1.05;

	/// <summary>How far a <c>node</c> highlight pulls an element with a direction out at the middle of each cycle.</summary>
	internal const double HighlightPull = 10;

	private const string PullOnlyRole = "a pie's slice is pulled out rather than ringed, so 'as' shows nothing on it: remove as";

	/// <summary>The role a <c>node</c> or <c>path</c> highlight without <c>as</c> takes, the look's colour of <c>active</c>.</summary>
	internal const AnimationRole HighlightAccent = AnimationRole.Info;

	/// <summary>
	/// <paramref name="expansion"/> with the tracks of <paramref name="highlights"/> after its own, which replace each of
	/// its tracks of the same property whose elements they all name, but a travel. Without steps, the highlights alone,
	/// over the block's <c>duration</c> or <see cref="HighlightLoop"/>, with one mark at its end that the caption of the
	/// first highlight that lights something labels.
	/// </summary>
	private Expansion? Highlight(Expansion? expansion, Node highlights, BlockParts parts)
	{
		var end = expansion?.End ?? TimeSpan.Zero;
		if (_duration is { } duration && duration > end)
		{
			end = duration;
		}

		if (end <= TimeSpan.Zero)
		{
			end = HighlightLoop;
		}

		var intro = _intro ?? (parts.Marks is null ? expansion?.Intro ?? TimeSpan.Zero : TimeSpan.Zero);
		if (intro >= end)
		{
			intro = TimeSpan.Zero;
		}

		var loop = end - intro;
		var cycles = Math.Max(1, (int)Math.Round(loop.TotalSeconds / HighlightCycle.TotalSeconds));
		var lit = new List<GeneratedTrack>();
		var taken = new HashSet<(string, AnimationProperty)>();
		string? caption = null;
		var pointRoleShown = false;
		var pointRoleUnshown = false;
		for (var i = 0; i < highlights.Value.Items.Count; i++)
		{
			_checkpoint.Check();
			var before = lit.Count;
			var fromPoint = i < parts.PointHighlights;
			var read = ReadHighlight(Item(highlights, i), intro, end, cycles, lit, taken, fromPoint, out var roleShown);
			if (lit.Count > before && caption is null && !string.IsNullOrWhiteSpace(read))
			{
				caption = read;
			}

			if (fromPoint && roleShown is { } shown)
			{
				pointRoleShown |= shown;
				pointRoleUnshown |= !shown;
			}
		}

		if (parts.RoleNode is { } roleNode && pointRoleUnshown && !pointRoleShown)
		{
			Report(AnimationProblemCode.OptionNotApplicable, roleNode, PullOnlyRole, onKey: true);
		}

		if (lit.Count == 0)
		{
			return expansion;
		}

		if (expansion is null)
		{
			List<Node> marks = caption is null
				? []
				: [new Node(MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["at"] = Time(end), ["label"] = MermaidValue.FromString(caption) }), highlights.Span, highlights.Path)];
			return new Expansion(lit, marks, TimeSpan.Zero, end: end);
		}

		var kept = new List<GeneratedTrack>();
		foreach (var g in expansion.Tracks)
		{
			if (!lit.Exists(h => h.Property != AnimationProperty.Travel && h.Property == g.Property && Holds(h.Elements, g.Elements)))
			{
				kept.Add(g);
			}
		}

		kept.AddRange(lit);
		return new Expansion(kept, expansion.Marks, expansion.Intro, expansion.Shared, expansion.End);
	}

	/// <summary>
	/// Adds the tracks of one highlight to <paramref name="lit"/>, and returns its caption: the labels of the elements a
	/// <c>node</c>, <c>biggest</c> or <c>lowest</c> picks, or "from → to" with the labels of the ends of a <c>path</c> or
	/// a <c>flow</c>. <paramref name="roleShown"/> is whether its <c>as</c> lights anything, or <c>null</c> when it has
	/// none or picks nothing. A highlight the point wrote leaves the report of an <c>as</c> that lights nothing to its
	/// caller, because the block's <c>as</c> is the one to remove.
	/// </summary>
	private string? ReadHighlight(Node item, TimeSpan intro, TimeSpan end, int cycles, List<GeneratedTrack> lit, HashSet<(string, AnimationProperty)> taken, bool fromPoint, out bool? roleShown)
	{
		roleShown = null;
		// A highlight the data picks is written alone, such as - lowest, or with as, such as { lowest: true, as: fail }.
		if (item.Value is { Kind: MermaidValueKind.String, String: "biggest" or "lowest" } picked)
		{
			item = item with { Value = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { [picked.String] = MermaidValue.FromString("true") }) };
		}

		if (item.Value.Kind != MermaidValueKind.Mapping)
		{
			Report(AnimationProblemCode.InvalidValue, item, $"{Describe(item.Value)} is not a highlight: write node, path or flow and a target, such as flow: A -> B -> C");
			return null;
		}

		string? kind = null;
		Node target = default;
		AnimationRole? role = null;
		Node roleNode = default;
		foreach (var (key, node) in Entries(item))
		{
			switch (key)
			{
				case "node" or "path" or "flow" when kind is null:
					(kind, target) = (key, node);
					break;
				case "node" or "path" or "flow":
					Report(AnimationProblemCode.InvalidValue, node, $"a highlight is one of node, path or flow, and this one is already {kind}: write {key} as a highlight of its own", onKey: true);
					break;
				case "as":
					role = ReadRole(node, "a highlight");
					roleNode = node;
					break;
				case "biggest" or "lowest" when kind is null && Ranked(key).Count > 0:
					(kind, target) = (key, node);
					break;
				case "biggest" or "lowest":
					Report(
						AnimationProblemCode.PropertyNotApplicable,
						node,
						$"the {_scope.TypeName} diagram has no data for {key} to pick: write node, path or flow",
						onKey: true);
					kind ??= key;
					break;
				default:
					Report(
						AnimationProblemCode.InvalidValue,
						node,
						$"'{key}' is not a key of a highlight: write one of {string.Join(", ", StandingKeys)}",
						Suggestions.Closest(key, StandingKeys),
						onKey: true);
					break;
			}
		}

		if (kind is null)
		{
			Report(AnimationProblemCode.InvalidValue, item, "a highlight names node, path or flow: write node: API, path: A -> B or flow: A -> B");
			return null;
		}

		if (kind is "biggest" or "lowest" && Ranked(kind).Count == 0)
		{
			return null;
		}

		var loop = end - intro;
		var ringed = new List<ScopeElement>();
		var pullsOnly = false;
		var lights = false;
		string? way = null;
		switch (kind)
		{
			case "node" or "biggest" or "lowest":
				// The data picks nodes, which breathe, or links, such as a sankey diagram's flows, which light as a path does.
				var drafts = kind == "node"
					? ReadTargets(target, "node", null)
					: RankedTargets(kind, links: false);
				if (kind != "node")
				{
					ringed.AddRange(Ranked(kind));
					var links = RankedTargets(kind, links: true);
					lights |= links.Count > 0;
					LightPath(links);
				}

				foreach (var draft in drafts)
				{
					var ringable = new List<ScopeElement>();
					foreach (var e in draft.Elements)
					{
						if (e.Element.Kind is AnimationElementKind.Node or AnimationElementKind.Group or AnimationElementKind.Participant)
						{
							ringable.Add(e);
						}
					}

					var nodes = new TargetDraft(draft.Target, ringable);
					if (nodes.Elements.Count == 0)
					{
						Report(AnimationProblemCode.PropertyNotApplicable, target, $"'{draft.Target}' names no node, subgraph or participant: a node highlight rings one, so write path or flow for a link");
						continue;
					}

					if (kind == "node")
					{
						ringed.AddRange(nodes.Elements);
					}

					// A pie's slice pulls out and takes no role, because its ring would cross the rest of the chart.
					var lightable = new List<ScopeElement>();
					foreach (var e in nodes.Elements)
					{
						if (e.PullOnly)
						{
							pullsOnly = true;
						}
						else
						{
							lightable.Add(e);
						}
					}

					if (lightable.Exists(e => Takes(e.Element.Kind, AnimationProperty.Role)))
					{
						lights = true;
						Lit(nodes.Of(lightable), AnimationProperty.Role, target, taken, lit, b => b.Key(TimeSpan.Zero, RoleValue(role ?? HighlightAccent), null));
					}

					// A participant's boxes are one layer of the manifest, which scales about one centre where the stylesheet
					// scales each box about its own, so a participant keeps its ring without the breath.
					var still = new List<ScopeElement>();
					foreach (var e in nodes.Elements)
					{
						if (e.Element.Kind != AnimationElementKind.Participant && e.Pull is null)
						{
							still.Add(e);
						}
					}

					var breathing = nodes.Of(still);
					Lit(breathing, AnimationProperty.Scale, target, taken, lit, b =>
					{
						b.Key(intro, MermaidValue.FromNumber(1), null);
						for (var k = 0; k < cycles; k++)
						{
							var (start, length) = Part(intro, loop, k, cycles);
							b.Key(Add(start, Half(length)), MermaidValue.FromNumber(HighlightBreath), "ease-in-out");
							b.Key(Add(start, length), MermaidValue.FromNumber(1), "ease-in-out");
						}
					});

					// An element that pulls out, such as a pie's slice or a quadrant chart's point, moves out along its direction
					// and back each cycle.
					foreach (var pulled in nodes.Elements)
					{
						if (pulled.Pull is not { } pull)
						{
							continue;
						}

						var (x, y) = pull;
						Lit(new TargetDraft(TargetOf(pulled), [pulled]), AnimationProperty.Translate, target, taken, lit, b =>
						{
							b.Key(intro, Point(0, 0), null);
							for (var k = 0; k < cycles; k++)
							{
								var (start, length) = Part(intro, loop, k, cycles);
								b.Key(Add(start, Half(length)), Point(Math.Round(x * HighlightPull, 3), Math.Round(y * HighlightPull, 3)), "ease-in-out");
								b.Key(Add(start, length), Point(0, 0), "ease-in-out");
							}
						});
					}
				}

				break;
			case "path":
				var path = ReadTargets(target, "path", ActionKind.Travel);
				way = Way(path);
				LightPath(path);
				break;
			default:
				var flow = ReadTargets(target, "flow", ActionKind.Flow);
				way = Way(flow);
				foreach (var hop in flow)
				{
					if (role is { } named)
					{
						Lit(hop, AnimationProperty.Role, target, taken, lit, b => b.Key(TimeSpan.Zero, RoleValue(named), null));
					}

					var patterns = Math.Max(1, Math.Round(FlowSpeed * loop.TotalSeconds / (FlowDash + FlowGap)));
					Lit(hop, AnimationProperty.Dash, target, taken, lit, b =>
					{
						b.Key(intro, Dash(0), null);
						b.Key(end, Dash((hop.Reply ? 1 : -1) * patterns * (FlowDash + FlowGap)), "linear");
					});
				}

				break;
		}

		if (way is not null)
		{
			return way;
		}

		if (role is not null && (lights || pullsOnly))
		{
			roleShown = lights;
			if (!lights && !fromPoint)
			{
				Report(AnimationProblemCode.PropertyNotApplicable, roleNode, PullOnlyRole, onKey: true);
			}
		}

		var labels = new List<string>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var element in ringed)
		{
			var label = PickedLabel(element);
			if (label.Length > 0 && seen.Add(label))
			{
				labels.Add(label);
			}
		}

		return string.Join(", ", labels);

		// The links lit in the role's colour, and a sheen that runs the hops one after another in each cycle, each lit
		// until the cycle ends.
		void LightPath(List<TargetDraft> hops)
		{
			foreach (var hop in hops)
			{
				Lit(hop, AnimationProperty.Role, target, taken, lit, b => b.Key(TimeSpan.Zero, RoleValue(role ?? HighlightAccent), null));
			}

			var sheen = new List<TargetDraft>();
			foreach (var hop in hops)
			{
				if (taken.Add((hop.Target, AnimationProperty.Travel)))
				{
					sheen.Add(hop);
				}
			}

			for (var k = 0; k < cycles && sheen.Count > 0; k++)
			{
				var (start, length) = Part(intro, loop, k, cycles);
				for (var h = 0; h < sheen.Count; h++)
				{
					var (begin, span) = Part(start, length, h, sheen.Count);
					if (TravelBuilder(sheen[h], target, begin, span, dot: false, until: Add(start, length)).ToTrack() is { } track)
					{
						lit.Add(track);
					}
				}
			}
		}
	}

	/// <summary>
	/// "from → to" with the labels of the ends of <paramref name="hops"/>: the start of the first, a route's first node,
	/// and the end of the last, a route's last node.
	/// </summary>
	private string? Way(List<TargetDraft> hops)
	{
		if (hops.Count == 0)
		{
			return null;
		}

		var from = hops[0].Route?.First.Label ?? NodeLabel(hops[0].Ends.From);
		var to = hops[^1].Route?.Last.Label ?? NodeLabel(hops[^1].Ends.To);
		return from.Length == 0 || to.Length == 0 ? null : $"{from} → {to}";
	}

	/// <summary>The label of an element a highlight picks, or "from → to" for a link without one.</summary>
	private string PickedLabel(ScopeElement element) =>
		element.Label.Trim().Length > 0 || !IsLink(element) || element.From is null || element.To is null
			? element.Label.Trim()
			: $"{NodeLabel(element.From)} → {NodeLabel(element.To)}";

	private static MermaidValue Point(double x, double y) => MermaidValue.FromItems([MermaidValue.FromNumber(x), MermaidValue.FromNumber(y)]);

	private static bool IsLink(ScopeElement element) => element.Element.Kind is AnimationElementKind.Edge or AnimationElementKind.Message;

	/// <summary>The elements the data picks for <c>biggest</c> or <c>lowest</c>, or none when the type has no data.</summary>
	private IReadOnlyList<ScopeElement> Ranked(string kind) => kind == "lowest" ? _scope.Lowest : _scope.Biggest;

	/// <summary>A target of each element <see cref="Ranked"/> picks that is a link, or of each that is not.</summary>
	private List<TargetDraft> RankedTargets(string kind, bool links)
	{
		var targets = new List<TargetDraft>();
		foreach (var e in Ranked(kind))
		{
			if (IsLink(e) == links)
			{
				targets.Add(new TargetDraft(TargetOf(e), [e]));
			}
		}

		return targets;
	}

	/// <summary>Whether <paramref name="all"/> holds every one of <paramref name="elements"/>.</summary>
	private static bool Holds(IReadOnlyList<AnimationElement> all, IReadOnlyList<AnimationElement> elements)
	{
		foreach (var element in elements)
		{
			var held = false;
			foreach (var other in all)
			{
				if (EqualityComparer<AnimationElement>.Default.Equals(other, element))
				{
					held = true;
					break;
				}
			}

			if (!held)
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>A track of <paramref name="property"/> on <paramref name="target"/>, unless a highlight before this one gave it one.</summary>
	private static void Lit(TargetDraft target, AnimationProperty property, Node origin, HashSet<(string, AnimationProperty)> taken, List<GeneratedTrack> lit, Action<TrackBuilder> keys)
	{
		var elements = Taking(target, property);
		if (elements.Count == 0 || !taken.Add((target.Target, property)))
		{
			return;
		}

		var builder = new TrackBuilder(target.Target, property, origin, elements);
		keys(builder);
		if (builder.ToTrack() is { } track)
		{
			lit.Add(track);
		}
	}
}
