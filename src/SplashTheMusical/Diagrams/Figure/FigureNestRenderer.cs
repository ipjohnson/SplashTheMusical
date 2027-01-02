using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Draws the chains of a <see cref="FigureLayout"/>: the frames from the outermost, each with its words, then the cards,
/// and then the blocks on the seam, whose outline is the strongest of the figure.
/// </summary>
internal static class FigureNestRenderer
{
	private const double Radius = 8;
	private const double FrameOutline = 1.5;
	private const double SharedOutline = 2.5;

	/// <summary>Writes the picture inside the figure's group, which the caller has started.</summary>
	public static void Write(FigureLayout layout, FigureNestPlaces places, FigurePen pen, SvgWriter svg, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(places);
		ArgumentNullException.ThrowIfNull(pen);
		ArgumentNullException.ThrowIfNull(svg);
		var colors = layout.Colors;
		pen.Start("stm-figure-blocks");
		foreach (var frame in places.Frames)
		{
			checkpoint.Check();
			var (fill, text) = colors.FrameOf(frame.Tone, frame.Level);
			pen.Start("stm-figure-nest");
			if (frame.IsShared)
			{
				pen.Box(frame.Box, Radius, fill, SharedLine(colors, frame.Tone), SharedOutline, "stm-figure-shared");
			}
			else if (frame.Opening == FigureNestOpening.None)
			{
				pen.Box(frame.Box, Radius, fill, colors[frame.Tone].Outline, FrameOutline, "stm-figure-frame");
			}
			else
			{
				Open(svg, frame, fill, colors[frame.Tone].Outline);
			}

			pen.Words(frame.Head, text);
			svg.EndElement();
		}

		foreach (var card in places.Cards)
		{
			checkpoint.Check();
			pen.Block(card);
		}

		foreach (var block in places.Shared)
		{
			checkpoint.Check();
			pen.Block(block, SharedOutline, SharedLine(colors, block.Card.Tone));
		}

		svg.EndElement();
		pen.Start("stm-figure-texts");
		foreach (var label in layout.Places.Labels)
		{
			pen.Label(label, colors.Quiet);
		}

		svg.EndElement();
	}

	private static string SharedLine(FigureColors colors, DiagramTone tone) => tone == DiagramTone.Plain ? colors.Line : colors.LineOf(tone);

	/// <summary>Writes a frame with no border at the seam. Its fill ends there.</summary>
	private static void Open(SvgWriter svg, FigureNestFrame frame, string fill, string outline)
	{
		var (box, inset) = (frame.Box, FrameOutline / 2);
		var isLeft = frame.Opening == FigureNestOpening.Right;
		var (seam, side, turn) = isLeft ? (box.Right, box.X + inset, box.X + inset + Radius) : (box.X, box.Right - inset, box.Right - inset - Radius);
		var (top, bottom) = (box.Y + inset, box.Bottom - inset);
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-figure-frame");
		svg.WriteAttribute(SvgName.D, $"M{Round(seam)},{Round(top)}L{Round(turn)},{Round(top)}Q{Round(side)},{Round(top)},{Round(side)},{Round(top + Radius)}L{Round(side)},{Round(bottom - Radius)}Q{Round(side)},{Round(bottom)},{Round(turn)},{Round(bottom)}L{Round(seam)},{Round(bottom)}");
		svg.WriteAttribute(SvgName.Fill, fill);
		svg.WriteAttribute(SvgName.Stroke, outline);
		svg.WriteAttribute("stroke-width", FrameOutline);
		svg.EndElement();
	}

	private static double Round(double value) => FrameLayout.Round(value);
}
