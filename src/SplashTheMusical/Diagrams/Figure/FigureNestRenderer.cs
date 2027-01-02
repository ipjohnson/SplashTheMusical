using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Draws the chains of a <see cref="FigureLayout"/>: the frames from the outermost, each with its words, then the cards,
/// then the blocks on the seam, whose outline is the strongest of the figure, and then the edges. A block that outlives the
/// one that holds it has a dashed outline.
/// </summary>
internal static class FigureNestRenderer
{
	/// <summary>The <c>stroke-dasharray</c> of a block that outlives the one that holds it.</summary>
	public const string OutlivesDash = "6 4";

	public const double Radius = 8;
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
		var frames = new Dictionary<FigureBlock, FigureNestFrame>();
		foreach (var frame in places.Frames)
		{
			frames.Add(frame.Block, frame);
		}

		var holders = new Dictionary<FigureBlock, List<FigureNestFrame?>>();
		foreach (var nest in layout.Document.Nests)
		{
			AddHolders(nest.Blocks, null, frames, holders);
		}

		var outliving = FigureChains.Outliving(layout.Document.Nests);
		TonePaint PaintOf(FigurePlacedBlock block, bool isShared)
		{
			var around = holders[block.Card.Block].ConvertAll(FillOf);
			var fill = frames.TryGetValue(block.Card.Block, out var frame) ? colors.FrameFill(frame.Tone, frame.Level) : CardFill(colors, block.Card.Tone, holders[block.Card.Block]);
			return colors.Nested(block.Card.Tone, fill, around, isShared);
		}

		string? DashOf(FigurePlacedBlock block) => outliving.Contains(block.Card.Block) ? OutlivesDash : null;

		pen.Start("stm-figure-blocks");
		foreach (var frame in places.Frames)
		{
			checkpoint.Check();
			var (paint, dash) = (PaintOf(frame.Head, frame.IsShared), DashOf(frame.Head));
			pen.Start("stm-figure-nest");
			if (frame.Opening != FigureNestOpening.None)
			{
				Open(svg, frame, paint, dash);
			}
			else
			{
				pen.Box(frame.Box, Radius, paint.Fill, paint.Outline, frame.IsShared ? SharedOutline : FrameOutline, frame.IsShared ? "stm-figure-shared" : "stm-figure-frame", dash);
			}

			pen.Words(frame.Head, paint);
			svg.EndElement();
		}

		foreach (var card in places.Cards)
		{
			checkpoint.Check();
			pen.Block(card, null, PaintOf(card, isShared: false), DashOf(card));
		}

		foreach (var block in places.Shared)
		{
			checkpoint.Check();
			pen.Block(block, SharedOutline, PaintOf(block, isShared: true), DashOf(block));
		}

		svg.EndElement();
		string FillOf(FigureNestFrame? frame) => frame is null ? colors.Background : colors.FrameFill(frame.Tone, frame.Level);
		if (places.Edges.Count > 0)
		{
			pen.Start("stm-figure-lines");
			foreach (var edge in places.Edges)
			{
				checkpoint.Check();
				var paint = layout.Tones.Edge(FigureTones.OfKind(layout.Document, edge.Route.Edge.Kind));
				var color = FigureColors.On(paint.Line, edge.Under.ConvertAll(FillOf), DiagramTones.LineContrast);
				foreach (var line in edge.Route.Lines)
				{
					pen.Line(line, color, FigureRenderer.EdgeLine, FigureRenderer.EdgeArrow, paint.Dash, "stm-figure-edge");
				}
			}

			svg.EndElement();
		}

		pen.Start("stm-figure-texts");
		foreach (var label in layout.Places.Labels)
		{
			pen.Label(label, colors.Quiet);
		}

		foreach (var edge in places.Edges)
		{
			foreach (var chip in edge.Route.Chips)
			{
				pen.Chip(edge.Route.Edge, chip, FigureColors.On(colors.Text, [FillOf(edge.UnderText)], DiagramTones.TextContrast));
			}
		}

		svg.EndElement();
	}

	/// <summary>
	/// The fill of a block that holds none: that of its tone, or in a frame of the same tone that of the next level, so that
	/// it stands out. A card that has the fill of the background stands out from every frame.
	/// </summary>
	private static string CardFill(FigureColors colors, DiagramTone tone, List<FigureNestFrame?> holders)
	{
		var level = -1;
		foreach (var holder in holders)
		{
			level = holder is not null && holder.Tone == tone ? Math.Max(level, holder.Level) : level;
		}

		var fill = colors[tone].Fill;
		return level < 0 || fill == colors.Background ? fill : colors.FrameFill(tone, level + 1);
	}

	/// <summary>Adds the frame that each block of a chain stands in, or <c>null</c> for none. A block of both chains has two.</summary>
	private static void AddHolders(List<FigureNested> blocks, FigureNestFrame? holder, Dictionary<FigureBlock, FigureNestFrame> frames, Dictionary<FigureBlock, List<FigureNestFrame?>> holders)
	{
		foreach (var nested in blocks)
		{
			if (!holders.TryGetValue(nested.Block, out var around))
			{
				around = [];
				holders.Add(nested.Block, around);
			}

			around.Add(holder);
			AddHolders(nested.Held, frames.GetValueOrDefault(nested.Block), frames, holders);
		}
	}

	/// <summary>Writes a frame with no border at the seam. Its fill ends there.</summary>
	private static void Open(SvgWriter svg, FigureNestFrame frame, TonePaint paint, string? dash)
	{
		var (box, inset) = (frame.Box, FrameOutline / 2);
		var isLeft = frame.Opening == FigureNestOpening.Right;
		var (seam, side, turn) = isLeft ? (box.Right, box.X + inset, box.X + inset + Radius) : (box.X, box.Right - inset, box.Right - inset - Radius);
		var (top, bottom) = (box.Y + inset, box.Bottom - inset);
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-figure-frame");
		svg.WriteAttribute(SvgName.D, $"M{Round(seam)},{Round(top)}L{Round(turn)},{Round(top)}Q{Round(side)},{Round(top)},{Round(side)},{Round(top + Radius)}L{Round(side)},{Round(bottom - Radius)}Q{Round(side)},{Round(bottom)},{Round(turn)},{Round(bottom)}L{Round(seam)},{Round(bottom)}");
		svg.WriteAttribute(SvgName.Fill, paint.Fill);
		svg.WriteAttribute(SvgName.Stroke, paint.Outline);
		svg.WriteAttribute("stroke-width", FrameOutline);
		if (dash is not null)
		{
			svg.WriteAttribute("stroke-dasharray", dash);
		}

		svg.EndElement();
	}

	private static double Round(double value) => FrameLayout.Round(value);
}
