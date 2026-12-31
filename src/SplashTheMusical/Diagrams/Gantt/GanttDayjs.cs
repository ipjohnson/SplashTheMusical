using System.Globalization;
using System.Text;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// The parts of dayjs 1.11 that <c>ganttDb.js</c> calls, with the <c>customParseFormat</c>, <c>advancedFormat</c> and
/// <c>isoWeek</c> plugins it loads and the <c>en</c> locale: <c>dayjs(text, format, true)</c>, <c>format</c>,
/// <c>add</c> and <c>isoWeekday</c>. A date is a <see cref="JsDate"/> time. dayjs reads a field the format leaves out
/// from the current time, which the caller passes.
/// </summary>
internal static class GanttDayjs
{
	private const string DefaultFormat = "YYYY-MM-DDTHH:mm:ssZ";

	private static readonly string[] Weekdays = BuildWeekdays();

	private static string[] BuildWeekdays() => ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];

	private static readonly string[] Months = BuildMonths();

	private static string[] BuildMonths() =>
		["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];

	/// <summary>
	/// <c>dayjs(text, format, true)</c>: the time <c>customParseFormat</c> reads, or <see cref="double.NaN"/> when it reads
	/// none or when <see cref="Format"/> of it is not <paramref name="text"/>.
	/// </summary>
	/// <exception cref="GanttScriptException">The format holds a token whose plugin mermaid does not load.</exception>
	public static double ParseStrict(string text, string format, double now)
	{
		var time = ParseFormattedInput(text, format, now);
		return string.Equals(text, Format(time, format), StringComparison.Ordinal) ? time : double.NaN;
	}

	/// <summary><c>format</c>, after <c>advancedFormat</c>'s tokens, and <c>Invalid Date</c> for an invalid date.</summary>
	/// <exception cref="GanttScriptException">The format holds <c>w</c>, <c>ww</c>, <c>wo</c>, <c>gggg</c>, <c>z</c> or <c>zzz</c>, whose plugins mermaid does not load.</exception>
	public static string Format(double time, string format)
	{
		if (double.IsNaN(time))
		{
			return "Invalid Date";
		}

		var text = format.Length > 0 ? format : DefaultFormat;
		return CoreFormat(time, AdvancedFormat(time, text));
	}

	/// <summary><c>add(number, unit)</c> for the units of <c>parseDuration</c>: <c>y</c>, <c>M</c>, <c>w</c>, <c>d</c>, <c>h</c>, <c>m</c>, <c>s</c> and <c>ms</c>.</summary>
	public static double Add(double time, double number, string unit) => unit switch
	{
		"M" => SetMonthOrYear(time, JsDate.Month(time) + number, month: true),
		"y" => SetMonthOrYear(time, JsDate.Year(time) + number, month: false),
		"d" => JsDate.SetDate(time, JsDate.Date(time) + JsRound(number)),
		"w" => JsDate.SetDate(time, JsDate.Date(time) + JsRound(7 * number)),
		"h" => JsDate.TimeClip(time + (number * 3_600_000)),
		"m" => JsDate.TimeClip(time + (number * 60_000)),
		"s" => JsDate.TimeClip(time + (number * 1000)),
		_ => JsDate.TimeClip(time + number),
	};

	/// <summary><c>isoWeekday</c>: 1 for Monday to 7 for Sunday.</summary>
	public static double IsoWeekday(double time)
	{
		var day = JsDate.WeekDay(time);
		return day == 0 ? 7 : day;
	}

	/// <summary>JavaScript's <c>Math.round</c>, which rounds a half up.</summary>
	private static double JsRound(double value) => Math.Floor(value + 0.5);

	/// <summary>
	/// <c>$set</c> of a month or a year: the date moved to the 1st, the month or year set, and the date put back, at most
	/// the last of the new month.
	/// </summary>
	private static double SetMonthOrYear(double time, double value, bool month)
	{
		var first = JsDate.SetDate(time, 1);
		first = month ? JsDate.SetMonth(first, value) : JsDate.SetFullYear(first, value);
		if (double.IsNaN(first))
		{
			return double.NaN;
		}

		var daysInMonth = JsDate.Date(JsDate.Local(JsDate.Year(first), JsDate.Month(first) + 1, 0));
		return JsDate.SetDate(first, Math.Min(JsDate.Date(time), daysInMonth));
	}

	private static double ParseFormattedInput(string input, string format, double now)
	{
		if (format is "x" or "X")
		{
			return JsDate.TimeClip((format == "X" ? 1000 : 1) * JsDate.ToNumber(input));
		}

		if (HasLocalizedToken(format))
		{
			return double.NaN;
		}

		var tokens = Tokens(format);
		if (tokens.Count == 0)
		{
			return double.NaN;
		}

		var parsed = new ParsedTime();
		if (!parsed.Read(tokens, input))
		{
			return double.NaN;
		}

		if (parsed.Afternoon is { } afternoon)
		{
			if (afternoon)
			{
				if (parsed.Hours is { } hours && hours < 12)
				{
					parsed.Hours = hours + 12;
				}
			}
			else if (parsed.Hours is 12)
			{
				parsed.Hours = 0;
			}
		}

		var year = parsed.Year ?? 0;
		var month = parsed.Month ?? 0;
		var hasYear = Truthy(parsed.Year);
		var hasMonth = Truthy(parsed.Month);
		var d = parsed.DayIsText || Truthy(parsed.Day) ? parsed.Day!.Value : !hasYear && !hasMonth ? JsDate.Date(now) : 1;
		var y = hasYear ? year : JsDate.Year(now);
		double m = 0;
		if (!(hasYear && !hasMonth))
		{
			m = month > 0 ? month - 1 : JsDate.Month(now);
		}

		var h = Truthy(parsed.Hours) ? parsed.Hours!.Value : 0;
		var min = Truthy(parsed.Minutes) ? parsed.Minutes!.Value : 0;
		var s = Truthy(parsed.Seconds) ? parsed.Seconds!.Value : 0;
		var ms = Truthy(parsed.Milliseconds) ? parsed.Milliseconds!.Value : 0;
		if (parsed.ZoneOffset is { } offset)
		{
			return JsDate.Utc(y, m, d, h, min, s, ms + (offset * 60 * 1000));
		}

		var date = JsDate.Local(y, m, d, h, min, s, ms);

		// dayjs(date).week(week) needs the weekOfYear plugin, which mermaid does not load, so the TypeError makes the date invalid.
		return Truthy(parsed.Week) ? double.NaN : date;
	}

	private static bool Truthy(double? value) => value is { } v && v != 0 && !double.IsNaN(v);

	/// <summary>
	/// Whether <c>localizedFormat</c>'s <c>u</c> meets <c>LTS?|l{1,4}|L{1,4}</c> outside <c>[...]</c>. The <c>en</c>
	/// locale has no <c>formats</c>, so <c>u</c> throws and the date is invalid.
	/// </summary>
	private static bool HasLocalizedToken(string format)
	{
		var at = 0;
		while (at < format.Length)
		{
			if (format[at] == '[' && BracketEnd(format, at) is var end && end > 0)
			{
				at = end + 1;
				continue;
			}

			if (format[at] is 'L' or 'l')
			{
				return true;
			}

			at++;
		}

		return false;
	}

	/// <summary>The <c>]</c> of <c>\[[^\]]+]</c> at <paramref name="at"/>, or -1.</summary>
	private static int BracketEnd(string text, int at)
	{
		var close = text.AsSpan(at + 1).IndexOf(']');
		return close > 0 ? at + 1 + close : -1;
	}

	/// <summary>
	/// The matches of <c>customParseFormat</c>'s <c>formattingTokens</c>: <c>[...]</c> up to the last <c>]</c> before
	/// the next <c>[</c>, a run of separators, or a token. Each is a parser of <c>expressions</c> or a literal, whose
	/// length moves the parse on. Other characters are skipped.
	/// </summary>
	private static List<FormatToken> Tokens(string format)
	{
		var tokens = new List<FormatToken>();
		var at = 0;
		while (at < format.Length)
		{
			var c = format[at];
			if (c == '[')
			{
				var run = format.AsSpan(at + 1);
				var nextOpen = run.IndexOf('[');
				if (nextOpen >= 0)
				{
					run = run[..nextOpen];
				}

				var close = run.LastIndexOf(']');
				if (close >= 0)
				{
					var token = format.Substring(at, close + 2);
					var literal = token.AsSpan(1);
					if (literal.Length > 0 && literal[^1] == ']')
					{
						literal = literal[..^1];
					}

					tokens.Add(new FormatToken(TokenKind.Literal, literal.Length));
					at += token.Length;
					continue;
				}
			}

			if (IsSeparator(c))
			{
				var end = at;
				while (end < format.Length && IsSeparator(format[end]))
				{
					end++;
				}

				tokens.Add(new FormatToken(TokenKind.Literal, end - at));
				at = end;
				continue;
			}

			var (kind, length) = TokenAt(format, at);
			if (length > 0)
			{
				tokens.Add(new FormatToken(kind, length));
				at += length;
				continue;
			}

			at++;
		}

		return tokens;
	}

	private static bool IsSeparator(char c) => c is '-' or '_' or ':' or '/' or '.' or ',' or '(' or ')' || PreambleParser.IsSpace(c);

	/// <summary><c>A|a|Q|YYYY|YY?|ww?|MM?M?M?|Do|DD?|hh?|HH?|mm?|ss?|S{1,3}|z|ZZ?</c> at <paramref name="at"/>, in that order.</summary>
	private static (TokenKind Kind, int Length) TokenAt(string format, int at)
	{
		var rest = format.AsSpan(at);
		var c = rest[0];
		int Run(int max) => RunOf(format.AsSpan(at), max);

		switch (c)
		{
			case 'A':
				return (TokenKind.MeridiemUpper, 1);
			case 'a':
				return (TokenKind.MeridiemLower, 1);
			case 'Q':
				return (TokenKind.Quarter, 1);
			case 'Y':
				return rest.StartsWith("YYYY") ? (TokenKind.Year4, 4) : Run(2) == 2 ? (TokenKind.Year2, 2) : (TokenKind.YearSigned, 1);
			case 'w':
				return Run(2) == 2 ? (TokenKind.Week2, 2) : (TokenKind.Week, 1);
			case 'M':
				var monthRun = Run(4);
				return monthRun switch
				{
					1 => (TokenKind.Month, 1),
					2 => (TokenKind.Month2, 2),
					3 => (TokenKind.MonthShort, 3),
					_ => (TokenKind.MonthLong, 4),
				};
			case 'D':
				return rest.StartsWith("Do") ? (TokenKind.DayOrdinal, 2) : Run(2) == 2 ? (TokenKind.Day2, 2) : (TokenKind.Day, 1);
			case 'h' or 'H':
				return (TokenKind.Hours, Run(2));
			case 'm':
				return (TokenKind.Minutes, Run(2));
			case 's':
				return (TokenKind.Seconds, Run(2));
			case 'S':
				var fractionRun = Run(3);
				return fractionRun switch
				{
					1 => (TokenKind.Tenths, 1),
					2 => (TokenKind.Hundredths, 2),
					_ => (TokenKind.Milliseconds, 3),
				};
			case 'z':
				return (TokenKind.Literal, 1);
			case 'Z':
				return (TokenKind.Zone, Run(2));
			default:
				return (TokenKind.Literal, 0);
		}
	}

	private enum TokenKind : byte
	{
		Literal,
		MeridiemUpper,
		MeridiemLower,
		Quarter,
		Tenths,
		Hundredths,
		Milliseconds,
		Seconds,
		Minutes,
		Hours,
		Day,
		Day2,
		DayOrdinal,
		Week,
		Week2,
		Month,
		Month2,
		MonthShort,
		MonthLong,
		YearSigned,
		Year2,
		Year4,
		Zone,
	}

	private readonly struct FormatToken(TokenKind kind, int length)
	{
		public TokenKind Kind { get; } = kind;

		public int Length { get; } = length;
	}

	/// <summary>The <c>time</c> object of <c>makeParser</c>, with <c>undefined</c> as <c>null</c>.</summary>
	private sealed class ParsedTime
	{
		public double? Year;
		public double? Month;
		public double? Day;
		public bool DayIsText;
		public double? Hours;
		public double? Minutes;
		public double? Seconds;
		public double? Milliseconds;
		public double? Week;
		public bool? Afternoon;
		public double? ZoneOffset;

		/// <summary>
		/// <c>makeParser</c>'s function: a literal moves the start on, and a parser searches the input from the start,
		/// reads the first match, and removes the first copy of the match from the input. A parser that finds nothing
		/// throws, which makes the date invalid.
		/// </summary>
		public bool Read(List<FormatToken> tokens, string input)
		{
			var start = 0;
			foreach (var token in tokens)
			{
				if (token.Kind == TokenKind.Literal)
				{
					start += token.Length;
					continue;
				}

				var part = start < input.Length ? input.AsSpan(start) : [];
				var (at, length) = Match(token.Kind, part);
				if (at < 0)
				{
					return false;
				}

				var value = part.Slice(at, length).ToString();
				if (!Apply(token.Kind, value))
				{
					return false;
				}

				var first = input.IndexOf(value, StringComparison.Ordinal);
				input = string.Concat(input.AsSpan(0, first), input.AsSpan(first + value.Length));
			}

			return true;
		}

		private bool Apply(TokenKind kind, string value)
		{
			switch (kind)
			{
				case TokenKind.MeridiemUpper:
					Afternoon = value == "PM";
					break;
				case TokenKind.MeridiemLower:
					Afternoon = value == "pm";
					break;
				case TokenKind.Quarter:
					Month = ((Number(value) - 1) * 3) + 1;
					break;
				case TokenKind.Tenths:
					Milliseconds = Number(value) * 100;
					break;
				case TokenKind.Hundredths:
					Milliseconds = Number(value) * 10;
					break;
				case TokenKind.Milliseconds:
					Milliseconds = Number(value);
					break;
				case TokenKind.Seconds:
					Seconds = Number(value);
					break;
				case TokenKind.Minutes:
					Minutes = Number(value);
					break;
				case TokenKind.Hours:
					Hours = Number(value);
					break;
				case TokenKind.Day or TokenKind.Day2:
					Day = Number(value);
					DayIsText = false;
					break;
				case TokenKind.DayOrdinal:
					{
						var digits = DigitRun(value);
						if (digits.Length == 0)
						{
							return false;
						}

						Day = Number(digits);
						DayIsText = true;
						for (var i = 1; i <= 31; i++)
						{
							if (Ordinal(i) == value)
							{
								Day = i;
								DayIsText = false;
							}
						}

						break;
					}

				case TokenKind.Week or TokenKind.Week2:
					Week = Number(value);
					break;
				case TokenKind.Month or TokenKind.Month2:
					Month = Number(value);
					break;
				case TokenKind.MonthShort or TokenKind.MonthLong:
					{
						var index = -1;
						for (var i = 0; i < Months.Length; i++)
						{
							if (kind == TokenKind.MonthShort ? Months[i].AsSpan(0, 3).SequenceEqual(value) : Months[i] == value)
							{
								index = i;
								break;
							}
						}

						if (index < 0)
						{
							return false;
						}

						Month = index + 1;
						break;
					}

				case TokenKind.YearSigned:
					Year = Number(value);
					break;
				case TokenKind.Year2:
					{
						var two = Number(value);
						Year = two + (two > 68 ? 1900 : 2000);
						break;
					}

				case TokenKind.Year4:
					Year = Number(value);
					break;
				case TokenKind.Zone:
					ZoneOffset = OffsetFromString(value);
					break;
			}

			return true;
		}

		private static double Number(string value) => JsDate.ToNumber(value);

		private static string DigitRun(string value)
		{
			var start = 0;
			while (start < value.Length && !char.IsAsciiDigit(value[start]))
			{
				start++;
			}

			var end = start;
			while (end < value.Length && char.IsAsciiDigit(value[end]))
			{
				end++;
			}

			return value[start..end];
		}

		/// <summary><c>offsetFromString</c>: minutes west of UTC from <c>Z</c> or <c>+hh:mm</c>.</summary>
		private static double OffsetFromString(string text)
		{
			if (text.Length == 0 || text == "Z")
			{
				return 0;
			}

			var hours = JsDate.ToNumber(text.AsSpan(1, 2));
			var minutes = text.Length >= 5 ? JsDate.ToNumber(text.AsSpan(text.Length - 2, 2)) : 0;
			var total = (hours * 60) + minutes;
			return total == 0 ? 0 : text[0] == '+' ? -total : total;
		}

		/// <summary>The first match of a token's regular expression in <paramref name="part"/>: its start and length, or -1.</summary>
		private static (int At, int Length) Match(TokenKind kind, ReadOnlySpan<char> part)
		{
			switch (kind)
			{
				case TokenKind.Quarter or TokenKind.Tenths:
					return Digits(part, 1, 1);
				case TokenKind.Hundredths or TokenKind.Day2 or TokenKind.Week2 or TokenKind.Month2 or TokenKind.Year2:
					return Digits(part, 2, 2);
				case TokenKind.Milliseconds:
					return Digits(part, 3, 3);
				case TokenKind.Year4:
					return Digits(part, 4, 4);
				case TokenKind.Seconds or TokenKind.Minutes or TokenKind.Hours or TokenKind.Day or TokenKind.Week or TokenKind.Month:
					return Digits(part, 1, 2);
				case TokenKind.YearSigned:
					for (var i = 0; i < part.Length; i++)
					{
						var digitsAt = part[i] is '+' or '-' && i + 1 < part.Length && char.IsAsciiDigit(part[i + 1]) ? i + 1 : char.IsAsciiDigit(part[i]) ? i : -1;
						if (digitsAt >= 0)
						{
							var end = digitsAt;
							while (end < part.Length && char.IsAsciiDigit(part[end]))
							{
								end++;
							}

							return (i, end - i);
						}
					}

					return (-1, 0);
				case TokenKind.Zone:
					for (var i = 0; i < part.Length; i++)
					{
						if (part[i] is '+' or '-' && i + 2 < part.Length && char.IsAsciiDigit(part[i + 1]) && char.IsAsciiDigit(part[i + 2]))
						{
							var end = i + 3;
							if (end < part.Length && part[end] == ':')
							{
								end++;
							}

							if (end + 1 < part.Length && char.IsAsciiDigit(part[end]) && char.IsAsciiDigit(part[end + 1]))
							{
								end += 2;
							}

							return (i, end - i);
						}

						if (part[i] == 'Z')
						{
							return (i, 1);
						}
					}

					return (-1, 0);
				default:
					// matchWord: \d*[^-_:/,()\s\d]+
					for (var i = 0; i < part.Length; i++)
					{
						var end = i;
						while (end < part.Length && char.IsAsciiDigit(part[end]))
						{
							end++;
						}

						var wordStart = end;
						while (end < part.Length && IsWordChar(part[end]))
						{
							end++;
						}

						if (end > wordStart)
						{
							return (i, end - i);
						}
					}

					return (-1, 0);
			}
		}

		private static bool IsWordChar(char c) =>
			!char.IsAsciiDigit(c) && c is not ('-' or '_' or ':' or '/' or ',' or '(' or ')') && !PreambleParser.IsSpace(c);

		/// <summary>The first run of digits of at least <paramref name="min"/>, cut at <paramref name="max"/>.</summary>
		private static (int At, int Length) Digits(ReadOnlySpan<char> part, int min, int max)
		{
			for (var i = 0; i < part.Length; i++)
			{
				var length = 0;
				while (length < max && i + length < part.Length && char.IsAsciiDigit(part[i + length]))
				{
					length++;
				}

				if (length >= min)
				{
					return (i, length);
				}
			}

			return (-1, 0);
		}
	}

	/// <summary>The <c>en</c> locale's <c>ordinal</c> of a whole number, <c>s[(v - 20) % 10] || s[v] || s[0]</c>, without its brackets.</summary>
	private static string Ordinal(double n)
	{
		var v = n % 100;
		var index = (v - 20) % 10;
		var suffix = index is >= 0 and <= 3 ? Suffixes[(int)index] : v is >= 0 and <= 3 ? Suffixes[(int)v] : Suffixes[0];
		return string.Concat(JsNumber.ToString(n), suffix);
	}

	private static readonly string[] Suffixes = BuildSuffixes();

	private static string[] BuildSuffixes() => ["th", "st", "nd", "rd"];

	/// <summary>
	/// <c>advancedFormat</c>'s <c>\[([^\]]+)]|Q|wo|ww|w|WW|W|zzz|z|gggg|GGGG|Do|X|x|k{1,2}|S</c>, whose results the
	/// core's <c>format</c> reads next.
	/// </summary>
	private static string AdvancedFormat(double time, string format)
	{
		var output = new StringBuilder(format.Length + 8);
		var at = 0;
		while (at < format.Length)
		{
			var rest = format.AsSpan(at);
			var c = rest[0];
			if (c == '[' && BracketEnd(format, at) is var end && end > 0)
			{
				output.Append(format, at, end - at + 1);
				at = end + 1;
				continue;
			}

			switch (c)
			{
				case 'Q':
					output.Append(Number(Math.Ceiling((JsDate.Month(time) + 1) / 3)));
					at++;
					continue;
				case 'w':
					throw new GanttScriptException("_this.week is not a function");
				case 'W':
					{
						var length = rest.StartsWith("WW") ? 2 : 1;
						output.Append(Pad(Number(IsoWeek(time)), length));
						at += length;
						continue;
					}

				case 'z':
					throw new GanttScriptException("_this.offsetName is not a function");
				case 'g' when rest.StartsWith("gggg"):
					throw new GanttScriptException("_this.weekYear is not a function");
				case 'G' when rest.StartsWith("GGGG"):
					output.Append(Number(IsoWeekYear(time)));
					at += 4;
					continue;
				case 'D' when rest.StartsWith("Do"):
					output.Append('[').Append(Ordinal(JsDate.Date(time))).Append(']');
					at += 2;
					continue;
				case 'X':
					output.Append(Number(Math.Floor(time / 1000)));
					at++;
					continue;
				case 'x':
					output.Append(Number(time));
					at++;
					continue;
				case 'k':
					{
						var length = rest.StartsWith("kk") ? 2 : 1;
						var hours = JsDate.Hours(time);
						output.Append(Pad(Number(hours == 0 ? 24 : hours), length));
						at += length;
						continue;
					}

				default:
					output.Append(c);
					at++;
					continue;
			}
		}

		return output.ToString();
	}

	/// <summary>
	/// The core's <c>format</c>: <c>\[([^\]]+)]|YYYY|YY|M{1,4}|D{1,2}|d{1,4}|H{1,2}|h{1,2}|a|A|m{1,2}|s{1,2}|Z{1,2}|SSS</c>.
	/// The local time zone is UTC, so <c>Z</c> is <c>+00:00</c>.
	/// </summary>
	private static string CoreFormat(double time, string format)
	{
		var output = new StringBuilder(format.Length + 8);
		var at = 0;
		while (at < format.Length)
		{
			var rest = format.AsSpan(at);
			var c = rest[0];
			if (c == '[' && BracketEnd(format, at) is var end && end > 0)
			{
				output.Append(format, at + 1, end - at - 1);
				at = end + 1;
				continue;
			}

			var from = at;
			int Run(int max) => RunOf(format.AsSpan(from), max);

			var length = 0;
			string? text = null;
			switch (c)
			{
				case 'Y' when rest.StartsWith("YYYY"):
					length = 4;
					text = Pad(Number(JsDate.Year(time)), 4);
					break;
				case 'Y' when rest.StartsWith("YY"):
					{
						length = 2;
						var year = Number(JsDate.Year(time));
						text = year.Length > 2 ? year[^2..] : year;
						break;
					}

				case 'M':
					length = Run(4);
					var month = JsDate.Month(time);
					text = length switch
					{
						1 => Number(month + 1),
						2 => Pad(Number(month + 1), 2),
						3 => Months[(int)month][..3],
						_ => Months[(int)month],
					};
					break;
				case 'D':
					length = Run(2);
					text = length == 1 ? Number(JsDate.Date(time)) : Pad(Number(JsDate.Date(time)), 2);
					break;
				case 'd':
					{
						length = Run(4);
						var day = (int)JsDate.WeekDay(time);
						text = length switch
						{
							1 => Number(day),
							2 => Weekdays[day][..2],
							3 => Weekdays[day][..3],
							_ => Weekdays[day],
						};
						break;
					}

				case 'H':
					length = Run(2);
					text = Pad(Number(JsDate.Hours(time)), length);
					break;
				case 'h':
					{
						length = Run(2);
						var hours = JsDate.Hours(time) % 12;
						text = Pad(Number(hours == 0 ? 12 : hours), length);
						break;
					}

				case 'a' or 'A':
					length = 1;
					text = JsDate.Hours(time) < 12 ? (c == 'a' ? "am" : "AM") : (c == 'a' ? "pm" : "PM");
					break;
				case 'm':
					length = Run(2);
					text = Pad(Number(JsDate.Minutes(time)), length);
					break;
				case 's':
					length = Run(2);
					text = Pad(Number(JsDate.Seconds(time)), length);
					break;
				case 'Z':
					length = Run(2);
					text = length == 1 ? "+00:00" : "+0000";
					break;
				case 'S' when rest.StartsWith("SSS"):
					length = 3;
					text = Pad(Number(JsDate.Milliseconds(time)), 3);
					break;
			}

			if (text is null)
			{
				output.Append(c);
				at++;
				continue;
			}

			output.Append(text);
			at += length;
		}

		return output.ToString();
	}

	private static string Number(double value) => JsNumber.ToString(value);

	/// <summary>How many times the first character of <paramref name="text"/> repeats at its start, at most <paramref name="max"/>.</summary>
	private static int RunOf(ReadOnlySpan<char> text, int max)
	{
		var n = 0;
		while (n < max && n < text.Length && text[n] == text[0])
		{
			n++;
		}

		return n;
	}

	/// <summary>dayjs's <c>padStart</c>.</summary>
	private static string Pad(string text, int length) => text.Length >= length ? text : string.Concat(new string('0', length - text.Length), text);

	private static double IsoWeekYear(double time) => JsDate.Year(Add(time, 4 - IsoWeekday(time), "d"));

	/// <summary><c>isoWeek</c>: the weeks from the first Thursday of the ISO year to this week's Thursday, from 1.</summary>
	private static double IsoWeek(double time)
	{
		var thursday = Add(time, 4 - IsoWeekday(time), "d");
		var firstDay = JsDate.Local(JsDate.Year(thursday), 0, 1);
		var addDays = 4 - IsoWeekday(firstDay);
		if (IsoWeekday(firstDay) > 4)
		{
			addDays += 7;
		}

		var firstThursday = Add(firstDay, addDays, "d");
		var weeks = (thursday - firstThursday) / (7 * JsDate.MsPerDay);
		return (weeks < 0 ? Math.Ceiling(weeks) : Math.Floor(weeks)) + 1;
	}
}

/// <summary>A JavaScript error that <c>ganttDb.js</c> or dayjs throws and mermaid.js reports as the diagram's error.</summary>
internal sealed class GanttScriptException(string message) : Exception(message);
