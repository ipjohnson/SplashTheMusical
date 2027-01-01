using SplashTheMusical.Looks;

namespace SplashTheMusical.Rendering;

/// <summary>How the bars of a series are filled, which tells them from another series' without their colour.</summary>
internal enum BarTexture
{
	Solid,

	/// <summary>A light tint of the colour in an outline.</summary>
	Pale,

	/// <summary><see cref="Pale"/> with diagonal lines.</summary>
	Hatched,

	/// <summary><see cref="Pale"/> with level lines.</summary>
	Striped,
}

/// <summary>The sign on the points of a line, which tells it from another line without its colour.</summary>
internal enum PointMarker
{
	None,
	Disc,
	Square,
	Triangle,
	Diamond,
	Ring,
	Plus,
}

/// <summary>What a series of a chart is drawn in, each colour as <c>#rrggbb</c>.</summary>
internal sealed class SeriesPaint(string color, string pale, string background)
{
	/// <summary>The line, or the fill or the outline of a bar.</summary>
	public string Color { get; } = color;

	/// <summary>The fill of a bar that is not <see cref="BarTexture.Solid"/>.</summary>
	public string Pale { get; } = pale;

	/// <summary>The colour of the gap between a line with its markers and what they stand on.</summary>
	public string Background { get; } = background;

	/// <summary>The texture of a bar, or <c>null</c> for a line.</summary>
	public BarTexture? Texture { get; init; }

	public PointMarker Marker { get; init; }
}

/// <summary>Draws the bars and the markers of a chart's series, in the chart and in its legend.</summary>
internal static class SeriesDrawing
{
	public const double LineWidth = 2.5;

	/// <summary>How far a marker reaches from its point.</summary>
	public const double MarkerRadius = 4.5;

	private const double StripeGap = 5;

	/// <summary>The width of the outline of a bar that is not solid.</summary>
	public static double OutlineWidth(double width, double height) => Math.Min(1.5, Math.Min(width, height) / 2);

	/// <summary>Writes a bar with its texture. Its outline stands inside the box.</summary>
	/// <param name="id">The bar's <c>data-id</c>, or <c>null</c> in a legend.</param>
	/// <param name="grouped">Whether the rect is in a group of its own, which an animation paints without the texture.</param>
	public static void WriteBar(SvgWriter svg, SeriesPaint paint, double x, double y, double width, double height, double radius, string? id = null, bool grouped = false)
	{
		var outlined = paint.Texture is not BarTexture.Solid;
		var line = outlined ? OutlineWidth(width, height) : 0;
		if (grouped)
		{
			svg.StartElement(SvgName.G);
		}

		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.Class, "stm-series-bar");
		if (id is not null)
		{
			svg.WriteAttribute(SvgName.DataId, id);
		}

		svg.WriteAttribute(SvgName.X, Round(x + (line / 2)));
		svg.WriteAttribute(SvgName.Y, Round(y + (line / 2)));
		svg.WriteAttribute(SvgName.Width, Round(width - line));
		svg.WriteAttribute(SvgName.Height, Round(height - line));
		radius = Round(Math.Min(radius, Math.Min(width, height) / 4));
		if (radius > 0)
		{
			svg.WriteAttribute("rx", radius);
			svg.WriteAttribute("ry", radius);
		}

		svg.WriteAttribute(SvgName.Fill, outlined ? paint.Pale : paint.Color);
		if (outlined)
		{
			svg.WriteAttribute(SvgName.Stroke, paint.Color);
			svg.WriteAttribute(SvgName.StrokeWidth, Round(line));
		}

		svg.EndElement();
		if (grouped)
		{
			svg.EndElement();
		}

		if (paint.Texture == BarTexture.Hatched)
		{
			ToneDrawing.WriteHatch(svg, paint.Color, x + line, y + line, width - (2 * line), height - (2 * line), radius);
		}
		else if (paint.Texture == BarTexture.Striped && height - (2 * line) > StripeGap && width > 2 * line)
		{
			svg.StartElement(SvgName.Path);
			svg.WriteAttribute(SvgName.Class, "stm-series-stripes");
			svg.WriteAttribute(SvgName.D, new Stripes(x + line, y + line, width - (2 * line), height - (2 * line)));
			svg.WriteAttribute(SvgName.Fill, "none");
			svg.WriteAttribute(SvgName.Stroke, paint.Color);
			svg.WriteAttribute(SvgName.StrokeWidth, 1.25);
			svg.EndElement();
		}
	}

	/// <summary>Writes the marker of a line at a point, with a thin gap around it.</summary>
	public static void WriteMarker(SvgWriter svg, SeriesPaint paint, double x, double y)
	{
		if (paint.Marker == PointMarker.None)
		{
			return;
		}

		var ring = paint.Marker == PointMarker.Ring;
		if (ring || paint.Marker == PointMarker.Disc)
		{
			svg.StartElement("circle");
			svg.WriteAttribute(SvgName.Class, "stm-series-marker");
			svg.WriteAttribute("cx", Round(x));
			svg.WriteAttribute("cy", Round(y));
			svg.WriteAttribute("r", ring ? 3.5 : 3.75);
		}
		else
		{
			svg.StartElement(SvgName.Path);
			svg.WriteAttribute(SvgName.Class, "stm-series-marker");
			svg.WriteAttribute(SvgName.D, paint.Marker switch
			{
				PointMarker.Square => "M-3.5,-3.5L3.5,-3.5L3.5,3.5L-3.5,3.5Z",
				PointMarker.Triangle => "M0,-4.25L4.25,3.5L-4.25,3.5Z",
				PointMarker.Diamond => "M0,-4.5L4.5,0L0,4.5L-4.5,0Z",
				_ => "M-1.5,-4.5L1.5,-4.5L1.5,-1.5L4.5,-1.5L4.5,1.5L1.5,1.5L1.5,4.5L-1.5,4.5L-1.5,1.5L-4.5,1.5L-4.5,-1.5L-1.5,-1.5Z",
			});
			svg.WriteAttribute(SvgName.Transform, $"translate({Round(x)}, {Round(y)})");
		}

		svg.WriteAttribute(SvgName.Fill, ring ? paint.Background : paint.Color);
		svg.WriteAttribute(SvgName.Stroke, ring ? paint.Color : paint.Background);
		svg.WriteAttribute(SvgName.StrokeWidth, ring ? 2 : 1);
		svg.EndElement();
	}

	private static double Round(double value) => FrameLayout.Round(value);

	/// <summary>The level lines of a striped bar as a path's <c>d</c>.</summary>
	private readonly struct Stripes(double x, double y, double width, double height) : ISvgValue
	{
		public bool TryFormat(Span<char> destination, out int written)
		{
			var text = new SvgText(destination);
			for (var at = StripeGap; at < height; at += StripeGap)
			{
				text.Append("M");
				text.Append(Round(x));
				text.Append(",");
				text.Append(Round(y + at));
				text.Append("L");
				text.Append(Round(x + width));
				text.Append(",");
				text.Append(Round(y + at));
			}

			written = text.Length;
			return !text.Overflowed;
		}
	}
}
