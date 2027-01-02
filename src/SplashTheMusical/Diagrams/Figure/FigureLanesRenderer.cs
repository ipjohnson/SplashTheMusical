using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Draws what only a figure of lanes has: the bands with the lines of the clock, and the bars with what stands in them or
/// beside them. <see cref="FigureRenderer"/> draws the lines of the moments between the two, and the texts after them.
/// </summary>
internal static class FigureLanesRenderer
{
	private const double BandRadius = 8;
	private const double OutlineWidth = 1;

	/// <summary>The distance between the two lines of a zigzag, and how far and how often each goes to a side.</summary>
	public const double ZigzagApart = 6;
	public const double ZigzagDepth = 3;
	private const double ZigzagStep = 6;

	/// <summary>Draws the shades and the headers of the panels, the band of each lane, and the lines of the clock over them.</summary>
	public static void Bands(FigureLanePlaces lanes, FigureColors colors, FigurePen pen, SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(lanes);
		ArgumentNullException.ThrowIfNull(colors);
		ArgumentNullException.ThrowIfNull(pen);
		foreach (var shade in lanes.Shades)
		{
			Shade(svg, shade, colors);
		}

		foreach (var header in lanes.Headers)
		{
			pen.Box(header, 0, colors.Band, null, 0, "stm-figure-panel-head");
		}

		foreach (var band in lanes.Bands)
		{
			if (lanes.RunsOn)
			{
				ClockBar.WriteTorn(svg, Shape(band), BandRadius, colors.Band, null, 0, "stm-figure-lane");
			}
			else
			{
				pen.Box(band, BandRadius, colors.Band, null, 0, "stm-figure-lane");
			}
		}

		pen.Start("stm-figure-clock");
		foreach (var line in lanes.Grid)
		{
			pen.Line(line, colors.Rule, 1, 0, null, "stm-figure-tick-line");
		}

		svg.EndElement();
		foreach (var seam in lanes.Seams)
		{
			Zigzag(svg, seam.X, seam.Top, seam.Bottom, colors.Line, "stm-figure-seam");
		}

		foreach (var lens in lanes.Lenses)
		{
			pen.Box(lens, 0, colors.Line, null, 0, "stm-figure-lens");
		}

		foreach (var flag in lanes.Flags)
		{
			pen.Line(flag, colors.Line, 1, 0, null, "stm-figure-flag");
		}
	}

	/// <summary>Draws the spans and the signs of the moments that lead nowhere.</summary>
	public static void Bars(FigureLanePlaces lanes, FigureColors colors, FigurePen pen, SvgWriter svg, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(lanes);
		ArgumentNullException.ThrowIfNull(colors);
		ArgumentNullException.ThrowIfNull(pen);
		ArgumentNullException.ThrowIfNull(svg);
		pen.Start("stm-figure-blocks");
		foreach (var bar in lanes.Bars)
		{
			checkpoint.Check();
			var paint = colors[bar.Tone];
			pen.Start("stm-figure-block");
			var inside = bar.IsTornAtStart || bar.IsTornAtEnd
				? ClockBar.WriteTorn(svg, Shape(bar.Box), paint.Fill, paint.Outline, OutlineWidth, "stm-figure-bar", bar.IsTornAtStart, bar.IsTornAtEnd)
				: ClockBar.Write(svg, Shape(bar.Box), paint.Fill, paint.Outline, OutlineWidth, "stm-figure-bar");
			if (bar.Span.Block.Wait)
			{
				ClockBar.WriteHatch(svg, paint, inside, Math.Max(inside.Left, bar.HatchFrom));
			}

			if (bar.Sign is { } sign)
			{
				ToneDrawing.WriteSign(svg, paint, FrameLayout.Round(sign.MiddleX), FrameLayout.Round(sign.MiddleY), sign.Width / 2);
			}

			foreach (var mark in bar.Marks)
			{
				pen.Mark(mark);
			}

			foreach (var label in bar.Labels)
			{
				var isInside = label.Text.Kind == FigureTextKind.Span ? bar.HoldsName : bar.HoldsWords;
				pen.Label(label, isInside ? paint.Text : colors.Text);
			}

			svg.EndElement();
		}

		foreach (var moment in lanes.Moments)
		{
			var paint = colors[moment.Tone];
			Diamond.Write(svg, moment.Box.MiddleX, moment.Box.MiddleY, moment.Box.Width / 2, paint.Fill, paint.Outline, 1.5, null, "stm-figure-moment");
		}

		svg.EndElement();
	}

	/// <summary>Draws the numbers of the texts that stand under the picture.</summary>
	public static void Numbers(FigureLanePlaces lanes, DiagramTones tones, SvgWriter svg, string fontFamily, ITextMeasurer measurer)
	{
		ArgumentNullException.ThrowIfNull(lanes);
		foreach (var number in lanes.Numbers)
		{
			NumberedMark.Write(svg, tones, number.Number, number.Box.MiddleX, number.Box.MiddleY, fontFamily, measurer);
		}
	}

	/// <summary>Writes two zigzags beside each other, as an axis that leaves something out has them.</summary>
	public static void Zigzag(SvgWriter svg, double x, double top, double bottom, string color, string @class)
	{
		ArgumentNullException.ThrowIfNull(svg);
		for (var side = -1; side <= 1; side += 2)
		{
			svg.StartElement(SvgName.Path);
			svg.WriteAttribute(SvgName.Class, @class);
			svg.WriteAttribute(SvgName.D, new ZigzagPath(x + (side * ZigzagApart / 2), top, bottom));
			svg.WriteAttribute(SvgName.Fill, "none");
			svg.WriteAttribute(SvgName.Stroke, color);
			svg.WriteAttribute("stroke-width", 1);
			svg.WriteAttribute("stroke-linejoin", "round");
			svg.EndElement();
		}
	}

	/// <summary>Writes the shade from the strip to a panel, with a line down each side of it.</summary>
	private static void Shade(SvgWriter svg, FigureShade shade, FigureColors colors)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-figure-shade");
		svg.WriteAttribute(SvgName.D, $"M{Round(shade.FromLeft)},{Round(shade.Top)}L{Round(shade.FromRight)},{Round(shade.Top)}L{Round(shade.ToRight)},{Round(shade.Bottom)}L{Round(shade.ToLeft)},{Round(shade.Bottom)}Z");
		svg.WriteAttribute(SvgName.Fill, colors.Band);
		svg.EndElement();
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-figure-shade-edge");
		svg.WriteAttribute(SvgName.D, $"M{Round(shade.FromLeft)},{Round(shade.Top)}L{Round(shade.ToLeft)},{Round(shade.Bottom)}M{Round(shade.FromRight)},{Round(shade.Top)}L{Round(shade.ToRight)},{Round(shade.Bottom)}");
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, colors.Line);
		svg.WriteAttribute("stroke-width", 1);
		svg.EndElement();
	}

	private static double Round(double value) => FrameLayout.Round(value);

	private static ShapeBox Shape(FigureBox box) => new(box.X, box.Y, box.Right, box.Bottom);

	/// <summary>A line that goes to one side and back to the other on its way down.</summary>
	private readonly struct ZigzagPath(double x, double top, double bottom) : ISvgValue
	{
		public bool TryFormat(Span<char> destination, out int written)
		{
			var text = new SvgText(destination);
			var steps = Math.Max(2, Math.Round((bottom - top) / ZigzagStep));
			for (var i = 0; i <= steps; i++)
			{
				text.Append(i == 0 ? "M" : "L");
				text.Append(Round(x + (i % 2 == 0 ? -ZigzagDepth : ZigzagDepth)));
				text.Append(",");
				text.Append(Round(top + ((bottom - top) * i / steps)));
			}

			written = text.Length;
			return !text.Overflowed;
		}
	}
}
