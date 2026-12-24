using SplashTheMusical.Levels;

namespace SplashTheMusical.Config;

/// <summary>
/// The block of a diagram type drawn one level at a time, such as <c>openapi</c>: the level a static drawing shows and
/// the size of its frame. mermaid.js has no such block and drops it. A host's site config, the front matter, a
/// directive and <see cref="MermaidOptions.LockedKeys"/> treat it as any other block.
/// </summary>
internal sealed class LevelConfig
{
	/// <summary>The key of the <c>openapi</c> type's block.</summary>
	internal const string OpenApiKey = "openapi";

	internal const string FocusKey = "focus";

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

	/// <summary>The frame's width. Null is <see cref="LevelFrame.Default"/>'s, 640.</summary>
	public double? Width { get; init; }

	/// <summary>The frame's height. Null is <see cref="LevelFrame.Default"/>'s, 360.</summary>
	public double? Height { get; init; }

	/// <summary>The rows of a page. Null is <see cref="LevelFrame.Default"/>'s, 8.</summary>
	public double? Rows { get; init; }

	/// <summary>Whether the block sets any part of the frame.</summary>
	internal bool SetsFrame => Width is not null || Height is not null || Rows is not null;

	/// <summary>Whether <paramref name="key"/> is the key of a type's block.</summary>
	internal static bool IsBlock(string key) => key == OpenApiKey;

	/// <summary>
	/// The block as a diagram may set it: a focus that is a string and the numbers under the keys the block has, and
	/// nothing else. A focus is matched against the keys of rows and is not drawn, so its <c>&gt;</c> is kept.
	/// </summary>
	internal static MermaidValue Sanitize(MermaidValue block)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		if (block[FocusKey] is { Kind: MermaidValueKind.String } focus)
		{
			entries[FocusKey] = focus;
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
			Width = ConfigValues.ReadNumber(value[WidthKey]),
			Height = ConfigValues.ReadNumber(value[HeightKey]),
			Rows = ConfigValues.ReadNumber(value[RowsKey]),
		};
	}

	/// <summary>
	/// The frame the block sets, with <see cref="LevelFrame.Default"/>'s size where it sets none, or <c>null</c> with
	/// the reason in <paramref name="problem"/> when the frame cannot be drawn.
	/// </summary>
	internal LevelFrame? Frame(out string? problem)
	{
		var standard = LevelFrame.Default;
		var rows = Rows ?? standard.Rows;
		if (rows < 1 || rows > int.MaxValue || Math.Floor(rows) != rows)
		{
			problem = $"Its rows are {JsNumber.ToString(rows)}, and a page holds a whole number of rows from 1.";
			return null;
		}

		var frame = new LevelFrame(Width ?? standard.Width, Height ?? standard.Height, (int)rows);
		problem = LevelRenderer.Problem(frame);
		return problem is null ? frame : null;
	}
}
