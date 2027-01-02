namespace SplashTheMusical.Diagrams.Figure;

/// <summary>The room that a figure's lines need, besides its two channels.</summary>
internal readonly struct FigureRoom(double leftOutside, double rightOutside, double start, double end, double underRow)
{
	/// <summary>The room outside the blocks at the left, or above them for a path to the right.</summary>
	public double LeftOutside { get; } = leftOutside;

	/// <summary>The room outside the blocks at the right, or below them for a path to the right.</summary>
	public double RightOutside { get; } = rightOutside;

	/// <summary>The room before the start of the path and of both sides.</summary>
	public double Start { get; } = start;

	/// <summary>The room after the end of the path and of both sides.</summary>
	public double End { get; } = end;

	public double UnderRow { get; } = underRow;
}

internal sealed partial class FigurePlacer
{
	/// <summary>The places with channels of the widths, which are rounded up to 8. A side with no block and no edge has no channel.</summary>
	/// <param name="leftChannel">The room between the path and the blocks at its left or above it.</param>
	/// <param name="rightChannel">The room between the path and the blocks at its right or below it.</param>
	public FigurePlaces Place(double leftChannel = LeastChannel, double rightChannel = LeastChannel, FigureRoom room = default)
	{
		var places = new FigurePlaces(_document.Direction);
		leftChannel = _left.HasChannel ? FigureCards.Up(leftChannel) : 0;
		rightChannel = _right.HasChannel ? FigureCards.Up(rightChannel) : 0;
		if (_turned)
		{
			PlaceToTheRight(places, leftChannel, rightChannel, room);
		}
		else
		{
			PlaceDown(places, leftChannel, rightChannel, room);
		}

		foreach (var hop in places.Hops)
		{
			if (hop.Hop.Point is { } point)
			{
				_ = places.Points.TryAdd(point, hop);
			}
		}

		AddBlocks(places, places.Row);
		AddBlocks(places, places.Path);
		AddBlocks(places, places.Left);
		AddBlocks(places, places.Right);
		return places;
	}

	private static void AddBlocks(FigurePlaces places, List<FigurePlacedBlock> blocks)
	{
		foreach (var block in blocks)
		{
			foreach (var name in block.Card.Block.Names)
			{
				_ = places.Blocks.TryAdd(name.Text, block);
			}
		}
	}

	private void PlaceDown(FigurePlaces places, double leftChannel, double rightChannel, FigureRoom room)
	{
		var (pathLeft, sideRight) = (_left.Width + leftChannel, _left.Width + leftChannel + _pathWidth + rightChannel);
		var body = room.LeftOutside + sideRight + _right.Width + room.RightOutside;
		var top = PlaceRow(places, body, room.UnderRow) + room.Start;
		var left = BodyLeft(places, body) + room.LeftOutside;
		(pathLeft, sideRight) = (pathLeft + left, sideRight + left);

		var (leftHeading, pathHeading, rightHeading) = (Heading(_left.Heading, _left.Width > 0 ? _left.Width : leftChannel), Heading(_document.Path?.Heading, _pathWidth), Heading(_right.Heading, _right.Width > 0 ? _right.Width : rightChannel));
		var heading = Math.Max(leftHeading.Height, Math.Max(pathHeading.Height, rightHeading.Height));
		top += heading > 0 ? FigureCards.Up(heading + HeadingGap, Grid) : 0;
		AddLabel(places, leftHeading, left, top - HeadingGap - leftHeading.Height);
		AddLabel(places, pathHeading, pathLeft, top - HeadingGap - pathHeading.Height);
		AddLabel(places, rightHeading, _right.Width > 0 ? sideRight : sideRight - rightChannel, top - HeadingGap - rightHeading.Height);

		var x = pathLeft + (_pathWidth / 2);
		for (var i = 0; i < _path.Count; i++)
		{
			places.Path.Add(new FigurePlacedBlock(_path[i], pathLeft, top + _starts[i]));
			if (i + 1 < _path.Count)
			{
				places.Hops.Add(HopDown(_hops[i], x, top + _hops[i].Start));
			}
		}

		foreach (var item in _left.Placed)
		{
			PlaceItem(places, places.Left, item, left + item.Across, top + item.Start + item.Before, above: true, item.Block is null ? FigureAnchor.End : FigureAnchor.Start);
		}

		foreach (var item in _right.Placed)
		{
			PlaceItem(places, places.Right, item, sideRight + item.Across, top + item.Start + item.Before, above: true, FigureAnchor.Start);
		}

		var end = Math.Max(PathEnd, Math.Max(_left.End, _right.End));
		places.LeftChannel = new FigureBox(pathLeft - leftChannel, top, leftChannel, leftChannel > 0 ? end : 0);
		places.RightChannel = new FigureBox(pathLeft + _pathWidth, top, rightChannel, rightChannel > 0 ? end : 0);
		places.LeftOutside = new FigureBox(left - room.LeftOutside, top, room.LeftOutside, end);
		places.RightOutside = new FigureBox(sideRight + _right.Width, top, room.RightOutside, end);
		places.End = top + end;
		places.Height = places.End + room.End;
	}

	private void PlaceToTheRight(FigurePlaces places, double leftChannel, double rightChannel, FigureRoom room)
	{
		var (aboveHeading, pathHeading, belowHeading) = (Heading(_left.Heading, MostHeadingRight), Heading(_document.Path?.Heading, MostHeadingRight), Heading(_right.Heading, MostHeadingRight));
		var heading = Math.Max(aboveHeading.Width, Math.Max(pathHeading.Width, belowHeading.Width));
		var start = room.Start + (heading > 0 ? FigureCards.Up(heading + PartGap) : 0);
		var end = Math.Max(PathEnd, Math.Max(_left.End, _right.End));
		var top = PlaceRow(places, start + end + room.End, room.UnderRow) + room.LeftOutside;
		var headingLeft = BodyLeft(places, start + end + room.End);
		var left = headingLeft + start;

		// A text over or under the path may reach further than its blocks.
		var half = pathHeading.Height / 2;
		for (var i = 0; i < _path.Count; i++)
		{
			half = Math.Max(half, _path[i].Height / 2);
			if (i < _hops.Count)
			{
				half = Math.Max(half, _hops[i].Event.Height + TextRise);
				half = Math.Max(half, _hops[i].Name is { } name ? name.Height + (_hops[i].Size / 2) + Grid : 0);
				half = Math.Max(half, _hops[i].Size / 2);
			}
		}

		half = FigureCards.Up(half, Grid);
		var above = Math.Max(_left.Depth, FigureCards.Up(aboveHeading.Height));
		var below = Math.Max(_right.Depth, FigureCards.Up(belowHeading.Height));
		var y = top + above + leftChannel + half;
		var belowTop = y + half + rightChannel;
		AddLabel(places, aboveHeading, headingLeft, top + above - aboveHeading.Height);
		AddLabel(places, pathHeading, headingLeft, y - (pathHeading.Height / 2));
		AddLabel(places, belowHeading, headingLeft, belowTop);
		for (var i = 0; i < _path.Count; i++)
		{
			places.Path.Add(new FigurePlacedBlock(_path[i], left + _starts[i], y - (_path[i].Height / 2)));
			if (i + 1 < _path.Count)
			{
				places.Hops.Add(HopToTheRight(_hops[i], left + _hops[i].Start, y));
			}
		}

		// The blocks stand next to the channel, and their stubs at the side that is away from the path.
		foreach (var item in _left.Placed)
		{
			PlaceItem(places, places.Left, item, left + item.Start, top + above - item.Across - item.Height, above: true, FigureAnchor.Start);
		}

		foreach (var item in _right.Placed)
		{
			PlaceItem(places, places.Right, item, left + item.Start, belowTop + item.Across, above: false, FigureAnchor.Start);
		}

		places.LeftChannel = new FigureBox(left, top + above, leftChannel > 0 ? end : 0, leftChannel);
		places.RightChannel = new FigureBox(left, y + half, rightChannel > 0 ? end : 0, rightChannel);
		places.LeftOutside = new FigureBox(left, top - room.LeftOutside, end, room.LeftOutside);
		places.RightOutside = new FigureBox(left, belowTop + below, end, room.RightOutside);
		places.End = left + end;
		places.Height = belowTop + below + room.RightOutside;
	}

	/// <summary>
	/// Places the row with its heading and its notes at the picture's top, and returns the top of what stands under it. A
	/// row that is wider than the picture goes on in a second line, and the notes stand beside it when there is room. A row
	/// that a line meets stays in one line with no note under it, so the line has a way to its block.
	/// </summary>
	/// <param name="under">The room for lines under the row.</param>
	private double PlaceRow(FigurePlaces places, double body, double under)
	{
		places.Width = Math.Max(body, FigureCards.Up(_tableWidth));
		if (_document.Row is not { } row)
		{
			return 0;
		}

		var most = Math.Max(places.Width, LeastRowWidth);
		var columns = _nets.TouchesRow ? _row.Count : Math.Max(1, (int)Math.Floor((most + RowGap) / (RowBlockWidth + RowGap)));
		var heading = Heading(row.Heading, most);
		AddLabel(places, heading, 0, 0);
		var y = heading.Height > 0 ? FigureCards.Up(heading.Height + HeadingGap, Grid) : 0;
		var top = y;
		var right = 0.0;
		if (_nets.TouchesRow && most - (_row.Count * (RowBlockWidth + RowGap)) + RowGap - SideGap < LeastNoteWidth)
		{
			y = AddNotes(places, row.Notes, 0, y, most, ref right);
			y += y > top ? HeadingGap : 0;
			top = y = FigureCards.Up(y, Grid);
		}

		for (var i = 0; i < _row.Count; i += columns)
		{
			var end = Math.Min(_row.Count, i + columns);
			var height = 0.0;
			for (var j = i; j < end; j++)
			{
				height = Math.Max(height, _row[j].Height);
			}

			var x = 0.0;
			for (var j = i; j < end; j++)
			{
				_row[j].Height = height;
				places.Row.Add(new FigurePlacedBlock(_row[j], x, y));
				right = Math.Max(right, x + RowBlockWidth);
				x += RowBlockWidth + RowGap;
				JoinRow(places);
			}

			y += height + (end < _row.Count ? RowGap : 0);
		}

		var besideLeft = right + SideGap;
		if (most - besideLeft >= LeastNoteWidth)
		{
			y = Math.Max(y, AddNotes(places, row.Notes, besideLeft, top, Math.Min(most - besideLeft, MostNoteWidth), ref right));
		}
		else if (!_nets.TouchesRow && row.Notes.Count > 0)
		{
			y = AddNotes(places, row.Notes, 0, y + HeadingGap, most, ref right);
		}

		places.Width = Math.Max(places.Width, FigureCards.Up(Math.Max(right, heading.Width)));
		places.RowEnd = FigureCards.Up(y, Grid);
		return places.RowEnd + PartGap + under;
	}

	/// <summary>Joins the last two blocks of the row, the first block of a line from above.</summary>
	private static void JoinRow(FigurePlaces places)
	{
		if (places.Row.Count < 2)
		{
			return;
		}

		var (from, to) = (places.Row[^2].Box, places.Row[^1].Box);
		var middle = to.Y - (RowGap / 2);
		places.RowLines.Add(new FigureStroke(
			from.Y == to.Y
				? [new FigurePoint(from.Right, from.MiddleY), new FigurePoint(to.X, to.MiddleY)]
				: [new FigurePoint(from.MiddleX, from.Bottom), new FigurePoint(from.MiddleX, middle), new FigurePoint(to.MiddleX, middle), new FigurePoint(to.MiddleX, to.Y)],
			hasArrowAtStart: false,
			hasArrowAtEnd: true));
	}

	/// <summary>Places the notes under each other and returns the bottom of the last.</summary>
	private double AddNotes(FigurePlaces places, List<string> notes, double x, double y, double width, ref double right)
	{
		var bottom = y;
		foreach (var note in notes)
		{
			var lines = _texts.Wrap(FigureTextKind.Note, FigureTexts.Runs(note), width);
			AddLabel(places, lines, x, y);
			right = Math.Max(right, x + lines.Width);
			bottom = y + lines.Height;
			y = bottom + HeadingGap;
		}

		return bottom;
	}

	/// <summary>The left at which what stands under a wider row, or over a wider table, is in the middle.</summary>
	private static double BodyLeft(FigurePlaces places, double body) => Math.Floor((places.Width - body) / 2 / Grid) * Grid;

	private FigureLines Heading(string? text, double width) => _texts.Wrap(FigureTextKind.Heading, FigureTexts.Runs(text), width);

	private static void AddLabel(FigurePlaces places, FigureLines lines, double x, double y)
	{
		if (lines.Lines.Count > 0)
		{
			places.Labels.Add(new FigureLabel(lines, x, y));
		}
	}

	private static FigurePlacedHop HopDown(HopPlan plan, double x, double y)
	{
		var hop = new FigurePlacedHop(plan.Hop, x, y, x, y + plan.Length);
		var text = plan.Name is null ? plan.Length : plan.NameAt == NamePlace.Left ? plan.Before - plan.Over : plan.Before;
		if (plan.Event.Lines.Count > 0)
		{
			hop.Event = new FigureLabel(plan.Event, x - TextGap, y + ((text - plan.Event.Height) / 2), FigureAnchor.End);
		}

		if (plan.Name is { } name)
		{
			var diamond = new FigureBox(x - (plan.Size / 2), y + plan.Before, plan.Size, plan.Size);
			hop.Diamond = diamond;
			hop.Name = plan.NameAt switch
			{
				NamePlace.Right => new FigureLabel(name, diamond.Right + (TextGap / 2), diamond.MiddleY - (name.Height / 2)),
				NamePlace.Left => new FigureLabel(name, diamond.X - (TextGap / 2), diamond.MiddleY - (name.Height / 2), FigureAnchor.End),
				_ => new FigureLabel(name, x + TextGap, diamond.Bottom + ((plan.After - name.Height) / 2)),
			};
		}

		return hop;
	}

	private static FigurePlacedHop HopToTheRight(HopPlan plan, double x, double y)
	{
		var hop = new FigurePlacedHop(plan.Hop, x, y, x + plan.Length, y);
		var text = plan.Name is null ? plan.Length : plan.NameAt == NamePlace.Left ? plan.Before - plan.Over : plan.Before;
		if (plan.Event.Lines.Count > 0)
		{
			hop.Event = new FigureLabel(plan.Event, x + (text / 2), y - TextRise - plan.Event.Height, FigureAnchor.Middle);
		}

		if (plan.Name is { } name)
		{
			var diamond = new FigureBox(x + plan.Before, y - (plan.Size / 2), plan.Size, plan.Size);
			hop.Diamond = diamond;
			hop.Name = plan.NameAt switch
			{
				NamePlace.Right => new FigureLabel(name, diamond.MiddleX, diamond.Bottom + Grid, FigureAnchor.Middle),
				NamePlace.Left => new FigureLabel(name, diamond.MiddleX, diamond.Y - Grid - name.Height, FigureAnchor.Middle),
				_ => new FigureLabel(name, diamond.Right + (plan.After / 2), y - TextRise - name.Height, FigureAnchor.Middle),
			};
		}

		return hop;
	}

	/// <summary>Places a block with its stub above or below it, or the sentence alone of a stub into the path.</summary>
	/// <param name="y">The top of the block, or of the sentence alone.</param>
	private static void PlaceItem(FigurePlaces places, List<FigurePlacedBlock> blocks, Item item, double x, double y, bool above, FigureAnchor anchor)
	{
		if (item.Card is { } card)
		{
			blocks.Add(new FigurePlacedBlock(card, x, y));
		}

		if (item.Target is not { } target)
		{
			return;
		}

		var middle = x + (item.Width / 2);
		FigureStub stub;
		double top;
		if (item.Card is null)
		{
			top = y;
			stub = new FigureStub(target, middle, y, y);
		}
		else if (above)
		{
			top = y - StubLength - Height(item);
			stub = new FigureStub(target, middle, y - StubLength + StubGap, y);
		}
		else
		{
			var bottom = y + item.Height;
			top = bottom + StubLength;
			stub = new FigureStub(target, middle, bottom + StubLength - StubGap, bottom);
		}

		foreach (var sentence in item.Sentences)
		{
			var label = new FigureLabel(sentence.Lines, anchor == FigureAnchor.End ? x + item.Width : x + sentence.SignRoom, top, anchor);
			stub.Sentences.Add(new FigureStubSentence(sentence.Edge, label, sentence.SignRoom > 0 ? FigureTones.SignBefore(label.Text, label.Box.X, top) : null));
			top += sentence.Lines.Height;
		}

		places.Stubs.Add(stub);
	}

	private static double Height(Item item)
	{
		var height = 0.0;
		foreach (var sentence in item.Sentences)
		{
			height += sentence.Lines.Height;
		}

		return height;
	}
}
