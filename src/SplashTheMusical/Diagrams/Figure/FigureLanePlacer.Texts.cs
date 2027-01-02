using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// The texts of the spans. A name stands in its bar, or beside it when it is too short, and the sentence, the rows and the
/// notes of a span in the bar under the name or beside it. What finds no free place is a number, and its text stands under
/// the picture.
/// </summary>
internal sealed partial class FigureLanePlacer
{
	private const double BarPadding = 8;
	private const double BarPaddingY = 3;

	/// <summary>The part of a wait's bar that its hatch keeps, because no text stands on a hatch.</summary>
	private const double HatchRoom = 16;

	/// <summary>The gap between a bar and the text beside it.</summary>
	private const double TextGap = 6;

	/// <summary>The gap between a text and what stands after it in its row.</summary>
	private const double Clearance = 8;

	/// <summary>The room that a line of the clock leaves at each side of a text.</summary>
	private const double TextInset = 2;
	private const double HeadGap = 6;
	private const double WidestInside = 480;
	private const double WidestBeside = 240;
	private const double NumberRow = NumberedMark.Height + 4;

	private const int MostLines = 3;

	/// <summary>How many lines of numbers over or under a row leave the lines of the moments free.</summary>
	private const int NumberLines = 2;

	/// <summary>The part of a name's width that is left free, for a font that draws it wider than STM measures it.</summary>
	private const double Slack = 1.05;

	private Bar Measure(FigureSpan span, int index)
	{
		var block = span.Block;
		var tone = FigureTones.OfRole(_document, FigureTones.RoleOf(block));
		var bar = new Bar(span, index, tone, _texts.Wrap(FigureTextKind.Span, FigureTexts.Runs(block.Names), double.PositiveInfinity))
		{
			SignRoom = _tones[tone].Sign == ToneSign.None ? 0 : FigureTones.SignRoom,
		};
		foreach (var mark in block.Marks)
		{
			bar.Marks.Add(_texts.Wrap(FigureTextKind.Mark, [new FigureRun(mark)], double.PositiveInfinity));
		}

		bar.HeadRoom = bar.SignRoom + Math.Ceiling(bar.Name.Width * Slack) + MarksWidth(bar);
		void Add(List<FigureRun> runs)
		{
			if (_texts.WidestWord(FigureTextKind.Sentence, runs) > 0)
			{
				bar.Words.Add(runs);
			}
		}

		Add(FigureTexts.Runs(block.Sentence));
		foreach (var row in block.Rows)
		{
			var runs = new List<FigureRun>();
			if (row.Heading is { } heading)
			{
				runs.AddRange(FigureTexts.Runs(heading + ":", bold: true));
				runs.Add(new FigureRun(" "));
			}

			runs.AddRange(FigureTexts.Runs(row.Text));
			Add(runs);
		}

		block.Notes.ForEach(note => Add(FigureTexts.Runs(note)));
		return bar;
	}

	private static double MarksWidth(Bar bar)
	{
		var width = 0.0;
		foreach (var mark in bar.Marks)
		{
			width += HeadGap + FigureCards.PillWidth(mark);
		}

		return width;
	}

	/// <summary>The width of a bar that its texts may take.</summary>
	private static double InnerWidth(Bar bar, double width) =>
		width - (2 * BarPadding) - (bar.Span.Block.Wait ? HatchRoom : 0) - (bar.Span.End is null ? ClockBar.ToothDepth : 0);

	private void PlaceTexts(Row row)
	{
		for (var i = 0; i < row.Bars.Count; i++)
		{
			_context.Checkpoint.Check();
			var bar = row.Bars[i];
			bar.TextsEnd = bar.Right;
			bar.HatchFrom = bar.Left;
			var from = bar.Right + TextGap;
			var right = i + 1 < row.Bars.Count ? row.Bars[i + 1].Left : _plotRight;
			var room = FirstLine(row, from, right) - Clearance - from;
			var left = i > 0 ? row.Bars[i - 1].TextsEnd : _plotLeft;
			PlaceTexts(row, bar, left, room);
		}
	}

	/// <param name="left">Where the bar before this one and its texts end.</param>
	/// <param name="room">The width at the right of the bar that nothing stands in.</param>
	private void PlaceTexts(Row row, Bar bar, double left, double room)
	{
		var (from, inner) = (bar.Right + TextGap, InnerWidth(bar, bar.Right - bar.Left));
		if (bar.HeadRoom <= inner)
		{
			(bar.HoldsName, bar.NameX) = (true, bar.Left + BarPadding);
			bar.HatchFrom = bar.NameX + bar.HeadRoom + BarPadding;
			if (bar.Words.Count == 0)
			{
				return;
			}

			if (Wrapped(bar, Math.Min(inner, WidestInside) / Slack, MostLines - 1) is { } inside)
			{
				(bar.HoldsWords, bar.WordsX, bar.Lines) = (true, bar.NameX, inside);
				bar.HatchFrom = Math.Max(bar.HatchFrom, bar.NameX + (Widest(inside) * Slack) + BarPadding);
			}
			else if (Wrapped(bar, Math.Min(room, WidestBeside) / Slack, MostLines) is { } beside)
			{
				(bar.WordsX, bar.Lines) = (from, beside);
				bar.TextsEnd = from + (Widest(beside) * Slack);
			}
			else if (bar.HeadRoom + HeadGap + _markWidth <= inner)
			{
				PutNumber(bar, bar.NameX + bar.HeadRoom + HeadGap, inBar: true);
				bar.HatchFrom += HeadGap + _markWidth;
			}
			else
			{
				PutNumberNear(row, bar, left, room, isInBar: false);
			}

			return;
		}

		if (bar.HeadRoom <= room)
		{
			bar.NameX = from;
			bar.TextsEnd = from + bar.HeadRoom;
			if (bar.Words.Count == 0)
			{
				return;
			}

			if (Wrapped(bar, Math.Min(room, WidestBeside) / Slack, MostLines - 1) is { } under)
			{
				(bar.WordsX, bar.Lines) = (from, under);
				bar.TextsEnd = Math.Max(bar.TextsEnd, from + (Widest(under) * Slack));
			}
			else if (bar.HeadRoom + HeadGap + _markWidth <= room)
			{
				PutNumber(bar, bar.TextsEnd + HeadGap, inBar: false);
				bar.TextsEnd += HeadGap + _markWidth;
			}
			else
			{
				PutNumberNear(row, bar, left, 0, isInBar: true);
			}

			return;
		}

		// A name of several words may stand in its bar in two lines or three.
		var names = FigureTexts.Runs(bar.Span.Block.Names);
		var narrow = (inner - bar.SignRoom) / Slack;
		if (bar.Marks.Count == 0 && _texts.WidestWord(FigureTextKind.Span, names) <= narrow
			&& _texts.Wrap(FigureTextKind.Span, names, narrow) is { } lines && lines.Lines.Count <= MostLines)
		{
			(bar.HoldsName, bar.NameX, bar.Name) = (true, bar.Left + BarPadding, lines);
			bar.HatchFrom = bar.NameX + bar.SignRoom + (lines.Width * Slack) + BarPadding;
			if (bar.Words.Count > 0)
			{
				PutNumberNear(row, bar, left, room, isInBar: false);
			}

			return;
		}

		var end = bar.Left - TextGap;
		if (end - LastLine(row, left, end) - Clearance >= bar.HeadRoom)
		{
			bar.NameX = end - bar.HeadRoom;
			if (bar.Words.Count > 0)
			{
				PutNumberNear(row, bar, left, room, isInBar: true);
			}

			return;
		}

		bar.HasName = false;
		PutNumberNear(row, bar, left, room, isInBar: true);
	}

	/// <summary>The sentence, the rows and the notes of a span in lines of a width, or <c>null</c> when they take more lines or a word is wider.</summary>
	private List<FigureLines>? Wrapped(Bar bar, double width, int most)
	{
		var wrapped = new List<FigureLines>();
		var count = 0;
		foreach (var words in bar.Words)
		{
			if (_texts.WidestWord(FigureTextKind.Sentence, words) > width)
			{
				return null;
			}

			var lines = _texts.Wrap(FigureTextKind.Sentence, words, width);
			wrapped.Add(lines);
			count += lines.Lines.Count;
		}

		return count <= most ? wrapped : null;
	}

	private static double Widest(List<FigureLines> texts)
	{
		var widest = 0.0;
		foreach (var text in texts)
		{
			widest = Math.Max(widest, text.Width);
		}

		return widest;
	}

	/// <summary>The left of the first line of a moment after <paramref name="from"/> that runs through the row or ends at it, or <paramref name="to"/>.</summary>
	private double FirstLine(Row row, double from, double to)
	{
		foreach (var moment in _moments)
		{
			if (moment.Touches(row.At) && moment.X > from - (TextGap / 2) && moment.X < to)
			{
				to = moment.X;
			}
		}

		return to;
	}

	private double LastLine(Row row, double from, double to)
	{
		foreach (var moment in _moments)
		{
			if (moment.Touches(row.At) && moment.X > from && moment.X < to + (TextGap / 2))
			{
				from = moment.X;
			}
		}

		return from;
	}

	/// <summary>Puts the number of what has no room in the bar or beside it, or else over or under it.</summary>
	/// <param name="isInBar">Whether the bar holds no text, so that the number may stand there.</param>
	private void PutNumberNear(Row row, Bar bar, double left, double room, bool isInBar)
	{
		if (isInBar && _markWidth + 2 <= bar.Right - bar.Left)
		{
			PutNumber(bar, ((bar.Left + bar.Right) / 2) - (_markWidth / 2), inBar: true);
			return;
		}

		if (_markWidth <= room)
		{
			PutNumber(bar, bar.Right + TextGap, inBar: false);
			bar.TextsEnd = bar.Right + TextGap + _markWidth;
			return;
		}

		var end = bar.Left - TextGap;
		if (isInBar && !bar.HasName && end - LastLine(row, left, end) - Clearance >= _markWidth)
		{
			PutNumber(bar, end - _markWidth, inBar: false);
			return;
		}

		// A line of a moment may end at the bar from each side, so the number moves beside it, and gets a gap in it at last.
		var middle = Math.Clamp((bar.Left + bar.Right) / 2, _plotLeft + (_markWidth / 2), _plotRight - (_markWidth / 2));
		ReadOnlySpan<double> beside = [0, -_markWidth, _markWidth];
		for (var line = 1; ; line++)
		{
			for (var side = 0; side < 2; side++)
			{
				foreach (var offset in beside)
				{
					var (at, x) = (side == 0 ? line : -line, middle + offset);
					if (x - (_markWidth / 2) < _plotLeft || x + (_markWidth / 2) > _plotRight || !IsFree(row, at, x))
					{
						continue;
					}

					(row.Under, row.Over) = side == 0 ? (Math.Max(row.Under, line), row.Over) : (row.Under, Math.Max(row.Over, line));
					PutNumber(row, bar, at, x);
					return;
				}
			}
		}
	}

	private bool IsFree(Row row, int line, double x)
	{
		if (row.Numbers.Exists(other => other.Line == line && Math.Abs(other.X - x) < _markWidth + 2))
		{
			return false;
		}

		var at = row.At + (line > 0 ? 2 * Edge : -2 * Edge);
		return Math.Abs(line) > NumberLines || !_moments.Exists(moment => moment.Low < at && moment.High > at && Math.Abs(moment.X - x) < (_markWidth / 2) + 2);
	}

	private void PutNumber(Row row, Bar bar, int line, double middle)
	{
		row.Numbers.Add((line, middle));
		PutNumber(bar, middle - (_markWidth / 2), inBar: false);
		bar.NumberLine = line;
	}

	private void PutNumber(Bar bar, double x, bool inBar)
	{
		_lanes.Notes.Add(NoteOf(bar));
		_faults++;
		(bar.Number, bar.NumberX, bar.NumberInBar) = (_lanes.Notes.Count, x, inBar);
	}

	/// <summary>What stands under the picture of a span: its texts, after its role and its times when its name has no room either.</summary>
	private FrameNote NoteOf(Bar bar)
	{
		var block = bar.Span.Block;
		var parts = new List<string>();
		if (!bar.HasName)
		{
			var says = new List<string>(block.Marks);
			if (FigureTones.RoleOf(block) is { } role)
			{
				says.Insert(0, role);
			}

			says.Add(bar.Span.End is { } end ? $"{_time.Shown(bar.Span.Start)} to {_time.Shown(end, bar.Span.Start)}" : $"from {_time.Shown(bar.Span.Start)} on");
			parts.Add(string.Join(", ", says));
		}

		if (!string.IsNullOrWhiteSpace(block.Sentence))
		{
			parts.Add(block.Sentence);
		}

		foreach (var row in block.Rows)
		{
			parts.Add(row.Heading is { } heading ? $"{heading}: {row.Text}" : row.Text);
		}

		parts.AddRange(block.Notes);
		var name = block.Names[0];
		return new FrameNote(string.Join("<br/>", parts), name.Code ? $"`{name.Text}`" : name.Text);
	}

	/// <summary>Places a bar with its texts in the middle of its row.</summary>
	private void DrawBar(Row row, Bar bar)
	{
		var box = new FigureBox(bar.Left, row.Middle - (row.BarHeight / 2), bar.Right - bar.Left, row.BarHeight);
		bar.Box = box;
		var drawn = new FigureLaneBar(bar.Span, bar.Tone, box) { HoldsName = bar.HoldsName, HoldsWords = bar.HoldsWords, HatchFrom = Math.Min(bar.HatchFrom, bar.Right) };
		_lanes.Bars.Add(drawn);
		var middle = row.Middle;
		if (bar.HasName)
		{
			var y = Math.Round(row.Middle - ((bar.HoldsName ? bar.InnerHeight : bar.BesideHeight) / 2));
			y += (bar.HeadHeight - bar.Name.Height) / 2;
			middle = y + (bar.Name.LineHeight / 2);
			if (bar.SignRoom > 0)
			{
				drawn.Sign = FigureTones.SignBefore(bar.Name, bar.NameX + bar.SignRoom, y);
			}

			drawn.Labels.Add(new FigureLabel(bar.Name, bar.NameX + bar.SignRoom, y));
			var x = bar.NameX + bar.HeadRoom - MarksWidth(bar);
			for (var i = 0; i < bar.Marks.Count; i++)
			{
				var mark = FigureCards.PillAt(bar.Span.Block.Marks[i], bar.Marks[i], x + HeadGap, middle);
				drawn.Marks.Add(mark);
				x = mark.Box.Right;
			}
		}

		var isUnderName = bar.HoldsName == bar.HoldsWords;
		var top = Math.Round(row.Middle - ((bar.HoldsWords ? bar.InnerHeight : bar.BesideHeight) / 2)) + (isUnderName && bar.HasName ? bar.HeadHeight : 0);
		foreach (var lines in bar.Lines)
		{
			drawn.Labels.Add(new FigureLabel(lines, bar.WordsX, top));
			top += lines.Height;
		}

		if (bar.Number > 0)
		{
			var isAfterName = bar.NumberInBar == bar.HoldsName && bar.HasName && bar.NumberLine == 0;
			var at = bar.NumberLine > 0 ? row.Top + row.Height + ((bar.NumberLine - 0.5) * NumberRow)
				: bar.NumberLine < 0 ? row.Top + ((bar.NumberLine + 0.5) * NumberRow)
				: isAfterName ? middle
				: row.Middle;
			_lanes.Numbers.Add(new FigureLaneNumber(bar.Number, new FigureBox(bar.NumberX, at - (NumberedMark.Height / 2), _markWidth, NumberedMark.Height), bar.NumberInBar));
		}
	}

	/// <summary>A span with what is known of its bar and its texts.</summary>
	private sealed class Bar(FigureSpan span, int index, DiagramTone tone, FigureLines name)
	{
		public FigureSpan Span { get; } = span;

		/// <summary>The place of the span in its row of the source.</summary>
		public int Index { get; } = index;

		public DiagramTone Tone { get; } = tone;

		public FigureLines Name { get; set; } = name;

		public double SignRoom { get; init; }

		public List<FigureLines> Marks { get; } = [];

		/// <summary>The width of the sign, the name and the marks beside each other.</summary>
		public double HeadRoom { get; set; }

		/// <summary>The height of the name and of the marks after it, which are taller than one line.</summary>
		public double HeadHeight => Name.Height + (Marks.Count == 0 ? 0 : 2 * Math.Max(0, Math.Ceiling((FigureCards.PillHeight(Marks[0]) - Name.Height) / 2)));

		/// <summary>The sentence, the rows and the notes.</summary>
		public List<List<FigureRun>> Words { get; } = [];

		public Row? Row { get; set; }

		public double Left { get; set; }

		public double Right { get; set; }

		public FigureBox Box { get; set; }

		/// <summary>Whether the name stands in the bar or beside it, and not under the picture.</summary>
		public bool HasName { get; set; } = true;

		public bool HoldsName { get; set; }

		/// <summary>The left of the sign and the name.</summary>
		public double NameX { get; set; }

		public bool HoldsWords { get; set; }

		public double WordsX { get; set; }

		/// <summary>The sentence, the rows and the notes as they are broken, or none when they stand under the picture.</summary>
		public List<FigureLines> Lines { get; set; } = [];

		/// <summary>Where the bar and the texts at its right end.</summary>
		public double TextsEnd { get; set; }

		public double HatchFrom { get; set; }

		/// <summary>The number of its text under the picture, or 0.</summary>
		public int Number { get; set; }

		public double NumberX { get; set; }

		public bool NumberInBar { get; set; }

		/// <summary>The line of numbers over or under the bars that it stands in, or 0 for the bar's own height.</summary>
		public int NumberLine { get; set; }

		/// <summary>The height of the texts in the bar.</summary>
		public double InnerHeight => Math.Max((HasName && HoldsName ? HeadHeight : 0) + (HoldsWords ? Height(Lines) : 0), NumberInBar ? NumberedMark.Height : 0);

		/// <summary>The height of the texts beside the bar.</summary>
		public double BesideHeight => Math.Max((HasName && !HoldsName ? HeadHeight : 0) + (HoldsWords ? 0 : Height(Lines)), Number > 0 && !NumberInBar && NumberLine == 0 ? NumberedMark.Height : 0);
	}
}
