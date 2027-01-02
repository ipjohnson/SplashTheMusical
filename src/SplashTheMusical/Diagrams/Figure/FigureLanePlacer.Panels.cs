using InauguralSwim;
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// The parts of the clock that are drawn. Each has a <see cref="GanttClock"/> with a scale of its own and a header that says
/// how long it is. Between two of them stands what is left out, over a zigzag through the lanes. A shade leads from the part
/// of the strip that a panel opens to the panel.
/// </summary>
internal sealed partial class FigureLanePlacer
{
	/// <summary>The least width of a panel, which a few ticks and a name need.</summary>
	private const double LeastPanel = 240;

	/// <summary>The least part of a panel that its clock keeps beside the names at the right of the last bars.</summary>
	private const double LeastClock = 0.7;
	private const double HeaderPadding = 8;

	/// <summary>The distance between the strip and the headers, in which the shade widens.</summary>
	private const double ShadeHeight = 28;
	private const double SeamPadding = 10;
	private const int MostSeamLines = 5;

	/// <summary>The room between two panels where the scale changes and no time is left out.</summary>
	private const double ScaleSeam = 56;

	/// <summary>The difference between two scales that a reader does not see.</summary>
	private const double SameScale = 0.01;

	/// <summary>The gap between the strip and the line under the part of it that a panel opens, and that line's height.</summary>
	private const double LensGap = 2;
	private const double LensHeight = 3;

	private double _headerTop;

	/// <summary>Adds the panels of the figure, or one for the whole clock.</summary>
	private void AddPanels()
	{
		if (!HasPanels)
		{
			_panels.Add(new Panel(0, _time.Start, _end, _time.Tick));
			return;
		}

		FigurePanel? above = null;
		foreach (var source in _document.Panels!.Panels)
		{
			var panel = new Panel(_panels.Count, source.Start, source.End, source.Tick) { Source = source, TornRoom = ClockInset };
			if (above is not null)
			{
				if (source.Start > above.End)
				{
					AddBreak(panel, above.End, source);
				}
				else
				{
					panel.Seam.Add(_texts.Wrap(FigureTextKind.Note, [new FigureRun("the scale changes")], ScaleSeam));
					panel.SeamWidth = ScaleSeam + (2 * SeamPadding);
				}
			}

			_panels.Add(panel);
			above = source;
		}
	}

	/// <summary>Measures what stands between two panels: the time that is left out, and what the source says of it.</summary>
	private void AddBreak(Panel panel, double from, FigurePanel source)
	{
		var (times, words) = (new List<FigureRun> { new(RangeText(from, source.Start)) }, FigureTexts.Runs(source.Break));
		ReadOnlySpan<double> widths = [88, 120, 160];
		foreach (var given in widths)
		{
			_context.Checkpoint.Check();
			var width = Math.Min(Math.Max(given, Math.Ceiling(_texts.WidestWord(FigureTextKind.Note, words))), widths[^1]);
			panel.Seam.Clear();
			panel.Seam.Add(_texts.Wrap(FigureTextKind.ClockHead, times, width));
			panel.Seam.Add(_texts.Wrap(FigureTextKind.Note, words, width));
			panel.SeamWidth = Math.Ceiling(Widest(panel.Seam)) + (2 * SeamPadding);
			if (panel.Seam[0].Lines.Count + panel.Seam[1].Lines.Count <= MostSeamLines)
			{
				break;
			}
		}

		panel.LeavesOut = true;
	}

	/// <summary>Shares out the width between the panels, gives each its clock and its header, and returns the right of the last one.</summary>
	/// <param name="byTexts">Whether a panel whose names need more room is wider, and not each as wide as the others.</param>
	private double PlacePanels(double width, bool byTexts)
	{
		if (!HasPanels)
		{
			var whole = _panels[0];
			var runsOn = _time.End is null || _all.Exists(static lane => lane.Source.Rows.Exists(static row => row.Spans.Exists(static span => span.End is null)));
			(whole.Left, whole.Right, whole.TornRoom) = (_plotLeft, _plotLeft + width, runsOn ? TornRoom : 0);
			whole.Clock = ClockOf(whole, ClockWidth(whole), Times(_document));
			return whole.Right;
		}

		var free = width;
		var (needs, all) = (new List<double>(), 0.0);
		foreach (var panel in _panels)
		{
			free -= LeastPanel + panel.SeamWidth;
			needs.Add(byTexts ? Math.Max(1, NeedOf(panel)) : 1);
			all += needs[^1];
		}

		var x = _plotLeft;
		foreach (var panel in _panels)
		{
			panel.Left = x + panel.SeamWidth;
			panel.Right = Math.Round(panel.Left + LeastPanel + (Math.Max(0, free) * needs[panel.Index] / all));
			panel.Clock = ClockOf(panel, ClockWidth(panel), Times(_document));
			x = panel.Right;
		}

		if (_strip?.StripPanel is { } strip)
		{
			(strip.Left, strip.Right) = (_plotLeft, x);
			var times = new List<double>();
			_document.Strip!.Spans.ForEach(span => times.Add(span.Start));
			_document.Strip.Spans.ForEach(span => times.Add(span.End ?? span.Start));
			strip.Clock = ClockOf(strip, strip.Right - strip.Left - (2 * ClockInset) - strip.TornRoom, times);
		}

		foreach (var panel in _panels)
		{
			var room = panel.Right - panel.Left - (2 * HeaderPadding);
			panel.Names.Add(_texts.Wrap(FigureTextKind.Stage, FigureTexts.Runs(panel.Source!.Words), room));
			panel.Names.Add(_texts.Wrap(FigureTextKind.Note, [new FigureRun(ScaleText(panel))], room));
		}

		return x;
	}

	/// <summary>The width that the names of the fullest row of a panel need beside each other.</summary>
	private double NeedOf(Panel panel)
	{
		var most = 0.0;
		foreach (var lane in _all)
		{
			foreach (var row in lane.Rows)
			{
				var need = 0.0;
				foreach (var bar in row.Bars)
				{
					need += ReferenceEquals(bar.Panel, panel) ? bar.HeadRoom + (2 * BarPadding) : 0;
				}

				most = Math.Max(most, need);
			}
		}

		return most;
	}

	/// <summary>The clock of a panel as wide as the names at the right of its last bars leave it.</summary>
	private double ClockWidth(Panel panel)
	{
		var room = panel.Right - panel.Left - (2 * ClockInset);
		var full = room - (panel.IsPart ? 0 : panel.TornRoom);
		var (width, range) = (full, panel.End - panel.Start);
		foreach (var lane in _all)
		{
			foreach (var row in lane.Rows)
			{
				foreach (var bar in row.Bars)
				{
					if (!ReferenceEquals(bar.Panel, panel) || lane.StripPanel is not null)
					{
						continue;
					}

					// In a lane without rows, a bar may be the last of its row wherever it ends.
					var from = (bar.IsCutAtStart ? panel.Start : bar.Span.Start) - panel.Start;
					var to = (bar.IsCutAtEnd ? panel.End : bar.Span.End ?? panel.End) - panel.Start;
					var isLast = row.Source.Name is null || !row.Bars.Exists(other => ReferenceEquals(other.Panel, panel) && other.Span.Start > bar.Span.Start);
					if (!isLast || to <= 0 || bar.HeadRoom <= InnerWidth(bar, (to - from) / range * full))
					{
						continue;
					}

					var after = TextGap + bar.HeadRoom;
					width = Math.Min(width, bar.IsCutAtEnd ? full - after : (room - after) / (to / range));
				}
			}
		}

		return Math.Max(width, Math.Max(full - MostAfter, full * LeastClock));
	}

	/// <summary>The clock that the gantt chart has too, with the ticks of the source or the finest that have room.</summary>
	/// <param name="given">The times of the figure, of which those on the clock say how fine its own ticks may be.</param>
	private GanttClock ClockOf(Panel panel, double width, List<double> given)
	{
		// The days over the ticks are bold, and the clock measures both with one font.
		var font = FigureTexts.Font(_time.Form == FigureTimeForm.Date ? FigureTextKind.ClockHead : FigureTextKind.Tick, _family);
		var (measurer, checkpoint) = (_context.TextMeasurer, _context.Checkpoint);
		var (start, end, left) = (panel.Start, panel.End, panel.Left + ClockInset);
		var times = panel.IsPart ? given.FindAll(time => time >= start && time <= end) : given;
		times.Add(start);
		times.Add(end);
		if (_time.Form == FigureTimeForm.Number)
		{
			var lengths = panel.Tick is { } length ? [length.Milliseconds] : Lengths(times, end - start);
			return GanttClock.Every(start, end, left, width, 0, lengths, time => FigureTimes.NumberText(time, _time.Unit, always: true), GanttUnit.Minute, null, font, measurer, checkpoint);
		}

		var hasDate = _time.Form == FigureTimeForm.Date;
		if (!hasDate)
		{
			// A clock of whole days still counts in hours, because nothing says which day it is.
			times.Add(start + (JsDate.MsPerDay / 24));
		}

		var dates = new GanttDates(hasDate ? "YYYY-MM-DD HH:mm" : "HH:mm", times);
		if (panel.Tick is not { } tick)
		{
			return GanttClock.Of(start, end, left, width, dates, font, measurer, checkpoint);
		}

		var isDays = hasDate && tick.Milliseconds % JsDate.MsPerDay == 0;
		var midnight = FigureTimes.DayOf(start);
		return GanttClock.Every(
			start,
			end,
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
	private List<double> Lengths(List<double> times, double range)
	{
		var unit = FigureTimes.Thousandth(_time.Unit);
		var finest = 1000.0;
		while (finest > 1 && times.Exists(time => time % (finest * unit) != 0))
		{
			finest /= 10;
		}

		var lengths = new List<double>();
		for (var length = finest * unit; lengths.Count == 0 || length <= range; length *= 10)
		{
			lengths.Add(length);
			lengths.Add(2 * length);
			lengths.Add(5 * length);
		}

		return lengths;
	}

	/// <summary>What a header says under its words: the times, how long that is, and how much wider than on the strip.</summary>
	private string ScaleText(Panel panel)
	{
		var text = $"{RangeText(panel.Start, panel.End)}, {LengthText(panel.End - panel.Start)}";
		if (_strip?.StripPanel is not { } strip)
		{
			return text;
		}

		var times = ScaleOf(panel) / ScaleOf(strip);
		return Math.Abs(times - 1) < SameScale ? $"{text}, to the scale above"
			: times > 1 ? $"{text}, {TimesText(times)} times as wide as above"
			: $"{text}, above it is {TimesText(1 / times)} times as wide";
	}

	/// <summary>A factor of 1 or more, with a decimal only where it says something.</summary>
	private static string TimesText(double times) => JsNumber.ToString(times < 10 ? JsMath.Round(times * 10) / 10 : JsMath.Round(times));

	private static double ScaleOf(Panel panel) => panel.Clock.Width / (panel.End - panel.Start);

	/// <summary>Two times, whose dates stand over the ticks when they are less than a day apart.</summary>
	private string RangeText(double from, double to)
	{
		if (_time.Form != FigureTimeForm.Date || to - from >= JsDate.MsPerDay)
		{
			return $"{_time.Shown(from)} to {_time.Shown(to, from)}";
		}

		return $"{FigureTimes.ClockText(JsDate.TimeWithinDay(from))} to {FigureTimes.ClockText(JsDate.TimeWithinDay(to))}";
	}

	/// <summary>A length in days, hours, minutes and seconds, such as <c>1 h 20 min</c>.</summary>
	private static string LengthText(double milliseconds)
	{
		var parts = new List<string>();
		void Add(double unit, string word)
		{
			var count = Math.Floor(milliseconds / unit);
			if (count > 0)
			{
				parts.Add($"{JsNumber.ToString(count)} {word}");
				milliseconds -= count * unit;
			}
		}

		Add(JsDate.MsPerDay, "d");
		Add(JsDate.MsPerDay / 24, "h");
		Add(60_000, "min");
		if (milliseconds > 0)
		{
			parts.Add($"{JsNumber.ToString(milliseconds / 1000)} s");
		}

		return string.Join(" ", parts);
	}

	/// <summary>Finds the height of the headers, puts the clocks under them, and returns the top of the first lane.</summary>
	private double PlaceHeaders(double top)
	{
		var height = Height(HeadingOfPanels());
		foreach (var panel in _panels)
		{
			height = Math.Max(height, Math.Max(Height(panel.Names), Height(panel.Seam)));
		}

		_headerTop = top;
		_clockTop = top + FigureCards.Up(height + HeaderPadding, Grid);
		return _clockTop + _clockHeight + ClockGap;
	}

	/// <summary>The words after <c>panels:</c>, which stand under the names of the lanes' column.</summary>
	private List<FigureLines> HeadingOfPanels() =>
		[_texts.Wrap(FigureTextKind.Heading, FigureTexts.Runs(_document.Panels?.Heading), _plotLeft - Padding - ColumnGap)];

	/// <summary>Adds the band of a lane in each panel. The first one holds the names too.</summary>
	private void AddBands(Lane lane)
	{
		if (!HasPanels)
		{
			_lanes.Bands.Add(new FigureBox(0, lane.Top, _places.Width, lane.Height));
			return;
		}

		if (lane.StripPanel is not null)
		{
			return;
		}

		foreach (var panel in _panels)
		{
			var left = panel.Index == 0 ? 0 : panel.Left;
			_lanes.Bands.Add(new FigureBox(left, lane.Top, panel.Right - left, lane.Height));
		}
	}

	/// <summary>Adds the headers, what stands between the panels, and the shades that lead to them from the strip.</summary>
	private void DrawPanels()
	{
		if (!HasPanels)
		{
			return;
		}

		void AddTexts(List<FigureLines> texts, double x)
		{
			var y = _headerTop + HeaderPadding;
			foreach (var text in texts)
			{
				if (text.Lines.Count > 0)
				{
					_places.Labels.Add(new FigureLabel(text, x, y));
					y += text.Height;
				}
			}
		}

		AddTexts(HeadingOfPanels(), Padding);
		Panel? before = null;
		foreach (var panel in _panels)
		{
			_context.Checkpoint.Check();
			_lanes.Headers.Add(new FigureBox(panel.Left, _headerTop, panel.Right - panel.Left, _clockTop + _clockHeight - _headerTop));
			AddTexts(panel.Names, panel.Left + HeaderPadding);
			if (before is not null && (panel.LeavesOut || Math.Abs((ScaleOf(panel) / ScaleOf(before)) - 1) >= SameScale))
			{
				AddTexts(panel.Seam, before.Right + SeamPadding);
				_lanes.Seams.Add(new FigureSeam((before.Right + panel.Left) / 2, _clockTop, _places.Height));
			}

			before = panel;
		}

		DrawShades();
	}

	private void DrawShades()
	{
		if (_strip?.StripPanel is not { } strip)
		{
			return;
		}

		var row = _strip.Rows[0];
		var top = row.Middle + (row.BarHeight / 2) + LensGap;
		var taken = double.NegativeInfinity;
		foreach (var panel in _panels)
		{
			var (from, to) = (Math.Max(panel.Start, strip.Start), Math.Min(panel.End, strip.End));
			if (from >= to)
			{
				continue;
			}

			// A minute of a day is thinner than a line, so its mark is wider than it.
			var (left, right) = (strip.Clock.X(from), strip.Clock.X(to));
			var room = Math.Max(0, LeastBar - (right - left)) / 2;
			left = Math.Max(left - room, taken + 1);
			right = Math.Max(right + room, left + LeastBar);
			taken = right;
			_lanes.Lenses.Add(new FigureBox(left, top, right - left, LensHeight));
			_lanes.Shades.Add(new FigureShade(
				left,
				right,
				top + LensHeight,
				from == panel.Start ? panel.Left : panel.Clock.X(from),
				to == panel.End ? panel.Right : panel.Clock.X(to),
				_headerTop));
		}
	}

	/// <summary>A part of the clock that is drawn with one scale: a panel, the whole clock, or the strip's own.</summary>
	private sealed class Panel(int index, double start, double end, FigureDuration? tick)
	{
		public int Index { get; } = index;

		public double Start { get; } = start;

		public double End { get; } = end;

		public FigureDuration? Tick { get; } = tick;

		/// <summary>The panel of the source, or <c>null</c> for the whole clock and for the strip's.</summary>
		public FigurePanel? Source { get; init; }

		/// <summary>Whether the clock goes on outside it, so that it cuts the spans that do.</summary>
		public bool IsPart => Source is not null;

		/// <summary>Whether it is the strip's own clock.</summary>
		public bool IsStrip { get; init; }

		/// <summary>How far a bar that goes on past the end of the clock is drawn there.</summary>
		public double TornRoom { get; set; }

		public double Left { get; set; }

		public double Right { get; set; }

		public GanttClock Clock { get; set; } = null!;

		/// <summary>What the header says.</summary>
		public List<FigureLines> Names { get; } = [];

		/// <summary>What stands between the panel before it and this one.</summary>
		public List<FigureLines> Seam { get; } = [];

		public double SeamWidth { get; set; }

		/// <summary>Whether time is left out before it.</summary>
		public bool LeavesOut { get; set; }

		public bool Shows(FigureSpan span) => !IsPart || (span.Start < End && (span.End is not { } end || end > Start));
	}
}
