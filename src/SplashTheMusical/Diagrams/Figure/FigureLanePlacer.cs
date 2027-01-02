using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Places a figure of lanes on one clock. The names of the lanes and of their rows stand at the left, and at the right is
/// the <see cref="GanttClock"/> of the enhanced gantt chart with a band under it for each lane. The bars and the moments
/// stand where their times are, and each text takes a free place near them.
/// </summary>
/// <remarks>
/// What a line crosses is known before any height is. So the strips and the rows are numbered from top to bottom, and a line
/// runs from one number to another. The rows come first, then the lines, then the texts, and the heights last.
/// </remarks>
internal sealed partial class FigureLanePlacer
{
	private const double Grid = 4;
	private const double Padding = 12;

	/// <summary>The gap between the names of the lanes, those of the rows and the bands' clock.</summary>
	private const double ColumnGap = 16;
	private const double LeastRowName = 40;
	private const double MostRowName = 160;
	private const double LaneGap = 12;
	private const double LanePadding = 12;

	/// <summary>The gap between two rows, and between a row and the texts of the moments, which an arrow's head needs.</summary>
	private const double RowGap = 12;
	private const double ClockGap = 4;

	/// <summary>The room between the clock and the edges of the bands.</summary>
	private const double ClockInset = 8;
	private const double LeastBar = 3;
	private const double LeastBarHeight = 24;

	/// <summary>The height of a lane with moments alone, where their lines start.</summary>
	private const double NoRows = 8;

	/// <summary>How far a span that runs on goes past the end of the clock.</summary>
	private const double TornRoom = 28;

	/// <summary>The most that the clock gives up for the texts at the right of the last bars.</summary>
	private const double MostAfter = 160;

	/// <summary>Half the distance between the two edges of a bar, in the numbers of the strips and the rows.</summary>
	private const double Edge = 0.25;

	private readonly FigureDocument _document;
	private readonly FigureClock _time;
	private readonly DiagramRenderContext _context;
	private readonly string _family;
	private readonly FigureTexts _texts;
	private readonly DiagramTones _tones;
	private readonly FigureLanePlaces _lanes = new();
	private readonly FigurePlaces _places;
	private readonly List<Lane> _all = [];
	private readonly double _markWidth;
	private readonly double _laneWidth;
	private readonly double _rowWidth;
	private readonly double _plotLeft;
	private readonly double _plotRight;
	private readonly double _end;
	private readonly bool _hasTorn;
	private readonly GanttClock _clock;

	/// <summary>How many texts have no room where they belong, by which one width is better than another.</summary>
	private int _faults;

	private FigureLanePlacer(FigureDocument document, FigureClock time, DiagramRenderContext context, double width)
	{
		_document = document;
		_time = time;
		_context = context;
		_family = Mermaid.FontFamily(context.Config);
		_texts = new FigureTexts(context.TextMeasurer, _family, context.Checkpoint);
		_tones = DiagramTones.Of(context);
		_places = new FigurePlaces(FigureDirection.Down) { Lanes = _lanes };
		_end = Math.Max(EndOf(document, time), time.Start + 1);
		var (spans, hasOpen) = (0, time.End is null);
		foreach (var lane in document.Lanes)
		{
			_all.Add(new Lane(lane, _all.Count));
			foreach (var row in lane.Rows)
			{
				spans += row.Spans.Count;
				hasOpen |= row.Spans.Exists(static span => span.End is null);
			}
		}

		_hasTorn = hasOpen;
		_lanes.RunsOn = time.End is null;
		_markWidth = NumberedMark.Width(Math.Max(1, spans), _family, context.TextMeasurer);
		(_laneWidth, _rowWidth) = (LaneWidth(), RowWidth());
		_plotLeft = Padding + _laneWidth + ColumnGap + (_rowWidth > 0 ? _rowWidth + ColumnGap : 0);
		_plotRight = _plotLeft + width;
		foreach (var lane in _all)
		{
			Measure(lane);
		}

		_clock = ClockOf(_plotLeft + ClockInset, ClockWidth());
	}

	/// <summary>Places the lanes of a figure on its clock, as narrow as their texts have room.</summary>
	public static FigurePlaces Place(FigureDocument document, FigureClock clock, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(clock);
		ArgumentNullException.ThrowIfNull(context);
		FigureLanePlacer? best = null;
		ReadOnlySpan<double> widths = [640, 800, 960, 1120];
		foreach (var width in widths)
		{
			var placer = new FigureLanePlacer(document, clock, context, width);
			placer.Place();
			if (best is null || placer._faults < best._faults)
			{
				best = placer;
			}

			if (best._faults == 0)
			{
				break;
			}
		}

		return best!._places;
	}

	/// <summary>The end of the clock, or the last time of the figure for one that runs on.</summary>
	private static double EndOf(FigureDocument document, FigureClock clock)
	{
		if (clock.End is { } end)
		{
			return end;
		}

		var last = clock.Start;
		foreach (var time in Times(document))
		{
			last = Math.Max(last, time);
		}

		return last;
	}

	/// <summary>Every time of the lanes.</summary>
	private static List<double> Times(FigureDocument document)
	{
		var times = new List<double>();
		foreach (var lane in document.Lanes)
		{
			foreach (var row in lane.Rows)
			{
				foreach (var span in row.Spans)
				{
					times.Add(span.Start);
					times.Add(span.End ?? span.Start);
				}
			}

			foreach (var moment in lane.Moments)
			{
				times.Add(moment.Time);
			}
		}

		return times;
	}

	private void Place()
	{
		foreach (var lane in _all)
		{
			_context.Checkpoint.Check();
			PlaceBars(lane);
		}

		Number();
		TraceMoments();
		foreach (var lane in _all)
		{
			lane.AboveHeight = PlaceStrip(lane.Above, lane.AboveAt);
			foreach (var row in lane.Rows)
			{
				PlaceTexts(row);
			}

			lane.BelowHeight = PlaceStrip(lane.Below, lane.BelowAt);
		}

		PlaceHeights();
		Draw();
	}

	private double LaneWidth()
	{
		var (word, line) = (0.0, 0.0);
		void Add(FigureTextKind kind, List<FigureRun> runs)
		{
			word = Math.Max(word, Math.Ceiling(_texts.WidestWord(kind, runs)));
			line = Math.Max(line, Math.Ceiling(_texts.Wrap(kind, runs, FigureTablePlacer.UsualHeadingWidth).Width));
		}

		foreach (var lane in _document.Lanes)
		{
			Add(FigureTextKind.Name, FigureTexts.Runs([lane.Name]));
			Add(FigureTextKind.Sentence, FigureTexts.Runs(lane.Sentence));
			lane.Notes.ForEach(note => Add(FigureTextKind.Note, FigureTexts.Runs(note)));
		}

		return FigureCards.Up(Math.Clamp(Math.Max(line, word), FigureTablePlacer.LeastHeadingWidth, FigureTablePlacer.MostHeadingWidth), Grid);
	}

	/// <summary>The width of the names of the rows, or 0 for a figure without one.</summary>
	private double RowWidth()
	{
		var widest = 0.0;
		foreach (var lane in _document.Lanes)
		{
			foreach (var row in lane.Rows)
			{
				if (row.Name is { } name)
				{
					widest = Math.Max(widest, _texts.Wrap(FigureTextKind.Stage, FigureTexts.Runs([name]), MostRowName).Width);
					widest = Math.Max(widest, Math.Max(LeastRowName, _texts.Wrap(FigureTextKind.Sentence, FigureTexts.Runs(row.Words), LeastRowName * 3).Width));
				}
			}
		}

		return FigureCards.Up(Math.Min(widest, MostRowName), Grid);
	}

	/// <summary>Measures the names of a lane and the heads of its spans, in rows as the source has them.</summary>
	private void Measure(Lane lane)
	{
		var source = lane.Source;
		lane.Names.Add(_texts.Wrap(FigureTextKind.Name, FigureTexts.Runs([source.Name]), _laneWidth));
		lane.Names.Add(_texts.Wrap(FigureTextKind.Sentence, FigureTexts.Runs(source.Sentence), _laneWidth));
		foreach (var note in source.Notes)
		{
			lane.Names.Add(_texts.Wrap(FigureTextKind.Note, FigureTexts.Runs(note), _laneWidth));
		}

		foreach (var given in source.Rows)
		{
			var row = new Row(given);
			if (given.Name is { } name)
			{
				row.Names.Add(_texts.Wrap(FigureTextKind.Stage, FigureTexts.Runs([name]), _rowWidth));
				row.Names.Add(_texts.Wrap(FigureTextKind.Sentence, FigureTexts.Runs(given.Words), _rowWidth));
			}

			foreach (var span in given.Spans)
			{
				_context.Checkpoint.Check();
				row.Bars.Add(Measure(span, row.Bars.Count));
			}

			lane.Rows.Add(row);
		}
	}

	/// <summary>The clock as wide as the names at the right of the last bars leave it.</summary>
	private double ClockWidth()
	{
		var full = _plotRight - _plotLeft - (2 * ClockInset) - (_hasTorn ? TornRoom : 0);
		var (width, range) = (full, _end - _time.Start);
		foreach (var lane in _all)
		{
			foreach (var row in lane.Rows)
			{
				foreach (var bar in row.Bars)
				{
					// In a lane without rows, a bar may be the last of its row wherever it ends.
					var (from, to) = (bar.Span.Start - _time.Start, (bar.Span.End ?? _end) - _time.Start);
					var isLast = row.Source.Name is null || !row.Bars.Exists(other => other.Span.Start > bar.Span.Start);
					if (!isLast || to <= 0 || bar.HeadRoom <= InnerWidth(bar, (to - from) / range * full))
					{
						continue;
					}

					var after = TextGap + bar.HeadRoom;
					width = Math.Min(width, bar.Span.End is null ? full - after : (_plotRight - _plotLeft - (2 * ClockInset) - after) / (to / range));
				}
			}
		}

		return Math.Max(width, full - MostAfter);
	}

	/// <summary>The clock that the gantt chart has too, with the ticks of the source or the finest that have room.</summary>
	private GanttClock ClockOf(double left, double width)
	{
		var font = FigureTexts.Font(FigureTextKind.Tick, _family);
		var (measurer, checkpoint) = (_context.TextMeasurer, _context.Checkpoint);
		var times = Times(_document);
		times.Add(_time.Start);
		times.Add(_end);
		if (_time.Form == FigureTimeForm.Number)
		{
			var lengths = _time.Tick is { } given ? [given.Milliseconds] : Lengths(times);
			return GanttClock.Every(_time.Start, _end, left, width, 0, lengths, time => FigureTimes.NumberText(time, _time.Unit, always: true), GanttUnit.Minute, null, font, measurer, checkpoint);
		}

		var hasDate = _time.Form == FigureTimeForm.Date;
		if (!hasDate)
		{
			// A clock of whole days still counts in hours, because nothing says which day it is.
			times.Add(_time.Start + (JsDate.MsPerDay / 24));
		}

		var dates = new GanttDates(hasDate ? "YYYY-MM-DD HH:mm" : "HH:mm", times);
		if (_time.Tick is not { } tick)
		{
			return GanttClock.Of(_time.Start, _end, left, width, dates, font, measurer, checkpoint);
		}

		var isDays = hasDate && tick.Milliseconds % JsDate.MsPerDay == 0;
		var midnight = FigureTimes.DayOf(_time.Start);
		return GanttClock.Every(
			_time.Start,
			_end,
			left,
			width,
			midnight,
			[tick.Milliseconds],
			time => isDays ? GanttTimeFormat.Format("%-d", time) : FigureTimes.ClockText(hasDate ? JsDate.TimeWithinDay(time) : time),
			isDays ? GanttUnit.Day : GanttUnit.Minute,
			hasDate ? dates : null,
			font,
			measurer,
			checkpoint);
	}

	/// <summary>The distances between two ticks of numbers, 1, 2 and 5 with their tens, from the finest that the times use.</summary>
	private List<double> Lengths(List<double> times)
	{
		var unit = FigureTimes.Thousandth(_time.Unit);
		var finest = 1000.0;
		while (finest > 1 && times.Exists(time => time % (finest * unit) != 0))
		{
			finest /= 10;
		}

		var lengths = new List<double>();
		for (var length = finest * unit; lengths.Count == 0 || length <= _end - _time.Start; length *= 10)
		{
			lengths.Add(length);
			lengths.Add(2 * length);
			lengths.Add(5 * length);
		}

		return lengths;
	}

	/// <summary>Places the bars of a lane on the clock, and gives those of a lane without rows a row each where they overlap.</summary>
	private void PlaceBars(Lane lane)
	{
		var rows = new List<Row>(lane.Rows);
		lane.Rows.Clear();
		foreach (var row in rows)
		{
			var order = new List<Bar>(row.Bars);
			order.Sort(static (a, b) => a.Span.Start != b.Span.Start ? a.Span.Start.CompareTo(b.Span.Start) : a.Index.CompareTo(b.Index));
			foreach (var bar in order)
			{
				bar.Left = _clock.X(bar.Span.Start);
				bar.Right = bar.Span.End is { } end ? Math.Max(_clock.X(end), bar.Left + LeastBar) : _clock.X(_end) + TornRoom;
			}

			if (row.Source.Name is null)
			{
				Share(lane, row, order);
				continue;
			}

			row.Bars.Clear();
			row.Bars.AddRange(order);
			lane.Rows.Add(row);
			for (var i = 0; i < order.Count; i++)
			{
				order[i].Row = row;
				if (i > 0)
				{
					Push(order[i], order[i - 1].Right);
				}
			}
		}
	}

	/// <summary>Moves a bar behind the one before it, which is wider than its time when that is very short.</summary>
	private static void Push(Bar bar, double end)
	{
		if (bar.Left < end)
		{
			bar.Left = end;
			bar.Right = Math.Max(bar.Right, end + LeastBar);
		}
	}

	/// <summary>
	/// Shares out the spans of a lane that names no rows, from the first start on. A span stays in the row of the one that it
	/// follows. Any other one takes the first row where it and the names before it have room, or else a new row.
	/// </summary>
	private void Share(Lane lane, Row given, List<Bar> order)
	{
		var rows = new List<Row>();
		foreach (var bar in order)
		{
			_context.Checkpoint.Check();
			var above = bar.Span.Follows && bar.Index > 0 ? given.Bars[bar.Index - 1].Row : null;
			if (above is not null && above.Bars[^1].Span.End is { } end && end > bar.Span.Start)
			{
				above = null;
			}

			above ??= rows.Find(row => row.NamesEnd <= bar.Left);
			if (above is null)
			{
				above = new Row(given.Source);
				rows.Add(above);
			}

			if (above.Bars.Count > 0)
			{
				Push(bar, above.Bars[^1].Right);
			}

			bar.Row = above;
			above.Bars.Add(bar);
			above.NamesEnd = bar.Right + (bar.HeadRoom <= InnerWidth(bar, bar.Right - bar.Left) ? 0 : TextGap + bar.HeadRoom + Clearance);
		}

		lane.Rows.AddRange(rows);
	}

	/// <summary>Numbers the strips and the rows from top to bottom.</summary>
	private void Number()
	{
		var at = 0;
		foreach (var lane in _all)
		{
			lane.AboveAt = at++;
			foreach (var row in lane.Rows)
			{
				row.At = at++;
			}

			lane.BelowAt = at++;
		}
	}

	/// <summary>Finds the top of every lane and every row.</summary>
	private void PlaceHeights()
	{
		var y = _clock.Height + ClockGap;
		foreach (var lane in _all)
		{
			lane.Top = y;
			var names = Height(lane.Names);
			var height = lane.AboveHeight + lane.BelowHeight + (RowGap * Math.Max(0, lane.Rows.Count - 1)) + (lane.Rows.Count == 0 ? NoRows : 0);
			foreach (var row in lane.Rows)
			{
				foreach (var bar in row.Bars)
				{
					row.BarHeight = Math.Max(row.BarHeight, FigureCards.Up(bar.InnerHeight + (2 * BarPaddingY), Grid));
					row.Height = Math.Max(row.Height, bar.BesideHeight);
				}

				row.BarHeight = Math.Max(row.BarHeight, LeastBarHeight);
				row.Height = FigureCards.Up(Math.Max(Math.Max(row.Height, row.BarHeight), Height(row.Names)), Grid);
				height += row.Height + ((row.Over + row.Under) * NumberRow);
			}

			lane.Height = FigureCards.Up(Math.Max(height, names) + (2 * LanePadding), Grid);
			y += LanePadding + Math.Floor((lane.Height - (2 * LanePadding) - height) / 2) + lane.AboveHeight;
			lane.RowsTop = y;
			foreach (var row in lane.Rows)
			{
				row.Top = y + (row.Over * NumberRow);
				row.Middle = row.Top + (row.Height / 2);
				y = row.Top + row.Height + (row.Under * NumberRow) + RowGap;
			}

			lane.RowsBottom = lane.Rows.Count == 0 ? y + NoRows : y - RowGap;
			y = lane.Top + lane.Height + LaneGap;
		}

		_places.Width = _plotRight;
		_places.Height = y - LaneGap;
		_places.End = _places.Height;
	}

	private static double Height(List<FigureLines> texts)
	{
		var height = 0.0;
		foreach (var text in texts)
		{
			height += text.Height;
		}

		return height;
	}

	/// <summary>Gives every part its place on the picture, now that the heights are known.</summary>
	private void Draw()
	{
		foreach (var lane in _all)
		{
			_context.Checkpoint.Check();
			_lanes.Bands.Add(new FigureBox(0, lane.Top, _places.Width, lane.Height));
			AddNames(lane.Names, Padding, lane.Top + (lane.Height / 2));
			foreach (var row in lane.Rows)
			{
				AddNames(row.Names, Padding + _laneWidth + ColumnGap, row.Middle);
				foreach (var bar in row.Bars)
				{
					DrawBar(row, bar);
				}
			}
		}

		DrawMoments();
		DrawClock();
	}

	/// <summary>Adds the texts of a name under each other, around the middle of what they name.</summary>
	private void AddNames(List<FigureLines> names, double x, double middle)
	{
		var y = Math.Round(middle - (Height(names) / 2));
		foreach (var name in names)
		{
			if (name.Lines.Count > 0)
			{
				_places.Labels.Add(new FigureLabel(name, x, y));
				y += name.Height;
			}
		}
	}

	/// <summary>The labels of the clock over the lanes, and under them too when they are tall, and its lines through all of them.</summary>
	private void DrawClock()
	{
		var covered = TextsInLanes();
		var bottom = _places.Height;
		AddClockLabels(0, _clock.Height - GanttClock.RowHeight);
		if (bottom - _clock.Height > GanttClock.TallRows)
		{
			_places.Height += ClockGap + _clock.Height;
			AddClockLabels(bottom + ClockGap + GanttClock.RowHeight, bottom + ClockGap);
		}

		foreach (var tick in _clock.Ticks)
		{
			// A line without a label starts under the labels, because one of them may reach over it.
			AddGridLine(tick.X, _clock.Height - (tick.Label is null ? 0 : GanttClock.RowHeight - tick.Top), bottom, covered);
		}

		for (var i = 1; i < _clock.Heads.Count; i++)
		{
			// The line leaves out the row of the ticks, whose labels may reach over it.
			AddGridLine(_clock.Heads[i].Left, 3, _clock.Height - GanttClock.RowHeight, covered);
			AddGridLine(_clock.Heads[i].Left, _clock.Height, bottom, covered);
		}
	}

	private void AddClockLabels(double headTop, double tickTop)
	{
		void Add(FigureTextKind kind, string text, double x, double top)
		{
			var lines = _texts.Wrap(kind, [new FigureRun(text)], double.PositiveInfinity);
			_places.Labels.Add(new FigureLabel(lines, x, top + ((GanttClock.RowHeight - lines.Height) / 2)));
		}

		foreach (var tick in _clock.Ticks)
		{
			if (tick.Label is { } label)
			{
				Add(FigureTextKind.Tick, label, tick.LabelX, tickTop);
			}
		}

		foreach (var head in _clock.Heads)
		{
			if (head.Label is { } label)
			{
				Add(FigureTextKind.ClockHead, label, head.Left + GanttClock.LabelInset, headTop);
			}
		}
	}

	private void AddGridLine(double x, double top, double bottom, List<FigureBox> covered)
	{
		_context.Checkpoint.Check();
		var line = new FigureStroke([new(x, top), new(x, bottom)], hasArrowAtStart: false, hasArrowAtEnd: false);
		AddGaps(line, covered);
		_lanes.Grid.Add(line);
	}

	/// <summary>The box of each text that stands on a band and not in a bar, with a little room around it.</summary>
	private List<FigureBox> TextsInLanes()
	{
		var boxes = new List<FigureBox>();
		foreach (var bar in _lanes.Bars)
		{
			AddTextsBeside(boxes, bar);
		}

		foreach (var number in _lanes.Numbers)
		{
			if (!number.IsInBar)
			{
				boxes.Add(number.Box);
			}
		}

		foreach (var route in _places.Routes)
		{
			route.Chips.ForEach(chip => boxes.Add(chip.Box));
		}

		return boxes;
	}

	private static void AddTextsBeside(List<FigureBox> boxes, FigureLaneBar bar)
	{
		foreach (var label in bar.Labels)
		{
			if (!Meets(label.Box, bar.Box))
			{
				boxes.Add(Around(label.Box));
			}
		}

		if (!bar.HoldsName)
		{
			bar.Marks.ForEach(mark => boxes.Add(Around(mark.Box)));
			if (bar.Sign is { } sign)
			{
				boxes.Add(Around(sign));
			}
		}
	}

	private static bool Meets(FigureBox a, FigureBox b) => a.X < b.Right && a.Right > b.X;

	private static FigureBox Around(FigureBox box) => new(box.X - TextInset, box.Y, box.Width + (2 * TextInset), box.Height);

	/// <summary>Leaves out the parts of an upright line that stand behind the boxes.</summary>
	private static void AddGaps(FigureStroke line, List<FigureBox> boxes)
	{
		var (x, from, to) = (line.Points[0].X, line.Points[0].Y, line.Points[1].Y);
		var (top, bottom) = (Math.Min(from, to), Math.Max(from, to));
		var hidden = new List<(double Top, double Bottom)>();
		foreach (var box in boxes)
		{
			if (x > box.X - 1 && x < box.Right + 1 && box.Bottom > top && box.Y < bottom)
			{
				hidden.Add((Math.Max(top, box.Y), Math.Min(bottom, box.Bottom)));
			}
		}

		hidden.Sort(static (a, b) => a.Top.CompareTo(b.Top));
		var joined = new List<(double Top, double Bottom)>();
		foreach (var part in hidden)
		{
			if (joined.Count > 0 && part.Top <= joined[^1].Bottom)
			{
				joined[^1] = (joined[^1].Top, Math.Max(joined[^1].Bottom, part.Bottom));
			}
			else
			{
				joined.Add(part);
			}
		}

		for (var i = 0; i < joined.Count; i++)
		{
			var part = joined[from <= to ? i : joined.Count - 1 - i];
			line.Gaps.Add(new FigureGap(0, new(x, from <= to ? part.Top : part.Bottom), new(x, from <= to ? part.Bottom : part.Top)));
		}
	}

	private sealed class Lane(FigureLane source, int index)
	{
		public FigureLane Source { get; } = source;

		public int Index { get; } = index;

		/// <summary>The name, the sentence and the notes.</summary>
		public List<FigureLines> Names { get; } = [];

		public List<Row> Rows { get; } = [];

		/// <summary>The moments whose texts stand over the rows: those that lead up and those that lead nowhere.</summary>
		public List<Moment> Above { get; } = [];

		/// <summary>The moments whose texts stand under the rows, which lead down.</summary>
		public List<Moment> Below { get; } = [];

		/// <summary>The number of the strip of <see cref="Above"/>.</summary>
		public int AboveAt { get; set; }

		public int BelowAt { get; set; }

		public double AboveHeight { get; set; }

		public double BelowHeight { get; set; }

		public double Top { get; set; }

		public double Height { get; set; }

		public double RowsTop { get; set; }

		public double RowsBottom { get; set; }
	}

	/// <summary>A row of a lane, which the source names or the placer makes.</summary>
	private sealed class Row(FigureLaneRow source)
	{
		public FigureLaneRow Source { get; } = source;

		public List<FigureLines> Names { get; } = [];

		/// <summary>The bars, from left to right once they are on the clock.</summary>
		public List<Bar> Bars { get; } = [];

		/// <summary>Where the last bar and the name beside it end.</summary>
		public double NamesEnd { get; set; }

		/// <summary>The number of the row among the strips and the rows of every lane.</summary>
		public int At { get; set; }

		/// <summary>The top of the bars and of the texts beside them.</summary>
		public double Top { get; set; }

		public double Height { get; set; }

		public double Middle { get; set; }

		public double BarHeight { get; set; }

		/// <summary>The lines of numbers over the bars.</summary>
		public int Over { get; set; }

		public int Under { get; set; }

		/// <summary>The numbers over and under the bars by their line, which is less than 0 over them, and their middle.</summary>
		public List<(int Line, double X)> Numbers { get; } = [];
	}
}
