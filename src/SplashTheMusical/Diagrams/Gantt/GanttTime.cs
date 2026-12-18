// Upstream: d3-time 3.1.1 src/interval.js, src/millisecond.js, src/second.js, src/minute.js, src/hour.js, src/day.js, src/week.js, src/month.js, src/year.js, src/ticks.js
// Upstream: d3-array 3.2.5 src/ticks.js
// Upstream: d3-scale 4.0.3 src/continuous.js, src/time.js
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// A d3-time interval of the local time zone, which is UTC as the oracle page runs: <c>floor</c>, <c>ceil</c>,
/// <c>offset</c>, <c>range</c>, <c>filter</c>, <c>count</c> and <c>every</c>. A date is a <see cref="JsDate"/> time.
/// </summary>
internal sealed class GanttTimeInterval
{
	private const double Second = 1000;
	private const double Minute = Second * 60;
	private const double Hour = Minute * 60;
	private const double Day = Hour * 24;
	private const double Week = Day * 7;

	private readonly Func<double, double> _floor;
	private readonly Func<double, double, double> _offset;
	private readonly Func<double, double, double>? _count;
	private readonly Func<double, double>? _field;
	private readonly Func<double, GanttTimeInterval?>? _every;

	private GanttTimeInterval(
		Func<double, double> floor,
		Func<double, double, double> offset,
		Func<double, double, double>? count = null,
		Func<double, double>? field = null,
		Func<double, GanttTimeInterval?>? every = null)
	{
		_floor = floor;
		_offset = offset;
		_count = count;
		_field = field;
		_every = every;
	}

	/// <summary><c>timeMillisecond</c>, whose <c>every(k)</c> floors to a multiple of <c>k</c> milliseconds.</summary>
	public static GanttTimeInterval Millisecond { get; } = new(
		date => date,
		(date, step) => date + step,
		(start, end) => end - start,
		every: k =>
		{
			k = Math.Floor(k);
			if (!double.IsFinite(k) || !(k > 0))
			{
				return null;
			}

			return !(k > 1) ? Millisecond : new GanttTimeInterval(
				date => Math.Floor(date / k) * k,
				(date, step) => date + (step * k),
				(start, end) => (end - start) / k);
		});

	/// <summary><c>timeSecond</c>.</summary>
	public static GanttTimeInterval SecondInterval { get; } = new(
		FloorToSecond,
		(date, step) => date + (step * Second),
		(start, end) => (end - start) / Second,
		SecondOf);

	/// <summary><c>timeMinute</c>.</summary>
	public static GanttTimeInterval MinuteInterval { get; } = new(
		FloorToMinute,
		(date, step) => date + (step * Minute),
		(start, end) => (end - start) / Minute,
		MinuteOf);

	/// <summary><c>timeHour</c>.</summary>
	public static GanttTimeInterval HourInterval { get; } = new(
		FloorToHour,
		(date, step) => date + (step * Hour),
		(start, end) => (end - start) / Hour,
		HourOf);

	/// <summary><c>timeDay</c>.</summary>
	public static GanttTimeInterval DayInterval { get; } = new(
		Midnight,
		OffsetDays,
		(start, end) => (end - start) / Day,
		DayField);

	/// <summary><c>timeMonth</c>.</summary>
	public static GanttTimeInterval MonthInterval { get; } = new(
		MonthStart,
		OffsetMonths,
		CountMonths,
		MonthOf);

	/// <summary><c>timeYear</c>, whose <c>every(k)</c> floors to a year that is a multiple of <c>k</c>.</summary>
	public static GanttTimeInterval Year { get; } = new(
		YearStart,
		OffsetYears,
		CountYears,
		YearOf,
		EveryYears);

	private static GanttTimeInterval Sunday { get; } = Weekday(0);

	private static GanttTimeInterval Monday { get; } = Weekday(1);

	private static GanttTimeInterval Tuesday { get; } = Weekday(2);

	private static GanttTimeInterval Wednesday { get; } = Weekday(3);

	private static GanttTimeInterval Thursday { get; } = Weekday(4);

	private static GanttTimeInterval Friday { get; } = Weekday(5);

	private static GanttTimeInterval Saturday { get; } = Weekday(6);

	/// <summary><c>timeSunday</c> to <c>timeSaturday</c>, by <see cref="DayOfWeek"/>.</summary>
	public static GanttTimeInterval WeekStartingOn(int day) => day switch
	{
		0 => Sunday,
		1 => Monday,
		2 => Tuesday,
		3 => Wednesday,
		4 => Thursday,
		5 => Friday,
		6 => Saturday,
		_ => throw new ArgumentOutOfRangeException(nameof(day)),
	};

	/// <summary><c>interval.floor</c>.</summary>
	public double Floor(double date) => _floor(date);

	/// <summary><c>interval.ceil</c>.</summary>
	public double Ceil(double date) => _floor(_offset(_floor(date - 1), 1));

	/// <summary><c>interval.offset</c>.</summary>
	public double Offset(double date, double step = 1) => _offset(date, Math.Floor(step));

	/// <summary><c>interval.range</c>: every boundary from <c>ceil(start)</c> before <paramref name="stop"/>.</summary>
	public List<double> Range(double start, double stop, double step = 1)
	{
		var range = new List<double>();
		start = Ceil(start);
		step = Math.Floor(step);
		if (!(start < stop) || !(step > 0))
		{
			return range;
		}

		double previous;
		do
		{
			range.Add(previous = start);
			start = _floor(_offset(start, step));
		}
		while (previous < start && start < stop);
		return range;
	}

	/// <summary><c>interval.count</c>: the boundaries after <c>floor(start)</c> up to <c>floor(end)</c>.</summary>
	public double Count(double start, double end) => Math.Floor(_count!(_floor(start), _floor(end)));

	/// <summary>
	/// <c>interval.every</c>: the boundaries whose field, or whose count from the epoch for an interval without one, is a
	/// multiple of <paramref name="step"/>, or <c>null</c> when the step is not a positive number.
	/// </summary>
	public GanttTimeInterval? Every(double step)
	{
		if (_every is not null)
		{
			return _every(step);
		}

		step = Math.Floor(step);
		if (!double.IsFinite(step) || !(step > 0))
		{
			return null;
		}

		if (!(step > 1))
		{
			return this;
		}

		var field = _field;
		return Filter(field is not null ? d => field(d) % step == 0 : d => Count(0, d) % step == 0);
	}

	/// <summary><c>interval.filter</c>, which has no count.</summary>
	private GanttTimeInterval Filter(Func<double, bool> test) => new(
		date =>
		{
			if (!double.IsNaN(date))
			{
				while (true)
				{
					date = _floor(date);
					if (test(date))
					{
						break;
					}

					date -= 1;
				}
			}

			return date;
		},
		(date, step) =>
		{
			if (!double.IsNaN(date))
			{
				if (step < 0)
				{
					while (++step <= 0)
					{
						do
						{
							date = _offset(date, -1);
						}
						while (!test(date));
					}
				}
				else
				{
					while (--step >= 0)
					{
						do
						{
							date = _offset(date, 1);
						}
						while (!test(date));
					}
				}
			}

			return date;
		});

	private static double Midnight(double date) => JsDate.TimeClip(JsDate.MakeDate(JsDate.Day(date), 0));

	private static double FloorToSecond(double date) => date - JsDate.Milliseconds(date);

	private static double FloorToMinute(double date) => date - JsDate.Milliseconds(date) - (JsDate.Seconds(date) * Second);

	private static double FloorToHour(double date) =>
		date - JsDate.Milliseconds(date) - (JsDate.Seconds(date) * Second) - (JsDate.Minutes(date) * Minute);

	private static double SecondOf(double date) => JsDate.Seconds(date);

	private static double MinuteOf(double date) => JsDate.Minutes(date);

	private static double HourOf(double date) => JsDate.Hours(date);

	private static double OffsetDays(double date, double step) => JsDate.SetDate(date, JsDate.Date(date) + step);

	private static double DayField(double date) => JsDate.Date(date) - 1;

	private static double MonthStart(double date) => Midnight(JsDate.SetDate(date, 1));

	private static double OffsetMonths(double date, double step) => JsDate.SetMonth(date, JsDate.Month(date) + step);

	private static double CountMonths(double start, double end) =>
		JsDate.Month(end) - JsDate.Month(start) + ((JsDate.Year(end) - JsDate.Year(start)) * 12);

	private static double MonthOf(double date) => JsDate.Month(date);

	private static double OffsetYears(double date, double step) => JsDate.SetFullYear(date, JsDate.Year(date) + step);

	private static double CountYears(double start, double end) => JsDate.Year(end) - JsDate.Year(start);

	private static double YearOf(double date) => JsDate.Year(date);

	private static GanttTimeInterval? EveryYears(double k)
	{
		k = Math.Floor(k);
		return !double.IsFinite(k) || !(k > 0) ? null : new GanttTimeInterval(
			date => YearStart(JsDate.SetFullYear(date, Math.Floor(JsDate.Year(date) / k) * k)),
			(date, step) => JsDate.SetFullYear(date, JsDate.Year(date) + (step * k)));
	}

	private static double YearStart(double date) => JsDate.TimeClip(JsDate.MakeDate(JsDate.MakeDay(JsDate.Year(date), 0, 1), 0));

	/// <summary><c>timeWeekday(i)</c>: weeks that start on the day <paramref name="day"/>, 0 for Sunday.</summary>
	private static GanttTimeInterval Weekday(int day) => new(
		date => Midnight(JsDate.SetDate(date, JsDate.Date(date) - ((JsDate.WeekDay(date) + 7 - day) % 7))),
		(date, step) => JsDate.SetDate(date, JsDate.Date(date) + (step * 7)),
		(start, end) => (end - start) / Week);

	private static readonly (GanttTimeInterval Interval, double Step, double Duration)[] TickIntervals = BuildTickIntervals();

	private static (GanttTimeInterval Interval, double Step, double Duration)[] BuildTickIntervals() =>
	[
		(SecondInterval, 1, Second),
		(SecondInterval, 5, 5 * Second),
		(SecondInterval, 15, 15 * Second),
		(SecondInterval, 30, 30 * Second),
		(MinuteInterval, 1, Minute),
		(MinuteInterval, 5, 5 * Minute),
		(MinuteInterval, 15, 15 * Minute),
		(MinuteInterval, 30, 30 * Minute),
		(HourInterval, 1, Hour),
		(HourInterval, 3, 3 * Hour),
		(HourInterval, 6, 6 * Hour),
		(HourInterval, 12, 12 * Hour),
		(DayInterval, 1, Day),
		(DayInterval, 2, 2 * Day),
		(Sunday, 1, Week),
		(MonthInterval, 1, Day * 30),
		(MonthInterval, 3, 3 * Day * 30),
		(Year, 1, Day * 365),
	];

	/// <summary>
	/// <c>timeTicks</c>: the boundaries of <paramref name="interval"/> from <paramref name="start"/> to
	/// <paramref name="stop"/> inclusive, or of the interval that gives about ten ticks when it is <c>null</c>.
	/// </summary>
	public static List<double> Ticks(double start, double stop, GanttTimeInterval? interval)
	{
		var reverse = stop < start;
		if (reverse)
		{
			(start, stop) = (stop, start);
		}

		interval ??= TickInterval(start, stop, 10);
		var ticks = interval is not null ? interval.Range(start, stop + 1) : [];
		if (reverse)
		{
			ticks.Reverse();
		}

		return ticks;
	}

	/// <summary><c>timeTickInterval</c>.</summary>
	private static GanttTimeInterval? TickInterval(double start, double stop, double count)
	{
		var target = Math.Abs(stop - start) / count;
		var i = TickIntervals.Length;
		if (!double.IsNaN(target))
		{
			i = 0;
			while (i < TickIntervals.Length)
			{
				var tick = TickIntervals[i];
				if (tick.Duration > target)
				{
					break;
				}

				i++;
			}
		}

		if (i == TickIntervals.Length)
		{
			return Year.Every(TickStep(start / (Day * 365), stop / (Day * 365), count));
		}

		if (i == 0)
		{
			return Millisecond.Every(Math.Max(TickStep(start, stop, count), 1));
		}

		var below = TickIntervals[i - 1];
		var above = TickIntervals[i];
		var (picked, step, _) = target / below.Duration < above.Duration / target ? below : above;
		return picked.Every(step);
	}

	/// <summary>d3-array's <c>tickStep</c>.</summary>
	private static double TickStep(double start, double stop, double count)
	{
		var reverse = stop < start;
		var inc = reverse ? TickSpec(stop, start, count) : TickSpec(start, stop, count);
		return (reverse ? -1 : 1) * (inc < 0 ? 1 / -inc : inc);
	}

	/// <summary>d3-array's <c>tickSpec</c>, of which <c>tickIncrement</c> takes the increment.</summary>
	private static double TickSpec(double start, double stop, double count)
	{
		var e10 = Math.Sqrt(50);
		var e5 = Math.Sqrt(10);
		var e2 = Math.Sqrt(2);
		var step = (stop - start) / Math.Max(0, count);
		var power = Math.Floor(Math.Log10(step));
		var error = step / Math.Pow(10, power);
		var factor = error >= e10 ? 10 : error >= e5 ? 5 : error >= e2 ? 2 : 1;
		double i1, i2, inc;
		if (power < 0)
		{
			inc = Math.Pow(10, -power) / factor;
			i1 = JsMath.Round(start * inc);
			i2 = JsMath.Round(stop * inc);
			if (i1 / inc < start)
			{
				++i1;
			}

			if (i2 / inc > stop)
			{
				--i2;
			}

			inc = -inc;
		}
		else
		{
			inc = Math.Pow(10, power) * factor;
			i1 = JsMath.Round(start / inc);
			i2 = JsMath.Round(stop / inc);
			if (i1 * inc < start)
			{
				++i1;
			}

			if (i2 * inc > stop)
			{
				--i2;
			}
		}

		return i2 < i1 && count is >= 0.5 and < 2 ? TickSpec(start, stop, count * 2) : inc;
	}
}

/// <summary>
/// d3-scale's <c>scaleTime().domain([d0, d1]).rangeRound([r0, r1])</c>: a date mapped linearly onto the range and
/// rounded as <c>Math.round</c> rounds. A domain of one date maps every date to the middle of the range.
/// </summary>
internal sealed class GanttTimeScale
{
	public GanttTimeScale(double domainStart, double domainEnd, double rangeStart, double rangeEnd)
	{
		DomainStart = domainStart;
		DomainEnd = domainEnd;
		RangeStart = rangeStart;
		RangeEnd = rangeEnd;
	}

	public double DomainStart { get; }

	public double DomainEnd { get; }

	public double RangeStart { get; }

	public double RangeEnd { get; }

	/// <summary><c>scale(date)</c>, <see cref="double.NaN"/> for an invalid date.</summary>
	public double this[double date]
	{
		get
		{
			if (double.IsNaN(date))
			{
				return double.NaN;
			}

			var (d0, d1, r0, r1) = DomainEnd < DomainStart
				? (DomainEnd, DomainStart, RangeEnd, RangeStart)
				: (DomainStart, DomainEnd, RangeStart, RangeEnd);
			var span = d1 - d0;
			var t = span != 0 ? (date - d0) / span : double.IsNaN(span) ? double.NaN : 0.5;
			return JsMath.Round((r0 * (1 - t)) + (r1 * t));
		}
	}

	/// <summary><c>scale.ticks(interval)</c>, with about ten ticks when <paramref name="interval"/> is <c>null</c>.</summary>
	public List<double> Ticks(GanttTimeInterval? interval) => GanttTimeInterval.Ticks(DomainStart, DomainEnd, interval);
}
