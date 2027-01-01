using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>A series of a chart as the enhanced layout reads it from a plot of <see cref="XyChartDb"/>.</summary>
internal sealed class XyChartSeries(XyChartPlotKind kind, string name, List<double?> values, List<string>? labels, SeriesPaint paint, string textColor, int firstId)
{
	public bool IsBar => kind == XyChartPlotKind.Bar;

	/// <summary>The title, or empty.</summary>
	public string Name { get; } = name;

	/// <summary>A value for each place on the axis of the categories, or <c>null</c> where the source gives none.</summary>
	public List<double?> Values { get; } = values;

	/// <summary>The source's text at each point of a line, or <c>null</c>.</summary>
	public List<string>? Labels { get; } = labels;

	public SeriesPaint Paint { get; } = paint;

	/// <summary>The series' colour at the contrast of a text.</summary>
	public string TextColor { get; } = textColor;

	/// <summary>The index of its first bar, or of the line, in the ids of <see cref="XyChartAnimation"/>.</summary>
	public int FirstId { get; } = firstId;

	/// <summary>The animation id of the bar of a value, or of the line.</summary>
	public string ElementOf(int value) => IsBar ? XyChartAnimation.BarId(FirstId + value) : XyChartAnimation.LineId(FirstId);

	/// <summary>The values of a plot that the axis of the categories has a place for, without those too large to draw.</summary>
	public static List<double?> ValuesOf(XyChartDbPlot plot, XyChartDb db)
	{
		ArgumentNullException.ThrowIfNull(plot);
		ArgumentNullException.ThrowIfNull(db);
		var count = db.XAxis.Categories is { Count: > 0 } names ? Math.Min(plot.Data.Count, names.Count) : plot.Data.Count;
		var values = new List<double?>(count);
		for (var i = 0; i < count; i++)
		{
			values.Add(plot.Data[i].Value is { } value && Math.Abs(value) <= XyChartSteps.Largest ? value : null);
		}

		return values;
	}

	/// <summary>How many places the series reaches over.</summary>
	public int Reach
	{
		get
		{
			for (var i = Values.Count; i > 0; i--)
			{
				if (Values[i - 1] is not null)
				{
					return i;
				}
			}

			return 0;
		}
	}
}

/// <summary>The colours of a chart's series.</summary>
internal static class XyChartPalette
{
	/// <summary>
	/// The palettes of mermaid's own themes. Most of their colours are too light to read on the theme's background, so a
	/// chart that no one gave a palette takes <see cref="DiagramTones.Series"/>.
	/// </summary>
	private static readonly string[] Themes = BuildThemes();

	/// <summary>The colours of the series in their order. Those of an author's palette come first.</summary>
	public static List<SchemeColor> Of(string? palette, DiagramTones tones)
	{
		ArgumentNullException.ThrowIfNull(tones);
		var colors = new List<SchemeColor>();
		if (palette is not null && !IsTheme(palette))
		{
			foreach (var color in palette.Split(','))
			{
				if (TryRead(color, out var read))
				{
					colors.Add(read);
				}
			}
		}

		foreach (var color in tones.Series)
		{
			var own = SchemeColor.FromKhroma(color);
			if (!colors.Exists(c => c.Hex == own.Hex))
			{
				colors.Add(own);
			}
		}

		return colors;
	}

	private static bool IsTheme(string palette)
	{
		foreach (var theme in Themes)
		{
			if (theme == palette)
			{
				return true;
			}
		}

		return false;
	}

	private static bool TryRead(string color, out SchemeColor read)
	{
		read = SchemeColor.Black;
		if (!SplashTheMusical.Themes.Khroma.TryRgba(color.Trim(), out var r, out var g, out var b, out var a) || a == 0)
		{
			return false;
		}

		read = SchemeColor.FromRgb(r, g, b);
		return true;
	}

	private static string[] BuildThemes() =>
	[
		"#ECECFF,#8493A6,#FFC3A0,#DCDDE1,#B8E994,#D1A36F,#C3CDE6,#FFB6C1,#496078,#F8F3E3",
		"#3498db,#2ecc71,#e74c3c,#f1c40f,#bdc3c7,#ffffff,#34495e,#9b59b6,#1abc9c,#e67e22",
		"#CDE498,#FF6B6B,#A0D2DB,#D7BDE2,#F0F0F0,#FFC3A0,#7FD8BE,#FF9A8B,#FAF3E0,#FFF176",
		"#EEE,#6BB8E4,#8ACB88,#C7ACD6,#E8DCC2,#FFB2A8,#FFF380,#7E8D91,#FFD8B1,#FAF3E0",
		"#FFF4DD,#FFD8B1,#FFA07A,#ECEFF1,#D6DBDF,#C3E0A8,#FFB6A4,#FFD74D,#738FA7,#FFFFF0",
	];
}
