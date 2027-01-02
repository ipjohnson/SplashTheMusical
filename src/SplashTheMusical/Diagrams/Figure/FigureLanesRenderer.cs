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

	/// <summary>Draws the band of each lane, and the lines of the clock over them.</summary>
	public static void Bands(FigureLanePlaces lanes, FigureColors colors, FigurePen pen, SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(lanes);
		ArgumentNullException.ThrowIfNull(colors);
		ArgumentNullException.ThrowIfNull(pen);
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
			var inside = bar.Span.End is null
				? ClockBar.WriteTorn(svg, Shape(bar.Box), paint.Fill, paint.Outline, OutlineWidth, "stm-figure-bar")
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

	private static ShapeBox Shape(FigureBox box) => new(box.X, box.Y, box.Right, box.Bottom);
}
