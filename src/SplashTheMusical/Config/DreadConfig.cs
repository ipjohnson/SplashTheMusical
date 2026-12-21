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

		if (block[LevelsKey] is { Kind: MermaidValueKind.Mapping } levels)
		{
			entries[LevelsKey] = DreadLevelsConfig.Sanitize(levels);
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

	/// <summary>The settings of the layout <c>dread.levels</c>.</summary>
	public DreadLevelsConfig Levels { get; init; } = DreadLevelsConfig.Default;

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
			Levels = DreadLevelsConfig.FromValue(value[LevelsKey]),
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
