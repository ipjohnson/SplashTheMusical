namespace SplashTheMusical.Diagrams.Figure;

internal sealed partial class FigurePlacer
{
	/// <summary>The places with channels of the widths, which are rounded up to 8. A side with no block and no edge has no channel.</summary>
	/// <param name="leftChannel">The room between the path and the blocks at its left or above it.</param>
	/// <param name="rightChannel">The room between the path and the blocks at its right or below it.</param>
	public FigurePlaces Place(double leftChannel = LeastChannel, double rightChannel = LeastChannel)
	{
		var places = new FigurePlaces(_document.Direction);
		leftChannel = _left.HasChannel ? FigureCards.Up(leftChannel) : 0;
		rightChannel = _right.HasChannel ? FigureCards.Up(rightChannel) : 0;
		if (_turned)
		{
			PlaceToTheRight(places, leftChannel, rightChannel);
		}
		else
		{
			PlaceDown(places, leftChannel, rightChannel);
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

	private void PlaceDown(FigurePlaces places, double leftChannel, double rightChannel)
	{
		var (pathLeft, sideRight) = (_left.Width + leftChannel, _left.Width + leftChannel + _pathWidth + rightChannel);
		var body = sideRight + _right.Width;
		var top = PlaceRow(places, body);
		var left = BodyLeft(places, body);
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
		places.Height = top + end;
	}

	private void PlaceToTheRight(FigurePlaces places, double leftChannel, double rightChannel)
	{
		var (aboveHeading, pathHeading, belowHeading) = (Heading(_left.Heading, MostHeadingRight), Heading(_document.Path?.Heading, MostHeadingRight), Heading(_right.Heading, MostHeadingRight));
		var heading = Math.Max(aboveHeading.Width, Math.Max(pathHeading.Width, belowHeading.Width));
		var start = heading > 0 ? FigureCards.Up(heading + PartGap) : 0;
		var end = Math.Max(PathEnd, Math.Max(_left.End, _right.End));
		var top = PlaceRow(places, start + end);
		var headingLeft = BodyLeft(places, start + end);
		var left = headingLeft + start;

		// A text over or under the path may reach further than its blocks.
		var half = pathHeading.Height / 2;
		for (var i = 0; i < _path.Count; i++)
		{
			half = Math.Max(half, _path[i].Height / 2);
			if (i < _hops.Count)
			{
				half = Math.Max(half, _hops[i].Event.Height + TextRise);
				half = Math.Max(half, _hops[i].Name is { } name ? name.Height + (DiamondSize / 2) + Grid : 0);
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
		places.Height = belowTop + below;
	}

	/// <summary>
	/// Places the row with its heading and its notes at the picture's top, and returns the top of what stands under it. A
	/// row that is wider than the picture goes on in a second line, and the notes stand beside it when there is room.
	/// </summary>
	private double PlaceRow(FigurePlaces places, double body)
	{
		places.Width = body;
		if (_document.Row is not { } row)
		{
			return 0;
		}

		var most = Math.Max(body, LeastRowWidth);
		var columns = Math.Max(1, (int)Math.Floor((most + RowGap) / (RowBlockWidth + RowGap)));
		var heading = Heading(row.Heading, most);
		AddLabel(places, heading, 0, 0);
		var y = heading.Height > 0 ? FigureCards.Up(heading.Height + HeadingGap, Grid) : 0;
		var (top, right) = (y, 0.0);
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
			}

			y += height + (end < _row.Count ? RowGap : 0);
		}

		var besideLeft = right + SideGap;
		var beside = most - besideLeft >= LeastNoteWidth;
		var (noteLeft, noteTop) = beside ? (besideLeft, top) : (0, y + HeadingGap);
		foreach (var note in row.Notes)
		{
			var lines = _texts.Wrap(FigureTextKind.Note, FigureTexts.Runs(note), beside ? Math.Min(most - noteLeft, MostNoteWidth) : most);
			AddLabel(places, lines, noteLeft, noteTop);
			right = Math.Max(right, noteLeft + lines.Width);
			noteTop += lines.Height + HeadingGap;
			y = Math.Max(y, noteTop - HeadingGap);
		}

		places.Width = Math.Max(body, FigureCards.Up(Math.Max(right, heading.Width)));
		return FigureCards.Up(y, Grid) + PartGap;
	}

	/// <summary>The left at which what stands under a wider row is in the middle.</summary>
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
			var diamond = new FigureBox(x - (DiamondSize / 2), y + plan.Before, DiamondSize, DiamondSize);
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
			var diamond = new FigureBox(x + plan.Before, y - (DiamondSize / 2), DiamondSize, DiamondSize);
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
			stub.Sentences.Add(new FigureStubSentence(sentence.Edge, new FigureLabel(sentence.Lines, anchor == FigureAnchor.End ? x + item.Width : x, top, anchor)));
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
