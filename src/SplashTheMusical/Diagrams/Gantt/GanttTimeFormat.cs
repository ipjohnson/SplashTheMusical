// Upstream: d3-time-format 4.1.1 src/locale.js, src/defaultLocale.js
using System.Text;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// d3-time-format's <c>timeFormat</c> in its default <c>en-US</c> locale, in the local time zone, which is UTC as the
/// oracle page runs. A directive is <c>%</c>, an optional pad of <c>-</c>, <c>_</c> or <c>0</c>, and a letter. A letter
/// that is no directive is written without its <c>%</c>.
/// </summary>
internal static class GanttTimeFormat
{
	private static readonly string[] Days = BuildDays();

	private static string[] BuildDays() => ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];

	private static readonly string[] ShortDays = BuildShortDays();

	private static string[] BuildShortDays() => ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"];

	private static readonly string[] Months = BuildMonths();

	private static string[] BuildMonths() =>
		["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];

	private static readonly string[] ShortMonths = BuildShortMonths();

	private static string[] BuildShortMonths() => ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

	public static string Format(string specifier, double date)
	{
		ArgumentNullException.ThrowIfNull(specifier);
		var output = new StringBuilder();
		Append(output, specifier, date);
		return output.ToString();
	}

	private static void Append(StringBuilder output, string specifier, double date)
	{
		var n = specifier.Length;
		var j = 0;
		for (var i = 0; i < n; i++)
		{
			if (specifier[i] != '%')
			{
				continue;
			}

			output.Append(specifier, j, i - j);
			var c = ++i < n ? specifier[i] : '\0';
			string pad;
			if (c is '-' or '_' or '0')
			{
				pad = c switch { '-' => "", '_' => " ", _ => "0" };
				c = ++i < n ? specifier[i] : '\0';
			}
			else
			{
				pad = c == 'e' ? " " : "0";
			}

			if (!Directive(output, c, pad, date) && c != '\0')
			{
				output.Append(c);
			}

			j = i + 1;
		}

		if (j < n)
		{
			output.Append(specifier, j, n - j);
		}
	}

	private static bool Directive(StringBuilder output, char c, string pad, double d)
	{
		switch (c)
		{
			case 'a':
				output.Append(Name(ShortDays, JsDate.WeekDay(d)));
				break;
			case 'A':
				output.Append(Name(Days, JsDate.WeekDay(d)));
				break;
			case 'b':
				output.Append(Name(ShortMonths, JsDate.Month(d)));
				break;
			case 'B':
				output.Append(Name(Months, JsDate.Month(d)));
				break;
			case 'c':
				Append(output, "%x, %X", d);
				break;
			case 'd' or 'e':
				output.Append(Pad(JsDate.Date(d), pad, 2));
				break;
			case 'f':
				output.Append(Pad(JsDate.Milliseconds(d), pad, 3)).Append("000");
				break;
			case 'g':
				output.Append(Pad(JsDate.Year(Iso(d)) % 100, pad, 2));
				break;
			case 'G':
				output.Append(Pad(JsDate.Year(Iso(d)) % 10000, pad, 4));
				break;
			case 'H':
				output.Append(Pad(JsDate.Hours(d), pad, 2));
				break;
			case 'I':
				output.Append(Pad(Hour12(d), pad, 2));
				break;
			case 'j':
				output.Append(Pad(1 + GanttTimeInterval.DayInterval.Count(GanttTimeInterval.Year.Floor(d), d), pad, 3));
				break;
			case 'L':
				output.Append(Pad(JsDate.Milliseconds(d), pad, 3));
				break;
			case 'm':
				output.Append(Pad(JsDate.Month(d) + 1, pad, 2));
				break;
			case 'M':
				output.Append(Pad(JsDate.Minutes(d), pad, 2));
				break;
			case 'p':
				output.Append(JsDate.Hours(d) >= 12 ? "PM" : "AM");
				break;
			case 'q':
				output.Append(JsNumber.ToString(double.IsNaN(d) ? 1 : 1 + Math.Truncate(JsDate.Month(d) / 3)));
				break;
			case 'Q':
				output.Append(JsNumber.ToString(d));
				break;
			case 's':
				output.Append(JsNumber.ToString(Math.Floor(d / 1000)));
				break;
			case 'S':
				output.Append(Pad(JsDate.Seconds(d), pad, 2));
				break;
			case 'u':
				output.Append(JsNumber.ToString(JsDate.WeekDay(d) == 0 ? 7 : JsDate.WeekDay(d)));
				break;
			case 'U':
				output.Append(Pad(GanttTimeInterval.WeekStartingOn(0).Count(GanttTimeInterval.Year.Floor(d) - 1, d), pad, 2));
				break;
			case 'V':
				var iso = Iso(d);
				var yearStart = GanttTimeInterval.Year.Floor(iso);
				output.Append(Pad(GanttTimeInterval.WeekStartingOn(4).Count(yearStart, iso) + (JsDate.WeekDay(yearStart) == 4 ? 1 : 0), pad, 2));
				break;
			case 'w':
				output.Append(JsNumber.ToString(JsDate.WeekDay(d)));
				break;
			case 'W':
				output.Append(Pad(GanttTimeInterval.WeekStartingOn(1).Count(GanttTimeInterval.Year.Floor(d) - 1, d), pad, 2));
				break;
			case 'x':
				Append(output, "%-m/%-d/%Y", d);
				break;
			case 'X':
				Append(output, "%-I:%M:%S %p", d);
				break;
			case 'y':
				output.Append(Pad(JsDate.Year(d) % 100, pad, 2));
				break;
			case 'Y':
				output.Append(Pad(JsDate.Year(d) % 10000, pad, 4));
				break;
			case 'Z':
				output.Append("+0000");
				break;
			case '%':
				output.Append('%');
				break;
			default:
				return false;
		}

		return true;
	}

	/// <summary>The array element JavaScript reads, <c>undefined</c> for an invalid date.</summary>
	private static string Name(string[] names, double index) => double.IsNaN(index) ? "undefined" : names[(int)index];

	private static double Hour12(double d)
	{
		var hours = JsDate.Hours(d) % 12;
		return hours == 0 || double.IsNaN(hours) ? 12 : hours;
	}

	/// <summary><c>dISO</c>: the Thursday of the date's ISO week.</summary>
	private static double Iso(double d)
	{
		var day = JsDate.WeekDay(d);
		var thursday = GanttTimeInterval.WeekStartingOn(4);
		return day >= 4 || day == 0 ? thursday.Floor(d) : thursday.Ceil(d);
	}

	/// <summary>d3-time-format's <c>pad</c>: the number with <paramref name="fill"/> before it up to <paramref name="width"/> characters, after its sign.</summary>
	private static string Pad(double value, string fill, int width)
	{
		var sign = value < 0 ? "-" : "";
		var text = JsNumber.ToString(sign.Length > 0 ? -value : value);
		if (text.Length >= width)
		{
			return sign + text;
		}

		var padding = new StringBuilder(sign);
		for (var i = text.Length; i < width; i++)
		{
			padding.Append(fill);
		}

		return padding.Append(text).ToString();
	}
}
