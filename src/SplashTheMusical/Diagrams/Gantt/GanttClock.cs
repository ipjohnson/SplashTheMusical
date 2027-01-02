using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// The time axis of the enhanced layout: where a time stands, the ticks with their labels, and the heads over them, such
/// as the months over the days. It knows nothing of tasks, so lanes of another kind can stand on it too.
/// </summary>
/// <remarks>
/// Without an <c>axisFormat</c> or a <c>tickInterval</c> the ticks are the finest whose labels have room, and no finer
/// than the chart's own times. Where those leave fewer than four labels, the next finer ticks are drawn with a label on
/// every second, third or later one. The author's interval keeps its lines, and its labels are thinned out until they fit. It
/// gives way only where its labels would say nothing, as the days of several years whose months have no room over them.
/// </remarks>
internal sealed class GanttClock
{
	/// <summary>The room a label keeps to the line on its left.</summary>
	public const double LabelInset = 4;

	/// <summary>The height of the row of the ticks' labels, and of that of the heads.</summary>
	public const double RowHeight = 20;

	/// <summary>The height of the rows over which the clock is repeated under them.</summary>
	public const double TallRows = 620;

	/// <summary>The least distance between two lines of the grid.</summary>
	private const double LeastGap = 5;

	// The least width of a label with its room, which rules a level out before its labels are measured.
	private const double LeastCell = 12;

	// The width of a month's short name with its room.
	private const double LeastHead = 28;

	// Under this many labels, the next finer ticks with some of their labels say more.
	private const int LeastLabels = 4;

	private static readonly Level[] Levels = BuildLevels();

	private static Level[] BuildLevels()
	{
		var levels = new List<Level>();
		void Add(GanttUnit unit, GanttTimeInterval interval, double milliseconds, string format, ReadOnlySpan<int> steps)
		{
			foreach (var step in steps)
			{
				levels.Add(new Level(unit, interval.Every(step)!, step * milliseconds, format));
			}
		}

		const double Day = JsDate.MsPerDay;
		Add(GanttUnit.Millisecond, GanttTimeInterval.Millisecond, 1, "%S.%L", [1, 2, 5, 10, 20, 50, 100, 200, 500]);
		Add(GanttUnit.Second, GanttTimeInterval.SecondInterval, 1000, "%M:%S", [1, 5, 15, 30]);
		Add(GanttUnit.Minute, GanttTimeInterval.MinuteInterval, 60_000, "%H:%M", [1, 5, 15, 30]);
		Add(GanttUnit.Hour, GanttTimeInterval.HourInterval, 3_600_000, "%H:%M", [1, 3, 6, 12]);
		Add(GanttUnit.Day, GanttTimeInterval.DayInterval, Day, "%-d", [1]);
		levels.Add(new Level(GanttUnit.Week, null, 7 * Day, "%-d"));
		Add(GanttUnit.Month, GanttTimeInterval.MonthInterval, 30 * Day, "%b", [1, 3]);
		Add(GanttUnit.Year, GanttTimeInterval.Year, 365 * Day, "%Y", [1, 2, 5, 10, 20, 50, 100, 200, 500, 1000, 5000]);
		return levels.ToArray();
	}

	private GanttClock(double start, double end, double left, double width)
	{
		Start = start;
		End = end;
		Left = left;
		Width = width;
	}

	public double Start { get; }

	public double End { get; }

	/// <summary>Where <see cref="Start"/> stands.</summary>
	public double Left { get; }

	/// <summary>The distance from <see cref="Start"/> to <see cref="End"/>.</summary>
	public double Width { get; }

	public List<GanttClockTick> Ticks { get; } = [];

	/// <summary>The larger units over the ticks. It is empty when the ticks or the source do not need or know one.</summary>
	public List<GanttClockHead> Heads { get; } = [];

	/// <summary>The height of the labels: the ticks under the heads.</summary>
	public double Height => (Heads.Count > 0 ? 2 : 1) * RowHeight;

	public double X(double time) => Left + (Width * ((time - Start) / (End - Start)));

	/// <param name="start">The first time, which is before <paramref name="end"/>.</param>
	/// <param name="font">The font of the labels and the heads.</param>
	/// <param name="axisFormat">The author's format of the labels, or <c>null</c>.</param>
	/// <param name="tickInterval">The author's interval, such as <c>1week</c>, or <c>null</c>.</param>
	/// <param name="weekday">The day a week starts on.</param>
	public static GanttClock Of(
		double start,
		double end,
		double left,
		double width,
		GanttDates dates,
		in FontSpec font,
		ITextMeasurer measurer,
		Checkpoint checkpoint,
		string? axisFormat = null,
		string? tickInterval = null,
		DayOfWeek? weekday = null)
	{
		ArgumentNullException.ThrowIfNull(dates);
		ArgumentNullException.ThrowIfNull(measurer);
		var clock = Build(start, end, left, width, dates, font, measurer, checkpoint, axisFormat, tickInterval, weekday);
		if (axisFormat is null || !axisFormat.Contains('%') || clock.Labelled() > 1)
		{
			return clock;
		}

		// A format such as %Y over the days of a week says nothing, so the clock's own labels take its place.
		var own = Build(start, end, left, width, dates, font, measurer, checkpoint, null, tickInterval, weekday);
		return own.Labelled() > 1 ? own : clock;
	}

	/// <summary>
	/// A clock whose ticks are one length apart and have the caller's labels, as an axis of plain numbers needs. It takes
	/// the first length whose labels have room, or else the last one with the labels thinned out.
	/// </summary>
	/// <param name="origin">The time that the ticks are counted from, which need not be on the clock.</param>
	/// <param name="lengths">The distances between two ticks in milliseconds, the finest first. One at least.</param>
	/// <param name="unit">What the ticks count, which gives the heads over them.</param>
	/// <param name="dates">What the heads may say, or <c>null</c> for no heads.</param>
	public static GanttClock Every(
		double start,
		double end,
		double left,
		double width,
		double origin,
		List<double> lengths,
		Func<double, string> label,
		GanttUnit unit,
		GanttDates? dates,
		in FontSpec font,
		ITextMeasurer measurer,
		Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(lengths);
		ArgumentNullException.ThrowIfNull(label);
		ArgumentNullException.ThrowIfNull(measurer);
		var clock = new GanttClock(start, end, left, width);
		for (var i = 0; i < lengths.Count; i++)
		{
			checkpoint.Check();
			var isLast = i == lengths.Count - 1;
			if (!isLast && (end - start) / lengths[i] > width / LeastCell)
			{
				continue;
			}

			var labels = new List<(double Time, string Label)>();
			for (var tick = Math.Ceiling((start - origin) / lengths[i]); origin + (tick * lengths[i]) <= end; tick++)
			{
				labels.Add((origin + (tick * lengths[i]), label(origin + (tick * lengths[i]))));
			}

			if (isLast || clock.Fits(labels, font, measurer))
			{
				clock.Thin(labels, unit, font, measurer, checkpoint);
				break;
			}
		}

		if (dates is not null)
		{
			clock.AddHeads(unit, null, dates, font, measurer);
		}

		return clock;
	}

	private static GanttClock Build(
		double start,
		double end,
		double left,
		double width,
		GanttDates dates,
		in FontSpec font,
		ITextMeasurer measurer,
		Checkpoint checkpoint,
		string? axisFormat,
		string? tickInterval,
		DayOfWeek? weekday)
	{
		var clock = new GanttClock(start, end, left, width);
		if (GanttLayoutStep.TickInterval(tickInterval, start, end, weekday, out var name) is { } interval && (axisFormat is not null || clock.HeadsFit(UnitOf(name))))
		{
			var unit = UnitOf(name);
			var format = axisFormat ?? FormatOf(unit, dates);
			clock.Thin(clock.Labels(interval, format), unit, font, measurer, checkpoint);
			clock.AddHeads(unit, axisFormat, dates, font, measurer);
			return clock;
		}

		var span = end - start;
		List<(double Time, string Label)>? ticks = null;
		List<(double Time, string Label)>? finer = null;
		var chosen = Levels[^1];
		var before = chosen;
		foreach (var level in Levels)
		{
			if (level.Unit < dates.Finest || span / level.Milliseconds > width / LeastCell)
			{
				continue;
			}

			checkpoint.Check();
			var labels = clock.Labels(level.Interval ?? GanttTimeInterval.WeekStartingOn((int)(weekday ?? DayOfWeek.Sunday)), axisFormat ?? FormatOf(level.Unit, dates));
			if (clock.Fits(labels, font, measurer))
			{
				ticks = labels;
				chosen = level;
				break;
			}

			ticks ??= labels;
			chosen = ticks == labels ? level : chosen;
			finer = labels;
			before = level;
		}

		clock.Thin(ticks ?? [], chosen.Unit, font, measurer, checkpoint);
		if (finer is not null && finer != ticks && clock.Labelled() is var few && few < LeastLabels)
		{
			var coarse = clock.Ticks.ToArray();
			clock.Ticks.Clear();
			clock.Thin(finer, before.Unit, font, measurer, checkpoint);
			if (clock.Labelled() > few)
			{
				chosen = before;
			}
			else
			{
				clock.Ticks.Clear();
				clock.Ticks.AddRange(coarse);
			}
		}

		clock.AddHeads(chosen.Unit, axisFormat, dates, font, measurer);
		return clock;
	}

	private int Labelled()
	{
		var count = 0;
		foreach (var tick in Ticks)
		{
			count += tick.Label is null ? 0 : 1;
		}

		return count;
	}

	/// <summary>The runs of whole days between <see cref="Start"/> and <see cref="End"/> that <paramref name="excluded"/> holds for, by their left and right.</summary>
	public List<(double Left, double Right)> Bands(Func<double, bool> excluded, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(excluded);
		var bands = new List<(double Left, double Right)>();
		double? open = null;
		for (var day = GanttTimeInterval.DayInterval.Floor(Start); day < End; day += JsDate.MsPerDay)
		{
			checkpoint.Check();
			if (excluded(day))
			{
				open ??= day;
			}
			else if (open is { } from)
			{
				bands.Add((X(Math.Max(Start, from)), X(day)));
				open = null;
			}
		}

		if (open is { } last)
		{
			bands.Add((X(Math.Max(Start, last)), X(End)));
		}

		return bands;
	}

	private static GanttUnit UnitOf(string name) => name switch
	{
		"millisecond" => GanttUnit.Millisecond,
		"second" => GanttUnit.Second,
		"minute" => GanttUnit.Minute,
		"hour" => GanttUnit.Hour,
		"day" => GanttUnit.Day,
		"week" => GanttUnit.Week,
		_ => GanttUnit.Month,
	};

	private static string FormatOf(GanttUnit unit, GanttDates dates)
	{
		if (unit == GanttUnit.Second && dates.HasHour)
		{
			return "%H:%M:%S";
		}

		foreach (var level in Levels)
		{
			if (level.Unit == unit)
			{
				return level.Format;
			}
		}

		return "%Y";
	}

	private List<(double Time, string Label)> Labels(GanttTimeInterval interval, string format)
	{
		var labels = new List<(double Time, string Label)>();
		foreach (var time in interval.Range(Start, End + 1))
		{
			labels.Add((time, GanttTimeFormat.Format(format, time)));
		}

		return labels;
	}

	/// <summary>Whether each label has room before the next tick, and no label repeats the one before it.</summary>
	private bool Fits(List<(double Time, string Label)> labels, in FontSpec font, ITextMeasurer measurer)
	{
		for (var i = 0; i + 1 < labels.Count; i++)
		{
			if (labels[i].Label == labels[i + 1].Label
				|| measurer.Measure(labels[i].Label, font).Width + LabelInset > X(labels[i + 1].Time) - X(labels[i].Time))
			{
				return false;
			}
		}

		return labels.Count > 0;
	}

	/// <summary>Adds the ticks, with a label on each, or on every second, third or later one when they have no room.</summary>
	private void Thin(List<(double Time, string Label)> labels, GanttUnit unit, in FontSpec font, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		var widths = new double[labels.Count];
		for (var i = 0; i < widths.Length; i++)
		{
			widths[i] = measurer.Measure(labels[i].Label, font).Width + LabelInset;
		}

		var stride = 1;
		while (stride < labels.Count && !StrideFits(labels, widths, stride))
		{
			checkpoint.Check();
			stride++;
		}

		var lines = labels.Count < 2 || (X(labels[^1].Time) - X(labels[0].Time)) / (labels.Count - 1) >= LeastGap;
		string? shown = null;
		for (var i = 0; i < labels.Count; i++)
		{
			var x = X(labels[i].Time);
			var labelled = i % stride == 0;
			if (!labelled && !lines)
			{
				continue;
			}

			// A day's label stands in the middle of the day. Every other one starts at its line.
			var label = labels[i].Label;
			var next = i + stride < labels.Count ? X(labels[i + stride].Time) : Left + Width;
			if (!labelled || string.IsNullOrWhiteSpace(label) || label == shown || x + widths[i] > next)
			{
				Ticks.Add(new GanttClockTick(x, null, 0));
				continue;
			}

			var middle = unit == GanttUnit.Day && stride == 1;
			shown = label;
			Ticks.Add(new GanttClockTick(x, label, middle ? (x + next - widths[i] + LabelInset) / 2 : x + LabelInset));
		}
	}

	private bool StrideFits(List<(double Time, string Label)> labels, double[] widths, int stride)
	{
		for (var i = 0; i + stride < labels.Count; i += stride)
		{
			if (X(labels[i].Time) + widths[i] > X(labels[i + stride].Time))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>Whether the unit over ticks of <paramref name="unit"/> has room for its shortest label.</summary>
	private bool HeadsFit(GanttUnit unit)
	{
		var milliseconds = unit switch
		{
			GanttUnit.Millisecond => 60_000,
			GanttUnit.Second or GanttUnit.Minute or GanttUnit.Hour => JsDate.MsPerDay,
			GanttUnit.Day or GanttUnit.Week => 30 * JsDate.MsPerDay,
			_ => 365 * JsDate.MsPerDay,
		};
		return milliseconds >= End - Start || milliseconds / (End - Start) * Width >= LeastHead;
	}

	/// <summary>Adds the unit over the ticks, when the source gives it and the author's format does not write it in each label.</summary>
	private void AddHeads(GanttUnit unit, string? axisFormat, GanttDates dates, FontSpec font, ITextMeasurer measurer)
	{
		var (head, known, written) = unit switch
		{
			GanttUnit.Millisecond => (GanttTimeInterval.MinuteInterval, dates.HasHour, "MXc"),
			GanttUnit.Second or GanttUnit.Minute or GanttUnit.Hour => (GanttTimeInterval.DayInterval, dates.HasDay, "dejxc"),
			GanttUnit.Day or GanttUnit.Week => (GanttTimeInterval.MonthInterval, dates.HasMonth, "YyGgxc"),
			GanttUnit.Month => (GanttTimeInterval.Year, dates.HasYear, "YyGgxc"),
			_ => (GanttTimeInterval.Year, false, ""),
		};
		if (!known || !HeadsFit(unit) || (axisFormat is not null && (!axisFormat.Contains('%') || Writes(axisFormat, written))))
		{
			return;
		}

		string[] formats = unit switch
		{
			GanttUnit.Millisecond => ["%H:%M"],
			GanttUnit.Second or GanttUnit.Minute or GanttUnit.Hour => !dates.HasMonth ? ["%-d"]
				: dates.HasYear ? ["%A, %B %-d, %Y", "%a, %b %-d", "%b %-d", "%-d"]
				: ["%A, %B %-d", "%a, %b %-d", "%b %-d", "%-d"],
			GanttUnit.Day or GanttUnit.Week => dates.HasYear ? ["%B %Y", "%b %Y", "%b"] : ["%B", "%b"],
			_ => ["%Y"],
		};
		var first = 0;
		bool Has(string format, double from, double width) => measurer.Measure(GanttTimeFormat.Format(format, from), font).Width + (2 * LabelInset) <= width;
		for (var from = head.Floor(Start); from < End; from = head.Offset(from))
		{
			// Every whole unit has its label in one form. One that the chart's start or end cuts may have a shorter one.
			while (from >= Start && head.Offset(from) <= End && first < formats.Length - 1 && !Has(formats[first], from, X(head.Offset(from)) - X(from)))
			{
				first++;
			}
		}

		for (var from = head.Floor(Start); from < End; from = head.Offset(from))
		{
			var left = X(Math.Max(Start, from));
			var right = X(Math.Min(End, head.Offset(from)));
			var i = first;
			while (i < formats.Length && !Has(formats[i], from, right - left))
			{
				i++;
			}

			Heads.Add(new GanttClockHead(left, right, i < formats.Length ? GanttTimeFormat.Format(formats[i], from) : null));
		}
	}

	/// <summary>Whether a d3 time format has one of the directives <paramref name="letters"/>.</summary>
	private static bool Writes(string format, string letters)
	{
		for (var i = 0; i + 1 < format.Length; i++)
		{
			if (format[i] != '%')
			{
				continue;
			}

			i++;
			if (format[i] is '-' or '_' or '0' && i + 1 < format.Length)
			{
				i++;
			}

			if (letters.Contains(format[i]))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Ticks of one distance. The interval of a week is <c>null</c>, because the chart gives its first day.</summary>
	private sealed class Level(GanttUnit unit, GanttTimeInterval? interval, double milliseconds, string format)
	{
		public GanttUnit Unit { get; } = unit;

		public GanttTimeInterval? Interval { get; } = interval;

		public double Milliseconds { get; } = milliseconds;

		public string Format { get; } = format;
	}
}

/// <summary>A line of the clock's grid, with a label or without one.</summary>
internal sealed class GanttClockTick(double x, string? label, double labelX)
{
	public double X { get; } = x;

	public string? Label { get; } = label;

	/// <summary>The left of the label.</summary>
	public double LabelX { get; } = labelX;

	/// <summary>Where the line starts in the row of the labels. One with no label has only a short end there.</summary>
	public double Top => Label is null ? GanttClock.RowHeight - 3 : 3;
}

/// <summary>A larger unit over the ticks, such as a month, with a label or without one when it has no room.</summary>
internal sealed class GanttClockHead(double left, double right, string? label)
{
	public double Left { get; } = left;

	public double Right { get; } = right;

	public string? Label { get; } = label;
}
