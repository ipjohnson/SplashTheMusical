namespace SplashTheMusical.Config;

/// <summary>
/// The <c>dread</c> block of the config: the settings of STM's own layouts <c>dread</c> and <c>dread.levels</c>.
/// mermaid.js has no such block and drops it. A host's site config, the front matter, a directive and
/// <see cref="MermaidOptions.LockedKeys"/> treat it as any other block.
/// </summary>
public sealed class DreadConfig
{
	/// <summary>The block's key in the config.</summary>
	internal const string Key = "dread";

	private const string CompactionKey = "compaction";

	private const string LevelsKey = "levels";

	private const string JoinTargetsKey = "joinTargets";

	private const string CollapseKey = "collapse";

	private const string SeparationKey = "separation";

	private const string CentreKey = "centre";

	private const string InLineKey = "inLine";

	private const string NarrowKey = "narrow";

	private const string PackKey = "pack";

	private const string TrunkKey = "trunk";

	/// <summary>
	/// The block as a diagram may set it: its numbers under the keys the block has, and nothing else, so no text of a
	/// diagram's reaches the config through it.
	/// </summary>
	internal static MermaidValue Sanitize(MermaidValue block)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		if (block[CompactionKey] is { Kind: MermaidValueKind.Number } compaction)
		{
			entries[CompactionKey] = compaction;
		}

		if (block[JoinTargetsKey] is { Kind: MermaidValueKind.Boolean } joinTargets)
		{
			entries[JoinTargetsKey] = joinTargets;
		}

		if (block[SeparationKey] is { Kind: MermaidValueKind.Number } separation)
		{
			entries[SeparationKey] = separation;
		}

		if (block[CentreKey] is { Kind: MermaidValueKind.Boolean } centre)
		{
			entries[CentreKey] = centre;
		}

		if (block[InLineKey] is { Kind: MermaidValueKind.Boolean } inLine)
		{
			entries[InLineKey] = inLine;
		}

		if (block[NarrowKey] is { Kind: MermaidValueKind.Boolean } narrow)
		{
			entries[NarrowKey] = narrow;
		}

		if (block[PackKey] is { Kind: MermaidValueKind.Boolean } pack)
		{
			entries[PackKey] = pack;
		}

		if (block[TrunkKey] is { Kind: MermaidValueKind.Number } trunk)
		{
			entries[TrunkKey] = trunk;
		}

		if (block[LevelsKey] is { Kind: MermaidValueKind.Mapping } levels)
		{
			entries[LevelsKey] = DreadLevelsConfig.Sanitize(levels);
		}

		if (block[CollapseKey] is { Kind: MermaidValueKind.Mapping } collapse)
		{
			entries[CollapseKey] = DreadCollapseConfig.Sanitize(collapse);
		}

		return MermaidValue.FromEntries(entries);
	}

	/// <summary>The block a config without one has, which sets nothing.</summary>
	internal static DreadConfig Default { get; } = new();

	/// <summary>
	/// How readily edges that leave one node with one line style share a line, from 0, never, to 1, over one rank. A
	/// value under 0 is 0 and a value over 1 is 1. Null is 0.
	/// </summary>
	public double? Compaction { get; init; }

	/// <summary>
	/// Whether the edges that enter one node from one side, with one line style and no label, come together on one line
	/// before the node and enter it at one port, with the layout <c>dread</c>. Null is false.
	/// </summary>
	public bool? JoinTargets { get; init; }

	/// <summary>
	/// The room between two lines that run side by side, with the layout <c>dread.next</c>: between the ends on one
	/// side of a node, between two edges that pass a rank, and between the tracks of a gap. Null, a negative value and
	/// a value that is not finite are 24. 0 keeps the spacings mermaid 13's <c>layered</c> has.
	/// </summary>
	public double? Separation { get; init; }

	/// <summary>
	/// Whether a parent stands over the middle of its children, with the layout <c>dread.next</c>, where that gives a
	/// group more straight edges, or as many in no more room. Null is true. False leaves it over its middle child, as mermaid 13's
	/// <c>layered</c> does.
	/// </summary>
	public bool? Centre { get; init; }

	/// <summary>
	/// Whether the ends that share out one side of a node settle where the most of them are in line with their edges,
	/// with the layout <c>dread.next</c>, where that costs a group no straight edge and no room. Null is true. False leaves them at the mean of the places they ask for, as
	/// mermaid 13's <c>layered</c> does.
	/// </summary>
	public bool? InLine { get; init; }

	/// <summary>
	/// Whether a group takes a one-sided layout, each node in line with one neighbour, where that is a fifth smaller
	/// and costs it no straight edge, with the layout <c>dread.next</c>. Null is true. False keeps each node between
	/// its neighbours, as mermaid 13's <c>layered</c> does.
	/// </summary>
	public bool? Narrow { get; init; }

	/// <summary>
	/// Whether the parts of a diagram, or of a group, that no edge joins are each laid out alone and then set against
	/// each other's outlines, so a small part may stand in a hollow of a larger one, with the layout
	/// <c>dread.next</c>. Null is true. False lays them out as one graph, as mermaid 13's <c>layered</c> does.
	/// </summary>
	public bool? Pack { get; init; }

	/// <summary>
	/// The number of edges that leave one node, with one line style and no label, from which they leave it as one
	/// line, with the layout <c>dread.next</c>. Null and 0 share none. <see cref="Compaction"/> lowers the number,
	/// or 6 without one, down to 2 at 1.
	/// </summary>
	public double? Trunk { get; init; }

	/// <summary>The settings of the layout <c>dread.levels</c>.</summary>
	public DreadLevelsConfig Levels { get; init; } = DreadLevelsConfig.Default;

	/// <summary>Which groups a diagram draws collapsed without its author or its host naming them.</summary>
	public DreadCollapseConfig Collapse { get; init; } = DreadCollapseConfig.Default;

	/// <summary>
	/// The config a mapping holds. A key that is missing, or whose value does not have the property's type, gives a null
	/// property, and a value that is no mapping gives <see cref="Default"/>.
	/// </summary>
	internal static DreadConfig FromValue(MermaidValue? value)
	{
		if (value is not { Kind: MermaidValueKind.Mapping })
		{
			return Default;
		}

		return new()
		{
			Compaction = ConfigValues.ReadNumber(value[CompactionKey]),
			JoinTargets = ConfigValues.ReadBoolean(value[JoinTargetsKey]),
			Separation = ConfigValues.ReadNumber(value[SeparationKey]),
			Centre = ConfigValues.ReadBoolean(value[CentreKey]),
			InLine = ConfigValues.ReadBoolean(value[InLineKey]),
			Narrow = ConfigValues.ReadBoolean(value[NarrowKey]),
			Pack = ConfigValues.ReadBoolean(value[PackKey]),
			Trunk = ConfigValues.ReadNumber(value[TrunkKey]),
			Levels = DreadLevelsConfig.FromValue(value[LevelsKey]),
			Collapse = DreadCollapseConfig.FromValue(value[CollapseKey]),
		};
	}
}

/// <summary>The <c>levels</c> block of <see cref="DreadConfig"/>: the settings of the layout <c>dread.levels</c>.</summary>
public sealed class DreadLevelsConfig
{
	internal static DreadLevelsConfig Default { get; } = new();

	private const string MarginKey = "margin";

	private const string StripKey = "strip";

	/// <summary>The block as a diagram may set it: its numbers under the keys the block has.</summary>
	internal static MermaidValue Sanitize(MermaidValue block)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		if (block[MarginKey] is { Kind: MermaidValueKind.Number } margin)
		{
			entries[MarginKey] = margin;
		}

		if (block[StripKey] is { Kind: MermaidValueKind.Number } strip)
		{
			entries[StripKey] = strip;
		}

		return MermaidValue.FromEntries(entries);
	}

	/// <summary>
	/// The room a group's box keeps clear around its frame in the level that holds it. Null, a negative value and a
	/// value that is not finite are 16.
	/// </summary>
	public double? Margin { get; init; }

	/// <summary>
	/// The room between a frame's border and the stubs on that side, beyond the group's padding. Null, a negative value
	/// and a value that is not finite are 12.
	/// </summary>
	public double? Strip { get; init; }

	internal static DreadLevelsConfig FromValue(MermaidValue? value)
	{
		if (value is not { Kind: MermaidValueKind.Mapping })
		{
			return Default;
		}

		return new()
		{
			Margin = ConfigValues.ReadNumber(value[MarginKey]),
			Strip = ConfigValues.ReadNumber(value[StripKey]),
		};
	}
}

/// <summary>
/// The <c>collapse</c> block of <see cref="DreadConfig"/>: which groups a flowchart draws collapsed by itself. Without
/// the block a group is collapsed only where the source says <c>view: collapsed</c> or the host names it in
/// <see cref="RenderOptions.CollapsedGroups"/>. A group the source gives <c>view: expanded</c> stays open, and a host's
/// groups replace every other choice.
/// </summary>
public sealed class DreadCollapseConfig
{
	internal static DreadCollapseConfig Default { get; } = new();

	private const string DepthKey = "depth";

	private const string OverKey = "over";

	/// <summary>
	/// The depth from which groups are collapsed, where a group no group holds is at depth 1. Null is 1 when
	/// <see cref="Over"/> is set, and no depth without it. A value under 1 is 1.
	/// </summary>
	public double? Depth { get; init; }

	/// <summary>The number of nodes a diagram must have more than for its groups to collapse. Null is 0.</summary>
	public double? Over { get; init; }

	/// <summary>Whether the block collapses anything: it names a depth or a number of nodes.</summary>
	internal bool Set => Depth is not null || Over is not null;

	/// <summary>The block as a diagram may set it: its numbers under the keys the block has.</summary>
	internal static MermaidValue Sanitize(MermaidValue block)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		if (block[DepthKey] is { Kind: MermaidValueKind.Number } depth)
		{
			entries[DepthKey] = depth;
		}

		if (block[OverKey] is { Kind: MermaidValueKind.Number } over)
		{
			entries[OverKey] = over;
		}

		return MermaidValue.FromEntries(entries);
	}

	internal static DreadCollapseConfig FromValue(MermaidValue? value)
	{
		if (value is not { Kind: MermaidValueKind.Mapping })
		{
			return Default;
		}

		return new()
		{
			Depth = ConfigValues.ReadNumber(value[DepthKey]),
			Over = ConfigValues.ReadNumber(value[OverKey]),
		};
	}
}
