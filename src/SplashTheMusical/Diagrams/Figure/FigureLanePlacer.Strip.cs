namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// The strip, which is a row of bars over the lanes. In a figure with panels it has a clock of its own, and otherwise it
/// stands on that of the lanes. The words of a part that is too short for them stand over the strip, at a line from the part.
/// </summary>
internal sealed partial class FigureLanePlacer
{
	/// <summary>The gap between the strip and the first line of texts over it.</summary>
	private const double FlagGap = 8;

	/// <summary>How far from the start of a long part its line stands.</summary>
	private const double FlagInset = 8;
	private const int MostFlagLines = 4;

	/// <summary>How many lines of texts may stand over each other, past which a text stands under the picture.</summary>
	private const int MostFlags = 4;

	/// <summary>How many ticks of the source the strip's own clock has at least. A shorter one picks its ticks.</summary>
	private const double LeastTicks = 2;

	private static FigureLane LaneOf(FigureStrip strip) =>
		new(strip.Name, strip.Sentence, strip.Line, strip.Column) { Rows = [new FigureLaneRow { Spans = strip.Spans }] };

	/// <summary>The clock of the strip in a figure with panels, from its first start to its last end.</summary>
	private Panel PanelOf(FigureStrip strip)
	{
		var (start, end, runsOn) = (double.PositiveInfinity, double.NegativeInfinity, false);
		foreach (var span in strip.Spans)
		{
			start = Math.Min(start, span.Start);
			end = Math.Max(end, span.End ?? Math.Max(span.Start, _end));
			runsOn |= span.End is null;
		}

		end = Math.Max(end, start + 1);
		var tick = _time.Tick is { } given && (end - start) / given.Milliseconds >= LeastTicks ? given : null;
		return new Panel(0, start, end, tick) { IsStrip = true, TornRoom = runsOn ? TornRoom : 0 };
	}

	/// <summary>Puts the texts of each part of the strip in its bar, or else over it, or else under the picture.</summary>
	private void PlaceStripTexts(Lane lane)
	{
		var row = lane.Rows[0];
		var (fromLeft, fromRight) = (new List<Bar>(), new List<Bar>());
		foreach (var bar in row.Bars)
		{
			_context.Checkpoint.Check();
			(bar.TextsEnd, bar.HatchFrom) = (bar.Right, bar.Left);
			PlaceInside(bar, InnerWidth(bar, bar.Right - bar.Left));
			if (bar.HoldsName && (bar.HoldsWords || bar.Words.Count == 0))
			{
				continue;
			}

			bar.FlagX = Math.Min(bar.Left + FlagInset, (bar.Left + bar.Right) / 2);
			(FlagsOf(bar).Exists(flag => bar.FlagX + MomentGap + flag.Width <= bar.Panel.Right) ? fromRight : fromLeft).Add(bar);
		}

		// A text at the right of its line covers no line of a part before it, so those start with the last part. The texts at
		// the end of the strip stand at the left of their lines, and start with the first part.
		var (placed, late) = (new List<Bar>(), new List<Bar>());
		foreach (var bar in fromLeft)
		{
			PlaceFlag(bar, placed, late, isLeft: true);
		}

		for (var i = fromRight.Count - 1; i >= 0; i--)
		{
			PlaceFlag(fromRight[i], placed, late, isLeft: false);
		}

		// A number keeps off the lines over the strip, so the numbers come after all of them.
		SortByPlace(late);
		late.ForEach(bar => NumberPart(row, bar));
		lane.AboveHeight = placed.Count > 0 ? FlagGap : 0;
		for (var line = 0; line < MostFlags; line++)
		{
			var height = 0.0;
			foreach (var bar in placed)
			{
				if (bar.FlagLine == line)
				{
					bar.AboveFrom = lane.AboveHeight;
					height = Math.Max(height, bar.BesideHeight + StripGap);
				}
			}

			lane.AboveHeight += height;
		}

		lane.AboveHeight = FigureCards.Up(lane.AboveHeight, Grid);
	}

	/// <summary>The texts that a part does not hold, in lines of each width that they may have, the widest first.</summary>
	private List<(double Width, List<FigureLines> Lines)> FlagsOf(Bar bar)
	{
		var flags = new List<(double Width, List<FigureLines> Lines)>();
		var head = bar.HoldsName ? 0 : bar.HeadRoom;
		if (bar.Words.Count == 0)
		{
			flags.Add((head, []));
			return flags;
		}

		ReadOnlySpan<double> widths = [220, 150, 100];
		foreach (var width in widths)
		{
			if (Wrapped(bar, width / Slack, MostFlagLines) is { } lines)
			{
				flags.Add((Math.Max(head, Widest(lines) * Slack), lines));
			}
		}

		return flags;
	}

	/// <summary>Puts the texts of a part in the line nearest to the strip where they cover neither another text nor a line.</summary>
	private void PlaceFlag(Bar bar, List<Bar> placed, List<Bar> late, bool isLeft)
	{
		var found = false;
		foreach (var (width, lines) in FlagsOf(bar))
		{
			var x = isLeft ? bar.FlagX - MomentGap - width : bar.FlagX + MomentGap;
			var (left, right) = (Math.Min(x, bar.FlagX), Math.Max(x + width, bar.FlagX));
			if (x < bar.Panel.Left || right > bar.Panel.Right)
			{
				continue;
			}

			for (var line = 0; line < (found ? bar.FlagLine : MostFlags); line++)
			{
				var row = line;
				if (!placed.Exists(other => (other.FlagLine == row && other.FlagLeft < right + Clearance && left < other.FlagRight + Clearance)
					|| (other.FlagLine < row && other.FlagLeft < bar.FlagX + MomentGap && bar.FlagX - MomentGap < other.FlagRight)
					|| (other.FlagLine > row && left < other.FlagX + MomentGap && other.FlagX - MomentGap < right)))
				{
					found = true;
					(bar.FlagLine, bar.FlagLeft, bar.FlagRight, bar.Lines, bar.WordsX) = (line, left, right, lines, x);
					break;
				}
			}
		}

		if (found)
		{
			bar.IsAbove = true;
			bar.NameX = bar.HoldsName ? bar.NameX : bar.WordsX;
			placed.Add(bar);
			return;
		}

		late.Add(bar);
	}

	/// <summary>Puts a number at a part whose texts have no room over the strip.</summary>
	private void NumberPart(Row row, Bar bar)
	{
		bar.HasName = bar.HoldsName;
		if (bar.HoldsName && bar.HeadRoom + HeadGap + _markWidth <= InnerWidth(bar, bar.Right - bar.Left))
		{
			PutNumber(bar, bar.NameX + bar.HeadRoom + HeadGap, inBar: true);
			bar.HatchFrom += HeadGap + _markWidth;
			return;
		}

		PutNumberNear(row, bar, bar.Left, 0, isInBar: !bar.HoldsName);
	}

	/// <summary>Adds the lines from the parts of the strip to their texts, with a gap at each number.</summary>
	private void DrawStrip()
	{
		if (_strip is null)
		{
			return;
		}

		var numbers = _lanes.Numbers.ConvertAll(static number => number.Box);
		foreach (var bar in _strip.Rows[0].Bars)
		{
			if (bar.IsAbove)
			{
				var top = _strip.RowsTop - bar.AboveFrom - bar.BesideHeight;
				var line = new FigureStroke([new(bar.FlagX, top), new(bar.FlagX, bar.Box.Y)], hasArrowAtStart: false, hasArrowAtEnd: false);
				AddGaps(line, numbers);
				_lanes.Flags.Add(line);
			}
		}
	}
}
