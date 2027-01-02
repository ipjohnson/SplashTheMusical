using InauguralSwim;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>How the times of a figure are written, which its <c>time</c> line decides for all of them.</summary>
internal enum FigureTimeForm
{
	/// <summary>A time of one day, as <c>08:30</c>.</summary>
	Clock,

	/// <summary>A date with a time, as <c>2027-03-03 08:30</c>.</summary>
	Date,

	/// <summary>A number of seconds, minutes or hours, as <c>30 min</c>.</summary>
	Number,
}

/// <summary>A unit of a number of time, from the finest to the coarsest.</summary>
internal enum FigureTimeUnit
{
	Second,
	Minute,
	Hour,
}

/// <summary>A time as a line writes it, before the clock of its figure says what it means.</summary>
/// <param name="value">
/// The milliseconds since the start of the day for a clock time, or since 1970 for a date, and the thousandths for a number.
/// </param>
/// <param name="unit">The unit after a number, or <c>null</c>.</param>
internal readonly struct FigureTime(FigureTimeForm form, double value, FigureTimeUnit? unit)
{
	public FigureTimeForm Form { get; } = form;

	public double Value { get; } = value;

	public FigureTimeUnit? Unit { get; } = unit;
}

/// <summary>A length of time, as <c>tick 5 min</c> gives one.</summary>
internal sealed class FigureDuration(double amount, FigureTimeUnit unit)
{
	public double Amount { get; } = amount;

	public FigureTimeUnit Unit { get; } = unit;

	internal double Milliseconds => JsMath.Round(Amount * 1000) * FigureTimes.Thousandth(Unit);

	internal string Text => JsNumber.ToString(Amount) + " " + FigureTimes.WordOf(Unit);
}

/// <summary>
/// The clock that the lanes of a figure share. A time is in milliseconds: since midnight, since 1970 in UTC for a date, or
/// since zero for a number.
/// </summary>
/// <param name="unit">What a number with no unit counts. It says nothing of the other forms.</param>
/// <param name="end">The end, or <c>null</c> for a clock that runs on past the last time of the figure.</param>
/// <param name="tick">The distance between two ticks, or <c>null</c> when the drawing picks it.</param>
internal sealed class FigureClock(FigureTimeForm form, FigureTimeUnit unit, double start, double? end, FigureDuration? tick = null, int line = 0, int column = 0)
{
	public FigureTimeForm Form { get; } = form;

	public FigureTimeUnit Unit { get; } = unit;

	public double Start { get; } = start;

	public double? End { get; } = end;

	public FigureDuration? Tick { get; } = tick;

	public int Line { get; } = line;

	public int Column { get; } = column;

	/// <summary>The midnight before every time of the figure, or <c>null</c> when its times may be on more than one day.</summary>
	internal double? OneDay =>
		Form == FigureTimeForm.Clock ? 0
		: Form == FigureTimeForm.Date && End is { } end && end <= FigureTimes.DayOf(Start) + JsDate.MsPerDay ? FigureTimes.DayOf(Start)
		: null;

	/// <summary>
	/// The milliseconds of a time, or <c>null</c> for one that is not in the figure's form or lacks its date.
	/// </summary>
	/// <param name="day">The midnight that a clock time alone is counted from in a figure with dates, or <c>null</c>.</param>
	internal double? Read(FigureTime time, double? day) =>
		Form == FigureTimeForm.Number ? (time.Form == FigureTimeForm.Number ? time.Value * FigureTimes.Thousandth(time.Unit ?? Unit) : null)
		: time.Form == Form ? time.Value
		: time.Form == FigureTimeForm.Clock && (OneDay ?? day) is { } midnight ? midnight + time.Value
		: null;

	/// <summary>A time as a line of the figure writes it, which reads back as the same.</summary>
	/// <param name="after">The time before it on its line, whose date it has when it has none, or <c>null</c>.</param>
	internal string Written(double time, double? after = null)
	{
		if (Form == FigureTimeForm.Number)
		{
			return FigureTimes.NumberText(time, Unit, always: false);
		}

		var day = OneDay ?? (after is { } before && FigureTimes.DayOf(before) == FigureTimes.DayOf(time) ? FigureTimes.DayOf(time) : null);
		return day is { } midnight ? FigureTimes.ClockText(time - midnight) : FigureTimes.DateText(time);
	}

	/// <summary>A time as a message shows it, with the unit of a number.</summary>
	/// <param name="after">As <see cref="Written"/> has it.</param>
	internal string Shown(double time, double? after = null) => Form == FigureTimeForm.Number ? FigureTimes.NumberText(time, Unit, always: true) : Written(time, after);

	/// <summary>What the <c>time</c> line has after its word.</summary>
	/// <exception cref="ArgumentException">The line would name another unit than <see cref="Unit"/>, which the numbers of the figure count in.</exception>
	internal string Text()
	{
		if (Form == FigureTimeForm.Number && (End ?? Start) % FigureTimes.Thousandth(Unit) != 0)
		{
			throw new ArgumentException($"The clock of a figure counts in {FigureTimes.WordOf(Unit)} and has a time that needs more than three decimals of it.");
		}

		var first = Form == FigureTimeForm.Date ? FigureTimes.DateText(Start)
			: End is null && Form == FigureTimeForm.Number ? FigureTimes.NumberText(Start, Unit, always: true)
			: Written(Start);
		var last = End is not { } end ? ""
			: Form == FigureTimeForm.Number ? " " + FigureTimes.NumberText(end, Unit, always: true)
			: Form == FigureTimeForm.Date && FigureTimes.DayOf(end) != FigureTimes.DayOf(Start) ? " " + FigureTimes.DateText(end)
			: " " + Written(end);
		return first + " " + FigureSyntax.Dots + last + TickText(Tick);
	}

	internal static string TickText(FigureDuration? tick) => tick is null ? "" : ", " + FigureSyntax.Tick + " " + tick.Text;
}

/// <summary>Reads and writes the times of a figure.</summary>
internal static class FigureTimes
{
	/// <summary>The words of <see cref="FigureTimeUnit"/>, in its order.</summary>
	public static readonly string[] Units = BuildUnits();

	private const double Minute = 60_000;
	private const double Hour = 3_600_000;

	// More digits than this would leave the whole milliseconds that a double holds.
	private const int MostDigits = 9;

	private static string[] BuildUnits() => ["s", "min", "h"];

	public static string WordOf(FigureTimeUnit unit) => Units[(int)unit];

	/// <summary>The milliseconds of a thousandth of the unit, so a number with three decimals is a whole number of them.</summary>
	public static double Thousandth(FigureTimeUnit unit) => unit switch
	{
		FigureTimeUnit.Second => 1,
		FigureTimeUnit.Minute => 60,
		_ => 3600,
	};

	/// <summary>The midnight before a time in milliseconds since 1970.</summary>
	public static double DayOf(double time) => JsDate.Day(time) * JsDate.MsPerDay;

	/// <summary>Reads a text that is one time in any form, or gives <c>null</c>.</summary>
	public static FigureTime? Read(ReadOnlySpan<char> text)
	{
		text = FigureReader.Trim(text);
		if (ReadClock(text) is { } clock)
		{
			return new FigureTime(FigureTimeForm.Clock, clock, null);
		}

		var date = FigureSyntax.FirstWord(text);
		if (ReadDate(date) is { } day)
		{
			return ReadClock(FigureReader.Trim(text[date.Length..])) is { } time ? new FigureTime(FigureTimeForm.Date, day + time, null) : null;
		}

		return ReadNumber(text);
	}

	/// <summary>
	/// The offset of the time that a trimmed text ends with, or its length when it ends with none. A last word that starts
	/// with a digit counts as one, so that a time written wrong is no part of a name.
	/// </summary>
	public static int TimeAtEnd(ReadOnlySpan<char> text)
	{
		var last = WordBefore(text, text.Length);
		if (last == text.Length)
		{
			return last;
		}

		var before = WordBefore(text, last);
		if (UnitOf(text[last..]) is not null)
		{
			return before < last && ReadNumber(text[before..]) is not null ? before : text.Length;
		}

		if (!char.IsAsciiDigit(text[last]))
		{
			return text.Length;
		}

		return ReadClock(text[last..]) is not null && before < last && ReadDate(FigureSyntax.FirstWord(text[before..])) is not null ? before : last;
	}

	/// <summary>The offset of the word that ends at <paramref name="end"/> or before the space there, or <paramref name="end"/> without one.</summary>
	private static int WordBefore(ReadOnlySpan<char> text, int end)
	{
		var stop = FigureReader.Trim(text[..end]).Length == 0 ? 0 : end;
		while (stop > 0 && Parsing.PreambleParser.IsSpace(text[stop - 1]))
		{
			stop--;
		}

		var start = stop;
		while (start > 0 && !Parsing.PreambleParser.IsSpace(text[start - 1]))
		{
			start--;
		}

		return start == stop ? end : start;
	}

	/// <summary>Reads <c>8:30</c>, <c>08:30</c>, <c>08:30:15</c> or <c>08:30:15.250</c>, up to <c>24:00</c>.</summary>
	private static double? ReadClock(ReadOnlySpan<char> text)
	{
		var colon = text.IndexOf(':');
		if (colon is not (1 or 2) || Digits(text[..colon]) is not { } hours || text.Length < colon + 3 || Digits(text[(colon + 1)..(colon + 3)]) is not { } minutes)
		{
			return null;
		}

		var rest = text[(colon + 3)..];
		double milliseconds = 0;
		if (rest.Length > 0)
		{
			if (rest[0] != ':' || rest.Length < 3 || Digits(rest[1..3]) is not { } seconds || seconds > 59)
			{
				return null;
			}

			milliseconds = seconds * 1000;
			if (rest.Length > 3)
			{
				if (rest[3] != '.' || Thousandths(rest[4..]) is not { } thousandths)
				{
					return null;
				}

				milliseconds += thousandths;
			}
		}

		var time = (hours * Hour) + (minutes * Minute) + milliseconds;
		return minutes > 59 || time > JsDate.MsPerDay ? null : time;
	}

	/// <summary>Reads <c>2027-03-03</c> as its midnight.</summary>
	private static double? ReadDate(ReadOnlySpan<char> text)
	{
		if (text.Length != 10 || text[4] != '-' || text[7] != '-'
			|| Digits(text[..4]) is not { } year || Digits(text[5..7]) is not { } month || Digits(text[8..]) is not { } date)
		{
			return null;
		}

		// A date such as February 30 is another one in the calendar. A year before 100 is one of the 1900s to JavaScript.
		var day = JsDate.MakeDate(JsDate.MakeDay(year, month - 1, date), 0);
		return year >= 100 && month is >= 1 and <= 12 && date >= 1 && JsDate.Date(day) == date && JsDate.Month(day) == month - 1 ? day : null;
	}

	/// <summary>Reads <c>8</c>, <c>8.5</c> or either with a unit, as <c>8 min</c>.</summary>
	private static FigureTime? ReadNumber(ReadOnlySpan<char> text)
	{
		var end = 0;
		while (end < text.Length && (char.IsAsciiDigit(text[end]) || text[end] == '.'))
		{
			end++;
		}

		var number = text[..end];
		var point = number.IndexOf('.');
		var whole = point < 0 ? number : number[..point];
		if (whole.Length > MostDigits || Digits(whole) is not { } amount)
		{
			return null;
		}

		var thousandths = 0.0;
		if (point >= 0)
		{
			if (Thousandths(number[(point + 1)..]) is not { } read)
			{
				return null;
			}

			thousandths = read;
		}

		var word = FigureReader.Trim(text[end..]);
		var unit = UnitOf(word);
		return unit is null && word.Length > 0 ? null : new FigureTime(FigureTimeForm.Number, (amount * 1000) + thousandths, unit);
	}

	/// <summary>One to three decimals, as thousandths.</summary>
	private static double? Thousandths(ReadOnlySpan<char> text) =>
		text.Length > 3 || Digits(text) is not { } read ? null
		: text.Length == 1 ? read * 100
		: text.Length == 2 ? read * 10
		: read;

	private static double? Digits(ReadOnlySpan<char> text)
	{
		double value = 0;
		foreach (var c in text)
		{
			if (!char.IsAsciiDigit(c))
			{
				return null;
			}

			value = (value * 10) + (c - '0');
		}

		return text.Length == 0 ? null : value;
	}

	private static FigureTimeUnit? UnitOf(ReadOnlySpan<char> word)
	{
		for (var i = 0; i < Units.Length; i++)
		{
			if (word.SequenceEqual(Units[i]))
			{
				return (FigureTimeUnit)i;
			}
		}

		return null;
	}

	/// <summary>A time of a day, with its seconds only when it has some.</summary>
	public static string ClockText(double time)
	{
		var seconds = Math.Floor(time / 1000) % 60;
		var thousandths = time % 1000;
		return Padded(Math.Floor(time / Hour), 2) + ":" + Padded(Math.Floor(time / Minute) % 60, 2)
			+ (seconds == 0 && thousandths == 0 ? "" : ":" + Padded(seconds, 2))
			+ (thousandths == 0 ? "" : "." + Padded(thousandths, 3));
	}

	public static string DateText(double time) =>
		Padded(JsDate.Year(time), 4) + "-" + Padded(JsDate.Month(time) + 1, 2) + "-" + Padded(JsDate.Date(time), 2) + " " + ClockText(JsDate.TimeWithinDay(time));

	/// <summary>A number in the unit, or in the nearest finer one that holds it with three decimals, which is then named.</summary>
	/// <param name="always">Whether the unit is named in either case.</param>
	public static string NumberText(double time, FigureTimeUnit unit, bool always)
	{
		var written = unit;
		while (written > FigureTimeUnit.Second && time % Thousandth(written) != 0)
		{
			written--;
		}

		return JsNumber.ToString(time / Thousandth(written) / 1000) + (always || written != unit ? " " + WordOf(written) : "");
	}

	private static string Padded(double value, int digits)
	{
		var text = JsNumber.ToString(value);
		while (text.Length < digits)
		{
			text = "0" + text;
		}

		return text;
	}
}
