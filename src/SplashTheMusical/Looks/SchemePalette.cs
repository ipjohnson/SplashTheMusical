using SplashTheMusical.Themes;

namespace SplashTheMusical.Looks;

/// <summary>
/// The colours a <see cref="ColorScheme"/> gives every theme variable and look class, each mixed from the scheme's
/// inputs. <see cref="Text"/> and <see cref="Border"/> are moved towards black or white until they reach a contrast of
/// 4.5 to 1 on every fill a label is drawn on.
/// </summary>
internal sealed record SchemePalette
{
	// The green and red of Mermaider's CategoricalPalette, the colours of the classes done and blocked.
	private static SchemeColor Green => SchemeColor.FromKhroma("#59a14f");
	private static SchemeColor Red => SchemeColor.FromKhroma("#e15759");

	// Mermaider's CategoricalPalette, the Tableau 10 colours and two more, for pie slices and chart series.
	private static readonly string[] Categorical = BuildCategorical();

	private static string[] BuildCategorical() =>
		["#4e79a7", "#f28e2b", "#e15759", "#76b7b2", "#59a14f", "#edc948", "#b07aa1", "#ff9da7", "#9c755f", "#bab0ac", "#86bcb6", "#8cd17d"];

	public required bool Dark { get; init; }

	public required SchemeColor Background { get; init; }

	public required SchemeColor Foreground { get; init; }

	public required SchemeColor Muted { get; init; }

	public required SchemeColor Line { get; init; }

	public required SchemeColor Accent { get; init; }

	/// <summary>Nodes, actors, states and entities.</summary>
	public required SchemeColor Surface { get; init; }

	/// <summary>Subgraphs and other containers.</summary>
	public required SchemeColor Cluster { get; init; }

	public required SchemeColor ClusterBorder { get; init; }

	/// <summary>Sequence activations and gantt tasks.</summary>
	public required SchemeColor Secondary { get; init; }

	public required SchemeColor Note { get; init; }

	public required SchemeColor NoteBorder { get; init; }

	public required SchemeColor RowOdd { get; init; }

	public required SchemeColor RowEven { get; init; }

	/// <summary>Label text, readable on every fill above and on the background.</summary>
	public required SchemeColor Text { get; init; }

	/// <summary>Node outlines, which class and ER diagrams also draw some text in.</summary>
	public required SchemeColor Border { get; init; }

	public required SchemeColor Done { get; init; }

	public required SchemeColor Blocked { get; init; }

	/// <summary>The twelve colours of pie slices and chart series, brighter on a dark background.</summary>
	public required SchemeColor[] Series { get; init; }

	/// <exception cref="ArgumentException">A colour of the scheme is not one STM reads, or not opaque.</exception>
	public static SchemePalette From(ColorScheme scheme)
	{
		ArgumentNullException.ThrowIfNull(scheme);
		var background = SchemeColor.Parse(scheme.Background, nameof(ColorScheme.Background));
		var foreground = SchemeColor.Parse(scheme.Foreground, nameof(ColorScheme.Foreground));
		var dark = background.Luminance < foreground.Luminance;
		var muted = scheme.Muted is { } m ? SchemeColor.Parse(m, nameof(ColorScheme.Muted)) : SchemeColor.Mix(foreground, background, 0.6);
		var line = scheme.Line is { } l ? SchemeColor.Parse(l, nameof(ColorScheme.Line)) : SchemeColor.Mix(muted, foreground, 0.74);
		var accent = scheme.Accent is { } a
			? SchemeColor.Parse(a, nameof(ColorScheme.Accent))
			: SchemeColor.FromKhroma(dark ? "#60a5fa" : "#3b82f6");

		var surface = SchemeColor.Mix(muted, background, 0.11);
		var cluster = SchemeColor.Mix(muted, background, 0.06);
		var secondary = SchemeColor.Mix(accent, background, 0.14);
		var note = SchemeColor.Mix(accent, background, 0.08);
		var rowOdd = SchemeColor.Mix(muted, background, 0.04);
		var rowEven = SchemeColor.Mix(muted, background, 0.10);
		var text = SchemeColor.Readable(foreground, [background, surface, cluster, secondary, note, rowOdd, rowEven]);
		return new SchemePalette
		{
			Dark = dark,
			Background = background,
			Foreground = foreground,
			Muted = muted,
			Line = line,
			Accent = accent,
			Surface = surface,
			Cluster = cluster,
			ClusterBorder = SchemeColor.Mix(muted, background, 0.42),
			Secondary = secondary,
			Note = note,
			NoteBorder = SchemeColor.Mix(accent, background, 0.5),
			RowOdd = rowOdd,
			RowEven = rowEven,
			Text = text,
			Border = SchemeColor.Readable(line, [background, surface, rowOdd, rowEven]),
			Done = dark ? Brighter(Green) : Green,
			Blocked = dark ? Brighter(Red) : Red,
			Series = SeriesColors(dark),
		};
	}

	private static SchemeColor[] SeriesColors(bool dark)
	{
		var series = new SchemeColor[Categorical.Length];
		for (var i = 0; i < series.Length; i++)
		{
			var color = SchemeColor.FromKhroma(Categorical[i]);
			series[i] = dark ? Brighter(color) : color;
		}

		return series;
	}

	/// <summary>Mermaider's colour for a dark background: 18 points more HSL lightness.</summary>
	private static SchemeColor Brighter(SchemeColor color) => SchemeColor.FromKhroma(Khroma.Lighten(color.Hex, 18));
}
