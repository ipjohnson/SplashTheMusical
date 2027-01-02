using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>Draws a <see cref="GitLaneDrawing"/>, from the lines at the back to the texts at the front.</summary>
internal static class GitEnhancedRenderer
{
	private const double LineWidth = 2.5;

	public static void Render(GitLaneDrawing drawing, SvgWriter svg, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(measurer);
		var colors = drawing.Colors;
		foreach (var path in drawing.Paths)
		{
			checkpoint.Check();
			Line(svg, path);
		}

		foreach (var (x, y, color) in drawing.Onward)
		{
			svg.StartElement(SvgName.Path);
			svg.WriteAttribute(SvgName.Class, "stm-git-onward");
			svg.WriteAttribute(SvgName.D, $"M{Round(x)},{Round(y - 5)}L{Round(x + 8)},{Round(y)}L{Round(x)},{Round(y + 5)}Z");
			svg.WriteAttribute(SvgName.Fill, color);
			svg.EndElement();
		}

		foreach (var gap in drawing.Breaks)
		{
			Break(svg, gap, colors);
		}

		foreach (var dot in drawing.Dots)
		{
			checkpoint.Check();
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, "stm-git-commit");
			svg.WriteAttribute(SvgName.DataId, dot.Id);
			WriteSign(svg, dot.Sign, dot.X, dot.Y, dot.Color, colors.Background);
			svg.EndElement();
		}

		foreach (var name in drawing.Names)
		{
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, "stm-git-branch");
			svg.WriteAttribute(SvgName.DataId, name.Id);
			Box(svg, name.Box.MinX, name.Box.MinY, name.Box.Width, name.Box.Height, drawing.CornerRadius, name.Paint.Fill, name.Paint.Line);
			Text(svg, "stm-git-name", name.Lines, int.MaxValue, (name.Box.MinX + name.Box.MaxX) / 2, (name.Box.MinY + name.Box.MaxY) / 2, true, GitEnhancedLayoutStep.LabelLine, GitEnhancedLayoutStep.NameFont(fontFamily), name.Paint.Text, name.Paint.Text, measurer);
			svg.EndElement();
		}

		var plain = colors.Tones[DiagramTone.Plain];
		foreach (var chip in drawing.Chips)
		{
			var middle = (chip.Box.MinY + chip.Box.MaxY) / 2;
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, "stm-git-tag");
			Box(svg, chip.Box.MinX, chip.Box.MinY, chip.Box.Width, chip.Box.Height, 9, plain.Fill, plain.Outline);
			Circle(svg, chip.Box.MinX + 9, middle, 2, colors.Background, plain.Outline, 1);
			Text(svg, "stm-git-tag-text", chip.Lines, int.MaxValue, (chip.Box.MinX + GitEnhancedLayoutStep.ChipHole + chip.Box.MaxX) / 2, middle, true, GitEnhancedLayoutStep.ChipLine, GitEnhancedLayoutStep.ChipFont(fontFamily), plain.Text, plain.Text, measurer);
			svg.EndElement();
		}

		foreach (var (number, x, y) in drawing.Marks)
		{
			NumberedMark.Write(svg, colors.Tones, number, x, y, fontFamily, measurer);
		}

		foreach (var card in drawing.Cards)
		{
			Card(svg, card, plain, fontFamily, measurer);
		}

		foreach (var text in drawing.Texts)
		{
			checkpoint.Check();
			var (@class, height, font, quietFrom) = text.Kind switch
			{
				GitTextKind.Label => ("stm-git-label", GitEnhancedLayoutStep.LabelLine, GitEnhancedLayoutStep.LabelFont(fontFamily), text.QuietFrom),
				GitTextKind.Date => ("stm-git-date", GitEnhancedLayoutStep.TextLine, GitEnhancedLayoutStep.TextFont(fontFamily), 0),
				GitTextKind.About => ("stm-git-about", GitEnhancedLayoutStep.TextLine, GitEnhancedLayoutStep.TextFont(fontFamily), int.MaxValue),
				_ => ("stm-git-break-text", GitEnhancedLayoutStep.TextLine, GitEnhancedLayoutStep.TextFont(fontFamily), 0),
			};
			Text(svg, @class, text.Lines, quietFrom, text.X, text.Middle, text.IsCentred, height, font, colors.Text, colors.Quiet, measurer);
		}

		drawing.Frame.Write(svg);
	}

	/// <summary>Writes the sign of a commit, in the graph and in the legend.</summary>
	public static void WriteSign(SvgWriter svg, GitSign sign, double x, double y, string color, string background)
	{
		ArgumentNullException.ThrowIfNull(svg);
		switch (sign)
		{
			case GitSign.Merge:
				Circle(svg, x, y, 6.5, background, color, 2);
				Circle(svg, x, y, 3, color, null, 0);
				break;
			case GitSign.CherryPick:
				Circle(svg, x, y, 8.5, color, null, 0);
				svg.StartElement(SvgName.Path);
				svg.WriteAttribute(SvgName.D, $"M{Round(x - 3)},{Round(y + 2)}L{Round(x + 0.5)},{Round(y - 5)}L{Round(x + 3)},{Round(y + 2)}");
				EndStroke(svg, background, 1.25);
				Circle(svg, x - 3, y + 2.5, 2.25, background, null, 0);
				Circle(svg, x + 3, y + 2.5, 2.25, background, null, 0);
				break;
			case GitSign.Highlight or GitSign.HighlightMerge:
				Box(svg, x - 9, y - 9, 18, 18, 3, background, color, 2);
				if (sign == GitSign.Highlight)
				{
					Box(svg, x - 5, y - 5, 10, 10, 1.5, color, null);
				}
				else
				{
					Circle(svg, x, y, 3.5, color, null, 0);
				}

				break;
			case GitSign.Reverse:
				Circle(svg, x, y, 7.5, background, color, 2);
				svg.StartElement(SvgName.Path);
				svg.WriteAttribute(SvgName.D, $"M{Round(x - 3)},{Round(y - 3)}L{Round(x + 3)},{Round(y + 3)}M{Round(x - 3)},{Round(y + 3)}L{Round(x + 3)},{Round(y - 3)}");
				EndStroke(svg, color, 2);
				break;
			default:
				Circle(svg, x, y, 6, color, background, 1.5);
				break;
		}
	}

	private static double Round(double value) => FrameLayout.Round(value);

	private static void Line(SvgWriter svg, GitPath path)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, path.Kind switch
		{
			GitLinkKind.Fork => "stm-git-fork",
			GitLinkKind.Merge => "stm-git-merge",
			GitLinkKind.CherryPick => "stm-git-pick",
			_ => "stm-git-lane",
		});
		if (path.Id is { } id)
		{
			svg.WriteAttribute(SvgName.DataId, id);
		}

		svg.WriteAttribute(SvgName.D, new RoundPath(path.Points));
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, path.Color);
		svg.WriteAttribute(SvgName.StrokeWidth, path.Kind == GitLinkKind.CherryPick ? 1.5 : LineWidth);
		if (path.Kind == GitLinkKind.CherryPick)
		{
			svg.WriteAttribute(SvgName.StrokeDashArray, "4 3");
		}

		svg.EndElement();
	}

	/// <summary>Two jagged edges through the lanes, with nothing between them.</summary>
	private static void Break(SvgWriter svg, GitBreak gap, GitColors colors)
	{
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-git-break");
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, new BreakPath(gap, true));
		svg.WriteAttribute(SvgName.Fill, colors.Background);
		svg.EndElement();
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, new BreakPath(gap, false));
		EndStroke(svg, colors.Quiet, 1);
		svg.EndElement();
	}

	private static void Card(SvgWriter svg, GitCard card, TonePaint paint, string fontFamily, ITextMeasurer measurer)
	{
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-git-note");
		Box(svg, card.Box.MinX, card.Box.MinY, card.Box.Width, card.Box.Height, 3, paint.Fill, paint.Outline);
		var x = card.Box.MinX + GitEnhancedLayoutStep.CardPaddingX;
		var top = card.Box.MinY + GitEnhancedLayoutStep.CardPaddingY;
		const double Line = GitEnhancedLayoutStep.TextLine;
		if (card.Heading.Count > 0)
		{
			Text(svg, "stm-git-note-heading", card.Heading, int.MaxValue, x, top + (card.Heading.Count * Line / 2), false, Line, GitEnhancedLayoutStep.HeadingFont(fontFamily), paint.Text, paint.Text, measurer);
		}

		if (card.Lines.Count > 0)
		{
			Text(svg, "stm-git-note-text", card.Lines, int.MaxValue, x, top + (card.Heading.Count * Line) + (card.Lines.Count * Line / 2), false, Line, GitEnhancedLayoutStep.TextFont(fontFamily), paint.Text, paint.Text, measurer);
		}

		svg.EndElement();
	}

	private static void EndStroke(SvgWriter svg, string color, double width)
	{
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute(SvgName.StrokeWidth, width);
		svg.EndElement();
	}

	private static void Circle(SvgWriter svg, double x, double y, double radius, string fill, string? stroke, double width)
	{
		svg.StartElement("circle");
		svg.WriteAttribute("cx", Round(x));
		svg.WriteAttribute("cy", Round(y));
		svg.WriteAttribute("r", radius);
		svg.WriteAttribute(SvgName.Fill, fill);
		if (stroke is not null)
		{
			svg.WriteAttribute(SvgName.Stroke, stroke);
			svg.WriteAttribute(SvgName.StrokeWidth, width);
		}

		svg.EndElement();
	}

	/// <summary>A box with its outline inside its bounds.</summary>
	private static void Box(SvgWriter svg, double x, double y, double width, double height, double radius, string fill, string? stroke, double line = 1)
	{
		var inset = stroke is null ? 0 : line / 2;
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.X, Round(x + inset));
		svg.WriteAttribute(SvgName.Y, Round(y + inset));
		svg.WriteAttribute(SvgName.Width, Round(width - (2 * inset)));
		svg.WriteAttribute(SvgName.Height, Round(height - (2 * inset)));
		svg.WriteAttribute("rx", radius);
		svg.WriteAttribute("ry", radius);
		svg.WriteAttribute(SvgName.Fill, fill);
		if (stroke is not null)
		{
			svg.WriteAttribute(SvgName.Stroke, stroke);
			svg.WriteAttribute(SvgName.StrokeWidth, line);
		}

		svg.EndElement();
	}

	private static void Text(SvgWriter svg, string @class, List<string> lines, int quietFrom, double x, double middle, bool isCentred, double height, in FontSpec font, string color, string quiet, ITextMeasurer measurer)
	{
		var metrics = measurer.Measure("x", font);
		var baseline = middle - ((lines.Count - 1) * height / 2) + ((metrics.Ascent - metrics.Descent) / 2);
		svg.StartElement(SvgName.TextElement);
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute("font-family", font.Family);
		svg.WriteAttribute(SvgName.FontSize, font.Size);
		if (font.Weight != 400)
		{
			svg.WriteAttribute("font-weight", font.Weight);
		}

		svg.WriteAttribute(SvgName.TextAnchor, isCentred ? "middle" : "start");
		svg.WriteAttribute(SvgName.Fill, quietFrom == 0 ? quiet : color);
		if (lines.Count == 1)
		{
			svg.WriteAttribute(SvgName.X, Round(x));
			svg.WriteAttribute(SvgName.Y, Round(baseline));
			svg.WriteText(lines[0]);
			svg.EndElement();
			return;
		}

		for (var i = 0; i < lines.Count; i++)
		{
			svg.StartElement(SvgName.Tspan);
			svg.WriteAttribute(SvgName.X, Round(x));
			svg.WriteAttribute(SvgName.Y, Round(baseline + (i * height)));
			if (i >= quietFrom && quietFrom > 0)
			{
				svg.WriteAttribute(SvgName.Fill, quiet);
			}

			svg.WriteText(lines[i]);
			svg.EndElement();
		}

		svg.EndElement();
	}

	/// <summary>The edges of a break, as one closed shape or as two open lines. Both have their teeth at the same places.</summary>
	private readonly struct BreakPath(GitBreak gap, bool isClosed) : ISvgValue
	{
		private const double Tooth = 10;
		private const double Depth = 3;

		public bool TryFormat(Span<char> destination, out int written)
		{
			var text = new SvgText(destination);
			var length = Math.Abs(gap.To.X - gap.From.X) + Math.Abs(gap.To.Y - gap.From.Y);
			var teeth = Math.Max(1, (int)Math.Ceiling(length / Tooth));
			for (var i = 0; i <= teeth; i++)
			{
				Point(ref text, i == 0 ? "M" : "L", i, teeth, -1);
			}

			for (var i = 0; i <= teeth; i++)
			{
				Point(ref text, i == 0 && !isClosed ? "M" : "L", isClosed ? teeth - i : i, teeth, 1);
			}

			text.Append(isClosed ? "Z" : "");
			written = text.Length;
			return !text.Overflowed;
		}

		private void Point(ref SvgText text, string command, int tooth, int teeth, int side)
		{
			// An edge stands half a line inside the room of the break, so its stroke does too.
			const double Edge = GitEnhancedLayoutStep.BreakReach - Depth - 0.5;
			var part = (double)tooth / teeth;
			var across = (side * Edge) + (tooth % 2 == 0 ? -Depth : Depth);
			var (x, y) = (gap.From.X + ((gap.To.X - gap.From.X) * part), gap.From.Y + ((gap.To.Y - gap.From.Y) * part));
			var isUpright = gap.From.X == gap.To.X;
			text.Append(command);
			text.Append(Round(isUpright ? x + across : x));
			text.Append(",");
			text.Append(Round(isUpright ? y : y + across));
		}
	}

	/// <summary>Straight lines between points, with a round corner at each turn.</summary>
	private readonly struct RoundPath(List<(double X, double Y)> points) : ISvgValue
	{
		public bool TryFormat(Span<char> destination, out int written)
		{
			var text = new SvgText(destination);
			Point(ref text, "M", points[0].X, points[0].Y);
			for (var i = 1; i + 1 < points.Count; i++)
			{
				var (x, y) = points[i];
				var (before, after) = (points[i - 1], points[i + 1]);
				var radius = Math.Min(GitEnhancedLayoutStep.Bend, Math.Min(Length(before, x, y), Length(after, x, y)) / 2);
				Point(ref text, "L", x + (Math.Sign(before.X - x) * radius), y + (Math.Sign(before.Y - y) * radius));
				Point(ref text, "Q", x, y);
				Point(ref text, ",", x + (Math.Sign(after.X - x) * radius), y + (Math.Sign(after.Y - y) * radius));
			}

			if (points.Count > 1)
			{
				Point(ref text, "L", points[^1].X, points[^1].Y);
			}

			written = text.Length;
			return !text.Overflowed;
		}

		// Two points are always level or upright to each other.
		private static double Length((double X, double Y) from, double x, double y) => Math.Abs(from.X - x) + Math.Abs(from.Y - y);

		private static void Point(ref SvgText text, string command, double x, double y)
		{
			text.Append(command);
			text.Append(Round(x));
			text.Append(",");
			text.Append(Round(y));
		}
	}
}
