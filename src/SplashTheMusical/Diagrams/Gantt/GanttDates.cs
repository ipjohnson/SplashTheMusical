namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>A unit of time, from the finest to the coarsest.</summary>
internal enum GanttUnit
{
	Millisecond,
	Second,
	Minute,
	Hour,
	Day,
	Week,
	Month,
	Year,
}

/// <summary>
/// Which parts of a date the source of a chart gives, and the finest unit its times use, so the enhanced layout writes
/// no part that came from the time of the render. A chart with the <c>dateFormat</c> <c>HH:mm</c> has no day.
/// </summary>
internal sealed class GanttDates
{
	private readonly bool _oneDay;
	private readonly bool _oneYear;
	private readonly bool _yearsAlone;

	/// <param name="dateFormat">The chart's <c>dateFormat</c>, or <c>null</c>.</param>
	/// <param name="times">The start and the end of every task.</param>
	public GanttDates(string? dateFormat, List<double> times)
	{
		Finest = FinestOf(times);
		var start = double.PositiveInfinity;
		var end = double.NegativeInfinity;
		foreach (var time in times)
		{
			start = Math.Min(start, time);
			end = Math.Max(end, time);
		}

		// The end of a day is the start of the next, and it is the day's own.
		_oneDay = JsDate.Day(start) == JsDate.Day(Math.Max(start, end - 1));
		_oneYear = JsDate.Year(start) == JsDate.Year(Math.Max(start, end - 1));
		var format = (dateFormat ?? "").Trim();
		if (format is "x" or "X" or "SSS" or "S")
		{
			// A count from the epoch is a date only when it is far from it.
			HasYear = JsDate.Year(start) > 1970;
			HasMonth = HasDay = HasHour = HasYear;
			return;
		}

		// A date that the format does not read is read as JavaScript reads it, as with the dateFormat yyyy-mm-dd, so the
		// letters count in either case where mermaid's own format has no use of the other case.
		HasYear = format.Length == 0 || format.AsSpan().IndexOfAny("yYlL") >= 0;
		HasMonth = HasYear || format.Contains('M') || format.Contains("DDD", StringComparison.Ordinal);
		HasDay = HasMonth || format.Contains('D') || format.Contains('d');
		HasHour = HasDay || format.AsSpan().IndexOfAny("Hhk") >= 0;
		_yearsAlone = format is "YYYY" or "YY";
	}

	/// <summary>The unit that every time of the chart is a whole number of. It is no coarser than a day.</summary>
	public GanttUnit Finest { get; }

	public bool HasYear { get; }

	public bool HasMonth { get; }

	public bool HasDay { get; }

	public bool HasHour { get; }

	/// <summary>A date in words as short as the chart lets it be, such as <c>Jan 14</c>, <c>Jan 14, 2027</c> or <c>14:30</c>.</summary>
	public string Text(double time)
	{
		var clock = Finest switch
		{
			GanttUnit.Day => "",
			GanttUnit.Hour or GanttUnit.Minute => "%H:%M",
			GanttUnit.Second => HasHour ? "%H:%M:%S" : "%M:%S",
			_ => HasHour ? "%H:%M:%S.%L" : "%M:%S.%L",
		};
		var day = !HasDay || (clock.Length > 0 && _oneDay) ? ""
			: !HasMonth ? "%-d"
			: _yearsAlone && GanttTimeInterval.Year.Floor(time) == time ? "%Y"
			: HasYear && !_oneYear ? "%b %-d, %Y"
			: "%b %-d";
		var midnight = GanttTimeInterval.DayInterval.Floor(time) == time;
		var format = day.Length == 0 ? clock : clock.Length == 0 || midnight ? day : string.Concat(day, ", ", clock);
		return GanttTimeFormat.Format(format, time);
	}

	private static GanttUnit FinestOf(List<double> times)
	{
		var finest = GanttUnit.Day;
		foreach (var time in times)
		{
			var unit = JsDate.Milliseconds(time) != 0 ? GanttUnit.Millisecond
				: JsDate.Seconds(time) != 0 ? GanttUnit.Second
				: JsDate.Minutes(time) != 0 ? GanttUnit.Minute
				: JsDate.Hours(time) != 0 ? GanttUnit.Hour
				: GanttUnit.Day;
			finest = unit < finest ? unit : finest;
		}

		return finest;
	}
}
