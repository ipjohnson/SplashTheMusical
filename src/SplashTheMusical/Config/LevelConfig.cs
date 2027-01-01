namespace SplashTheMusical.Config;

/// <summary>
/// The config block of a diagram type drawn one level at a time, whose key is the type's id, such as <c>openapi</c> or
/// <c>data</c>: the level a static drawing shows, the size of its frame, and for a type drawn as an outline its view and
/// its open rows. mermaid.js has no such block and drops it. A
/// host's site config, the front matter, a directive and <see cref="MermaidOptions.LockedKeys"/> treat it as any other
/// block.
/// </summary>
internal sealed class LevelConfig
{
	internal const string OpenKey = "open";

	/// <summary>The <see cref="View"/> that draws a level with its rows open in place, which a type drawn as an outline has by default.</summary>
	internal const string OutlineView = "outline";

	/// <summary>The <see cref="View"/> that draws one level alone.</summary>
	internal const string LevelsView = "levels";

	private const string FocusKey = "focus";

	private const string ViewKey = "view";

	private const string WidthKey = "width";

	private const string HeightKey = "height";

	private const string RowsKey = "rows";

	/// <summary>The block a config without one has, which sets nothing.</summary>
	internal static LevelConfig Default { get; } = new();

	/// <summary>
	/// The level drawn, as a trail such as <see cref="RenderOptions.Focus"/> takes, which a render's own focus replaces.
	/// Null is the top level.
	/// </summary>
	public string? Focus { get; init; }

	/// <summary>How a type drawn as an outline draws: <see cref="OutlineView"/>, which null is, or <see cref="LevelsView"/>. Another type ignores it.</summary>
	public string? View { get; init; }

	/// <summary>
	/// The trails of an outline's open rows, as <see cref="RenderOptions.OpenRows"/> takes them, which a render's own list
	/// replaces. Null opens what fits. A type not drawn as an outline ignores it.
	/// </summary>
	public IReadOnlyList<string>? Open { get; init; }

	/// <summary>The frame's width. Null is 640.</summary>
	public double? Width { get; init; }

	/// <summary>The frame's height, which is the most of an outline. Null is 360, and 436 for an outline.</summary>
	public double? Height { get; init; }

	/// <summary>The rows of a page, which is the most rows of an outline. Null is 8, and 12 for an outline.</summary>
	public double? Rows { get; init; }

	/// <summary>Whether the block sets any part of the frame.</summary>
	/// <remarks>The config does not reach <c>SplashTheMusical.Levels</c>, whose drawing reaches the documents that reach the config, so the module checks the frame.</remarks>
	internal bool SetsFrame => Width is not null || Height is not null || Rows is not null;

	/// <summary>
	/// The block as a diagram may set it: a focus that is a string, a view, the scalars of a list of open rows and the
	/// numbers under the keys the block has, and nothing else. A focus and an open row are matched against the keys of rows
	/// and are not drawn, so their <c>&gt;</c> is kept.
	/// </summary>
	internal static MermaidValue Sanitize(MermaidValue block)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		if (block[FocusKey] is { Kind: MermaidValueKind.String } focus)
		{
			entries[FocusKey] = focus;
		}

		if (block[ViewKey] is { } view && Text(view) is not null)
		{
			entries[ViewKey] = view;
		}

		if (block[OpenKey] is { Kind: MermaidValueKind.Sequence } open)
		{
			var trails = new List<MermaidValue>(open.Items.Count);
			foreach (var item in open.Items)
			{
				if (Text(item) is not null)
				{
					trails.Add(item);
				}
			}

			entries[OpenKey] = MermaidValue.FromItems(trails);
		}

		if (block[WidthKey] is { Kind: MermaidValueKind.Number } width)
		{
			entries[WidthKey] = width;
		}

		if (block[HeightKey] is { Kind: MermaidValueKind.Number } height)
		{
			entries[HeightKey] = height;
		}

		if (block[RowsKey] is { Kind: MermaidValueKind.Number } rows)
		{
			entries[RowsKey] = rows;
		}

		return MermaidValue.FromEntries(entries);
	}

	/// <summary>
	/// The config a mapping holds. A key that is missing, or whose value does not have the property's type, gives a null
	/// property, and a value that is no mapping gives <see cref="Default"/>.
	/// </summary>
	internal static LevelConfig FromValue(MermaidValue? value)
	{
		if (value is not { Kind: MermaidValueKind.Mapping })
		{
			return Default;
		}

		return new()
		{
			Focus = value[FocusKey] is { Kind: MermaidValueKind.String } focus ? focus.String : null,
			View = value[ViewKey] is { } view ? Text(view) : null,
			Open = Trails(value[OpenKey]),
			Width = ConfigValues.ReadNumber(value[WidthKey]),
			Height = ConfigValues.ReadNumber(value[HeightKey]),
			Rows = ConfigValues.ReadNumber(value[RowsKey]),
		};
	}

	private static List<string>? Trails(MermaidValue? value)
	{
		if (value is not { Kind: MermaidValueKind.Sequence })
		{
			return null;
		}

		var trails = new List<string>(value.Items.Count);
		foreach (var item in value.Items)
		{
			if (Text(item) is { } trail)
			{
				trails.Add(trail);
			}
		}

		return trails;
	}

	/// <summary>A scalar as a key of a row writes it, because YAML reads the item <c>0</c> of a list of open rows as a number.</summary>
	private static string? Text(MermaidValue value) => value.Kind switch
	{
		MermaidValueKind.String => value.String,
		MermaidValueKind.Number => JsNumber.ToString(value.Number),
		MermaidValueKind.Boolean => value.Boolean ? "true" : "false",
		_ => null,
	};
}
