namespace SplashTheMusical.Animations;

/// <summary>
/// The block's <c>highlights</c>: standing highlights that hold for the whole animation, expanded into tracks that move
/// in whole cycles over the loop, from the intro's end to the cycle's end, so the loop restarts on the value it ends on.
/// </summary>
internal sealed partial class AnimationReader
{
	private static readonly string[] HighlightKinds = ["node", "path", "flow"];
	private static readonly string[] StandingKeys = [.. HighlightKinds, "as"];

	/// <summary>The cycle of a highlights-only block, which no step gives a length.</summary>
	internal static readonly TimeSpan HighlightLoop = TimeSpan.FromSeconds(4);

	/// <summary>The length a highlight's breath or sheen takes, rounded so the loop holds whole cycles of it.</summary>
	internal static readonly TimeSpan HighlightCycle = TimeSpan.FromSeconds(2);

	/// <summary>The scale a <c>node</c> highlight breathes out to at the middle of each cycle.</summary>
	internal const double HighlightBreath = 1.05;

	/// <summary>How far a <c>node</c> highlight pulls an element with a direction out at the middle of each cycle.</summary>
	internal const double HighlightPull = 10;

	/// <summary>The role a <c>node</c> or <c>path</c> highlight without <c>as</c> takes, the look's colour of <c>active</c>.</summary>
	internal const AnimationRole HighlightAccent = AnimationRole.Info;

	/// <summary>
	/// <paramref name="expansion"/> with the tracks of <paramref name="highlights"/> after its own, which replace each of
	/// its tracks of the same property whose elements they all name, but a travel. Without steps, the highlights alone,
	/// over the block's <c>duration</c> or <see cref="HighlightLoop"/>.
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
		for (var i = 0; i < highlights.Value.Items.Count; i++)
		{
			_checkpoint.Check();
			ReadHighlight(Item(highlights, i), intro, end, cycles, lit, taken);
		}

		if (lit.Count == 0)
		{
			return expansion;
		}

		if (expansion is null)
		{
			return new Expansion(lit, [], TimeSpan.Zero, End: end);
		}

		var kept = expansion.Tracks
			.Where(g => !lit.Exists(h => h.Property != AnimationProperty.Travel && h.Property == g.Property && g.Elements.All(h.Elements.Contains)))
			.ToList();
		kept.AddRange(lit);
		return expansion with { Tracks = kept };
	}

	private void ReadHighlight(Node item, TimeSpan intro, TimeSpan end, int cycles, List<GeneratedTrack> lit, HashSet<(string, AnimationProperty)> taken)
	{
		// A highlight the data picks is written alone, such as - lowest, or with as, such as { lowest: true, as: fail }.
		if (item.Value is { Kind: MermaidValueKind.String, String: "biggest" or "lowest" } picked)
		{
			item = item with { Value = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { [picked.String] = MermaidValue.FromString("true") }) };
		}

		if (item.Value.Kind != MermaidValueKind.Mapping)
		{
			Report(AnimationProblemCode.InvalidValue, item, $"{Describe(item.Value)} is not a highlight: write node, path or flow and a target, such as flow: A -> B -> C");
			return;
		}

		string? kind = null;
		Node target = default;
		AnimationRole? role = null;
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
			return;
		}

		if (kind is "biggest" or "lowest" && Ranked(kind).Count == 0)
		{
			return;
		}

		var loop = end - intro;
		switch (kind)
		{
			case "node" or "biggest" or "lowest":
				// The data picks nodes, which breathe, or links, such as a sankey diagram's flows, which light as a path does.
				var drafts = kind == "node"
					? ReadTargets(target, "node", null)
					: [.. Ranked(kind).Where(e => !IsLink(e)).Select(e => new TargetDraft(TargetOf(e), [e]))];
				if (kind != "node")
				{
					LightPath([.. Ranked(kind).Where(IsLink).Select(e => new TargetDraft(TargetOf(e), [e]))]);
				}

				foreach (var draft in drafts)
				{
					var nodes = new TargetDraft(draft.Target, draft.Elements.Where(e => e.Element.Kind is AnimationElementKind.Node or AnimationElementKind.Group or AnimationElementKind.Participant).ToList());
					if (nodes.Elements.Count == 0)
					{
						Report(AnimationProblemCode.PropertyNotApplicable, target, $"'{draft.Target}' names no node, subgraph or participant: a node highlight rings one, so write path or flow for a link");
						continue;
					}

					if (nodes.Elements.Exists(e => Takes(e.Element.Kind, AnimationProperty.Role)))
					{
						Lit(nodes, AnimationProperty.Role, target, taken, lit, b => b.Key(TimeSpan.Zero, RoleValue(role ?? HighlightAccent), null));
					}

					// A participant's boxes are one layer of the manifest, which scales about one centre where the stylesheet
					// scales each box about its own, so a participant keeps its ring without the breath.
					var breathing = nodes with { Elements = nodes.Elements.Where(e => e.Element.Kind != AnimationElementKind.Participant && e.Pull is null).ToList() };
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
					foreach (var pulled in nodes.Elements.Where(e => e.Pull is not null))
					{
						var (x, y) = pulled.Pull!.Value;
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
				LightPath(ReadTargets(target, "path", ActionKind.Travel));
				break;
			default:
				foreach (var hop in ReadTargets(target, "flow", ActionKind.Flow))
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

		// The links lit in the role's colour, and a sheen that runs the hops one after another in each cycle, each lit
		// until the cycle ends.
		void LightPath(List<TargetDraft> hops)
		{
			foreach (var hop in hops)
			{
				Lit(hop, AnimationProperty.Role, target, taken, lit, b => b.Key(TimeSpan.Zero, RoleValue(role ?? HighlightAccent), null));
			}

			var sheen = hops.Where(h => taken.Add((h.Target, AnimationProperty.Travel))).ToList();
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

	private static MermaidValue Point(double x, double y) => MermaidValue.FromItems([MermaidValue.FromNumber(x), MermaidValue.FromNumber(y)]);

	private static bool IsLink(ScopeElement element) => element.Element.Kind is AnimationElementKind.Edge or AnimationElementKind.Message;

	/// <summary>The elements the data picks for <c>biggest</c> or <c>lowest</c>, or none when the type has no data.</summary>
	private IReadOnlyList<ScopeElement> Ranked(string kind) => kind == "lowest" ? _scope.Lowest : _scope.Biggest;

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
