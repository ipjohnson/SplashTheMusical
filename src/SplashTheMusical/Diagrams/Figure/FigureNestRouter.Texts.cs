namespace SplashTheMusical.Diagrams.Figure;

internal sealed partial class FigureNestRouter
{
	private const double ChipPaddingX = 5;
	private const double ChipPaddingY = 1;

	/// <summary>The gap between a text with its padding and its own line, and the one beside the line's arrow.</summary>
	private const double LineGap = 3;
	private const double ArrowGap = 8;

	/// <summary>The least gap between a text with its padding and a card or a border.</summary>
	private const double TextClear = 2;

	/// <summary>The least gap between a text with its padding and the words of a frame.</summary>
	private const double WordClear = 8;

	/// <summary>The least gap between a text and a line that is not its own, and between two texts.</summary>
	private const double OtherClear = 6;

	/// <summary>The round in which a text without a place asks the other lines to stay away from its own.</summary>
	private const int TriesBeside = 3;
	private const double ArrowLength = 10;
	private const double ArrowHalf = 5;

	/// <summary>The widths at which the text of an edge goes on in the next line. The gap between two blocks is low and wide, so the widest is the first.</summary>
	private static readonly double[] TextWidths = [200, 120, 88];

	/// <summary>The width of a text with a word that is wider than the first of <see cref="TextWidths"/>.</summary>
	private const double WidestTextWidth = 240;

	private List<FigureLines> Wraps(string? text)
	{
		var wraps = new List<FigureLines>();
		if (text is null)
		{
			return wraps;
		}

		var runs = FigureTexts.Runs(text);
		var word = Math.Ceiling(_placer.Texts.WidestWord(FigureTextKind.Edge, runs));
		foreach (var width in TextWidths)
		{
			if (wraps.Count == 0)
			{
				wraps.Add(_placer.Texts.Wrap(FigureTextKind.Edge, runs, Math.Clamp(word, width, WidestTextWidth)));
			}
			else if (word <= width && wraps[^1].Width > width)
			{
				wraps.Add(_placer.Texts.Wrap(FigureTextKind.Edge, runs, width));
			}
		}

		return wraps;
	}

	private static double ChipPadding(FigureLines lines, double signRoom) => ChipPaddingX + (signRoom > 0 ? Math.Ceiling(lines.Width * TextSlack) : 0);

	private static double ChipWidth(FigureLines lines, double signRoom) => Math.Ceiling(lines.Width) + signRoom + (2 * ChipPadding(lines, signRoom));

	private static double ChipHeight(FigureLines lines) => lines.Height + (2 * ChipPaddingY);

	/// <summary>How far the other lines stay from the upright parts of a line and from its level ones.</summary>
	private static (double Upright, double Level) ApartOf(Edge edge) =>
		edge.IsApart ? (ChipWidth(edge.Wraps[^1], edge.SignRoom) + LineGap + OtherClear, ChipHeight(edge.Wraps[0]) + LineGap + OtherClear) : (0, 0);

	/// <summary>Gives each text a place beside its line. Returns false when one has none and the blocks are to be placed again with more room.</summary>
	private bool PlaceTexts(bool isLast)
	{
		var taken = new List<Taken>();
		var solids = Solids();
		for (var i = 0; i < solids.Count; i++)
		{
			// The cards are the first. A text near the words of a frame would read as one of them.
			taken.Add(new Taken(solids[i], i < _nest.Cards.Count + _nest.Shared.Count ? TextClear : WordClear, null));
		}

		foreach (var frame in _nest.Frames)
		{
			var box = frame.Box;
			taken.Add(new Taken(new FigureBox(box.X, box.Y, box.Width, 0), TextClear, null));
			taken.Add(new Taken(new FigureBox(box.X, box.Bottom, box.Width, 0), TextClear, null));

			// At the seam it is the other half that starts, and no text lies on two fills.
			taken.Add(new Taken(new FigureBox(box.X, box.Y, 0, box.Height), TextClear, null));
			taken.Add(new Taken(new FigureBox(box.Right, box.Y, 0, box.Height), TextClear, null));
		}

		foreach (var edge in _edges)
		{
			edge.Chip = null;
			if (edge.Way is { } way)
			{
				for (var i = 1; i < way.Count; i++)
				{
					taken.Add(new Taken(FigureNestGrid.BoxOf(way[i - 1], way[i]), OtherClear, edge));
				}

				taken.Add(new Taken(ArrowBox(way[^1], way[^2]), TextClear, null));
				if (edge.Source.Stops[1].Both)
				{
					taken.Add(new Taken(ArrowBox(way[0], way[1]), TextClear, null));
				}
			}
		}

		var isDone = true;
		foreach (var edge in _edges)
		{
			_checkpoint.Check();
			if (edge.Way is not { } way || edge.Wraps.Count == 0)
			{
				continue;
			}

			var runs = RunsOf(way);
			if (Find(edge, runs, taken) is { } chip)
			{
				edge.Chip = chip;
				taken.Add(new Taken(chip.Box, OtherClear, null));
			}
			else if (!isLast && edge.LostTexts < MostTries)
			{
				edge.LostTexts++;
				if (edge.LostTexts == TriesBeside && edge.LostWays == 0)
				{
					edge.IsApart = true;
					isDone = false;
					continue;
				}

				isDone = !Grow(edge, runs) && isDone;
			}
		}

		return isDone;
	}

	private static FigureBox ArrowBox(FigurePoint tip, FigurePoint from)
	{
		var (x, y) = (Math.Sign(from.X - tip.X) * ArrowLength, Math.Sign(from.Y - tip.Y) * ArrowLength);
		return x == 0
			? new FigureBox(tip.X - ArrowHalf, Math.Min(tip.Y, tip.Y + y), 2 * ArrowHalf, ArrowLength)
			: new FigureBox(Math.Min(tip.X, tip.X + x), tip.Y - ArrowHalf, ArrowLength, 2 * ArrowHalf);
	}

	/// <summary>The first free place for a text, from the start of its line on.</summary>
	private FigureChip? Find(Edge edge, List<Run> runs, List<Taken> taken)
	{
		foreach (var run in runs)
		{
			foreach (var lines in edge.Wraps)
			{
				if (Find(edge, run, lines, taken) is { } chip)
				{
					return chip;
				}
			}
		}

		return null;
	}

	/// <summary>The free place beside a part of a line whose middle is nearest to the part's start, or to the middle of a short one.</summary>
	private FigureChip? Find(Edge edge, Run run, FigureLines lines, List<Taken> taken)
	{
		var (width, height) = (ChipWidth(lines, edge.SignRoom), ChipHeight(lines));
		var isLevel = run.From.Y == run.To.Y;
		var (start, end, size) = isLevel ? (run.From.X, run.To.X, width) : (run.From.Y, run.To.Y, height);
		var (length, way) = (Math.Abs(end - start), end < start ? -1 : 1);
		var best = Math.Min((size / 2) + Grid, length / 2);
		for (var shift = 0.0; best - shift >= 0 || best + shift <= length; shift += Grid)
		{
			foreach (var at in new[] { best + shift, best - shift })
			{
				if (at < 0 || at > length)
				{
					continue;
				}

				var middle = start + (way * at);
				foreach (var gap in new[] { LineGap, ArrowGap })
				{
					foreach (var isBefore in new[] { isLevel, !isLevel })
					{
						var box = isLevel
							? new FigureBox(middle - (width / 2), isBefore ? run.From.Y - gap - height : run.From.Y + gap, width, height)
							: new FigureBox(isBefore ? run.From.X - gap - width : run.From.X + gap, middle - (height / 2), width, height);
						if (IsFree(box, edge, taken))
						{
							var label = new FigureLabel(lines, box.X + ChipPadding(lines, edge.SignRoom) + edge.SignRoom, box.Y + ChipPaddingY);
							return new FigureChip(label, box, edge.SignRoom > 0 ? FigureTones.SignBefore(lines, label.X, label.Y) : null);
						}
					}
				}
			}
		}

		return null;
	}

	private bool IsFree(FigureBox box, Edge edge, List<Taken> taken)
	{
		if (box.X < 0 || box.Right > _places.Width)
		{
			return false;
		}

		foreach (var other in taken)
		{
			var gap = ReferenceEquals(other.Edge, edge) ? LineGap : other.Gap;
			if (other.Box.X < box.Right + gap && other.Box.Right > box.X - gap && other.Box.Y < box.Bottom + gap && other.Box.Bottom > box.Y - gap)
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	/// Makes the first gap between two blocks that the line passes high enough for its text, or sends a line that passes
	/// none through one. Returns false when there is nothing left to try.
	/// </summary>
	private bool Grow(Edge edge, List<Run> runs)
	{
		var needed = (2 * FigureNestGrid.Clear) + ChipHeight(edge.Wraps[0]) + LineGap + WordClear;
		for (var turn = 0; turn < 2; turn++)
		{
			foreach (var run in runs)
			{
				// The ends of an upright part are in the gaps beside its blocks, which a long one leaves in its middle.
				foreach (var part in run.From.Y == run.To.Y ? new[] { 0.5 } : [0.5, 0.1, 0.9])
				{
					var y = run.From.Y + (part * (run.To.Y - run.From.Y));
					if (GapAt(run, y) is { } gap && (turn == 1 || gap.Height < needed))
					{
						Grow(gap, Math.Max(GapStep, needed - gap.Height));
						return true;
					}
				}
			}

			if (turn == 0 && !edge.OnlyUpright)
			{
				edge.OnlyUpright = true;
				return true;
			}
		}

		return false;
	}

	private void Grow(Gap gap, double by)
	{
		by = FigureCards.Up(by, Grid);
		if (gap.Block is null)
		{
			_room.Top = Math.Max(_room.Top, gap.Height + by - _room.Gap);
			return;
		}

		// Two texts of a round may ask for the same gap, which then grows once.
		var rooms = gap.IsUnder ? _room.Under : _room.Above;
		rooms[gap.Block] = Math.Max(rooms.GetValueOrDefault(gap.Block), gap.Height + by - _room.Gap);
	}

	/// <summary>The gap between two blocks, or between one and its frame, that a part of a line is in at a height, or <c>null</c> when it stands beside a block there.</summary>
	private Gap? GapAt(Run run, double y)
	{
		var frame = run.Region < 0 ? null : _nest.Frames[run.Region];
		var (top, next, bottom) = (0.0, (FigureBlock?)null, double.PositiveInfinity);
		if (frame is not null)
		{
			foreach (var label in frame.Head.Card.Labels)
			{
				top = Math.Max(top, frame.Head.Box.Y + label.Box.Bottom);
			}

			foreach (var mark in frame.Head.Card.Marks)
			{
				top = Math.Max(top, frame.Head.Box.Y + mark.Box.Bottom);
			}

			if (y <= top)
			{
				return null;
			}
		}

		var isFirst = true;
		foreach (var block in frame is null ? _outermost[run.IsAtRight ? ^1 : 0] : _held[frame.Block])
		{
			var box = _boxes[block];
			if (box.Y < y && box.Bottom > y)
			{
				return null;
			}

			if (box.Bottom <= y)
			{
				(top, isFirst) = (Math.Max(top, box.Bottom), false);
			}
			else if (box.Y < bottom)
			{
				(next, bottom) = (block, box.Y);
			}
		}

		if (next is null)
		{
			return frame is null ? null : new Gap(frame.Block, isUnder: true, frame.Box.Bottom - top);
		}

		if (frame is not null || !isFirst)
		{
			return new Gap(next, isUnder: false, bottom - top);
		}

		foreach (var label in _places.Labels)
		{
			top = Math.Max(top, label.Box.Bottom);
		}

		// Without a heading there is nothing over the outermost blocks, and the picture has all the room there.
		return _places.Labels.Count == 0 ? null : new Gap(null, isUnder: false, bottom - top);
	}

	/// <summary>The innermost frame at a point, or -1.</summary>
	private int RegionAt(double x, double y) =>
		_nest.Frames.FindLastIndex(frame => x >= frame.Box.X && x < frame.Box.Right && y >= frame.Box.Y && y < frame.Box.Bottom);

	/// <summary>The parts of a line, each in one frame and at one side of the seam.</summary>
	private List<Run> RunsOf(List<FigurePoint> way)
	{
		var runs = new List<Run>();
		for (var i = 1; i < way.Count; i++)
		{
			var (from, to) = (way[i - 1], way[i]);
			var isLevel = from.Y == to.Y;
			var (start, end) = isLevel ? (from.X, to.X) : (from.Y, to.Y);
			var cuts = new List<double> { start, end };
			void Cut(double at)
			{
				if (at > Math.Min(start, end) && at < Math.Max(start, end) && !cuts.Contains(at))
				{
					cuts.Add(at);
				}
			}

			foreach (var frame in _nest.Frames)
			{
				Cut(isLevel ? frame.Box.X : frame.Box.Y);
				Cut(isLevel ? frame.Box.Right : frame.Box.Bottom);
			}

			if (isLevel && _nest.Seam is { } seam)
			{
				Cut(seam);
			}

			cuts.Sort((a, b) => start < end ? a.CompareTo(b) : b.CompareTo(a));
			for (var j = 1; j < cuts.Count; j++)
			{
				var middle = (cuts[j - 1] + cuts[j]) / 2;
				var (x, y) = isLevel ? (middle, from.Y) : (from.X, middle);
				var region = RegionAt(x, y);
				var (first, second) = isLevel ? (new FigurePoint(cuts[j - 1], y), new FigurePoint(cuts[j], y)) : (new FigurePoint(x, cuts[j - 1]), new FigurePoint(x, cuts[j]));

				// A frame elsewhere may have a border at the same place, which is no end of this part.
				if (j > 1 && runs[^1].Region == region && runs[^1].IsAtRight == IsAtRight(x))
				{
					runs[^1] = new Run(runs[^1].From, second, region, IsAtRight(x));
				}
				else
				{
					runs.Add(new Run(first, second, region, IsAtRight(x)));
				}

				// A line on the seam lies on the fills of both halves.
				if (x == _nest.Seam && RegionAt(x - 1, y) is var other && other != region)
				{
					runs.Add(new Run(first, second, other, isAtRight: false));
				}
			}
		}

		return runs;
	}

	private bool IsAtRight(double x) => _nest.Seam is { } seam && x >= seam;

	/// <summary>A straight part of a line in one frame.</summary>
	/// <param name="region">The place of the frame among the frames, or -1 for none.</param>
	private sealed class Run(FigurePoint from, FigurePoint to, int region, bool isAtRight)
	{
		public FigurePoint From { get; } = from;

		public FigurePoint To { get; } = to;

		public int Region { get; } = region;

		public bool IsAtRight { get; } = isAtRight;
	}

	/// <summary>A gap that may grow.</summary>
	/// <param name="block">The block under the gap, the frame whose last block is over it, or <c>null</c> for the gap under the headings.</param>
	private sealed class Gap(FigureBlock? block, bool isUnder, double height)
	{
		public FigureBlock? Block { get; } = block;

		public bool IsUnder { get; } = isUnder;

		public double Height { get; } = height;
	}

	/// <summary>A box that no text enters, or comes nearer to than its gap.</summary>
	/// <param name="edge">The edge whose line it is, or <c>null</c>.</param>
	private sealed class Taken(FigureBox box, double gap, Edge? edge)
	{
		public FigureBox Box { get; } = box;

		public double Gap { get; } = gap;

		public Edge? Edge { get; } = edge;
	}
}
