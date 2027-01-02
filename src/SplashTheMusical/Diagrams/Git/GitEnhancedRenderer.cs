using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>Draws a <see cref="GitLaneDrawing"/>, from the lines at the back to the texts at the front.</summary>
internal static class GitEnhancedRenderer
{
	private const double LineWidth = 2.5;
	private const double PickWidth = 1.5;

	/// <param name="players">What an animation of the graph draws, each part of it empty for a graph that plays none.</param>
	/// <remarks>
	/// Every graph has what stands at a commit in the group of the commit, and the name and the texts of a branch in the one
	/// of the branch, so each comes, fades and is scaled as one. The sign is the first shape of its group and the one a paint
	/// track changes. The rest is in a group of the class <c>label</c>, which <see cref="AnimationStylesheet"/> leaves as it is.
	/// </remarks>
	public static void Render(GitLaneDrawing drawing, SvgWriter svg, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint, AnimationPlayers players = default)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(measurer);
		var colors = drawing.Colors;
		var writer = new PartWriter(svg, colors, drawing.CornerRadius, fontFamily, measurer);
		var arrows = players.Plays ? GitAnimation.Arrows(drawing) : [];
		foreach (var path in drawing.Paths)
		{
			checkpoint.Check();
			var played = players.Start(svg, !players.Plays ? null : path.IsStart ? AnimationFollowers.TextsId(path.Owner) : path.Owner);
			Line(svg, path, played);
			foreach (var (x, y, isShared) in path.Onward)
			{
				if (!isShared || players.Plays)
				{
					svg.StartElement(SvgName.Path);
					svg.WriteAttribute(SvgName.Class, "stm-git-onward");
					svg.WriteAttribute(SvgName.D, $"M{Round(x)},{Round(y - 5)}L{Round(x + 8)},{Round(y)}L{Round(x)},{Round(y + 5)}Z");
					svg.WriteAttribute(SvgName.Fill, path.Color);
					svg.EndElement();
				}
			}

			svg.EndMarkers();
			if (players.Sheet is { } sheet && arrows.TryGetValue(path.Owner, out var arrow) && arrow == path)
			{
				sheet.WriteTravels(svg, path.Owner);
			}

			AnimationPlayers.End(svg, played);
		}

		var animated = new List<GitPath>(arrows.Values);

		// After every line, because two lines share the lane they end on.
		if (players.States is not null || players.Messages is not null)
		{
			foreach (var path in animated)
			{
				players.States?.WriteLink(svg, path.Owner, GitAnimation.PathData(path), WidthOf(path), DashOf(path));
				players.Messages?.WriteLink(svg, path.Owner);
			}
		}

		foreach (var gap in drawing.Breaks)
		{
			var played = players.Start(svg, players.Plays ? AnimationFollowers.TextsId(gap.Commit) : null);
			Break(svg, gap, colors);
			writer.Text(gap.Words);
			AnimationPlayers.End(svg, played);
		}

		if (players.States is { } behind)
		{
			States(svg, drawing, behind, isBehind: true);
		}

		foreach (var dot in drawing.Dots)
		{
			checkpoint.Check();
			var played = players.Start(svg, dot.Id);
			Start(svg, "stm-git-commit");
			svg.WriteAttribute(SvgName.DataId, dot.Id);
			WriteSignShape(svg, dot.Sign, dot.X, dot.Y, dot.Color, colors.Background);
			if (HasDetail(dot.Sign) || dot.Parts.Boxes.Count > 0)
			{
				Start(svg, "stm-git-detail label");
				WriteSignDetail(svg, dot.Sign, dot.X, dot.Y, dot.Color, colors.Background);
				writer.Parts(dot.Parts);
				svg.EndElement();
			}

			svg.EndElement();
			if (players.Scales(dot.Id))
			{
				AnimationStylesheet.WriteExtent(svg, GitAnimation.ScaleBox(dot));
			}

			AnimationPlayers.End(svg, played);
		}

		foreach (var lane in drawing.Lanes)
		{
			checkpoint.Check();
			if (lane.Parts.Boxes.Count > 0)
			{
				var played = players.Start(svg, lane.Id);
				Start(svg, "stm-git-branch");
				svg.WriteAttribute(SvgName.DataId, lane.Id);
				if (lane.Parts.Name is { } name)
				{
					writer.Name(name);
				}

				// Without a name no shape is the branch's own, so none of the others takes its paint.
				svg.BeginEffect(apart: false);
				writer.Parts(lane.Parts);
				svg.EndEffect(apart: false);
				svg.EndElement();
				if (players.Scales(lane.Id))
				{
					AnimationStylesheet.WriteExtent(svg, lane.Parts.Bounds());
				}

				AnimationPlayers.End(svg, played);
			}

			if (lane.Later.Count > 0)
			{
				var played = players.Start(svg, players.Plays ? AnimationFollowers.TextsId(lane.Id) : null);
				foreach (var name in lane.Later)
				{
					Start(svg, "stm-git-branch");
					svg.WriteAttribute(SvgName.DataId, lane.Id);
					writer.Name(name);
					svg.EndElement();
				}

				AnimationPlayers.End(svg, played);
			}
		}

		drawing.Frame.Write(svg);
		if (players.States is { } states)
		{
			States(svg, drawing, states, isBehind: false);
		}

		if (players.Messages is { } messages)
		{
			Tokens(svg, animated, messages);
		}
	}

	/// <summary>The width of a line.</summary>
	public static double WidthOf(GitPath path)
	{
		ArgumentNullException.ThrowIfNull(path);
		return path.Kind == GitLinkKind.CherryPick ? PickWidth : LineWidth;
	}

	private static string? DashOf(GitPath path) => path.Kind == GitLinkKind.CherryPick ? "4 3" : null;

	/// <summary>The replicas of the commits behind them, or the rings, badges, counts and meters in front of everything else.</summary>
	private static void States(SvgWriter svg, GitLaneDrawing drawing, StateDrawing states, bool isBehind)
	{
		List<ShapeBounds>? texts = null;
		foreach (var dot in drawing.Dots)
		{
			if (!(isBehind ? states.DrawsBehind(dot.Id) : states.Draws(dot.Id)))
			{
				continue;
			}

			if (texts is null)
			{
				texts = GitAnimation.Taken(drawing);
				Start(svg, isBehind ? "stm-replicas" : "stm-states");
			}

			var (x, y, size) = (Round(dot.X), Round(dot.Y), 2 * GitAnimation.ReachOf(dot.Sign));
			if (isBehind)
			{
				states.WriteBehind(svg, dot.Id, x, y, size, size);
			}
			else
			{
				states.WriteOn(svg, dot.Id, x, y, size, size, texts, GitAnimation.StackOf(drawing));
			}
		}

		if (texts is not null)
		{
			svg.EndElement();
		}
	}

	/// <summary>The tokens of the travels, in front of the states.</summary>
	private static void Tokens(SvgWriter svg, List<GitPath> arrows, MessageDrawing messages)
	{
		var started = false;
		foreach (var path in arrows)
		{
			if (!messages.DrawsTokens(path.Owner))
			{
				continue;
			}

			if (!started)
			{
				Start(svg, "stm-tokens");
				started = true;
			}

			messages.WriteTokens(svg, path.Owner);
		}

		if (started)
		{
			svg.EndElement();
		}
	}

	/// <summary>Writes the sign of a commit in the legend.</summary>
	public static void WriteSign(SvgWriter svg, GitSign sign, double x, double y, string color, string background)
	{
		ArgumentNullException.ThrowIfNull(svg);
		WriteSignShape(svg, sign, x, y, color, background);
		WriteSignDetail(svg, sign, x, y, color, background);
	}

	/// <summary>Writes the outer shape of a sign, in the colours that <see cref="GitAnimation.Target(GitLaneDrawing, AnimationElement)"/> gives.</summary>
	private static void WriteSignShape(SvgWriter svg, GitSign sign, double x, double y, string color, string background)
	{
		switch (sign)
		{
			case GitSign.Merge:
				Circle(svg, x, y, 6.5, background, color, 2);
				break;
			case GitSign.CherryPick:
				Circle(svg, x, y, 8.5, color, null, 0);
				break;
			case GitSign.Highlight or GitSign.HighlightMerge:
				Box(svg, x - 9, y - 9, 18, 18, 3, background, color, 2);
				break;
			case GitSign.Reverse:
				Circle(svg, x, y, 7.5, background, color, 2);
				break;
			default:
				Circle(svg, x, y, 6, color, background, 1.5);
				break;
		}
	}

	private static bool HasDetail(GitSign sign) => sign != GitSign.Commit;

	/// <summary>Writes what a sign has in its outer shape, which a plain commit has nothing in.</summary>
	private static void WriteSignDetail(SvgWriter svg, GitSign sign, double x, double y, string color, string background)
	{
		switch (sign)
		{
			case GitSign.Merge:
				Circle(svg, x, y, 3, color, null, 0);
				break;
			case GitSign.CherryPick:
				svg.StartElement(SvgName.Path);
				svg.WriteAttribute(SvgName.D, $"M{Round(x - 3)},{Round(y + 2)}L{Round(x + 0.5)},{Round(y - 5)}L{Round(x + 3)},{Round(y + 2)}");
				EndStroke(svg, background, 1.25);
				Circle(svg, x - 3, y + 2.5, 2.25, background, null, 0);
				Circle(svg, x + 3, y + 2.5, 2.25, background, null, 0);
				break;
			case GitSign.Highlight:
				Box(svg, x - 5, y - 5, 10, 10, 1.5, color, null);
				break;
			case GitSign.HighlightMerge:
				Circle(svg, x, y, 3.5, color, null, 0);
				break;
			case GitSign.Reverse:
				svg.StartElement(SvgName.Path);
				svg.WriteAttribute(SvgName.D, $"M{Round(x - 3)},{Round(y - 3)}L{Round(x + 3)},{Round(y + 3)}M{Round(x - 3)},{Round(y + 3)}L{Round(x + 3)},{Round(y - 3)}");
				EndStroke(svg, color, 2);
				break;
			default:
				break;
		}
	}

	private static double Round(double value) => FrameLayout.Round(value);

	private static void Start(SvgWriter svg, string @class)
	{
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, @class);
	}

	/// <param name="played">Whether the line is in the group of an animation, which paints it by its own attributes.</param>
	private static void Line(SvgWriter svg, GitPath path, bool played)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, path.Kind switch
		{
			GitLinkKind.Fork => "stm-git-fork",
			GitLinkKind.Merge => "stm-git-merge",
			GitLinkKind.CherryPick => "stm-git-pick",
			_ => "stm-git-lane",
		});
		if (!path.IsStart)
		{
			svg.WriteAttribute(SvgName.DataId, path.Owner);
			if (played)
			{
				svg.WriteAttribute("data-edge", "true");
			}
		}

		svg.WriteAttribute(SvgName.D, new GitPathData(path.Runs));
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, path.Color);
		svg.WriteAttribute(SvgName.StrokeWidth, WidthOf(path));
		if (DashOf(path) is { } dash)
		{
			svg.WriteAttribute(SvgName.StrokeDashArray, dash);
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

	/// <summary>Writes the names and the parts of the commits and the branches in the colours and the font of the render.</summary>
	private readonly struct PartWriter(SvgWriter svg, GitColors colors, double cornerRadius, string fontFamily, ITextMeasurer measurer)
	{
		public void Name(GitName name)
		{
			var box = name.Box;
			Box(svg, box.MinX, box.MinY, box.Width, box.Height, cornerRadius, name.Paint.Fill, name.Paint.Line);
			Write("stm-git-name", name.Lines, int.MaxValue, (box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2, true, GitEnhancedLayoutStep.LabelLine, GitEnhancedLayoutStep.NameFont(fontFamily), name.Paint.Text, name.Paint.Text);
		}

		/// <summary>Writes every part but the name.</summary>
		public void Parts(GitParts parts)
		{
			foreach (var text in parts.Texts)
			{
				Text(text);
			}

			foreach (var chip in parts.Chips)
			{
				Chip(chip);
			}

			foreach (var (number, x, y) in parts.Marks)
			{
				NumberedMark.Write(svg, colors.Tones, number, x, y, fontFamily, measurer);
			}

			foreach (var card in parts.Cards)
			{
				Card(card);
			}
		}

		public void Text(GitText text)
		{
			var (@class, height, font, quietFrom) = text.Kind switch
			{
				GitTextKind.Label => ("stm-git-label", GitEnhancedLayoutStep.LabelLine, GitEnhancedLayoutStep.LabelFont(fontFamily), text.QuietFrom),
				GitTextKind.Date => ("stm-git-date", GitEnhancedLayoutStep.TextLine, GitEnhancedLayoutStep.TextFont(fontFamily), 0),
				GitTextKind.About => ("stm-git-about", GitEnhancedLayoutStep.TextLine, GitEnhancedLayoutStep.TextFont(fontFamily), int.MaxValue),
				_ => ("stm-git-break-text", GitEnhancedLayoutStep.TextLine, GitEnhancedLayoutStep.TextFont(fontFamily), 0),
			};
			Write(@class, text.Lines, quietFrom, text.X, text.Middle, text.IsCentred, height, font, colors.Text, colors.Quiet);
		}

		private void Chip(GitChip chip)
		{
			var plain = colors.Tones[DiagramTone.Plain];
			var (box, middle) = (chip.Box, (chip.Box.MinY + chip.Box.MaxY) / 2);
			Start(svg, "stm-git-tag");
			Box(svg, box.MinX, box.MinY, box.Width, box.Height, 9, plain.Fill, plain.Outline);
			Circle(svg, box.MinX + 9, middle, 2, colors.Background, plain.Outline, 1);
			Write("stm-git-tag-text", chip.Lines, int.MaxValue, (box.MinX + GitEnhancedLayoutStep.ChipHole + box.MaxX) / 2, middle, true, GitEnhancedLayoutStep.ChipLine, GitEnhancedLayoutStep.ChipFont(fontFamily), plain.Text, plain.Text);
			svg.EndElement();
		}

		private void Card(GitCard card)
		{
			var paint = colors.Tones[DiagramTone.Plain];
			Start(svg, "stm-git-note");
			Box(svg, card.Box.MinX, card.Box.MinY, card.Box.Width, card.Box.Height, 3, paint.Fill, paint.Outline);
			var x = card.Box.MinX + GitEnhancedLayoutStep.CardPaddingX;
			var top = card.Box.MinY + GitEnhancedLayoutStep.CardPaddingY;
			const double Line = GitEnhancedLayoutStep.TextLine;
			if (card.Heading.Count > 0)
			{
				Write("stm-git-note-heading", card.Heading, int.MaxValue, x, top + (card.Heading.Count * Line / 2), false, Line, GitEnhancedLayoutStep.HeadingFont(fontFamily), paint.Text, paint.Text);
			}

			if (card.Lines.Count > 0)
			{
				Write("stm-git-note-text", card.Lines, int.MaxValue, x, top + (card.Heading.Count * Line) + (card.Lines.Count * Line / 2), false, Line, GitEnhancedLayoutStep.TextFont(fontFamily), paint.Text, paint.Text);
			}

			svg.EndElement();
		}

		private void Write(string @class, List<string> lines, int quietFrom, double x, double middle, bool isCentred, double height, in FontSpec font, string color, string quiet)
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
}

/// <summary>Straight lines between points, with a round corner at each turn, for each run of a line.</summary>
internal readonly struct GitPathData(List<List<(double X, double Y)>> runs) : ISvgValue
{
	public bool TryFormat(Span<char> destination, out int written)
	{
		var text = new SvgText(destination);
		foreach (var points in runs)
		{
			Run(ref text, points);
		}

		written = text.Length;
		return !text.Overflowed;
	}

	private static void Run(ref SvgText text, List<(double X, double Y)> points)
	{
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
	}

	// Two points are always level or upright to each other.
	private static double Length((double X, double Y) from, double x, double y) => Math.Abs(from.X - x) + Math.Abs(from.Y - y);

	private static void Point(ref SvgText text, string command, double x, double y)
	{
		text.Append(command);
		text.Append(FrameLayout.Round(x));
		text.Append(",");
		text.Append(FrameLayout.Round(y));
	}
}
