using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>Draws the parts that every arrangement of a figure has: a box, a line with its gaps and arrows, a dot, a block and a text.</summary>
internal sealed class FigurePen(FigureLayout layout, SvgWriter svg, string fontFamily, ITextMeasurer measurer)
{
	private const double GroupRadius = 10;
	private const double ChipRadius = 4;

	private readonly DiagramTones _tones = layout.Tones;
	private readonly FigureColors _colors = layout.Colors;

	/// <summary>Starts a group, which the caller ends.</summary>
	public void Start(string @class)
	{
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, @class);
	}

	public void Dot(FigurePoint middle, double radius, string color)
	{
		svg.StartElement("circle");
		svg.WriteAttribute("cx", Round(middle.X));
		svg.WriteAttribute("cy", Round(middle.Y));
		svg.WriteAttribute("r", Round(radius));
		svg.WriteAttribute(SvgName.Fill, color);
		svg.EndElement();
	}

	/// <summary>Writes a line without its gaps up to the backs of its arrows, and then the arrows.</summary>
	public void Line(FigureStroke line, string color, double width, double arrow, string? dash, string @class)
	{
		var pieces = line.Pieces();
		if (line.HasArrowAtEnd)
		{
			var last = pieces[^1];
			last[^1] = Back(last[^1], last[^2], arrow);
		}

		if (line.HasArrowAtStart)
		{
			var first = pieces[0];
			first[0] = Back(first[0], first[1], arrow);
		}

		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute(SvgName.D, new LinePath(pieces));
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute("stroke-width", Round(width));
		svg.WriteAttribute("stroke-linejoin", "round");
		if (dash is not null)
		{
			svg.WriteAttribute("stroke-dasharray", dash);
		}

		svg.EndElement();
		if (line.HasArrowAtEnd)
		{
			Arrow(line.Points[^1], line.Points[^2], arrow, color);
		}

		if (line.HasArrowAtStart)
		{
			Arrow(line.Points[0], line.Points[1], arrow, color);
		}
	}

	/// <summary>The point an arrow's length before its tip, on a level or an upright line.</summary>
	private static FigurePoint Back(FigurePoint tip, FigurePoint from, double arrow)
	{
		var length = Math.Min(arrow - 1, Math.Abs(from.X - tip.X) + Math.Abs(from.Y - tip.Y));
		return new FigurePoint(tip.X + (Math.Sign(from.X - tip.X) * length), tip.Y + (Math.Sign(from.Y - tip.Y) * length));
	}

	private void Arrow(FigurePoint tip, FigurePoint from, double length, string color)
	{
		var (x, y) = (Math.Sign(from.X - tip.X), Math.Sign(from.Y - tip.Y));
		var (backX, backY, half) = (tip.X + (x * length), tip.Y + (y * length), length / 2);
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-figure-arrow");
		svg.WriteAttribute(SvgName.D, $"M{Round(tip.X)},{Round(tip.Y)}L{Round(backX + (y * half))},{Round(backY + (x * half))}L{Round(backX - (y * half))},{Round(backY - (x * half))}Z");
		svg.WriteAttribute(SvgName.Fill, color);
		svg.EndElement();
	}

	/// <param name="outline">The width of the outline, or <c>null</c> for that of a block on the path or beside it.</param>
	/// <param name="nested">The colours of a block inside another one, or <c>null</c> for those of the block's tone.</param>
	/// <param name="dash">The <c>stroke-dasharray</c> of a card's outline, or <c>null</c> for a solid one.</param>
	public void Block(FigurePlacedBlock block, double? outline = null, TonePaint? nested = null, string? dash = null)
	{
		var card = block.Card;
		var paint = nested ?? _colors[card.Tone];
		Start("stm-figure-block");
		svg.WriteAttribute(SvgName.Transform, $"translate({Round(block.Box.X)}, {Round(block.Box.Y)})");
		var (box, width) = (new FigureBox(0, 0, block.Box.Width, block.Box.Height), outline ?? (card.Number > 0 ? 1.5 : 1));
		if (card.Block.Shape == FigureShape.Card)
		{
			Box(box, card.Radius, paint.Fill, paint.Outline, width, "stm-figure-card", dash);
		}
		else
		{
			FigureShapes.Write(svg, card.Block.Shape, box, paint, width);
		}

		if (card.Number > 0)
		{
			NumberedMark.Write(svg, _tones, card.Number, card.NumberBox.MiddleX, card.NumberBox.MiddleY, fontFamily, measurer);
		}

		Contents(card, paint);
		svg.EndElement();
	}

	/// <summary>Writes what stands in a block without its card, for a block around others.</summary>
	public void Words(FigurePlacedBlock block, TonePaint paint)
	{
		Start("stm-figure-block");
		svg.WriteAttribute(SvgName.Transform, $"translate({Round(block.Box.X)}, {Round(block.Box.Y)})");
		Contents(block.Card, paint);
		svg.EndElement();
	}

	/// <summary>Writes the frame of a group of a map with what stands at its top. Only a role gives it a colour.</summary>
	public void Group(FigurePlacedGroup group)
	{
		var (card, box) = (group.Block.Card, group.Block.Box);
		var paint = card.Tone == DiagramTone.Plain ? _colors.GroupAt(group.Depth) : _colors[card.Tone];
		Start("stm-figure-group");
		svg.WriteAttribute(SvgName.Transform, $"translate({Round(box.X)}, {Round(box.Y)})");
		Box(new FigureBox(0, 0, box.Width, box.Height), GroupRadius, paint.Fill, paint.Outline, 1, "stm-figure-frame");
		Contents(card, paint);
		svg.EndElement();
	}

	/// <summary>Writes the sign, the marks and the texts of a card.</summary>
	private void Contents(FigureCard card, TonePaint paint)
	{
		ToneDrawing.WriteSign(svg, paint, Round(card.SignBox.MiddleX), Round(card.SignBox.MiddleY), card.SignBox.Width / 2);
		foreach (var mark in card.Marks)
		{
			Mark(mark, _colors.MarkOutline(paint.Fill));
		}

		foreach (var label in card.Labels)
		{
			Label(label, paint.Text);
		}
	}

	/// <param name="outline">The colour of the pill's outline, or <c>null</c> for that of a plain block.</param>
	public void Mark(FigurePlacedMark mark, string? outline = null)
	{
		var plain = _colors[DiagramTone.Plain];
		Box(mark.Box, Math.Min(mark.Box.Height / 2, 8), plain.Fill, outline ?? plain.Outline, 1, "stm-figure-mark");
		Label(mark.Label, plain.Text);
	}

	/// <summary>Writes the text of an edge. That of a kind with a tone has a fill and its sign.</summary>
	/// <param name="plain">The colour of the text of an edge without a tone, which has no fill.</param>
	public void Chip(FigureEdge edge, FigureChip chip, string plain)
	{
		var tone = FigureTones.OfKind(layout.Document, edge.Kind);
		if (tone != DiagramTone.Plain)
		{
			Box(chip.Box, ChipRadius, _tones[tone].Fill, null, 0, "stm-figure-chip");
		}

		Sign(edge, chip.Sign);
		Label(chip.Label, tone == DiagramTone.Plain ? plain : _tones.Edge(tone).Text);
	}

	/// <summary>Writes the sign of an edge's kind, or nothing without a box for it.</summary>
	public void Sign(FigureEdge edge, FigureBox? box)
	{
		if (box is { } sign)
		{
			ToneDrawing.WriteSign(svg, _tones[FigureTones.OfKind(layout.Document, edge.Kind)], Round(sign.MiddleX), Round(sign.MiddleY), sign.Width / 2);
		}
	}

	public void Label(FigureLabel label, string color) => FigureTextDrawing.Write(svg, label, fontFamily, measurer, color, ClassOf(label.Text.Kind));

	/// <summary>Writes a box whose outline stands inside it, so a line that ends at the box meets it.</summary>
	public void Box(FigureBox box, double radius, string fill, string? outline, double outlineWidth, string @class, string? dash = null) =>
		Box(svg, box, radius, fill, outline, outlineWidth, @class, dash);

	/// <summary>Writes the same box for the legend, which has no pen.</summary>
	public static void Box(SvgWriter svg, FigureBox box, double radius, string fill, string? outline, double outlineWidth, string @class, string? dash)
	{
		var inset = outlineWidth / 2;
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute(SvgName.X, Round(box.X + inset));
		svg.WriteAttribute(SvgName.Y, Round(box.Y + inset));
		svg.WriteAttribute(SvgName.Width, Round(box.Width - outlineWidth));
		svg.WriteAttribute(SvgName.Height, Round(box.Height - outlineWidth));
		svg.WriteAttribute("rx", Round(radius));
		svg.WriteAttribute("ry", Round(radius));
		svg.WriteAttribute(SvgName.Fill, fill);
		if (outline is not null)
		{
			svg.WriteAttribute(SvgName.Stroke, outline);
			svg.WriteAttribute("stroke-width", outlineWidth);
			if (dash is not null)
			{
				svg.WriteAttribute("stroke-dasharray", dash);
			}
		}

		svg.EndElement();
	}

	private static double Round(double value) => FrameLayout.Round(value);

	private static string ClassOf(FigureTextKind kind) => kind switch
	{
		FigureTextKind.Name => "stm-figure-name",
		FigureTextKind.Sentence => "stm-figure-sentence",
		FigureTextKind.Row => "stm-figure-row",
		FigureTextKind.Note => "stm-figure-note",
		FigureTextKind.Mark => "stm-figure-mark-name",
		FigureTextKind.Heading => "stm-figure-heading",
		FigureTextKind.Event => "stm-figure-event",
		FigureTextKind.Point => "stm-figure-point-name",
		FigureTextKind.Stub => "stm-figure-stub-text",
		FigureTextKind.Question => "stm-figure-question",
		FigureTextKind.Answer => "stm-figure-answer",
		FigureTextKind.Stage => "stm-figure-stage",
		FigureTextKind.Cell => "stm-figure-cell",
		FigureTextKind.Route => "stm-figure-route",
		FigureTextKind.Step => "stm-figure-step",
		FigureTextKind.Span => "stm-figure-span",
		FigureTextKind.Tick => "stm-figure-tick",
		FigureTextKind.ClockHead => "stm-figure-clock-head",
		_ => "stm-figure-edge-text",
	};

	/// <summary>The pieces of a line as a path's <c>d</c>.</summary>
	private readonly struct LinePath(List<List<FigurePoint>> pieces) : ISvgValue
	{
		public bool TryFormat(Span<char> destination, out int written)
		{
			var text = new SvgText(destination);
			foreach (var piece in pieces)
			{
				for (var i = 0; i < piece.Count; i++)
				{
					text.Append(i == 0 ? "M" : "L");
					text.Append(FrameLayout.Round(piece[i].X));
					text.Append(",");
					text.Append(FrameLayout.Round(piece[i].Y));
				}
			}

			written = text.Length;
			return !text.Overflowed;
		}
	}
}
